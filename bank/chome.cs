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

    public partial class chome : Form
    {
        string connection = "User Id=system;Password=krisha;Data Source=localhost:1521;";
        OracleConnection oc;
        OracleCommand com;
        OracleDataAdapter ad;
        OracleDataReader rd;
        DataTable dt;


        long accountno;
        long cid, phone, amount, tamount;
        int pin;
        string name, username, password, address, type, email, que, ans, status;
        string dob, cdate, tdate;
        string ttype;

        public chome(long accno)
        {
            InitializeComponent();
            this.accountno = accno;
        }
        private void OpenChildForm(Form childForm)
        {
            panel2.Controls.Clear();

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            panel2.Controls.Add(childForm);
            panel2.Tag = childForm;

            childForm.Show();
        }
        private void chome_Load(object sender, EventArgs e)
        {
            try
            {
                panel1.Visible = true;
                oc = new OracleConnection(connection);
                oc.Open();
                string query = "SELECT c.fullname,a.username,a.accountno,a.password,c.customerid,c.phone,a.balance,a.pin,c.address,a.accounttype,c.email,a.question,a.answer,a.status,c.dob,a.createddate from customers c join accounts a on c.customerid=a.customerid where a.accountno = " + accountno;

                com = new OracleCommand(query, oc);
                rd = com.ExecuteReader();
                if (rd.Read())
                {
                    name = rd["fullname"].ToString();
                    username = rd["username"].ToString();
                    password = rd["password"].ToString();
                    cid = Convert.ToInt32(rd["customerid"]);
                    phone = Convert.ToInt64(rd["phone"]);
                    amount = Convert.ToInt64(rd["balance"]);
                    pin = Convert.ToInt32(rd["pin"]);
                    type = rd["accounttype"].ToString();
                    email = rd["email"].ToString();
                    que = rd["question"].ToString();
                    ans = rd["answer"].ToString();
                    status = rd["status"].ToString();
                    dob = rd["dob"].ToString();
                    cdate = rd["createddate"].ToString();

                }

                label1.Text = "Welcome, " + name;
                lblacc.Text = accountno.ToString();
                lblbal.Text = amount.ToString();
                lbltype.Text = type.ToString();
                lblcdate.Text = cdate.ToString();
                oc.Close();


                oc = new OracleConnection(connection);
                oc.Open();

                string query3 = "SELECT amount, transactiontype, transactiondate, description FROM transactions WHERE accountno = " + accountno + " ORDER BY transactiondate DESC";

                com = new OracleCommand(query3, oc);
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

        private void btndeposite_Click(object sender, EventArgs e)
        {
            deposite deop = new deposite(accountno);
            OpenChildForm(deop);
            panel1.Visible = false;
        }

        private void btntrans_Click(object sender, EventArgs e)
        {
            trasfer tras = new trasfer(accountno);
            OpenChildForm(tras);
            panel1.Visible = false;
        }

        private void btnwith_Click(object sender, EventArgs e)
        {
            withdraw with = new withdraw(accountno);
            OpenChildForm(with);
            panel1.Visible = false;
        }

        private void btnmini_Click(object sender, EventArgs e)
        {
            ministate mins = new ministate(accountno);
            OpenChildForm(mins);
            panel1.Visible = false;
        }
    }
}
