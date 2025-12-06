using AtlantisInternal.Domain.Models.Account;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtlantisInternal.Domain.Interfaces.Account
{
    public interface IAccountRepository
    {
        UserLoginMaster AuthenticateUser(string username, string password);
    }
}
