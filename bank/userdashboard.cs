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
    public partial class userdashboard : Form
    {
        string uname;
        
        public userdashboard(string username)
        {
            InitializeComponent();
            this.uname = username;
        }
        private void OpenChildForm(Form childForm)
        {
            panel3.Controls.Clear();

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            panel3.Controls.Add(childForm);
            panel3.Tag = childForm;

            childForm.Show();
        }
        private void userdashboard_Load(object sender, EventArgs e)
        {
            dashboardov dashov = new dashboardov(uname);
            OpenChildForm(dashov);
        }


        private void homeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dashboardov db = new dashboardov(uname);
            OpenChildForm(db);
        }

        private void checkBalanaceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            viewcustomers vc = new viewcustomers();
            OpenChildForm(vc);
        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            searchacc sa = new searchacc();
            OpenChildForm(sa);
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            editcus ec = new editcus();
            OpenChildForm(ec);
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            addcus ac = new addcus();
            OpenChildForm(ac);
        }

        private void logOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            delectcus dc = new delectcus();
            OpenChildForm(dc);
        }

        private void depositeToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            viewaacounts va = new viewaacounts();
            OpenChildForm(va);
        }

        private void tToolStripMenuItem_Click(object sender, EventArgs e)
        {
            activeacc aa = new activeacc();
            OpenChildForm(aa);
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            viewall vaa = new viewall();
            OpenChildForm(vaa);
        }

        private void miniStatementsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            closeacc ca = new closeacc();
            OpenChildForm(ca);
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            freezereq frq = new freezereq();
            OpenChildForm(frq);
        }

        private void viewProfileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            today td = new today();
            OpenChildForm(td);
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            thismonth tm = new thismonth();
            OpenChildForm(tm);
        }

        private void updateProfileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tranacc tsa = new tranacc();
            OpenChildForm(tsa);
        }

        private void logOutToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 form = new Form1();
            form.Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 form = new Form1();
            form.Show();
        }
    }
}
