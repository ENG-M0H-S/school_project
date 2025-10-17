using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ums_school
{
    public partial class re_1 : Form
    {
        public re_1()
        {
            InitializeComponent();
        }

        private void re_1_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'schoolDataSet1._class' table. You can move, or remove it, as needed.
            this.classTableAdapter.Fill(this.schoolDataSet1._class);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string cl_select = comboBox1.SelectedValue.ToString();
            reception re = new reception();
            student_re report_stu = new student_re(cl_select);
            report_stu.MdiParent = re.MdiParent;
            report_stu.Show();
           
        }
    }
}
