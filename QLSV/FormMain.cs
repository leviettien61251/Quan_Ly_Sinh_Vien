using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QLSV
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            // Kiểm tra nếu FormManagement đã tồn tại trong panel
            var existing = panel1.Controls.OfType<FormManagement>().FirstOrDefault();
            if (existing != null)
            {
                existing.BringToFront(); // Đưa form đã có lên trên
                return;
            }

            // Khởi tạo form con
            FormManagement frm = new FormManagement
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };

            // Thêm vào panel và hiển thị ngay
            panel1.Controls.Add(frm);
            frm.Show();
            frm.BringToFront(); // Đảm bảo form hiển thị ngay lập tức
        }


        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FormSearchandSort frm = new FormSearchandSort();
            
            frm.Show();
        }
    }
}
