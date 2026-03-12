namespace bank
{
    partial class chome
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(chome));
            panel1 = new Panel();
            label6 = new Label();
            dataGridView1 = new DataGridView();
            btnmini = new Button();
            btnwith = new Button();
            btndeposite = new Button();
            btntrans = new Button();
            lblcdate = new Label();
            label5 = new Label();
            lbltype = new Label();
            lblbal = new Label();
            lblacc = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel2 = new Panel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.BackColor = SystemColors.InactiveCaption;
            panel1.Controls.Add(label6);
            panel1.Controls.Add(dataGridView1);
            panel1.Controls.Add(btnmini);
            panel1.Controls.Add(btnwith);
            panel1.Controls.Add(btndeposite);
            panel1.Controls.Add(btntrans);
            panel1.Controls.Add(lblcdate);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(lbltype);
            panel1.Controls.Add(lblbal);
            panel1.Controls.Add(lblacc);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(392, 42);
            panel1.Name = "panel1";
            panel1.Size = new Size(762, 605);
            panel1.TabIndex = 0;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F);
            label6.ForeColor = Color.Navy;
            label6.Location = new Point(312, 388);
            label6.Name = "label6";
            label6.Size = new Size(157, 28);
            label6.TabIndex = 14;
            label6.Text = "Last Transactions";
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.BackgroundColor = SystemColors.ButtonHighlight;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(69, 441);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.ScrollBars = ScrollBars.Horizontal;
            dataGridView1.Size = new Size(622, 129);
            dataGridView1.TabIndex = 13;
            // 
            // btnmini
            // 
            btnmini.Font = new Font("Segoe UI", 10F);
            btnmini.ForeColor = Color.Navy;
            btnmini.Location = new Point(577, 325);
            btnmini.Name = "btnmini";
            btnmini.Padding = new Padding(2);
            btnmini.Size = new Size(148, 37);
            btnmini.TabIndex = 12;
            btnmini.Text = "Statements";
            btnmini.UseVisualStyleBackColor = true;
            btnmini.Click += btnmini_Click;
            // 
            // btnwith
            // 
            btnwith.Font = new Font("Segoe UI", 10F);
            btnwith.ForeColor = Color.Navy;
            btnwith.Location = new Point(399, 325);
            btnwith.Name = "btnwith";
            btnwith.Padding = new Padding(2);
            btnwith.Size = new Size(148, 37);
            btnwith.TabIndex = 11;
            btnwith.Text = "Withdraw";
            btnwith.UseVisualStyleBackColor = true;
            btnwith.Click += btnwith_Click;
            // 
            // btndeposite
            // 
            btndeposite.Font = new Font("Segoe UI", 10F);
            btndeposite.ForeColor = Color.Navy;
            btndeposite.Location = new Point(217, 325);
            btndeposite.Name = "btndeposite";
            btndeposite.Padding = new Padding(2);
            btndeposite.Size = new Size(148, 37);
            btndeposite.TabIndex = 10;
            btndeposite.Text = "Deposit";
            btndeposite.UseVisualStyleBackColor = true;
            btndeposite.Click += btndeposite_Click;
            // 
            // btntrans
            // 
            btntrans.Font = new Font("Segoe UI", 10F);
            btntrans.ForeColor = Color.Navy;
            btntrans.Location = new Point(39, 325);
            btntrans.Name = "btntrans";
            btntrans.Padding = new Padding(2);
            btntrans.Size = new Size(148, 37);
            btntrans.TabIndex = 9;
            btntrans.Text = "Tranfer";
            btntrans.UseVisualStyleBackColor = true;
            btntrans.Click += btntrans_Click;
            // 
            // lblcdate
            // 
            lblcdate.AutoSize = true;
            lblcdate.Font = new Font("Segoe UI", 12F);
            lblcdate.ForeColor = Color.Firebrick;
            lblcdate.Location = new Point(404, 265);
            lblcdate.Name = "lblcdate";
            lblcdate.Size = new Size(65, 28);
            lblcdate.TabIndex = 8;
            lblcdate.Text = "label5";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.ForeColor = Color.Navy;
            label5.Location = new Point(248, 265);
            label5.Name = "label5";
            label5.Size = new Size(150, 28);
            label5.TabIndex = 7;
            label5.Text = "Created Date  :  ";
            // 
            // lbltype
            // 
            lbltype.AutoSize = true;
            lbltype.Font = new Font("Segoe UI", 12F);
            lbltype.ForeColor = Color.Firebrick;
            lbltype.Location = new Point(404, 213);
            lbltype.Name = "lbltype";
            lbltype.Size = new Size(65, 28);
            lbltype.TabIndex = 6;
            lbltype.Text = "label5";
            // 
            // lblbal
            // 
            lblbal.AutoSize = true;
            lblbal.Font = new Font("Segoe UI", 12F);
            lblbal.ForeColor = Color.Firebrick;
            lblbal.Location = new Point(404, 162);
            lblbal.Name = "lblbal";
            lblbal.Size = new Size(65, 28);
            lblbal.TabIndex = 5;
            lblbal.Text = "label5";
            // 
            // lblacc
            // 
            lblacc.AutoSize = true;
            lblacc.Font = new Font("Segoe UI", 12F);
            lblacc.ForeColor = Color.Firebrick;
            lblacc.Location = new Point(404, 112);
            lblacc.Name = "lblacc";
            lblacc.Size = new Size(65, 28);
            lblacc.TabIndex = 4;
            lblacc.Text = "label5";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.ForeColor = Color.Navy;
            label4.Location = new Point(244, 213);
            label4.Name = "label4";
            label4.Size = new Size(154, 28);
            label4.TabIndex = 3;
            label4.Text = "Account Type  :  ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.ForeColor = Color.Navy;
            label3.Location = new Point(247, 162);
            label3.Name = "label3";
            label3.Size = new Size(149, 28);
            label3.TabIndex = 2;
            label3.Text = "Total Balance  :  ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.ForeColor = Color.Navy;
            label2.Location = new Point(252, 112);
            label2.Name = "label2";
            label2.Size = new Size(144, 28);
            label2.TabIndex = 1;
            label2.Text = "Account No.  :  ";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.MidnightBlue;
            label1.Location = new Point(239, 33);
            label1.Name = "label1";
            label1.Size = new Size(97, 41);
            label1.TabIndex = 0;
            label1.Text = "label1";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackgroundImage = (Image)resources.GetObject("panel2.BackgroundImage");
            panel2.Location = new Point(1, -1);
            panel2.Name = "panel2";
            panel2.Size = new Size(1512, 689);
            panel2.TabIndex = 1;
            // 
            // chome
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1514, 687);
            ControlBox = false;
            Controls.Add(panel1);
            Controls.Add(panel2);
            Name = "chome";
            ShowIcon = false;
            ShowInTaskbar = false;
            Load += chome_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label2;
        private Label label4;
        private Label label3;
        private Label lbltype;
        private Label lblbal;
        private Label lblacc;
        private Label lblcdate;
        private Label label5;
        private Button btnmini;
        private Button btnwith;
        private Button btndeposite;
        private Button btntrans;
        private DataGridView dataGridView1;
        private Label label6;
        private Panel panel2;
    }
}