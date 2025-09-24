using BasicDBManager.DTOs;
using BasicDBManager.Services;
using BasicDBManager.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace BasicDBManager
{
    public partial class MainForm : Form
    {
        private ApiClient? _apiClient;
        private bool _isEditing = false;
        private int _editingId = 0;
        private List<CategoryDto> _categories = new List<CategoryDto>();
        private bool _hasUnsavedChanges = false;

        // Sorting fields
        private string _currentSortColumn = "ProductId";
        private SortOrder _currentSortOrder = SortOrder.Ascending;

        public MainForm()
        {
            InitializeComponent();
            InitializeDataGridView();
            
            UpdateSaveDiscardButtons();

            UpdateDatabaseStatus();
        }

        private void InitializeDataGridView()
        {
            dataGridViewProducts.AutoGenerateColumns = false;
            dataGridViewProducts.Columns.Clear();
            dataGridViewProducts.AllowUserToOrderColumns = true;
            dataGridViewProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Add columns with sorting capability
            dataGridViewProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProductId",
                HeaderText = "ID",
                DataPropertyName = "DisplayId",
                Width = 50,
                SortMode = DataGridViewColumnSortMode.Programmatic
            });

            dataGridViewProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProductName",
                HeaderText = "Name",
                DataPropertyName = "ProductName",
                Width = 150,
                SortMode = DataGridViewColumnSortMode.Programmatic
            });

            dataGridViewProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Description",
                HeaderText = "Description",
                DataPropertyName = "Description",
                Width = 200,
                SortMode = DataGridViewColumnSortMode.Programmatic
            });

            dataGridViewProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Price",
                HeaderText = "Price",
                DataPropertyName = "Price",
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" },
                SortMode = DataGridViewColumnSortMode.Programmatic
            });

            dataGridViewProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "StockQuantity",
                HeaderText = "Stock",
                DataPropertyName = "StockQuantity",
                Width = 60,
                SortMode = DataGridViewColumnSortMode.Programmatic
            });

            dataGridViewProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CategoryNames",
                HeaderText = "Categories",
                DataPropertyName = "CategoryNames",
                Width = 150,
                SortMode = DataGridViewColumnSortMode.Programmatic
            });

            dataGridViewProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CreatedAt",
                HeaderText = "Created",
                DataPropertyName = "CreatedAt",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "g" },
                SortMode = DataGridViewColumnSortMode.Programmatic
            });

            dataGridViewProducts.ColumnHeaderMouseClick += DataGridViewProducts_ColumnHeaderMouseClick;
        }

        private async void LoadCategories()
        {
            await LoadCategoriesAsync();
        }

        private async Task LoadCategoriesAsync()
        {
            if (_apiClient == null) return;
            
            try
            {
                if (InvokeRequired)
                {
                    await Task.Run(async () => 
                    {
                        var categories = await _apiClient.GetCategoriesAsync();
                        Invoke(() => UpdateCategoriesUI(categories));
                    });
                }
                else
                {
                    statusLabel.Text = "Loading categories...";
                    _categories = await _apiClient.GetCategoriesAsync();
                    UpdateCategoriesUI(_categories);
                }
            }
            catch (Exception ex)
            {
                if (InvokeRequired)
                {
                    Invoke(() => {
                        MessageBox.Show($"Error loading categories: {ex.Message}", "Error", 
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        statusLabel.Text = "Error loading categories";
                    });
                }
                else
                {
                    MessageBox.Show($"Error loading categories: {ex.Message}", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    statusLabel.Text = "Error loading categories";
                }
            }
        }

        private void UpdateCategoriesUI(List<CategoryDto> categories)
        {
            _categories = categories;
            comboBoxCategory.Items.Clear();
            
            // Add "No Category" option
            comboBoxCategory.Items.Add(new CategoryItem { CategoryId = null, CategoryName = "-- No Category --" });
            
            // Add  categories
            foreach (var category in categories)
            {
                comboBoxCategory.Items.Add(new CategoryItem { CategoryId = category.CategoryId, CategoryName = category.CategoryName });
            }
            
            comboBoxCategory.DisplayMember = "CategoryName";
            comboBoxCategory.ValueMember = "CategoryId";
            
            if (comboBoxCategory.Items.Count > 0)
                comboBoxCategory.SelectedIndex = 0;
            
            statusLabel.Text = $"Loaded {categories.Count} categories";
        }

        private async void LoadProducts()
        {
            await LoadProductsAsync();
        }

        private async Task LoadProductsAsync()
        {
            if (_apiClient == null) return;
            
            try
            {
                if (InvokeRequired)
                {
                    await Task.Run(async () => 
                    {
                        var products = await _apiClient.GetProductsAsync();
                        Invoke(() => UpdateProductsUI(products));
                    });
                }
                else
                {
                    statusLabel.Text = "Loading products...";
                    var products = await _apiClient.GetProductsAsync();
                    UpdateProductsUI(products);
                }
            }
            catch (Exception ex)
            {
                if (InvokeRequired)
                {
                    Invoke(() => {
                        MessageBox.Show($"Error loading products: {ex.Message}", "Error", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        statusLabel.Text = "Error loading products";
                    });
                }
                else
                {
                    MessageBox.Show($"Error loading products: {ex.Message}", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    statusLabel.Text = "Error loading products";
                }
            }
        }

        private void UpdateProductsUI(List<ProductDto> products)
        {
            dataGridViewProducts.DataSource = products;
            
            SortDataGridView();
            UpdateSortIndicators();
            
            statusLabel.Text = $"Loaded {products.Count} products";
            
            // Enable/disable buttons based on selection
            UpdateButtonStates();
            
            UpdateChangeSummaryLabel();
        }

        private void UpdateButtonStates()
        {
            bool hasSelection = dataGridViewProducts.SelectedRows.Count > 0;
            buttonDelete.Enabled = hasSelection;
        }

        private void dataGridViewProducts_SelectionChanged(object? sender, EventArgs e)
        {
            UpdateButtonStates();

            // Auto-populate edit field
            if (dataGridViewProducts.SelectedRows.Count > 0)
            {
                var selectedProduct = (ProductDto)dataGridViewProducts.SelectedRows[0].DataBoundItem;
                PopulateEditForm(selectedProduct);
            }
            else
            {
                ClearEditForm();
            }
        }

        private void DataGridViewProducts_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex < 0) return;

            var column = dataGridViewProducts.Columns[e.ColumnIndex];
            var columnName = column.Name;

            // Determine sort order
            if (_currentSortColumn == columnName)
            {
                // Same column clicked - toggle sort order
                _currentSortOrder = _currentSortOrder == SortOrder.Ascending ? SortOrder.Descending : SortOrder.Ascending;
            }
            else
            {
                // Different column clicked - default to ascending
                _currentSortColumn = columnName;
                _currentSortOrder = SortOrder.Ascending;
            }


            SortDataGridView();
            UpdateSortIndicators();
        }

        private void dataGridViewProducts_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridViewProducts.Rows.Count)
            {
                var row = dataGridViewProducts.Rows[e.RowIndex];
                if (row.DataBoundItem is ProductDto product)
                {

                    if (e.ColumnIndex == 0) 
                    {
                        Console.WriteLine($"CellFormatting: Product {product.ProductId} ({product.ProductName}) - RowState: {product.RowState}");
                    }

                    if (e.CellStyle != null)
                    {
                        e.CellStyle.BackColor = Color.White;
                        e.CellStyle.ForeColor = Color.Black;
                        e.CellStyle.Font = new Font(SystemFonts.DefaultFont ?? SystemFonts.DialogFont, FontStyle.Regular);
                    }

                    if (e.CellStyle != null)
                    {
                        switch (product.RowState)
                        {
                            // Color codeing for changes mdoified/new/deleted
                            case RowState.New:
                                e.CellStyle.BackColor = Color.LightGreen;
                                e.CellStyle.ForeColor = Color.DarkGreen;
                                break;
                            case RowState.Modified:
                                e.CellStyle.BackColor = Color.LightYellow;
                                e.CellStyle.ForeColor = Color.DarkOrange;
                                break;
                            case RowState.Deleted:
                                e.CellStyle.BackColor = Color.LightCoral;
                                e.CellStyle.ForeColor = Color.DarkRed;
                                e.CellStyle.Font = new Font(SystemFonts.DefaultFont ?? SystemFonts.DialogFont, FontStyle.Strikeout);
                                break;
                            case RowState.Unchanged:
                            default:
                                break;
                        }
                    }
                }
            }
        }

        private void buttonAdd_Click(object? sender, EventArgs e)
        {
            _isEditing = false;
            _editingId = 0;
            ClearForm();
            groupBoxProductDetails.Text = "Add New Product";
            groupBoxProductDetails.Enabled = true;
            textBoxName.Focus();
        }


        private async void buttonDelete_Click(object? sender, EventArgs e)
        {
            if (dataGridViewProducts.SelectedRows.Count == 0) return;

            var selectedProduct = (ProductDto)dataGridViewProducts.SelectedRows[0].DataBoundItem;

            var result = MessageBox.Show(
                $"Are you sure you want to delete '{selectedProduct.ProductName}'?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    statusLabel.Text = "Deleting product...";
                    bool deleted = _apiClient != null && await _apiClient.DeleteProductAsync(selectedProduct.ProductId);

                    if (deleted)
                    {
                        statusLabel.Text = "Product deleted (pending save)";
                        _hasUnsavedChanges = true;
                        UpdateSaveDiscardButtons();

                        LoadProducts();

                        dataGridViewProducts.Invalidate();
                        dataGridViewProducts.Update();

                        DebugRowStates();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete product", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        statusLabel.Text = "Delete failed";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting product: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    statusLabel.Text = "Delete error";
                }
            }
        }

        private void buttonRefresh_Click(object? sender, EventArgs e)
        {
            LoadProducts();
        }

        private void UpdateSaveDiscardButtons()
        {
            buttonSaveChanges.Enabled = _hasUnsavedChanges;
            buttonDiscardChanges.Enabled = _hasUnsavedChanges;

            if (_hasUnsavedChanges)
            {
                this.Text = "Basic DB Manager - Product Management *";
            }
            else
            {
                this.Text = "Basic DB Manager - Product Management";
            }

            UpdateChangeSummaryLabel();
        }

        private void UpdateChangeSummaryLabel()
        {
            if (dataGridViewProducts.DataSource is not List<ProductDto> products)
            {
                labelChangeSummary.Text = "No changes yet";
                return;
            }

            var newCount = products.Count(p => p.RowState == RowState.New);
            var modifiedCount = products.Count(p => p.RowState == RowState.Modified);
            var deletedCount = products.Count(p => p.RowState == RowState.Deleted);

            if (newCount == 0 && modifiedCount == 0 && deletedCount == 0)
            {
                labelChangeSummary.Text = "No changes yet";
                labelChangeSummary.ForeColor = SystemColors.ControlDarkDark;
                return;
            }

            var parts = new List<string>();
            if (newCount > 0) parts.Add($"{newCount} added");
            if (modifiedCount > 0) parts.Add($"{modifiedCount} modified");
            if (deletedCount > 0) parts.Add($"{deletedCount} deleted");

            labelChangeSummary.Text = string.Join(", ", parts);
            labelChangeSummary.ForeColor = Color.DarkBlue;
        }

        private void UpdateDatabaseStatus()
        {
            try
            {
                var configuration = new Microsoft.Extensions.Configuration.ConfigurationBuilder()
                    .AddJsonFile("appsettings.json")
                    .Build();

                var connectionString = configuration.GetConnectionString("DefaultConnection");
                if (!string.IsNullOrEmpty(connectionString))
                {
                    // Extract server and database info from connection string
                    var parts = connectionString.Split(';');

                    var serverPart = parts.FirstOrDefault(p => p.Trim().StartsWith("Server=", StringComparison.OrdinalIgnoreCase) ||
                                                               p.Trim().StartsWith("Data Source=", StringComparison.OrdinalIgnoreCase));

                    var databasePart = parts.FirstOrDefault(p => p.Trim().StartsWith("Database=", StringComparison.OrdinalIgnoreCase) ||
                                                                  p.Trim().StartsWith("Initial Catalog=", StringComparison.OrdinalIgnoreCase));

                    var serverName = serverPart?.Split('=')[1].Trim() ?? "Unknown";
                    var dbName = databasePart?.Split('=')[1].Trim() ?? "Unknown";

                    labelDatabaseStatus.Text = $"Connected to: {serverName}\n\nDatabase: {dbName}";
                    labelDatabaseStatus.ForeColor = Color.DarkGreen;
                }
                else
                {
                    labelDatabaseStatus.Text = "Database: Not configured";
                    labelDatabaseStatus.ForeColor = Color.DarkRed;
                }
            }
            catch
            {
                labelDatabaseStatus.Text = "Database: Connection error";
                labelDatabaseStatus.ForeColor = Color.DarkRed;
            }
        }

        private void ResetRowStates()
        {

            foreach (DataGridViewRow row in dataGridViewProducts.Rows)
            {
                if (row.DataBoundItem is ProductDto product)
                {
                    product.RowState = RowState.Unchanged;
                }
            }
            dataGridViewProducts.Refresh(); 
        }

        private void DebugRowStates()
        {
            Console.WriteLine("=== Current Row States ===");
            foreach (DataGridViewRow row in dataGridViewProducts.Rows)
            {
                if (row.DataBoundItem is ProductDto product)
                {
                    Console.WriteLine($"Product {product.ProductId} ({product.ProductName}): {product.RowState}");
                }
            }
            Console.WriteLine("=========================");
        }

        private async void buttonSaveChanges_Click(object? sender, EventArgs e)
        {
            try
            {
                statusLabel.Text = "Saving all changes...";

                // Call the API to save 
                bool success = _apiClient != null && await _apiClient.SaveChangesAsync();

                if (success)
                {
                    _hasUnsavedChanges = false;
                    UpdateSaveDiscardButtons();
                    statusLabel.Text = "All changes saved successfully";
                    LoadProducts(); // Refresh 
                    // Reset all row states after save
                    ResetRowStates();
                }
                else
                {
                    MessageBox.Show("Failed to save changes", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    statusLabel.Text = "Save failed";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving changes: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                statusLabel.Text = "Save error";
            }
        }

        private async void buttonDiscardChanges_Click(object? sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to discard all unsaved changes?",
                "Discard Changes",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    statusLabel.Text = "Discarding changes...";

                    // Call the API to discard 
                    bool success = _apiClient != null && await _apiClient.DiscardChangesAsync();

                    if (success)
                    {
                        _hasUnsavedChanges = false;
                        UpdateSaveDiscardButtons();
                        statusLabel.Text = "All changes discarded";
                        LoadProducts(); // Refresh to show original data
                        ResetRowStates();
                    }
                    else
                    {
                        MessageBox.Show("Failed to discard changes", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        statusLabel.Text = "Discard failed";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error discarding changes: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    statusLabel.Text = "Discard error";
                }
            }
        }



        private async void buttonSave_Click(object? sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            try
            {
                statusLabel.Text = "Saving product...";

                // Get selected category
                var categoryIds = new List<int>();
                if (comboBoxCategory.SelectedItem is CategoryItem selectedCategory && selectedCategory.CategoryId.HasValue)
                {
                    categoryIds.Add(selectedCategory.CategoryId.Value);
                }

                if (_isEditing)
                {
                    var updateDto = new UpdateProductDto
                    {
                        ProductName = textBoxName.Text.Trim(),
                        Description = string.IsNullOrWhiteSpace(textBoxDescription.Text) ? null : textBoxDescription.Text.Trim(),
                        Price = decimal.Parse(textBoxPrice.Text),
                        StockQuantity = int.Parse(textBoxStock.Text),
                        CategoryIds = categoryIds
                    };

                            if (_apiClient != null)
                                await _apiClient.UpdateProductAsync(_editingId, updateDto);
                    statusLabel.Text = "Product updated (pending save)";
                }
                else
                {
                    var createDto = new CreateProductDto
                    {
                        ProductName = textBoxName.Text.Trim(),
                        Description = string.IsNullOrWhiteSpace(textBoxDescription.Text) ? null : textBoxDescription.Text.Trim(),
                        Price = decimal.Parse(textBoxPrice.Text),
                        StockQuantity = int.Parse(textBoxStock.Text),
                        CategoryIds = categoryIds
                    };

                            if (_apiClient != null)
                                await _apiClient.CreateProductAsync(createDto);
                    statusLabel.Text = "Product created (pending save)";
                }

                _hasUnsavedChanges = true;
                UpdateSaveDiscardButtons();
                ClearEditForm();

                LoadProducts();


                dataGridViewProducts.Invalidate();
                dataGridViewProducts.Update();

                DebugRowStates();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving product: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                statusLabel.Text = "Save error";
            }
        }

        private void buttonCancel_Click(object? sender, EventArgs e)
        {
            ClearEditForm();
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Product name is required.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxName.Focus();
                return false;
            }

            if (!decimal.TryParse(textBoxPrice.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("Please enter a valid price greater than 0.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxPrice.Focus();
                return false;
            }

            if (!int.TryParse(textBoxStock.Text, out int stock) || stock < 0)
            {
                MessageBox.Show("Please enter a valid stock quantity (0 or greater).", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxStock.Focus();
                return false;
            }

            return true;
        }

        private void SetCategorySelection(ProductDto product)
        {
            try
            {
                if (comboBoxCategory.Items.Count == 0)
                    return;

                if (product.Categories != null && product.Categories.Any())
                {
                    var firstCategoryId = product.Categories.First().CategoryId;

                    for (int i = 0; i < comboBoxCategory.Items.Count; i++)
                    {
                        if (comboBoxCategory.Items[i] is CategoryItem item)
                        {
                            if (item.CategoryId == firstCategoryId)
                            {
                                comboBoxCategory.SelectedIndex = i;
                                return;
                            }
                        }
                    }
                }

                comboBoxCategory.SelectedIndex = 0;
            }
            catch (Exception)
            {
                if (comboBoxCategory.Items.Count > 0)
                    comboBoxCategory.SelectedIndex = 0;
            }
        }

        private void PopulateEditForm(ProductDto product)
        {
            _isEditing = true;
            _editingId = product.ProductId;

            textBoxName.Text = product.ProductName;
            textBoxDescription.Text = product.Description ?? string.Empty;
            textBoxPrice.Text = product.Price.ToString("F2");
            textBoxStock.Text = product.StockQuantity.ToString();

            SetCategorySelection(product);

            groupBoxProductDetails.Text = "Edit Product";
            groupBoxProductDetails.Enabled = true;
        }

        private void ClearEditForm()
        {
            _isEditing = false;
            _editingId = 0;

            textBoxName.Clear();
            textBoxDescription.Clear();
            textBoxPrice.Clear();
            textBoxStock.Clear();
            if (comboBoxCategory.Items.Count > 0)
                comboBoxCategory.SelectedIndex = 0;

            groupBoxProductDetails.Text = "Product Details";
            groupBoxProductDetails.Enabled = false;

            dataGridViewProducts.ClearSelection();
        }

        private void ClearForm()
        {
            textBoxName.Clear();
            textBoxDescription.Clear();
            textBoxPrice.Clear();
            textBoxStock.Clear();
            if (comboBoxCategory.Items.Count > 0)
                comboBoxCategory.SelectedIndex = 0;
        }

        private void SortDataGridView()
        {
            if (dataGridViewProducts.DataSource is not List<ProductDto> products || !products.Any())
                return;

            var sortedProducts = new List<ProductDto>(products);
            switch (_currentSortColumn)
            {
                case "ProductId":
                    sortedProducts = _currentSortOrder == SortOrder.Ascending
                        ? sortedProducts.OrderBy(p => p.ProductId).ToList()
                        : sortedProducts.OrderByDescending(p => p.ProductId).ToList();
                    break;

                case "ProductName":
                    sortedProducts = _currentSortOrder == SortOrder.Ascending
                        ? sortedProducts.OrderBy(p => p.ProductName).ToList()
                        : sortedProducts.OrderByDescending(p => p.ProductName).ToList();
                    break;

                case "Description":
                    sortedProducts = _currentSortOrder == SortOrder.Ascending
                        ? sortedProducts.OrderBy(p => p.Description ?? "").ToList()
                        : sortedProducts.OrderByDescending(p => p.Description ?? "").ToList();
                    break;

                case "Price":
                    sortedProducts = _currentSortOrder == SortOrder.Ascending
                        ? sortedProducts.OrderBy(p => p.Price).ToList()
                        : sortedProducts.OrderByDescending(p => p.Price).ToList();
                    break;

                case "StockQuantity":
                    sortedProducts = _currentSortOrder == SortOrder.Ascending
                        ? sortedProducts.OrderBy(p => p.StockQuantity).ToList()
                        : sortedProducts.OrderByDescending(p => p.StockQuantity).ToList();
                    break;

                case "CategoryNames":
                    sortedProducts = _currentSortOrder == SortOrder.Ascending
                        ? sortedProducts.OrderBy(p => p.CategoryNames ?? "").ToList()
                        : sortedProducts.OrderByDescending(p => p.CategoryNames ?? "").ToList();
                    break;

                case "CreatedAt":
                    sortedProducts = _currentSortOrder == SortOrder.Ascending
                        ? sortedProducts.OrderBy(p => p.CreatedAt).ToList()
                        : sortedProducts.OrderByDescending(p => p.CreatedAt).ToList();
                    break;
            }

            dataGridViewProducts.DataSource = sortedProducts;
        }

        private void UpdateSortIndicators()
        {
            foreach (DataGridViewColumn column in dataGridViewProducts.Columns)
            {
                column.HeaderCell.SortGlyphDirection = SortOrder.None;
            }

            if (dataGridViewProducts.Columns[_currentSortColumn] != null)
            {
                dataGridViewProducts.Columns[_currentSortColumn].HeaderCell.SortGlyphDirection = _currentSortOrder;
            }
        }



        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (_hasUnsavedChanges)
            {
                var result = MessageBox.Show(
                    "You have unsaved changes. Do you want to save them before closing?",
                    "Unsaved Changes",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        if (_apiClient != null)
                        {
                            var saveTask = _apiClient.SaveChangesAsync();
                            saveTask.Wait();
                            if (!saveTask.Result)
                            {
                                MessageBox.Show("Failed to save changes!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                e.Cancel = true;
                                return;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error saving changes: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        e.Cancel = true;
                        return;
                    }
                }
                else if (result == DialogResult.Cancel)
                {
                    e.Cancel = true;
                    return;
                }
            }

            _apiClient?.Dispose();
            Program.StopApiServer();
        }

        private async void buttonAddCategory_Click(object sender, EventArgs e)
        {
            using var prompt = new Form()
            {
                Width = 360,
                Height = 160,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = "Add Category",
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var textLabel = new Label() { Left = 10, Top = 15, Width = 320, Text = "Category name:" };
            var textBox = new TextBox() { Left = 10, Top = 40, Width = 320 };
            var confirmation = new Button() { Text = "Add", Left = 174, Width = 75, Top = 75, DialogResult = DialogResult.OK };
            var cancel = new Button() { Text = "Cancel", Left = 255, Width = 75, Top = 75, DialogResult = DialogResult.Cancel };
            prompt.Controls.Add(textLabel);
            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(cancel);
            prompt.AcceptButton = confirmation;
            prompt.CancelButton = cancel;

            if (prompt.ShowDialog(this) == DialogResult.OK)
            {
                var name = textBox.Text.Trim();
                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Category name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    statusLabel.Text = "Creating category...";
                    var dto = new CreateCategoryDto { CategoryName = name };
                    var created = _apiClient != null ? await _apiClient.CreateCategoryAsync(dto) : null;

                    // Refresh categories and select the new one
                    if (created != null)
                        await RefreshCategoriesAndSelect(created.CategoryId);
                    statusLabel.Text = "Category created (pending save)";

                    _hasUnsavedChanges = true;
                    UpdateSaveDiscardButtons();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error creating category: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    statusLabel.Text = "Create category error";
                }
            }
        }

        private async Task RefreshCategoriesAndSelect(int categoryId)
        {
            try
            {
                _categories = _apiClient != null ? await _apiClient.GetCategoriesAsync() : new List<CategoryDto>();
                comboBoxCategory.Items.Clear();
                comboBoxCategory.Items.Add(new CategoryItem { CategoryId = null, CategoryName = "-- No Category --" });
                foreach (var category in _categories)
                {
                    comboBoxCategory.Items.Add(new CategoryItem { CategoryId = category.CategoryId, CategoryName = category.CategoryName });
                }
                comboBoxCategory.DisplayMember = "CategoryName";
                comboBoxCategory.ValueMember = "CategoryId";

                // Select the created category if present, else default to first item
                for (int i = 0; i < comboBoxCategory.Items.Count; i++)
                {
                    if (comboBoxCategory.Items[i] is CategoryItem item && item.CategoryId == categoryId)
                    {
                        comboBoxCategory.SelectedIndex = i;
                        return;
                    }
                }
                if (comboBoxCategory.Items.Count > 0)
                    comboBoxCategory.SelectedIndex = 0;
            }
            catch
            {
                // Fallbakc: keep current  if refresh fails
            }
        }


        private void deleteToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            buttonDelete_Click(sender, e);
        }

        private void addToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            buttonAdd_Click(sender, e);
        }

        private void dataGridViewProducts_CellMouseDown(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                // Select the row that was right-clicked 
                dataGridViewProducts.ClearSelection();
                dataGridViewProducts.Rows[e.RowIndex].Selected = true;
                dataGridViewProducts.CurrentCell = dataGridViewProducts.Rows[e.RowIndex].Cells[0];
            }
        }

        private void connectionToolStripMenuItem_Click(object? sender, EventArgs e)
        {
        }

        private void tableToolStripMenuItem_Click(object? sender, EventArgs e)
        {
        }

        private void helpToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Help documentation would be implemented here.", "Help", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void aboutToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Basic DB Manager v1.0\n\nA simple database management application for product catalog management.\n\nDeveloped with C# and Entity Framework.", "About Basic DB Manager", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private void commitToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            buttonSaveChanges_Click(sender, e);
        }

        private void discardToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            buttonDiscardChanges_Click(sender, e);
        }

        private void addProductToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            buttonAdd_Click(sender, e);
        }

        private void removeToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            buttonDelete_Click(sender, e);
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
        }

        private async void MainForm_Shown(object? sender, EventArgs e)
        {
            // Initialize API client and load data
            await InitializeDataAsync();
        }

        private async Task InitializeDataAsync()
        {
            try
            {
                _apiClient = new ApiClient();
                await LoadCategoriesAsync();
                await LoadProductsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing data: {ex.Message}\n\nPlease check that:\n1. SQL Server is running\n2. Database connection string in appsettings.json is correct\n3. Database exists and has the required tables", "Initialization Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void labelDatabaseStatus_Click(object? sender, EventArgs e)
        {

        }

    }

    public class CategoryItem
    {
        public int? CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }
}
