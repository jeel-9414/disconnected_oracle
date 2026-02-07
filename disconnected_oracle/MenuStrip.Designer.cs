namespace disconnected_oracle
{
    partial class MenuStrip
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
            menuStrip1 = new System.Windows.Forms.MenuStrip();
            homeToolStripMenuItem = new ToolStripMenuItem();
            openChildFormToolStripMenuItem = new ToolStripMenuItem();
            departmentToolStripMenuItem = new ToolStripMenuItem();
            iCTToolStripMenuItem = new ToolStripMenuItem();
            label1 = new Label();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { homeToolStripMenuItem, departmentToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            menuStrip1.ItemClicked += menuStrip1_ItemClicked;
            // 
            // homeToolStripMenuItem
            // 
            homeToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { openChildFormToolStripMenuItem });
            homeToolStripMenuItem.Name = "homeToolStripMenuItem";
            homeToolStripMenuItem.Size = new Size(74, 24);
            homeToolStripMenuItem.Text = "Student";
            homeToolStripMenuItem.Click += homeToolStripMenuItem_Click;
            // 
            // openChildFormToolStripMenuItem
            // 
            openChildFormToolStripMenuItem.Name = "openChildFormToolStripMenuItem";
            openChildFormToolStripMenuItem.Size = new Size(128, 26);
            openChildFormToolStripMenuItem.Text = "Open";
            openChildFormToolStripMenuItem.Click += openChildFormToolStripMenuItem_Click;
            // 
            // departmentToolStripMenuItem
            // 
            departmentToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { iCTToolStripMenuItem });
            departmentToolStripMenuItem.Name = "departmentToolStripMenuItem";
            departmentToolStripMenuItem.Size = new Size(101, 24);
            departmentToolStripMenuItem.Text = "department";
            // 
            // iCTToolStripMenuItem
            // 
            iCTToolStripMenuItem.Name = "iCTToolStripMenuItem";
            iCTToolStripMenuItem.Size = new Size(113, 26);
            iCTToolStripMenuItem.Text = "ICT";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(292, 161);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 2;
            label1.Text = "label1";
            // 
            // MenuStrip
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "MenuStrip";
            Text = "MenuStrip";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private ToolStripMenuItem homeToolStripMenuItem;
        private ToolStripMenuItem departmentToolStripMenuItem;
        private ToolStripMenuItem iCTToolStripMenuItem;
        private ToolStripMenuItem openChildFormToolStripMenuItem;
        private Label label1;
    }
}