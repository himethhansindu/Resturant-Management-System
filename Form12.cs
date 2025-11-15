using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace project_GAD
{
    public partial class Form12 : Form
    {
        DataSet ds;

        int i = 0;
        public Form12(string New_ID)
        {
            InitializeComponent();
            txt_id_order.Text = New_ID;
        }

        private void btn_order_Click(object sender, EventArgs e)
        {

            string cs = "Data Source = DESKTOP-4GK0UHU\\SQLEXPRESS02 ; Initial Catalog = Lion_Cafe ; Integrated Security = True";
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "INSERT INTO Order_Table(Order_ID,Order_Item,Payment_Method)" + "VALUES(@oid,@iname,@meth)";
            SqlCommand com = new SqlCommand(sql, con);

            com.Parameters.AddWithValue("@oid", this.txt_id_order.Text);
            com.Parameters.AddWithValue("@iname", this.comboBox_Order.Text);
            com.Parameters.AddWithValue("@meth", this.checkBox_cash.Checked ? this.checkBox_card.Text : "");

            int ret = com.ExecuteNonQuery();
            MessageBox.Show("No of records inserted : " + ret);

            con.Close();
        }

        private void btn_back_order_Click(object sender, EventArgs e)
        {

            Form5 uli = new Form5();
            uli.Show();
            this.Hide();
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            string cs = "Data Source = DESKTOP-4GK0UHU\\SQLEXPRESS02 ; Initial Catalog = Lion_Cafe ; Integrated Security = True";

            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "DELETE FROM Order_Table  WHERE Order_ID=@oid";
            SqlCommand com = new SqlCommand(sql, con);

            com.Parameters.AddWithValue("@oid", this.txt_id_order.Text);
            com.Parameters.AddWithValue("@iname", this.comboBox_Order.Text);
            com.Parameters.AddWithValue("@meth", this.checkBox_cash.Checked ? this.checkBox_card.Text : "");

            int ret = com.ExecuteNonQuery();
            MessageBox.Show("No of records updated :" + ret);

            con.Close();
        }

        private void btn_load_order_Click(object sender, EventArgs e)
        {
            string cs = "Data Source = DESKTOP-4GK0UHU\\SQLEXPRESS02 ; Initial Catalog = Lion_Cafe ; Integrated Security = True";
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "SELECT * FROM Order_Table";
            SqlCommand com = new SqlCommand(sql, con);

            SqlDataReader dr = com.ExecuteReader();
            dr.Read();

            this.txt_id_order.Text = dr.GetValue(0).ToString();
            this.comboBox_Order.Text = dr.GetValue(1).ToString();
            //this.checkBox_cash.Text = dr.GetValue(2).ToString();
            //this.checkBox_card.Text = dr.GetValue(3).ToString();

            con.Close();
        }

        private void btn_next_order_Click(object sender, EventArgs e)
        {
            
            if (i < ds.Tables[0].Rows.Count - 1)
            {
                i++;

                this.txt_id_order.Text = ds.Tables[0].Rows[i][0].ToString();
                this.comboBox_Order.Text = ds.Tables[0].Rows[i][1].ToString();

            }
        }

        private void btn_prev_order_Click(object sender, EventArgs e)
        {
            if (i > 0)
            {

                i--;

                this.txt_id_order.Text = ds.Tables[0].Rows[i][0].ToString();
                this.comboBox_Order.Text = ds.Tables[0].Rows[i][1].ToString();
            }
        }
    } 
}
