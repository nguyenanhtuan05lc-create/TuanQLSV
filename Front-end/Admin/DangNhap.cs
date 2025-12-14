using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TuanQLSV.Back_end.Data;
using TuanQLSV.Front_end.Admin;

namespace TuanQLSV.Admin
{
    public partial class DangNhap : Form
    {
        public DangNhap()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {
           
        }

        private void cmdHuy_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void cmdDangnhap_Click(object sender, EventArgs e)
        {
            string username = this.txtUsername.Text.Trim();
            string password = this.txtPassword.Text.Trim();
            string role = new AuthSerVice().Login(username, password);
            if (role != null)
            {
                MessageBox.Show("Dang nhap thanh cong.\nRole: " + role);
                this.Hide();

                new MainMenu(role, username).Show();

            }
        }
    }
}
