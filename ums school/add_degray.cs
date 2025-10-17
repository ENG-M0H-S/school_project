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
    public partial class add_degray : Form
    {

        public add_degray()
        {
            InitializeComponent();

        }

        private void add_degray_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'schoolDataSet1.subject' table. You can move, or remove it, as needed.
            this.subjectTableAdapter.Fill(this.schoolDataSet1.subject);
            // TODO: This line of code loads data into the 'schoolDataSet1._class' table. You can move, or remove it, as needed.
            this.classTableAdapter.Fill(this.schoolDataSet1._class);

        }





        private void button1_Click(object sender, EventArgs e)
        {
            
                string connectionString = @"Data Source=.; Database=School; Integrated Security=True";
                SqlConnection connection = new SqlConnection(connectionString);
                connection.Open();
                try
                {
                    string studentID = txt_id.Text;
                    string classID = co_class.SelectedValue.ToString();
                    string subject = co_subject.SelectedValue.ToString();
                    string deg1 = txt_deg1.Text;
                    string deg2 = txt_deg2.Text;
                    string deg3 = txt_deg3.Text;
                    string deg4 = txt_deg4.Text;

                if (string.IsNullOrEmpty(deg1) || string.IsNullOrEmpty(deg2) || string.IsNullOrEmpty(deg3) || string.IsNullOrEmpty(deg4))
                {
                    MessageBox.Show("الرجاء إدخال قيم لجميع الحقول.");
                    return;
                }
                // التحقق مما إذا كانت الدرجات مكونة من أرقام فقط
                double deg1Value, deg2Value, deg3Value, deg4Value;
                bool isDeg1Numeric = double.TryParse(deg1, out deg1Value);
                bool isDeg2Numeric = double.TryParse(deg2, out deg2Value);
                bool isDeg3Numeric = double.TryParse(deg3, out deg3Value);
                bool isDeg4Numeric = double.TryParse(deg4, out deg4Value);

                if (!isDeg1Numeric || !isDeg2Numeric || !isDeg3Numeric || !isDeg4Numeric)
                {
                    MessageBox.Show("الرجاء إدخال قيم رقمية صحيحة.");
                    return;
                }

                int degree1 = int.Parse(deg1);
                int degree2 = int.Parse(deg2);
                int degree3 = int.Parse(deg3);
                int degree4 = int.Parse(deg4);

                // التحقق من قيم الدرجات
                if (degree1 > 20 || degree3 > 20)
                {
                    MessageBox.Show("قيمة الدرجة الأولى والثالثة يجب أن لا تزيد عن 20.");
                    return;
                }

                if (degree2 > 30 || degree4 > 30)
                {
                    MessageBox.Show("قيمة الدرجة الثانية والرابعة يجب أن لا تزيد عن 30.");
                    return;
                }
                // التحقق مما إذا كان الطالب موجودًا في قاعدة البيانات
                string checkname = "SELECT COUNT(*) FROM student WHERE student_id = @studentID";
                    SqlCommand checkCommand = new SqlCommand(checkname, connection);
                    checkCommand.Parameters.AddWithValue("@studentID", studentID);
                    int studentCount = (int)checkCommand.ExecuteScalar();

                    if (studentCount == 0)
                    {
                        MessageBox.Show("الطالب غير موجود في قاعدة البيانات.");
                        return;
                    }

                    // التحقق مما إذا كانت الدرجة موجودة بالفعل في قاعدة البيانات
                    string checkdegray = "SELECT COUNT(*) FROM degray WHERE student_id = @studentID AND class_id = @classID AND subject_id = @subject";
                    SqlCommand check = new SqlCommand(checkdegray, connection);
                    check.Parameters.AddWithValue("@studentID", studentID);
                    check.Parameters.AddWithValue("@classID", classID);
                    check.Parameters.AddWithValue("@subject", subject);
                    int degreeCount = (int)check.ExecuteScalar();

                    if (degreeCount > 0)
                    {
                        MessageBox.Show("الدرجة موجودة مسبقًا في قاعدة البيانات.");
                        return;
                    }
                    string query = "INSERT INTO degray (student_id, class_id, subject_id, frist_sum, made_term, second_sum, final_term) VALUES (@studentID, @classID, @subject, @deg1, @deg2, @deg3, @deg4)";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@studentID", studentID);
                    command.Parameters.AddWithValue("@classID", classID);
                    command.Parameters.AddWithValue("@subject", subject);
                    command.Parameters.AddWithValue("@deg1", deg1);
                    command.Parameters.AddWithValue("@deg2", deg2);
                    command.Parameters.AddWithValue("@deg3", deg3);
                    command.Parameters.AddWithValue("@deg4", deg4);
                    command.ExecuteNonQuery();
                    MessageBox.Show("تم اضافة الدرجة بنجاح.");

                    txt_deg1.Text = "";
                    txt_deg2.Text = "";
                    txt_deg3.Text = "";
                    txt_deg4.Text = "";
                }

                catch (Exception ex)
                {
                    MessageBox.Show("حدث خطأ عند إضافة الدرجات: " + ex.Message);
                }
            
        }
      


        private void txt_id_TextChanged_1(object sender, EventArgs e)
        {
            string searchID = txt_id.Text;

            connection db = new connection();
            string sql = "SELECT name FROM student WHERE student_id = @id";
            db.disconnect();

            SqlCommand cmd = new SqlCommand(sql, db.connect());
            cmd.Parameters.AddWithValue("@id", searchID);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                string name = dr["name"].ToString();
                txt_name.Text = name;
            }
            else
            {
                txt_name.Text = "";
            }

            dr.Close();
            db.disconnect();
            groupBox1.Enabled = true;
        }

        private void txt_deg1_TextChanged(object sender, EventArgs e)
        {
            errorProvider1.SetIconAlignment(txt_deg1, ErrorIconAlignment.MiddleLeft);
            errorProvider1.SetIconPadding(txt_deg1, 2);
            errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;


        }

        private void txt_deg2_TextChanged(object sender, EventArgs e)
        {
            errorProvider1.SetIconAlignment(txt_deg2, ErrorIconAlignment.MiddleLeft);
            errorProvider1.SetIconPadding(txt_deg2, 2);
            errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        }

        private void txt_deg3_TextChanged(object sender, EventArgs e)
        {
            errorProvider1.SetIconAlignment(txt_deg3, ErrorIconAlignment.MiddleLeft);
            errorProvider1.SetIconPadding(txt_deg3, 2);
            errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        }

        private void txt_deg4_TextChanged(object sender, EventArgs e)
        {
            errorProvider1.SetIconAlignment(txt_deg4, ErrorIconAlignment.MiddleLeft);
            errorProvider1.SetIconPadding(txt_deg4, 2);
            errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        }
    }
}
