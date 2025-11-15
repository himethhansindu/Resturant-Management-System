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
    public partial class Form7 : Form
    {
        DataSet ds;

        int i = 0;
        public Form7(string Supplier_ID)
        {
            InitializeComponent();
            txt_ssupplier_id.Text = Supplier_ID;
        }

        private void btn_add_s_Click(object sender, EventArgs e)
        {
            string cs = "Data Source = DESKTOP-4GK0UHU\\SQLEXPRESS02 ; Initial Catalog = Lion_Cafe ; Integrated Security = True";
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "INSERT INTO Supplier_Table(Supplier_ID,Supplier_Name,Item)" + "VALUES(@sid,@sname,@item)";
            SqlCommand com = new SqlCommand(sql, con);

            com.Parameters.AddWithValue("@sid", this.txt_ssupplier_id.Text);
            com.Parameters.AddWithValue("@sname", this.txt_supplier_name.Text);
            com.Parameters.AddWithValue("@item", this.txt_supplier_product.Text);

            int ret = com.ExecuteNonQuery();
            MessageBox.Show("No of records inserted : " + ret);

            con.Close();
        }

        private void btn_load_sup_Click(object sender, EventArgs e)
        {

            string cs = "Data Source = DESKTOP-4GK0UHU\\SQLEXPRESS02 ; Initial Catalog = Lion_Cafe ; Integrated Security = True";
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "SELECT * FROM Supplier_Table";
            SqlCommand com = new SqlCommand(sql, con);

            SqlDataReader dr = com.ExecuteReader();
            dr.Read();

            this.txt_ssupplier_id.Text = dr.GetValue(0).ToString();
            this.txt_supplier_name.Text = dr.GetValue(1).ToString();
            this.txt_supplier_product.Text = dr.GetValue(2).ToString();


            con.Close();
        }

        private void btn_load_dap_s_Click(object sender, EventArgs e)
        {

            string cs = "Data Source = DESKTOP-4GK0UHU\\SQLEXPRESS02 ; Initial Catalog = Lion_Cafe ; Integrated Security = True";
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "SELECT * FROM Supplier_Table";
            SqlCommand com = new SqlCommand(sql, con);

            SqlDataAdapter dap = new SqlDataAdapter(com);
            ds = new DataSet();
            dap.Fill(ds);

           

            this.txt_ssupplier_id.Text = ds.Tables[0].Rows[1][0].ToString();
            this.txt_supplier_name.Text = ds.Tables[0].Rows[1][1].ToString();
            this.txt_supplier_product.Text = ds.Tables[0].Rows[1][2].ToString();

            this.dataGridView_supplier_form.DataSource = ds.Tables[0];

            con.Close();
        }

        private void btn_next_sup_Click(object sender, EventArgs e)
        {

            if (i < ds.Tables[0].Rows.Count - 1)
            {
                i++;

                this.txt_ssupplier_id.Text = ds.Tables[0].Rows[i][0].ToString();
                this.txt_supplier_name.Text = ds.Tables[0].Rows[i][1].ToString();
                this.txt_supplier_product.Text = ds.Tables[0].Rows[i][2].ToString();


            }
        }

        private void btn_prev_sup_Click(object sender, EventArgs e)
        {
            if (i > 0)
            {

                i--;

                this.txt_ssupplier_id.Text = ds.Tables[0].Rows[i][0].ToString();
                this.txt_supplier_name.Text = ds.Tables[0].Rows[i][1].ToString();
                this.txt_supplier_product.Text = ds.Tables[0].Rows[i][2].ToString();
            }
        }

        private void btn_remove_s_Click(object sender, EventArgs e)
        {

            string cs = "Data Source = DESKTOP-4GK0UHU\\SQLEXPRESS02 ; Initial Catalog = Lion_Cafe ; Integrated Security = True";

            SqlConnection con = new SqlConnection(cs); 
            con.Open();

            string sql = "DELETE FROM Supplier_Table  WHERE Supplier_ID=@sid";
            SqlCommand com = new SqlCommand(sql, con);

            com.Parameters.AddWithValue("@sid", this.txt_ssupplier_id.Text);
            com.Parameters.AddWithValue("@sname", this.txt_supplier_name.Text);
            com.Parameters.AddWithValue("@item", this.txt_supplier_product.Text);

            int ret = com.ExecuteNonQuery();
            MessageBox.Show("No of records updated :" + ret);

            con.Close();
        }

        private void btn_bck7_Click(object sender, EventArgs e)
        {
            Form6 ali = new Form6();
            ali.Show();
            this.Hide();
        }
    }

}
