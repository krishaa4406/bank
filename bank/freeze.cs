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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace bank
{

    public partial class freeze : Form
    {
        string connection = "User Id=system;Password=krisha;Data Source=localhost:1521;";
        OracleConnection oc;
        OracleCommand com;
        OracleDataAdapter ad;
        OracleDataReader rd;
        DataTable dt;
        long accountno;
        string type, status,reason,todo;
        int pin;
        public freeze(long accno)
        {
            InitializeComponent();
            this.accountno = accno;
        }
        Label l1 = new Label()
        {
            Text = "Enter your PIN",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(291, 487)
        };

        private void Form2_Load(object sender, EventArgs e)
        {
            try
            {
                oc = new OracleConnection(connection);
                oc.Open();
                string query = "SELECT accountno,accounttype,status,pin from accounts where accountno = " + accountno;

                com = new OracleCommand(query, oc);
                rd = com.ExecuteReader();
                if (rd.Read())
                {
                    type = rd["accounttype"].ToString();
                    status = rd["status"].ToString();
                    pin = Convert.ToInt32(rd["pin"]);

                    lblacc.Text = accountno.ToString();
                    lbltype.Text = type;
                    lblstatus.Text = status;

                    if (status == "ACTIVE")
                    {
                        rbfreeze.Checked = true;
                    }
                    else if (status == "BLOCKED")
                    {
                        rbunfreeze.Checked = true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtpin.Text == "")
                {
                    this.panel1.Controls.Add(l1);
                }
                else
                {
                    int name = Convert.ToInt32(txtpin.Text);
                    oc = new OracleConnection(connection);
                    oc.Open();

                    string query = @"SELECT pin,accountno
                         FROM accounts
                         WHERE accountno = " + accountno;

                    com = new OracleCommand(query, oc);
                    rd = com.ExecuteReader();

                    if (rd.Read())
                    {
                        pin = Convert.ToInt32(rd["pin"]);

                        if (name == pin)
                        {
                            rbfreeze.Enabled = true;
                            rbunfreeze.Enabled = true;
                            btnconfirm.Enabled = true;
                        }
                        else
                        {
                            MessageBox.Show("PIN not matched");
                        }
                    }
                    oc.Close();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtpin_TextChanged(object sender, EventArgs e)
        {
            this.panel1.Controls.Remove(l1);
        }

        private void btnconfirm_Click(object sender, EventArgs e)
        {
            try
            {
                string todo = "";

                if (rbfreeze.Checked)
                {
                    todo = "FREEZE";
                }
                else if (rbunfreeze.Checked)
                {
                    todo = "UNFREEZE";
                }
                else
                {
                    MessageBox.Show("Please select Freeze or Unfreeze");
                    return;
                }
                OracleConnection oc = new OracleConnection(connection);
                oc.Open();

                string query = "INSERT INTO FreezeRequests " +
                               "VALUES (seq_req.NEXTVAL, " + accountno + ", '" + type + "', '"
                               + reason + "', SYSDATE, 'PENDING' , '"+todo+"')";

                OracleCommand com = new OracleCommand(query, oc);
                com.ExecuteNonQuery();

                oc.Close();

                MessageBox.Show("Request Sent Successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
