using Microsoft.AspNetCore.Mvc;

namespace AtlantisInternal.Controllers.Account
{
    public class AccountController : BaseController
    {
        public AccountController(IServiceProvider serviceProvider, IConfiguration configuration) : base(serviceProvider, configuration)
        {
        }

        public IActionResult Index()
        {
            return View();
        }

        // [AllowAnonymous]
        [HttpGet]
        // [Route("authenticate")]
        public IActionResult Login()
        {
            string username = "scorpion.7088094251@gmail.com"; string password = "202CB962AC59075B964B07152D234B70";
            if (_accountService.AuthenticateUser(username, password) == null)
            {
                return Unauthorized();
            }
            return View();


        }

        [HttpGet]
        public IActionResult adduser()
        {

            return View();


        }

    }
}
