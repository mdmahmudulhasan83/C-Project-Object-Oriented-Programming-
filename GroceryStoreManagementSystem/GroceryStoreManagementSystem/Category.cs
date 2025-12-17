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
    public partial class Category : Form
    {
        public Category()
        {
            InitializeComponent();
        }


        SqlConnection con = new SqlConnection("Data Source=LAPTOP-SIHVF0GN;Initial Catalog=GroceryStore;Integrated Security=True");






        private void buttonSellerFC_Click_1(object sender, EventArgs e)
        {
            Seller slr = new Seller();
            slr.Show();
            this.Hide();
        }

        private void buttonProductFC_Click_1(object sender, EventArgs e)
        {
            Product pro = new Product();
            pro.Show();
            this.Hide();
        }

        private void buttonSellingFC_Click_1(object sender, EventArgs e)
        {
            SellingForm sli = new SellingForm();
            sli.Show();
            this.Hide();
        }

        private void buttonUpdateFC_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Are you sure to update?", "Update document!", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    DataSet ds = new DataSet();
                    SqlDataAdapter da = new SqlDataAdapter("update Category set Name = '" + textBoxNameFC.Text + "', Description = '" + textBoxDescriptionFC.Text + "' where Category_ID = " + textBoxIDFC.Text + "", con);
                    da.Fill(ds, "tbl");

                
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured: " + exc.Message);
            }
        }

        private void buttonAddFC_Click_1(object sender, EventArgs e)
        {
            try
            {
            SqlCommand cmd = new SqlCommand("insert into Category values('" + textBoxIDFC.Text + "','" + textBoxNameFC.Text + "','" + textBoxDescriptionFC.Text + "')", con);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Data is saved successfully.");
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured: " + exc.Message);
            }
        }

        private void buttonViewFC_Click_1(object sender, EventArgs e)
        {
            try
            {
            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter("select * from Category", con);
            da.Fill(ds, "tbl");

            dataGridViewFC.DataSource = ds.Tables[0];
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured: " + exc.Message);
            }
        }

        private void buttonDeleteFC_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Are you sure to delete?", "Delete document!", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    DataSet ds = new DataSet();
                    SqlDataAdapter da = new SqlDataAdapter("delete from Category where Category_ID = '" + textBoxIDFC.Text + "'", con);
                    da.Fill(ds, "tbl");

                 
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured: " + exc.Message);
            }
        }

        private void buttonXCategoryForm_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void dataGridViewFC_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                dataGridViewFC.CurrentRow.Selected = true;

                textBoxIDFC.Text = dataGridViewFC.Rows[e.RowIndex].Cells["Category_ID"].FormattedValue.ToString();
                textBoxNameFC.Text = dataGridViewFC.Rows[e.RowIndex].Cells["Name"].FormattedValue.ToString();
                textBoxDescriptionFC.Text = dataGridViewFC.Rows[e.RowIndex].Cells["Description"].FormattedValue.ToString();
            }
            catch(Exception exc)
            {
                MessageBox.Show("An error has occured: " + exc.Message);
            }
            

        }
    }
}
