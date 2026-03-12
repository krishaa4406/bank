using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace bank
{
    public partial class checkbal : Form
    {
        string connection = "User Id=system;Password=krisha;Data Source=localhost:1521;";
        OracleConnection oc;
        OracleCommand com;
        OracleDataAdapter ad;
        OracleDataReader rd;
        DataTable dt;
        long accountno,amount,bal;
        string type,tdate;

        public checkbal(long accno)
        {
            InitializeComponent();
            this.accountno = accno;
        }

        private void checkbal_Load(object sender, EventArgs e)
        {
            try
            {
                
                oc = new OracleConnection(connection);
                oc.Open();
                string query = "SELECT accountno,accounttype,balance FROM accounts where accountno= " + accountno;
                com = new OracleCommand(query,oc);
                rd = com.ExecuteReader();
                if (rd.Read())
                {
                    type = rd["accounttype"].ToString();
                    bal = Convert.ToInt64(rd["balance"]);
                    
                }
                lblacc.Text = accountno.ToString();
                lblbal.Text = bal.ToString();
                lbltype.Text = type;

                oc.Close();

                oc = new OracleConnection(connection);
                oc.Open();
                string query3 = "SELECT amount, transactiontype, transactiondate FROM transactions WHERE accountno = " + accountno + " ORDER BY transactiondate DESC";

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
