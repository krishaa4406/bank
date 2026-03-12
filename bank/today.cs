using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bank
{
    public partial class today : Form
    {
        string connection = "User Id=system;Password=krisha;Data Source=localhost:1521;";
        OracleConnection oc;
        OracleCommand com;
        OracleDataAdapter ad;
        OracleDataReader rd;
        DataTable dt;
        public today()
        {
            InitializeComponent();
        }

        private void today_Load(object sender, EventArgs e)
        {
            oc = new OracleConnection(connection);
            oc.Open();
            string query3 = "SELECT accountno,transactiontype,amount,transactiondate,description FROM transactions WHERE TRUNC(transactiondate) = TRUNC(SYSDATE) ORDER BY transactiondate DESC";
            com = new OracleCommand(query3, oc);
            rd = com.ExecuteReader();

            DataTable dt3 = new DataTable();
            dt3.Load(rd);
            dataGridView1.DataSource = dt3;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
