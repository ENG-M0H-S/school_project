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
    public partial class degray : Form
    {
    
        
        private DataSet dataSet;
        private SqlDataAdapter gradesAdapter;
        private SqlDataAdapter subjectsAdapter;

        public degray()
        {
            InitializeComponent();

        }

        private void degray_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'schoolDataSet1.subject' table. You can move, or remove it, as needed.
            this.subjectTableAdapter.Fill(this.schoolDataSet1.subject);
            // TODO: This line of code loads data into the 'schoolDataSet1.student' table. You can move, or remove it, as needed.
            this.studentTableAdapter.Fill(this.schoolDataSet1.student);
            // TODO: This line of code loads data into the 'schoolDataSet1.degray' table. You can move, or remove it, as needed.
            this.degrayTableAdapter.Fill(this.schoolDataSet1.degray);

            this.Size = new Size(980, 600);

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
                int grade1 = Convert.ToInt32(row.Cells["frist_sum"].Value);
                int grade2 = Convert.ToInt32(row.Cells["made_term"].Value);
                int grade3 = Convert.ToInt32(row.Cells["second_sum"].Value);
                int grade4 = Convert.ToInt32(row.Cells["final_term"].Value);

                int totalGrade = grade1 + grade2 + grade3 + grade4;

                row.Cells["TotalGrade"].Value = totalGrade;

                totalGradesSum += totalGrade;
                totalSubjectsCount++;
            }

            double average = (double)totalGradesSum / totalSubjectsCount;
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

            total.Text = totalGradesSum.ToString();
            avg.Text = roundedAverage.ToString();
            textBox12.Text = overallGrade;
        }


        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // حفظ التغييرات في قاعدة البيانات عند إغلاق النموذج
            SqlCommandBuilder gradesBuilder = new SqlCommandBuilder(gradesAdapter);
            gradesAdapter.Update(dataSet, "degray");

            SqlCommandBuilder subjectsBuilder = new SqlCommandBuilder(subjectsAdapter);
            subjectsAdapter.Update(dataSet, "subject");
        }

        private void إضافةدرجهToolStripMenuItem_Click(object sender, EventArgs e)
        {
            add_degray adg = new add_degray();
            adg.Show();
            Size = new Size(980, 600);
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            home hom = new home();
            hom.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
        }

        private void تعديلدرجةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // edit_degray edit = new edit_degray ();
            //edit.Show();
            Size = new Size(1270, 600);
            dataGridView2.Enabled = true;
            button20.Visible = false;
            button19.Visible = true;
            label10.Text = "تعديل درجة";
            clare();
        }

        private void حذفدرجهToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Size = new Size(1270, 600);
            dataGridView2.Enabled = true;
            button20.Visible = true;
            button19.Visible = false;
            label10.Text = "حذف درجة";
            clare();
            co_sub.Enabled = false;
            d1.Enabled = false;
            d2.Enabled = false;
            d3.Enabled = false;
            d4.Enabled = false;

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Size = new Size(980, 600);
            dataGridView2.Enabled = true;
            clare();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("هل تريد الخروج من البرنامج", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {


            string searchID = textBox3.Text;

            connection db = new connection();
            string sql = "SELECT name FROM student WHERE student_id = @id";
            db.disconnect();

            SqlCommand cmd = new SqlCommand(sql, db.connect());
            cmd.Parameters.AddWithValue("@id", searchID);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                string name = dr["name"].ToString();
                textBox4.Text = name;
                dataGridView2.Visible = true;
                groupBox4.Visible = true;
                groupBox6.Visible = true;

            }
            else
            {
                textBox4.Text = "";
            }

            dr.Close();

            string studentID = textBox3.Text;
            string studentName = textBox4.Text;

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
                    // عرض معرف الصف في مربع النص
                    txt_no.Text = currentClassID;
                }
                else
                {
                    MessageBox.Show("لا توجد درجات متاحة للطالب.");
                    dataSet.Tables["degray"].Clear();

                }
            }
            catch (NullReferenceException ex)
            {
                MessageBox.Show("لا توجد درجات متاحة للطالب."+ ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ في استرجاع الدرجات: " + ex.Message);
            }

            db.disconnect();


        }

        private void button18_Click(object sender, EventArgs e)
        {
            selected stuClass = new selected();
            stuClass.LoadStudentsByClassID(dataGridView1, 1);
        }

        private void button17_Click(object sender, EventArgs e)
        {
            selected stuClass = new selected();
            stuClass.LoadStudentsByClassID(dataGridView1, 2);
        }

        private void button16_Click(object sender, EventArgs e)
        {
            selected stuClass = new selected();
            stuClass.LoadStudentsByClassID(dataGridView1, 3);
        }

        private void button15_Click(object sender, EventArgs e)
        {
            selected stuClass = new selected();
            stuClass.LoadStudentsByClassID(dataGridView1, 4);
        }

        private void button14_Click(object sender, EventArgs e)
        {
            selected stuClass = new selected();
            stuClass.LoadStudentsByClassID(dataGridView1, 5);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            selected stuClass = new selected();
            stuClass.LoadStudentsByClassID(dataGridView1, 6);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            selected stuClass = new selected();
            stuClass.LoadStudentsByClassID(dataGridView1, 7);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            selected stuClass = new selected();
            stuClass.LoadStudentsByClassID(dataGridView1, 8);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            selected stuClass = new selected();
            stuClass.LoadStudentsByClassID(dataGridView1, 9);
        }

        private void pictureBox3_Click(object sender, EventArgs e)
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

        private void refrash()
        {
            connection db = new connection();
            string studentID = textBox3.Text;
            string studentName = textBox4.Text;
            string classId = txt_no.Text;

            try
            {
                //db.connect();
                //// جلب معرّف الصف الحالي للطالب
                //string currentClassQuery = "SELECT class_id FROM student WHERE student_id = @studentID ";
                //SqlCommand currentClassCommand = new SqlCommand(currentClassQuery, db.con);
                //currentClassCommand.Parameters.AddWithValue("@studentID", studentID);
                //currentClassCommand.Parameters.AddWithValue("@classID", classId);
                //string currentClassID = currentClassCommand.ExecuteScalar().ToString();
                //db.disconnect();

                db.connect();
                // جلب درجات الصف الحالي للطالب
                string gradesQuery = "SELECT degray.subject_id, subject.subject_name, degray.frist_sum, degray.made_term, degray.second_sum, degray.final_term " +
                                     "FROM degray INNER JOIN subject ON degray.subject_id = subject.subject_id " +
                                     "WHERE degray.student_id = @studentID AND degray.class_id = @classID";
                SqlCommand gradesCommand = new SqlCommand(gradesQuery, db.con);
                gradesCommand.Parameters.AddWithValue("@studentID", studentID);
                gradesCommand.Parameters.AddWithValue("@classID", classId);
                SqlDataAdapter adapter = new SqlDataAdapter(gradesCommand);
                DataTable gradesTable = new DataTable();
                adapter.Fill(gradesTable);

                // عرض الدرجات في الجدول
                dataGridView2.DataSource = gradesTable;
                dataGridView2.Sort(dataGridView2.Columns["subject_id"], ListSortDirection.Ascending);

                CalculateTotalGrade();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ في استرجاع الدرجات: " + ex.Message);
            }
            finally
            {
                db.disconnect();
            }
        }
        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            string studentID = textBox3.Text;
            connection db = new connection();
            db.connect();


            string class_id = txt_no.Text;
            // عرض قيمة معرف الصف في cl_id
            cl_id.Text =class_id ;

            string stu_name = textBox4.Text;
            name.Text = stu_name;
            d1.Text = dataGridView2.CurrentRow.Cells[3].Value.ToString();
            d2.Text = dataGridView2.CurrentRow.Cells[4].Value.ToString();
            d3.Text = dataGridView2.CurrentRow.Cells[5].Value.ToString();
            d4.Text = dataGridView2.CurrentRow.Cells[6].Value.ToString();
            co_sub.Text = dataGridView2.CurrentRow.Cells[2].Value.ToString();
        }





        private void button19_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("هل انت متاكد من التعديل الذي ادخلته", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2);
            if (result == DialogResult.Yes)
            {
                connection db = new connection();
                try
                {
                    string studentID = textBox3.Text;
                    string subject = co_sub.SelectedValue.ToString();
                    string deg1 = d1.Text;
                    string deg2 = d2.Text;
                    string deg3 = d3.Text;
                    string deg4 = d4.Text;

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
                    string classId = cl_id.Text;
                    string query = "UPDATE degray SET frist_sum = @deg1, made_term = @deg2, second_sum = @deg3, final_term = @deg4 WHERE student_id = @studentID  AND subject_id = @subject AND class_id=@classID";
                    SqlCommand command = new SqlCommand(query, db.connect());
                    command.Parameters.AddWithValue("@deg1", deg1);
                    command.Parameters.AddWithValue("@deg2", deg2);
                    command.Parameters.AddWithValue("@deg3", deg3);
                    command.Parameters.AddWithValue("@deg4", deg4);
                    command.Parameters.AddWithValue("@studentID", studentID);
                    command.Parameters.AddWithValue("@classID", classId);
                    command.Parameters.AddWithValue("@subject", subject);
                    command.ExecuteNonQuery();
                    MessageBox.Show("تم تعديل الدرجات بنجاح.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("حدث خطأ عند تعديل الدرجات: " + ex.Message);
                }
                clare();
                refrash();
            }
        }
        private void clare()
        {
            name.Text = "";
            co_sub.Text = "";
            d1.Text = "";
            d2.Text = "";
            d3.Text = "";
            d4.Text = "";
            cl_id.Text="";
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            refrash();
        }

        private void gradeClass(int classID)
        {
            connection db = new connection();
            string studentID = textBox3.Text;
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
            
        }

        private void button20_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("سيتم حذف الدرجه نهائياً هل انت متاكد من قرارك \n مش بعدا ما ابسرته ما ريته", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2);
            if (result == DialogResult.Yes)
            {
                connection db = new connection();

                string studentID = textBox3.Text;
                string subject = co_sub.SelectedValue.ToString();
                string classId = cl_id.Text;
                string query = "DELETE FROM degray WHERE student_id = @studentID  AND subject_id = @subject AND class_id=@classID";
                SqlCommand command = new SqlCommand(query, db.connect());
                command.Parameters.AddWithValue("@studentID", studentID);
                command.Parameters.AddWithValue("@classID", classId);
                command.Parameters.AddWithValue("@subject", subject);
                command.ExecuteNonQuery();
                MessageBox.Show("تم حذف البيانات بنجاح.");
                refrash();
                db.disconnect();
                clare();
            }      
        }

        

        private void cl_1_Click_1(object sender, EventArgs e)
        {
            gradeClass(1);
            txt_name.Text = "الاول";
            txt_no.Text = "1";
        }

        private void cl_2_Click(object sender, EventArgs e)
        {
            gradeClass(2);
            txt_name.Text = "الثاني";
            txt_no.Text = "2";
        }

        private void cl_3_Click(object sender, EventArgs e)
        {
            gradeClass(3);
            txt_name.Text = "الثالث";
            txt_no.Text = "3";
        }

        private void cl_4_Click(object sender, EventArgs e)
        {
            gradeClass(4);
            txt_name.Text = "الرابع";
            txt_no.Text = "4";
        }

        private void cl_5_Click(object sender, EventArgs e)
        {
            gradeClass(5);
            txt_name.Text = "الخامس";
            txt_no.Text = "5";
        }

        private void cl_6_Click(object sender, EventArgs e)
        {
            gradeClass(6);
            txt_name.Text = "السادس";
            txt_no.Text = "6";

        }

        private void cl_7_Click(object sender, EventArgs e)
        {
            gradeClass(7);
            txt_name.Text = "السابع";
            txt_no.Text = "7";
        }

        private void cl_8_Click(object sender, EventArgs e)
        {
            gradeClass(8);
            txt_name.Text = "الثامن";
            txt_no.Text = "8";
        }

        private void cl_9_Click(object sender, EventArgs e)
        {
            gradeClass(9);
            txt_name.Text = "التاسع";
            txt_no.Text = "9";
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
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
                    textBox3.Text = studentID;
                    tabControl1.SelectedTab = tabPage1;
                }
                else
                {
                    // لا يوجد درجات للطالب، بقاء على الصفحة الأولى
                    MessageBox.Show("لا يوجد درجات لهذا الطالب.");
                }

                db.disconnect();
            }
        }

        private void pictureBox9_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("هل تريد الخروج من البرنامج", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2);
            if (result == DialogResult.Yes)
            { 
                Application.Exit();
            }
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage2;
        }

        private void pictureBox4_Click_1(object sender, EventArgs e)
        {
            home hom = new home();
            hom.Show();
            this.Hide();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

            
            string searchCriteria = comboBox1.SelectedItem.ToString();
            connection db = new connection();
            string query = "";
            if (searchCriteria == "الاسم")
            {
                query = "SELECT student.student_id, student.name, student.age, student.gender, student.phone, student.address, class.class_name " +
                      "FROM student " +
                      "INNER JOIN class ON student.class_id = class.class_id " +
                      "WHERE student.name LIKE '%' + @searchValue + '%'";
            }
            else if (searchCriteria == "الرقم")
            {
                query = "SELECT student.student_id, student.name, student.age, student.gender, student.phone, student.address, class.class_name " +
                      "FROM student " +
                      "INNER JOIN class ON student.class_id = class.class_id " +
                      "WHERE student.student_id = @searchValue"; 
            }
            SqlCommand cmd = new SqlCommand(query, db.connect());
            cmd.Parameters.AddWithValue("@searchValue", textBox2.Text);

            SqlDataReader dr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(dr);
            dataGridView1.DataSource = dt;

            db.disconnect();



        }
       
  
        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            connection db = new connection();
            string searchCriteria = comboBox1.SelectedItem?.ToString();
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

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 1;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
    } 
