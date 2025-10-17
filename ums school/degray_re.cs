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
    public partial class degray_re : Form
    {
        private SqlDataAdapter gradesAdapter;
        private DataSet dataSet;
        private SqlDataAdapter subjectsAdapter;
        private string studentID;
        private string studentName;
        private string selectClass;
        private string selectname;
        public degray_re(string studentID, string studentName, string selectClass, string selectname)
        {
            InitializeComponent();
            this.studentID = studentID;
            this.studentName = studentName;
            this.selectClass = selectClass;
            this.selectname = selectname;
        }

        private void degray_re_Load(object sender, EventArgs e)
        {
            connection db = new connection();
            db.disconnect();
            // جلب درجات الصف الحالي للطالب
            string gradesQuery = "SELECT degray.subject_id, subject.subject_name, degray.frist_sum, degray.made_term, degray.second_sum, degray.final_term " +
                                 "FROM degray INNER JOIN subject ON degray.subject_id = subject.subject_id " +
                                 "WHERE degray.student_id = @studentID AND degray.class_id = @classID";
            SqlCommand gradesCommand = new SqlCommand(gradesQuery, db.con);
            gradesCommand.Parameters.AddWithValue("@studentID", studentID);
            gradesCommand.Parameters.AddWithValue("@classID", selectClass);
            SqlDataAdapter adapter = new SqlDataAdapter(gradesCommand);
            DataTable gradesTable = new DataTable();
            adapter.Fill(gradesTable);

            
            
                dataGridView2.DataSource = gradesTable;
                dataGridView2.Sort(dataGridView2.Columns["subject_id"], ListSortDirection.Ascending);

            textBox1.Text = studentID;
            textBox2.Text = studentName;
            txt_name.Text = selectname;

               

                
                
                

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

                 db.disconnect();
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
    }
    }

