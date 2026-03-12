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

namespace bank
{

    public partial class resetpassword : Form
    {
        string connection = "User Id=system;Password=krisha;Data Source=localhost:1521;";
        OracleConnection oc;
        OracleCommand com;
        OracleDataAdapter ad;
        OracleDataReader rd;
        DataTable dt;
        public resetpassword()
        {
            InitializeComponent();
        }
        string name;
        Label l1 = new Label()
        {
            Text = "Enter the Username",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(301, 160)
        };
        Label l2 = new Label()
        {
            Text = "Enter the Password ",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(301, 503)
        };
        Label l3 = new Label()
        {
            Text = "Enter your Contact No. ",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(301, 246)
        };
        Label l4 = new Label()
        {
            Text = "Enter the Confirmation Password ",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(301, 586)
        };
        Label l5 = new Label()
        {
            Text = "Enter the answer",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(301, 402)
        };
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtusername.Text == "")
                {
                    this.panel1.Controls.Add(l1);
                }
                if (txtcon.Text == "")
                {
                    this.panel1.Controls.Add(l3);

                }
                if(txtans.Text=="")
                {
                    this.panel1.Controls.Add(l5);
                }
                if (txtusername.Text != "" && txtcon.Text != "" && txtans.Text!="")
                {
                    
                    name = txtusername.Text;
                    long phone = Convert.ToInt64(txtcon.Text);
                    
                    string ans = txtans.Text;
                    oc = new OracleConnection(connection);
                    oc.Open();

                    string query = @"SELECT userid,username,password,question,answer
                         FROM users
                         WHERE username = '" + name +
                            "' AND contactno = " + phone +
                            " AND answer = '"+ ans +"'";

                    com = new OracleCommand(query, oc);
                    rd = com.ExecuteReader();

                    if (rd.Read())
                    {
                        string name = rd["username"].ToString();
                        MessageBox.Show("Welcome " + name + " !! Please Reset your Password");
                        lblreset.Enabled = true;
                        txtrest.Enabled = true;
                        lblconfirm.Enabled = true;
                        txtconfirm.Enabled = true;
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

        private void btnreset_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtrest.Text == "")
                {
                    this.panel1.Controls.Add(l2);
                }
                if (txtconfirm.Text == "")
                {
                    this.panel1.Controls.Add(l4);
                }
                if (txtrest.Text != "" && txtconfirm.Text != "" && txtrest.Text == txtconfirm.Text)
                {
                    string pass = txtrest.Text;
                    oc = new OracleConnection(connection);
                    oc.Open();
                    string query = "UPDATE users set password = '" + pass + "' where username='" + name + "'";
                    com = new OracleCommand(query, oc);
                    com.ExecuteNonQuery();
                    oc.Close();
                    MessageBox.Show("Password is reset Successfully");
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
            AutoSize = true,
            Location = new Point(301, 586),
            Text = "Not matched with Password"
        };

        private void txtconfirm_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txtconfirm.Text != "")
                {
                    this.panel1.Controls.Remove(l4);
                    this.panel1.Controls.Add(l);
                }
                if (txtconfirm.Text == txtrest.Text)
                {

                    this.panel1.Controls.Remove(l);
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtusername_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txtusername.Text != "")
                {
                    this.panel1.Controls.Remove(l1);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtcon_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if(txtcon.Text.Length == 10)
                {
                    
                    long con = Convert.ToInt64(txtcon.Text);
                    string username = txtusername.Text;
                    oc = new OracleConnection(connection);
                    oc.Open();

                    string query = @"SELECT username,contactno,question,answer
                         FROM users
                         WHERE contactno = " + con +
                            " AND username = '" + username + "'";

                    com = new OracleCommand(query, oc);
                    rd = com.ExecuteReader();

                    if (rd.Read())
                    {
                        string que = rd["question"].ToString();
                        txtsequrity.Text = que;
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
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtrest_TextChanged(object sender, EventArgs e)
        {
            if (txtrest.Text != "")
            {
                this.panel1.Controls.Remove(l2);
            }
        }

        private void txtans_TextChanged(object sender, EventArgs e)
        {
            if (txtans.Text != "")
            {
                this.panel1.Controls.Remove(l5);
            }
        }
    }
}
