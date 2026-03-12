using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace bank
{

    public partial class signinuser : Form
    {

        string connection = "User Id=system;Password=krisha;Data Source=localhost:1521;";
        OracleConnection oc;
        OracleCommand com;
        OracleDataAdapter ad;
        OracleDataReader rd;
        DataTable dt;
        public signinuser()
        {
            InitializeComponent();
        }

        private void lblconfirm_Click(object sender, EventArgs e)
        {

        }


        Label l = new Label()
        {
            Text = "Not Matched",
            ForeColor = Color.Red,
            Location = new Point(186, 259)
        };
        long acc;
        private void txtconfirm_TextChanged(object sender, EventArgs e)
        {
            if (txtconfirm.Text != "")
            {
                this.gbcreate.Controls.Remove(lconfirm);
                this.gbcreate.Controls.Add(l);
            }
            if (txtconfirm.Text == txtpass.Text)
            {
                btnsign.Enabled = true;
                this.gbcreate.Controls.Remove(l);
            }

        }
        Label lusername = new Label()
        {
            Text = "Enter Username ",
            AutoSize = true,
            ForeColor = Color.Red,
            Font = new Font("Segoe UI", 9F, FontStyle.Regular),
            Location = new Point(186, 84)
        };
        Label lpass = new Label()
        {
            Text = "Enter Password ",
            AutoSize = true,
            ForeColor = Color.Red,
            Font = new Font("Segoe UI", 9F, FontStyle.Regular),
            Location = new Point(186, 176)
        };
        Label lsame = new Label()
        {
            Text = "Username is already exist ",
            AutoSize = true,
            ForeColor = Color.Red,
            Font = new Font("Segoe UI", 9F, FontStyle.Regular),
            Location = new Point(186, 84)
        };
        Label lconfirm = new Label()
        {
            Text = "Enter confirmation password ",
            AutoSize = true,
            ForeColor = Color.Red,
            Font = new Font("Segoe UI", 9F, FontStyle.Regular),
            Location = new Point(186, 259)
        };
        Label lque = new Label()
        {
            Text = "Enter your security question ",
            AutoSize = true,
            ForeColor = Color.Red,
            Font = new Font("Segoe UI", 9F, FontStyle.Regular),
            Location = new Point(186, 347)
        };
        Label lans = new Label()
        {
            Text = "Enter your answer ",
            AutoSize = true,
            ForeColor = Color.Red,
            Font = new Font("Segoe UI", 9F, FontStyle.Regular),
            Location = new Point(186, 432)
        };
        private void btnsign_Click(object sender, EventArgs e)
        {
            try
            {

                if (txtusername.Text == "")
                {
                    this.gbcreate.Controls.Add(lusername);
                }
                if (txtpass.Text == "")
                {
                    this.gbcreate.Controls.Add(lpass);
                }

                if (txtconfirm.Text == "")
                {
                    this.gbcreate.Controls.Add(lconfirm);
                }
                if (txtque.Text == "")
                {
                    this.gbcreate.Controls.Add(lque);
                }
                if (txtans.Text == "")
                {
                    this.gbcreate.Controls.Add(lans);
                }
                if (txtusername.Text != "" && txtpass.Text != "" && txtconfirm.Text != "" && txtque.Text != "" && txtans.Text != "")
                {

                    string name = txtusername.Text;
                    string password = txtpass.Text;
                    string que = txtque.Text;
                    string ans = txtans.Text;
                    oc = new OracleConnection(connection);
                    oc.Open();

                    string query = @"UPDATE accounts set username = '" + name + "' , password = '" + password + "' , question = '" + que + "' , answer = '" + ans + "' WHERE accountno =" + acc;

                    com = new OracleCommand(query, oc);
                    com.ExecuteNonQuery();

                    MessageBox.Show("Username and Password is Created!!");

                    oc.Close();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        Label lname = new Label()
        {
            Text = "Enter your name",
            AutoSize = true,
            ForeColor = Color.Red,
            Font = new Font("Segoe UI", 9F, FontStyle.Regular),
            Location = new Point(180, 168)
        };
        Label lbirth = new Label()
        {
            Text = "Enter your birthdate ",
            AutoSize = true,
            Font = new Font("Segoe UI", 9F, FontStyle.Regular),
            ForeColor = Color.Red,
            Location = new Point(180, 238)
        };
        Label lcon = new Label()
        {
            Text = "Enter your Contact No. ",
            AutoSize = true,
            ForeColor = Color.Red,
            Font = new Font("Segoe UI", 9F, FontStyle.Regular),
            Location = new Point(180, 318)
        };
        Label lacc = new Label()
        {
            Text = "Enter your account no. ",
            AutoSize = true,
            ForeColor = Color.Red,
            Font = new Font("Segoe UI", 9F, FontStyle.Regular),
            Location = new Point(180, 89)
        };
        Label lemail = new Label()
        {
            Text = "Enter your email ID ",
            AutoSize = true,
            ForeColor = Color.Red,
            Font = new Font("Segoe UI", 9F, FontStyle.Regular),
            Location = new Point(180, 391)
        };
        Label ltype = new Label()
        {
            Text = "Enter your account type ",
            AutoSize = true,
            ForeColor = Color.Red,
            Font = new Font("Segoe UI", 9F, FontStyle.Regular),
            Location = new Point(180, 466)
        };


        private void btnverify_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtaccountno.Text == "")
                {
                    this.gbverification.Controls.Add(lacc);
                }
                if (txtname.Text == "")
                {
                    this.gbverification.Controls.Add(lname);
                }
                if (dateTimePicker1.Value.Date == DateTime.Today.Date)
                {
                    this.gbverification.Controls.Add(lbirth);
                }
                if (txtcon.Text == "")
                {
                    this.gbverification.Controls.Add(lcon);
                }
                if (txtemail.Text == "")
                {
                    this.gbverification.Controls.Add(lemail);
                }
                if (listBox1.SelectedIndex == -1)
                {
                    this.gbverification.Controls.Add(ltype);
                }
                if (txtaccountno.Text != "" && txtname.Text != "" && dateTimePicker1.Value != DateTime.Today && txtcon.Text != "" && txtemail.Text != "" && listBox1.SelectedIndex != -1)
                {
                    acc = Convert.ToInt64(txtaccountno.Text);
                    string name = txtname.Text;
                    long phone = Convert.ToInt64(txtcon.Text);
                    string mail = txtemail.Text;
                    string dob = dateTimePicker1.Value.ToString("dd-MMM-yyyy");
                    string type = listBox1.SelectedItem.ToString();
                    oc = new OracleConnection(connection);
                    oc.Open();

                    string query = @"SELECT a.accountno, c.phone, c.fullname, c.customerid as cid,c.email,c.dob,a.accounttype,a.username
                         FROM customers c
                         JOIN accounts a ON c.customerid = a.customerid
                         WHERE a.accountno = " + acc +
                            " AND c.phone = " + phone +
                            " AND c.fullname = '" + name + "'" +
                            " AND c.email = '" + mail + "'" +
                            " AND c.dob = '" + dob + "'" +
                            " AND a.accounttype = '" + type + "'";

                    com = new OracleCommand(query, oc);
                    rd = com.ExecuteReader();

                    if (rd.Read())
                    {
                        string isuser = rd["username"].ToString();
                        if (!string.IsNullOrEmpty(isuser))
                        {
                            MessageBox.Show("Usename and password are already created");
                            return;
                        }

                        gbcreate.Enabled = true;
                        MessageBox.Show("Identity verified successfully.\r\nPlease continue to the next step.");
                    }
                    else
                    {
                        MessageBox.Show("Invalid details. Please try again.");

                    }

                    oc.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtusername_TextChanged(object sender, EventArgs e)
        {
            string username = txtusername.Text;

            oc = new OracleConnection(connection);
            oc.Open();

            string query = "SELECT COUNT(*) FROM accounts WHERE username = '" + username + "'";

            com = new OracleCommand(query, oc);

            int count = Convert.ToInt32(com.ExecuteScalar());

            if (count > 0)
            {
                this.gbcreate.Controls.Add(lsame);

            }
            else
            {
                this.gbcreate.Controls.Remove(lsame);
            }

            oc.Close();
            if (txtusername.Text != "")
            {
                this.gbcreate.Controls.Remove(lusername);
            }
        }

        private void txtpass_TextChanged(object sender, EventArgs e)
        {
            if (txtpass.Text != "")
            {
                this.gbcreate.Controls.Remove(lpass);
            }
        }

        private void txtque_TextChanged(object sender, EventArgs e)
        {
            if (txtque.Text != "")
            {
                this.gbcreate.Controls.Remove(lque);
            }
        }

        private void txtans_TextChanged(object sender, EventArgs e)
        {
            if (txtans.Text != "")
            {
                this.gbcreate.Controls.Remove(lans);
            }
        }

        private void signinuser_Load(object sender, EventArgs e)
        {
            txtaccountno.Focus();
        }

        private void txtaccountno_TextChanged(object sender, EventArgs e)
        {
            if (txtaccountno.Text != "")
            {
                this.gbverification.Controls.Remove(lacc);
            }
        }

        private void txtname_TextChanged(object sender, EventArgs e)
        {
            if (txtname.Text != "")
            {
                this.gbverification.Controls.Remove(lname);
            }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            if (dateTimePicker1.Value != DateTime.Today)
            {
                this.gbverification.Controls.Remove(lbirth);
            }
        }

        private void txtcon_TextChanged(object sender, EventArgs e)
        {
            if (txtcon.Text != "")
            {
                this.gbverification.Controls.Remove(lcon);
            }
        }

        private void txtemail_TextChanged(object sender, EventArgs e)
        {
            if (txtemail.Text != "")
            {
                this.gbverification.Controls.Remove(lemail);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex!=-1)
            {
                this.gbverification.Controls.Remove(ltype);
            }
        }
    }
}
