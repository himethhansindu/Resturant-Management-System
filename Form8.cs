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

    public partial class Form8 : Form
    {
        DataSet ds;

        int i = 0;
        public Form8(string Item_Code)
        {
            InitializeComponent();
            txt_item_code.Text = Item_Code;
        }

        private void btn_add_item_Click(object sender, EventArgs e)
        {
            string cs = "Data Source = DESKTOP-4GK0UHU\\SQLEXPRESS02 ; Initial Catalog = Lion_Cafe ; Integrated Security = True";
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "INSERT INTO Item_Table(Item_Code,Item_Name,Supplier_ID)" + "VALUES(@ic,@iname,@supid)";
            SqlCommand com = new SqlCommand(sql, con);

            com.Parameters.AddWithValue("@ic", this.txt_item_code.Text);
            com.Parameters.AddWithValue("@iname", this.txt_item_name.Text);
            com.Parameters.AddWithValue("@supid", this.txt_sup_id.Text);

            int ret = com.ExecuteNonQuery();
            MessageBox.Show("No of records inserted : " + ret);

            con.Close();
        }

        private void btn_load_gridview_item_Click(object sender, EventArgs e)
        {
            string cs = "Data Source = DESKTOP-4GK0UHU\\SQLEXPRESS02 ; Initial Catalog = Lion_Cafe ; Integrated Security = True";
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "SELECT * FROM Item_Table";
            SqlCommand com = new SqlCommand(sql, con);

            SqlDataAdapter dap = new SqlDataAdapter(com);
            ds = new DataSet();
            dap.Fill(ds);



            this.txt_item_code.Text = ds.Tables[0].Rows[1][0].ToString();
            this.txt_item_name.Text = ds.Tables[0].Rows[1][1].ToString();
            this.txt_sup_id.Text = ds.Tables[0].Rows[1][2].ToString();

            this.dataGridView_item.DataSource = ds.Tables[0];

            con.Close();
        }

        private void btn_load_item_Click(object sender, EventArgs e)
        {

            string cs = "Data Source = DESKTOP-4GK0UHU\\SQLEXPRESS02 ; Initial Catalog = Lion_Cafe ; Integrated Security = True";
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "SELECT * FROM Item_Table";
            SqlCommand com = new SqlCommand(sql, con);

            SqlDataReader dr = com.ExecuteReader();
            dr.Read();

            this.txt_item_code.Text = dr.GetValue(0).ToString();
            this.txt_item_name.Text = dr.GetValue(1).ToString();
            this.txt_sup_id.Text = dr.GetValue(2).ToString();


            con.Close();
        }

        private void btn_next_item_Click(object sender, EventArgs e)
        {

            if (i < ds.Tables[0].Rows.Count - 1)
            {
                i++;

                this.txt_item_code.Text = ds.Tables[0].Rows[i][0].ToString();
                this.txt_item_name.Text = ds.Tables[0].Rows[i][1].ToString();
                this.txt_sup_id.Text = ds.Tables[0].Rows[i][2].ToString();


            }
        }

        private void btn_prev_item_Click(object sender, EventArgs e)
        {
            if (i > 0)
            {

                i--;

                this.txt_item_code.Text = ds.Tables[0].Rows[i][0].ToString();
                this.txt_item_name.Text = ds.Tables[0].Rows[i][1].ToString();
                this.txt_sup_id.Text = ds.Tables[0].Rows[i][2].ToString();
            }
        }

        private void btn_remove_item_Click(object sender, EventArgs e)
        {

            string cs = "Data Source = DESKTOP-4GK0UHU\\SQLEXPRESS02 ; Initial Catalog = Lion_Cafe ; Integrated Security = True";

            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "DELETE FROM Item_Table  WHERE Item_Code=@ic";
            SqlCommand com = new SqlCommand(sql, con);

            com.Parameters.AddWithValue("@ic", this.txt_item_code.Text);
            com.Parameters.AddWithValue("@iname", this.txt_item_name.Text);
            com.Parameters.AddWithValue("@supid", this.txt_sup_id.Text);

            int ret = com.ExecuteNonQuery();
            MessageBox.Show("No of records updated :" + ret);

            con.Close();
        }

        private void btn_bck8_Click(object sender, EventArgs e)
        {
            Form6 ali = new Form6();
            ali.Show();
            this.Hide();
        }
    }
}
