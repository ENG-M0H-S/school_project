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
    public partial class add : Form
    {

       

        string connectionString = "Data Source=.;Initial Catalog=School;Integrated Security=True";
        public add()
        {
            InitializeComponent();
        }

        private void add_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'schoolDataSet1._class' table. You can move, or remove it, as needed.
            this.classTableAdapter.Fill(this.schoolDataSet1._class);
            int lastRecordId = GetLastRecordId();
            int newRecordId = lastRecordId + 1;
            textBox1.Text = newRecordId.ToString();
        }

        private int GetLastRecordId()
        {
            int lastRecordId = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // قم بتنفيذ استعلام SELECT لجلب آخر رقم من الرقم التسلسلي في الجدول
                    string selectQuery = "SELECT MAX(student_id) FROM student;";
                    SqlCommand command = new SqlCommand(selectQuery, connection);

                    // جلب القيمة المسترجعة (آخر رقم من الرقم التسلسلي)
                    object result = command.ExecuteScalar();
                    if (result != DBNull.Value)
                    {
                        lastRecordId = Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء جلب آخر رقم من الرقم التسلسلي: " + ex.Message);
            }

            return lastRecordId;
        }
       

            private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=.;Database=School;Integrated Security=True");
            con.Open();
            string gender = string.Empty;
            if (radioButton1.Checked)
            {
                gender = "ذكر";
            }
            else if (radioButton2.Checked)
            {
                gender = "انثى";
            }

            // التحقق من اكتمال جميع الحقول
            if (string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox5.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text) ||
                comboBox1.SelectedValue == null ||
                string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("يرجى ملء جميع الحقول.", "خطأ");
            }
            else
            {
                try
                {
                    string str = "INSERT INTO student(name, gender, address, phone, class_id, Age) VALUES(@name, @gender, @address, @phone, @classId, @age);";

                    SqlCommand cmd = new SqlCommand(str, con);
                    cmd.Parameters.AddWithValue("@name", textBox2.Text);
                    cmd.Parameters.AddWithValue("@gender", gender);
                    cmd.Parameters.AddWithValue("@address", textBox5.Text);
                    cmd.Parameters.AddWithValue("@phone", textBox4.Text);
                    cmd.Parameters.AddWithValue("@classId", comboBox1.SelectedValue);
                    cmd.Parameters.AddWithValue("@age", textBox3.Text);
                    cmd.ExecuteNonQuery();

                    string str1 = "SELECT MAX(student_id) FROM student;";

                    SqlCommand cmd1 = new SqlCommand(str1, con);
                    SqlDataReader dr = cmd1.ExecuteReader();
                    if (dr.Read())
                    {
                        MessageBox.Show("  تمت اضافة  " + textBox2.Text + "  بنجاح   " + " \n" + "  ورقمه التسلسلي " + dr.GetInt32(0) + ".", "Important Message");
                        this.Hide();
                        student stu = new student();
                        stu.Refresh();
                    }
                }
                catch (SqlException excep)
                {
                    MessageBox.Show(excep.Message);
                }
            }

            con.Close();
        }


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }
    } }