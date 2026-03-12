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
using System.Xml.Linq;

namespace bank
{
    public partial class addcus : Form
    {
        string connection = "User Id=system;Password=krisha;Data Source=localhost:1521;";
        OracleConnection oc;
        OracleCommand com;
        OracleDataAdapter ad;
        OracleDataReader rd;
        DataTable dt;
        long accountno;
        long cid, phone, amount;
        int pin;
        string name, username, password, address, type, email, status;
        string dob, cdate;

        Label lname = new Label()
        {
            Text = "Enter the name",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(372, 173)
        };
        Label lpin = new Label()
        {
            Text = "Enter the PIN ",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(960, 336)
        };
        Label lcon = new Label()
        {
            Text = "Enter contactno ",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(372, 336)
        };
        Label lemail = new Label()
        {
            Text = "Enter email ",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(960, 173)
        };
        Label lbirth = new Label()
        {
            Text = "Select birthdate ",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(372, 254)
        };
        Label laddress = new Label()
        {
            Text = "Enter address ",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(372, 500)
        };
        Label ltype = new Label()
        {
            Text = "Select Account type ",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(960, 256)
        };
        public addcus()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                long cphone;
                int pinn;
                if (txtaddress.Text == "")
                {
                    this.panel1.Controls.Add(laddress);
                }
                if (txtcon.Text == "")
                {
                    this.panel1.Controls.Add(lcon);
                }
                if (txtemail.Text == "")
                {
                    this.panel1.Controls.Add(lemail);
                }
                if (txtname.Text == "")
                {
                    this.panel1.Controls.Add(lname);
                }
                if (txtpin.Text == "")
                {
                    this.panel1.Controls.Add(lpin);
                }
                if (listBox1.SelectedIndex == -1)
                {
                    this.panel1.Controls.Add(ltype);
                }
                if (dateTimePicker1.Value == DateTime.Today)
                {

                    this.panel1.Controls.Add(lbirth);

                }
                
                if (txtaddress.Text != "" && txtcon.Text != "" && txtemail.Text != "" && txtname.Text != "" && txtpin.Text != "" && listBox1.SelectedIndex != -1 && dateTimePicker1.Value != DateTime.Today)
                {
                    if (!int.TryParse(txtpin.Text, out pinn))
                    {
                        MessageBox.Show("PIN must be Numeric");
                        txtcon.Focus();
                        return;
                    }

                    if (txtpin.Text.Length > 4)
                    {
                        MessageBox.Show("PIN must be in 4 digits");
                        txtpin.Focus();
                        return;
                    }
                    if (!long.TryParse(txtcon.Text, out cphone))
                    {
                        MessageBox.Show("Conctact No. must be Numeric");
                        txtcon.Focus();
                        return;
                    }
                    if (txtcon.Text.Length != 10)
                    {
                        MessageBox.Show("Contact no. must be in 10 digits");
                        txtpin.Focus();
                        return;
                    }

                    name = txtname.Text;
                    phone = Convert.ToInt64(txtcon.Text);
                    email = txtemail.Text;
                    address = txtaddress.Text;
                    type = listBox1.SelectedItem.ToString().Trim().ToUpper();
                    pin = Convert.ToInt32(txtpin.Text);
                    dob = dateTimePicker1.Value.ToString("dd-MMM-yyyy");
                    oc = new OracleConnection(connection);
                    oc.Open();
                    string query = $@" INSERT INTO Customers VALUES (seq_customers.NEXTVAL, '" + name + "','" + dob + "', " + phone + ", '" + address + "', '" + email + "')";

                    com = new OracleCommand(query, oc);
                    com.ExecuteNonQuery();
                    string getIdQuery = "SELECT seq_customers.CURRVAL FROM dual";
                    OracleCommand com2 = new OracleCommand(getIdQuery, oc);
                    long customerId = Convert.ToInt64(com2.ExecuteScalar());
                    string query2 = $@"INSERT INTO Accounts VALUES (seq_accounts.NEXTVAL," + customerId + ", '" + type + "', 0 ," + pin + ", 'ACTIVE', SYSDATE,NULL,NULL,NULL,NULL)";
                    com = new OracleCommand(query2, oc);
                    com.ExecuteNonQuery();
                    MessageBox.Show("Record is added");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtname_TextChanged(object sender, EventArgs e)
        {
            this.panel1.Controls.Remove(lname);
        }

        private void txtcon_TextChanged(object sender, EventArgs e)
        {
            this.panel1.Controls.Remove(lcon);
        }

        private void txtaddress_TextChanged(object sender, EventArgs e)
        {
            this.panel1.Controls.Remove(laddress);
        }

        private void txtemail_TextChanged(object sender, EventArgs e)
        {
            this.panel1.Controls.Remove(lemail);
        }


        private void txtpin_TextChanged(object sender, EventArgs e)
        {
            this.panel1.Controls.Remove(lpin);
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            this.panel1.Controls.Remove(lbirth);
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.panel1.Controls.Remove(ltype);
        }
    }
}
