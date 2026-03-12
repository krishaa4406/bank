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
    public partial class updateprofile : Form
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
        public updateprofile(long accno)
        {
            InitializeComponent();
            this.accountno = accno;
        }

        private void updateprofile_Load(object sender, EventArgs e)
        {
            try
            {

                oc = new OracleConnection(connection);
                oc.Open();
                string query = "SELECT c.fullname,a.username,a.accountno,a.password,c.customerid,c.phone,a.balance,a.pin,c.address,a.accounttype,c.email,a.status,c.dob,a.createddate from customers c join accounts a on c.customerid=a.customerid where a.accountno = " + accountno;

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
                    status = rd["status"].ToString();
                    dob = rd["dob"].ToString();
                    cdate = rd["createddate"].ToString();
                    address = rd["address"].ToString();

                }
                txtaccno.Text = accountno.ToString();
                txtaddress.Text = address;
                txtbal.Text = amount.ToString();
                txtcon.Text = phone.ToString();
                txtdob.Text = dob.ToString();
                txtemail.Text = email;

                txtname.Text = name;
                txtopendate.Text = cdate;
                txtstatus.Text = status;
                txttype.Text = type;
                oc.Close();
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
                long cphone;

                if (!long.TryParse(txtcon.Text, out cphone))
                {
                    MessageBox.Show("Conctact No. must be Numeric");
                    txtcon.Focus();
                    return;
                }
                else if (txtcon.Text.Length != 10)
                {
                    MessageBox.Show("Conctact No. must be in 10 digits");
                    txtcon.Focus();
                    return;
                }
                else
                {
                    name = txtname.Text;
                    phone = Convert.ToInt64(txtcon.Text);
                    email = txtemail.Text;
                    address = txtaddress.Text;
                    oc = new OracleConnection(connection);
                    oc.Open();
                    string query = "UPDATE customers set fullname = '" + name + "' , phone = " + phone + " , email = '" + email + "' , address = '" + address + "'" + " where customerid = " + cid;

                    com = new OracleCommand(query, oc);
                    com.ExecuteNonQuery();
                    MessageBox.Show("Profile is updated");
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
