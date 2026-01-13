using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QLSV
{
    public partial class FormManagementMenu : Form
    {
        public FormManagementMenu()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            FormMenuLop frm = new FormMenuLop();
            frm.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormMenuMon frm = new FormMenuMon();
            frm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FormMenuNganh frm = new FormMenuNganh();
            frm.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FormMenuKhoa frm = new FormMenuKhoa();
            frm.Show();
        }
    }
}
