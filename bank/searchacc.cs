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
    public partial class searchacc : Form
    {
        string connection = "User Id=system;Password=krisha;Data Source=localhost:1521;";
        OracleConnection oc;
        OracleCommand com;
        OracleDataAdapter ad;
        OracleDataReader rd;
        DataTable dt;
        public searchacc()
        {
            InitializeComponent();
        }
        Label l1 = new Label()
        {
            Text = "Select the field",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(736, 144)
        };
        Label l2 = new Label()
        {
            Text = "Enter the search value ",
            AutoSize = true,
            ForeColor = Color.Red,
            Location = new Point(736, 225)
        };
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (listBox1.SelectedIndex == -1)
                {
                    this.panel1.Controls.Add(l1);
                }
                if (textBox1.Text == "" && listBox1.SelectedIndex!=5)
                {
                    this.panel1.Controls.Add(l2);
                }
                if (listBox1.SelectedIndex != -1 && textBox1.Text != "" && listBox1.SelectedIndex!=5)
                {
                    if (listBox1.SelectedIndex == 0 && lbstatus.SelectedItem == "ALL" && lbtype.SelectedItem == "ALL")
                    {
                        long acc = Convert.ToInt64(textBox1.Text);
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where accountno = " + acc;
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 0 && lbstatus.SelectedItem == "ACTIVE" && lbtype.SelectedItem == "ALL")
                    {
                        long acc = Convert.ToInt64(textBox1.Text);
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where accountno = " + acc + " AND STATUS = 'ACTIVE'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 0 && lbstatus.SelectedItem == "BLOCKED" && lbtype.SelectedItem == "ALL")
                    {
                        long acc = Convert.ToInt64(textBox1.Text);
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where accountno = " + acc + " AND STATUS = 'BLOCKED'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 0 && lbstatus.SelectedItem == "CLOSED" && lbtype.SelectedItem == "ALL")
                    {
                        long acc = Convert.ToInt64(textBox1.Text);
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where accountno = " + acc + " AND STATUS = 'CLOSED'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 0 && lbstatus.SelectedItem == "ACTIVE" && lbtype.SelectedItem == "SAVINGS")
                    {
                        long acc = Convert.ToInt64(textBox1.Text);
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where accountno = " + acc + " AND STATUS = 'ACTIVE' AND accounttype = 'SAVINGS'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 0 && lbstatus.SelectedItem == "ACTIVE" && lbtype.SelectedItem == "CURRENT")
                    {
                        long acc = Convert.ToInt64(textBox1.Text);
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where accountno = " + acc + " AND STATUS = 'ACTIVE' AND accounttype = 'CURRENT'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 0 && lbstatus.SelectedItem == "BLOCKED" && lbtype.SelectedItem == "SAVINGS")
                    {
                        long acc = Convert.ToInt64(textBox1.Text);
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where accountno = " + acc + " AND STATUS = 'BLOCKED' AND accounttype = 'SAVINGS'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 0 && lbstatus.SelectedItem == "BLOCKED" && lbtype.SelectedItem == "CURRENT")
                    {
                        long acc = Convert.ToInt64(textBox1.Text);
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where accountno = " + acc + " AND STATUS = 'BLOCKED' AND accounttype = 'CURRENT'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 0 && lbstatus.SelectedItem == "CLOSED" && lbtype.SelectedItem == "SAVINGS")
                    {
                        long acc = Convert.ToInt64(textBox1.Text);
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where accountno = " + acc + " AND STATUS = 'CLOSED' AND accounttype = 'SAVINGS'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 0 && lbstatus.SelectedItem == "CLOSED" && lbtype.SelectedItem == "CURRENT")
                    {
                        long acc = Convert.ToInt64(textBox1.Text);
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where accountno = " + acc + " AND STATUS = 'CLOSED' AND accounttype = 'CURRENT'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 0 && lbstatus.SelectedItem == "ALL" && lbtype.SelectedItem == "SAVINGS")
                    {
                        long acc = Convert.ToInt64(textBox1.Text);
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where accountno = " + acc + " AND accounttype = 'SAVINGS'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 0 && lbstatus.SelectedItem == "ALL" && lbtype.SelectedItem == "CURRENT")
                    {
                        long acc = Convert.ToInt64(textBox1.Text);
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where accountno = " + acc + " AND accounttype = 'CURRENT'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 1 && lbstatus.SelectedItem == "ALL" && lbtype.SelectedItem == "ALL")
                    {
                        string username = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where username = '" + username + "'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 1 && lbstatus.SelectedItem == "ALL" && lbtype.SelectedItem == "SAVINGS")
                    {
                        string username = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where username = '" + username + "' AND ACCOUNTTYPE = 'SAVINGS'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 1 && lbstatus.SelectedItem == "ALL" && lbtype.SelectedItem == "CURRENT")
                    {
                        string username = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where username = '" + username + "' AND ACCOUNTTYPE = 'CURRENT'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 1 && lbstatus.SelectedItem == "ACTIVE" && lbtype.SelectedItem == "ALL")
                    {
                        string username = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where username = '" + username + "' AND status = 'ACTIVE'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 1 && lbstatus.SelectedItem == "ACTIVE" && lbtype.SelectedItem == "SAVINGS")
                    {
                        string username = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where username = '" + username + "' AND ACCOUNTTYPE = 'SAVINGS' AND STATUS = 'ACTIVE'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 1 && lbstatus.SelectedItem == "ACTIVE" && lbtype.SelectedItem == "CURRENT")
                    {
                        string username = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where username = '" + username + "' AND ACCOUNTTYPE = 'CURRENT' AND STATUS = 'ACTIVE'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 1 && lbstatus.SelectedItem == "BLOCKED" && lbtype.SelectedItem == "ALL")
                    {
                        string username = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where username = '" + username + "' AND status = 'BLOCKED'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 1 && lbstatus.SelectedItem == "BLOCKED" && lbtype.SelectedItem == "SAVINGS")
                    {
                        string username = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where username = '" + username + "' AND ACCOUNTTYPE = 'SAVINGS' AND STATUS = 'BLOCKED'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 1 && lbstatus.SelectedItem == "BLOCKED" && lbtype.SelectedItem == "CURRENT")
                    {
                        string username = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where username = '" + username + "' AND ACCOUNTTYPE = 'CURRENT' AND STATUS = 'BLOCKED'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 1 && lbstatus.SelectedItem == "CLOSED" && lbtype.SelectedItem == "ALL")
                    {
                        string username = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where username = '" + username + "' AND STATUS = 'CLOSED'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 1 && lbstatus.SelectedItem == "CLOSED" && lbtype.SelectedItem == "SAVINGS")
                    {
                        string username = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where username = '" + username + "' AND STATUS = 'CLOSED' AND ACCOUNTTYPE = 'SAVINGS'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 1 && lbstatus.SelectedItem == "CLOSED" && lbtype.SelectedItem == "CURRENT")
                    {
                        string username = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where username = '" + username + "' AND STATUS = 'CLOSED' AND ACCOUNTTYPE = 'CURRENT'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 2 && lbstatus.SelectedItem == "ALL" && lbtype.SelectedItem == "ALL")
                    {
                        long con = Convert.ToInt64(textBox1.Text);
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where phone = " + con;
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 2 && lbstatus.SelectedItem == "ALL" && lbtype.SelectedItem == "SAVINGS")
                    {
                        long con = Convert.ToInt64(textBox1.Text);
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where phone = " + con + " AND ACCOUNTTYPE = 'SAVINGS'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 2 && lbstatus.SelectedItem == "ALL" && lbtype.SelectedItem == "CURRENT")
                    {
                        long con = Convert.ToInt64(textBox1.Text);
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where phone = " + con + " AND ACCOUNTTYPE = 'CURRENT'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 2 && lbstatus.SelectedItem == "ACTIVE" && lbtype.SelectedItem == "ALL")
                    {
                        long con = Convert.ToInt64(textBox1.Text);
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where phone = " + con + " AND STATUS = 'ACTIVE'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 2 && lbstatus.SelectedItem == "ACTIVE" && lbtype.SelectedItem == "SAVINGS")
                    {
                        long con = Convert.ToInt64(textBox1.Text);
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where phone = " + con + " AND STATUS = 'ACTIVE' AND accounttype = 'SAVINGS'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 2 && lbstatus.SelectedItem == "ACTIVE" && lbtype.SelectedItem == "CURRENT")
                    {
                        long con = Convert.ToInt64(textBox1.Text);
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where phone = " + con + " AND STATUS = 'ACTIVE' AND accounttype = 'CURRENT'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 2 && lbstatus.SelectedItem == "BLOCKED" && lbtype.SelectedItem == "ALL")
                    {
                        long con = Convert.ToInt64(textBox1.Text);
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where phone = " + con + " AND STATUS = 'BLOCKED' ";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 2 && lbstatus.SelectedItem == "BLOCKED" && lbtype.SelectedItem == "SAVINGS")
                    {
                        long con = Convert.ToInt64(textBox1.Text);
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where phone = " + con + " AND STATUS = 'BLOCKED' AND accounttype = 'SAVINGS'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 2 && lbstatus.SelectedItem == "BLOCKED" && lbtype.SelectedItem == "CURRENT")
                    {
                        long con = Convert.ToInt64(textBox1.Text);
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where phone = " + con + " AND STATUS = 'BLOCKED' AND accounttype = 'CURRENT'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 3 && lbstatus.SelectedItem == "ALL" && lbtype.SelectedItem == "ALL")
                    {
                        string email = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where email = '" + email + "'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 3 && lbstatus.SelectedItem == "ALL" && lbtype.SelectedItem == "SAVINGS")
                    {
                        string email = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where email = '" + email + "' AND ACCOUNTTYPE = 'SAVINGS'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 3 && lbstatus.SelectedItem == "ALL" && lbtype.SelectedItem == "CURRENT")
                    {
                        string email = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where email = '" + email + "' AND ACCOUNTTYPE = 'CURRENT'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 3 && lbstatus.SelectedItem == "ACTIVE" && lbtype.SelectedItem == "ALL")
                    {
                        string email = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where email = '" + email + "' AND STATUS = 'ACTIVE'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 3 && lbstatus.SelectedItem == "ACTIVE" && lbtype.SelectedItem == "SAVINGS")
                    {
                        string email = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where email = '" + email + "' AND ACCOUNTTYPE = 'SAVINGS' AND STATUS = 'ACTIVE'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 3 && lbstatus.SelectedItem == "ACTIVE" && lbtype.SelectedItem == "CURRENT")
                    {
                        string email = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where email = '" + email + "' AND ACCOUNTTYPE = 'CURRENT' AND STATUS = 'ACTIVE'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 3 && lbstatus.SelectedItem == "BLOCKED" && lbtype.SelectedItem == "ALL")
                    {
                        string email = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where email = '" + email + "' AND STATUS = 'BLOCKED'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 3 && lbstatus.SelectedItem == "BLOCKED" && lbtype.SelectedItem == "SAVIGNS")
                    {
                        string email = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where email = '" + email + "' AND ACCOUNTTYPE = 'SAVINGS' AND STATUS = 'BLOCKED'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 3 && lbstatus.SelectedItem == "BLOCKED" && lbtype.SelectedItem == "CURRENT")
                    {
                        string email = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where email = '" + email + "' AND ACCOUNTTYPE = 'CURRENT' AND STATUS = 'ACTIVE'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 3 && lbstatus.SelectedItem == "CLOSED" && lbtype.SelectedItem == "ALL")
                    {
                        string email = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where email = '" + email + "' AND STATUS = 'CLOSED'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 3 && lbstatus.SelectedItem == "CLOSED" && lbtype.SelectedItem == "SAVINGS")
                    {
                        string email = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where email = '" + email + "' AND STATUS = 'CLOSED' AND ACCOUNTTYPE = 'SAVIGNS'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }

                    if (listBox1.SelectedIndex == 3 && lbstatus.SelectedItem == "CLOSED" && lbtype.SelectedItem == "CURRENT")
                    {
                        string email = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where email = '" + email + "' AND STATUS = 'CLOSED' AND ACCOUNTTYPE = 'CURRENT'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }

                    if (listBox1.SelectedIndex == 4 && lbstatus.SelectedItem == "ALL" && lbtype.SelectedItem == "ALL")
                    {
                        string email = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where fullname = '" + email + "'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 4 && lbstatus.SelectedItem == "ALL" && lbtype.SelectedItem == "SAVINGS")
                    {
                        string email = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where fullname = '" + email + "' AND ACCOUNTTYPE = 'SAVINGS'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 4 && lbstatus.SelectedItem == "ALL" && lbtype.SelectedItem == "CURRENT")
                    {
                        string email = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where fullname = '" + email + "' AND ACCOUNTTYPE = 'CURRENT'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 4 && lbstatus.SelectedItem == "ACTIVE" && lbtype.SelectedItem == "ALL")
                    {
                        string email = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where fullname = '" + email + "' AND STATUS = 'ACTIVE'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 4 && lbstatus.SelectedItem == "ACTIVE" && lbtype.SelectedItem == "SAVINGS")
                    {
                        string email = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where fullname = '" + email + "' AND ACCOUNTTYPE = 'SAVINGS' AND STATUS = 'ACTIVE'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 4 && lbstatus.SelectedItem == "ACTIVE" && lbtype.SelectedItem == "CURRENT")
                    {
                        string email = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where fullname = '" + email + "' AND ACCOUNTTYPE = 'CURRENT' AND STATUS = 'ACTIVE'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 4 && lbstatus.SelectedItem == "BLOCKED" && lbtype.SelectedItem == "ALL")
                    {
                        string email = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where fullname = '" + email + "' AND STATUS = 'BLOCKED'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 4 && lbstatus.SelectedItem == "BLOCKED" && lbtype.SelectedItem == "SAVIGNS")
                    {
                        string email = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where fullname = '" + email + "' AND ACCOUNTTYPE = 'SAVINGS' AND STATUS = 'BLOCKED'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 4 && lbstatus.SelectedItem == "BLOCKED" && lbtype.SelectedItem == "CURRENT")
                    {
                        string email = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where fullname = '" + email + "' AND ACCOUNTTYPE = 'CURRENT' AND STATUS = 'ACTIVE'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 4 && lbstatus.SelectedItem == "CLOSED" && lbtype.SelectedItem == "ALL")
                    {
                        string email = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where fullname = '" + email + "' AND STATUS = 'CLOSED'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 4 && lbstatus.SelectedItem == "CLOSED" && lbtype.SelectedItem == "SAVINGS")
                    {
                        string email = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where fullname = '" + email + "' AND STATUS = 'CLOSED' AND ACCOUNTTYPE = 'SAVIGNS'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }

                    if (listBox1.SelectedIndex == 4 && lbstatus.SelectedItem == "CLOSED" && lbtype.SelectedItem == "CURRENT")
                    {
                        string email = textBox1.Text.ToString();
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where fullname = '" + email + "' AND STATUS = 'CLOSED' AND ACCOUNTTYPE = 'CURRENT'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }

                    
                }
                if (listBox1.SelectedIndex == 5)
                {
                    this.panel1.Controls.Remove(l2);
                    if (listBox1.SelectedIndex == 5 && lbstatus.SelectedItem == "ALL" && lbtype.SelectedItem == "ALL")
                    {
                       
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 5 && lbstatus.SelectedItem == "ALL" && lbtype.SelectedItem == "SAVINGS")
                    {
                        
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where ACCOUNTTYPE = 'SAVINGS'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 5 && lbstatus.SelectedItem == "ALL" && lbtype.SelectedItem == "CURRENT")
                    {
                        
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where ACCOUNTTYPE = 'CURRENT'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 5 && lbstatus.SelectedItem == "ACTIVE" && lbtype.SelectedItem == "ALL")
                    {
                        
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where status = 'ACTIVE'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 5 && lbstatus.SelectedItem == "ACTIVE" && lbtype.SelectedItem == "SAVINGS")
                    {
                        
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where ACCOUNTTYPE = 'SAVINGS' AND STATUS = 'ACTIVE'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 5 && lbstatus.SelectedItem == "ACTIVE" && lbtype.SelectedItem == "CURRENT")
                    {
                        
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where ACCOUNTTYPE = 'CURRENT' AND STATUS = 'ACTIVE'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 5 && lbstatus.SelectedItem == "BLOCKED" && lbtype.SelectedItem == "ALL")
                    {
                        
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where STATUS = 'BLOCKED'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 5 && lbstatus.SelectedItem == "BLOCKED" && lbtype.SelectedItem == "SAVINGS")
                    {
                       
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where ACCOUNTTYPE = 'SAVINGS' AND STATUS = 'BLOCKED'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 5 && lbstatus.SelectedItem == "BLOCKED" && lbtype.SelectedItem == "CURRENT")
                    {
                       
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where ACCOUNTTYPE = 'CURRENT' AND STATUS = 'BLOCKED'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 5 && lbstatus.SelectedItem == "CLOSED" && lbtype.SelectedItem == "ALL")
                    {
                        
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where STATUS = 'CLOSED'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 5 && lbstatus.SelectedItem == "CLOSED" && lbtype.SelectedItem == "SAVINGS")
                    {
                        
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where STATUS = 'CLOSED' AND ACCOUNTTYPE = 'SAVINGS'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                    if (listBox1.SelectedIndex == 5 && lbstatus.SelectedItem == "CLOSED" && lbtype.SelectedItem == "CURRENT")
                    {
                        
                        oc = new OracleConnection(connection);
                        oc.Open();
                        string query = "SELECT a.accountno,c.customerid,c.fullname,a.username,c.dob,c.phone,c.email,a.balance,a.accounttype,a.status,a.createddate,c.address from customers c join accounts a on c.customerid=a.customerid where STATUS = 'CLOSED' AND ACCOUNTTYPE = 'CURRENT'";
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(rd);
                        dataGridView1.DataSource = dt;
                        oc.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void searchacc_Load(object sender, EventArgs e)
        {
            lbtype.SelectedIndex=0; lbstatus.SelectedIndex=0;
        }
    }
}
