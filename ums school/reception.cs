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
    public partial class reception : Form
    {
        private SqlDataAdapter gradesAdapter;
        private SqlDataAdapter subjectsAdapter;
        private DataSet dataSet;

        public reception()
        {
            InitializeComponent();
        }

        private void reception_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'schoolDataSet1.degray' table. You can move, or remove it, as needed.
            this.degrayTableAdapter.Fill(this.schoolDataSet1.degray);
            // TODO: This line of code loads data into the 'schoolDataSet1.student' table. You can move, or remove it, as needed.
            this.studentTableAdapter.Fill(this.schoolDataSet1.student);
            // إضافة عمود جديد بالاسم "الصف"
            dataGridView1.Columns.Add("الصف", "الصف");
            connection db = new connection();

            db.connect();
            // قم بتنفيذ استعلام SQL لجلب بيانات الصفوف وربطها ببيانات الطلاب
            string query = "SELECT student.student_id, student.name,student.age,student.gender,student.phone,student.address, class.class_name FROM student  INNER JOIN class  ON student.class_id = class.class_id";
            DataTable dataTable = new DataTable();
            SqlCommand command = new SqlCommand(query, db.con);
            SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
            dataAdapter.Fill(dataTable);

            db.disconnect();

            // ربط بيانات الصفوف بـ DataGridView
            dataGridView1.DataSource = dataTable;

            // تعيين قيمة الخاصية DataPropertyName للعمود "الصف"
            dataGridView1.Columns["الصف"].DataPropertyName = "class_name";

            dataSet = new DataSet();

            // جلب بيانات جدول الدرجات
            string gradesQuery = "SELECT degray.subject_id, subject.subject_name, degray.frist_sum, degray.made_term, degray.second_sum, degray.final_term " +
                                 "FROM degray INNER JOIN subject ON degray.subject_id = subject.subject_id";
            gradesAdapter = new SqlDataAdapter(gradesQuery, db.con);
            gradesAdapter.Fill(dataSet, "degray");

            // جلب بيانات جدول المواد
            string subjectsQuery = "SELECT * FROM subject";
            subjectsAdapter = new SqlDataAdapter(subjectsQuery, db.con);
            subjectsAdapter.Fill(dataSet, "subject");

            // إزالة البيانات من جدول الدرجات
            dataSet.Tables["degray"].Clear();
            // ربط DataGridview بجدول الدرجات
            dataGridView2.DataSource = dataSet.Tables["degray"];

            // تغيير أسماء الحقول المعروضة هنا
            dataGridView2.Columns["subject_id"].HeaderText = " ";
            dataGridView2.Columns["subject_name"].HeaderText = "المادة";
            dataGridView2.Columns["frist_sum"].HeaderText = "المحصلة1";
            dataGridView2.Columns["made_term"].HeaderText = "نصف العام";
            dataGridView2.Columns["second_sum"].HeaderText = "المحصلة2";
            dataGridView2.Columns["final_term"].HeaderText = "نهاية العام";

            // تحديد حجم الحقول في جدول البيانات
            dataGridView2.Columns["subject_id"].Width = 30; // تعيين عرض الحقل بقيمة 100 بكسل
            dataGridView2.Columns["subject_name"].Width = 150; // تعيين عرض الحقل بقيمة 150 بكسل
            dataGridView2.Columns["frist_sum"].Width = 120; // تعيين عرض الحقل بقيمة 120 بكسل
            dataGridView2.Columns["made_term"].Width = 120; // تعيين عرض الحقل بقيمة 120 بكسل
            dataGridView2.Columns["second_sum"].Width = 120; // تعيين عرض الحقل بقيمة 120 بكسل
            dataGridView2.Columns["final_term"].Width = 120; // تعيين عرض الحقل بقيمة 120 بكسل

            //ترتيب الدرجات حسب رقم المادة
            dataGridView2.Sort(dataGridView2.Columns["subject_id"], ListSortDirection.Ascending);
            // إضافة حقل جديد لعرض مجموع الدرجات
            dataGridView2.Columns.Add("TotalGrade", "المجموع");
            dataGridView2.Columns["TotalGrade"].ReadOnly = true;
            dataGridView2.Columns["TotalGrade"].DefaultCellStyle.BackColor = System.Drawing.Color.LightGray;

            // حساب مجموع الدرجات وعرضه في الحقل الأخير
            CalculateTotalGrade();

        }

        private void CalculateTotalGrade()
        {
            int totalGradesSum = 0;
            int totalSubjectsCount = 0;

            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                if (row.Cells["frist_sum"].Value != null && row.Cells["made_term"].Value != null &&
                    row.Cells["second_sum"].Value != null && row.Cells["final_term"].Value != null)
                {
                    int grade1, grade2, grade3, grade4;

                    if (int.TryParse(row.Cells["frist_sum"].Value.ToString(), out grade1) &&
                        int.TryParse(row.Cells["made_term"].Value.ToString(), out grade2) &&
                        int.TryParse(row.Cells["second_sum"].Value.ToString(), out grade3) &&
                        int.TryParse(row.Cells["final_term"].Value.ToString(), out grade4))
                    {
                        int totalGrade = grade1 + grade2 + grade3 + grade4;

                        row.Cells["TotalGrade"].Value = totalGrade.ToString();

                        totalGradesSum += totalGrade;
                        totalSubjectsCount++;
                    }
                }
            }

            double average = 0;

            if (totalSubjectsCount > 0)
            {
                average = (double)totalGradesSum / totalSubjectsCount;
            }

            double roundedAverage = Math.Round(average * 4) / 4; // تقريب الأرقام إلى رقمين بعد الفاصلة

            string overallGrade = "";

            if (average >= 90)
            {
                overallGrade = "ممتاز";
            }
            else if (average >= 80)
            {
                overallGrade = "جيد جداً";
            }
            else if (average >= 70)
            {
                overallGrade = "جيد";
            }
            else if (average >= 60)
            {
                overallGrade = "مقبول";
            }
            else
            {
                overallGrade = "ضعيف";
            }

            total_txt.Text = totalGradesSum.ToString();
            avg_txt.Text = roundedAverage.ToString();
            apper_txt.Text = overallGrade;
        }
        private void clare()
        {
            co_search.Text = "";
            textBox3.Text = "";
        }
        private void pictureBox4_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("هل تريد الخروج من البرنامج", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            selected stuClass = new selected();
            stuClass.LoadStudentsByClassID(dataGridView1, 1);
            clare();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            selected stuClass = new selected();
            stuClass.LoadStudentsByClassID(dataGridView1, 2);
            clare();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            selected stuClass = new selected();
            stuClass.LoadStudentsByClassID(dataGridView1, 3);
            clare();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            selected stuClass = new selected();
            stuClass.LoadStudentsByClassID(dataGridView1, 4);
            clare();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            selected stuClass = new selected();
            stuClass.LoadStudentsByClassID(dataGridView1, 5);
            clare();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            selected stuClass = new selected();
            stuClass.LoadStudentsByClassID(dataGridView1, 6);
            clare();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            selected stuClass = new selected();
            stuClass.LoadStudentsByClassID(dataGridView1, 7);
            clare();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            selected stuClass = new selected();
            stuClass.LoadStudentsByClassID(dataGridView1, 8);
            clare();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            selected stuClass = new selected();
            stuClass.LoadStudentsByClassID(dataGridView1, 9);
            clare();
        }
        private void refrash()
        {
            connection db = new connection();

            try
            {



                db.connect();
                // قم بتنفيذ استعلام SQL لجلب بيانات الصفوف وربطها ببيانات الطلاب
                string query = "SELECT student.student_id, student.name,student.age,student.gender,student.phone,student.address, class.class_name FROM student  INNER JOIN class  ON student.class_id = class.class_id";
                DataTable dataTable = new DataTable();
                SqlCommand command = new SqlCommand(query, db.con);
                SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                dataAdapter.Fill(dataTable);

                db.disconnect();

                // ربط بيانات الصفوف بـ DataGridView
                dataGridView1.DataSource = dataTable;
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
        private void pictureBox5_Click(object sender, EventArgs e)
        {
            refrash();
            clare();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
         
            connection db = new connection();
            string searchCriteria = co_search.SelectedItem.ToString();

            string sql = "";
            if (searchCriteria == "الاسم")
            {
                sql = "SELECT student.student_id, student.name, student.age, student.gender, student.phone, student.address, class.class_name " +
                      "FROM student " +
                      "INNER JOIN class ON student.class_id = class.class_id " +
                      "WHERE student.name LIKE '%' + @searchValue + '%'";
            }
            else if (searchCriteria == "الرقم")
            {
                sql = "SELECT student.student_id, student.name, student.age, student.gender, student.phone, student.address, class.class_name " +
                      "FROM student " +
                      "INNER JOIN class ON student.class_id = class.class_id " +
                      "WHERE student.student_id = @searchValue";
            }

            SqlCommand cmd = new SqlCommand(sql, db.connect());
            cmd.Parameters.AddWithValue("@searchValue", textBox3.Text);

            SqlDataReader dr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(dr);
            dataGridView1.DataSource = dt;

            db.disconnect();
        
    }

        private void co_search_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBox3.Enabled = true;
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            connection db = new connection();
            string searchCriteria = co_search.SelectedItem?.ToString();
            // يرجى ملاحظة استخدام العملية "?." للتحقق من عدم وجود قيمة محددة لـ comboBox1.SelectedItem
            if (searchCriteria == "الاسم")
            {

                if (char.IsDigit(e.KeyChar))
                {
                    MessageBox.Show("لا يمكن إضافة رقم ");
                    e.Handled = true;
                }

            }
            else if (searchCriteria == "الرقم")
            {
                if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
                {
                    MessageBox.Show("يرجى إدخال أرقام فقط.");
                    e.Handled = true;
                }
            }
            else if (string.IsNullOrEmpty(searchCriteria))
            {
                MessageBox.Show("يجب تحديد نوع البحث.");
                e.Handled = true;
            }
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {


            string searchID = textBox4.Text;


            connection db = new connection();
            string sql = "SELECT name FROM student WHERE student_id = @id";
            db.disconnect();

            SqlCommand cmd = new SqlCommand(sql, db.connect());
            cmd.Parameters.AddWithValue("@id", searchID);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                string name = dr["name"].ToString();
                textBox8.Text = name;
                dataGridView2.Visible = true;
                groupBox5.Visible = true;
                groupBox6.Visible = true;

            }
            else
            {
                textBox8.Text = "";
            }

            dr.Close();

            string studentID = textBox4.Text;
            string studentName = textBox8.Text;

            try
            {
                // جلب معرّف الصف الحالي للطالب
                string currentClassQuery = "SELECT class_id FROM student WHERE student_id = @studentID";
                SqlCommand currentClassCommand = new SqlCommand(currentClassQuery, db.con);
                currentClassCommand.Parameters.AddWithValue("@studentID", studentID);
                string currentClassID = currentClassCommand.ExecuteScalar().ToString();

                // جلب درجات الصف الحالي للطالب
                string gradesQuery = "SELECT degray.subject_id, subject.subject_name, degray.frist_sum, degray.made_term, degray.second_sum, degray.final_term " +
                                     "FROM degray INNER JOIN subject ON degray.subject_id = subject.subject_id " +
                                     "WHERE degray.student_id = @studentID AND degray.class_id = @classID";
                SqlCommand gradesCommand = new SqlCommand(gradesQuery, db.con);
                gradesCommand.Parameters.AddWithValue("@studentID", studentID);
                gradesCommand.Parameters.AddWithValue("@classID", currentClassID);
                SqlDataAdapter adapter = new SqlDataAdapter(gradesCommand);
                DataTable gradesTable = new DataTable();
                adapter.Fill(gradesTable);

                if (gradesTable.Rows.Count > 0)
                {
                    dataGridView2.DataSource = gradesTable;
                    dataGridView2.Sort(dataGridView2.Columns["subject_id"], ListSortDirection.Ascending);

                    CalculateTotalGrade();

                    string cl = currentClassID;
                    string classname = "SELECT class_name FROM class WHERE class_id = @classID";
                    SqlCommand currentCommand = new SqlCommand(classname, db.con);
                    currentCommand.Parameters.AddWithValue("@classID", currentClassID);
                    string currentClassName = currentCommand.ExecuteScalar()?.ToString();
                    // عرض اسم الصف في مربع النص
                    txt_name.Text = currentClassName;
                }
                else
                {
                    MessageBox.Show("لا توجد درجات متاحة للصف المحدد.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ في استرجاع الدرجات: " + ex.Message);
            }

            db.disconnect();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

            connection db = new connection();
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                string studentID = row.Cells[0].Value.ToString();

                // استعلام SQL لجلب عدد الدرجات للطالب
                string countGradesQuery = "SELECT COUNT(*) FROM degray WHERE student_id = @studentID";
                SqlCommand countGradesCmd = new SqlCommand(countGradesQuery, db.connect());
                countGradesCmd.Parameters.AddWithValue("@studentID", studentID);
                int gradesCount = Convert.ToInt32(countGradesCmd.ExecuteScalar());

                if (gradesCount > 0)
                {
                    // يوجد درجات للطالب، قم بعرضها في الصفحة الثانية
                    textBox4.Text = studentID;
                    tabControl1.SelectedTab = tabPage3;
                }
                else
                {
                    // لا يوجد درجات للطالب، بقاء على الصفحة الأولى
                    MessageBox.Show("لا يوجد درجات لهذا الطالب.");
                }

                db.disconnect();
            }
        }
        private void gradeClass(int classID)
        {
            connection db = new connection();
            string studentID = textBox4.Text;
            try
            {
                // جلب درجات الصف المحدد
                string gradesQuery = "SELECT degray.subject_id, subject.subject_name, degray.frist_sum, degray.made_term, degray.second_sum, degray.final_term " +
                                     "FROM degray INNER JOIN subject ON degray.subject_id = subject.subject_id " +
                                     "WHERE degray.student_id = @studentID AND degray.class_id = @classID";
                SqlCommand gradesCommand = new SqlCommand(gradesQuery, db.con);
                gradesCommand.Parameters.AddWithValue("@studentID", studentID);
                gradesCommand.Parameters.AddWithValue("@classID", classID);
                SqlDataAdapter adapter = new SqlDataAdapter(gradesCommand);
                DataTable gradesTable = new DataTable();
                adapter.Fill(gradesTable);

                if (gradesTable.Rows.Count > 0)
                {
                    dataGridView2.DataSource = gradesTable;
                    dataGridView2.Sort(dataGridView2.Columns["subject_id"], ListSortDirection.Ascending);

                    CalculateTotalGrade();
                }
                else
                {
                    MessageBox.Show("لا توجد درجات متاحة للصف المحدد.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ في استرجاع الدرجات: " + ex.Message);
            }

            db.disconnect();
        }
        private void cl_1_Click(object sender, EventArgs e)
        {
            gradeClass(1);
            txt_name.Text = "الاول";
        }

        private void cl_2_Click(object sender, EventArgs e)
        {
            gradeClass(2);
            txt_name.Text = "الثاني";
        }

        private void cl_3_Click(object sender, EventArgs e)
        {
            gradeClass(3);
            txt_name.Text = "الثالث";
        }

        private void cl_4_Click(object sender, EventArgs e)
        {
            gradeClass(4);
            txt_name.Text = "الرابع";
        }

        private void cl_5_Click(object sender, EventArgs e)
        {
            gradeClass(5);
            txt_name.Text = "الخامس";
        }

        private void cl_6_Click(object sender, EventArgs e)
        {
            gradeClass(6);
            txt_name.Text = "السادس";
        }

        private void cl_7_Click(object sender, EventArgs e)
        {
            gradeClass(7);
            txt_name.Text = "السابع";
        }

        private void cl_8_Click(object sender, EventArgs e)
        {
            gradeClass(8);
            txt_name.Text = "الثامن";
        }

        private void cl_9_Click(object sender, EventArgs e)
        {
            gradeClass(9);
            txt_name.Text = "التاسع";
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            home hm = new home();
            hm.Show();
            this.Hide();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 1;
        }

        private void طباعةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            re_1 student = new re_1();
            student.MdiParent = this.MdiParent;
            student.Show();
        }

        private void dataGridView2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
           
                
                string studentId = textBox4.Text;

                // افتح النموذج الثاني وقم بتمرير قيمة معرف الطالب إليه
                re_2 re = new re_2(studentId);
                re.Show();
            
        }

        private void طباعةToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string studentId = textBox4.Text;

            // افتح النموذج الثاني وقم بتمرير قيمة معرف الطالب إليه
            re_2 re = new re_2(studentId);
            re.Show();
        }
    }
}
