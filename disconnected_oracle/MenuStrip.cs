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
    public partial class MenuStrip : Form
    {
        public MenuStrip()
        {
            InitializeComponent();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        public string childdata = "";
        public void showdata()
        {
            label1.Text = childdata;
        }
        private void homeToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void openChildFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChildForm c = new ChildForm(this);   // create child object
            c.MdiParent = this;              // set parent (BOOK LINE)
            c.Show();
        }
    }
}
