namespace bank
{
    partial class checkbal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(checkbal));
            panel1 = new Panel();
            label7 = new Label();
            label5 = new Label();
            label6 = new Label();
            dataGridView1 = new DataGridView();
            lbltype = new Label();
            lblbal = new Label();
            lblacc = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.BackColor = Color.OldLace;
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(dataGridView1);
            panel1.Controls.Add(lbltype);
            panel1.Controls.Add(lblbal);
            panel1.Controls.Add(lblacc);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(402, 55);
            panel1.Name = "panel1";
            panel1.Size = new Size(762, 605);
            panel1.TabIndex = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.Navy;
            label7.Location = new Point(34, 106);
            label7.Name = "label7";
            label7.Size = new Size(699, 20);
            label7.TabIndex = 16;
            label7.Text = "-------------------------------------------------------------------------------------------------------------------";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.Navy;
            label5.Location = new Point(34, 326);
            label5.Name = "label5";
            label5.Size = new Size(699, 20);
            label5.TabIndex = 15;
            label5.Text = "-------------------------------------------------------------------------------------------------------------------";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F);
            label6.ForeColor = Color.SaddleBrown;
            label6.Location = new Point(301, 377);
            label6.Name = "label6";
            label6.Size = new Size(157, 28);
            label6.TabIndex = 14;
            label6.Text = "Last Transactions";
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(135, 446);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(491, 129);
            dataGridView1.TabIndex = 13;
            // 
            // lbltype
            // 
            lbltype.AutoSize = true;
            lbltype.Font = new Font("Segoe UI", 12F);
            lbltype.ForeColor = Color.DarkOliveGreen;
            lbltype.Location = new Point(424, 259);
            lbltype.Name = "lbltype";
            lbltype.Size = new Size(65, 28);
            lbltype.TabIndex = 6;
            lbltype.Text = "label5";
            // 
            // lblbal
            // 
            lblbal.AutoSize = true;
            lblbal.Font = new Font("Segoe UI", 12F);
            lblbal.ForeColor = Color.DarkOliveGreen;
            lblbal.Location = new Point(424, 208);
            lblbal.Name = "lblbal";
            lblbal.Size = new Size(65, 28);
            lblbal.TabIndex = 5;
            lblbal.Text = "label5";
            // 
            // lblacc
            // 
            lblacc.AutoSize = true;
            lblacc.Font = new Font("Segoe UI", 12F);
            lblacc.ForeColor = Color.DarkOliveGreen;
            lblacc.Location = new Point(424, 158);
            lblacc.Name = "lblacc";
            lblacc.Size = new Size(65, 28);
            lblacc.TabIndex = 4;
            lblacc.Text = "label5";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.ForeColor = Color.SaddleBrown;
            label4.Location = new Point(264, 259);
            label4.Name = "label4";
            label4.Size = new Size(154, 28);
            label4.TabIndex = 3;
            label4.Text = "Account Type  :  ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.ForeColor = Color.SaddleBrown;
            label3.Location = new Point(267, 208);
            label3.Name = "label3";
            label3.Size = new Size(149, 28);
            label3.TabIndex = 2;
            label3.Text = "Total Balance  :  ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.ForeColor = Color.SaddleBrown;
            label2.Location = new Point(272, 158);
            label2.Name = "label2";
            label2.Size = new Size(144, 28);
            label2.TabIndex = 1;
            label2.Text = "Account No.  :  ";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.BackColor = Color.OldLace;
            label1.Font = new Font("Georgia", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Maroon;
            label1.Location = new Point(264, 42);
            label1.Name = "label1";
            label1.Size = new Size(239, 35);
            label1.TabIndex = 0;
            label1.Text = "Check Balance";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // checkbal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1566, 714);
            ControlBox = false;
            Controls.Add(panel1);
            Name = "checkbal";
            ShowIcon = false;
            WindowState = FormWindowState.Maximized;
            Load += checkbal_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label6;
        private DataGridView dataGridView1;
        private Label lbltype;
        private Label lblbal;
        private Label lblacc;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label label7;
        private Label label5;
    }
}