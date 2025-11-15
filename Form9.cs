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
    public partial class Form9 : Form
    {
        DataSet ds;

        int i = 0;
        public Form9()
        {
            InitializeComponent();
        }

        private void txt_quant_stock_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_next_stock_Click(object sender, EventArgs e)
        {

            if (i < ds.Tables[0].Rows.Count - 1)
            {
                i++;

                this.txt_itemcode_stock.Text = ds.Tables[0].Rows[i][0].ToString();
                this.txt_quant_stock.Text = ds.Tables[0].Rows[i][1].ToString();
                this.monthCalendar_stock.Text = ds.Tables[0].Rows[i][2].ToString();


            }
        }

        private void btn_prev_stock_Click(object sender, EventArgs e)
        {
            if (i > 0)
            {

                i--;

                this.txt_itemcode_stock.Text = ds.Tables[0].Rows[i][0].ToString();
                this.txt_quant_stock.Text = ds.Tables[0].Rows[i][1].ToString();
                this.monthCalendar_stock.Text = ds.Tables[0].Rows[i][2].ToString();
            }
        }

        private void btn_add_stock_Click(object sender, EventArgs e)
        {
            string cs = "Data Source = DESKTOP-4GK0UHU\\SQLEXPRESS02 ; Initial Catalog = Lion_Cafe ; Integrated Security = True";
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "INSERT INTO Stock_Table(Item_Code,Quantity,Date)" + "VALUES(@ic,@quant,@date)";
            SqlCommand com = new SqlCommand(sql, con);

            com.Parameters.AddWithValue("@ic", this.txt_itemcode_stock.Text);
            com.Parameters.AddWithValue("@quant", this.txt_quant_stock.Text);
            com.Parameters.AddWithValue("@date", this.monthCalendar_stock.SelectionStart.Date);

            int ret = com.ExecuteNonQuery();
            MessageBox.Show("No of records inserted : " + ret);

            con.Close();
        }

        private void btn_remove_stock_Click(object sender, EventArgs e)
        {

            string cs = "Data Source = DESKTOP-4GK0UHU\\SQLEXPRESS02 ; Initial Catalog = Lion_Cafe ; Integrated Security = True";

            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "DELETE FROM Stock_Table  WHERE Item_Code=@ic";
            SqlCommand com = new SqlCommand(sql, con);

            com.Parameters.AddWithValue("@ic", this.txt_itemcode_stock.Text);
            com.Parameters.AddWithValue("@quant", this.txt_quant_stock.Text);
            com.Parameters.AddWithValue("@date", this.monthCalendar_stock.SelectionStart.Date);

            int ret = com.ExecuteNonQuery();
            MessageBox.Show("No of records updated :" + ret);

            con.Close();
        }

        private void btn_load_stock_Click(object sender, EventArgs e)
        {
            string cs = "Data Source = DESKTOP-4GK0UHU\\SQLEXPRESS02 ; Initial Catalog = Lion_Cafe ; Integrated Security = True";
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "SELECT * FROM Stock_Table";
            SqlCommand com = new SqlCommand(sql, con);

            SqlDataReader dr = com.ExecuteReader();
            dr.Read();

            this.txt_itemcode_stock.Text = dr.GetValue(0).ToString();
            this.txt_quant_stock.Text = dr.GetValue(1).ToString();
            this.monthCalendar_stock.Text = dr.GetValue(2).ToString();


            con.Close();
        }

        private void btn_load_gridview_stock_Click(object sender, EventArgs e)
        {

            string cs = "Data Source = DESKTOP-4GK0UHU\\SQLEXPRESS02 ; Initial Catalog = Lion_Cafe ; Integrated Security = True";
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "SELECT * FROM Stock_Table";
            SqlCommand com = new SqlCommand(sql, con);

            SqlDataAdapter dap = new SqlDataAdapter(com);
            ds = new DataSet();
            dap.Fill(ds);



            this.txt_itemcode_stock.Text = ds.Tables[0].Rows[1][0].ToString();
            this.txt_quant_stock.Text = ds.Tables[0].Rows[1][1].ToString();
            this.monthCalendar_stock.Text = ds.Tables[0].Rows[1][2].ToString();

            this.dataGridView_stock.DataSource = ds.Tables[0];

            con.Close();
        }

        private void btn_bck9_Click(object sender, EventArgs e)
        {
            Form6 ali = new Form6();
            ali.Show();
            this.Hide();
        }
    }
}
