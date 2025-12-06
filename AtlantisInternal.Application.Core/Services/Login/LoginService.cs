using AtlantisInternal.Application.Core.Interfaces.Login;
using AtlantisInternal.Domain.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtlantisInternal.Application.Core.Services.Login
{
    public class LoginService:BaseService, ILoginService
    {
        public LoginService(IServiceProvider serviceProvider, IConfiguration configuration) : base(serviceProvider, configuration)
        {
        }

        public VMUserDetail checkUserExist(string userName, string userPassword, out string Rtxt)
        {
            string Statustxt = "";
            Rtxt = "";
            VMUserDetail vmUserDetail = (VMUserDetail)null;
            UserDetail userDetail1 = (UserDetail)null;
            try
            {
                userDetail1 = new UserDetail();
                UserDetail userDetail2 = this._loginRepository.checkUserExist(userName, userPassword, out Statustxt);
                Rtxt = Statustxt;
                if (userDetail2 != null)
                {
                    vmUserDetail = new VMUserDetail();
                    vmUserDetail.Id = userDetail2.Id;
                    vmUserDetail.UserName = userDetail2.UserName;
                    vmUserDetail.UserType = userDetail2.UserType;
                    vmUserDetail.UserSubType = userDetail2.UserSubType;
                    vmUserDetail.CountryId = userDetail2.CountryId;
                    vmUserDetail.Country = userDetail2.Country;
                    vmUserDetail.CompanyId = userDetail2.CompanyId;
                    vmUserDetail.RegionId = userDetail2.RegionId;
                    vmUserDetail.LoggedInName = userDetail2.LoggedInName;
                }
            }
            catch
            {
            }
            return vmUserDetail;
        }

        public int CheckUserValidWithToken(string email, string strUserToken)
        {
            int num = 102;
            UserDetail userDetail1 = new UserDetail();
            try
            {
                UserDetail userDetail2 = this._loginRepository.CheckUserValidWithToken(email, strUserToken);
                if (userDetail2 != null)
                    num = !userDetail2.IsTokenActive ? 104 : ((DateTime.Now - userDetail2.TokenCreatedDate).TotalMinutes >= 2882.0 ? 107 : 101);
            }
            catch (Exception ex)
            {
            }
            return num;
        }
        public int ResetUserPassword(string email, string password, string strUserToken)
        {
            int num = 102;
            try
            {
                num = this._loginRepository.ResetUserPassword(email, password, 0, strUserToken);
            }
            catch
            {
            }
            return num;
        }
    }
}
