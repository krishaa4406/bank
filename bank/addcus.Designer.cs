namespace bank
{
    partial class addcus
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(addcus));
            panel1 = new Panel();
            listBox1 = new ListBox();
            dateTimePicker1 = new DateTimePicker();
            txtpin = new TextBox();
            label2 = new Label();
            button2 = new Button();
            txtaddress = new TextBox();
            txtemail = new TextBox();
            txtcon = new TextBox();
            txtname = new TextBox();
            label10 = new Label();
            label8 = new Label();
            label6 = new Label();
            label14 = new Label();
            label15 = new Label();
            label16 = new Label();
            label7 = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.BackColor = Color.OldLace;
            panel1.Controls.Add(listBox1);
            panel1.Controls.Add(dateTimePicker1);
            panel1.Controls.Add(txtpin);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(txtaddress);
            panel1.Controls.Add(txtemail);
            panel1.Controls.Add(txtcon);
            panel1.Controls.Add(txtname);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label14);
            panel1.Controls.Add(label15);
            panel1.Controls.Add(label16);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(30, 108);
            panel1.Name = "panel1";
            panel1.Size = new Size(1440, 612);
            panel1.TabIndex = 5;
            // 
            // listBox1
            // 
            listBox1.Font = new Font("Segoe UI", 10F);
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 23;
            listBox1.Items.AddRange(new object[] { "SAVINGS", "CURRENT" });
            listBox1.Location = new Point(961, 231);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(278, 27);
            listBox1.TabIndex = 67;
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(372, 224);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(279, 27);
            dateTimePicker1.TabIndex = 66;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // txtpin
            // 
            txtpin.ForeColor = Color.FromArgb(50, 50, 50);
            txtpin.Location = new Point(960, 306);
            txtpin.MaxLength = 4;
            txtpin.Name = "txtpin";
            txtpin.PasswordChar = '*';
            txtpin.Size = new Size(279, 27);
            txtpin.TabIndex = 65;
            txtpin.TextChanged += txtpin_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Georgia", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Maroon;
            label2.Location = new Point(764, 313);
            label2.Name = "label2";
            label2.Size = new Size(60, 20);
            label2.TabIndex = 64;
            label2.Text = "PIN  :  ";
            // 
            // button2
            // 
            button2.BackColor = Color.Navy;
            button2.Font = new Font("Segoe UI", 10F);
            button2.ForeColor = Color.GhostWhite;
            button2.Location = new Point(621, 538);
            button2.Name = "button2";
            button2.Size = new Size(169, 38);
            button2.TabIndex = 63;
            button2.Text = "ADD";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // txtaddress
            // 
            txtaddress.ForeColor = Color.FromArgb(50, 50, 50);
            txtaddress.Location = new Point(372, 400);
            txtaddress.Multiline = true;
            txtaddress.Name = "txtaddress";
            txtaddress.Size = new Size(279, 97);
            txtaddress.TabIndex = 57;
            txtaddress.TextChanged += txtaddress_TextChanged;
            // 
            // txtemail
            // 
            txtemail.ForeColor = Color.FromArgb(50, 50, 50);
            txtemail.Location = new Point(960, 143);
            txtemail.Name = "txtemail";
            txtemail.Size = new Size(279, 27);
            txtemail.TabIndex = 56;
            txtemail.TextChanged += txtemail_TextChanged;
            // 
            // txtcon
            // 
            txtcon.ForeColor = Color.FromArgb(50, 50, 50);
            txtcon.Location = new Point(372, 306);
            txtcon.Name = "txtcon";
            txtcon.Size = new Size(279, 27);
            txtcon.TabIndex = 55;
            txtcon.TextChanged += txtcon_TextChanged;
            // 
            // txtname
            // 
            txtname.ForeColor = Color.FromArgb(50, 50, 50);
            txtname.Location = new Point(372, 143);
            txtname.Name = "txtname";
            txtname.Size = new Size(279, 27);
            txtname.TabIndex = 53;
            txtname.TextChanged += txtname_TextChanged;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Georgia", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.Maroon;
            label10.Location = new Point(764, 233);
            label10.Name = "label10";
            label10.Size = new Size(133, 20);
            label10.TabIndex = 49;
            label10.Text = "Account Type  :  ";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Georgia", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.Maroon;
            label8.Location = new Point(197, 400);
            label8.Name = "label8";
            label8.Size = new Size(90, 20);
            label8.TabIndex = 47;
            label8.Text = "Address  :  ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Georgia", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Maroon;
            label6.Location = new Point(764, 150);
            label6.Name = "label6";
            label6.Size = new Size(99, 20);
            label6.TabIndex = 46;
            label6.Text = "Email ID  :  ";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Georgia", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label14.ForeColor = Color.Maroon;
            label14.Location = new Point(197, 233);
            label14.Name = "label14";
            label14.Size = new Size(109, 20);
            label14.TabIndex = 45;
            label14.Text = "Birth Date  :  ";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Georgia", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label15.ForeColor = Color.Maroon;
            label15.Location = new Point(197, 313);
            label15.Name = "label15";
            label15.Size = new Size(120, 20);
            label15.TabIndex = 44;
            label15.Text = "Contact No.  :  ";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Georgia", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label16.ForeColor = Color.Maroon;
            label16.Location = new Point(197, 150);
            label16.Name = "label16";
            label16.Size = new Size(75, 20);
            label16.TabIndex = 43;
            label16.Text = "Name  :  ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.Navy;
            label7.Location = new Point(17, 75);
            label7.Name = "label7";
            label7.Size = new Size(1407, 20);
            label7.TabIndex = 16;
            label7.Text = resources.GetString("label7.Text");
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.BackColor = Color.OldLace;
            label1.Font = new Font("Georgia", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Maroon;
            label1.Location = new Point(621, 26);
            label1.Name = "label1";
            label1.Size = new Size(236, 35);
            label1.TabIndex = 0;
            label1.Text = "Add Customer";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // addcus
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1497, 846);
            ControlBox = false;
            Controls.Add(panel1);
            Name = "addcus";
            ShowIcon = false;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label7;
        private Label label1;
        private Button button2;
        private TextBox txtaddress;
        private TextBox txtemail;
        private TextBox txtcon;
        private TextBox txtname;
        private Label label10;
        private Label label8;
        private Label label6;
        private Label label14;
        private Label label15;
        private Label label16;
        private TextBox txtpin;
        private Label label2;
        private DateTimePicker dateTimePicker1;
        private ListBox listBox1;
    }
}