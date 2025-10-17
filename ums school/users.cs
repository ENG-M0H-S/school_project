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
    public partial class users : Form
    {
       public users()
        {
            
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=.;Database=School;Integrated Security=True");
            con.Open();
            string job = string.Empty;
            if (radioButton1.Checked)
            {
                job = "affers";
            }
            else if (radioButton2.Checked)
            {
                job = "control";
            }
            else if (radioButton3.Checked)
            {
                job = "reception";
            }
            try
            {
                string str = "INSERT INTO users (user_name, password, job_name) VALUES (@userName, @password, @job);";

                SqlCommand cmd = new SqlCommand(str, con);
                cmd.Parameters.AddWithValue("@userName", textBox1.Text);
                cmd.Parameters.AddWithValue("@password", textBox2.Text);
                cmd.Parameters.AddWithValue("@job", job);
                cmd.ExecuteNonQuery();

                string str1 = "SELECT MAX(user_id) FROM users ;";

                SqlCommand cmd1 = new SqlCommand(str1, con);
                SqlDataReader dr = cmd1.ExecuteReader();
                if (dr.Read())
                {
                    MessageBox.Show("" + textBox1.Text + "  تمت اضافة المستخدم بنجاح " + textBox2.Text + "  برقم تسلسلي " + dr.GetInt32(0) + ".", "Important Message");
                    Refresh();
                    
                }
            }
            catch (SqlException excep)
            {
                MessageBox.Show(excep.Message);
            }
            con.Close();
        }
    

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

            SqlConnection con = new SqlConnection(@"Data Source=.;Database=School;Integrated Security=True");
            con.Open();
            // قم بإستعلام قاعدة البيانات للحصول على المستخدم وكلمة المرور
            string sqlQuery = "SELECT user_name, password FROM users WHERE job_name = 'affers' ";
            SqlCommand command = new SqlCommand(sqlQuery, con);
         
            try
            {
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    // عرض اسم المستخدم في مربع النص المخصص له
                    textBox1.Text = reader["user_name"].ToString();
                    // عرض كلمة المرور في مربع النص المخصص لها
                    textBox2.Text = reader["password"].ToString();
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                // معالجة الأخطاء
                MessageBox.Show("حدث خطأ أثناء الوصول إلى قاعدة البيانات: " + ex.Message);
            }
            

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=.;Database=School;Integrated Security=True");
            con.Open();
            // قم بإستعلام قاعدة البيانات للحصول على المستخدم وكلمة المرور
            string sqlQuery = "SELECT user_name, password FROM users WHERE job_name = 'control' ";
            SqlCommand command = new SqlCommand(sqlQuery, con);

            try
            {
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    // عرض اسم المستخدم في مربع النص المخصص له
                    textBox1.Text = reader["user_name"].ToString();
                    // عرض كلمة المرور في مربع النص المخصص لها
                    textBox2.Text = reader["password"].ToString();
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                // معالجة الأخطاء
                MessageBox.Show("حدث خطأ أثناء الوصول إلى قاعدة البيانات: " + ex.Message);
            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=.;Database=School;Integrated Security=True");
            con.Open();
            // قم بإستعلام قاعدة البيانات للحصول على المستخدم وكلمة المرور
            string sqlQuery = "SELECT user_name, password FROM users WHERE job_name = 'reception' ";
            SqlCommand command = new SqlCommand(sqlQuery, con);

            try
            {
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    // عرض اسم المستخدم في مربع النص المخصص له
                    textBox1.Text = reader["user_name"].ToString();
                    // عرض كلمة المرور في مربع النص المخصص لها
                    textBox2.Text = reader["password"].ToString();
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                // معالجة الأخطاء
                MessageBox.Show("حدث خطأ أثناء الوصول إلى قاعدة البيانات: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=.;Database=School;Integrated Security=True");
            con.Open();
            string job = string.Empty;
            if (radioButton1.Checked)
            {
                job = "affers";
            }
            else if (radioButton2.Checked)
            {
                job = "control";
            }
            else if (radioButton3.Checked)
            {
                job = "reception";
            }
            try
            {
                string str = "UPDATE users SET user_name = @userName, password = @password WHERE job_name = @job;";

                SqlCommand cmd = new SqlCommand(str, con);
                cmd.Parameters.AddWithValue("@userName", textBox1.Text);
                cmd.Parameters.AddWithValue("@password", textBox2.Text);
                cmd.Parameters.AddWithValue("@job", job);
                cmd.ExecuteNonQuery();

                MessageBox.Show("تم تعديل بيانات المستخدم " + textBox1.Text + " بنجاح.", "رسالة هامة");

                Refresh();
            }
            catch (SqlException excep)
            {
                MessageBox.Show(excep.Message);
            }
            con.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=.;Database=School;Integrated Security=True");
            con.Open();
            string job = string.Empty;
            if (radioButton1.Checked)
            {
                job = "affers";
            }
            else if (radioButton2.Checked)
            {
                job = "control";
            }
            else if (radioButton3.Checked)
            {
                job = "reception";
            }
            try
            {
                string str = "DELETE FROM users WHERE job_name = '" + job + "';";

                SqlCommand cmd = new SqlCommand(str, con);
                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("تم حذف بيانات المستخدم بنجاح.", "رسالة هامة");
                }
                else
                {
                    MessageBox.Show("لا يوجد مستخدم بالمعرّف المحدد.", "رسالة هامة");
                }

                Refresh();
            }
            catch (SqlException excep)
            {
                MessageBox.Show(excep.Message);
            }
            con.Close();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
