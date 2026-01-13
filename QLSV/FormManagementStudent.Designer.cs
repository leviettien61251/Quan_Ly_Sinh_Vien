namespace QLSV
{
    partial class FormManagementStudent
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            groupBox1 = new GroupBox();
            btn_back = new Button();
            btn_delete = new Button();
            btn_change = new Button();
            btn_add = new Button();
            label7 = new Label();
            label6 = new Label();
            textBox6 = new TextBox();
            label5 = new Label();
            textBox5 = new TextBox();
            label4 = new Label();
            textBox4 = new TextBox();
            label3 = new Label();
            textBox3 = new TextBox();
            label2 = new Label();
            textBox2 = new TextBox();
            label1 = new Label();
            textBox1 = new TextBox();
            dataGridView1 = new DataGridView();
            sinhVienDTOBindingSource = new BindingSource(components);
            maSvDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            tenDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            gioiTinhDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            ngaySinhDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            sDTDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            maLopDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)sinhVienDTOBindingSource).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.AutoSize = true;
            groupBox1.Controls.Add(btn_back);
            groupBox1.Controls.Add(btn_delete);
            groupBox1.Controls.Add(btn_change);
            groupBox1.Controls.Add(btn_add);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(textBox6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(textBox5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(textBox4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(textBox3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(dataGridView1);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1028, 644);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            // 
            // btn_back
            // 
            btn_back.AutoSize = true;
            btn_back.Font = new Font("Segoe UI", 15F);
            btn_back.Location = new Point(237, 543);
            btn_back.Name = "btn_back";
            btn_back.Size = new Size(143, 51);
            btn_back.TabIndex = 13;
            btn_back.Text = "Quay Lại";
            btn_back.UseVisualStyleBackColor = true;
            btn_back.Click += btn_back_Click;
            // 
            // btn_delete
            // 
            btn_delete.AutoSize = true;
            btn_delete.Font = new Font("Segoe UI", 15F);
            btn_delete.Location = new Point(44, 543);
            btn_delete.Name = "btn_delete";
            btn_delete.Size = new Size(143, 51);
            btn_delete.TabIndex = 12;
            btn_delete.Text = "Xóa";
            btn_delete.UseVisualStyleBackColor = true;
            // 
            // btn_change
            // 
            btn_change.AutoSize = true;
            btn_change.Font = new Font("Segoe UI", 15F);
            btn_change.Location = new Point(237, 462);
            btn_change.Name = "btn_change";
            btn_change.Size = new Size(143, 51);
            btn_change.TabIndex = 11;
            btn_change.Text = "Sửa";
            btn_change.UseVisualStyleBackColor = true;
            // 
            // btn_add
            // 
            btn_add.AutoSize = true;
            btn_add.Font = new Font("Segoe UI", 15F);
            btn_add.Location = new Point(44, 462);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(143, 51);
            btn_add.TabIndex = 10;
            btn_add.Text = "Thêm";
            btn_add.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 28F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(25, 71);
            label7.Name = "label7";
            label7.Size = new Size(402, 64);
            label7.TabIndex = 9;
            label7.Text = "Hồ Sơ Sinh Viên";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 14F);
            label6.Location = new Point(236, 204);
            label6.Name = "label6";
            label6.Size = new Size(104, 38);
            label6.TabIndex = 8;
            label6.Text = "Mã lớp";
            // 
            // textBox6
            // 
            textBox6.Location = new Point(236, 395);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(200, 31);
            textBox6.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 14F);
            label5.Location = new Point(2, 354);
            label5.Name = "label5";
            label5.Size = new Size(190, 38);
            label5.TabIndex = 4;
            label5.Text = "Số Điện Thoại";
            // 
            // textBox5
            // 
            textBox5.Location = new Point(6, 395);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(200, 31);
            textBox5.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14F);
            label4.Location = new Point(236, 354);
            label4.Name = "label4";
            label4.Size = new Size(144, 38);
            label4.TabIndex = 6;
            label4.Text = "Ngày Sinh";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(236, 320);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(200, 31);
            textBox4.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label3.Location = new Point(236, 279);
            label3.Name = "label3";
            label3.Size = new Size(129, 38);
            label3.TabIndex = 4;
            label3.Text = "Giới Tính";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(6, 320);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(200, 31);
            textBox3.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F);
            label2.Location = new Point(6, 279);
            label2.Name = "label2";
            label2.Size = new Size(185, 38);
            label2.TabIndex = 4;
            label2.Text = "Tên Sinh Viên";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(236, 245);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(200, 31);
            textBox2.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label1.Location = new Point(6, 204);
            label1.Name = "label1";
            label1.Size = new Size(181, 38);
            label1.TabIndex = 2;
            label1.Text = "Mã Sinh Viên";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(6, 245);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(200, 31);
            textBox1.TabIndex = 1;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { maSvDataGridViewTextBoxColumn, tenDataGridViewTextBoxColumn, gioiTinhDataGridViewTextBoxColumn, ngaySinhDataGridViewTextBoxColumn, sDTDataGridViewTextBoxColumn, maLopDataGridViewTextBoxColumn });
            dataGridView1.DataSource = sinhVienDTOBindingSource;
            dataGridView1.Location = new Point(454, 38);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(568, 594);
            dataGridView1.TabIndex = 0;
            // 
            // sinhVienDTOBindingSource
            // 
            sinhVienDTOBindingSource.DataSource = typeof(DTO.SinhVien_DTO);
            // 
            // maSvDataGridViewTextBoxColumn
            // 
            maSvDataGridViewTextBoxColumn.DataPropertyName = "MaSv";
            maSvDataGridViewTextBoxColumn.HeaderText = "MaSv";
            maSvDataGridViewTextBoxColumn.MinimumWidth = 8;
            maSvDataGridViewTextBoxColumn.Name = "maSvDataGridViewTextBoxColumn";
            maSvDataGridViewTextBoxColumn.Width = 70;
            // 
            // tenDataGridViewTextBoxColumn
            // 
            tenDataGridViewTextBoxColumn.DataPropertyName = "Ten";
            tenDataGridViewTextBoxColumn.HeaderText = "Ten";
            tenDataGridViewTextBoxColumn.MinimumWidth = 8;
            tenDataGridViewTextBoxColumn.Name = "tenDataGridViewTextBoxColumn";
            tenDataGridViewTextBoxColumn.Width = 150;
            // 
            // gioiTinhDataGridViewTextBoxColumn
            // 
            gioiTinhDataGridViewTextBoxColumn.DataPropertyName = "GioiTinh";
            gioiTinhDataGridViewTextBoxColumn.HeaderText = "GioiTinh";
            gioiTinhDataGridViewTextBoxColumn.MinimumWidth = 8;
            gioiTinhDataGridViewTextBoxColumn.Name = "gioiTinhDataGridViewTextBoxColumn";
            gioiTinhDataGridViewTextBoxColumn.Width = 150;
            // 
            // ngaySinhDataGridViewTextBoxColumn
            // 
            ngaySinhDataGridViewTextBoxColumn.DataPropertyName = "NgaySinh";
            ngaySinhDataGridViewTextBoxColumn.HeaderText = "NgaySinh";
            ngaySinhDataGridViewTextBoxColumn.MinimumWidth = 8;
            ngaySinhDataGridViewTextBoxColumn.Name = "ngaySinhDataGridViewTextBoxColumn";
            ngaySinhDataGridViewTextBoxColumn.Width = 150;
            // 
            // sDTDataGridViewTextBoxColumn
            // 
            sDTDataGridViewTextBoxColumn.DataPropertyName = "SDT";
            sDTDataGridViewTextBoxColumn.HeaderText = "SDT";
            sDTDataGridViewTextBoxColumn.MinimumWidth = 8;
            sDTDataGridViewTextBoxColumn.Name = "sDTDataGridViewTextBoxColumn";
            sDTDataGridViewTextBoxColumn.Width = 150;
            // 
            // maLopDataGridViewTextBoxColumn
            // 
            maLopDataGridViewTextBoxColumn.DataPropertyName = "MaLop";
            maLopDataGridViewTextBoxColumn.HeaderText = "MaLop";
            maLopDataGridViewTextBoxColumn.MinimumWidth = 8;
            maLopDataGridViewTextBoxColumn.Name = "maLopDataGridViewTextBoxColumn";
            maLopDataGridViewTextBoxColumn.Width = 150;
            // 
            // FormManagementStudent
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1028, 644);
            Controls.Add(groupBox1);
            MaximumSize = new Size(1050, 700);
            MinimumSize = new Size(1050, 700);
            Name = "FormManagementStudent";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormManagementStudent";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)sinhVienDTOBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private TextBox textBox1;
        private DataGridView dataGridView1;
        private Label label3;
        private TextBox textBox3;
        private Label label2;
        private TextBox textBox2;
        private Label label7;
        private Label label6;
        private Label label5;
        private TextBox textBox5;
        private Label label4;
        private TextBox textBox4;
        private Button btn_back;
        private Button btn_delete;
        private Button btn_change;
        private Button btn_add;
        private TextBox textBox6;
        private DataGridViewTextBoxColumn maSvDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn tenDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn gioiTinhDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn ngaySinhDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn sDTDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn maLopDataGridViewTextBoxColumn;
        private BindingSource sinhVienDTOBindingSource;
    }
}