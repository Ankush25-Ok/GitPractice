using AtlantisInternal.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtlantisInternal.Application.Core.Interfaces.Login
{
    public interface ILoginService
    {
        VMUserDetail checkUserExist(string userName, string encryptPassword, out string rststus);
        int CheckUserValidWithToken(string userEmail, string userToken);
        int ResetUserPassword(string userEmail, string encryptPassword, string userToken);
    }
}
