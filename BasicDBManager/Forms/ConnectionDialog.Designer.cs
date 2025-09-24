namespace BasicDBManager.Forms
{
    partial class ConnectionDialog
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelServer = new Label();
            textBoxServer = new TextBox();
            labelUsername = new Label();
            textBoxUsername = new TextBox();
            labelPassword = new Label();
            textBoxPassword = new TextBox();
            labelDatabase = new Label();
            textBoxDatabase = new TextBox();
            buttonOK = new Button();
            buttonCancel = new Button();
            buttonTestConnection = new Button();
            groupBoxConnection = new GroupBox();
            groupBoxSchemaInfo = new GroupBox();
            labelSchemaInfo = new Label();
            groupBoxConnection.SuspendLayout();
            groupBoxSchemaInfo.SuspendLayout();
            SuspendLayout();
            // 
            // labelServer
            // 
            labelServer.AutoSize = true;
            labelServer.Location = new Point(6, 25);
            labelServer.Name = "labelServer";
            labelServer.Size = new Size(91, 15);
            labelServer.TabIndex = 0;
            labelServer.Text = "Server Address:";
            // 
            // textBoxServer
            // 
            textBoxServer.Location = new Point(6, 43);
            textBoxServer.Name = "textBoxServer";
            textBoxServer.Size = new Size(300, 23);
            textBoxServer.TabIndex = 1;
            textBoxServer.Text = "localhost";
            // 
            // labelUsername
            // 
            labelUsername.AutoSize = true;
            labelUsername.Location = new Point(6, 75);
            labelUsername.Name = "labelUsername";
            labelUsername.Size = new Size(63, 15);
            labelUsername.TabIndex = 2;
            labelUsername.Text = "Username:";
            // 
            // textBoxUsername
            // 
            textBoxUsername.Location = new Point(6, 93);
            textBoxUsername.Name = "textBoxUsername";
            textBoxUsername.Size = new Size(300, 23);
            textBoxUsername.TabIndex = 3;
            textBoxUsername.Text = "sa";
            // 
            // labelPassword
            // 
            labelPassword.AutoSize = true;
            labelPassword.Location = new Point(6, 125);
            labelPassword.Name = "labelPassword";
            labelPassword.Size = new Size(60, 15);
            labelPassword.TabIndex = 4;
            labelPassword.Text = "Password:";
            // 
            // textBoxPassword
            // 
            textBoxPassword.Location = new Point(6, 143);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.Size = new Size(300, 23);
            textBoxPassword.TabIndex = 5;
            textBoxPassword.UseSystemPasswordChar = true;
            // 
            // labelDatabase
            // 
            labelDatabase.AutoSize = true;
            labelDatabase.Location = new Point(6, 175);
            labelDatabase.Name = "labelDatabase";
            labelDatabase.Size = new Size(58, 15);
            labelDatabase.TabIndex = 6;
            labelDatabase.Text = "Database:";
            // 
            // textBoxDatabase
            // 
            textBoxDatabase.Location = new Point(6, 193);
            textBoxDatabase.Name = "textBoxDatabase";
            textBoxDatabase.Size = new Size(300, 23);
            textBoxDatabase.TabIndex = 7;
            textBoxDatabase.Text = "ShopDB";
            // 
            // buttonOK
            // 
            buttonOK.Location = new Point(150, 420);
            buttonOK.Name = "buttonOK";
            buttonOK.Size = new Size(75, 23);
            buttonOK.TabIndex = 9;
            buttonOK.Text = "Connect";
            buttonOK.UseVisualStyleBackColor = true;
            buttonOK.Click += buttonOK_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(231, 420);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(75, 23);
            buttonCancel.TabIndex = 10;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // buttonTestConnection
            // 
            buttonTestConnection.Location = new Point(12, 420);
            buttonTestConnection.Name = "buttonTestConnection";
            buttonTestConnection.Size = new Size(100, 23);
            buttonTestConnection.TabIndex = 8;
            buttonTestConnection.Text = "Test Connection";
            buttonTestConnection.UseVisualStyleBackColor = true;
            buttonTestConnection.Click += buttonTestConnection_Click;
            // 
            // groupBoxConnection
            // 
            groupBoxConnection.Controls.Add(labelServer);
            groupBoxConnection.Controls.Add(textBoxServer);
            groupBoxConnection.Controls.Add(labelUsername);
            groupBoxConnection.Controls.Add(textBoxUsername);
            groupBoxConnection.Controls.Add(labelPassword);
            groupBoxConnection.Controls.Add(textBoxPassword);
            groupBoxConnection.Controls.Add(labelDatabase);
            groupBoxConnection.Controls.Add(textBoxDatabase);
            groupBoxConnection.Location = new Point(12, 12);
            groupBoxConnection.Name = "groupBoxConnection";
            groupBoxConnection.Size = new Size(318, 230);
            groupBoxConnection.TabIndex = 0;
            groupBoxConnection.TabStop = false;
            groupBoxConnection.Text = "Database Connection";
            // 
            // groupBoxSchemaInfo
            // 
            groupBoxSchemaInfo.Controls.Add(labelSchemaInfo);
            groupBoxSchemaInfo.Location = new Point(12, 248);
            groupBoxSchemaInfo.Name = "groupBoxSchemaInfo";
            groupBoxSchemaInfo.Size = new Size(318, 160);
            groupBoxSchemaInfo.TabIndex = 11;
            groupBoxSchemaInfo.TabStop = false;
            groupBoxSchemaInfo.Text = "Required Database Schema";
            // 
            // labelSchemaInfo
            // 
            labelSchemaInfo.Location = new Point(6, 19);
            labelSchemaInfo.Name = "labelSchemaInfo";
            labelSchemaInfo.Size = new Size(306, 135);
            labelSchemaInfo.TabIndex = 0;
            labelSchemaInfo.Text = "The database must contain the following tables:\r\n\r\n• Products (ProductId, ProductName, Description, Price, StockQuantity, CreatedAt)\r\n• Categories (CategoryId, CategoryName, CreatedAt)\r\n• ProductCategories (ProductId, CategoryId)\r\n\r\nThe connection test will verify that these tables exist with the correct structure.";
            // 
            // ConnectionDialog
            // 
            AcceptButton = buttonOK;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = buttonCancel;
            ClientSize = new Size(342, 455);
            Controls.Add(groupBoxSchemaInfo);
            Controls.Add(groupBoxConnection);
            Controls.Add(buttonTestConnection);
            Controls.Add(buttonCancel);
            Controls.Add(buttonOK);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ConnectionDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Database Connection";
            groupBoxConnection.ResumeLayout(false);
            groupBoxConnection.PerformLayout();
            groupBoxSchemaInfo.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label labelServer;
        private TextBox textBoxServer;
        private Label labelUsername;
        private TextBox textBoxUsername;
        private Label labelPassword;
        private TextBox textBoxPassword;
        private Label labelDatabase;
        private TextBox textBoxDatabase;
        private Button buttonOK;
        private Button buttonCancel;
        private Button buttonTestConnection;
        private GroupBox groupBoxConnection;
        private GroupBox groupBoxSchemaInfo;
        private Label labelSchemaInfo;
    }
}
