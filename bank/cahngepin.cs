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
    public partial class cahngepin : Form
    {
        string connection = "User Id=system;Password=krisha;Data Source=localhost:1521;";
        OracleConnection oc;
        OracleCommand com;
        OracleDataAdapter ad;
        OracleDataReader rd;
        DataTable dt;
        long accountno;
        private customerdashboard form;
        public cahngepin(long accno, customerdashboard p)
        {
            InitializeComponent();
            this.accountno = accno;
            this.form = p;
        }
        Label l1 = new Label()
        {
            Text = "Enter Current PIN",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(298, 196)
        };
        Label l2 = new Label()
        {
            Text = "Enter the New PIN ",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(298, 351)
        };
        Label l3 = new Label()
        {
            Text = "Enter the Confirmation PIN ",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(298, 432)
        };
        Label l4 = new Label()
        {
            Text = "Not Mateched To New PIN ",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(298, 432)
        };
        //private void OpenChildForm(Form childForm)
        //{
        //    form.panel2.Controls.Clear();

        //    childForm.TopLevel = false;
        //    childForm.FormBorderStyle = FormBorderStyle.None;
        //    childForm.Dock = DockStyle.Fill;

        //    form.panel2.Controls.Add(childForm);
        //    form.panel2.Tag = childForm;

        //    childForm.Show();
        //}

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {


                if (textBox2.Text == "")
                {
                    this.panel1.Controls.Add(l2);
                }
                if (textBox3.Text == "")
                {
                    this.panel1.Controls.Add(l3);
                }
                if (textBox2.Text != "" && textBox3.Text != "")
                {
                    int newpin = Convert.ToInt32(textBox2.Text);
                    int cpin = Convert.ToInt32(textBox3.Text);
                    oc = new OracleConnection(connection);
                    oc.Open();
                    string query = "UPDATE accounts set pin = " + newpin + " where accountno = " + accountno;
                    com = new OracleCommand(query, oc);
                    com.ExecuteNonQuery();
                    oc.Close();
                    MessageBox.Show("PIN is reset Successfully");

                    //chome home = new chome(accountno);
                    //OpenChildForm(home);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
                this.panel1.Controls.Remove(l1);
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (textBox2.Text != "")
            {
                this.panel1.Controls.Remove(l2);
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            if (textBox3.Text != "")
            {
                this.panel1.Controls.Remove(l3);
                this.panel1.Controls.Add(l4);
            }
            if (textBox2.Text == textBox3.Text)
            {
                this.panel1.Controls.Remove(l4);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox1.Text == "")
                {
                    this.panel1.Controls.Add(l1);
                }
                else
                {
                    oc = new OracleConnection(connection);
                    oc.Open();
                    int pin = Convert.ToInt32(textBox1.Text);
                    string query = @"SELECT pin,accountno
                         FROM accounts
                         WHERE accountno = " + accountno;

                    com = new OracleCommand(query, oc);
                    rd = com.ExecuteReader();

                    if (rd.Read())
                    {
                        int name = Convert.ToInt32(rd["pin"]);

                        if (name == pin)
                        {
                            textBox2.Enabled = true;
                            textBox3.Enabled = true;
                            button1.Enabled = true;
                        }
                        else
                        {
                            MessageBox.Show("PIN not matched");
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cahngepin_Load(object sender, EventArgs e)
        {

        }
    }
}
