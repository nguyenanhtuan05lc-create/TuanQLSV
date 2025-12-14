

namespace TuanQLSV.Admin
{
    partial class DangNhap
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
            cmdHuy = new Button();
            cmdDangnhap = new Button();
            txtPassword = new TextBox();
            txtUsername = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // cmdHuy
            // 
            cmdHuy.Location = new Point(294, 271);
            cmdHuy.Name = "cmdHuy";
            cmdHuy.Size = new Size(94, 29);
            cmdHuy.TabIndex = 20;
            cmdHuy.Text = "Hủy";
            cmdHuy.UseVisualStyleBackColor = true;
            cmdHuy.Click += cmdHuy_Click;
            // 
            // cmdDangnhap
            // 
            cmdDangnhap.Location = new Point(107, 271);
            cmdDangnhap.Name = "cmdDangnhap";
            cmdDangnhap.Size = new Size(94, 29);
            cmdDangnhap.TabIndex = 19;
            cmdDangnhap.Text = "Đăng nhập";
            cmdDangnhap.UseVisualStyleBackColor = true;
            cmdDangnhap.Click += cmdDangnhap_Click;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(164, 172);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(192, 30);
            txtPassword.TabIndex = 18;
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsername.Location = new Point(165, 132);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(192, 30);
            txtUsername.TabIndex = 17;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(52, 136);
            label3.Name = "label3";
            label3.Size = new Size(103, 23);
            label3.TabIndex = 16;
            label3.Text = "Tên truy cập";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(52, 176);
            label2.Name = "label2";
            label2.Size = new Size(82, 23);
            label2.TabIndex = 15;
            label2.Text = "Mật khẩu";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(191, 40);
            label1.Name = "label1";
            label1.Size = new Size(153, 31);
            label1.TabIndex = 14;
            label1.Text = "ĐĂNG NHẬP";
            // 
            // DangNhap
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(466, 333);
            Controls.Add(cmdHuy);
            Controls.Add(cmdDangnhap);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "DangNhap";
            Text = "Login";
            Load += Login_Load;
            ResumeLayout(false);
            PerformLayout();
        }



        #endregion

        private Button cmdHuy;
        private Button cmdDangnhap;
        private TextBox txtPassword;
        private TextBox txtUsername;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}