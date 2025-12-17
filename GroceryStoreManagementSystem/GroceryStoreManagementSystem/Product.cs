using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace GroceryStoreManagementSystem
{
    public partial class Product : Form
    {
        public Product()
        {
            InitializeComponent();
        }


        SqlConnection con = new SqlConnection("Data Source=LAPTOP-SIHVF0GN;Initial Catalog=GroceryStore;Integrated Security=True");



        private void buttonSellerFP_Click_1(object sender, EventArgs e)
        {
            Seller slr = new Seller();
            slr.Show();
            this.Hide();
        }

        private void buttonCategoryFP_Click_1(object sender, EventArgs e)
        {
            Category cat = new Category();
            cat.Show();
            this.Hide();
        }

        private void buttonSellingFP_Click_1(object sender, EventArgs e)
        {
            SellingForm sli = new SellingForm();
            sli.Show();
            this.Hide();
        }

        private void buttonAddFP_Click(object sender, EventArgs e)
        {
            try
            {
               /* SqlCommand cmd = new SqlCommand("insert into Product values('" + this.textBoxIDFP.Text + "','" + this.textBoxNameFP.Text + "'," + this.textBoxQuantityFP.Text + "," + this.textBoxPriceFP.Text + ",'" + this.comboBoxCategoryFP.Text + "')", con);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Data is saved successfully.");*/


                SqlCommand cmd = new SqlCommand("insert into Product values('" + this.textBoxIDFP.Text + "','" + this.textBoxNameFP.Text + "'," + this.textBoxQuantityFP.Text + "," + this.textBoxPriceFP.Text + ",'" + this.comboBoxCategoryFP.Text + "')", con);

                con.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show("Data is saved successfully.");

            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured: " + exc.Message);
            }

            con.Close();

           
        }

        private void buttonUpdateFP_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Are you sure to update?", "Update document!", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    DataSet ds = new DataSet();
                    SqlDataAdapter da = new SqlDataAdapter("update Product set Product_Name = '" + textBoxNameFP.Text + "', Quantity = " + textBoxQuantityFP.Text + ", Price = " + textBoxPriceFP.Text + ", Catagory = '" + comboBoxCategoryFP.Text + "' where Product_ID = '" + textBoxIDFP.Text + "'", con);
                    da.Fill(ds, "tbl");

                  //  MessageBox.Show("Data is updated successfully.");
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured: " + exc.Message);
            }
        }

        private void buttonDeleteFP_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Are you sure to delete?" , "Delete document!" , MessageBoxButtons.YesNo) == DialogResult.Yes) {
                    DataSet ds = new DataSet();
                    SqlDataAdapter da = new SqlDataAdapter("delete from Product where Product_ID = '" + textBoxIDFP.Text + "'", con);
                    da.Fill(ds, "tbl");

                   // MessageBox.Show("Data is deleted successfully.");
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured: " + exc.Message);
            }
        }

        private void buttonViewFP_Click(object sender, EventArgs e)
        {
            try {
            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter("select * from Product order by Product_ID", con);
            da.Fill(ds, "tbl");

            dataGridViewProduct.DataSource = ds.Tables[0];
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured: " + exc.Message);
            }
        }

        private void buttonXProductForm_Click(object sender, EventArgs e)
        {
            this.buttonXProductForm.ForeColor = Color.Red;
            Application.Exit();
        }

        private void dataGridViewProduct_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
            
                dataGridViewProduct.CurrentRow.Selected = true;

                textBoxIDFP.Text = dataGridViewProduct.Rows[e.RowIndex].Cells["Product_ID"].FormattedValue.ToString();
                textBoxNameFP.Text = dataGridViewProduct.Rows[e.RowIndex].Cells["Product_Name"].FormattedValue.ToString();
                textBoxQuantityFP.Text = dataGridViewProduct.Rows[e.RowIndex].Cells["Quantity"].FormattedValue.ToString();
                textBoxPriceFP.Text = dataGridViewProduct.Rows[e.RowIndex].Cells["Price"].FormattedValue.ToString();
                comboBoxCategoryFP.Text = dataGridViewProduct.Rows[e.RowIndex].Cells["Catagory"].FormattedValue.ToString();
              

            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured: " + exc.Message);
            }
        }

    }
}
