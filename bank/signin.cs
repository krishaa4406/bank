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
using static System.Windows.Forms.DataFormats;

namespace bank
{
    public partial class signin : Form
    {
        string connection = "User Id=system;Password=krisha;Data Source=localhost:1521;";
        OracleConnection oc;
        OracleCommand com;
        OracleDataAdapter ad;
        OracleDataReader rd;
        DataTable dt;
        public signin()
        {
            InitializeComponent();
        }
        string acc;
        Label l1 = new Label()
        {
            Text = "Enter the Username",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(284, 198)
        };
        Label l2 = new Label()
        {
            Text = "Enter the Password ",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(284, 532)
        };
        Label l3 = new Label()
        {
            Text = "Enter your Contact No. ",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(284, 279)
        };
        Label l4 = new Label()
        {
            Text = "Enter the Confirmation Password ",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(284, 612)
        };
        Label l5 = new Label()
        {
            Text = "Enter the Account NO. ",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(284, 117)
        };
        Label l6 = new Label()
        {
            Text = "Enter the Answer",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(284, 429)
        };

        private void btnverify_Click(object sender, EventArgs e)
        {

            try
            {
                if (txtusername.Text == "")
                {
                    this.panel1.Controls.Add(l5);
                }
                if (txtaccno.Text == "")
                {
                    this.panel1.Controls.Add(l1);
                }
                if (txtcon.Text == "")
                {
                    this.panel1.Controls.Add(l3);
                }
                if (txtans.Text == "")
                {
                    this.panel1.Controls.Add(l6);
                }
                if (txtaccno.Text != "" && txtcon.Text != "" && txtusername.Text != "")
                {
                    string username = txtusername.Text;
                    acc = txtaccno.Text;
                    string phone = txtcon.Text;
                    string ans = txtans.Text;

                    oc = new OracleConnection(connection);
                    oc.Open();

                    string query = @"SELECT a.accountno,a.question,a.answer,a.username, c.phone, c.fullname as fullname, c.customerid as cid
                         FROM customers c
                         JOIN accounts a ON c.customerid = a.customerid
                         WHERE a.accountno = " + acc +
                            " AND c.phone = " + phone +
                            " AND a.username = '" + username + "'" +
                            " AND a.answer = '" + ans + "'";

                    com = new OracleCommand(query, oc);
                    rd = com.ExecuteReader();

                    if (rd.Read())
                    {
                        string name = rd["fullname"].ToString();

                        MessageBox.Show("Welcome " + name + " !! Please Reset your Password");

                        lblpin.Enabled = true;
                        txtpin.Enabled = true;
                        txtconfirm.Enabled = true;
                        lblconfirm.Enabled = true;
                        btnreset.Enabled = true;
                    }
                    else
                    {
                        MessageBox.Show("User Not Found");

                    }

                    oc.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void btnreset_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (txtpin.Text == "")
                {
                    this.panel1.Controls.Add(l2);
                }
                if (txtconfirm.Text == "")
                {
                    this.panel1.Controls.Add(l4);
                }
                string pin = txtpin.Text;
                if (txtconfirm.Text != "" && txtpin.Text != "" && txtpin.Text == txtconfirm.Text)
                {
                    oc = new OracleConnection(connection);
                    oc.Open();
                    string query = "UPDATE accounts set password = '" + pin + "' where accountno=" + acc;
                    com = new OracleCommand(query, oc);
                    com.ExecuteNonQuery();
                    oc.Close();
                    MessageBox.Show("Password reset Successfully");
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        Label l = new Label()
        {
            ForeColor = Color.Red,
            Location = new Point(284, 612),
            AutoSize = true,
            Text = "Not matched with Password"
        };


        private void lblpin_Click(object sender, EventArgs e)
        {

        }

        private void txtaccno_TextChanged(object sender, EventArgs e)
        {
            if (txtaccno.Text != "")
            {
                this.panel1.Controls.Remove(l5);
            }
        }

        private void txtusername_TextChanged(object sender, EventArgs e)
        {
            if (txtusername.Text != "")
            {
                this.panel1.Controls.Remove(l1);
            }
        }

        private void txtcon_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txtcon.Text.Length == 10)
                {
                    long acc  = Convert.ToInt64(txtaccno.Text);
                    long con = Convert.ToInt64(txtcon.Text);
                    string username = txtusername.Text;
                    oc = new OracleConnection(connection);
                    oc.Open();

                    string query = @"SELECT a.accountno,a.username, c.phone,a.question,c.customerid
                         FROM customers c
                         JOIN accounts a ON c.customerid = a.customerid
                         WHERE a.accountno = " + acc +
                            " AND c.phone = " + con +
                            " AND a.username = '" + username + "'";

                    com = new OracleCommand(query, oc);
                    rd = com.ExecuteReader();

                    if (rd.Read())
                    {
                        string que = rd["question"].ToString();
                        txtque.Text = que;
                    }
                    else
                    {
                        MessageBox.Show("Fields are not matched");
                    }
                }
                if (txtcon.Text != "")
                {
                    this.panel1.Controls.Remove(l3);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtpin_TextChanged(object sender, EventArgs e)
        {
            if (txtpin.Text != "")
            {
                this.panel1.Controls.Remove(l2);
            }
        }

        private void txtconfirm_TextChanged_1(object sender, EventArgs e)
        {
            if (txtconfirm.Text != "")
            {
                this.panel1.Controls.Remove(l4);
                this.panel1.Controls.Add(l);
            }
            if (txtpin.Text == txtconfirm.Text)
            {

                this.panel1.Controls.Remove(l);
            }
        }

        private void txtans_TextChanged(object sender, EventArgs e)
        {
            if (txtans.Text != "")
            {
                this.panel1.Controls.Remove(l6);
                
            }
        }
    }
}
