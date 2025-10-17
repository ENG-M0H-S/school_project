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
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            home hom = new home();
            hom.Show();
            this.Hide();
        }

        int wrongPasswordCount = 0;

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                errorProvider1.SetError(textBox1, "ادخل اسم المستخدم.");
            }

            if (textBox2.Text == "")
            {
                errorProvider1.SetError(textBox2, "ادخل كلمة المرور.");
            }

            string username = textBox1.Text;
            string password = textBox2.Text;


            string connectionString = "Data Source=.;Initial Catalog=School;Integrated Security=True";
            string query = $"SELECT job_name FROM Users WHERE user_name = '{username}' AND password = '{password}';";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    SqlCommand command = new SqlCommand(query, connection);
                    object result = command.ExecuteScalar();

                    if (result != null) // تم العثور على سجل يتطابق مع المعلومات المدخلة
                    {
                        string jobTitle = result.ToString();

                        // فتح واجهة المستخدم المناسبة بناءً على وظيفة المستخدم
                        switch (jobTitle)
                        {
                            case "manager":
                                admin managerForm = new admin();
                                managerForm.Show();
                                break;
                            case "affers":
                                student archiveForm = new student();
                                archiveForm.Show();
                                break;
                            case "control":
                                degray controlForm = new degray();
                                controlForm.Show();
                                break;
                            case "reception":
                                reception secretaryForm = new reception();
                                secretaryForm.Show();
                                break;
                            default:
                                MessageBox.Show("لا يوجد واجهة مستخدم متوفرة لهذا المستخدم.", "خطأ في تسجيل الدخول", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                break;
                        }

                        // إغلاق واجهة تسجيل الدخول
                        this.Hide();
                    }
                    else // لم يتم العثور على سجل يتطابق مع المعلومات المدخلة
                    {
                        MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة.");
                        textBox1.Text = "";
                        textBox2.Text = "";
                        textBox1.Focus();
                        wrongPasswordCount++;

                        if (wrongPasswordCount == 3)
                        {
                            //MessageBox.Show("لقد أدخلت كلمة المرور الخاطئة ثلاث مرات، سيتم إغلاق التطبيق.");
                            Application.Exit();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء الاتصال بقاعدة البيانات: " + ex.Message);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            errorProvider1.SetError(textBox1, "");
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            errorProvider1.SetError(textBox2, "");
        }
    }
}
