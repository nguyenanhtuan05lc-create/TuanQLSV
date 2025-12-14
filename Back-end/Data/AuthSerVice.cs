using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TuanQLSV.Back_end.URepo;

namespace TuanQLSV.Back_end.Data
{
    public class AuthSerVice
    {
        public string Login(string username, string password)
        {
            UserRepo u = new UserRepo();
            return u.ValidateLogin(username, password);
        }
    }
}
