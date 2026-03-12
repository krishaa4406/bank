namespace bank
{
    partial class signinuser
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(signinuser));
            label1 = new Label();
            lblname = new Label();
            lbldob = new Label();
            lblcon = new Label();
            lblusername = new Label();
            lblemail = new Label();
            lbltype = new Label();
            lblpass = new Label();
            lblconfirm = new Label();
            txtname = new TextBox();
            txtcon = new TextBox();
            txtusername = new TextBox();
            txtemail = new TextBox();
            txtpass = new TextBox();
            txtconfirm = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            listBox1 = new ListBox();
            btnsign = new Button();
            lblaccountno = new Label();
            txtaccountno = new TextBox();
            btnverify = new Button();
            panel1 = new Panel();
            gbcreate = new GroupBox();
            txtans = new TextBox();
            txtque = new TextBox();
            lblsecans = new Label();
            lblsec = new Label();
            gbverification = new GroupBox();
            panel1.SuspendLayout();
            gbcreate.SuspendLayout();
            gbverification.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Sylfaen", 16.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.WindowFrame;
            label1.Location = new Point(407, 25);
            label1.Name = "label1";
            label1.Size = new Size(189, 39);
            label1.TabIndex = 0;
            label1.Text = "Sign Up Page";
            // 
            // lblname
            // 
            lblname.AutoSize = true;
            lblname.Font = new Font("Segoe UI", 10F);
            lblname.ForeColor = Color.Indigo;
            lblname.Location = new Point(103, 142);
            lblname.Name = "lblname";
            lblname.Size = new Size(56, 23);
            lblname.TabIndex = 1;
            lblname.Text = "Name";
            // 
            // lbldob
            // 
            lbldob.AutoSize = true;
            lbldob.Font = new Font("Segoe UI", 10F);
            lbldob.ForeColor = Color.Indigo;
            lbldob.Location = new Point(52, 212);
            lbldob.Name = "lbldob";
            lbldob.Size = new Size(107, 23);
            lbldob.TabIndex = 2;
            lbldob.Text = "Date of Birth";
            // 
            // lblcon
            // 
            lblcon.AutoSize = true;
            lblcon.Font = new Font("Segoe UI", 10F);
            lblcon.ForeColor = Color.Indigo;
            lblcon.Location = new Point(57, 292);
            lblcon.Name = "lblcon";
            lblcon.Size = new Size(102, 23);
            lblcon.TabIndex = 3;
            lblcon.Text = "Contact No.";
            // 
            // lblusername
            // 
            lblusername.AutoSize = true;
            lblusername.Font = new Font("Segoe UI", 10F);
            lblusername.ForeColor = Color.Indigo;
            lblusername.Location = new Point(6, 58);
            lblusername.Name = "lblusername";
            lblusername.Size = new Size(150, 23);
            lblusername.TabIndex = 4;
            lblusername.Text = "Create User Name";
            // 
            // lblemail
            // 
            lblemail.AutoSize = true;
            lblemail.Font = new Font("Segoe UI", 10F);
            lblemail.ForeColor = Color.Indigo;
            lblemail.Location = new Point(86, 365);
            lblemail.Name = "lblemail";
            lblemail.Size = new Size(73, 23);
            lblemail.TabIndex = 5;
            lblemail.Text = "Email ID";
            // 
            // lbltype
            // 
            lbltype.AutoSize = true;
            lbltype.Font = new Font("Segoe UI", 10F);
            lbltype.ForeColor = Color.Indigo;
            lbltype.Location = new Point(46, 440);
            lbltype.Name = "lbltype";
            lbltype.Size = new Size(113, 23);
            lbltype.TabIndex = 6;
            lbltype.Text = "Account Type";
            // 
            // lblpass
            // 
            lblpass.AutoSize = true;
            lblpass.Font = new Font("Segoe UI", 10F);
            lblpass.ForeColor = Color.Indigo;
            lblpass.Location = new Point(1, 150);
            lblpass.Name = "lblpass";
            lblpass.Size = new Size(155, 23);
            lblpass.TabIndex = 7;
            lblpass.Text = "Generate Password";
            // 
            // lblconfirm
            // 
            lblconfirm.AutoSize = true;
            lblconfirm.Font = new Font("Segoe UI", 10F);
            lblconfirm.ForeColor = Color.Indigo;
            lblconfirm.Location = new Point(10, 233);
            lblconfirm.Name = "lblconfirm";
            lblconfirm.Size = new Size(146, 23);
            lblconfirm.TabIndex = 8;
            lblconfirm.Text = "Confirm Password";
            lblconfirm.Click += lblconfirm_Click;
            // 
            // txtname
            // 
            txtname.Font = new Font("Segoe UI", 9F);
            txtname.Location = new Point(180, 138);
            txtname.Name = "txtname";
            txtname.Size = new Size(232, 27);
            txtname.TabIndex = 20;
            txtname.TextChanged += txtname_TextChanged;
            // 
            // txtcon
            // 
            txtcon.Font = new Font("Segoe UI", 9F);
            txtcon.Location = new Point(180, 288);
            txtcon.Name = "txtcon";
            txtcon.Size = new Size(232, 27);
            txtcon.TabIndex = 10;
            txtcon.TextChanged += txtcon_TextChanged;
            // 
            // txtusername
            // 
            txtusername.Font = new Font("Segoe UI", 9F);
            txtusername.Location = new Point(186, 54);
            txtusername.Name = "txtusername";
            txtusername.Size = new Size(213, 27);
            txtusername.TabIndex = 11;
            txtusername.TextChanged += txtusername_TextChanged;
            // 
            // txtemail
            // 
            txtemail.Font = new Font("Segoe UI", 9F);
            txtemail.Location = new Point(180, 361);
            txtemail.Name = "txtemail";
            txtemail.Size = new Size(232, 27);
            txtemail.TabIndex = 12;
            txtemail.TextChanged += txtemail_TextChanged;
            // 
            // txtpass
            // 
            txtpass.Font = new Font("Segoe UI", 9F);
            txtpass.Location = new Point(186, 146);
            txtpass.MaxLength = 256;
            txtpass.Name = "txtpass";
            txtpass.PasswordChar = '*';
            txtpass.Size = new Size(213, 27);
            txtpass.TabIndex = 13;
            txtpass.TextChanged += txtpass_TextChanged;
            // 
            // txtconfirm
            // 
            txtconfirm.Font = new Font("Segoe UI", 9F);
            txtconfirm.Location = new Point(186, 229);
            txtconfirm.MaxLength = 256;
            txtconfirm.Name = "txtconfirm";
            txtconfirm.PasswordChar = '*';
            txtconfirm.Size = new Size(213, 27);
            txtconfirm.TabIndex = 14;
            txtconfirm.TextChanged += txtconfirm_TextChanged;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Font = new Font("Segoe UI", 9F);
            dateTimePicker1.Location = new Point(180, 208);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(232, 27);
            dateTimePicker1.TabIndex = 15;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // listBox1
            // 
            listBox1.Font = new Font("Segoe UI", 9F);
            listBox1.FormattingEnabled = true;
            listBox1.Items.AddRange(new object[] { "SAVINGS", "CURRENT" });
            listBox1.Location = new Point(180, 439);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(232, 24);
            listBox1.TabIndex = 16;
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // btnsign
            // 
            btnsign.Font = new Font("Segoe UI", 9F);
            btnsign.Location = new Point(186, 505);
            btnsign.Name = "btnsign";
            btnsign.Size = new Size(94, 29);
            btnsign.TabIndex = 17;
            btnsign.Text = "Create Account";
            btnsign.UseVisualStyleBackColor = true;
            btnsign.Click += btnsign_Click;
            // 
            // lblaccountno
            // 
            lblaccountno.AutoSize = true;
            lblaccountno.Font = new Font("Segoe UI", 10F);
            lblaccountno.ForeColor = Color.Indigo;
            lblaccountno.Location = new Point(51, 63);
            lblaccountno.Name = "lblaccountno";
            lblaccountno.Size = new Size(108, 23);
            lblaccountno.TabIndex = 19;
            lblaccountno.Text = "Account NO.";
            // 
            // txtaccountno
            // 
            txtaccountno.Font = new Font("Segoe UI", 9F);
            txtaccountno.Location = new Point(180, 59);
            txtaccountno.Name = "txtaccountno";
            txtaccountno.Size = new Size(232, 27);
            txtaccountno.TabIndex = 9;
            txtaccountno.TextChanged += txtaccountno_TextChanged;
            // 
            // btnverify
            // 
            btnverify.Font = new Font("Segoe UI", 9F);
            btnverify.Location = new Point(169, 510);
            btnverify.Name = "btnverify";
            btnverify.Size = new Size(94, 29);
            btnverify.TabIndex = 21;
            btnverify.Text = "Verify";
            btnverify.UseVisualStyleBackColor = true;
            btnverify.Click += btnverify_Click;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.BackColor = Color.Gainsboro;
            panel1.Controls.Add(gbcreate);
            panel1.Controls.Add(gbverification);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(275, 29);
            panel1.Name = "panel1";
            panel1.Size = new Size(980, 694);
            panel1.TabIndex = 23;
            // 
            // gbcreate
            // 
            gbcreate.Controls.Add(txtans);
            gbcreate.Controls.Add(txtque);
            gbcreate.Controls.Add(lblsecans);
            gbcreate.Controls.Add(lblsec);
            gbcreate.Controls.Add(txtusername);
            gbcreate.Controls.Add(lblconfirm);
            gbcreate.Controls.Add(btnsign);
            gbcreate.Controls.Add(txtpass);
            gbcreate.Controls.Add(lblpass);
            gbcreate.Controls.Add(lblusername);
            gbcreate.Controls.Add(txtconfirm);
            gbcreate.Enabled = false;
            gbcreate.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            gbcreate.ForeColor = SystemColors.WindowFrame;
            gbcreate.Location = new Point(506, 122);
            gbcreate.Name = "gbcreate";
            gbcreate.Size = new Size(438, 569);
            gbcreate.TabIndex = 23;
            gbcreate.TabStop = false;
            gbcreate.Text = "Sign Up";
            // 
            // txtans
            // 
            txtans.Font = new Font("Segoe UI", 9F);
            txtans.Location = new Point(186, 402);
            txtans.MaxLength = 256;
            txtans.Name = "txtans";
            txtans.Size = new Size(213, 27);
            txtans.TabIndex = 21;
            txtans.TextChanged += txtans_TextChanged;
            // 
            // txtque
            // 
            txtque.Font = new Font("Segoe UI", 9F);
            txtque.Location = new Point(186, 317);
            txtque.MaxLength = 256;
            txtque.Name = "txtque";
            txtque.PlaceholderText = "e.g, Fav food?";
            txtque.Size = new Size(213, 27);
            txtque.TabIndex = 20;
            txtque.TextChanged += txtque_TextChanged;
            // 
            // lblsecans
            // 
            lblsecans.AutoSize = true;
            lblsecans.Font = new Font("Segoe UI", 10F);
            lblsecans.ForeColor = Color.Indigo;
            lblsecans.Location = new Point(91, 406);
            lblsecans.Name = "lblsecans";
            lblsecans.Size = new Size(65, 23);
            lblsecans.TabIndex = 19;
            lblsecans.Text = "Answer";
            // 
            // lblsec
            // 
            lblsec.AutoSize = true;
            lblsec.Font = new Font("Segoe UI", 10F);
            lblsec.ForeColor = Color.Indigo;
            lblsec.Location = new Point(12, 321);
            lblsec.Name = "lblsec";
            lblsec.Size = new Size(144, 23);
            lblsec.TabIndex = 18;
            lblsec.Text = "Security Question";
            // 
            // gbverification
            // 
            gbverification.Controls.Add(txtaccountno);
            gbverification.Controls.Add(txtname);
            gbverification.Controls.Add(txtcon);
            gbverification.Controls.Add(txtemail);
            gbverification.Controls.Add(lbltype);
            gbverification.Controls.Add(btnverify);
            gbverification.Controls.Add(dateTimePicker1);
            gbverification.Controls.Add(lblname);
            gbverification.Controls.Add(lblemail);
            gbverification.Controls.Add(listBox1);
            gbverification.Controls.Add(lbldob);
            gbverification.Controls.Add(lblcon);
            gbverification.Controls.Add(lblaccountno);
            gbverification.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            gbverification.ForeColor = SystemColors.WindowFrame;
            gbverification.Location = new Point(24, 117);
            gbverification.Name = "gbverification";
            gbverification.Size = new Size(476, 556);
            gbverification.TabIndex = 22;
            gbverification.TabStop = false;
            gbverification.Text = "Verification";
            // 
            // signinuser
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1525, 752);
            Controls.Add(panel1);
            Name = "signinuser";
            ShowIcon = false;
            Load += signinuser_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            gbcreate.ResumeLayout(false);
            gbcreate.PerformLayout();
            gbverification.ResumeLayout(false);
            gbverification.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label lblname;
        private Label lbldob;
        private Label lblcon;
        private Label lblusername;
        private Label lblemail;
        private Label lbltype;
        private Label lblpass;
        private Label lblconfirm;
        private TextBox txtname;
        private TextBox txtcon;
        private TextBox txtusername;
        private TextBox txtemail;
        private TextBox txtpass;
        private TextBox txtconfirm;
        private DateTimePicker dateTimePicker1;
        private ListBox listBox1;
        private Button btnsign;
        private Label lblaccountno;
        private TextBox txtaccountno;
        private Button btnverify;
        private Panel panel1;
        private GroupBox gbverification;
        private GroupBox gbcreate;
        private TextBox txtans;
        private TextBox txtque;
        private Label lblsecans;
        private Label lblsec;
    }
}