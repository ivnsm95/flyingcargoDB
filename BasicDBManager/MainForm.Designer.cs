namespace BasicDBManager
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            menuStrip = new MenuStrip();
            connectionToolStripMenuItem = new ToolStripMenuItem();
            tableToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            dataGridViewProducts = new DataGridView();
            contextMenuStripProducts = new ContextMenuStrip(components);
            deleteToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            addToolStripMenuItem = new ToolStripMenuItem();
            buttonAdd = new Button();
            buttonDelete = new Button();
            buttonRefresh = new Button();
            buttonSaveChanges = new Button();
            buttonDiscardChanges = new Button();
            textBoxName = new TextBox();
            textBoxDescription = new TextBox();
            textBoxPrice = new TextBox();
            textBoxStock = new TextBox();
            labelName = new Label();
            labelDescription = new Label();
            labelPrice = new Label();
            labelStock = new Label();
            comboBoxCategory = new ComboBox();
            labelCategory = new Label();
            groupBoxProductDetails = new GroupBox();
            buttonAddCategory = new Button();
            buttonCancel = new Button();
            buttonSave = new Button();
            labelChangeSummary = new Label();
            labelDatabaseStatus = new Label();
            statusStrip = new StatusStrip();
            statusLabel = new ToolStripStatusLabel();
            commitToolStripMenuItem = new ToolStripMenuItem();
            discardToolStripMenuItem = new ToolStripMenuItem();
            addProductToolStripMenuItem = new ToolStripMenuItem();
            removeToolStripMenuItem = new ToolStripMenuItem();
            menuStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewProducts).BeginInit();
            contextMenuStripProducts.SuspendLayout();
            groupBoxProductDetails.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.Items.AddRange(new ToolStripItem[] { connectionToolStripMenuItem, tableToolStripMenuItem, helpToolStripMenuItem, aboutToolStripMenuItem });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(1200, 24);
            menuStrip.TabIndex = 0;
            menuStrip.Text = "menuStrip";
            // 
            // connectionToolStripMenuItem
            // 
            connectionToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { commitToolStripMenuItem, discardToolStripMenuItem });
            connectionToolStripMenuItem.Name = "connectionToolStripMenuItem";
            connectionToolStripMenuItem.Size = new Size(62, 20);
            connectionToolStripMenuItem.Text = "&Changes";
            connectionToolStripMenuItem.Click += connectionToolStripMenuItem_Click;
            // 
            // tableToolStripMenuItem
            // 
            tableToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { addProductToolStripMenuItem, removeToolStripMenuItem });
            tableToolStripMenuItem.Name = "tableToolStripMenuItem";
            tableToolStripMenuItem.Size = new Size(47, 20);
            tableToolStripMenuItem.Text = "&Table";
            tableToolStripMenuItem.Click += tableToolStripMenuItem_Click;
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(44, 20);
            helpToolStripMenuItem.Text = "&Help";
            helpToolStripMenuItem.Click += helpToolStripMenuItem_Click;
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new Size(52, 20);
            aboutToolStripMenuItem.Text = "&About";
            aboutToolStripMenuItem.Click += aboutToolStripMenuItem_Click;
            // 
            // dataGridViewProducts
            // 
            dataGridViewProducts.AllowUserToAddRows = false;
            dataGridViewProducts.AllowUserToDeleteRows = false;
            dataGridViewProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewProducts.ContextMenuStrip = contextMenuStripProducts;
            dataGridViewProducts.Location = new Point(13, 56);
            dataGridViewProducts.MultiSelect = false;
            dataGridViewProducts.Name = "dataGridViewProducts";
            dataGridViewProducts.ReadOnly = true;
            dataGridViewProducts.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewProducts.Size = new Size(904, 400);
            dataGridViewProducts.TabIndex = 0;
            dataGridViewProducts.CellFormatting += dataGridViewProducts_CellFormatting;
            dataGridViewProducts.CellMouseDown += dataGridViewProducts_CellMouseDown;
            dataGridViewProducts.SelectionChanged += dataGridViewProducts_SelectionChanged;
            // 
            // contextMenuStripProducts
            // 
            contextMenuStripProducts.Items.AddRange(new ToolStripItem[] { deleteToolStripMenuItem, toolStripSeparator1, addToolStripMenuItem });
            contextMenuStripProducts.Name = "contextMenuStripProducts";
            contextMenuStripProducts.Size = new Size(108, 54);
            // 
            // deleteToolStripMenuItem
            // 
            deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            deleteToolStripMenuItem.Size = new Size(107, 22);
            deleteToolStripMenuItem.Text = "&Delete";
            deleteToolStripMenuItem.Click += deleteToolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(104, 6);
            // 
            // addToolStripMenuItem
            // 
            addToolStripMenuItem.Name = "addToolStripMenuItem";
            addToolStripMenuItem.Size = new Size(107, 22);
            addToolStripMenuItem.Text = "&Add";
            addToolStripMenuItem.Click += addToolStripMenuItem_Click;
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(13, 27);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(75, 23);
            buttonAdd.TabIndex = 1;
            buttonAdd.Text = "Add";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(94, 27);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(75, 23);
            buttonDelete.TabIndex = 2;
            buttonDelete.Text = "Delete";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // buttonRefresh
            // 
            buttonRefresh.Location = new Point(842, 27);
            buttonRefresh.Name = "buttonRefresh";
            buttonRefresh.Size = new Size(75, 23);
            buttonRefresh.TabIndex = 3;
            buttonRefresh.Text = "Refresh";
            buttonRefresh.UseVisualStyleBackColor = true;
            buttonRefresh.Click += buttonRefresh_Click;
            // 
            // buttonSaveChanges
            // 
            buttonSaveChanges.Enabled = false;
            buttonSaveChanges.Location = new Point(933, 363);
            buttonSaveChanges.Name = "buttonSaveChanges";
            buttonSaveChanges.Size = new Size(100, 23);
            buttonSaveChanges.TabIndex = 4;
            buttonSaveChanges.Text = "Commit ";
            buttonSaveChanges.UseVisualStyleBackColor = true;
            buttonSaveChanges.Click += buttonSaveChanges_Click;
            // 
            // buttonDiscardChanges
            // 
            buttonDiscardChanges.Enabled = false;
            buttonDiscardChanges.Location = new Point(1088, 363);
            buttonDiscardChanges.Name = "buttonDiscardChanges";
            buttonDiscardChanges.Size = new Size(100, 23);
            buttonDiscardChanges.TabIndex = 5;
            buttonDiscardChanges.Text = "Discard Changes";
            buttonDiscardChanges.UseVisualStyleBackColor = true;
            buttonDiscardChanges.Click += buttonDiscardChanges_Click;
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(6, 43);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(238, 23);
            textBoxName.TabIndex = 1;
            // 
            // textBoxDescription
            // 
            textBoxDescription.Location = new Point(6, 87);
            textBoxDescription.Name = "textBoxDescription";
            textBoxDescription.Size = new Size(238, 23);
            textBoxDescription.TabIndex = 3;
            // 
            // textBoxPrice
            // 
            textBoxPrice.Location = new Point(6, 131);
            textBoxPrice.Name = "textBoxPrice";
            textBoxPrice.Size = new Size(100, 23);
            textBoxPrice.TabIndex = 5;
            // 
            // textBoxStock
            // 
            textBoxStock.Location = new Point(112, 131);
            textBoxStock.Name = "textBoxStock";
            textBoxStock.Size = new Size(100, 23);
            textBoxStock.TabIndex = 7;
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Location = new Point(6, 25);
            labelName.Name = "labelName";
            labelName.Size = new Size(42, 15);
            labelName.TabIndex = 0;
            labelName.Text = "Name:";
            // 
            // labelDescription
            // 
            labelDescription.AutoSize = true;
            labelDescription.Location = new Point(6, 69);
            labelDescription.Name = "labelDescription";
            labelDescription.Size = new Size(70, 15);
            labelDescription.TabIndex = 2;
            labelDescription.Text = "Description:";
            // 
            // labelPrice
            // 
            labelPrice.AutoSize = true;
            labelPrice.Location = new Point(6, 113);
            labelPrice.Name = "labelPrice";
            labelPrice.Size = new Size(36, 15);
            labelPrice.TabIndex = 4;
            labelPrice.Text = "Price:";
            // 
            // labelStock
            // 
            labelStock.AutoSize = true;
            labelStock.Location = new Point(112, 113);
            labelStock.Name = "labelStock";
            labelStock.Size = new Size(39, 15);
            labelStock.TabIndex = 6;
            labelStock.Text = "Stock:";
            // 
            // comboBoxCategory
            // 
            comboBoxCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxCategory.Location = new Point(6, 175);
            comboBoxCategory.Name = "comboBoxCategory";
            comboBoxCategory.Size = new Size(200, 23);
            comboBoxCategory.TabIndex = 11;
            // 
            // labelCategory
            // 
            labelCategory.AutoSize = true;
            labelCategory.Location = new Point(6, 157);
            labelCategory.Name = "labelCategory";
            labelCategory.Size = new Size(58, 15);
            labelCategory.TabIndex = 10;
            labelCategory.Text = "Category:";
            // 
            // groupBoxProductDetails
            // 
            groupBoxProductDetails.Controls.Add(buttonAddCategory);
            groupBoxProductDetails.Controls.Add(buttonCancel);
            groupBoxProductDetails.Controls.Add(buttonSave);
            groupBoxProductDetails.Controls.Add(comboBoxCategory);
            groupBoxProductDetails.Controls.Add(labelCategory);
            groupBoxProductDetails.Controls.Add(textBoxStock);
            groupBoxProductDetails.Controls.Add(labelStock);
            groupBoxProductDetails.Controls.Add(textBoxPrice);
            groupBoxProductDetails.Controls.Add(labelPrice);
            groupBoxProductDetails.Controls.Add(textBoxDescription);
            groupBoxProductDetails.Controls.Add(labelDescription);
            groupBoxProductDetails.Controls.Add(textBoxName);
            groupBoxProductDetails.Controls.Add(labelName);
            groupBoxProductDetails.Enabled = false;
            groupBoxProductDetails.Location = new Point(933, 32);
            groupBoxProductDetails.Name = "groupBoxProductDetails";
            groupBoxProductDetails.Size = new Size(255, 283);
            groupBoxProductDetails.TabIndex = 5;
            groupBoxProductDetails.TabStop = false;
            groupBoxProductDetails.Text = "Product Details";
            // 
            // buttonAddCategory
            // 
            buttonAddCategory.Location = new Point(212, 175);
            buttonAddCategory.Name = "buttonAddCategory";
            buttonAddCategory.Size = new Size(32, 23);
            buttonAddCategory.TabIndex = 14;
            buttonAddCategory.Text = "+";
            buttonAddCategory.UseVisualStyleBackColor = true;
            buttonAddCategory.Click += buttonAddCategory_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(169, 245);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(75, 23);
            buttonCancel.TabIndex = 13;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(6, 245);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(75, 23);
            buttonSave.TabIndex = 12;
            buttonSave.Text = "Save";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // labelChangeSummary
            // 
            labelChangeSummary.Font = new Font("Segoe UI", 9.75F);
            labelChangeSummary.ForeColor = SystemColors.ControlDarkDark;
            labelChangeSummary.Location = new Point(933, 328);
            labelChangeSummary.Name = "labelChangeSummary";
            labelChangeSummary.Size = new Size(255, 22);
            labelChangeSummary.TabIndex = 6;
            labelChangeSummary.Text = "No changes yet";
            labelChangeSummary.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelDatabaseStatus
            // 
            labelDatabaseStatus.Font = new Font("Segoe UI", 8.25F);
            labelDatabaseStatus.ForeColor = SystemColors.ControlDarkDark;
            labelDatabaseStatus.Location = new Point(933, 393);
            labelDatabaseStatus.Name = "labelDatabaseStatus";
            labelDatabaseStatus.Size = new Size(255, 45);
            labelDatabaseStatus.TabIndex = 7;
            labelDatabaseStatus.Text = "Connecting...";
            labelDatabaseStatus.TextAlign = ContentAlignment.MiddleCenter;
            labelDatabaseStatus.Click += labelDatabaseStatus_Click;
            // 
            // statusStrip
            // 
            statusStrip.Items.AddRange(new ToolStripItem[] { statusLabel });
            statusStrip.Location = new Point(0, 460);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1200, 22);
            statusStrip.TabIndex = 6;
            statusStrip.Text = "statusStrip1";
            // 
            // statusLabel
            // 
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(39, 17);
            statusLabel.Text = "Ready";
            // 
            // commitToolStripMenuItem
            // 
            commitToolStripMenuItem.Name = "commitToolStripMenuItem";
            commitToolStripMenuItem.Size = new Size(180, 22);
            commitToolStripMenuItem.Text = "Commit";
            commitToolStripMenuItem.Click += commitToolStripMenuItem_Click;
            // 
            // discardToolStripMenuItem
            // 
            discardToolStripMenuItem.Name = "discardToolStripMenuItem";
            discardToolStripMenuItem.Size = new Size(180, 22);
            discardToolStripMenuItem.Text = "Discard";
            discardToolStripMenuItem.Click += discardToolStripMenuItem_Click;
            // 
            // addProductToolStripMenuItem
            // 
            addProductToolStripMenuItem.Name = "addProductToolStripMenuItem";
            addProductToolStripMenuItem.Size = new Size(180, 22);
            addProductToolStripMenuItem.Text = "Add";
            addProductToolStripMenuItem.Click += addProductToolStripMenuItem_Click;
            // 
            // removeToolStripMenuItem
            // 
            removeToolStripMenuItem.Name = "removeToolStripMenuItem";
            removeToolStripMenuItem.Size = new Size(180, 22);
            removeToolStripMenuItem.Text = "Remove selected";
            removeToolStripMenuItem.Click += removeToolStripMenuItem_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 482);
            Controls.Add(statusStrip);
            Controls.Add(labelDatabaseStatus);
            Controls.Add(labelChangeSummary);
            Controls.Add(groupBoxProductDetails);
            Controls.Add(buttonDiscardChanges);
            Controls.Add(buttonSaveChanges);
            Controls.Add(buttonRefresh);
            Controls.Add(buttonDelete);
            Controls.Add(buttonAdd);
            Controls.Add(dataGridViewProducts);
            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;
            Name = "MainForm";
            Text = "Basic DB Manager - Product Management";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            Shown += MainForm_Shown;
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewProducts).EndInit();
            contextMenuStripProducts.ResumeLayout(false);
            groupBoxProductDetails.ResumeLayout(false);
            groupBoxProductDetails.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewProducts;
        private Button buttonAdd;
        private Button buttonDelete;
        private Button buttonRefresh;
        private TextBox textBoxName;
        private TextBox textBoxDescription;
        private TextBox textBoxPrice;
        private TextBox textBoxStock;
        private Label labelName;
        private Label labelDescription;
        private Label labelPrice;
        private Label labelStock;
        private GroupBox groupBoxProductDetails;
        private Button buttonSave;
        private Button buttonCancel;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusLabel;
        private ComboBox comboBoxCategory;
        private Label labelCategory;
        private Button buttonSaveChanges;
        private Button buttonDiscardChanges;
        private Button buttonAddCategory;
        private ContextMenuStrip contextMenuStripProducts;
        private ToolStripMenuItem deleteToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem addToolStripMenuItem;
        private Label labelChangeSummary;
        private Label labelDatabaseStatus;
        private MenuStrip menuStrip;
        private ToolStripMenuItem connectionToolStripMenuItem;
        private ToolStripMenuItem tableToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private ToolStripMenuItem commitToolStripMenuItem;
        private ToolStripMenuItem discardToolStripMenuItem;
        private ToolStripMenuItem addProductToolStripMenuItem;
        private ToolStripMenuItem removeToolStripMenuItem;
    }
}
