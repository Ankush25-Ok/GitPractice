using AtlantisInternal.Domain.Interfaces.Account;
using AtlantisInternal.Domain.Interfaces.ContentDetail;
using AtlantisInternal.Domain.Interfaces.Login;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtlantisInternal.Application.Core
{
    public class BaseService
    {
        protected readonly IAccountRepository _accountRepository;
        private readonly IConfiguration _configuration;
        protected readonly ILoginRepository _loginRepository;
        protected readonly IContentDetailRepository _ContentRepository;

        public BaseService(IServiceProvider serviceProvider, IConfiguration configuration)
        {
            _accountRepository = serviceProvider.GetService<IAccountRepository>();
            _loginRepository = serviceProvider.GetService<ILoginRepository>();
            _ContentRepository = serviceProvider.GetService<IContentDetailRepository>();
            _configuration = configuration;
        }
    }
}
