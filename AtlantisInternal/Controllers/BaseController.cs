using AtlantisInternal.Application.Core.Interfaces.Account;
using AtlantisInternal.Application.Core.Interfaces.ContentDetail;
using AtlantisInternal.Application.Core.Interfaces.Login;
using AtlantisInternal.Application.Core.Services.Login;
using Microsoft.AspNetCore.Mvc;

namespace AtlantisInternal.Controllers
{
    public class BaseController : Controller
    {
        //public IActionResult Index()
        //{
        //    return View();
        //}

        protected readonly IAccountService _accountService;
        private readonly IConfiguration _configuration;
        protected readonly ILoginService _loginService;
        protected readonly IContentDetailService _ContentService;
        public BaseController(IServiceProvider serviceProvider, IConfiguration configuration)
        {
            _accountService = serviceProvider.GetService<IAccountService>();
            _loginService = serviceProvider.GetService<ILoginService>();
            _ContentService = serviceProvider.GetService<IContentDetailService>();
            _configuration = configuration;
        }
    }
}
