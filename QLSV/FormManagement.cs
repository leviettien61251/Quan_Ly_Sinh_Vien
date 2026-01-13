using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QLSV
{
    public partial class FormManagement : Form
    {
        public FormManagement()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormManagementStudent frm = new FormManagementStudent();
            frm.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FormManagementGrade frm = new FormManagementGrade();
            frm.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FormManagementMenu frm = new FormManagementMenu();
            frm.Show();
        }
    }
}
