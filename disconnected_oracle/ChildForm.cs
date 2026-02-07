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
    public partial class ChildForm : Form
    {
        MenuStrip ms;
        public ChildForm(MenuStrip ms)
        {
            InitializeComponent();
            this.ms = ms;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ms.childdata = textBox1.Text;
            ms.showdata();
            this.Close();
        }
    }
}
