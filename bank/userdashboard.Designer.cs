namespace bank
{
    partial class userdashboard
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
            panel1 = new Panel();
            label2 = new Label();
            label1 = new Label();
            panel2 = new Panel();
            menuStrip1 = new MenuStrip();
            homeToolStripMenuItem = new ToolStripMenuItem();
            accountToolStripMenuItem = new ToolStripMenuItem();
            checkBalanaceToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem3 = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripMenuItem();
            logOutToolStripMenuItem = new ToolStripMenuItem();
            transactionsToolStripMenuItem = new ToolStripMenuItem();
            depositeToolStripMenuItem = new ToolStripMenuItem();
            tToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem4 = new ToolStripMenuItem();
            miniStatementsToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem6 = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripMenuItem();
            profileToolStripMenuItem = new ToolStripMenuItem();
            viewProfileToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem5 = new ToolStripMenuItem();
            updateProfileToolStripMenuItem = new ToolStripMenuItem();
            logOutToolStripMenuItem1 = new ToolStripMenuItem();
            panel3 = new Panel();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.DarkBlue;
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(-1, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1479, 80);
            panel1.TabIndex = 0;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Underline);
            label2.ForeColor = Color.Linen;
            label2.ImeMode = ImeMode.NoControl;
            label2.Location = new Point(1384, 36);
            label2.Name = "label2";
            label2.Size = new Size(62, 20);
            label2.TabIndex = 5;
            label2.Text = "Log Out";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.ForeColor = Color.Snow;
            label1.ImeMode = ImeMode.NoControl;
            label1.Location = new Point(23, 19);
            label1.Name = "label1";
            label1.Size = new Size(160, 41);
            label1.TabIndex = 4;
            label1.Text = "JBK BANK";
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel2.AutoSize = true;
            panel2.BackColor = Color.White;
            panel2.Controls.Add(menuStrip1);
            panel2.Location = new Point(-1, 79);
            panel2.Name = "panel2";
            panel2.Size = new Size(265, 621);
            panel2.TabIndex = 3;
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.White;
            menuStrip1.Dock = DockStyle.None;
            menuStrip1.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { homeToolStripMenuItem, accountToolStripMenuItem, transactionsToolStripMenuItem, toolStripMenuItem6, toolStripMenuItem1, profileToolStripMenuItem, logOutToolStripMenuItem1 });
            menuStrip1.LayoutStyle = ToolStripLayoutStyle.VerticalStackWithOverflow;
            menuStrip1.Location = new Point(10, 20);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(15, 20, 0, 2);
            menuStrip1.Size = new Size(234, 577);
            menuStrip1.Stretch = false;
            menuStrip1.TabIndex = 1;
            menuStrip1.Tag = "Menu";
            menuStrip1.Text = "Menu";
            // 
            // homeToolStripMenuItem
            // 
            homeToolStripMenuItem.ForeColor = Color.MidnightBlue;
            homeToolStripMenuItem.Name = "homeToolStripMenuItem";
            homeToolStripMenuItem.Padding = new Padding(15, 25, 15, 25);
            homeToolStripMenuItem.Size = new Size(218, 79);
            homeToolStripMenuItem.Text = "Dashboard Overview";
            homeToolStripMenuItem.Click += homeToolStripMenuItem_Click;
            // 
            // accountToolStripMenuItem
            // 
            accountToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { checkBalanaceToolStripMenuItem, toolStripMenuItem3, toolStripMenuItem2, logOutToolStripMenuItem });
            accountToolStripMenuItem.ForeColor = Color.MidnightBlue;
            accountToolStripMenuItem.Name = "accountToolStripMenuItem";
            accountToolStripMenuItem.Padding = new Padding(15, 25, 15, 25);
            accountToolStripMenuItem.Size = new Size(218, 79);
            accountToolStripMenuItem.Text = "Manage Customers";
            // 
            // checkBalanaceToolStripMenuItem
            // 
            checkBalanaceToolStripMenuItem.ForeColor = Color.MidnightBlue;
            checkBalanaceToolStripMenuItem.Name = "checkBalanaceToolStripMenuItem";
            checkBalanaceToolStripMenuItem.Padding = new Padding(0, 9, 0, 9);
            checkBalanaceToolStripMenuItem.Size = new Size(260, 46);
            checkBalanaceToolStripMenuItem.Text = "View All Customers";
            checkBalanaceToolStripMenuItem.Click += checkBalanaceToolStripMenuItem_Click;
            // 
            // toolStripMenuItem3
            // 
            toolStripMenuItem3.ForeColor = Color.MidnightBlue;
            toolStripMenuItem3.Name = "toolStripMenuItem3";
            toolStripMenuItem3.Padding = new Padding(0, 9, 0, 9);
            toolStripMenuItem3.Size = new Size(260, 46);
            toolStripMenuItem3.Text = "Edit Details";
            toolStripMenuItem3.Click += toolStripMenuItem3_Click;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.ForeColor = Color.MidnightBlue;
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Padding = new Padding(0, 9, 0, 9);
            toolStripMenuItem2.Size = new Size(260, 46);
            toolStripMenuItem2.Text = "Add Customer";
            toolStripMenuItem2.Click += toolStripMenuItem2_Click;
            // 
            // logOutToolStripMenuItem
            // 
            logOutToolStripMenuItem.ForeColor = Color.MidnightBlue;
            logOutToolStripMenuItem.Name = "logOutToolStripMenuItem";
            logOutToolStripMenuItem.Padding = new Padding(0, 9, 0, 9);
            logOutToolStripMenuItem.Size = new Size(260, 46);
            logOutToolStripMenuItem.Text = "Delete Customer";
            logOutToolStripMenuItem.Click += logOutToolStripMenuItem_Click;
            // 
            // transactionsToolStripMenuItem
            // 
            transactionsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { depositeToolStripMenuItem, tToolStripMenuItem, toolStripMenuItem4, miniStatementsToolStripMenuItem });
            transactionsToolStripMenuItem.ForeColor = Color.MidnightBlue;
            transactionsToolStripMenuItem.Name = "transactionsToolStripMenuItem";
            transactionsToolStripMenuItem.Padding = new Padding(15, 25, 15, 25);
            transactionsToolStripMenuItem.Size = new Size(218, 79);
            transactionsToolStripMenuItem.Text = "Manage Accounts";
            // 
            // depositeToolStripMenuItem
            // 
            depositeToolStripMenuItem.ForeColor = Color.MidnightBlue;
            depositeToolStripMenuItem.Name = "depositeToolStripMenuItem";
            depositeToolStripMenuItem.Padding = new Padding(0, 9, 0, 9);
            depositeToolStripMenuItem.Size = new Size(309, 46);
            depositeToolStripMenuItem.Text = "View All Accounts";
            depositeToolStripMenuItem.Click += depositeToolStripMenuItem_Click_1;
            // 
            // tToolStripMenuItem
            // 
            tToolStripMenuItem.ForeColor = Color.MidnightBlue;
            tToolStripMenuItem.Name = "tToolStripMenuItem";
            tToolStripMenuItem.Padding = new Padding(0, 9, 0, 9);
            tToolStripMenuItem.Size = new Size(309, 46);
            tToolStripMenuItem.Text = "Active / Inactive Account";
            tToolStripMenuItem.Click += tToolStripMenuItem_Click;
            // 
            // toolStripMenuItem4
            // 
            toolStripMenuItem4.ForeColor = Color.MidnightBlue;
            toolStripMenuItem4.Name = "toolStripMenuItem4";
            toolStripMenuItem4.Padding = new Padding(0, 9, 0, 9);
            toolStripMenuItem4.Size = new Size(309, 46);
            toolStripMenuItem4.Text = "View Full Account Details";
            toolStripMenuItem4.Click += toolStripMenuItem4_Click;
            // 
            // miniStatementsToolStripMenuItem
            // 
            miniStatementsToolStripMenuItem.ForeColor = Color.MidnightBlue;
            miniStatementsToolStripMenuItem.Name = "miniStatementsToolStripMenuItem";
            miniStatementsToolStripMenuItem.Padding = new Padding(0, 9, 0, 9);
            miniStatementsToolStripMenuItem.Size = new Size(309, 46);
            miniStatementsToolStripMenuItem.Text = "Close Account";
            miniStatementsToolStripMenuItem.Click += miniStatementsToolStripMenuItem_Click;
            // 
            // toolStripMenuItem6
            // 
            toolStripMenuItem6.ForeColor = Color.MidnightBlue;
            toolStripMenuItem6.Name = "toolStripMenuItem6";
            toolStripMenuItem6.Padding = new Padding(15, 25, 15, 25);
            toolStripMenuItem6.Size = new Size(218, 79);
            toolStripMenuItem6.Text = "Search";
            toolStripMenuItem6.Click += toolStripMenuItem6_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.ForeColor = Color.MidnightBlue;
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Padding = new Padding(15, 25, 15, 25);
            toolStripMenuItem1.Size = new Size(218, 79);
            toolStripMenuItem1.Text = "Freeze Requests";
            toolStripMenuItem1.Click += toolStripMenuItem1_Click;
            // 
            // profileToolStripMenuItem
            // 
            profileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { viewProfileToolStripMenuItem, toolStripMenuItem5, updateProfileToolStripMenuItem });
            profileToolStripMenuItem.ForeColor = Color.MidnightBlue;
            profileToolStripMenuItem.Name = "profileToolStripMenuItem";
            profileToolStripMenuItem.Padding = new Padding(15, 25, 15, 25);
            profileToolStripMenuItem.Size = new Size(218, 79);
            profileToolStripMenuItem.Text = "Transactions";
            // 
            // viewProfileToolStripMenuItem
            // 
            viewProfileToolStripMenuItem.ForeColor = Color.MidnightBlue;
            viewProfileToolStripMenuItem.Name = "viewProfileToolStripMenuItem";
            viewProfileToolStripMenuItem.Padding = new Padding(0, 9, 0, 9);
            viewProfileToolStripMenuItem.Size = new Size(220, 46);
            viewProfileToolStripMenuItem.Text = "Today";
            viewProfileToolStripMenuItem.Click += viewProfileToolStripMenuItem_Click;
            // 
            // toolStripMenuItem5
            // 
            toolStripMenuItem5.ForeColor = Color.MidnightBlue;
            toolStripMenuItem5.Name = "toolStripMenuItem5";
            toolStripMenuItem5.Padding = new Padding(0, 9, 0, 9);
            toolStripMenuItem5.Size = new Size(220, 46);
            toolStripMenuItem5.Text = "This Month";
            toolStripMenuItem5.Click += toolStripMenuItem5_Click;
            // 
            // updateProfileToolStripMenuItem
            // 
            updateProfileToolStripMenuItem.ForeColor = Color.MidnightBlue;
            updateProfileToolStripMenuItem.Name = "updateProfileToolStripMenuItem";
            updateProfileToolStripMenuItem.Padding = new Padding(0, 9, 0, 9);
            updateProfileToolStripMenuItem.Size = new Size(220, 46);
            updateProfileToolStripMenuItem.Text = "By AccountNo.";
            updateProfileToolStripMenuItem.Click += updateProfileToolStripMenuItem_Click;
            // 
            // logOutToolStripMenuItem1
            // 
            logOutToolStripMenuItem1.ForeColor = Color.MidnightBlue;
            logOutToolStripMenuItem1.Name = "logOutToolStripMenuItem1";
            logOutToolStripMenuItem1.Padding = new Padding(15, 25, 15, 25);
            logOutToolStripMenuItem1.Size = new Size(218, 79);
            logOutToolStripMenuItem1.Text = "Log Out";
            logOutToolStripMenuItem1.Click += logOutToolStripMenuItem1_Click;
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel3.AutoSize = true;
            panel3.ImeMode = ImeMode.NoControl;
            panel3.Location = new Point(263, 79);
            panel3.Name = "panel3";
            panel3.Size = new Size(1215, 584);
            panel3.TabIndex = 4;
            // 
            // userdashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1478, 663);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "userdashboard";
            ShowIcon = false;
            Load += userdashboard_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label2;
        private Panel panel2;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem homeToolStripMenuItem;
        internal ToolStripMenuItem accountToolStripMenuItem;
        private ToolStripMenuItem checkBalanaceToolStripMenuItem;
        private ToolStripMenuItem logOutToolStripMenuItem;
        private ToolStripMenuItem transactionsToolStripMenuItem;
        private ToolStripMenuItem depositeToolStripMenuItem;
        private ToolStripMenuItem tToolStripMenuItem;
        private ToolStripMenuItem miniStatementsToolStripMenuItem;
        private ToolStripMenuItem profileToolStripMenuItem;
        private ToolStripMenuItem viewProfileToolStripMenuItem;
        private ToolStripMenuItem updateProfileToolStripMenuItem;
        private ToolStripMenuItem logOutToolStripMenuItem1;
        private ToolStripMenuItem toolStripMenuItem3;
        private ToolStripMenuItem toolStripMenuItem4;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem toolStripMenuItem5;
        private Panel panel3;
        private ToolStripMenuItem toolStripMenuItem2;
        private ToolStripMenuItem toolStripMenuItem6;
    }
}