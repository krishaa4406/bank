using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace bank
{
    
    public partial class Form1 : Form
    {
        
        string connection = "User Id=system;Password=krisha;Data Source=localhost:1521;";
        OracleConnection oc;
        OracleCommand com;
        OracleDataAdapter ad;
        OracleDataReader rd;
        DataTable dt;
        public Form1()
        {
            InitializeComponent();
        }
        
        private void lbuser_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbuser.SelectedIndex == 1)
            {

                lblrole.Enabled = true;
                lbrole.Enabled = true;
                lblrole.Visible = true;
                lbrole.Visible = true;
                lblsignin.Visible = false;
                lblsignin.Enabled = false;
            }
            else if (lbuser.SelectedIndex == 0)
            {

                lblrole.Enabled = false;
                lbrole.Enabled = false;
                lblrole.Visible = false;
                lbrole.Visible = false;
                lblsignin.Visible = true;
                lblsignin.Enabled = true;
            }

        }



        Label l = new Label()
        {
            Text = "Enter the Username",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(275, 222)
        };
        Label l2 = new Label()
        {
            Text = "Enter the Password ",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(275, 301)
        };
        Label l3 = new Label()
        {
            Text = "Enter your role ",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(275, 374)
        };

        private void btnlogin_Click(object sender, EventArgs e)
        {
            if (lbuser.SelectedIndex == -1)
            {
                MessageBox.Show("Please Enter the user");
            }
            else
            {

               
                if (txtusername.Text == "")
                {
                    this.panel1.Controls.Add(l);
                }
                if (lbrole.SelectedIndex == -1 && lbuser.SelectedIndex == 1)
                {
                    this.panel1.Controls.Add(l3);
                }
                if (txtpass.Text == "")
                {
                    this.panel1.Controls.Add(l2);
                }
                if ((txtusername.Text != "" && txtpass.Text != "" && lbuser.SelectedIndex == 0) || (txtusername.Text != "" && txtpass.Text != "" && lbuser.SelectedIndex == 1 && lbrole.SelectedIndex != -1))
                {
                    try
                    {
                        if (lbuser.SelectedIndex == 0)
                        {
                            string username = txtusername.Text;
                            string password = txtpass.Text;
                            
                            oc = new OracleConnection(connection);
                            oc.Open();
                            string query = "SELECT c.fullname,a.username,a.accountno,a.password from customers c join accounts a on c.customerid=a.customerid where a.username = '" + username + "' AND a.password = '" + password + "'";

                            com = new OracleCommand(query, oc);
                            rd = com.ExecuteReader();
                            if (rd.Read())
                            {
                                string name = rd["fullname"].ToString();
                                
                                MessageBox.Show("Welcome " + name + " !!");
                                long accno = Convert.ToInt64(rd["accountno"]);
                                customerdashboard dash = new customerdashboard(accno);
                                dash.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("UserName or password is incorrent");
                                return;
                            }
                        }



                        else if (lbuser.SelectedIndex == 1)
                        {

                            string username = txtusername.Text;
                            string password = txtpass.Text;
                            string role = lbrole.SelectedItem.ToString();
                            oc = new OracleConnection(connection);
                            oc.Open();
                            string query = "SELECT username,password,role from users where username = '" + username + "'AND password = '" + password + "' AND role = '" + role + "'";

                            com = new OracleCommand(query, oc);
                            rd = com.ExecuteReader();
                            if (rd.Read())
                            {
                                string name = rd["username"].ToString();
                                MessageBox.Show("Welcome " + name + " !!");
                                userdashboard ud = new userdashboard(username);
                                ud.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("UserName or password is incorrent");
                                return;
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }

        private void lblrole_Click(object sender, EventArgs e)
        {

        }

        private void linkpin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (lbuser.SelectedIndex == 0)
            {
                signin f2 = new signin();
                f2.Show();
                
            }
            else if (lbuser.SelectedIndex == 1)
            {
                resetpassword f3 = new resetpassword();
                f3.Show();
                
            }
            else
            {
                MessageBox.Show("Please select the user");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void signin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            signinuser f = new signinuser();
            f.Show();
        }

        private void txtusername_TextChanged(object sender, EventArgs e)
        {
            if (txtusername.Text != "")
            {
                this.panel1.Controls.Remove(l);
            }

        }

        private void txtpass_TextChanged(object sender, EventArgs e)
        {
            if (txtpass.Text != "")
            {
                this.panel1.Controls.Remove(l2);
            }
        }

        private void lblusername_Click(object sender, EventArgs e)
        {

        }

        private void lbrole_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbrole.SelectedIndex >-1)
            {
                this.panel1.Controls.Remove(l3);
            }
        }
    }
}
