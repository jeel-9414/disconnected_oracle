namespace disconnected_oracle
{
    partial class FormSignup
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            submitbtn = new Button();
            dataGridView1 = new DataGridView();
            insbtn = new Button();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            upbtn = new Button();
            delbtn = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // submitbtn
            // 
            submitbtn.Location = new Point(99, 195);
            submitbtn.Name = "submitbtn";
            submitbtn.Size = new Size(94, 29);
            submitbtn.TabIndex = 0;
            submitbtn.Text = "Submit";
            submitbtn.UseVisualStyleBackColor = true;
            submitbtn.Click += submitbtn_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(55, 239);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(680, 181);
            dataGridView1.TabIndex = 1;
            // 
            // insbtn
            // 
            insbtn.Location = new Point(281, 195);
            insbtn.Name = "insbtn";
            insbtn.Size = new Size(94, 29);
            insbtn.TabIndex = 2;
            insbtn.Text = "Insert";
            insbtn.UseVisualStyleBackColor = true;
            insbtn.Click += insbtn_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(413, 31);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 3;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(413, 113);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(125, 27);
            textBox2.TabIndex = 4;
            // 
            // upbtn
            // 
            upbtn.Location = new Point(454, 195);
            upbtn.Name = "upbtn";
            upbtn.Size = new Size(94, 29);
            upbtn.TabIndex = 5;
            upbtn.Text = "Update";
            upbtn.UseVisualStyleBackColor = true;
            upbtn.Click += upbtn_Click;
            // 
            // delbtn
            // 
            delbtn.Location = new Point(623, 195);
            delbtn.Name = "delbtn";
            delbtn.Size = new Size(94, 29);
            delbtn.TabIndex = 6;
            delbtn.Text = "Delete";
            delbtn.UseVisualStyleBackColor = true;
            delbtn.Click += delbtn_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(delbtn);
            Controls.Add(upbtn);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(insbtn);
            Controls.Add(dataGridView1);
            Controls.Add(submitbtn);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button submitbtn;
        private DataGridView dataGridView1;
        private Button insbtn;
        private TextBox textBox1;
        private TextBox textBox2;
        private Button upbtn;
        private Button delbtn;
    }
}
