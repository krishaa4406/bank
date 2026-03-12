namespace bank
{
    partial class ministate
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ministate));
            panel1 = new Panel();
            dataGridView1 = new DataGridView();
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
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.BackColor = Color.FromArgb(230, 225, 240);
            panel1.Controls.Add(dataGridView1);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(lbltype);
            panel1.Controls.Add(lblbal);
            panel1.Controls.Add(lblacc);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(415, 34);
            panel1.Name = "panel1";
            panel1.Size = new Size(632, 583);
            panel1.TabIndex = 2;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.Anchor = AnchorStyles.None;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.BackgroundColor = SystemColors.ButtonHighlight;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(18, 315);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(597, 243);
            dataGridView1.TabIndex = 25;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.Navy;
            label5.Location = new Point(18, 282);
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
            lbltype.Location = new Point(345, 181);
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
            lblbal.Location = new Point(345, 225);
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
            lblacc.Location = new Point(345, 133);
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
            label4.Location = new Point(249, 181);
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
            label3.Location = new Point(188, 225);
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
            label2.Location = new Point(193, 133);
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
            label1.Location = new Point(204, 32);
            label1.Name = "label1";
            label1.Size = new Size(236, 32);
            label1.TabIndex = 0;
            label1.Text = "Mini Statement";
            // 
            // ministate
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1462, 650);
            ControlBox = false;
            Controls.Add(panel1);
            Name = "ministate";
            ShowIcon = false;
            WindowState = FormWindowState.Maximized;
            Load += Form2_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label5;
        private Label lbltype;
        private Label lblbal;
        private Label lblacc;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label7;
        private Label label1;
        private DataGridView dataGridView1;
    }
}