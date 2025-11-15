using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace project_GAD
{
    public partial class Form5 : Form
    {
        DataSet ds;
        int i = 0;
        private object txt_code_menu;
        private object txt_name_menu;
        private object textBox1;
        private object textBox2;

        public Form5()
        {
            InitializeComponent();
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            Form1 lf = new Form1();
            lf.Show();
            this.Hide();
        }

        private void btn_menu_Click(object sender, EventArgs e)
        {
            string cs = "Data Source = DESKTOP-4GK0UHU\\SQLEXPRESS02 ; Initial Catalog = Lion_Cafe ; Integrated Security = True";
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "SELECT * FROM Menu_Table";
            SqlCommand com = new SqlCommand(sql, con);

            SqlDataAdapter dap = new SqlDataAdapter(com);
            ds = new DataSet();
            dap.Fill(ds);



            this.txt_code_menu = ds.Tables[0].Rows[1][0].ToString();
            this.txt_name_menu= ds.Tables[0].Rows[1][1].ToString();
            this.textBox1 = ds.Tables[0].Rows[1][2].ToString();
            this.textBox2 = ds.Tables[0].Rows[1][3].ToString();

            this.dgv_ul_interface.DataSource = ds.Tables[0];

            con.Close();
        }

        private void linkLabel_rate_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form11 rate = new Form11();
            rate.Show();
            this.Hide();
        }

        private void linkLabel_order_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string cs = "Data Source = DESKTOP-4GK0UHU\\SQLEXPRESS02 ; Initial Catalog = Lion_Cafe ; Integrated Security = True";
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "SELECT max(Order_ID) FROM Order_Table";
            SqlCommand com = new SqlCommand(sql, con);


            SqlDataReader dr = com.ExecuteReader();
            string Current_ID;
            string New_ID = "";
            int id;

            if (dr.Read() == true)
            {
                Current_ID = dr.GetValue(0).ToString();

                if (Current_ID.Length >= 6)
                {
                    id = Convert.ToInt32(Current_ID.Substring(3, 3));
                    id++;

                    if (id < 10)
                    {
                        New_ID = "OLC00" + id;
                    }
                    else if (id < 100)
                    {
                        New_ID = "OLC0" + id;
                    }
                    else
                    {
                        New_ID = "OLC" + id;
                    }

                }
                else
                {
                    New_ID = "OLC001";
                }
            }
            else
            {
                New_ID = "OLC001";
            }
            con.Close();


            Form12 ord = new Form12(New_ID);
            ord.Show();
            this.Hide();
        }
    }
}
