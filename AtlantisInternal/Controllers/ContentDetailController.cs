using AtlantisInternal.Domain.Models;
using AtlantisInternal.Domain.Models.ContentDetail;
using AtlantisInternal.Infrastructure.loc;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace AtlantisInternal.Controllers
{
    //[CustomAuthenticationFilter]
    public class ContentDetailController : BaseController
    {
        public ContentDetailController(IServiceProvider serviceProvider, IConfiguration configuration) : base(serviceProvider, configuration)
        {

        }
        [HttpGet]
        public IActionResult ContentDetail()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetContentDetail()
        {
            VMUserDetail userMaster = new VMUserDetail();
            //VendorMaster vMUserDetail = new VendorMaster();
            var value = HttpContext.Session.GetString("LoggedUserInfo");
            List<ContectDetails> lst = new List<ContectDetails>();
            userMaster = JsonConvert.DeserializeObject<VMUserDetail>(value);
            if (value != null)
            {
                if (userMaster.Id > 0)
                {
                    int userId = userMaster.Id;
                    int CompanyId = userMaster.CompanyId;
                    lst = _ContentService.lstContentdetails();
                }
            }
            return Json(new { lst = lst });
        }

        [HttpPost]
        public string SaveContentDetails(IFormCollection formcollection)
        {
            string strReturn = "Some error occured.";
            VMUserDetail userMaster = new VMUserDetail();
            var value = HttpContext.Session.GetString("LoggedUserInfo");
            userMaster = JsonConvert.DeserializeObject<VMUserDetail>(value);
            if (formcollection != null)
            {
                ContectDetails obj = new ContectDetails();
                obj.Id = Convert.ToInt32(formcollection["CId"]);
                obj.DownloadType = formcollection["manualpath"];
                int result = (int)StatusMessageCode.StatusCode.Error;
                result = _ContentService.SaveContentDetails(obj, userMaster.UserId);
                if (result == (int)StatusMessageCode.StatusCode.Success)
                    strReturn = "success";
                else
                    strReturn = "Some error occured.";
            }
            return strReturn;
        }

    }
}
