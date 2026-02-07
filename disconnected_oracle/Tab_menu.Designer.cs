namespace disconnected_oracle
{
    partial class Tab_menu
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
            Register = new TabControl();
            Login = new TabPage();
            Aboutus = new TabPage();
            dataGridView1 = new DataGridView();
            Register.SuspendLayout();
            Aboutus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // Register
            // 
            Register.AccessibleName = "";
            Register.Controls.Add(Login);
            Register.Controls.Add(Aboutus);
            Register.Location = new Point(12, 40);
            Register.Name = "Register";
            Register.SelectedIndex = 0;
            Register.Size = new Size(722, 370);
            Register.TabIndex = 0;
            Register.Tag = "";
            // 
            // Login
            // 
            Login.Location = new Point(4, 29);
            Login.Name = "Login";
            Login.Padding = new Padding(3);
            Login.Size = new Size(714, 337);
            Login.TabIndex = 0;
            Login.Text = "Home";
            Login.UseVisualStyleBackColor = true;
            // 
            // Aboutus
            // 
            Aboutus.Controls.Add(dataGridView1);
            Aboutus.Location = new Point(4, 29);
            Aboutus.Name = "Aboutus";
            Aboutus.Padding = new Padding(3);
            Aboutus.Size = new Size(714, 337);
            Aboutus.TabIndex = 1;
            Aboutus.Text = "About Us";
            Aboutus.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(36, 35);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(645, 255);
            dataGridView1.TabIndex = 1;
            // 
            // Tab_menu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Register);
            Name = "Tab_menu";
            Text = "Tab_menu";
            Load += Tab_menu_Load;
            Register.ResumeLayout(false);
            Aboutus.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl Register;
        private TabPage Login;
        private TabPage Aboutus;
        private DataGridView dataGridView1;
    }
}