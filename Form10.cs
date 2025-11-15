using project_GAD;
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
    public partial class Form10 : Form
    {
        DataSet ds;

        int i = 0;
        public Form10(string New_ID)
        {
            InitializeComponent();
            txt_code_menu.Text = New_ID;
        }

        private void txt_name_menu_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_add_menu_Click(object sender, EventArgs e)
        {
            string cs = "Data Source = DESKTOP-4GK0UHU\\SQLEXPRESS02 ; Initial Catalog = Lion_Cafe ; Integrated Security = True";
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "INSERT INTO Menu_Table(Code,Name,Ingrediants,Price)" + "VALUES(@c,@name,@ing,@price)";
            SqlCommand com = new SqlCommand(sql, con);

            com.Parameters.AddWithValue("@c", this.txt_code_menu.Text);
            com.Parameters.AddWithValue("@name", this.txt_name_menu.Text);
            com.Parameters.AddWithValue("@ing", this.textBox1.Text);
            com.Parameters.AddWithValue("@price", this.textBox2.Text);

            int ret = com.ExecuteNonQuery();
            MessageBox.Show("No of records inserted : " + ret);

            con.Close();
        }

        private void btn_load_menu_Click(object sender, EventArgs e)
        {
            string cs = "Data Source = DESKTOP-4GK0UHU\\SQLEXPRESS02 ; Initial Catalog = Lion_Cafe ; Integrated Security = True";
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "SELECT * FROM Menu_Table";
            SqlCommand com = new SqlCommand(sql, con);

            SqlDataReader dr = com.ExecuteReader();
            dr.Read();

            this.txt_code_menu.Text = dr.GetValue(0).ToString();
            this.txt_name_menu.Text = dr.GetValue(1).ToString();
            this.textBox1.Text = dr.GetValue(2).ToString();
            this.textBox2.Text = dr.GetValue(3).ToString();

            con.Close();
        }

        private void btn_remove_menu_Click(object sender, EventArgs e)
        {
            string cs = "Data Source = DESKTOP-4GK0UHU\\SQLEXPRESS02 ; Initial Catalog = Lion_Cafe ; Integrated Security = True";

            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "DELETE FROM Menu_Table  WHERE Code=@c";
            SqlCommand com = new SqlCommand(sql, con);

            com.Parameters.AddWithValue("@c", this.txt_code_menu.Text);
            com.Parameters.AddWithValue("@name", this.txt_name_menu.Text);
            com.Parameters.AddWithValue("@ing", this.textBox1.Text);
            com.Parameters.AddWithValue("@price", this.textBox2.Text);


            int ret = com.ExecuteNonQuery();
            MessageBox.Show("No of records updated :" + ret);

            con.Close();
        }

        private void btn_back_menu_Click(object sender, EventArgs e)
        {
            Form6 ali = new Form6();
            ali.Show();
            this.Hide();
        }

        private void btn_loadgridview_menu_Click(object sender, EventArgs e)
        {
            string cs = "Data Source = DESKTOP-4GK0UHU\\SQLEXPRESS02 ; Initial Catalog = Lion_Cafe ; Integrated Security = True";
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "SELECT * FROM Menu_Table";
            SqlCommand com = new SqlCommand(sql, con);

            SqlDataAdapter dap = new SqlDataAdapter(com);
            ds = new DataSet();
            dap.Fill(ds);



            this.txt_code_menu.Text = ds.Tables[0].Rows[1][0].ToString();
            this.txt_name_menu.Text = ds.Tables[0].Rows[1][1].ToString();
            this.textBox1.Text = ds.Tables[0].Rows[1][2].ToString();
            this.textBox2.Text = ds.Tables[0].Rows[1][3].ToString();

            this.dataGridView_menu.DataSource = ds.Tables[0];

            con.Close();
        }

        private void btn_next_menu_Click(object sender, EventArgs e)
        {

            if (i < ds.Tables[0].Rows.Count - 1)
            {
                i++;

                this.txt_code_menu.Text = ds.Tables[0].Rows[i][0].ToString();
                this.txt_name_menu.Text = ds.Tables[0].Rows[i][1].ToString();
                this.textBox1.Text = ds.Tables[0].Rows[i][2].ToString();
                this.textBox2.Text = ds.Tables[0].Rows[i][3].ToString();

            }
        }

        private void btn_pre_menu_Click(object sender, EventArgs e)
        {
            if (i > 0)
            {

                i--;

                this.txt_code_menu.Text = ds.Tables[0].Rows[i][0].ToString();
                this.txt_name_menu.Text = ds.Tables[0].Rows[i][1].ToString();
                this.textBox1.Text = ds.Tables[0].Rows[i][2].ToString();
                this.textBox2.Text = ds.Tables[0].Rows[i][3].ToString();
            }
        }
    }
}
