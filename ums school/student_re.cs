using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ums_school
{
    public partial class student_re : Form
    {
        private SqlDataAdapter adapter;
        private string cl_select;
        private DataTable table;

        public student_re(string cl_select)
        {
            InitializeComponent();
            this.cl_select = cl_select;
        }

        private void student_re_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'schoolDataSet1.student' table. You can move, or remove it, as needed.
            this.studentTableAdapter.Fill(this.schoolDataSet1.student);
            connection db = new connection();
            string classID = cl_select;
            string clquery = "select class_name from class where class_id=@classID";
            SqlCommand cmd = new SqlCommand(clquery, db.connect());
            cmd.Parameters.AddWithValue("@classID", classID);
            string ClassName = cmd.ExecuteScalar()?.ToString();
            label2.Text = ClassName;
            db.disconnect();
            try
            {
                string query = "SELECT * from student where class_id=@classID";
                SqlCommand command = new SqlCommand(query, db.connect());
                command.Parameters.AddWithValue("@classID", classID);

                adapter = new SqlDataAdapter(command);
                table = new DataTable();
                adapter.Fill(table);

                dataGridView1.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ في جلب بيانات الطلاب: " + ex.Message);
            }
            finally
            {
                db.disconnect();
            }
        }
    }
}
