using Azure.Core;
using Dapper;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniPOS
{
    public partial class FrmProduct : Form
    {
        string productID = null;
        
        public FrmProduct()
        {
            InitializeComponent();
            dgvData.AutoGenerateColumns = false;
            btnUpdate.Visible = false;
            btnSave.Visible = true;

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bool result = CheckValidation();
            if (result is false) return;
            Save();
            MessageBox.Show("Saving Successful");


        }
        private void Save()
        {
            Productdto dto = new Productdto()
            {
                ID = Guid.NewGuid().ToString(),
                ProductCode = txtCode.Text,
                ProductName = txtName.Text,
                Price = Convert.ToDecimal(txtPrice.Text),
                Quantity = Convert.ToInt32(txtQty.Text),
                DeleteFlag = false
            };
            using (IDbConnection conn = new SqlConnection(AppSetting.ConnectionStringBuilder.ConnectionString))
            {
                string query = @"INSERT INTO [dbo].[tbl_Product]
           ([ID]
           ,[ProductCode]
           ,[ProductName]
           ,[Price]
           ,[Quantity]
           ,[DeleteFlag])
     VALUES
           (@ID
           ,@ProductCode
           ,@ProductName
           ,@Price
           ,@Quantity
           ,@DeleteFlag)";
                conn.Open();
                conn.Execute(query, dto);

            }
            BindingData();
            Clear();

        }
        private void Clear()
        {
            txtCode.Clear();
            txtName.Clear();
            txtPrice.Clear();
            txtQty.Clear();
            txtCode.Focus();
        }
        private bool CheckValidation()
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text))
            {
                MessageBox.Show("Need to fill Product Code", "Require to fill", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCode.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Need to fill Product Name", "Require to fill", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                MessageBox.Show("Need to fill Price", "Require to fill", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
                return false;
            }
            // ✅ Check if numeric (decimal for Price)
            if (!decimal.TryParse(txtPrice.Text, out _))
            {
                MessageBox.Show("Price must be a valid number", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtQty.Text))
            {
                MessageBox.Show("Need to fill Quantity", "Require to fill", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQty.Focus();
                return false;
            }
            // ✅ Check if numeric (int for Quantity)
            if (!int.TryParse(txtQty.Text, out _))
            {
                MessageBox.Show("Quantity must be a valid integer", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQty.Focus();
                return false;
            }

            return true;
        }


        private void FrmProduct_Load(object sender, EventArgs e)
        {
            BindingData();
        }
        private void BindingData()
        {
            using (IDbConnection conn = new SqlConnection(AppSetting.ConnectionStringBuilder.ConnectionString))
            {
                conn.Open();
                List<Productdto> lst = conn.Query<Productdto>("Select * from tbl_Product where DeleteFlag = 0").ToList();
                dgvData.DataSource = lst;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            using (IDbConnection conn = new SqlConnection(AppSetting.ConnectionStringBuilder.ConnectionString))
            {
                conn.Open();
                List<Productdto> lst = conn.Query<Productdto>("Select * from tbl_Product").ToList();
                dgvData.DataSource = lst;
            }
        }

        private void dgvData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {    //Update
            if (e.RowIndex == -1) return;
            if (e.ColumnIndex == 0 && e.RowIndex >= 0)
            {
                string id = dgvData.Rows[e.RowIndex].Cells["colID"].Value.ToString();
                using (IDbConnection conn = new SqlConnection(AppSetting.ConnectionStringBuilder.ConnectionString))
                {
                    string query = "Select * from tbl_Product where ID = @ID";
                    conn.Open();
                    Productdto item = conn.QueryFirstOrDefault<Productdto>(query, new { ID = id })!;
                    if (item is null)
                    {
                        MessageBox.Show("Product Not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        BindingData();
                        return;
                    }
                    productID = id;
                    txtCode.Text = item.ProductCode;
                    txtName.Text = item.ProductName;
                    txtPrice.Text = Convert.ToString(item.Price);
                    txtQty.Text = Convert.ToString(item.Quantity);
                    
                }
                btnUpdate.Visible = true;
                btnSave.Visible = false;


            }
            //Delete
            if (e.ColumnIndex == 1 && e.RowIndex >= 0)
            {  DialogResult diaresult = MessageBox.Show("Are you sure you want to delete this?","Delete",MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (diaresult == DialogResult.No) return;
                string id = dgvData.Rows[e.RowIndex].Cells["colID"].Value.ToString();
                using (IDbConnection conn = new SqlConnection(AppSetting.ConnectionStringBuilder.ConnectionString))
                {
                    string query = "Select * from tbl_Product where ID = @ID";
                    conn.Open();
                    Productdto item = conn.QueryFirstOrDefault<Productdto>(query, new { ID = id })!;
                    if (item is null)
                    {
                        MessageBox.Show("Product Not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        BindingData();
                        return;
                    }
                    string deletequery = @"UPDATE [dbo].[tbl_Product]
                 SET DeleteFlag = 1
                 WHERE ID = @ID";

                    int result = conn.Execute(deletequery, new { ID = id });
                    string message = result > 0 ? "Delete success" : "Delete Failed";
                    MessageBox.Show(message);
                    BindingData();
                    Clear();



                }
                

            }

        }
        private bool Update()
        {
            CheckValidation();
            bool check = CheckValidation();
            if (check is false) return false;
            Productdto dto = new Productdto()
            {
                ID = productID,
                ProductCode = txtCode.Text,
                ProductName = txtName.Text,
                Price = Convert.ToDecimal(txtPrice.Text),
                Quantity = Convert.ToInt32(txtQty.Text),
                
            };
            
            using (IDbConnection conn = new SqlConnection(AppSetting.ConnectionStringBuilder.ConnectionString))
            {
                string query = @"UPDATE [dbo].[tbl_Product]
                 SET ProductCode = @ProductCode,
                     ProductName = @ProductName, 
                     Price = @Price, 
                     Quantity = @Quantity
                 WHERE ID = @ID";

                conn.Open();
               int result= conn.Execute(query, dto);
                string message = result > 0 ? "Update success" : "Update Failed";
                MessageBox.Show(message);

            }
            BindingData();
            Clear();
            return true;

         
        }
      
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            bool result = Update();
            if (result is false) return;
            btnUpdate.Visible = false;
            btnSave.Visible = true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            btnUpdate.Visible = false;
            btnSave.Visible = true;
            Clear();
        }
    }
}
