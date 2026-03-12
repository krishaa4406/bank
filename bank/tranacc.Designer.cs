namespace bank
{
    partial class tranacc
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(tranacc));
            panel1 = new Panel();
            label3 = new Label();
            txttaccno = new TextBox();
            button1 = new Button();
            label2 = new Label();
            dataGridView1 = new DataGridView();
            label7 = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txttaccno);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(dataGridView1);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(90, 67);
            panel1.Name = "panel1";
            panel1.Size = new Size(1217, 760);
            panel1.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(25, 40, 65);
            label3.Location = new Point(15, 264);
            label3.Name = "label3";
            label3.Size = new Size(1185, 20);
            label3.TabIndex = 41;
            label3.Text = "----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------";
            // 
            // txttaccno
            // 
            txttaccno.Location = new Point(660, 133);
            txttaccno.Name = "txttaccno";
            txttaccno.Size = new Size(290, 27);
            txttaccno.TabIndex = 40;
            txttaccno.TextChanged += txttaccno_TextChanged;
            // 
            // button1
            // 
            button1.BackColor = Color.MidnightBlue;
            button1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.AliceBlue;
            button1.Location = new Point(550, 208);
            button1.Name = "button1";
            button1.Size = new Size(123, 39);
            button1.TabIndex = 39;
            button1.Text = "Search";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.ForeColor = Color.FromArgb(25, 40, 65);
            label2.Location = new Point(436, 133);
            label2.Name = "label2";
            label2.Size = new Size(144, 28);
            label2.TabIndex = 38;
            label2.Text = "Account No.  :  ";
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.BackgroundColor = Color.WhiteSmoke;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(233, 305);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(776, 408);
            dataGridView1.TabIndex = 20;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.FromArgb(25, 40, 65);
            label7.Location = new Point(15, 74);
            label7.Name = "label7";
            label7.Size = new Size(1185, 20);
            label7.TabIndex = 19;
            label7.Text = "----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Georgia", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(25, 40, 65);
            label1.Location = new Point(513, 29);
            label1.Name = "label1";
            label1.Size = new Size(202, 32);
            label1.TabIndex = 18;
            label1.Text = "Transactions";
            // 
            // tranacc
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1397, 896);
            ControlBox = false;
            Controls.Add(panel1);
            Name = "tranacc";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private DataGridView dataGridView1;
        private Label label7;
        private Label label1;
        private TextBox txttaccno;
        private Button button1;
        private Label label2;
        private Label label3;
    }
}