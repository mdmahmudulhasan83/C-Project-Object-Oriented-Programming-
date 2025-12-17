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
    public partial class Seller : Form
    {
        public Seller()
        {
            InitializeComponent();
        }


        SqlConnection con = new SqlConnection("Data Source=LAPTOP-SIHVF0GN;Initial Catalog=GroceryStore;Integrated Security=True");




        /*private void buttonSearchFSLR_Click(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter("select * from Seller where name = '" + textBoxName.Text + "'", con);
            da.Fill(ds, "tbl");

            dataGridViewFSLR.DataSource = ds.Tables[0];
        }*/




        //
        //

        private void buttonProductFSLR_Click_1(object sender, EventArgs e)
        {
            Product pro = new Product();
            pro.Show();
            this.Hide();
        }

        private void buttonCategoryFSLR_Click_1(object sender, EventArgs e)
        {
            Category cat = new Category();
            cat.Show();
            this.Hide();
        }

        private void buttonSellingFSLR_Click_1(object sender, EventArgs e)
        {
            SellingForm sli = new SellingForm();
            sli.Show();
            this.Hide();
        }

        private void buttonAddFSLR_Click_1(object sender, EventArgs e)
        {
            try
            {
            SqlCommand cmd = new SqlCommand("insert into Seller values('" + textBoxIDFSLR.Text + "','" + textBoxNameFSLR.Text + "'," + textBoxAgeFSLR.Text + ",'" + textBoxPhoneFSLR.Text + "','" + textBoxDesignationFSLR.Text + "','" + textBoxPasswordFSLR.Text + "')", con);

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

        private void buttonUpdateFSLR_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Are you sure to update?", "Update document!", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    DataSet ds = new DataSet();
                    SqlDataAdapter da = new SqlDataAdapter("update Seller set Name = '" + textBoxNameFSLR.Text + "', Age = " + textBoxAgeFSLR.Text + ", Phone = '" + textBoxPhoneFSLR.Text + "', Designation = '" + textBoxDesignationFSLR.Text + "', Pasword = '" + textBoxPasswordFSLR.Text + "' where Seller_ID = '" + textBoxIDFSLR.Text + "'", con);
                    da.Fill(ds, "tbl");

                    // MessageBox.Show("Data is pdated successfully.");
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured: " + exc.Message);
            }
        }

        private void buttonDeleteFSLR_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Are you sure to delete?", "Delete document!", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    DataSet ds = new DataSet();
                    SqlDataAdapter da = new SqlDataAdapter("delete from Seller where Seller_ID = '" + textBoxIDFSLR.Text + "'", con);
                    da.Fill(ds, "tbl");

                  //  MessageBox.Show("Data is deleted successfully.");
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured: " + exc.Message);
            }
        }

        private void buttonViewFSLR_Click_1(object sender, EventArgs e)
        {
            try
            {
            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter("select * from Seller", con);
            da.Fill(ds, "tbl");

            dataGridViewFSLR.DataSource = ds.Tables[0];
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured: " + exc.Message);
            }
        }

        private void buttonXSellerForm_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void dataGridViewFSLR_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
            dataGridViewFSLR.CurrentRow.Selected = true;

                this.textBoxIDFSLR.Text = dataGridViewFSLR.Rows[e.RowIndex].Cells["Seller_ID"].FormattedValue.ToString();
                this.textBoxNameFSLR.Text = dataGridViewFSLR.Rows[e.RowIndex].Cells["Name"].FormattedValue.ToString();
                this.textBoxAgeFSLR.Text = dataGridViewFSLR.Rows[e.RowIndex].Cells["Age"].FormattedValue.ToString();
                this.textBoxPhoneFSLR.Text = dataGridViewFSLR.Rows[e.RowIndex].Cells["Phone"].FormattedValue.ToString();
                this.textBoxDesignationFSLR.Text = dataGridViewFSLR.Rows[e.RowIndex].Cells["Designation"].FormattedValue.ToString();
                this.textBoxPasswordFSLR.Text = dataGridViewFSLR.Rows[e.RowIndex].Cells["Pasword"].FormattedValue.ToString();

            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured: " + exc.Message);
            }
        }


    }
}
