namespace bank
{
    partial class viewall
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(viewall));
            panel1 = new Panel();
            dataGridView3 = new DataGridView();
            label5 = new Label();
            dataGridView2 = new DataGridView();
            label4 = new Label();
            Customer = new Label();
            label3 = new Label();
            txttaccno = new TextBox();
            button1 = new Button();
            label2 = new Label();
            dataGridView1 = new DataGridView();
            label7 = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.BackColor = Color.FromArgb(230, 225, 240);
            panel1.Controls.Add(dataGridView3);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(dataGridView2);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(Customer);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txttaccno);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(dataGridView1);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(123, 21);
            panel1.Name = "panel1";
            panel1.Size = new Size(1219, 889);
            panel1.TabIndex = 2;
            // 
            // dataGridView3
            // 
            dataGridView3.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView3.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView3.BackgroundColor = Color.White;
            dataGridView3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView3.Location = new Point(243, 644);
            dataGridView3.Name = "dataGridView3";
            dataGridView3.RowHeadersWidth = 51;
            dataGridView3.Size = new Size(738, 215);
            dataGridView3.TabIndex = 43;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.ForeColor = Color.Navy;
            label5.Location = new Point(537, 582);
            label5.Name = "label5";
            label5.Size = new Size(187, 28);
            label5.TabIndex = 42;
            label5.Text = "Transactions Details ";
            // 
            // dataGridView2
            // 
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView2.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView2.BackgroundColor = Color.White;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(182, 472);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.Size = new Size(882, 87);
            dataGridView2.TabIndex = 41;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.ForeColor = Color.Navy;
            label4.Location = new Point(537, 419);
            label4.Name = "label4";
            label4.Size = new Size(153, 28);
            label4.TabIndex = 40;
            label4.Text = "Account Details ";
            // 
            // Customer
            // 
            Customer.AutoSize = true;
            Customer.Font = new Font("Segoe UI", 12F);
            Customer.ForeColor = Color.Navy;
            Customer.Location = new Point(537, 257);
            Customer.Name = "Customer";
            Customer.Size = new Size(165, 28);
            Customer.TabIndex = 39;
            Customer.Text = "Customer Details ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.Navy;
            label3.Location = new Point(19, 223);
            label3.Name = "label3";
            label3.Size = new Size(1185, 20);
            label3.TabIndex = 38;
            label3.Text = "----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------";
            // 
            // txttaccno
            // 
            txttaccno.Location = new Point(647, 121);
            txttaccno.Name = "txttaccno";
            txttaccno.Size = new Size(290, 27);
            txttaccno.TabIndex = 37;
            txttaccno.TextChanged += txttaccno_TextChanged;
            // 
            // button1
            // 
            button1.BackColor = Color.Indigo;
            button1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.Lavender;
            button1.Location = new Point(537, 181);
            button1.Name = "button1";
            button1.Size = new Size(123, 39);
            button1.TabIndex = 36;
            button1.Text = "Search";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.ForeColor = Color.Navy;
            label2.Location = new Point(432, 121);
            label2.Name = "label2";
            label2.Size = new Size(144, 28);
            label2.TabIndex = 35;
            label2.Text = "Account No.  :  ";
            label2.Click += label2_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(253, 304);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(717, 87);
            dataGridView1.TabIndex = 18;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.Navy;
            label7.Location = new Point(19, 84);
            label7.Name = "label7";
            label7.Size = new Size(1185, 20);
            label7.TabIndex = 17;
            label7.Text = "----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Georgia", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Indigo;
            label1.Location = new Point(432, 30);
            label1.Name = "label1";
            label1.Size = new Size(379, 32);
            label1.TabIndex = 0;
            label1.Text = "View Full Account details";
            // 
            // viewall
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1464, 942);
            ControlBox = false;
            Controls.Add(panel1);
            Name = "viewall";
            ShowIcon = false;
            Load += viewall_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private DataGridView dataGridView1;
        private Label label7;
        private Label label1;
        private Label label4;
        private Label Customer;
        private Label label3;
        private TextBox txttaccno;
        private Button button1;
        private Label label2;
        private DataGridView dataGridView3;
        private Label label5;
        private DataGridView dataGridView2;
    }
}