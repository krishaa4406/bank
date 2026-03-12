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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace bank
{
    public partial class viewall : Form
    {
        string connection = "User Id=system;Password=krisha;Data Source=localhost:1521;";
        OracleConnection oc;
        OracleCommand com;
        OracleDataAdapter ad;
        OracleDataReader rd;
        DataTable dt;
        long accno;
        Label l1 = new Label()
        {
            Text = "Enter Account No.",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(647, 150)
        };
        public viewall()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (txttaccno.Text == "")
                {
                    this.panel1.Controls.Add(l1);
                }
                else
                {
                    long id;
                    accno = Convert.ToInt64(txttaccno.Text);
                    oc = new OracleConnection(connection);
                    oc.Open();
                    string query = "SELECT a.accountno,a.customerid,a.username,a.balance,a.accounttype,a.status,a.createddate from accounts a where accountno = " + accno;
                    com = new OracleCommand(query, oc);
                    rd = com.ExecuteReader();

                    DataTable dt = new DataTable();
                    dt.Load(rd);
                    dataGridView2.DataSource = dt;

                    if (dt.Rows.Count > 0)
                    {
                        id = Convert.ToInt64(dt.Rows[0]["customerid"]);
                        string query2 = "SELECT fullname,dob,phone,email,address FROM customers where customerid = " + id;
                        com = new OracleCommand(query2, oc);
                        rd = com.ExecuteReader();

                        DataTable dt2 = new DataTable();
                        dt2.Load(rd);
                        dataGridView1.DataSource = dt2;

                        string query3 = "SELECT transactiontype,amount,transactiondate,description FROM transactions where accountno = " + accno;
                        com = new OracleCommand(query3, oc);
                        rd = com.ExecuteReader();

                        DataTable dt3 = new DataTable();
                        dt3.Load(rd);
                        dataGridView3.DataSource = dt3;
                    }
                    else
                    {
                        MessageBox.Show("Account does not exist");
                        dataGridView1.DataSource = null;
                    }
                    oc.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void viewall_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txttaccno_TextChanged(object sender, EventArgs e)
        {
            this.panel1.Controls.Remove(l1);
        }
    }
}
