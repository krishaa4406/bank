namespace bank
{
    partial class editcus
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(editcus));
            panel1 = new Panel();
            label5 = new Label();
            txtaddress = new TextBox();
            label4 = new Label();
            txtcon = new TextBox();
            label2 = new Label();
            txtemail = new TextBox();
            label3 = new Label();
            txtname = new TextBox();
            button1 = new Button();
            label7 = new Label();
            dataGridView1 = new DataGridView();
            edit = new DataGridViewButtonColumn();
            label1 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.BackColor = Color.OldLace;
            panel1.Controls.Add(label5);
            panel1.Controls.Add(txtaddress);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(txtcon);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtemail);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtname);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(dataGridView1);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(17, 45);
            panel1.Name = "panel1";
            panel1.Size = new Size(1440, 696);
            panel1.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F);
            label5.ForeColor = Color.Maroon;
            label5.Location = new Point(772, 444);
            label5.Name = "label5";
            label5.Size = new Size(75, 23);
            label5.TabIndex = 29;
            label5.Text = "Email  :  ";
            // 
            // txtaddress
            // 
            txtaddress.Font = new Font("Segoe UI", 10F);
            txtaddress.Location = new Point(994, 524);
            txtaddress.Name = "txtaddress";
            txtaddress.PlaceholderText = "Enter the Address";
            txtaddress.Size = new Size(310, 30);
            txtaddress.TabIndex = 28;
            txtaddress.TextChanged += txtaddress_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.ForeColor = Color.Maroon;
            label4.Location = new Point(140, 535);
            label4.Name = "label4";
            label4.Size = new Size(129, 23);
            label4.TabIndex = 27;
            label4.Text = "Contact NO.  :  ";
            // 
            // txtcon
            // 
            txtcon.Font = new Font("Segoe UI", 10F);
            txtcon.Location = new Point(363, 528);
            txtcon.Name = "txtcon";
            txtcon.PlaceholderText = "Enter the Contact No.";
            txtcon.Size = new Size(310, 30);
            txtcon.TabIndex = 26;
            txtcon.TextChanged += txtcon_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.ForeColor = Color.Maroon;
            label2.Location = new Point(772, 531);
            label2.Name = "label2";
            label2.Size = new Size(94, 23);
            label2.TabIndex = 25;
            label2.Text = "Address  :  ";
            // 
            // txtemail
            // 
            txtemail.Font = new Font("Segoe UI", 10F);
            txtemail.Location = new Point(994, 437);
            txtemail.Name = "txtemail";
            txtemail.PlaceholderText = "Enter the Email";
            txtemail.Size = new Size(310, 30);
            txtemail.TabIndex = 24;
            txtemail.TextChanged += txtemail_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.ForeColor = Color.Maroon;
            label3.Location = new Point(140, 444);
            label3.Name = "label3";
            label3.Size = new Size(80, 23);
            label3.TabIndex = 23;
            label3.Text = "Name  :  ";
            // 
            // txtname
            // 
            txtname.Font = new Font("Segoe UI", 10F);
            txtname.Location = new Point(363, 437);
            txtname.Name = "txtname";
            txtname.PlaceholderText = "Enter the Name";
            txtname.Size = new Size(310, 30);
            txtname.TabIndex = 22;
            txtname.TextChanged += txtname_TextChanged;
            // 
            // button1
            // 
            button1.BackColor = Color.MidnightBlue;
            button1.Font = new Font("Segoe UI", 10F);
            button1.ForeColor = Color.Linen;
            button1.Location = new Point(670, 622);
            button1.Name = "button1";
            button1.Size = new Size(130, 39);
            button1.TabIndex = 20;
            button1.Text = "Edit";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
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
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { edit });
            dataGridView1.Location = new Point(147, 114);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1157, 288);
            dataGridView1.TabIndex = 13;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // edit
            // 
            edit.HeaderText = "EDIT";
            edit.MinimumWidth = 6;
            edit.Name = "edit";
            edit.Text = "EDIT";
            edit.UseColumnTextForButtonValue = true;
            edit.Width = 46;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.BackColor = Color.OldLace;
            label1.Font = new Font("Georgia", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Maroon;
            label1.Location = new Point(545, 25);
            label1.Name = "label1";
            label1.Size = new Size(354, 35);
            label1.TabIndex = 0;
            label1.Text = "Edit Customer Details";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // editcus
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1469, 785);
            ControlBox = false;
            Controls.Add(panel1);
            Name = "editcus";
            ShowIcon = false;
            Load += editcus_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button button1;
        private Label label7;
        private DataGridView dataGridView1;
        private Label label1;
        private DataGridViewButtonColumn edit;
        private Label label5;
        private TextBox txtaddress;
        private Label label4;
        private TextBox txtcon;
        private Label label2;
        private TextBox txtemail;
        private Label label3;
        private TextBox txtname;
    }
}