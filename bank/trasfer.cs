using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using Oracle.ManagedDataAccess.Client;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bank
{
    public partial class trasfer : Form
    {
        string connection = "User Id=system;Password=krisha;Data Source=localhost:1521;";
        OracleConnection oc;
        OracleCommand com;
        OracleDataAdapter ad;
        OracleDataReader rd;
        DataTable dt;
        long accountno, amount, bal, tbal, taccno, k;
        int pin;
        string name, tname, status, tstatus;
        Label l1 = new Label()
        {
            Text = "Enter transfer amount",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(329, 430)
        };
        Label l2 = new Label()
        {
            Text = "Enter your PIN ",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(329, 506)
        };
        Label l3 = new Label()
        {
            Text = "Enter accountno. to transfer money ",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(329, 355)
        };
        public trasfer(long accno)
        {
            InitializeComponent();
            this.accountno = accno;
        }

        private void trasfer_Load(object sender, EventArgs e)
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

        private void txttaccno_TextChanged(object sender, EventArgs e)
        {
            if (txttaccno.Text != "")
            {
                this.panel1.Controls.Remove(l3);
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
        int c = 0, r = 0;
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
                if (txttaccno.Text == "")
                {
                    this.panel1.Controls.Add(l3);
                }
                if (txtamount.Text != "" && txtpin.Text != "" && txttaccno.Text != "")
                {
                    long amount = Convert.ToInt64(txtamount.Text);
                    int pinn = Convert.ToInt32(txtpin.Text);
                    taccno = Convert.ToInt64(txttaccno.Text);
                    string des = txtdes.Text;
                    long d = bal - amount;

                    oc = new OracleConnection(connection);
                    oc.Open();
                    string query = "SELECT accountno,status,balance,pin from accounts where accountno = " + accountno;
                    com = new OracleCommand(query, oc);
                    rd = com.ExecuteReader();
                    if (rd.Read())
                    {
                        c++;
                        status = rd["status"].ToString();
                        bal = Convert.ToInt64(rd["balance"]);
                        pin = Convert.ToInt32(rd["pin"]);
                    }
                    oc.Close();
                    oc = new OracleConnection(connection);
                    oc.Open();
                    string query2 = "SELECT accountno,status,balance,pin from accounts where accountno = " + taccno;
                    com = new OracleCommand(query2, oc);
                    rd = com.ExecuteReader();
                    if (rd.Read())
                    {
                        r++;
                        tstatus = rd["status"].ToString();
                        tbal = Convert.ToInt64(rd["balance"]);
                        k = tbal + amount;
                    }

                    if (r > 0)
                    {
                        if (bal < amount)
                        {
                            button1.Enabled = false;
                            MessageBox.Show("Insufficient Balance");
                            return;

                        }
                        if (pinn == pin)
                        {
                            if (status == "BLOCKED")
                            {
                                button1.Enabled = false;
                                MessageBox.Show("Your Account is Inactive. Can't transfer money.");
                                return;
                            }
                            else if (tstatus == "BLOCKED")
                            {
                                button1.Enabled = false;
                                MessageBox.Show("Recipient Account is Inactive. Can't transfer money.");
                                return;
                            }
                            else
                            {
                                string query4 = "UPDATE accounts set balance = " + d + " where accountno = " + accountno;
                                com = new OracleCommand(query4, oc);
                                com.ExecuteNonQuery();
                                string query5 = "UPDATE accounts set balance = " + k + " where accountno = " + taccno;
                                com = new OracleCommand(query5, oc);
                                com.ExecuteNonQuery();
                                string query3 = "INSERT INTO Transactions VALUES (seq_transactions.NEXTVAL," + accountno + " , 'TRANSFER OUT', " + amount + " , SYSDATE , '" + des + "')";
                                com = new OracleCommand(query3, oc);
                                com.ExecuteNonQuery();
                                string query6 = "INSERT INTO Transactions VALUES (seq_transactions.NEXTVAL," + taccno + " , 'TRANSFER IN', " + amount + " , SYSDATE , '" + des + "')";
                                com = new OracleCommand(query6, oc);
                                com.ExecuteNonQuery();
                                MessageBox.Show(amount + "rs Transfered");
                                lblbal.Text = d.ToString();
                                return;
                            }
                        }
                        else
                        {
                            MessageBox.Show("PIN is incorrect");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Account not found for transfer");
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
            txtdes.Text = "";
            txtpin.Text = "";
            txttaccno.Text = "";
        }
    }
}
