namespace bank
{
    partial class searchacc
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(searchacc));
            panel1 = new Panel();
            lbtype = new ListBox();
            lbstatus = new ListBox();
            label8 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            button1 = new Button();
            textBox1 = new TextBox();
            listBox1 = new ListBox();
            label2 = new Label();
            label7 = new Label();
            dataGridView1 = new DataGridView();
            label1 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.BackColor = Color.OldLace;
            panel1.Controls.Add(lbtype);
            panel1.Controls.Add(lbstatus);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(listBox1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(dataGridView1);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(13, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(1440, 705);
            panel1.TabIndex = 3;
            panel1.Paint += panel1_Paint;
            // 
            // lbtype
            // 
            lbtype.Font = new Font("Segoe UI", 10F);
            lbtype.FormattingEnabled = true;
            lbtype.ItemHeight = 23;
            lbtype.Items.AddRange(new object[] { "ALL", "SAVINGS", "CURRENT" });
            lbtype.Location = new Point(960, 374);
            lbtype.Name = "lbtype";
            lbtype.Size = new Size(207, 27);
            lbtype.TabIndex = 27;
            // 
            // lbstatus
            // 
            lbstatus.Font = new Font("Segoe UI", 10F);
            lbstatus.FormattingEnabled = true;
            lbstatus.ItemHeight = 23;
            lbstatus.Items.AddRange(new object[] { "ALL", "ACTIVE", "BLOCKED", "CLOSED" });
            lbstatus.Location = new Point(516, 374);
            lbstatus.Name = "lbstatus";
            lbstatus.Size = new Size(207, 27);
            lbstatus.TabIndex = 26;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10F);
            label8.ForeColor = Color.DarkBlue;
            label8.Location = new Point(803, 378);
            label8.Name = "label8";
            label8.Size = new Size(137, 23);
            label8.TabIndex = 25;
            label8.Text = "Account Type  :  ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F);
            label6.ForeColor = Color.DarkBlue;
            label6.Location = new Point(347, 378);
            label6.Name = "label6";
            label6.Size = new Size(148, 23);
            label6.TabIndex = 24;
            label6.Text = "Account Status  :  ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F);
            label5.ForeColor = Color.DarkBlue;
            label5.Location = new Point(703, 321);
            label5.Name = "label5";
            label5.Size = new Size(94, 23);
            label5.TabIndex = 23;
            label5.Text = "Filter By  :  ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.Navy;
            label4.Location = new Point(17, 258);
            label4.Name = "label4";
            label4.Size = new Size(1407, 20);
            label4.TabIndex = 22;
            label4.Text = resources.GetString("label4.Text");
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.ForeColor = Color.DarkBlue;
            label3.Location = new Point(513, 195);
            label3.Name = "label3";
            label3.Size = new Size(207, 23);
            label3.TabIndex = 21;
            label3.Text = "Enter the Search Value  :  ";
            // 
            // button1
            // 
            button1.BackColor = Color.MidnightBlue;
            button1.Font = new Font("Segoe UI", 10F);
            button1.ForeColor = Color.Linen;
            button1.Location = new Point(687, 432);
            button1.Name = "button1";
            button1.Size = new Size(130, 39);
            button1.TabIndex = 20;
            button1.Text = "Search";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 10F);
            textBox1.Location = new Point(736, 192);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Enter the Value";
            textBox1.Size = new Size(310, 30);
            textBox1.TabIndex = 19;
            // 
            // listBox1
            // 
            listBox1.Font = new Font("Segoe UI", 10F);
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 23;
            listBox1.Items.AddRange(new object[] { "ACCOUNT NO.", "USER NAME", "CONTACT NO.", "EMAIL ID", "NAME", "NONE" });
            listBox1.Location = new Point(736, 114);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(310, 27);
            listBox1.TabIndex = 18;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.ForeColor = Color.DarkBlue;
            label2.Location = new Point(612, 118);
            label2.Name = "label2";
            label2.Size = new Size(108, 23);
            label2.TabIndex = 17;
            label2.Text = "Search By  :  ";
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
            dataGridView1.Location = new Point(17, 521);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1405, 164);
            dataGridView1.TabIndex = 13;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.BackColor = Color.OldLace;
            label1.Font = new Font("Georgia", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkBlue;
            label1.Location = new Point(687, 27);
            label1.Name = "label1";
            label1.Size = new Size(121, 35);
            label1.TabIndex = 0;
            label1.Text = "Search";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // searchacc
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1466, 729);
            ControlBox = false;
            Controls.Add(panel1);
            Name = "searchacc";
            ShowIcon = false;
            Load += searchacc_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label7;
        private DataGridView dataGridView1;
        private Label label1;
        private Button button1;
        private TextBox textBox1;
        private ListBox listBox1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label8;
        private Label label6;
        private Label label5;
        private ListBox lbtype;
        private ListBox lbstatus;
    }
}