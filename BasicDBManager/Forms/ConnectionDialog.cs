using System;
using System.Windows.Forms;

namespace BasicDBManager.Forms
{
    public partial class ConnectionDialog : Form
    {
        public string ServerAddress { get; private set; } = string.Empty;
        public string Username { get; private set; } = string.Empty;
        public string Password { get; private set; } = string.Empty;
        public string DatabaseName { get; private set; } = string.Empty;

        public ConnectionDialog()
        {
            InitializeComponent();
            LoadSavedSettings();
        }

        public ConnectionDialog(string serverAddress, string username, string databaseName)
        {
            InitializeComponent();
            textBoxServer.Text = serverAddress;
            textBoxUsername.Text = username;
            textBoxDatabase.Text = databaseName;
        }

        private void LoadSavedSettings()
        {
            // Load from app settings or registry if available
            textBoxServer.Text = Properties.Settings.Default.ServerAddress ?? "localhost";
            textBoxUsername.Text = Properties.Settings.Default.Username ?? "sa";
            textBoxDatabase.Text = Properties.Settings.Default.DatabaseName ?? "ShopDB";
        }

        private void SaveSettings()
        {
            Properties.Settings.Default.ServerAddress = textBoxServer.Text;
            Properties.Settings.Default.Username = textBoxUsername.Text;
            Properties.Settings.Default.DatabaseName = textBoxDatabase.Text;
            Properties.Settings.Default.Save();
        }

        private void buttonOK_Click(object? sender, EventArgs e)
        {
            if (ValidateInput())
            {
                ServerAddress = textBoxServer.Text.Trim();
                Username = textBoxUsername.Text.Trim();
                Password = textBoxPassword.Text;
                DatabaseName = textBoxDatabase.Text.Trim();
                
                SaveSettings();
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(textBoxServer.Text))
            {
                MessageBox.Show("Server address is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxServer.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBoxUsername.Text))
            {
                MessageBox.Show("Username is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxUsername.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBoxPassword.Text))
            {
                MessageBox.Show("Password is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxPassword.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBoxDatabase.Text))
            {
                MessageBox.Show("Database name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxDatabase.Focus();
                return false;
            }

            return true;
        }

        private void buttonCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private async void buttonTestConnection_Click(object? sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            buttonTestConnection.Enabled = false;
            buttonTestConnection.Text = "Testing...";

            try
            {
                var connectionString = BuildConnectionString();
                var success = await TestDatabaseConnectionAsync(connectionString);
                
                if (success)
                {
                    MessageBox.Show("Connection successful!", "Test Connection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Connection failed. Please check your credentials and server address.", "Test Connection", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Connection test failed: {ex.Message}", "Test Connection", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                buttonTestConnection.Enabled = true;
                buttonTestConnection.Text = "Test Connection";
            }
        }

        public string BuildConnectionString()
        {
            return $"Server={textBoxServer.Text.Trim()};Database={textBoxDatabase.Text.Trim()};User Id={textBoxUsername.Text.Trim()};Password={textBoxPassword.Text};TrustServerCertificate=true;";
        }

        private async Task<bool> TestDatabaseConnectionAsync(string connectionString)
        {
            try
            {
                using var connection = new Microsoft.Data.SqlClient.SqlConnection(connectionString);
                await connection.OpenAsync();
                
                // Validate database schema
                var schemaValidation = await ValidateDatabaseSchemaAsync(connection);
                if (!schemaValidation.IsValid)
                {
                    MessageBox.Show($"Database schema validation failed:\n\n{schemaValidation.ErrorMessage}", 
                        "Schema Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                
                return true;
            }
            catch
            {
                return false;
            }
        }

        private async Task<(bool IsValid, string ErrorMessage)> ValidateDatabaseSchemaAsync(Microsoft.Data.SqlClient.SqlConnection connection)
        {
            var missingTables = new List<string>();
            var missingColumns = new List<string>();

            try
            {
                // Check for required tables
                var requiredTables = new[] { "Products", "Categories", "ProductCategories" };
                
                foreach (var tableName in requiredTables)
                {
                    var tableExistsQuery = @"
                        SELECT COUNT(*) 
                        FROM INFORMATION_SCHEMA.TABLES 
                        WHERE TABLE_NAME = @tableName AND TABLE_TYPE = 'BASE TABLE'";
                    
                    using var cmd = new Microsoft.Data.SqlClient.SqlCommand(tableExistsQuery, connection);
                    cmd.Parameters.AddWithValue("@tableName", tableName);
                    var result = await cmd.ExecuteScalarAsync();
                    var count = result != null ? Convert.ToInt32(result) : 0;
                    
                    if (count == 0)
                    {
                        missingTables.Add(tableName);
                        continue; // Skip column validation if table doesn't exist
                    }
                    
                    // Check for required columns based on table
                    await ValidateTableColumns(connection, tableName, missingColumns);
                }

                if (missingTables.Count > 0 || missingColumns.Count > 0)
                {
                    var errorMessage = "";
                    if (missingTables.Count > 0)
                    {
                        errorMessage += $"Missing tables: {string.Join(", ", missingTables)}\n";
                    }
                    if (missingColumns.Count > 0)
                    {
                        errorMessage += $"Missing columns: {string.Join(", ", missingColumns)}";
                    }
                    
                    return (false, errorMessage);
                }

                return (true, "");
            }
            catch (Exception ex)
            {
                return (false, $"Error validating schema: {ex.Message}");
            }
        }

        private async Task ValidateTableColumns(Microsoft.Data.SqlClient.SqlConnection connection, string tableName, List<string> missingColumns)
        {
            var requiredColumns = tableName switch
            {
                "Products" => new[] { "ProductId", "ProductName", "Description", "Price", "StockQuantity", "CreatedAt" },
                "Categories" => new[] { "CategoryId", "CategoryName", "CreatedAt" },
                "ProductCategories" => new[] { "ProductId", "CategoryId" },
                _ => new string[0]
            };

            foreach (var columnName in requiredColumns)
            {
                var columnExistsQuery = @"
                    SELECT COUNT(*) 
                    FROM INFORMATION_SCHEMA.COLUMNS 
                    WHERE TABLE_NAME = @tableName AND COLUMN_NAME = @columnName";
                
                using var cmd = new Microsoft.Data.SqlClient.SqlCommand(columnExistsQuery, connection);
                cmd.Parameters.AddWithValue("@tableName", tableName);
                cmd.Parameters.AddWithValue("@columnName", columnName);
                var result = await cmd.ExecuteScalarAsync();
                var count = result != null ? Convert.ToInt32(result) : 0;
                
                if (count == 0)
                {
                    missingColumns.Add($"{tableName}.{columnName}");
                }
            }
        }

        public string GetConnectionString()
        {
            return BuildConnectionString();
        }
    }
}
