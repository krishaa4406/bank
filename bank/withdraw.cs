using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Oracle.ManagedDataAccess.Client;
using System.Windows.Forms;
using System.Xml.Linq;

namespace bank
{
    public partial class withdraw : Form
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
        public withdraw(long accno)
        {
            InitializeComponent();
            this.accountno = accno;
        }
        Label l1 = new Label()
        {
            Text = "Enter withdraw amount",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(335, 358)
        };
        Label l2 = new Label()
        {
            Text = "Enter your PIN ",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(335, 424)
        };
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

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtamount_TextChanged(object sender, EventArgs e)
        {
            if (txtamount.Text != "")
            {
                this.panel1.Controls.Remove(l1);
            }
        }

        private void txtpin_TextChanged(object sender, EventArgs e)
        {
            if (txtpin.Text != "")
            {
                this.panel1.Controls.Remove(l2);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtamount.Text == "")
                {
                    this.panel1.Controls.Add(l1);
                }
                if (txtpin.Text == "")
                {
                    this.panel1.Controls.Add(l2);
                }
                if (txtamount.Text != "" && txtpin.Text != "")
                {
                    long amount = Convert.ToInt64(txtamount.Text);
                    int pinn = Convert.ToInt32(txtpin.Text);
                    string des = txtdes.Text;
                    long d = bal - amount;
                    oc = new OracleConnection(connection);
                    oc.Open();
                    string query = "SELECT accountno,status,balance,pin from accounts where accountno = " + accountno;
                    com = new OracleCommand(query, oc);
                    rd = com.ExecuteReader();
                    if (rd.Read())
                    {
                        status = rd["status"].ToString();
                        bal = Convert.ToInt64(rd["balance"]);
                        pin = Convert.ToInt32(rd["pin"]);
                    }
                    if (bal < amount)
                    {

                        MessageBox.Show("Insufficient Balance");
                        return;

                    }
                    if (pinn == pin)
                    {
                        if (status == "BLOCKED")
                        {
                            button1.Enabled = false;
                            MessageBox.Show("Account is Inactive. Can't withdraw money.");
                            return;
                        }
                        else
                        {
                            string query2 = "UPDATE accounts set balance = " + d + " where accountno = " + accountno;
                            com = new OracleCommand(query2, oc);
                            com.ExecuteNonQuery();
                            string query3 = "INSERT INTO Transactions VALUES (seq_transactions.NEXTVAL," + accountno + " , 'WITHDRAW', " + amount + " , SYSDATE , ' " + des + "')";
                            com = new OracleCommand(query3, oc);
                            com.ExecuteNonQuery();
                            MessageBox.Show(amount + "rs withdraw");
                            lblbal.Text = d.ToString();
                            return;
                        }
                    }
                    else
                    {
                        MessageBox.Show("PIN is incorrect");
                    }
                    oc.Close();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtamount.Text = "";
            txtpin.Text = "";
            txtdes.Text = "";

        }
    }
}
