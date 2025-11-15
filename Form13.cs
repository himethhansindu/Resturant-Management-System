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
    public partial class Form13 : Form
    {
        SqlConnection con = new SqlConnection("Data Source = DESKTOP-4GK0UHU\\SQLEXPRESS02 ; Initial Catalog = Lion_Cafe ; Integrated Security = true");

        public Form13()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form14 form14 = new Form14();
            form14.Show();

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            SqlCommand cmd = new SqlCommand("select * from Order_Table", con);
            SqlDataAdapter adap = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            adap.Fill(ds,"Order_Table");
            CrystalReport1 cr1 = new CrystalReport1();
            cr1.SetDataSource(ds); 

            form14.crystalReportViewer1.ReportSource = cr1;
            form14.crystalReportViewer1.Refresh();
            con.Close();
        }

        private void Form13_Load(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("Select * From Order_Table",con);
            DataTable dt = new DataTable();
            dt.Load(cmd.ExecuteReader());

            dataGridView1.DataSource = dt;
            con.Close();
        }

        private void btn_back_f13_Click(object sender, EventArgs e)
        {
            Form6 ali = new Form6();
            ali.Show();
            this.Hide();
        }
    }
}
