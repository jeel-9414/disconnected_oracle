using Oracle.ManagedDataAccess.Client;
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
    public partial class Tab_menu : Form
    {
        string Connect = "User Id=system;Password=it4;Data Source=localhost:1521;";
        public Tab_menu()
        {
            InitializeComponent();
        }

        OracleConnection con;
        OracleDataAdapter oda;
        DataSet data;

        private void Tab_menu_Load(object sender, EventArgs e)
        {
            con = new OracleConnection(Connect);
            con.Open();
            oda = new OracleDataAdapter("Select rollno,name from student", con);
            data = new DataSet();
            oda.Fill(data, "student");
            SetPrimaryKey();
            dataGridView1.DataSource = data.Tables["student"];
        }


        private void SetPrimaryKey()
        {
            DataTable dt = data.Tables["student"];
            DataColumn[] key = new DataColumn[1];
            key[0] = dt.Columns["rollno"];
            dt.PrimaryKey = key;
        }
    }
}