using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections;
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
    public partial class freezereq : Form
    {
        string connection = "User Id=system;Password=krisha;Data Source=localhost:1521;";
        OracleConnection oc;
        OracleCommand com;
        OracleDataAdapter ad;
        OracleDataReader rd;
        DataTable dt;
        long accno;
        string st;
        public freezereq()
        {
            InitializeComponent();
        }

        private void freezereq_Load(object sender, EventArgs e)
        {
            try
            {
                oc = new OracleConnection(connection);
                oc.Open();
                string query = "SELECT accountno,requesttype,reason,requestdate,status,todo from freezerequests ";

                com = new OracleCommand(query, oc);
                rd = com.ExecuteReader();
                dt = new DataTable();
                dt.Load(rd);
                dataGridView1.DataSource = dt;
                oc.Close();


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                try
                {
                    if (e.RowIndex < 0)
                        return;
                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                    accno = Convert.ToInt64(row.Cells["accountno"].Value);
                    st = row.Cells["todo"].Value.ToString();
                    oc = new OracleConnection(connection);
                    oc.Open();
                    string query2 = "UPDATE freezerequests set status='ACCEPT' WHERE accountno = " + accno;
                    com = new OracleCommand(query2, oc);
                    com.ExecuteNonQuery();
                    string query;

                    if (st == "FREEZE")
                    {
                        oc = new OracleConnection(connection);
                        oc.Open();
                        query = "UPDATE accounts set status='BLOCKED' where accountno = " + accno;
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                    }
                    else if (st == "UNFREEZE")
                    {
                        oc = new OracleConnection(connection);
                        oc.Open();
                        query = "UPDATE accounts set status='ACTIVE' where accountno = " + accno;
                        com = new OracleCommand(query, oc);
                        rd = com.ExecuteReader();
                    }
                    oc.Close();
                    oc = new OracleConnection(connection);
                    oc.Open();
                    string query4 = "SELECT accountno,requesttype,reason,requestdate,status,todo from freezerequests ";

                    com = new OracleCommand(query4, oc);
                    rd = com.ExecuteReader();
                    dt = new DataTable();
                    dt.Load(rd);
                    dataGridView1.DataSource = dt;
                    oc.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else if (e.ColumnIndex == 1)
            {
                try
                {
                    if (e.RowIndex < 0)
                        return;
                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                    accno = Convert.ToInt64(row.Cells["accountno"].Value);
                    st = row.Cells["todo"].Value.ToString();
                    oc = new OracleConnection(connection);
                    oc.Open();
                    string query2 = "UPDATE freezerequests set status='REJECTED' WHERE accountno = " + accno;
                    com = new OracleCommand(query2, oc);
                    com.ExecuteNonQuery();
                    oc.Close();
                    oc = new OracleConnection(connection);
                    oc.Open();
                    string query5 = "SELECT accountno,requesttype,reason,requestdate,status,todo from freezerequests ";

                    com = new OracleCommand(query5, oc);
                    rd = com.ExecuteReader();
                    dt = new DataTable();
                    dt.Load(rd);
                    dataGridView1.DataSource = dt;
                    oc.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}
