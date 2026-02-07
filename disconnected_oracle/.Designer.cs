namespace disconnected_oracle
{
    partial class FormSignUp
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
            cabtn = new Button();
            btlbtn = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(362, 126);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 0;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(362, 201);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(125, 27);
            textBox2.TabIndex = 1;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // disptxt
            // 
            disptxt.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            disptxt.Location = new Point(177, 33);
            disptxt.Name = "disptxt";
            disptxt.Size = new Size(413, 43);
            disptxt.TabIndex = 2;
            disptxt.Text = "Sign-Up Form(Register)";
            disptxt.TextAlign = HorizontalAlignment.Center;
            // 
            // cabtn
            // 
            cabtn.Location = new Point(263, 274);
            cabtn.Name = "cabtn";
            cabtn.Size = new Size(224, 42);
            cabtn.TabIndex = 3;
            cabtn.Text = "Create Account";
            cabtn.UseVisualStyleBackColor = true;
            // 
            // btlbtn
            // 
            btlbtn.Location = new Point(263, 335);
            btlbtn.Name = "btlbtn";
            btlbtn.Size = new Size(224, 42);
            btlbtn.TabIndex = 4;
            btlbtn.Text = "Back To Login";
            btlbtn.UseVisualStyleBackColor = true;
            btlbtn.Click += btlbtn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(271, 129);
            label1.Name = "label1";
            label1.Size = new Size(75, 20);
            label1.TabIndex = 5;
            label1.Text = "Username";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(271, 204);
            label2.Name = "label2";
            label2.Size = new Size(70, 20);
            label2.TabIndex = 6;
            label2.Text = "Password";
            // 
            // child
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btlbtn);
            Controls.Add(cabtn);
            Controls.Add(disptxt);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "child";
            Text = "child";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox disptxt;
        private TextBox textBox2;
        private TextBox disptxt;
        private Button cabtn;
        private Button btlbtn;
        private Label label1;
        private Label label2;
    }
}