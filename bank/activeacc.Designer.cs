namespace bank
{
    partial class activeacc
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(activeacc));
            panel1 = new Panel();
            dataGridView1 = new DataGridView();
            rbblocked = new RadioButton();
            rbactive = new RadioButton();
            label4 = new Label();
            button2 = new Button();
            label3 = new Label();
            txttaccno = new TextBox();
            button1 = new Button();
            label2 = new Label();
            label7 = new Label();
            label1 = new Label();
            radioButton1 = new RadioButton();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.BackColor = Color.FromArgb(230, 225, 240);
            panel1.Controls.Add(radioButton1);
            panel1.Controls.Add(dataGridView1);
            panel1.Controls.Add(rbblocked);
            panel1.Controls.Add(rbactive);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txttaccno);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(196, 39);
            panel1.Name = "panel1";
            panel1.Size = new Size(1088, 710);
            panel1.TabIndex = 3;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(18, 344);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1053, 108);
            dataGridView1.TabIndex = 42;
            // 
            // rbblocked
            // 
            rbblocked.AutoSize = true;
            rbblocked.Font = new Font("Segoe UI", 10F);
            rbblocked.ForeColor = Color.FromArgb(40, 40, 40);
            rbblocked.Location = new Point(629, 568);
            rbblocked.Name = "rbblocked";
            rbblocked.Size = new Size(90, 27);
            rbblocked.TabIndex = 40;
            rbblocked.TabStop = true;
            rbblocked.Text = "Blocked";
            rbblocked.UseVisualStyleBackColor = true;
            // 
            // rbactive
            // 
            rbactive.AutoSize = true;
            rbactive.Font = new Font("Segoe UI", 10F);
            rbactive.ForeColor = Color.FromArgb(40, 40, 40);
            rbactive.Location = new Point(462, 568);
            rbactive.Name = "rbactive";
            rbactive.Size = new Size(77, 27);
            rbactive.TabIndex = 39;
            rbactive.TabStop = true;
            rbactive.Text = "Active";
            rbactive.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.ForeColor = Color.Navy;
            label4.Location = new Point(221, 565);
            label4.Name = "label4";
            label4.Size = new Size(166, 28);
            label4.TabIndex = 38;
            label4.Text = "Account Status  :  ";
            // 
            // button2
            // 
            button2.BackColor = Color.Indigo;
            button2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.Lavender;
            button2.Location = new Point(491, 645);
            button2.Name = "button2";
            button2.Size = new Size(123, 39);
            button2.TabIndex = 36;
            button2.Text = "Update";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.Navy;
            label3.Location = new Point(18, 275);
            label3.Name = "label3";
            label3.Size = new Size(1053, 20);
            label3.TabIndex = 35;
            label3.Text = "------------------------------------------------------------------------------------------------------------------------------------------------------------------------------";
            // 
            // txttaccno
            // 
            txttaccno.Location = new Point(587, 132);
            txttaccno.Name = "txttaccno";
            txttaccno.Size = new Size(290, 27);
            txttaccno.TabIndex = 34;
            // 
            // button1
            // 
            button1.BackColor = Color.Indigo;
            button1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.Lavender;
            button1.Location = new Point(491, 233);
            button1.Name = "button1";
            button1.Size = new Size(123, 39);
            button1.TabIndex = 29;
            button1.Text = "Search";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.ForeColor = Color.Navy;
            label2.Location = new Point(382, 132);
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
            label7.Size = new Size(1053, 20);
            label7.TabIndex = 17;
            label7.Text = "------------------------------------------------------------------------------------------------------------------------------------------------------------------------------";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Georgia", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Indigo;
            label1.Location = new Point(363, 33);
            label1.Name = "label1";
            label1.Size = new Size(371, 32);
            label1.TabIndex = 0;
            label1.Text = "Active / Inactive Account";
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Font = new Font("Segoe UI", 10F);
            radioButton1.ForeColor = Color.FromArgb(40, 40, 40);
            radioButton1.Location = new Point(810, 568);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(82, 27);
            radioButton1.TabIndex = 43;
            radioButton1.TabStop = true;
            radioButton1.Text = "Closed";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // activeacc
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1464, 789);
            ControlBox = false;
            Controls.Add(panel1);
            Name = "activeacc";
            ShowIcon = false;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox txttaccno;
        private Button button1;
        private Label label2;
        private Label label7;
        private Label label1;
        private Button button2;
        private Label label3;
        private Label label4;
        private RadioButton rbblocked;
        private RadioButton rbactive;
        private DataGridView dataGridView1;
        private RadioButton radioButton1;
    }
}