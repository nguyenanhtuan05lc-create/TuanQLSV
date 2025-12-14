using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using TuanQLSV.Back_end.Data;
using TuanQLSV.Back_end.URepo;

namespace TuanQLSV.Front_end.Admin
{
    public partial class changePassword : Form
    {
        string username = string.Empty;
        public changePassword(string u)
        {
            InitializeComponent();
            this.username = u;
        }

        private void cmdLuu_Click(object sender, EventArgs e)
        {
            string newpassword = this.txtMatkhaumoi.Text.Trim();
            string confirmpassword = this.txtNhaplaimatkhau.Text.Trim();
            if (string.Equals(newpassword, confirmpassword))
            {
                SqlConnection conn = DBHelper.GetConnection();
                conn.Open();
                string sql = "Update users set passwordhash = @p where username = @u";
                SqlCommand com = new SqlCommand(sql, conn);
                com.Parameters.AddWithValue("u", username);
                com.Parameters.AddWithValue("p", UserRepo.hashPassword(newpassword));
                com.ExecuteNonQuery();
                MessageBox.Show("Đổi mật khẩu thành công.");
                this.Hide();
            }
            else
            {
                MessageBox.Show("Mật khẩu không trùng khớp.");
                return;
            }
        }

        private void cmdHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
