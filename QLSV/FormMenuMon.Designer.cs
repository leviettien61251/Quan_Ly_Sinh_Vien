namespace QLSV
{
    partial class FormMenuMon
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
            btn_back = new Button();
            btn_delete = new Button();
            btn_change = new Button();
            btn_add = new Button();
            label7 = new Label();
            label6 = new Label();
            textBox2 = new TextBox();
            label1 = new Label();
            textBox1 = new TextBox();
            dataGridView1 = new DataGridView();
            groupBox1 = new GroupBox();
            monHocDTOBindingSource = new BindingSource(components);
            maMonHocDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            tenMonHocDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)monHocDTOBindingSource).BeginInit();
            SuspendLayout();
            // 
            // btn_back
            // 
            btn_back.AutoSize = true;
            btn_back.Font = new Font("Segoe UI", 15F);
            btn_back.Location = new Point(266, 390);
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
            btn_delete.Location = new Point(31, 390);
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
            btn_change.Location = new Point(266, 315);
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
            btn_add.Location = new Point(31, 315);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(143, 51);
            btn_add.TabIndex = 10;
            btn_add.Text = "Thêm";
            btn_add.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 28F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label7.Location = new Point(83, 67);
            label7.Name = "label7";
            label7.Size = new Size(278, 64);
            label7.TabIndex = 9;
            label7.Text = "Menu Môn";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 14F);
            label6.Location = new Point(236, 204);
            label6.Name = "label6";
            label6.Size = new Size(125, 38);
            label6.TabIndex = 8;
            label6.Text = "Tên Môn";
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
            label1.Size = new Size(121, 38);
            label1.TabIndex = 2;
            label1.Text = "Mã Môn";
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
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { maMonHocDataGridViewTextBoxColumn, tenMonHocDataGridViewTextBoxColumn });
            dataGridView1.DataSource = monHocDTOBindingSource;
            dataGridView1.Location = new Point(448, 38);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(568, 594);
            dataGridView1.TabIndex = 0;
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
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(dataGridView1);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1028, 644);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            // 
            // monHocDTOBindingSource
            // 
            monHocDTOBindingSource.DataSource = typeof(DTO.MonHoc_DTO);
            // 
            // maMonHocDataGridViewTextBoxColumn
            // 
            maMonHocDataGridViewTextBoxColumn.DataPropertyName = "MaMonHoc";
            maMonHocDataGridViewTextBoxColumn.HeaderText = "MaMonHoc";
            maMonHocDataGridViewTextBoxColumn.MinimumWidth = 8;
            maMonHocDataGridViewTextBoxColumn.Name = "maMonHocDataGridViewTextBoxColumn";
            maMonHocDataGridViewTextBoxColumn.Width = 150;
            // 
            // tenMonHocDataGridViewTextBoxColumn
            // 
            tenMonHocDataGridViewTextBoxColumn.DataPropertyName = "TenMonHoc";
            tenMonHocDataGridViewTextBoxColumn.HeaderText = "TenMonHoc";
            tenMonHocDataGridViewTextBoxColumn.MinimumWidth = 8;
            tenMonHocDataGridViewTextBoxColumn.Name = "tenMonHocDataGridViewTextBoxColumn";
            tenMonHocDataGridViewTextBoxColumn.Width = 150;
            // 
            // FormMenuMon
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1028, 644);
            Controls.Add(groupBox1);
            MaximumSize = new Size(1050, 700);
            MinimumSize = new Size(1050, 700);
            Name = "FormMenuMon";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormMenuLop";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)monHocDTOBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_back;
        private Button btn_delete;
        private Button btn_change;
        private Button btn_add;
        private Label label7;
        private Label label6;
        private TextBox textBox2;
        private Label label1;
        private TextBox textBox1;
        private DataGridView dataGridView1;
        private GroupBox groupBox1;
        private DataGridViewTextBoxColumn maMonHocDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn tenMonHocDataGridViewTextBoxColumn;
        private BindingSource monHocDTOBindingSource;
    }
}