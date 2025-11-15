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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void btn_back_admin_Click(object sender, EventArgs e)
        {
            Form1 lf = new Form1();
            lf.Show();
            this.Hide();
        }

        private void btn_login_admin_Click(object sender, EventArgs e)
        {
            string cs = "Data Source = DESKTOP-4GK0UHU\\SQLEXPRESS02 ; Initial Catalog = Lion_Cafe ; Integrated Security = True";
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "SELECT * FROM Admin_Table WHERE Admin_UN = @aun AND Admin_PW = @apw";

            SqlCommand com = new SqlCommand(sql, con);
            com.Parameters.AddWithValue("@aun", this.txt_admin_id.Text);
            com.Parameters.AddWithValue("@apw", this.txt_pw_admin.Text);

            SqlDataReader dr = com.ExecuteReader();
            if (dr.Read() == true)
            {
                Form6 AdminInt = new Form6();
                AdminInt.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or passward", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            con.Close();
        }
    }
}
