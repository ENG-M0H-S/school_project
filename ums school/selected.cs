using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ums_school
{
    class selected
    {
        private SqlDataAdapter adapter;
        private DataTable table;

        public void LoadStudentsByClassID(DataGridView dataGridView, int classID)
        {
            connection db = new connection();

            try
            {
                string query = "SELECT student.student_id, student.name, student.age, student.gender, student.phone, student.address, class.class_name FROM student INNER JOIN class ON student.class_id = class.class_id WHERE student.class_id = @classID";
                SqlCommand command = new SqlCommand(query, db.connect());
                command.Parameters.AddWithValue("@classID", classID);

                adapter = new SqlDataAdapter(command);
                table = new DataTable();
                adapter.Fill(table);

                dataGridView.DataSource = table;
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
    

