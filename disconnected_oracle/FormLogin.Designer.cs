namespace disconnected_oracle
{
    partial class FormLogin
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
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            disptxt = new TextBox();
            loginbtn = new Button();
            signuplbl = new LinkLabel();
            uslbl = new Label();
            passlbl = new Label();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(350, 121);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 0;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(350, 185);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(125, 27);
            textBox2.TabIndex = 1;
            // 
            // disptxt
            // 
            disptxt.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            disptxt.Location = new Point(153, 36);
            disptxt.Name = "disptxt";
            disptxt.Size = new Size(413, 43);
            disptxt.TabIndex = 2;
            disptxt.Text = "Log-in Page";
            disptxt.TextAlign = HorizontalAlignment.Center;
            // 
            // loginbtn
            // 
            loginbtn.Location = new Point(299, 254);
            loginbtn.Name = "loginbtn";
            loginbtn.Size = new Size(94, 29);
            loginbtn.TabIndex = 3;
            loginbtn.Text = "Log-in";
            loginbtn.UseVisualStyleBackColor = true;
            loginbtn.Click += loginbtn_Click;
            // 
            // signuplbl
            // 
            signuplbl.AutoSize = true;
            signuplbl.Location = new Point(316, 298);
            signuplbl.Name = "signuplbl";
            signuplbl.Size = new Size(61, 20);
            signuplbl.TabIndex = 4;
            signuplbl.TabStop = true;
            signuplbl.Text = "Sign-up";
            signuplbl.LinkClicked += signuplbl_LinkClicked;
            // 
            // uslbl
            // 
            uslbl.AutoSize = true;
            uslbl.Location = new Point(251, 124);
            uslbl.Name = "uslbl";
            uslbl.Size = new Size(75, 20);
            uslbl.TabIndex = 5;
            uslbl.Text = "Username";
            // 
            // passlbl
            // 
            passlbl.AutoSize = true;
            passlbl.Location = new Point(251, 188);
            passlbl.Name = "passlbl";
            passlbl.Size = new Size(70, 20);
            passlbl.TabIndex = 6;
            passlbl.Text = "Password";
            // 
            // parent
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(passlbl);
            Controls.Add(uslbl);
            Controls.Add(signuplbl);
            Controls.Add(loginbtn);
            Controls.Add(disptxt);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "parent";
            Text = "parent";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox disptxt;
        private Button loginbtn;
        private LinkLabel signuplbl;
        private Label uslbl;
        private Label passlbl;
    }
}