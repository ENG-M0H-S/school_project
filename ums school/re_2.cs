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
    public partial class re_2 : Form
    {
        private string studentId;

        public re_2(string studentId)
        {
            InitializeComponent();
            this.studentId = studentId;
        }

        private void re_2_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'schoolDataSet1._class' table. You can move, or remove it, as needed.
            this.classTableAdapter.Fill(this.schoolDataSet1._class);
            textBox1.Text = studentId;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string searchID = textBox1.Text;


            connection db = new connection();
            string sql = "SELECT name FROM student WHERE student_id LIKE '%'+ @id +'%'";
            db.disconnect();

            SqlCommand cmd = new SqlCommand(sql, db.connect());
            cmd.Parameters.AddWithValue("@id", searchID);
            string name = cmd.ExecuteScalar()?.ToString();
            textBox2.Text = name;
            db.disconnect();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            connection db = new connection();
            string studentID = textBox1.Text;
            string studentName = textBox2.Text;
            string selectClass = comboBox1.SelectedValue.ToString();
            string selectname = comboBox1.Text;
            db.disconnect();

            string query = "SELECT * FROM degray WHERE student_id = @studentID AND class_id = @selectedClass";
            SqlCommand command = new SqlCommand(query, db.connect());
            command.Parameters.AddWithValue("@studentID", studentID);
            command.Parameters.AddWithValue("@selectedClass", selectClass);

            SqlDataReader reader = command.ExecuteReader();

            if (reader.HasRows)
            {

                degray_re dre = new degray_re(studentID, studentName,selectClass,selectname);
                dre.Show();
            }
            else
            {
                // إذا لم توجد درجات للصف المحدد، أظهر رسالة تعلن ذلك
                MessageBox.Show("لا توجد درجات للصف المحدد.");
            }

            reader.Close();
        }
    }
}
