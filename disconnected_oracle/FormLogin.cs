using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace disconnected_oracle
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void loginbtn_Click(object sender, EventArgs e)
        {
            FormMain m = new FormMain();
            m.Show();
            this.Hide();
        }

        private void signuplbl_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormSignup s=new FormSignup();
            s.Show();
            this.Hide();
        }
    }
}
