using Microsoft.AspNetCore.Mvc;
using AtlantisInternal.Domain;
using AtlantisInternal.Domain.Models;
using Newtonsoft.Json;
using AtlantisInternal.Application.Core.Interfaces.Login;
using Microsoft.AspNetCore.Http.Extensions;
using AtlantisInternal.Infrastructure.loc;

namespace AtlantisInternal.Controllers
{
    public class LoginController : BaseController
    {
        public LoginController(IServiceProvider serviceProvider, IConfiguration configuration) : base(serviceProvider, configuration)
        {
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Login()
        {
            HttpContext.Session.Clear();
            string strUserToken = Security.GetOneWayEncryptMD5("PASSWORD");
            VMUserDetail vMUserDetail = new VMUserDetail();
            var value = HttpContext.Session.GetString("LoggedUserInfo");
            if (value == null)
            {
                return View(vMUserDetail);
            }
            return View(vMUserDetail);
        }

        [HttpPost]
        public ActionResult Login(VMUserDetail vMUserDetail)
        {
            try
            {
                string Rststus = "";
                if (vMUserDetail != null)
                {
                    string encryptPassword = string.Empty;
                    if (!string.IsNullOrEmpty(vMUserDetail.Password))
                    {
                        //encryptPassword = Security.GetEncryptString(userDetail.Password.Trim());
                        encryptPassword = Security.GetOneWayEncryptMD5(vMUserDetail.Password.Trim());
                    }

                    if (!string.IsNullOrEmpty(vMUserDetail.UserName) && !string.IsNullOrEmpty(encryptPassword))
                    {
                        vMUserDetail = _loginService.checkUserExist(vMUserDetail.UserName, encryptPassword, out Rststus);
                        if (vMUserDetail != null)
                        {
                            //HttpContext.Session["LoggedUserInfo"] = vMUserDetail;
                            HttpContext.Session.SetString("LoggedUserInfo", JsonConvert.SerializeObject(vMUserDetail));
                            // return RedirectToAction("Home", "Account");

                            int Id = vMUserDetail.Id;
                            string _userDetail = Security.GetEncryptString(vMUserDetail.UserName.Trim() + "|" + encryptPassword.Trim());
                            // string pass = vMUserDetail.Password;
                            //return RedirectToAction("ContentDetail", "ContentDetail", new { param = _userDetail });
                            return RedirectToAction("ContentDetail", "ContentDetail");
                            // return RedirectToAction("home", "Account");

                            //ViewBag.ReturnMessage = "success";
                            //ModelState.Clear();
                        }
                        else
                            ViewBag.ReturnMessage = Rststus; // "Some error occured.please contact to admin.";
                    }
                    else
                    {
                        ViewBag.ReturnMessage = "You enter wrong Username or email";
                    }
                }
                else
                {
                    ViewBag.ReturnMessage = "1";
                }
            }
            catch (Exception)
            {


            }
            return View();
        }

        [HttpGet]
        public ActionResult Logout()
        {
            HttpContext.Session.Clear();
            return View("Login");
        }

        [HttpGet]
        public ActionResult ResetPassword(string token)
        {
            TempData["ResetUrl"] = string.Empty;
            string currentUrl = HttpContext.Request.GetDisplayUrl();
            TempData["ResetUrl"] = currentUrl;
            UserDetail userDetail = new UserDetail();
            if (!string.IsNullOrEmpty(token))
                userDetail.UserToken = token;

            if (Convert.ToString(TempData["ResetPageLoad"]) == "2")
            { }
            else
                TempData["ResetReturnMessage"] = string.Empty;

            #region un-used coode
            //ViewBag.ReturnMessage = string.Empty;
            //try
            //{
            //    string userName = string.Empty;
            //    string userEmail = string.Empty;
            //    if (!string.IsNullOrEmpty(token))
            //    {
            //        string strUserToken = Security.GetDecryptString(token);
            //        if (!string.IsNullOrEmpty(strUserToken))
            //        {
            //            string[] arrToken = strUserToken.Split(new string[] { "|@|" }, StringSplitOptions.None);
            //            if (arrToken.Length > 2)
            //            {
            //                userName = arrToken[0].Replace("+", " ");
            //                userEmail = arrToken[1];

            //                if (!string.IsNullOrEmpty(userEmail))
            //                {
            //                    //userDetail.UserName = companyEmail;
            //                    userDetail.UserToken = token;

            //                    int result = service.CheckUserValidWithToken(userEmail, token);
            //                    if (result == (int)StatusMessageCode.StatusCode.Success)
            //                        return View("Login");
            //                    else if (result == (int)StatusMessageCode.StatusCode.Expired)
            //                    {
            //                        //ViewBag.ReturnMessage = "Your Token expired.please contact to admin.";
            //                        TempData["ResetReturnMessage"] = "Your Token expired.please contact to admin.";
            //                        return Redirect(currentUrl);
            //                    }
            //                    else if (result == (int)StatusMessageCode.StatusCode.NotExist)
            //                    {
            //                        TempData["ResetReturnMessage"] = "Your Token not exist.please contact to admin.";
            //                        return Redirect(currentUrl);
            //                    }
            //                    else
            //                    {
            //                        TempData["ResetReturnMessage"] = "Some error occured.please contact to admin.";
            //                        return Redirect(currentUrl);
            //                    }

            //                }

            //            }
            //        }
            //    }
            //}
            //catch (Exception)
            //{

            //}
            #endregion
            return View(userDetail);
        }

        public ActionResult ResetPassword(UserDetail userDetail)
        {
            TempData["ResetReturnMessage"] = string.Empty;
            string currentUrl = Convert.ToString(TempData["ResetUrl"]);
            try
            {
                string userName = string.Empty;
                string userEmail = string.Empty;
                if (ModelState.IsValid)
                {
                    if (!string.IsNullOrEmpty(userDetail.UserToken))
                    {
                        //string strUserToken = Security.GetDecryptString(userDetail.UserToken);


                        //string[] arrToken = strUserToken.Split(new string[] { "|@|" }, StringSplitOptions.None);
                        string strToken = Security.GetOneWayEncryptMD5(userDetail.UserName.Trim().ToUpper());

                        #region check token valid  
                        // string[] arrToken = strUserToken.Split(new string[] { "|@|" }, StringSplitOptions.None);
                        // 1C95A7354D55742477055A670357889F
                        if (strToken == userDetail.UserToken)
                        {
                            //userName = arrToken[0].Replace("+", " ");
                            userEmail = userDetail.UserName.Trim();
                            if (!string.IsNullOrEmpty(userEmail))
                            {
                                //userDetail.UserToken = userDetail.UserToken;

                                int result = _loginService.CheckUserValidWithToken(userEmail, userDetail.UserToken);
                                if (result == (int)StatusMessageCode.StatusCode.Success)
                                {
                                    #region Reset password                                       
                                    string encryptPassword = string.Empty;
                                    if (!string.IsNullOrEmpty(userDetail.Password))
                                    {
                                        encryptPassword = Security.GetOneWayEncryptMD5(userDetail.Password.Trim());
                                    }

                                    if (userDetail.UserName == userEmail)
                                    {
                                        if (!string.IsNullOrEmpty(userEmail) && !string.IsNullOrEmpty(encryptPassword))
                                        {
                                            result = _loginService.ResetUserPassword(userEmail, encryptPassword, userDetail.UserToken);
                                            if (result == -1)
                                            {
                                                //return View("Login");
                                                return RedirectToAction("Login", "Login");
                                            }
                                            else
                                            {
                                                TempData["ResetReturnMessage"] = "Some error occured.please contact to admin.";
                                                TempData["ResetPageLoad"] = "2";
                                            }
                                        }
                                    }
                                    else
                                    {
                                        TempData["ResetReturnMessage"] = "You enter wrong Username or email";
                                        TempData["ResetPageLoad"] = "2";
                                    }

                                    #endregion
                                }
                                else if (result == (int)StatusMessageCode.StatusCode.Expired)
                                {
                                    TempData["ResetReturnMessage"] = "Your Token expired.please contact to admin.";
                                    TempData["ResetPageLoad"] = "2";
                                    return Redirect(currentUrl);
                                }
                                else if (result == (int)StatusMessageCode.StatusCode.NotExist)
                                {
                                    TempData["ResetReturnMessage"] = "Your Token not exist.please contact to admin.";
                                    TempData["ResetPageLoad"] = "2";
                                    return Redirect(currentUrl);
                                }
                                else
                                {
                                    TempData["ResetReturnMessage"] = "Some error occured.please contact to admin.";
                                    TempData["ResetPageLoad"] = "2";
                                    return Redirect(currentUrl);
                                }

                            }
                        }
                        else
                        {
                            TempData["ResetReturnMessage"] = "You enter wrong Username or email";
                            TempData["ResetPageLoad"] = "2";
                            return Redirect(currentUrl);
                        }

                        #endregion

                    }
                    else
                    {
                        TempData["ResetReturnMessage"] = "Your token not valid.";
                        return Redirect(currentUrl);
                    }
                }
                else
                {
                    // ViewBag.ReturnMessage = "1";
                }
            }
            catch (Exception)
            {

            }
            return Redirect(currentUrl);
            //return View(userDetail);
            //  return RedirectToAction("ResetPassword?token=" + userDetail.UserToken);
        }

        [HttpPost]
        public ActionResult ResetPassword_old(UserDetail userDetail)
        {
            TempData["ResetReturnMessage"] = string.Empty;
            string currentUrl = Convert.ToString(TempData["ResetUrl"]);
            try
            {
                string userName = string.Empty;
                string userEmail = string.Empty;
                if (ModelState.IsValid)
                {
                    if (!string.IsNullOrEmpty(userDetail.UserToken))
                    {
                        string strUserToken = Security.GetDecryptString(userDetail.UserToken);

                        if (!string.IsNullOrEmpty(strUserToken))
                        {
                            string[] arrToken = strUserToken.Split(new string[] { "|@|" }, StringSplitOptions.None);

                            #region check token valid  
                            // string[] arrToken = strUserToken.Split(new string[] { "|@|" }, StringSplitOptions.None);
                            if (arrToken.Length > 2)
                            {
                                userName = arrToken[0].Replace("+", " ");
                                userEmail = arrToken[1];

                                if (!string.IsNullOrEmpty(userEmail))
                                {
                                    userDetail.UserToken = userDetail.UserToken;

                                    int result = _loginService.CheckUserValidWithToken(userEmail, userDetail.UserToken);
                                    if (result == (int)StatusMessageCode.StatusCode.Success)
                                    {
                                        #region Reset password
                                        if (arrToken.Length > 1)
                                        {
                                            //companyName = arrToken[0].Replace("+", " ");
                                            userEmail = arrToken[1];
                                            string encryptPassword = string.Empty;
                                            if (!string.IsNullOrEmpty(userDetail.Password))
                                            {
                                                encryptPassword = Security.GetOneWayEncryptMD5(userDetail.Password.Trim());
                                            }

                                            if (userDetail.UserName == userEmail)
                                            {
                                                if (!string.IsNullOrEmpty(userEmail) && !string.IsNullOrEmpty(encryptPassword))
                                                {
                                                    result = this._loginService.ResetUserPassword(userEmail, encryptPassword, userDetail.UserToken);
                                                    if (result == -1)
                                                    {
                                                        //return View("Login");
                                                        return RedirectToAction("Login", "Login");
                                                    }
                                                    else
                                                    {
                                                        TempData["ResetReturnMessage"] = "Some error occured.please contact to admin.";
                                                        TempData["ResetPageLoad"] = "2";
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                TempData["ResetReturnMessage"] = "You enter wrong Username or email";
                                                TempData["ResetPageLoad"] = "2";
                                            }

                                        }
                                        #endregion
                                    }
                                    else if (result == (int)StatusMessageCode.StatusCode.Expired)
                                    {
                                        TempData["ResetReturnMessage"] = "Your Token expired.please contact to admin.";
                                        TempData["ResetPageLoad"] = "2";
                                        return Redirect(currentUrl);
                                    }
                                    else if (result == (int)StatusMessageCode.StatusCode.NotExist)
                                    {
                                        TempData["ResetReturnMessage"] = "Your Token not exist.please contact to admin.";
                                        TempData["ResetPageLoad"] = "2";
                                        return Redirect(currentUrl);
                                    }
                                    else
                                    {
                                        TempData["ResetReturnMessage"] = "Some error occured.please contact to admin.";
                                        TempData["ResetPageLoad"] = "2";
                                        return Redirect(currentUrl);
                                    }

                                }

                            }

                            #endregion


                        }
                    }
                    else
                    {
                        TempData["ResetReturnMessage"] = "Your token not valid.";
                        return Redirect(currentUrl);
                    }
                }
                else
                {
                    // ViewBag.ReturnMessage = "1";
                }
            }
            catch (Exception)
            {

            }
            return Redirect(currentUrl);
            //return View(userDetail);
            //  return RedirectToAction("ResetPassword?token=" + userDetail.UserToken);
        }

        [HttpGet]
        public ActionResult ChangePassword(UserDetail userDetail)
        {
            return View();
        }

        //[HttpPost]
        //public string SendChangePasswordCode(string email)
        //{
        //    string returnMessage = "Some error occured";
        //    try
        //    {
        //        if (!string.IsNullOrEmpty(email))
        //        {
        //            string userToken = string.Empty;
        //            userToken = Security.GetOneWayEncryptMD5(email.Trim().ToUpper());
        //            returnMessage = _loginService.ChangePasswordCode(email, userToken);
        //            if (returnMessage == "success")
        //            {
        //                bool mailSend = _IEmailService.SendMailForChangePassword(email, userToken);
        //                if (mailSend)
        //                    returnMessage = "success";
        //                else
        //                    returnMessage = "Mail not send some technical issue.";
        //            }
        //        }
        //        else
        //        {
        //            ViewBag.ReturnMessage = "Email is required.";
        //        }
        //    }
        //    catch (Exception)
        //    {

        //    }
        //    return returnMessage;
        //}

        public IActionResult testingpage()
        {
            return View();
        }
    }
}
