namespace bank
{
    partial class resetpassword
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(resetpassword));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            lblreset = new Label();
            txtusername = new TextBox();
            txtcon = new TextBox();
            txtrest = new TextBox();
            btnverify = new Button();
            btnreset = new Button();
            lblconfirm = new Label();
            txtconfirm = new TextBox();
            panel1 = new Panel();
            label5 = new Label();
            txtans = new TextBox();
            txtsequrity = new TextBox();
            label4 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Georgia", 16.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.SeaShell;
            label1.Location = new Point(164, 46);
            label1.Name = "label1";
            label1.Size = new Size(250, 34);
            label1.TabIndex = 0;
            label1.Text = "Reset Password";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Palatino Linotype", 10.2F, FontStyle.Bold);
            label2.ForeColor = Color.Azure;
            label2.Location = new Point(174, 134);
            label2.Name = "label2";
            label2.Size = new Size(96, 23);
            label2.TabIndex = 1;
            label2.Text = "User Name";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Palatino Linotype", 10.2F, FontStyle.Bold);
            label3.ForeColor = Color.Azure;
            label3.Location = new Point(164, 220);
            label3.Name = "label3";
            label3.Size = new Size(106, 23);
            label3.TabIndex = 2;
            label3.Text = "Contact NO.";
            // 
            // lblreset
            // 
            lblreset.AutoSize = true;
            lblreset.Enabled = false;
            lblreset.Font = new Font("Palatino Linotype", 10.2F, FontStyle.Bold);
            lblreset.ForeColor = Color.Azure;
            lblreset.Location = new Point(140, 477);
            lblreset.Name = "lblreset";
            lblreset.Size = new Size(130, 23);
            lblreset.TabIndex = 3;
            lblreset.Text = "Reset Password";
            // 
            // txtusername
            // 
            txtusername.Location = new Point(301, 130);
            txtusername.Name = "txtusername";
            txtusername.Size = new Size(212, 27);
            txtusername.TabIndex = 4;
            txtusername.TextChanged += txtusername_TextChanged;
            // 
            // txtcon
            // 
            txtcon.Location = new Point(301, 216);
            txtcon.Name = "txtcon";
            txtcon.Size = new Size(212, 27);
            txtcon.TabIndex = 5;
            txtcon.TextChanged += txtcon_TextChanged;
            // 
            // txtrest
            // 
            txtrest.Enabled = false;
            txtrest.Location = new Point(301, 473);
            txtrest.Name = "txtrest";
            txtrest.PasswordChar = '*';
            txtrest.Size = new Size(212, 27);
            txtrest.TabIndex = 6;
            txtrest.TextChanged += txtrest_TextChanged;
            // 
            // btnverify
            // 
            btnverify.Location = new Point(243, 428);
            btnverify.Name = "btnverify";
            btnverify.Size = new Size(94, 29);
            btnverify.TabIndex = 7;
            btnverify.Text = "Verify";
            btnverify.UseVisualStyleBackColor = true;
            btnverify.Click += button1_Click;
            // 
            // btnreset
            // 
            btnreset.Enabled = false;
            btnreset.Location = new Point(243, 614);
            btnreset.Name = "btnreset";
            btnreset.Size = new Size(94, 29);
            btnreset.TabIndex = 8;
            btnreset.Text = "Reset";
            btnreset.UseVisualStyleBackColor = true;
            btnreset.Click += btnreset_Click;
            // 
            // lblconfirm
            // 
            lblconfirm.AutoSize = true;
            lblconfirm.Enabled = false;
            lblconfirm.Font = new Font("Palatino Linotype", 10.2F, FontStyle.Bold);
            lblconfirm.ForeColor = Color.Azure;
            lblconfirm.Location = new Point(73, 560);
            lblconfirm.Name = "lblconfirm";
            lblconfirm.Size = new Size(197, 23);
            lblconfirm.TabIndex = 9;
            lblconfirm.Text = "Confirm Reset Password";
            // 
            // txtconfirm
            // 
            txtconfirm.Enabled = false;
            txtconfirm.Location = new Point(301, 556);
            txtconfirm.Name = "txtconfirm";
            txtconfirm.PasswordChar = '*';
            txtconfirm.Size = new Size(212, 27);
            txtconfirm.TabIndex = 10;
            txtconfirm.TextChanged += txtconfirm_TextChanged;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.BackColor = Color.FromArgb(66, 99, 133);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(txtans);
            panel1.Controls.Add(txtsequrity);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(txtconfirm);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(lblconfirm);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(btnreset);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(btnverify);
            panel1.Controls.Add(lblreset);
            panel1.Controls.Add(txtrest);
            panel1.Controls.Add(txtusername);
            panel1.Controls.Add(txtcon);
            panel1.Location = new Point(437, 21);
            panel1.Name = "panel1";
            panel1.Size = new Size(592, 658);
            panel1.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Palatino Linotype", 10.2F, FontStyle.Bold);
            label5.ForeColor = Color.Azure;
            label5.Location = new Point(200, 377);
            label5.Name = "label5";
            label5.Size = new Size(70, 23);
            label5.TabIndex = 14;
            label5.Text = "Answer";
            // 
            // txtans
            // 
            txtans.Location = new Point(301, 373);
            txtans.Name = "txtans";
            txtans.Size = new Size(212, 27);
            txtans.TabIndex = 13;
            txtans.TextChanged += txtans_TextChanged;
            // 
            // txtsequrity
            // 
            txtsequrity.Location = new Point(301, 295);
            txtsequrity.Name = "txtsequrity";
            txtsequrity.ReadOnly = true;
            txtsequrity.Size = new Size(212, 27);
            txtsequrity.TabIndex = 12;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Palatino Linotype", 10.2F, FontStyle.Bold);
            label4.ForeColor = Color.Azure;
            label4.Location = new Point(123, 299);
            label4.Name = "label4";
            label4.Size = new Size(147, 23);
            label4.TabIndex = 11;
            label4.Text = "Security Question";
            // 
            // resetpassword
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1403, 702);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "resetpassword";
            ShowIcon = false;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label lblreset;
        private TextBox txtusername;
        private TextBox txtcon;
        private TextBox txtrest;
        private Button btnverify;
        private Button btnreset;
        private Label lblconfirm;
        private TextBox txtconfirm;
        private Panel panel1;
        private Label label5;
        private TextBox txtans;
        private TextBox txtsequrity;
        private Label label4;
    }
}