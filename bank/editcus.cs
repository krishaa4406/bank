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
    public partial class editcus : Form
    {
        string connection = "User Id=system;Password=krisha;Data Source=localhost:1521;";
        OracleConnection oc;
        OracleCommand com;
        OracleDataAdapter ad;
        OracleDataReader rd;
        DataTable dt;
        public editcus()
        {
            InitializeComponent();
        }
        Label lname = new Label()
        {
            Text = "Enter the Name",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(363, 470)
        };
        Label laddress = new Label()
        {
            Text = "Enter the Address ",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(994, 557)
        };
        Label lcon = new Label()
        {
            Text = "Enter your Contact No. ",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(363, 561)
        };
        Label lmail = new Label()
        {
            Text = "Enter the Email ",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(994, 470)
        };

        private void editcus_Load(object sender, EventArgs e)
        {
            try
            {
                oc = new OracleConnection(connection);
                oc.Open();
                string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,c.address from customers c join accounts a on c.customerid=a.customerid ";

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
        long accno;
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtaddress.Text = row.Cells["address"].Value.ToString();
                txtcon.Text = row.Cells["phone"].Value.ToString();
                txtemail.Text = row.Cells["email"].Value.ToString();
                txtname.Text = row.Cells["fullname"].Value.ToString();
                accno = Convert.ToInt32(row.Cells["customerid"].Value);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            long value;
            if (txtname.Text == "")
            {
                this.panel1.Controls.Add(lname);
            }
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
                this.panel1.Controls.Add(lmail);
            }
            if (txtaddress.Text != "" && txtcon.Text != "" && txtemail.Text != "" && txtname.Text != "")
            {
                if (txtcon.Text.Length != 10)
                {
                    MessageBox.Show("Contact No. Must be in 10 digits");
                    return;
                }
                if (!long.TryParse(txtcon.Text, out value))
                {
                    MessageBox.Show("Contact No. is must be in digits");
                    return;
                }
                long phonee;
                string name, email, address;
                phonee = Convert.ToInt64(txtcon.Text);
                name = txtname.Text;
                email = txtemail.Text;
                address = txtaddress.Text;

                oc = new OracleConnection(connection);
                oc.Open();
                string query = "UPDATE customers set fullname = '" + name + "' , address = '" + address + "' , email = '" + email + "' , phone = " + phonee + " where customerid = " + accno;
                com = new OracleCommand(query, oc);
                com.ExecuteNonQuery();
                oc.Close();
                MessageBox.Show("Data is Updated");
                oc = new OracleConnection(connection);
                oc.Open();
                string query5 = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,c.address from customers c join accounts a on c.customerid=a.customerid ";

                com = new OracleCommand(query5, oc);
                rd = com.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(rd);
                dataGridView1.DataSource = dt;
                oc.Close();
            }
        }

        private void txtname_TextChanged(object sender, EventArgs e)
        {
            this.panel1.Controls.Remove(lname);
        }

        private void txtemail_TextChanged(object sender, EventArgs e)
        {
            this.panel1.Controls.Remove(lmail);
        }

        private void txtcon_TextChanged(object sender, EventArgs e)
        {
            this.panel1.Controls.Remove(lcon);
        }

        private void txtaddress_TextChanged(object sender, EventArgs e)
        {
            this.panel1.Controls.Remove(laddress);
        }
    }
}
