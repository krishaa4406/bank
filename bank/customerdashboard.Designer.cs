namespace bank
{
    partial class customerdashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(customerdashboard));
            menuStrip1 = new MenuStrip();
            homeToolStripMenuItem = new ToolStripMenuItem();
            accountToolStripMenuItem = new ToolStripMenuItem();
            checkBalanaceToolStripMenuItem = new ToolStripMenuItem();
            changePINToolStripMenuItem = new ToolStripMenuItem();
            logOutToolStripMenuItem = new ToolStripMenuItem();
            transactionsToolStripMenuItem = new ToolStripMenuItem();
            depositeToolStripMenuItem = new ToolStripMenuItem();
            withdrawToolStripMenuItem = new ToolStripMenuItem();
            tToolStripMenuItem = new ToolStripMenuItem();
            miniStatementsToolStripMenuItem = new ToolStripMenuItem();
            profileToolStripMenuItem = new ToolStripMenuItem();
            viewProfileToolStripMenuItem = new ToolStripMenuItem();
            updateProfileToolStripMenuItem = new ToolStripMenuItem();
            logOutToolStripMenuItem1 = new ToolStripMenuItem();
            ptitle = new Panel();
            label2 = new Label();
            label1 = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            menuStrip1.SuspendLayout();
            ptitle.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.White;
            resources.ApplyResources(menuStrip1, "menuStrip1");
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { homeToolStripMenuItem, accountToolStripMenuItem, transactionsToolStripMenuItem, profileToolStripMenuItem, logOutToolStripMenuItem1 });
            menuStrip1.LayoutStyle = ToolStripLayoutStyle.VerticalStackWithOverflow;
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Stretch = false;
            menuStrip1.Tag = "Menu";
            // 
            // homeToolStripMenuItem
            // 
            homeToolStripMenuItem.ForeColor = Color.MidnightBlue;
            homeToolStripMenuItem.Name = "homeToolStripMenuItem";
            homeToolStripMenuItem.Padding = new Padding(15, 25, 15, 25);
            resources.ApplyResources(homeToolStripMenuItem, "homeToolStripMenuItem");
            homeToolStripMenuItem.Click += homeToolStripMenuItem_Click;
            // 
            // accountToolStripMenuItem
            // 
            accountToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { checkBalanaceToolStripMenuItem, changePINToolStripMenuItem, logOutToolStripMenuItem });
            accountToolStripMenuItem.ForeColor = Color.MidnightBlue;
            accountToolStripMenuItem.Name = "accountToolStripMenuItem";
            accountToolStripMenuItem.Padding = new Padding(15, 25, 15, 25);
            resources.ApplyResources(accountToolStripMenuItem, "accountToolStripMenuItem");
            // 
            // checkBalanaceToolStripMenuItem
            // 
            checkBalanaceToolStripMenuItem.ForeColor = Color.MidnightBlue;
            checkBalanaceToolStripMenuItem.Name = "checkBalanaceToolStripMenuItem";
            checkBalanaceToolStripMenuItem.Padding = new Padding(0, 9, 0, 9);
            resources.ApplyResources(checkBalanaceToolStripMenuItem, "checkBalanaceToolStripMenuItem");
            checkBalanaceToolStripMenuItem.Click += checkBalanaceToolStripMenuItem_Click;
            // 
            // changePINToolStripMenuItem
            // 
            changePINToolStripMenuItem.ForeColor = Color.MidnightBlue;
            changePINToolStripMenuItem.Name = "changePINToolStripMenuItem";
            changePINToolStripMenuItem.Padding = new Padding(0, 9, 0, 9);
            resources.ApplyResources(changePINToolStripMenuItem, "changePINToolStripMenuItem");
            changePINToolStripMenuItem.Click += changePINToolStripMenuItem_Click;
            // 
            // logOutToolStripMenuItem
            // 
            logOutToolStripMenuItem.ForeColor = Color.MidnightBlue;
            logOutToolStripMenuItem.Name = "logOutToolStripMenuItem";
            logOutToolStripMenuItem.Padding = new Padding(0, 9, 0, 9);
            resources.ApplyResources(logOutToolStripMenuItem, "logOutToolStripMenuItem");
            logOutToolStripMenuItem.Click += logOutToolStripMenuItem_Click;
            // 
            // transactionsToolStripMenuItem
            // 
            transactionsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { depositeToolStripMenuItem, withdrawToolStripMenuItem, tToolStripMenuItem, miniStatementsToolStripMenuItem });
            transactionsToolStripMenuItem.ForeColor = Color.MidnightBlue;
            transactionsToolStripMenuItem.Name = "transactionsToolStripMenuItem";
            transactionsToolStripMenuItem.Padding = new Padding(15, 25, 15, 25);
            resources.ApplyResources(transactionsToolStripMenuItem, "transactionsToolStripMenuItem");
            // 
            // depositeToolStripMenuItem
            // 
            depositeToolStripMenuItem.ForeColor = Color.MidnightBlue;
            depositeToolStripMenuItem.Name = "depositeToolStripMenuItem";
            depositeToolStripMenuItem.Padding = new Padding(0, 9, 0, 9);
            resources.ApplyResources(depositeToolStripMenuItem, "depositeToolStripMenuItem");
            depositeToolStripMenuItem.Click += depositeToolStripMenuItem_Click;
            // 
            // withdrawToolStripMenuItem
            // 
            withdrawToolStripMenuItem.ForeColor = Color.MidnightBlue;
            withdrawToolStripMenuItem.Name = "withdrawToolStripMenuItem";
            withdrawToolStripMenuItem.Padding = new Padding(0, 9, 0, 9);
            resources.ApplyResources(withdrawToolStripMenuItem, "withdrawToolStripMenuItem");
            withdrawToolStripMenuItem.Click += withdrawToolStripMenuItem_Click;
            // 
            // tToolStripMenuItem
            // 
            tToolStripMenuItem.ForeColor = Color.MidnightBlue;
            tToolStripMenuItem.Name = "tToolStripMenuItem";
            tToolStripMenuItem.Padding = new Padding(0, 9, 0, 9);
            resources.ApplyResources(tToolStripMenuItem, "tToolStripMenuItem");
            tToolStripMenuItem.Click += tToolStripMenuItem_Click;
            // 
            // miniStatementsToolStripMenuItem
            // 
            miniStatementsToolStripMenuItem.ForeColor = Color.MidnightBlue;
            miniStatementsToolStripMenuItem.Name = "miniStatementsToolStripMenuItem";
            miniStatementsToolStripMenuItem.Padding = new Padding(0, 9, 0, 9);
            resources.ApplyResources(miniStatementsToolStripMenuItem, "miniStatementsToolStripMenuItem");
            miniStatementsToolStripMenuItem.Click += miniStatementsToolStripMenuItem_Click;
            // 
            // profileToolStripMenuItem
            // 
            profileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { viewProfileToolStripMenuItem, updateProfileToolStripMenuItem });
            profileToolStripMenuItem.ForeColor = Color.MidnightBlue;
            profileToolStripMenuItem.Name = "profileToolStripMenuItem";
            profileToolStripMenuItem.Padding = new Padding(15, 25, 15, 25);
            resources.ApplyResources(profileToolStripMenuItem, "profileToolStripMenuItem");
            // 
            // viewProfileToolStripMenuItem
            // 
            viewProfileToolStripMenuItem.ForeColor = Color.MidnightBlue;
            viewProfileToolStripMenuItem.Name = "viewProfileToolStripMenuItem";
            viewProfileToolStripMenuItem.Padding = new Padding(0, 9, 0, 9);
            resources.ApplyResources(viewProfileToolStripMenuItem, "viewProfileToolStripMenuItem");
            viewProfileToolStripMenuItem.Click += viewProfileToolStripMenuItem_Click;
            // 
            // updateProfileToolStripMenuItem
            // 
            updateProfileToolStripMenuItem.ForeColor = Color.MidnightBlue;
            updateProfileToolStripMenuItem.Name = "updateProfileToolStripMenuItem";
            updateProfileToolStripMenuItem.Padding = new Padding(0, 9, 0, 9);
            resources.ApplyResources(updateProfileToolStripMenuItem, "updateProfileToolStripMenuItem");
            updateProfileToolStripMenuItem.Click += updateProfileToolStripMenuItem_Click;
            // 
            // logOutToolStripMenuItem1
            // 
            logOutToolStripMenuItem1.ForeColor = Color.MidnightBlue;
            logOutToolStripMenuItem1.Name = "logOutToolStripMenuItem1";
            logOutToolStripMenuItem1.Padding = new Padding(15, 25, 15, 25);
            resources.ApplyResources(logOutToolStripMenuItem1, "logOutToolStripMenuItem1");
            logOutToolStripMenuItem1.Click += logOutToolStripMenuItem1_Click;
            // 
            // ptitle
            // 
            resources.ApplyResources(ptitle, "ptitle");
            ptitle.BackColor = Color.DarkBlue;
            ptitle.Controls.Add(label2);
            ptitle.Controls.Add(label1);
            ptitle.Controls.Add(panel1);
            ptitle.Name = "ptitle";
            // 
            // label2
            // 
            resources.ApplyResources(label2, "label2");
            label2.ForeColor = Color.Linen;
            label2.Name = "label2";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            resources.ApplyResources(label1, "label1");
            label1.ForeColor = Color.Snow;
            label1.Name = "label1";
            // 
            // panel1
            // 
            resources.ApplyResources(panel1, "panel1");
            panel1.BackColor = Color.White;
            panel1.Name = "panel1";
            // 
            // panel2
            // 
            resources.ApplyResources(panel2, "panel2");
            panel2.BackColor = Color.White;
            panel2.Name = "panel2";
            panel2.Paint += panel2_Paint;
            // 
            // customerdashboard
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            Controls.Add(panel2);
            Controls.Add(menuStrip1);
            Controls.Add(ptitle);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "customerdashboard";
            ShowIcon = false;
            WindowState = FormWindowState.Maximized;
            Load += customerdashboard_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ptitle.ResumeLayout(false);
            ptitle.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem checkBalanaceToolStripMenuItem;
        private ToolStripMenuItem changePINToolStripMenuItem;
        private ToolStripMenuItem logOutToolStripMenuItem;
        private ToolStripMenuItem transactionsToolStripMenuItem;
        private ToolStripMenuItem depositeToolStripMenuItem;
        private ToolStripMenuItem withdrawToolStripMenuItem;
        private ToolStripMenuItem tToolStripMenuItem;
        private ToolStripMenuItem miniStatementsToolStripMenuItem;
        private ToolStripMenuItem profileToolStripMenuItem;
        private ToolStripMenuItem viewProfileToolStripMenuItem;
        private ToolStripMenuItem updateProfileToolStripMenuItem;
        internal ToolStripMenuItem accountToolStripMenuItem;
        private Panel ptitle;
        private Panel panel1;
        private Panel panel2;
        private ToolStripMenuItem logOutToolStripMenuItem1;
        private Label label2;
        private Label label1;
        private ToolStripMenuItem homeToolStripMenuItem;
    }
}