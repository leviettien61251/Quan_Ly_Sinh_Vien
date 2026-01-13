namespace QLSV
{
    partial class FormManagementMenu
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
            label7 = new Label();
            dataGridView1 = new DataGridView();
            groupBox1 = new GroupBox();
            panel1 = new Panel();
            button5 = new Button();
            label2 = new Label();
            label1 = new Label();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 28F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(22, 38);
            label7.Name = "label7";
            label7.Size = new Size(475, 64);
            label7.TabIndex = 9;
            label7.Text = "Quản Lý Danh Mục";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(521, 38);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(495, 594);
            dataGridView1.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.AutoSize = true;
            groupBox1.Controls.Add(panel1);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(dataGridView1);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1028, 644);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            // 
            // panel1
            // 
            panel1.AutoScroll = true;
            panel1.AutoSize = true;
            panel1.Controls.Add(button5);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 27);
            panel1.Name = "panel1";
            panel1.Size = new Size(1022, 614);
            panel1.TabIndex = 10;
            // 
            // button5
            // 
            button5.AutoSize = true;
            button5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button5.Location = new Point(358, 500);
            button5.Name = "button5";
            button5.Size = new Size(302, 43);
            button5.TabIndex = 7;
            button5.Text = "Quay Lại";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(9, 580);
            label2.Name = "label2";
            label2.Size = new Size(528, 25);
            label2.TabIndex = 6;
            label2.Text = "bài tập của nhóm: Lê Việt Tiến, Trần Đức Vinh, Nguyễn Tiền Tỉ Phú";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(125, 9);
            label1.Name = "label1";
            label1.Size = new Size(816, 109);
            label1.TabIndex = 5;
            label1.Text = "Danh Mục Quản Lý";
            // 
            // button4
            // 
            button4.Font = new Font("Segoe UI", 16F);
            button4.Location = new Point(579, 342);
            button4.Name = "button4";
            button4.Size = new Size(302, 123);
            button4.TabIndex = 4;
            button4.Text = "Lớp";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI", 16F);
            button3.Location = new Point(159, 342);
            button3.Name = "button3";
            button3.Size = new Size(302, 123);
            button3.TabIndex = 3;
            button3.Text = "Khoa";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 16F);
            button2.Location = new Point(579, 154);
            button2.Name = "button2";
            button2.Size = new Size(302, 123);
            button2.TabIndex = 2;
            button2.Text = "Ngành";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 16F);
            button1.Location = new Point(159, 154);
            button1.Name = "button1";
            button1.Size = new Size(302, 123);
            button1.TabIndex = 1;
            button1.Text = "Môn Học";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // FormManagementMenu
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1028, 644);
            Controls.Add(groupBox1);
            MaximumSize = new Size(1050, 700);
            MinimumSize = new Size(1050, 700);
            Name = "FormManagementMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormManagementMenu";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label7;
        private DataGridView dataGridView1;
        private GroupBox groupBox1;
        private Panel panel1;
        private Label label2;
        private Label label1;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button button1;
        private Button button5;
    }
}