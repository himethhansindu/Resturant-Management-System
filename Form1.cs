using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace project_GAD
{
    public partial class Form1 : Form
    {
        private System.Windows.Forms.TextBox txt_cus_id_cusreg;
        public Form1()
        {
            InitializeComponent();
        }

        private void linkLabel_user_login_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form2 uslog = new Form2();
            uslog.Show();
            this.Hide();
        }

        private void linkLabel_admin_login_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form3 adminlog = new Form3();
            adminlog.Show();
            this.Hide();
        }

        private void linkLabel_register_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            string cs = "Data Source = DESKTOP-4GK0UHU\\SQLEXPRESS02 ; Initial Catalog = Lion_Cafe ; Integrated Security = True";
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "SELECT max(Customer_ID) FROM Customer_Table";
            SqlCommand com = new SqlCommand(sql, con);


            SqlDataReader dr = com.ExecuteReader();
            string Current_Customer_ID;
            string New_Customer_ID ="";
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

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
