namespace bank
{
    partial class freeze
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(freeze));
            panel1 = new Panel();
            btnconfirm = new Button();
            rbunfreeze = new RadioButton();
            rbfreeze = new RadioButton();
            button1 = new Button();
            txtpin = new TextBox();
            label8 = new Label();
            txtreason = new TextBox();
            label7 = new Label();
            label6 = new Label();
            lblstatus = new Label();
            lbltype = new Label();
            lblacc = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.BackColor = Color.OldLace;
            panel1.Controls.Add(btnconfirm);
            panel1.Controls.Add(rbunfreeze);
            panel1.Controls.Add(rbfreeze);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(txtpin);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(txtreason);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(lblstatus);
            panel1.Controls.Add(lbltype);
            panel1.Controls.Add(lblacc);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Font = new Font("Segoe UI", 10F);
            panel1.Location = new Point(428, 29);
            panel1.Name = "panel1";
            panel1.Size = new Size(733, 691);
            panel1.TabIndex = 0;
            // 
            // btnconfirm
            // 
            btnconfirm.Enabled = false;
            btnconfirm.ForeColor = Color.MidnightBlue;
            btnconfirm.Location = new Point(308, 630);
            btnconfirm.Name = "btnconfirm";
            btnconfirm.Size = new Size(94, 29);
            btnconfirm.TabIndex = 16;
            btnconfirm.Text = "Confirm";
            btnconfirm.UseVisualStyleBackColor = true;
            btnconfirm.Click += btnconfirm_Click;
            // 
            // rbunfreeze
            // 
            rbunfreeze.AutoCheck = false;
            rbunfreeze.Enabled = false;
            rbunfreeze.ForeColor = Color.MidnightBlue;
            rbunfreeze.Location = new Point(397, 578);
            rbunfreeze.Name = "rbunfreeze";
            rbunfreeze.Size = new Size(99, 27);
            rbunfreeze.TabIndex = 15;
            rbunfreeze.Text = "Unfreeze";
            rbunfreeze.UseVisualStyleBackColor = true;
            // 
            // rbfreeze
            // 
            rbfreeze.AutoCheck = false;
            rbfreeze.Enabled = false;
            rbfreeze.ForeColor = Color.MidnightBlue;
            rbfreeze.Location = new Point(234, 578);
            rbfreeze.Name = "rbfreeze";
            rbfreeze.Size = new Size(80, 27);
            rbfreeze.TabIndex = 14;
            rbfreeze.Text = "Freeze";
            rbfreeze.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.ForeColor = Color.MidnightBlue;
            button1.Location = new Point(308, 530);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 13;
            button1.Text = "Go";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // txtpin
            // 
            txtpin.Location = new Point(273, 454);
            txtpin.MaxLength = 4;
            txtpin.Name = "txtpin";
            txtpin.PasswordChar = '*';
            txtpin.Size = new Size(172, 30);
            txtpin.TabIndex = 12;
            txtpin.TextChanged += txtpin_TextChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = Color.Maroon;
            label8.Location = new Point(308, 412);
            label8.Name = "label8";
            label8.Size = new Size(83, 23);
            label8.TabIndex = 11;
            label8.Text = "Enter PIN";
            // 
            // txtreason
            // 
            txtreason.Location = new Point(161, 365);
            txtreason.Name = "txtreason";
            txtreason.Size = new Size(406, 30);
            txtreason.TabIndex = 10;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.Navy;
            label7.Location = new Point(29, 288);
            label7.Name = "label7";
            label7.Size = new Size(675, 23);
            label7.TabIndex = 9;
            label7.Text = "-----------------------------------------------------------------------------------------------";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.Maroon;
            label6.Location = new Point(161, 323);
            label6.Name = "label6";
            label6.Size = new Size(406, 23);
            label6.TabIndex = 8;
            label6.Text = "Why do you want to freeze the account ? (Optional)";
            // 
            // lblstatus
            // 
            lblstatus.AutoSize = true;
            lblstatus.ForeColor = Color.DarkOliveGreen;
            lblstatus.Location = new Point(368, 234);
            lblstatus.Name = "lblstatus";
            lblstatus.Size = new Size(55, 23);
            lblstatus.TabIndex = 7;
            lblstatus.Text = "label6";
            // 
            // lbltype
            // 
            lbltype.AutoSize = true;
            lbltype.ForeColor = Color.DarkOliveGreen;
            lbltype.Location = new Point(368, 184);
            lbltype.Name = "lbltype";
            lbltype.Size = new Size(55, 23);
            lbltype.TabIndex = 6;
            lbltype.Text = "label6";
            // 
            // lblacc
            // 
            lblacc.AutoSize = true;
            lblacc.ForeColor = Color.DarkOliveGreen;
            lblacc.Location = new Point(368, 138);
            lblacc.Name = "lblacc";
            lblacc.Size = new Size(55, 23);
            lblacc.TabIndex = 5;
            lblacc.Text = "label6";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.Maroon;
            label5.Location = new Point(291, 234);
            label5.Name = "label5";
            label5.Size = new Size(80, 23);
            label5.TabIndex = 4;
            label5.Text = "Status  :  ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.Maroon;
            label4.Location = new Point(234, 184);
            label4.Name = "label4";
            label4.Size = new Size(137, 23);
            label4.TabIndex = 3;
            label4.Text = "Account Type  :  ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.Maroon;
            label3.Location = new Point(239, 138);
            label3.Name = "label3";
            label3.Size = new Size(132, 23);
            label3.TabIndex = 2;
            label3.Text = "Account NO.  :  ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.Navy;
            label2.Location = new Point(29, 81);
            label2.Name = "label2";
            label2.Size = new Size(675, 23);
            label2.TabIndex = 1;
            label2.Text = "-----------------------------------------------------------------------------------------------";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Georgia", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.SaddleBrown;
            label1.Location = new Point(203, 37);
            label1.Name = "label1";
            label1.Size = new Size(323, 27);
            label1.TabIndex = 0;
            label1.Text = "Freeze / Unfreeze Account";
            // 
            // freeze
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1553, 744);
            ControlBox = false;
            Controls.Add(panel1);
            Name = "freeze";
            ShowIcon = false;
            WindowState = FormWindowState.Maximized;
            Load += Form2_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label2;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label lblstatus;
        private Label lbltype;
        private Label lblacc;
        private Label label8;
        private TextBox txtreason;
        private Label label7;
        private Label label6;
        private TextBox txtpin;
        private RadioButton rbunfreeze;
        private RadioButton rbfreeze;
        private Button button1;
        private Button btnconfirm;
    }
}