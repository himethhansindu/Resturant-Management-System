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
    public partial class Form6 : Form
    {
        DataSet ds;

        int i = 0;

        private object txt_ssupplier_id;
        private object txt_supplier_name;
        private object txt_supplier_product;
        private string txt_itemcode_stock;
        private string txt_quant_stock;
        private string monthCalendar_stock;

        private string radioButton_cus3;
        private string radioButton_cus2;
        private string radioButton_cus1;

        public Form6()
        {
            InitializeComponent();
        }

        private void linkLabel_splier_f_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            string cs = "Data Source = DESKTOP-4GK0UHU\\SQLEXPRESS02 ; Initial Catalog = Lion_Cafe ; Integrated Security = True";
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "SELECT max(Supplier_ID) FROM Supplier_Table";
            SqlCommand com = new SqlCommand(sql, con);


            SqlDataReader dr = com.ExecuteReader();
            string Current_Supplier_ID;
            string New_Supplier_ID = "";
            int id;

            if (dr.Read() == true)
            {
                Current_Supplier_ID = dr.GetValue(0).ToString();

                if (Current_Supplier_ID.Length >= 6)
                {
                    id = Convert.ToInt32(Current_Supplier_ID.Substring(3, 3));
                    id++;

                    if (id < 10)
                    {
                        New_Supplier_ID = "SLC00" + id;
                    }
                    else if (id < 100)
                    {
                        New_Supplier_ID = "SLC0" + id;
                    }
                    else
                    {
                        New_Supplier_ID = "SLC" + id;
                    }

                }
                else
                {
                    New_Supplier_ID = "SLC001";
                }
            }
            else
            {
                New_Supplier_ID = "SLC001";
            }
            con.Close();


            Form7 suple = new Form7(New_Supplier_ID);
            suple.Show();
            this.Hide();

        }

        private void linkLabel_item_f_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string cs = "Data Source = DESKTOP-4GK0UHU\\SQLEXPRESS02 ; Initial Catalog = Lion_Cafe ; Integrated Security = True";
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "SELECT max(Item_Code) FROM Item_Table";
            SqlCommand com = new SqlCommand(sql, con);


            SqlDataReader dr = com.ExecuteReader();
            string Current_Item_ID;
            string New_Item_ID = "";
            int id;

            if (dr.Read() == true)
            {
                Current_Item_ID = dr.GetValue(0).ToString();

                if (Current_Item_ID.Length >= 6)
                {
                    id = Convert.ToInt32(Current_Item_ID.Substring(3, 3));
                    id++;

                    if (id < 10)
                    {
                        New_Item_ID = "ILC00" + id;
                    }
                    else if (id < 100)
                    {
                        New_Item_ID = "ILC0" + id;
                    }
                    else
                    {
                        New_Item_ID = "ILC" + id;
                    }

                }
                else
                {
                    New_Item_ID = "ILC001";
                }
            }
            else
            {
                New_Item_ID = "ILC001";
            }
            con.Close();


            Form8 reg = new Form8(New_Item_ID);
            reg.Show();
            this.Hide();

        }

        private void linkLabel_stck_f_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form9 stck = new Form9();
            stck.Show();
            this.Hide();
        }

        private void linkLabel_menu_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            string cs = "Data Source = DESKTOP-4GK0UHU\\SQLEXPRESS02 ; Initial Catalog = Lion_Cafe ; Integrated Security = True";
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "SELECT max(Code) FROM Menu_Table";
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
                        New_ID = "CLC00" + id;
                    }
                    else if (id < 100)
                    {
                        New_ID = "CLC0" + id;
                    }
                    else
                    {
                        New_ID = "CLC" + id;
                    }

                }
                else
                {
                    New_ID = "CLC001";
                }
            }
            else
            {
                New_ID = "CLC001";
            }
            con.Close();


            Form10 reg = new Form10(New_ID);
            reg.Show();
            this.Hide();
        }

        private void btn_View_supplier_Click(object sender, EventArgs e)
        {

            string cs = "Data Source = DESKTOP-4GK0UHU\\SQLEXPRESS02 ; Initial Catalog = Lion_Cafe ; Integrated Security = True";
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "SELECT * FROM Supplier_Table";
            SqlCommand com = new SqlCommand(sql, con);

            SqlDataAdapter dap = new SqlDataAdapter(com);
            ds = new DataSet();
            dap.Fill(ds);



            this.txt_ssupplier_id = ds.Tables[0].Rows[1][0].ToString();
            this.txt_supplier_name = ds.Tables[0].Rows[1][1].ToString();
            this.txt_supplier_product = ds.Tables[0].Rows[1][2].ToString();

            this.dataGridView_admin_int.DataSource = ds.Tables[0];

            con.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn_back_ali_Click(object sender, EventArgs e)
        {

            Form3 al = new Form3();
            al.Show();
            this.Hide();
        }

        private void btn_view_rate_Click(object sender, EventArgs e)
        {

            string cs = "Data Source = DESKTOP-4GK0UHU\\SQLEXPRESS02 ; Initial Catalog = Lion_Cafe ; Integrated Security = True";
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "SELECT * FROM Rate_Table";
            SqlCommand com = new SqlCommand(sql, con);

            SqlDataAdapter dap = new SqlDataAdapter(com);
            ds = new DataSet();
            dap.Fill(ds);



            this.radioButton_cus1 = ds.Tables[0].Rows[1][0].ToString();
            this.radioButton_cus2 = ds.Tables[0].Rows[1][1].ToString();
            this.radioButton_cus3 = ds.Tables[0].Rows[1][2].ToString();

            this.dataGridView_admin_int.DataSource = ds.Tables[0];

            con.Close();
        }

        private void btn_view_stock_Click(object sender, EventArgs e)
        {

            string cs = "Data Source = DESKTOP-4GK0UHU\\SQLEXPRESS02 ; Initial Catalog = Lion_Cafe ; integrated security = True";
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "SELECT * FROM Stock_Table";
            SqlCommand com = new SqlCommand(sql, con);

            SqlDataAdapter dap = new SqlDataAdapter(com);
            ds = new DataSet();
            dap.Fill(ds);



            this.txt_itemcode_stock = ds.Tables[0].Rows[1][0].ToString();
            this.txt_quant_stock = ds.Tables[0].Rows[1][1].ToString();
            this.monthCalendar_stock = ds.Tables[0].Rows[1][2].ToString();

            this.dataGridView_admin_int.DataSource = ds.Tables[0];

            con.Close();
        }

        private void btn_print_Click(object sender, EventArgs e)
        {
            Form13 cl = new Form13();
            cl.Show();
            this.Hide();
        }
    }
}
