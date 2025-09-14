namespace MiniPOS
{
    partial class FrmSales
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
            cboProductName = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtQty = new TextBox();
            txtPrice = new TextBox();
            txtTotalAmount = new TextBox();
            btnCancel = new Button();
            btnAdd = new Button();
            btnSave = new Button();
            dgvSales = new DataGridView();
            colID = new DataGridViewTextBoxColumn();
            colProductName = new DataGridViewTextBoxColumn();
            colQty = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvSales).BeginInit();
            SuspendLayout();
            // 
            // cboProductName
            // 
            cboProductName.FormattingEnabled = true;
            cboProductName.Location = new Point(44, 46);
            cboProductName.Name = "cboProductName";
            cboProductName.Size = new Size(228, 28);
            cboProductName.TabIndex = 0;
            cboProductName.SelectedIndexChanged += cboProductName_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(44, 77);
            label1.Name = "label1";
            label1.Size = new Size(65, 20);
            label1.TabIndex = 1;
            label1.Text = "Quantity";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(44, 130);
            label2.Name = "label2";
            label2.Size = new Size(41, 20);
            label2.TabIndex = 2;
            label2.Text = "Price";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(653, 288);
            label3.Name = "label3";
            label3.Size = new Size(99, 20);
            label3.TabIndex = 3;
            label3.Text = "Total Amount";
            // 
            // txtQty
            // 
            txtQty.Location = new Point(44, 100);
            txtQty.Name = "txtQty";
            txtQty.Size = new Size(228, 27);
            txtQty.TabIndex = 4;
            txtQty.TextAlign = HorizontalAlignment.Right;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(44, 153);
            txtPrice.Name = "txtPrice";
            txtPrice.ReadOnly = true;
            txtPrice.Size = new Size(228, 27);
            txtPrice.TabIndex = 5;
            txtPrice.TextAlign = HorizontalAlignment.Right;
            txtPrice.KeyPress += txtPrice_KeyPress;
            // 
            // txtTotalAmount
            // 
            txtTotalAmount.Location = new Point(308, 311);
            txtTotalAmount.Name = "txtTotalAmount";
            txtTotalAmount.Size = new Size(444, 27);
            txtTotalAmount.TabIndex = 6;
            txtTotalAmount.TextAlign = HorizontalAlignment.Right;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(44, 186);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 29);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "&Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += button1_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(178, 186);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "&Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(658, 356);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 9;
            btnSave.Text = "&Save";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // dgvSales
            // 
            dgvSales.AllowUserToAddRows = false;
            dgvSales.AllowUserToDeleteRows = false;
            dgvSales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSales.Columns.AddRange(new DataGridViewColumn[] { colID, colProductName, colQty, colPrice });
            dgvSales.Location = new Point(289, 23);
            dgvSales.Name = "dgvSales";
            dgvSales.ReadOnly = true;
            dgvSales.RowHeadersWidth = 51;
            dgvSales.Size = new Size(499, 251);
            dgvSales.TabIndex = 10;
            // 
            // colID
            // 
            colID.DataPropertyName = "ID";
            colID.HeaderText = "ID";
            colID.MinimumWidth = 6;
            colID.Name = "colID";
            colID.ReadOnly = true;
            colID.Width = 125;
            // 
            // colProductName
            // 
            colProductName.DataPropertyName = "ProductName";
            colProductName.HeaderText = "Product Name";
            colProductName.MinimumWidth = 6;
            colProductName.Name = "colProductName";
            colProductName.ReadOnly = true;
            colProductName.Width = 125;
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
            // colPrice
            // 
            colPrice.DataPropertyName = "Price";
            colPrice.HeaderText = "Price";
            colPrice.MinimumWidth = 6;
            colPrice.Name = "colPrice";
            colPrice.ReadOnly = true;
            colPrice.Width = 125;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(44, 23);
            label4.Name = "label4";
            label4.Size = new Size(104, 20);
            label4.TabIndex = 11;
            label4.Text = "Product Name";
            // 
            // FrmSales
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(dgvSales);
            Controls.Add(btnSave);
            Controls.Add(btnAdd);
            Controls.Add(btnCancel);
            Controls.Add(txtTotalAmount);
            Controls.Add(txtPrice);
            Controls.Add(txtQty);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cboProductName);
            Name = "FrmSales";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sales";
            Load += FrmSales_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSales).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cboProductName;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtQty;
        private TextBox txtPrice;
        private TextBox txtTotalAmount;
        private Button btnCancel;
        private Button btnAdd;
        private Button btnSave;
        private DataGridView dgvSales;
        private Label label4;
        private DataGridViewTextBoxColumn colID;
        private DataGridViewTextBoxColumn colProductName;
        private DataGridViewTextBoxColumn colQty;
        private DataGridViewTextBoxColumn colPrice;
    }
}