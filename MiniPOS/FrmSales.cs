using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniPOS
{
    public partial class FrmSales : Form
    {
        public FrmSales()
        {
            InitializeComponent();
            dgvSales.AutoGenerateColumns = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void FrmSales_Load(object sender, EventArgs e)
        {
            BindingData();
        }
        public void BindingData()
        {
            using (IDbConnection db = new SqlConnection(AppSetting.ConnectionStringBuilder.ConnectionString))
            {
                var lst = db.Query<Productdto>("select * from tbl_Product where DeleteFlag = 0").ToList();
                lst.Insert(0, new Productdto
                {
                    ID = "0",
                    ProductName = "---Select One---"
                });
                cboProductName.SelectedIndexChanged -= cboProductName_SelectedIndexChanged;
                cboProductName.DataSource = lst;
                cboProductName.DisplayMember = "ProductName";
                cboProductName.ValueMember = "ID";
                cboProductName.SelectedIndexChanged += cboProductName_SelectedIndexChanged;
            }
        }

        private void cboProductName_SelectedIndexChanged(object sender, EventArgs e)
        {
            string id = cboProductName.SelectedValue.ToString();
            using IDbConnection db = new SqlConnection(AppSetting.ConnectionStringBuilder.ConnectionString);
            var parameter = new { ID = id };
            var item = db.Query<Productdto>("select * from tbl_Product where DeleteFlag = 0 and ID = @ID", parameter).FirstOrDefault();
            if (item is null) return;
            txtPrice.Text = item.Price.ToString();
            txtQty.Focus();
            

        }

        private void txtPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
            else if (e.KeyChar == (char)Keys.Back)
            {
                e.Handled = false;
            }
            else if (e.KeyChar == (char)Keys.Delete)
            {
                e.Handled = false;
            }

        }

        List<Productdto> Product { get; set; } = new List<Productdto>();
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string id = cboProductName.SelectedValue.ToString();
            string name = cboProductName.Text;
            decimal price = Convert.ToDecimal(txtPrice.Text);
            int quantity = Convert.ToInt32(txtQty.Text);

            var item = Product.FirstOrDefault(x=> x.ID == id);
            if (item is null)
            {
                Product.Add(new Productdto
                {
                    ID = id,
                    ProductName = name,
                    Price = price,
                    Quantity = quantity,
                });
            }
            else
            {
                item.Quantity += quantity;
            }


                dgvSales.DataSource = null;
            dgvSales.DataSource = Product;
            txtTotalAmount.Text = Product.Sum(x=>x.Quantity *  x.Price).ToString();
            cboProductName.SelectedIndex = 0;
            txtPrice.Clear();
            txtQty.Clear();
           
                
            }
        }
    }

