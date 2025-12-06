using AtlantisInternal.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtlantisInternal.Domain.Interfaces.Login
{
    public interface ILoginRepository
    {
        UserDetail checkUserExist(string userName, string userPassword, out string statustxt);
        UserDetail CheckUserValidWithToken(string email, string strUserToken);
        int ResetUserPassword(string email, string password, int v, string strUserToken);
    }
}
