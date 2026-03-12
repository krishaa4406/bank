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
    public partial class customerdashboard : Form
    {
        long accountno;
        public customerdashboard(long accno)
        {
            InitializeComponent();
            accountno = accno;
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
        
        public void LoadFormInPanel(Form frm)
        {
            panel2.Controls.Clear();
            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;
            panel2.Controls.Add(frm);
            frm.Show();
        }
        private void logOutToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form1 f = new Form1();


            this.Hide();
            f.Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Form1 f = new Form1();


            this.Hide();
            f.Show();
        }

        private void homeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            chome home = new chome(accountno);
            OpenChildForm(home);
        }

        private void customerdashboard_Load(object sender, EventArgs e)
        {
            panel1.BackColor = Color.White;
            chome home = new chome(accountno);
            OpenChildForm(home);
        }

        private void changePINToolStripMenuItem_Click(object sender, EventArgs e)
        {
            cahngepin cpin = new cahngepin(accountno, this);
            OpenChildForm(cpin);

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void logOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            freeze cf = new freeze(accountno);
            OpenChildForm(cf);
        }

        private void checkBalanaceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            checkbal cbal = new checkbal(accountno);
            OpenChildForm(cbal);
        }

        private void depositeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            deposite des = new deposite(accountno);
            OpenChildForm(des);
        }

        private void withdrawToolStripMenuItem_Click(object sender, EventArgs e)
        {
            withdraw wd = new withdraw(accountno);
            OpenChildForm(wd);
        }

        private void tToolStripMenuItem_Click(object sender, EventArgs e)
        {
            trasfer ts = new trasfer(accountno);
            OpenChildForm(ts);
        }

        private void miniStatementsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ministate mn = new ministate(accountno);
            OpenChildForm(mn);
        }

        private void viewProfileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            viewprofile vf = new viewprofile(accountno);
            OpenChildForm(vf);
        }

        private void updateProfileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            updateprofile up = new updateprofile(accountno);
            OpenChildForm(up);
        }
    }

}
