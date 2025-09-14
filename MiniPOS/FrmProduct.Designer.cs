namespace MiniPOS
{
    partial class FrmProduct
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
            lbCode = new Label();
            lbName = new Label();
            lbQty = new Label();
            lbPrice = new Label();
            txtCode = new TextBox();
            txtName = new TextBox();
            txtQty = new TextBox();
            txtPrice = new TextBox();
            btnCancel = new Button();
            btnSave = new Button();
            dgvData = new DataGridView();
            btnRefresh = new Button();
            btnUpdate = new Button();
            colEdit = new DataGridViewButtonColumn();
            colDelete = new DataGridViewButtonColumn();
            colID = new DataGridViewTextBoxColumn();
            colCode = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            colQty = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            SuspendLayout();
            // 
            // lbCode
            // 
            lbCode.AutoSize = true;
            lbCode.Location = new Point(161, 26);
            lbCode.Name = "lbCode";
            lbCode.Size = new Size(99, 20);
            lbCode.TabIndex = 0;
            lbCode.Text = "Product Code";
            // 
            // lbName
            // 
            lbName.AutoSize = true;
            lbName.Location = new Point(156, 59);
            lbName.Name = "lbName";
            lbName.Size = new Size(104, 20);
            lbName.TabIndex = 1;
            lbName.Text = "Product Name";
            // 
            // lbQty
            // 
            lbQty.AutoSize = true;
            lbQty.Location = new Point(195, 92);
            lbQty.Name = "lbQty";
            lbQty.Size = new Size(65, 20);
            lbQty.TabIndex = 2;
            lbQty.Text = "Quantity";
            // 
            // lbPrice
            // 
            lbPrice.AutoSize = true;
            lbPrice.Location = new Point(219, 125);
            lbPrice.Name = "lbPrice";
            lbPrice.Size = new Size(41, 20);
            lbPrice.TabIndex = 3;
            lbPrice.Text = "Price";
            // 
            // txtCode
            // 
            txtCode.Location = new Point(266, 19);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(279, 27);
            txtCode.TabIndex = 4;
            // 
            // txtName
            // 
            txtName.Location = new Point(266, 52);
            txtName.Name = "txtName";
            txtName.Size = new Size(279, 27);
            txtName.TabIndex = 5;
            // 
            // txtQty
            // 
            txtQty.Location = new Point(266, 85);
            txtQty.Name = "txtQty";
            txtQty.Size = new Size(279, 27);
            txtQty.TabIndex = 6;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(266, 118);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(279, 27);
            txtPrice.TabIndex = 7;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(266, 151);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 29);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "&Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(366, 151);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 9;
            btnSave.Text = "&Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // dgvData
            // 
            dgvData.AllowUserToAddRows = false;
            dgvData.AllowUserToDeleteRows = false;
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.Columns.AddRange(new DataGridViewColumn[] { colEdit, colDelete, colID, colCode, colName, colPrice, colQty });
            dgvData.Location = new Point(12, 186);
            dgvData.Name = "dgvData";
            dgvData.ReadOnly = true;
            dgvData.RowHeadersWidth = 51;
            dgvData.Size = new Size(776, 252);
            dgvData.TabIndex = 10;
            dgvData.CellContentClick += dgvData_CellContentClick;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(466, 151);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(94, 29);
            btnRefresh.TabIndex = 11;
            btnRefresh.Text = "&Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(366, 151);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 12;
            btnUpdate.Text = "&Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // colEdit
            // 
            colEdit.HeaderText = "Edit";
            colEdit.MinimumWidth = 6;
            colEdit.Name = "colEdit";
            colEdit.ReadOnly = true;
            colEdit.Text = "Edit";
            colEdit.UseColumnTextForButtonValue = true;
            colEdit.Width = 125;
            // 
            // colDelete
            // 
            colDelete.HeaderText = "Delete";
            colDelete.MinimumWidth = 6;
            colDelete.Name = "colDelete";
            colDelete.ReadOnly = true;
            colDelete.Text = "Delete";
            colDelete.UseColumnTextForButtonValue = true;
            colDelete.Width = 125;
            // 
            // colID
            // 
            colID.DataPropertyName = "ID";
            colID.HeaderText = "ID";
            colID.MinimumWidth = 6;
            colID.Name = "colID";
            colID.ReadOnly = true;
            colID.Visible = false;
            colID.Width = 125;
            // 
            // colCode
            // 
            colCode.DataPropertyName = "ProductCode";
            colCode.HeaderText = "Product Code";
            colCode.MinimumWidth = 6;
            colCode.Name = "colCode";
            colCode.ReadOnly = true;
            colCode.Width = 125;
            // 
            // colName
            // 
            colName.DataPropertyName = "ProductName";
            colName.HeaderText = "Product Name";
            colName.MinimumWidth = 6;
            colName.Name = "colName";
            colName.ReadOnly = true;
            colName.Width = 125;
            // 
            // colPrice
            // 
            colPrice.DataPropertyName = "Price";
            colPrice.HeaderText = "Price";
            colPrice.MinimumWidth = 6;
            colPrice.Name = "colPrice";
            colPrice.ReadOnly = true;
            colPrice.Width = 125;
            // 
            // colQty
            // 
            colQty.DataPropertyName = "Quantity";
            colQty.HeaderText = "Quantity";
            colQty.MinimumWidth = 6;
            colQty.Name = "colQty";
            colQty.ReadOnly = true;
            colQty.Width = 125;
            // 
            // FrmProduct
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnUpdate);
            Controls.Add(btnRefresh);
            Controls.Add(dgvData);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Controls.Add(txtPrice);
            Controls.Add(txtQty);
            Controls.Add(txtName);
            Controls.Add(txtCode);
            Controls.Add(lbPrice);
            Controls.Add(lbQty);
            Controls.Add(lbName);
            Controls.Add(lbCode);
            Name = "FrmProduct";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmProduct";
            Load += FrmProduct_Load;
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbCode;
        private Label lbName;
        private Label lbQty;
        private Label lbPrice;
        private TextBox txtCode;
        private TextBox txtName;
        private TextBox txtQty;
        private TextBox txtPrice;
        private Button btnCancel;
        private Button btnSave;
        private DataGridView dgvData;
        private Button btnRefresh;
        private Button btnUpdate;
        private DataGridViewButtonColumn colEdit;
        private DataGridViewButtonColumn colDelete;
        private DataGridViewTextBoxColumn colID;
        private DataGridViewTextBoxColumn colCode;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colPrice;
        private DataGridViewTextBoxColumn colQty;
    }
}