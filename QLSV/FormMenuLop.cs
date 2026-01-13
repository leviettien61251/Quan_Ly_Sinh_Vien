using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DTO;
using BUS;

namespace QLSV
{
    public partial class FormMenuLop : Form
    {
        Lop_BUS bus_class = new Lop_BUS();

        public FormMenuLop()
        {
            InitializeComponent();
        }

        void LoadGrid()
        {
            dataGridView1.DataSource = bus_class.Load();
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void FormMenuLop_Load(object sender, EventArgs e)
        {
            LoadGrid();
        }


        private void btn_back_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.Rows.Count > 0)
            {

                textBox1.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                textBox4.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
                textBox2.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
                textBox3.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            }
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            Lop_DTO malop = new Lop_DTO()
            {
                MaLop = textBox1.Text,
                MaNganh = textBox4.Text,
                TenLop = textBox2.Text,
                LienHe = textBox3.Text,

            };
            bus_class.Insert(malop);
            LoadGrid();

        }

        private void btn_change_Click(object sender, EventArgs e)
        {

        }

        private void btn_delete_Click(object sender, EventArgs e)
        {

        }
    }
}
