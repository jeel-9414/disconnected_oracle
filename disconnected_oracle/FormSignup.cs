using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace disconnected_oracle
{
    public partial class FormSignup : Form
    {
        string connect = "User Id=system;Password=it4;Data Source=localhost:1521;";
        public FormSignup()
        {
            InitializeComponent();
        }
        OracleConnection oc;
        OracleDataAdapter oda;
        DataSet data;

        private void submitbtn_Click(object sender, EventArgs e)
        {
            //OracleConnection oc = new OracleConnection(connect);
            //oc.Open();
            //string query = "select * from student";
            //OracleDataAdapter oda=new OracleDataAdapter(query,oc);
            //DataSet data = new DataSet();
            //oda.Fill(data, "student");
            //dataGridView1.DataSource = data.Tables["student"];
            //oc.Close();

            oc = new OracleConnection(connect);
            oc.Open();
            oda = new OracleDataAdapter("select * from student", oc);
            data = new DataSet();
            oda.Fill(data, "student");
            setprimarykey();


            dataGridView1.DataSource = data.Tables["student"];
            oc.Close();
        }

        private void insbtn_Click(object sender, EventArgs e)
        {
            //if (data == null)
            //{
            //    MessageBox.Show("Please load data first (click Submit).");
            //    return;
            //}
            //DataRow dr = data.Tables["student"].NewRow();
            //dr[0] = textBox1.Text;
            //dr[1] = textBox2.Text;
            //data.Tables["student"].Rows.Add(dr);

            //OracleCommandBuilder ocmd=new OracleCommandBuilder(oda);
            //oda.Update(data, "student");

            //MessageBox.Show("inserted!");
            //dataGridView1.DataSource = data.Tables["student"];



            if (data == null)
            {
                MessageBox.Show("Please Fill the Data in DataSet (click on Submit!)");
                return;
            }
            DataRow dr = data.Tables["student"].NewRow();
            dr[0] = textBox1.Text;
            dr[1] = textBox2.Text;
            data.Tables["student"].Rows.Add(dr);


            OracleCommandBuilder ocmd = new OracleCommandBuilder(oda);
            oda.Update(data, "student");

            MessageBox.Show("Inserted!");
            dataGridView1.DataSource = data.Tables["student"];



            //without cmdbuilder
            //DataRow row = data.Tables["student"].NewRow();

            //row[0] = textBox1.Text;
            //row[1] = textBox2.Text;
            //data.Tables["student"].Rows.Add(row);
            //oda.Update(data, "student");
        }
        //    private void SetPrimaryKey()
        //{
        //    DataTable dt = data.Tables["student"];
        //    DataColumn[] keycols = new DataColumn[1];
        //    keycols[0] = dt.Columns["rollno"];
        //    dt.PrimaryKey = keycols;
        //}

        private void setprimarykey()
        {
            DataTable dt = data.Tables["student"];
            DataColumn[] key = new DataColumn[1];
            key[0] = dt.Columns["rollno"];
            dt.PrimaryKey = key;
        }

        private void upbtn_Click(object sender, EventArgs e)
        {
            if (data == null)
            {
                MessageBox.Show("Please Fill the Data in DataSet (click on Submit!)");
                return;
            }
            //DataRow[] row = data.Tables["student"].Select("rollno=" + textBox1.Text);
            //if (row.Length > 0)
            //{
            //    OracleCommandBuilder ocmd = new OracleCommandBuilder(oda);
            //    row[0]["name"] = textBox2.Text;
            //    MessageBox.Show("Record Updated");
            //}
            //else
            //{
            //    MessageBox.Show("Record not found");
            //}
            //oda.Update(data, "student");






            DataRow[] row = data.Tables["student"].Select("rollno=" + textBox1.Text);
            if(row.Length>0)
            {
                OracleCommandBuilder  ocmd=new OracleCommandBuilder(oda);
                row[0]["name"] = textBox2.Text;
                MessageBox.Show("Updated!");
            }
            else
            {
                MessageBox.Show("No Upodated!");
            }
            oda.Update(data, "student");
























        }

        private void delbtn_Click(object sender, EventArgs e)
        {
            if (data == null)
            {
                MessageBox.Show("Please Fill the Data in Dataset (Click on Submit!)");
                return;
            }
            DataRow[] row = data.Tables["student"].Select("rollno=" + textBox1.Text);
            if (row.Length > 0)
            {
                OracleCommandBuilder ocmd=new OracleCommandBuilder(oda);
                row[0].Delete();    
            }
            oda.Update(data, "student");
        }
    }
}
