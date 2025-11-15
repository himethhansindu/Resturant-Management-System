using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace project_GAD
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void btn_login_user_Click(object sender, EventArgs e)
        {
            string cs = "Data Source = DESKTOP-4GK0UHU\\SQLEXPRESS02 ; Initial Catalog = Lion_Cafe ; Integrated Security = True";
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "SELECT * FROM Customer_Table WHERE User_Name = @un AND Passward = @pw";
           
            SqlCommand com = new SqlCommand(sql, con);
            com.Parameters.AddWithValue("@un", this.txt_un.Text);
            com.Parameters.AddWithValue("@pw", this.txt_pw_user_login.Text);

            SqlDataReader dr = com.ExecuteReader();
            if (dr.Read() == true)
            {
                Form5 ULInt = new Form5();
                ULInt.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or passward", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            con.Close();
        }

        private void btn_back_user_Click(object sender, EventArgs e)
        {
            Form lf = new Form1();
            lf.Show();
            this.Hide();
        }

        private void linkLabel_reg_ul_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            string cs = "Data Source = DESKTOP-4GK0UHU\\SQLEXPRESS02 ; Initial Catalog = Lion_Cafe ; Integrated Security = True";
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "SELECT max(Customer_ID) FROM Customer_Table";
            SqlCommand com = new SqlCommand(sql, con);


            SqlDataReader dr = com.ExecuteReader();
            string Current_Customer_ID;
            string New_Customer_ID = "";
            int id;

            if (dr.Read() == true)
            {
                Current_Customer_ID = dr.GetValue(0).ToString();

                if (Current_Customer_ID.Length >= 6)
                {
                    id = Convert.ToInt32(Current_Customer_ID.Substring(3, 3));
                    id++;

                    if (id < 10)
                    {
                        New_Customer_ID = "CLC00" + id;
                    }
                    else if (id < 100)
                    {
                        New_Customer_ID = "CLC0" + id;
                    }
                    else
                    {
                        New_Customer_ID = "CLC" + id;
                    }

                }
                else
                {
                    New_Customer_ID = "CLC001";
                }
            }
            else
            {
                New_Customer_ID = "CLC001";
            }
            con.Close();


            Form4 reg = new Form4(New_Customer_ID);
            reg.Show();
            this.Hide();
        }
    }
    
}
