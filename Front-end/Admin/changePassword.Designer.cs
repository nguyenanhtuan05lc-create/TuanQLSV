namespace TuanQLSV.Front_end.Admin
{
    partial class changePassword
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
            txtNhaplaimatkhau = new TextBox();
            txtMatkhaumoi = new TextBox();
            cmdHuy = new Button();
            cmdLuu = new Button();
            label2 = new Label();
            label3 = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // txtNhaplaimatkhau
            // 
            txtNhaplaimatkhau.Location = new Point(167, 165);
            txtNhaplaimatkhau.Name = "txtNhaplaimatkhau";
            txtNhaplaimatkhau.Size = new Size(250, 27);
            txtNhaplaimatkhau.TabIndex = 9;
            // 
            // txtMatkhaumoi
            // 
            txtMatkhaumoi.Location = new Point(167, 119);
            txtMatkhaumoi.Name = "txtMatkhaumoi";
            txtMatkhaumoi.Size = new Size(250, 27);
            txtMatkhaumoi.TabIndex = 10;
            // 
            // cmdHuy
            // 
            cmdHuy.Location = new Point(296, 236);
            cmdHuy.Name = "cmdHuy";
            cmdHuy.Size = new Size(94, 29);
            cmdHuy.TabIndex = 7;
            cmdHuy.Text = "Hủy";
            cmdHuy.UseVisualStyleBackColor = true;
            cmdHuy.Click += cmdHuy_Click;
            // 
            // cmdLuu
            // 
            cmdLuu.Location = new Point(94, 236);
            cmdLuu.Name = "cmdLuu";
            cmdLuu.Size = new Size(94, 29);
            cmdLuu.TabIndex = 8;
            cmdLuu.Text = "Lưu";
            cmdLuu.UseVisualStyleBackColor = true;
            cmdLuu.Click += cmdLuu_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(31, 168);
            label2.Name = "label2";
            label2.Size = new Size(130, 20);
            label2.TabIndex = 6;
            label2.Text = "Nhập lại mật khẩu";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(153, 44);
            label3.Name = "label3";
            label3.Size = new Size(184, 31);
            label3.TabIndex = 4;
            label3.Text = "ĐỔI MẬT KHẨU";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 118);
            label1.Name = "label1";
            label1.Size = new Size(100, 20);
            label1.TabIndex = 5;
            label1.Text = "Mật khẩu mới";
            // 
            // changePassword
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(473, 310);
            Controls.Add(txtNhaplaimatkhau);
            Controls.Add(txtMatkhaumoi);
            Controls.Add(cmdHuy);
            Controls.Add(cmdLuu);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(label1);
            Name = "changePassword";
            Text = "changePassword";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNhaplaimatkhau;
        private TextBox txtMatkhaumoi;
        private Button cmdHuy;
        private Button cmdLuu;
        private Label label2;
        private Label label3;
        private Label label1;
    }
}