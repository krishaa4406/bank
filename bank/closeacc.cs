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
    public partial class closeacc : Form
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
            Location = new Point(587, 162)
        };
        public closeacc()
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
                    accno = Convert.ToInt64(txttaccno.Text);
                    oc = new OracleConnection(connection);
                    oc.Open();
                    string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where accountno = " + accno;
                    com = new OracleCommand(query, oc);
                    rd = com.ExecuteReader();

                    DataTable dt = new DataTable();
                    dt.Load(rd);
                    dataGridView1.DataSource = dt;

                    if (dt.Rows.Count <= 0)
                    {
                        MessageBox.Show("Account does not exist");
                        dataGridView1.DataSource = null;
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                
                oc = new OracleConnection(connection);
                oc.Open();
                string query3 = "UPDATE ACCOUNTS set status='CLOSED' where accountno = " + accno;
                com = new OracleCommand(query3, oc);
                com.ExecuteNonQuery();
                oc.Close();
                MessageBox.Show("Status is Updated");
                

                oc = new OracleConnection(connection);
                oc.Open();
                string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where accountno = " + accno;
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
