using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace bank
{
    public partial class delectcus : Form
    {
        string connection = "User Id=system;Password=krisha;Data Source=localhost:1521;";
        OracleConnection oc;
        OracleCommand com;
        OracleDataAdapter ad;
        OracleDataReader rd;
        DataTable dt;
        long cid, accno;
        public delectcus()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                    return;
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                cid = Convert.ToInt64(row.Cells["customerid"].Value);
               
                oc = new OracleConnection(connection);
                oc.Open();
               
                string query2 = "DELETE FROM CUSTOMERS WHERE customerid = " + cid;
                com = new OracleCommand(query2, oc);
                com.ExecuteNonQuery();

                oc = new OracleConnection(connection);
                oc.Open();
                string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,c.address from customers c join accounts a on c.customerid=a.customerid ";

                com = new OracleCommand(query, oc);
                rd = com.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(rd);
                dataGridView1.DataSource = dt;
                oc.Close();
                oc = new OracleConnection(connection);
                oc.Open();
                string query3 = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,c.address from customers c join accounts a on c.customerid=a.customerid ";

                com = new OracleCommand(query3, oc);
                rd = com.ExecuteReader();
                dt = new DataTable();
                dt.Load(rd);
                dataGridView1.DataSource = dt;
                oc.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void delectcus_Load(object sender, EventArgs e)
        {
            try
            {
                oc = new OracleConnection(connection);
                oc.Open();
                string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,c.address from customers c join accounts a on c.customerid=a.customerid ";

                com = new OracleCommand(query, oc);
                rd = com.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(rd);
                dataGridView1.DataSource = dt;
                oc.Close();


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
