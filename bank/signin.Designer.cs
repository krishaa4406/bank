namespace bank
{
    partial class signin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(signin));
            label1 = new Label();
            label2 = new Label();
            txtaccno = new TextBox();
            btnverify = new Button();
            lblusername = new Label();
            lblpin = new Label();
            txtusername = new TextBox();
            txtpin = new TextBox();
            btnreset = new Button();
            label3 = new Label();
            txtcon = new TextBox();
            lblconfirm = new Label();
            txtconfirm = new TextBox();
            panel1 = new Panel();
            txtans = new TextBox();
            txtque = new TextBox();
            label5 = new Label();
            label4 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Georgia", 16.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.SeaShell;
            label1.Location = new Point(141, 21);
            label1.Name = "label1";
            label1.Size = new Size(257, 34);
            label1.TabIndex = 0;
            label1.Text = " Reset Password";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Palatino Linotype", 10.2F, FontStyle.Bold);
            label2.ForeColor = Color.Azure;
            label2.Location = new Point(141, 91);
            label2.Name = "label2";
            label2.Size = new Size(110, 23);
            label2.TabIndex = 1;
            label2.Text = "Account NO.";
            // 
            // txtaccno
            // 
            txtaccno.Location = new Point(284, 87);
            txtaccno.Name = "txtaccno";
            txtaccno.Size = new Size(186, 27);
            txtaccno.TabIndex = 2;
            txtaccno.TextChanged += txtaccno_TextChanged;
            // 
            // btnverify
            // 
            btnverify.Location = new Point(223, 458);
            btnverify.Name = "btnverify";
            btnverify.Size = new Size(94, 29);
            btnverify.TabIndex = 3;
            btnverify.Text = "Verify";
            btnverify.UseVisualStyleBackColor = true;
            btnverify.Click += btnverify_Click;
            // 
            // lblusername
            // 
            lblusername.AutoSize = true;
            lblusername.Font = new Font("Palatino Linotype", 10.2F, FontStyle.Bold);
            lblusername.ForeColor = Color.Azure;
            lblusername.Location = new Point(155, 172);
            lblusername.Name = "lblusername";
            lblusername.Size = new Size(96, 23);
            lblusername.TabIndex = 4;
            lblusername.Text = "User Name";
            // 
            // lblpin
            // 
            lblpin.AutoSize = true;
            lblpin.Enabled = false;
            lblpin.Font = new Font("Palatino Linotype", 10.2F, FontStyle.Bold);
            lblpin.ForeColor = Color.Azure;
            lblpin.Location = new Point(167, 506);
            lblpin.Name = "lblpin";
            lblpin.Size = new Size(84, 23);
            lblpin.TabIndex = 5;
            lblpin.Text = "Password";
            lblpin.Click += lblpin_Click;
            // 
            // txtusername
            // 
            txtusername.Location = new Point(284, 168);
            txtusername.Name = "txtusername";
            txtusername.Size = new Size(186, 27);
            txtusername.TabIndex = 6;
            txtusername.TextChanged += txtusername_TextChanged;
            // 
            // txtpin
            // 
            txtpin.Enabled = false;
            txtpin.Location = new Point(284, 502);
            txtpin.Name = "txtpin";
            txtpin.PasswordChar = '*';
            txtpin.Size = new Size(186, 27);
            txtpin.TabIndex = 7;
            txtpin.TextChanged += txtpin_TextChanged;
            // 
            // btnreset
            // 
            btnreset.Enabled = false;
            btnreset.Location = new Point(223, 646);
            btnreset.Name = "btnreset";
            btnreset.Size = new Size(94, 29);
            btnreset.TabIndex = 8;
            btnreset.Text = "Reset";
            btnreset.UseVisualStyleBackColor = true;
            btnreset.Click += btnreset_Click_1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Palatino Linotype", 10.2F, FontStyle.Bold);
            label3.ForeColor = Color.Azure;
            label3.Location = new Point(145, 253);
            label3.Name = "label3";
            label3.Size = new Size(106, 23);
            label3.TabIndex = 9;
            label3.Text = "Contact NO.";
            // 
            // txtcon
            // 
            txtcon.Location = new Point(284, 249);
            txtcon.Name = "txtcon";
            txtcon.Size = new Size(186, 27);
            txtcon.TabIndex = 10;
            txtcon.TextChanged += txtcon_TextChanged;
            // 
            // lblconfirm
            // 
            lblconfirm.AutoSize = true;
            lblconfirm.Enabled = false;
            lblconfirm.Font = new Font("Palatino Linotype", 10.2F, FontStyle.Bold);
            lblconfirm.ForeColor = Color.Azure;
            lblconfirm.Location = new Point(100, 586);
            lblconfirm.Name = "lblconfirm";
            lblconfirm.Size = new Size(151, 23);
            lblconfirm.TabIndex = 11;
            lblconfirm.Text = "Confirm Password";
            // 
            // txtconfirm
            // 
            txtconfirm.Enabled = false;
            txtconfirm.Location = new Point(284, 582);
            txtconfirm.Name = "txtconfirm";
            txtconfirm.PasswordChar = '*';
            txtconfirm.Size = new Size(186, 27);
            txtconfirm.TabIndex = 12;
            txtconfirm.TextChanged += txtconfirm_TextChanged_1;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.BackColor = Color.FromArgb(66, 99, 133);
            panel1.Controls.Add(txtans);
            panel1.Controls.Add(txtque);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(lblpin);
            panel1.Controls.Add(btnverify);
            panel1.Controls.Add(txtconfirm);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(lblconfirm);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtcon);
            panel1.Controls.Add(txtaccno);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(lblusername);
            panel1.Controls.Add(btnreset);
            panel1.Controls.Add(txtpin);
            panel1.Controls.Add(txtusername);
            panel1.Location = new Point(469, 23);
            panel1.Name = "panel1";
            panel1.Size = new Size(524, 690);
            panel1.TabIndex = 13;
            // 
            // txtans
            // 
            txtans.Location = new Point(284, 399);
            txtans.Name = "txtans";
            txtans.Size = new Size(186, 27);
            txtans.TabIndex = 16;
            txtans.TextChanged += txtans_TextChanged;
            // 
            // txtque
            // 
            txtque.Location = new Point(284, 324);
            txtque.Name = "txtque";
            txtque.ReadOnly = true;
            txtque.Size = new Size(186, 27);
            txtque.TabIndex = 15;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Palatino Linotype", 10.2F, FontStyle.Bold);
            label5.ForeColor = Color.Azure;
            label5.Location = new Point(181, 403);
            label5.Name = "label5";
            label5.Size = new Size(70, 23);
            label5.TabIndex = 14;
            label5.Text = "Answer";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Palatino Linotype", 10.2F, FontStyle.Bold);
            label4.ForeColor = Color.Azure;
            label4.Location = new Point(104, 328);
            label4.Name = "label4";
            label4.Size = new Size(147, 23);
            label4.TabIndex = 13;
            label4.Text = "Security Question";
            // 
            // signin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1420, 737);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "signin";
            ShowIcon = false;
            ShowInTaskbar = false;
            SizeGripStyle = SizeGripStyle.Show;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtaccno;
        private Button btnverify;
        private Label lblusername;
        private Label lblpin;
        private TextBox txtusername;
        private TextBox txtpin;
        private Button btnreset;
        private Label label3;
        private TextBox txtcon;
        private Label lblconfirm;
        private TextBox txtconfirm;
        private Panel panel1;
        private TextBox txtque;
        private Label label5;
        private Label label4;
        private TextBox txtans;
    }
}