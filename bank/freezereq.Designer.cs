namespace bank
{
    partial class freezereq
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(freezereq));
            panel1 = new Panel();
            label7 = new Label();
            dataGridView1 = new DataGridView();
            approve = new DataGridViewButtonColumn();
            REJECT = new DataGridViewButtonColumn();
            label1 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.BackColor = Color.Snow;
            panel1.Controls.Add(label7);
            panel1.Controls.Add(dataGridView1);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(70, 125);
            panel1.Name = "panel1";
            panel1.Size = new Size(1258, 615);
            panel1.TabIndex = 6;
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
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { approve, REJECT });
            dataGridView1.Location = new Point(183, 122);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(878, 460);
            dataGridView1.TabIndex = 13;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // approve
            // 
            approve.HeaderText = "APPROVE";
            approve.MinimumWidth = 6;
            approve.Name = "approve";
            approve.Text = "APPROVE";
            approve.UseColumnTextForButtonValue = true;
            approve.Width = 78;
            // 
            // REJECT
            // 
            REJECT.HeaderText = "REJECT";
            REJECT.MinimumWidth = 6;
            REJECT.Name = "REJECT";
            REJECT.Text = "REJECT";
            REJECT.UseColumnTextForButtonValue = true;
            REJECT.Width = 62;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.BackColor = Color.Snow;
            label1.Font = new Font("Georgia", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(64, 0, 64);
            label1.Location = new Point(522, 26);
            label1.Name = "label1";
            label1.Size = new Size(265, 35);
            label1.TabIndex = 0;
            label1.Text = "Freeze Requests";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // freezereq
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1395, 889);
            ControlBox = false;
            Controls.Add(panel1);
            Name = "freezereq";
            ShowIcon = false;
            Load += freezereq_Load;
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
        private DataGridViewButtonColumn approve;
        private DataGridViewButtonColumn REJECT;
    }
}