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

namespace bank
{
    public partial class dashboardov : Form
    {
        string connection = "User Id=system;Password=krisha;Data Source=localhost:1521;";
        OracleConnection oc;
        OracleCommand com;
        OracleDataAdapter ad;
        OracleDataReader rd;
        DataTable dt;
        string username;
        public dashboardov(string uname)
        {
            InitializeComponent();
            this.username = uname;
        }

        private void dashboardov_Load(object sender, EventArgs e)
        {
            
            try
            {

                oc = new OracleConnection(connection);
                oc.Open();

                string query = @"SELECT 
            (SELECT COUNT(*) FROM customers) AS Total_Customers,
            (SELECT COUNT(*) FROM accounts WHERE status = 'ACTIVE') AS Active_Accounts,
            (SELECT COUNT(*) FROM accounts WHERE status = 'BLOCKED') AS Inactive_Accounts,
            (SELECT COUNT(*) FROM transactions 
                WHERE TRUNC(transactiondate) = TRUNC(SYSDATE)) AS Today_Transactions,
            (SELECT NVL(SUM(balance),0) FROM accounts) AS Total_Bank_Balance
        FROM dual";

                com = new OracleCommand(query, oc);
                rd = com.ExecuteReader();

                if (rd.Read())
                {
                    long ccount = Convert.ToInt64(rd["Total_Customers"]);
                    long aaccount = Convert.ToInt64(rd["Active_Accounts"]);
                    long iaccount = Convert.ToInt64(rd["Inactive_Accounts"]);
                    long trans = Convert.ToInt64(rd["Today_Transactions"]);
                    long tbal = Convert.ToInt64(rd["Total_Bank_Balance"]);
                    lblcus.Text = ccount.ToString();
                    lblact.Text = aaccount.ToString();
                    lblinacc.Text = iaccount.ToString();
                    lbltrans.Text = trans.ToString();
                    lbltotal.Text = "₹ " + tbal.ToString("N0");
                }

                label1.Text = "Welcome, " + username;

                
                oc.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
