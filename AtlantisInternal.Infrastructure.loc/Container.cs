using AtlantisInternal.Application.Core.Interfaces.Account;
using AtlantisInternal.Application.Core.Interfaces.ContentDetail;
using AtlantisInternal.Application.Core.Interfaces.Login;
using AtlantisInternal.Application.Core.Services.Account;
using AtlantisInternal.Application.Core.Services.ContentDetail;
using AtlantisInternal.Application.Core.Services.Login;
using AtlantisInternal.Domain.Interfaces.Account;
using AtlantisInternal.Domain.Interfaces.ContentDetail;
using AtlantisInternal.Domain.Interfaces.Login;
using AtlantisInternal.Infrastructure.Data.Repositories.Account;
using AtlantisInternal.Infrastructure.Data.Repositories.ContectDetail;
using AtlantisInternal.Infrastructure.Data.Repositories.Login;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtlantisInternal.Infrastructure.loc
{
    public class Container
    {
        public static void RegisterServices(IServiceCollection services)
        {
            //servicess
            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<ILoginService, LoginService>();
            services.AddScoped<IContentDetailService, ContentDetailService>();




            //repositories
            services.AddScoped<IAccountRepository, AccountRepository>();
            services.AddScoped<ILoginRepository, LoginRepository>();
            services.AddScoped<IContentDetailRepository, ContentDetailRepository>();

        }
    }
}
