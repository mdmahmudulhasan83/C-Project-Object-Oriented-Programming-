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
    public partial class SellingForm : Form
    {
        public SellingForm()
        {
            InitializeComponent();

        }

        int value2 = 0;

        private void buttonXFromSelling_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        SqlConnection con = new SqlConnection("Data Source=LAPTOP-SIHVF0GN;Initial Catalog=GroceryStore;Integrated Security=True");

        private void comboBoxCategoryFSLI_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter("Select Product_Name,Price from Product where Catagory = '"+this.comboBoxCategoryFSLI.Text+"'", con);
            da.Fill(ds, "tbl");
            dataGridViewNamePrice.DataSource = ds.Tables[0];
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured: " + exc.Message);
            }

        }

        private void buttonAddOrder_Click(object sender, EventArgs e)
        {
            try
            {
            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter("update Product set Quantity = "+textBoxRemains.Text+" where Product_Name = '"+textBoxName.Text+"'", con);
            da.Fill(ds, "tbl");



            //
            SqlCommand cmd = new SqlCommand("insert into AddOrder values('" + dateTimePicker1.Value.ToString() + "','" + textBoxName.Text + "'," + textBoxPrice.Text + "," + textBoxQuantity.Text + ","+textBoxTotal.Text+")", con);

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


        private void textBoxQuantity_TextChanged(object sender, EventArgs e)
        {
            try
            {

                SqlCommand com = new SqlCommand("select * from Product where Product_Name = '" + this.textBoxName.Text + "'", con);
                SqlDataAdapter da = new SqlDataAdapter(com);
                DataSet ds = new DataSet();
                da.Fill(ds);

                    int a = Convert.ToInt32(ds.Tables[0].Rows[0][2].ToString());
                    int b = Convert.ToInt32(textBoxQuantity.Text);

                    if (a < b)
                    {
                        MessageBox.Show("The foood is not available!");
                    }
                    else
                    {
                        //int value1 = Convert.ToInt32(ds.Tables[0].Rows[0][2].ToString());
                        value2 = a - b;                       //value1 - Convert.ToInt32(textBoxPrice.Text);
                        textBoxRemains.Text = value2.ToString();


                        if (textBoxQuantity.Text != "0")
                        {
                            int total = Convert.ToInt32(textBoxPrice.Text) * Convert.ToInt32(textBoxQuantity.Text);
                            textBoxTotal.Text = total.ToString();
                        }


                    }


                


            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured: " + exc.Message);
            }

        }

        private void buttonRefreshSelling_Click(object sender, EventArgs e)
        {
            try
            {
                DataSet ds = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter("select * from AddOrder", con);
                da.Fill(ds, "tbl");

                dataGridViewSelling.DataSource = ds.Tables[0];

            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured: " + exc.Message);
            }
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                DataSet ds = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter("select * from AddOrder where Selling_date = '" + dateTimePicker2.Value.ToString() + "'", con);
                da.Fill(ds, "tbl");

                dataGridViewSelling.DataSource = ds.Tables[0];
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured: " + exc.Message);
            }
        }

        private void dataGridViewNamePrice_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                dataGridViewNamePrice.CurrentRow.Selected = true;

                textBoxName.Text = dataGridViewNamePrice.Rows[e.RowIndex].Cells["Product_Name"].FormattedValue.ToString();
                textBoxPrice.Text = dataGridViewNamePrice.Rows[e.RowIndex].Cells["Price"].FormattedValue.ToString();

            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured: " + exc.Message);
            }
        }

        private void printDocumentSellings_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Bitmap bmap = new Bitmap(dataGridViewSelling.Width, dataGridViewSelling.Height);
            dataGridViewSelling.DrawToBitmap(bmap, new Rectangle(0, 0, dataGridViewSelling.Width, dataGridViewSelling.Height));
            e.Graphics.DrawImage(bmap, 120, 20);
        }

        private void buttonPrint_Click(object sender, EventArgs e)
        {
            printPreviewDialogSelling.Document = printDocumentSellings;
            printPreviewDialogSelling.PrintPreviewControl.Zoom = 1;
            printPreviewDialogSelling.ShowDialog();
        }
    }



   
    
}
