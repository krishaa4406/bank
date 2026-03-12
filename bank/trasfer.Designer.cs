namespace bank
{
    partial class trasfer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(trasfer));
            panel1 = new Panel();
            txttaccno = new TextBox();
            label10 = new Label();
            txtdes = new TextBox();
            label9 = new Label();
            button2 = new Button();
            button1 = new Button();
            txtpin = new TextBox();
            txtamount = new TextBox();
            label6 = new Label();
            label8 = new Label();
            label5 = new Label();
            lbltype = new Label();
            lblbal = new Label();
            lblacc = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label7 = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.BackColor = Color.FromArgb(230, 225, 240);
            panel1.Controls.Add(txttaccno);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(txtdes);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(txtpin);
            panel1.Controls.Add(txtamount);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(lbltype);
            panel1.Controls.Add(lblbal);
            panel1.Controls.Add(lblacc);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(424, 30);
            panel1.Name = "panel1";
            panel1.Size = new Size(632, 710);
            panel1.TabIndex = 2;
            // 
            // txttaccno
            // 
            txttaccno.Location = new Point(329, 325);
            txttaccno.Name = "txttaccno";
            txttaccno.Size = new Size(163, 27);
            txttaccno.TabIndex = 34;
            txttaccno.TextChanged += txttaccno_TextChanged;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10F);
            label10.ForeColor = Color.Navy;
            label10.Location = new Point(172, 329);
            label10.Name = "label10";
            label10.Size = new Size(125, 23);
            label10.TabIndex = 33;
            label10.Text = "To AccountNO.";
            // 
            // txtdes
            // 
            txtdes.Location = new Point(329, 553);
            txtdes.Name = "txtdes";
            txtdes.Size = new Size(163, 27);
            txtdes.TabIndex = 32;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10F);
            label9.ForeColor = Color.Navy;
            label9.Location = new Point(198, 557);
            label9.Name = "label9";
            label9.Size = new Size(96, 23);
            label9.TabIndex = 31;
            label9.Text = "Describtion";
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 10F);
            button2.ForeColor = Color.MidnightBlue;
            button2.Location = new Point(345, 631);
            button2.Name = "button2";
            button2.Size = new Size(123, 39);
            button2.TabIndex = 30;
            button2.Text = "Clear";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 10F);
            button1.ForeColor = Color.MidnightBlue;
            button1.Location = new Point(147, 631);
            button1.Name = "button1";
            button1.Size = new Size(123, 39);
            button1.TabIndex = 29;
            button1.Text = "Transfer";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // txtpin
            // 
            txtpin.Location = new Point(329, 476);
            txtpin.Name = "txtpin";
            txtpin.PasswordChar = '*';
            txtpin.Size = new Size(163, 27);
            txtpin.TabIndex = 28;
            txtpin.TextChanged += txtpin_TextChanged;
            // 
            // txtamount
            // 
            txtamount.Location = new Point(329, 400);
            txtamount.Name = "txtamount";
            txtamount.Size = new Size(163, 27);
            txtamount.TabIndex = 27;
            txtamount.TextChanged += txtamount_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F);
            label6.ForeColor = Color.Navy;
            label6.Location = new Point(256, 480);
            label6.Name = "label6";
            label6.Size = new Size(38, 23);
            label6.TabIndex = 26;
            label6.Text = "PIN";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10F);
            label8.ForeColor = Color.Navy;
            label8.Location = new Point(147, 404);
            label8.Name = "label8";
            label8.Size = new Size(150, 23);
            label8.TabIndex = 25;
            label8.Text = "Withdraw Amount";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.Navy;
            label5.Location = new Point(18, 261);
            label5.Name = "label5";
            label5.Size = new Size(597, 20);
            label5.TabIndex = 24;
            label5.Text = "--------------------------------------------------------------------------------------------------";
            // 
            // lbltype
            // 
            lbltype.AutoSize = true;
            lbltype.Font = new Font("Segoe UI", 12F);
            lbltype.ForeColor = Color.LightSlateGray;
            lbltype.Location = new Point(345, 170);
            lbltype.Name = "lbltype";
            lbltype.Size = new Size(65, 28);
            lbltype.TabIndex = 23;
            lbltype.Text = "label5";
            // 
            // lblbal
            // 
            lblbal.AutoSize = true;
            lblbal.Font = new Font("Segoe UI", 12F);
            lblbal.ForeColor = Color.LightSlateGray;
            lblbal.Location = new Point(345, 214);
            lblbal.Name = "lblbal";
            lblbal.Size = new Size(65, 28);
            lblbal.TabIndex = 22;
            lblbal.Text = "label5";
            // 
            // lblacc
            // 
            lblacc.AutoSize = true;
            lblacc.Font = new Font("Segoe UI", 12F);
            lblacc.ForeColor = Color.LightSlateGray;
            lblacc.Location = new Point(345, 122);
            lblacc.Name = "lblacc";
            lblacc.Size = new Size(65, 28);
            lblacc.TabIndex = 21;
            lblacc.Text = "label5";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.ForeColor = Color.Navy;
            label4.Location = new Point(249, 170);
            label4.Name = "label4";
            label4.Size = new Size(88, 28);
            label4.TabIndex = 20;
            label4.Text = "Name  :  ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.ForeColor = Color.Navy;
            label3.Location = new Point(188, 214);
            label3.Name = "label3";
            label3.Size = new Size(149, 28);
            label3.TabIndex = 19;
            label3.Text = "Total Balance  :  ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.ForeColor = Color.Navy;
            label2.Location = new Point(193, 122);
            label2.Name = "label2";
            label2.Size = new Size(144, 28);
            label2.TabIndex = 18;
            label2.Text = "Account No.  :  ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.Navy;
            label7.Location = new Point(18, 85);
            label7.Name = "label7";
            label7.Size = new Size(597, 20);
            label7.TabIndex = 17;
            label7.Text = "--------------------------------------------------------------------------------------------------";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Georgia", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Indigo;
            label1.Location = new Point(193, 34);
            label1.Name = "label1";
            label1.Size = new Size(245, 32);
            label1.TabIndex = 0;
            label1.Text = "Transfer Money";
            // 
            // trasfer
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1480, 766);
            ControlBox = false;
            Controls.Add(panel1);
            Name = "trasfer";
            ShowIcon = false;
            Load += trasfer_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label10;
        private TextBox txtdes;
        private Label label9;
        private Button button2;
        private Button button1;
        private TextBox txtpin;
        private TextBox txtamount;
        private Label label6;
        private Label label8;
        private Label label5;
        private Label lbltype;
        private Label lblbal;
        private Label lblacc;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label7;
        private Label label1;
        private TextBox txttaccno;
    }
}