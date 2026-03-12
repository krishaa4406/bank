namespace bank
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            lbluser = new Label();
            lblusername = new Label();
            lblpass = new Label();
            lbuser = new ListBox();
            txtusername = new TextBox();
            txtpass = new TextBox();
            btnlogin = new Button();
            lblrole = new Label();
            lbrole = new ListBox();
            linkpin = new LinkLabel();
            lblsignin = new LinkLabel();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.FlatStyle = FlatStyle.Popup;
            label1.Font = new Font("Garamond", 16.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.SaddleBrown;
            label1.Location = new Point(213, 32);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(138, 33);
            label1.TabIndex = 0;
            label1.Text = "JBK Bank";
            // 
            // lbluser
            // 
            lbluser.AutoSize = true;
            lbluser.Font = new Font("Sitka Small", 10.1999989F);
            lbluser.ForeColor = Color.MidnightBlue;
            lbluser.Location = new Point(191, 112);
            lbluser.Margin = new Padding(4, 0, 4, 0);
            lbluser.Name = "lbluser";
            lbluser.Size = new Size(50, 24);
            lbluser.TabIndex = 1;
            lbluser.Text = "User";
            // 
            // lblusername
            // 
            lblusername.AutoSize = true;
            lblusername.Font = new Font("Sitka Small", 10.1999989F);
            lblusername.ForeColor = Color.MidnightBlue;
            lblusername.Location = new Point(136, 194);
            lblusername.Margin = new Padding(4, 0, 4, 0);
            lblusername.Name = "lblusername";
            lblusername.Size = new Size(105, 24);
            lblusername.TabIndex = 2;
            lblusername.Text = "User Name";
            lblusername.Click += lblusername_Click;
            // 
            // lblpass
            // 
            lblpass.AutoSize = true;
            lblpass.Font = new Font("Sitka Small", 10.1999989F);
            lblpass.ForeColor = Color.MidnightBlue;
            lblpass.Location = new Point(148, 273);
            lblpass.Margin = new Padding(4, 0, 4, 0);
            lblpass.Name = "lblpass";
            lblpass.Size = new Size(93, 24);
            lblpass.TabIndex = 3;
            lblpass.Text = "Password";
            // 
            // lbuser
            // 
            lbuser.FormattingEnabled = true;
            lbuser.ItemHeight = 23;
            lbuser.Items.AddRange(new object[] { "Customer", "Admin-Staff" });
            lbuser.Location = new Point(275, 109);
            lbuser.Margin = new Padding(4);
            lbuser.Name = "lbuser";
            lbuser.Size = new Size(168, 27);
            lbuser.TabIndex = 4;
            lbuser.SelectedIndexChanged += lbuser_SelectedIndexChanged;
            // 
            // txtusername
            // 
            txtusername.Location = new Point(275, 188);
            txtusername.Margin = new Padding(4);
            txtusername.Name = "txtusername";
            txtusername.Size = new Size(168, 30);
            txtusername.TabIndex = 5;
            txtusername.TextChanged += txtusername_TextChanged;
            // 
            // txtpass
            // 
            txtpass.Location = new Point(275, 267);
            txtpass.Margin = new Padding(4);
            txtpass.Name = "txtpass";
            txtpass.PasswordChar = '*';
            txtpass.Size = new Size(168, 30);
            txtpass.TabIndex = 6;
            txtpass.TextChanged += txtpass_TextChanged;
            // 
            // btnlogin
            // 
            btnlogin.ForeColor = Color.MidnightBlue;
            btnlogin.Location = new Point(222, 417);
            btnlogin.Margin = new Padding(4);
            btnlogin.Name = "btnlogin";
            btnlogin.Size = new Size(106, 33);
            btnlogin.TabIndex = 7;
            btnlogin.Text = "Login";
            btnlogin.UseVisualStyleBackColor = true;
            btnlogin.Click += btnlogin_Click;
            // 
            // lblrole
            // 
            lblrole.AutoSize = true;
            lblrole.Font = new Font("Sitka Small", 10.1999989F);
            lblrole.ForeColor = Color.MidnightBlue;
            lblrole.Location = new Point(193, 347);
            lblrole.Name = "lblrole";
            lblrole.Size = new Size(48, 24);
            lblrole.TabIndex = 9;
            lblrole.Text = "Role";
            lblrole.Visible = false;
            lblrole.Click += lblrole_Click;
            // 
            // lbrole
            // 
            lbrole.FormattingEnabled = true;
            lbrole.ItemHeight = 23;
            lbrole.Items.AddRange(new object[] { "ADMIN", "STAFF" });
            lbrole.Location = new Point(275, 344);
            lbrole.Name = "lbrole";
            lbrole.Size = new Size(168, 27);
            lbrole.TabIndex = 10;
            lbrole.Visible = false;
            lbrole.SelectedIndexChanged += lbrole_SelectedIndexChanged;
            // 
            // linkpin
            // 
            linkpin.AutoSize = true;
            linkpin.Font = new Font("Segoe UI", 9F);
            linkpin.LinkColor = Color.RosyBrown;
            linkpin.Location = new Point(213, 467);
            linkpin.Name = "linkpin";
            linkpin.Size = new Size(118, 20);
            linkpin.TabIndex = 11;
            linkpin.TabStop = true;
            linkpin.Text = "Forgot Password";
            linkpin.VisitedLinkColor = Color.Blue;
            linkpin.LinkClicked += linkpin_LinkClicked;
            // 
            // lblsignin
            // 
            lblsignin.AutoSize = true;
            lblsignin.Font = new Font("Segoe UI", 9F);
            lblsignin.LinkColor = Color.RosyBrown;
            lblsignin.Location = new Point(177, 499);
            lblsignin.Name = "lblsignin";
            lblsignin.Size = new Size(197, 20);
            lblsignin.TabIndex = 12;
            lblsignin.TabStop = true;
            lblsignin.Text = "Haven't Account yet? Sign In";
            lblsignin.Visible = false;
            lblsignin.LinkClicked += signin_LinkClicked;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.AutoSize = true;
            panel1.BackColor = Color.Linen;
            panel1.BackgroundImageLayout = ImageLayout.Center;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(lblsignin);
            panel1.Controls.Add(lbluser);
            panel1.Controls.Add(linkpin);
            panel1.Controls.Add(lblusername);
            panel1.Controls.Add(lbrole);
            panel1.Controls.Add(lblpass);
            panel1.Controls.Add(lblrole);
            panel1.Controls.Add(lbuser);
            panel1.Controls.Add(btnlogin);
            panel1.Controls.Add(txtusername);
            panel1.Controls.Add(txtpass);
            panel1.Location = new Point(461, 101);
            panel1.Name = "panel1";
            panel1.Size = new Size(555, 549);
            panel1.TabIndex = 13;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1466, 747);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 10F);
            Margin = new Padding(4);
            Name = "Form1";
            ShowIcon = false;
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lbluser;
        private Label lblusername;
        private Label lblpass;
        private ListBox lbuser;
        private TextBox txtusername;
        private TextBox txtpass;
        private Button btnlogin;
        private Label lblrole;
        private ListBox lbrole;
        private LinkLabel linkpin;
        private LinkLabel lblsignin;
        private Panel panel1;
    }
}
