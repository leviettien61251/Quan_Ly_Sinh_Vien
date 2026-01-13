namespace QLSV
{
    partial class FormManagement
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panel1 = new Panel();
            label2 = new Label();
            label1 = new Label();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.AutoScroll = true;
            panel1.AutoSize = true;
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1028, 644);
            panel1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 610);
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
            button4.Text = "Quay Lại";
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
            button3.Text = "Quản Lý Danh Mục";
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
            button2.Text = "Quản Lý Kết Quả";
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
            button1.Text = "Quản Lý Sinh Viên";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // FormManagement
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1028, 644);
            Controls.Add(panel1);
            MaximumSize = new Size(1050, 700);
            MinimumSize = new Size(1050, 700);
            Name = "FormManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormManagement";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private Label label1;
        private Label label2;
    }
}