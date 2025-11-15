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
    public partial class Form11 : Form
    {
        public Form11()
        {
            InitializeComponent();
        }

        private void btn_rate_ratef_Click(object sender, EventArgs e)
        {
            string cs = "Data Source = DESKTOP-4GK0UHU\\SQLEXPRESS02; Initial Catalog = Lion_Cafe; Integrated Security = True";
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                string sql = "INSERT INTO Rate_Table(Satisfaction, Quality, Portion_Size, Value_for_Money, Time_Lines)" +
                             "VALUES(@ss, @q, @p, @vfm, @tl)";

                using (SqlCommand com = new SqlCommand(sql, con))
                {
                    
                    com.Parameters.AddWithValue("@ss", this.radioButton_cus1.Checked ? this.radioButton_cus1.Text :
                                                  this.radioButton_cus2.Checked ? this.radioButton_cus2.Text :
                                                  this.radioButton_cus3.Checked ? this.radioButton_cus3.Text : "");

                   
                    com.Parameters.AddWithValue("@q", this.radioButton_quality1.Checked ? this.radioButton_quality1.Text :
                                                   this.radioButton_quality2.Checked ? this.radioButton_quality2.Text :
                                                   this.radioButton_quality3.Checked ? this.radioButton_quality3.Text : "");

                    
                    com.Parameters.AddWithValue("@p", this.radioButton_ps1.Checked ? this.radioButton_ps1.Text :
                                                   this.radioButton_ps2.Checked ? this.radioButton_ps2.Text :
                                                   this.radioButton_ps3.Checked ? this.radioButton_ps3.Text : "");

                    
                    com.Parameters.AddWithValue("@vfm", this.radioButton_vlue4money1.Checked ? this.radioButton_vlue4money1.Text :
                                                     this.radioButton_value4money2.Checked ? this.radioButton_value4money2.Text : "");

                    
                    com.Parameters.AddWithValue("@tl", this.radioButton_tl1.Checked ? this.radioButton_tl1.Text :
                                                    this.radioButton_tl2.Checked ? this.radioButton_tl2.Text :
                                                    this.radioButton_tl3.Checked ? this.radioButton_tl3.Text : "");

                    
                    var ret = com.ExecuteNonQuery();
                    MessageBox.Show("No of records inserted : " + ret);
                }
            }

        }

        private void radioButton_cus1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton_cus2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton_cus3_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void radioButton_quality1_CheckedChanged(object sender, EventArgs e)
        {
            
         

        }

        private void radioButton_quality2_CheckedChanged(object sender, EventArgs e)
        {
          
           
        }

        private void radioButton_quality3_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void btn_back_rate_Click(object sender, EventArgs e)
        {
            Form5 uli = new Form5();
            uli.Show();
            this.Hide();
        }
    }
}
