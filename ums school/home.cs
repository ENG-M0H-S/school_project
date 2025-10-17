using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ums_school
{
    public partial class home : Form
    {
        public home()
        {
            InitializeComponent();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            login log = new login();
            log.Show();
            this.Hide();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("هل تريد الخروج من البرنامج", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Information,MessageBoxDefaultButton.Button2);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            // string filePath = "C:\\Users\\MOH_S\\Desktop\\مشروع إدارة مدرسة.pdf";
            // Process.Start(filePath);
            information info = new information();
            info.Show();
            setting set = new setting();
            set.Close();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            setting set = new setting();
            set.Show();
            information info = new information();
            info.Close();
        }
    }
}
