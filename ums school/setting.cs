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
    public partial class setting : Form
    {
        public setting()
        {
            InitializeComponent();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
        }
        public static Color ApplicationColor { get; set; }
        private void pictureBox1_Click(object sender, EventArgs e)
        {

            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {

                Color selectedColor = colorDialog1.Color;


                foreach (Control control in Application.OpenForms)
                {
                    control.BackColor = selectedColor;
                }
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                // استخدام الخط المختار
                Font selectedFont = fontDialog1.Font;

                foreach (Control control in Application.OpenForms)
                {
                    control.Font = selectedFont;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string user = txt_name.Text;
            string pass = password.Text;
            string newpass = newPassword.Text;
            string conferpass = confirm.Text;
            connection db = new connection();
            db.disconnect();

            string query = "SELECT COUNT(*) FROM users WHERE user_name = @Username AND password = @Password";
            SqlCommand command = new SqlCommand(query, db.connect());
            command.Parameters.AddWithValue("@Username", user);
            command.Parameters.AddWithValue("@Password", pass); // استخدمت قيمة pass بدلاً من password
            int count = (int)command.ExecuteScalar();
            db.disconnect();

            if (count > 0)
            {
                if (newpass == conferpass)
                {
                    string upd = "UPDATE users SET password = @Password WHERE user_name = @Username";
                    SqlCommand cmd = new SqlCommand(upd, db.connect());
                    cmd.Parameters.AddWithValue("@Password", newpass);
                    cmd.Parameters.AddWithValue("@Username", user);
                    cmd.ExecuteNonQuery();

                    db.disconnect();
                    MessageBox.Show("تم تغيير كلمة المرور بنجاح!");
                }
                else
                {
                    MessageBox.Show("كلمة المرور الجديدة وتأكيد كلمة المرور غير متطابقتين!");
                }
            }
            else
            {
                MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة!");
            }
        }
    }
}
