using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using Oracle.ManagedDataAccess.Client;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bank
{
    public partial class ministate : Form
    {
        string connection = "User Id=system;Password=krisha;Data Source=localhost:1521;";
        OracleConnection oc;
        OracleCommand com;
        OracleDataAdapter ad;
        OracleDataReader rd;
        DataTable dt;
        long accountno, amount, bal;
        int pin;
        string name, status;
        public ministate(long accno)
        {
            InitializeComponent();
            this.accountno = accno;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            try
            {

                oc = new OracleConnection(connection);
                oc.Open();
                string query = "SELECT a.accountno,c.fullname,a.balance,c.customerid FROM customers c join accounts a on c.customerid=a.customerid where accountno= " + accountno;
                com = new OracleCommand(query, oc);
                rd = com.ExecuteReader();
                if (rd.Read())
                {
                    name = rd["fullname"].ToString();
                    bal = Convert.ToInt64(rd["balance"]);

                }
                lblacc.Text = accountno.ToString();
                lblbal.Text = bal.ToString();
                lbltype.Text = name;

                oc.Close();
                oc = new OracleConnection(connection);
                oc.Open();

                string query3 = "SELECT amount, transactiontype, transactiondate, description FROM transactions WHERE accountno = " + accountno + " ORDER BY transactiondate DESC";

                com = new OracleCommand(query3, oc);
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
