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
    public partial class thismonth : Form
    {
        string connection = "User Id=system;Password=krisha;Data Source=localhost:1521;";
        OracleConnection oc;
        OracleCommand com;
        OracleDataAdapter ad;
        OracleDataReader rd;
        DataTable dt;
        public thismonth()
        {
            InitializeComponent();
        }

        private void thismonth_Load(object sender, EventArgs e)
        {
            oc = new OracleConnection(connection);
            oc.Open();
            string query3 = "SELECT accountno,transactiontype,amount, transactiondate,description FROM transactions WHERE transactiondate >= TRUNC(SYSDATE, 'MM') AND transactiondate < ADD_MONTHS(TRUNC(SYSDATE, 'MM'), 1) ORDER BY transactiondate DESC ";
            com = new OracleCommand(query3, oc);
            rd = com.ExecuteReader();

            DataTable dt3 = new DataTable();
            dt3.Load(rd);
            dataGridView1.DataSource = dt3;
        }
    }
}
