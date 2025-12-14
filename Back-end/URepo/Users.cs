using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TuanQLSV.Back_end.URepo
{
    internal class Users
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
        public string MaSV { get; set; }
        public bool TrangThai { get; set; }
    }
}
