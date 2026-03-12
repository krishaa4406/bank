using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace bank
{
    public partial class viewcustomers : Form
    {
        string connection = "User Id=system;Password=krisha;Data Source=localhost:1521;";
        OracleConnection oc;
        OracleCommand com;
        OracleDataAdapter ad;
        OracleDataReader rd;
        DataTable dt;


        long accountno;
        long cid, phone, amount;

        string name, username, password, address, type, email, status;
        string dob, cdate;

        public viewcustomers()
        {
            InitializeComponent();
        }

        private void viewcustomers_Load(object sender, EventArgs e)
        {
            try
            {
                oc = new OracleConnection(connection);
                oc.Open();
                string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,c.address from customers c join accounts a on c.customerid=a.customerid " ;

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
