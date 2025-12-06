using AtlantisInternal.Application.Core.Interfaces.Account;
using AtlantisInternal.Domain.Models.Account;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtlantisInternal.Application.Core.Services.Account
{
    public class AccountService : BaseService, IAccountService
    {
        public AccountService(IServiceProvider serviceProvider, IConfiguration configuration) : base(serviceProvider, configuration)
        {
        }

        public UserLoginMaster AuthenticateUser(string username, string password)
        {
            return _accountRepository.AuthenticateUser(username, password);
        }
    }
}
