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
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }


        private void buttonLogIn_Click(object sender, EventArgs e)
        {
            try
            {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-SIHVF0GN;Initial Catalog=GroceryStore;Integrated Security=True");
            con.Open();
            SqlCommand com = new SqlCommand("select * from Seller where Seller_ID = '" + this.textBoxUsername.Text + "' and Pasword = '" + this.textBoxPassword.Text + "'", con);
            SqlDataAdapter da = new SqlDataAdapter(com);
            DataSet ds = new DataSet();
            da.Fill(ds);


            if (ds.Tables[0].Rows.Count == 1)
            {
              
                if (ds.Tables[0].Rows[0][0].ToString() == "GMS-1")
                {
                    Product pro = new Product();
                    pro.Visible = true;
                    this.Visible = false;
                }
                else
                {
                    SellingForm sli = new SellingForm();
                    sli.Visible = true;
                    this.Visible = false;
                }
            }
            else
            {
                MessageBox.Show("Invalid Log in info!");
            }

            con.Close();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured: " + exc.Message);
            }
        }

        private void checkBoxLoginPassword_CheckedChanged_1(object sender, EventArgs e)
        {
            if (this.checkBoxLoginPassword.Checked == true)
                this.textBoxPassword.UseSystemPasswordChar = false;
            else
                this.textBoxPassword.UseSystemPasswordChar = true;
        }

        private void button_X_Click_1(object sender, EventArgs e)
        {
            this.button_X.ForeColor = Color.Red;
            Application.Exit(); ;
        }
    }
}
