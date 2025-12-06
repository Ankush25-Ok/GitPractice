using AtlantisInternal.Domain.Models.Account;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtlantisInternal.Application.Core.Interfaces.Account
{
    public interface IAccountService
    {
        UserLoginMaster AuthenticateUser(string username, string password);
    }
}
