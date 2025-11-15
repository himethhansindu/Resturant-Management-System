using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace project_GAD
{
    public partial class Form4 : Form
    {
        public Form4(string customerID)
        {
            InitializeComponent();
            txt_cus_id_cusreg.Text = customerID;
        }

        private void linkLabel_user_login_cusreg_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form2 uslog_f4 = new Form2();
            uslog_f4.Show();
            this.Hide();
        }

        private void btn_reg_cusreg_Click(object sender, EventArgs e)
        {
            string cs = "Data Source = DESKTOP-4GK0UHU\\SQLEXPRESS02 ; Initial Catalog = Lion_Cafe ; Integrated Security = True";
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "INSERT INTO Customer_Table (Customer_ID,Customer_Name,DOB,Address,District,Email,Tele,User_Name,Passward)" +
                "VALUES(@cusid,@cusname,@dob,@address,@district,@email,@tele,@un,@pw)";
            SqlCommand com = new SqlCommand(sql, con);

            com.Parameters.AddWithValue("@cusid",this.txt_cus_id_cusreg.Text);
            com.Parameters.AddWithValue("@cusname",this.txt_ccusname_usreg.Text);
            com.Parameters.AddWithValue("dob",this.monthCalendar_dob.SelectionStart.Date);
            com.Parameters.AddWithValue("@address", this.txt_address_cusreg.Text);
            com.Parameters.AddWithValue("@district", this.txt_district_cusreg.Text);
            com.Parameters.AddWithValue("@email",this.txt_email_cusreg.Text) ;
            com.Parameters.AddWithValue("@tele", this.txt_tele_cusreg.Text);
 
            com.Parameters.AddWithValue("@un", this.txt_un_reg.Text);
            com.Parameters.AddWithValue("@pw", this.txt_pw_cusreg.Text);
            com.Parameters.AddWithValue("@repw", this.txt_re_pw_cusreg.Text);

            if (this.txt_pw_cusreg.Text == this.txt_re_pw_cusreg.Text)
            {
                int ret = com.ExecuteNonQuery();
                MessageBox.Show("No of records is inserted :" + ret);
                //Form4_Load(this, null);
            }
            else
            {
                MessageBox.Show("Passward does not match");
            }

        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {

        }

        private void btn_back_cusreg_Click(object sender, EventArgs e)
        {
            Form1 lf = new Form1();
            lf.Show();
            this.Hide();
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }
    }
}
