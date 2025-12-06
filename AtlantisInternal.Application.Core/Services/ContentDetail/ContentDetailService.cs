using AtlantisInternal.Application.Core.Interfaces.ContentDetail;
using AtlantisInternal.Domain.Models.ContentDetail;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtlantisInternal.Application.Core.Services.ContentDetail
{
    public class ContentDetailService : BaseService, IContentDetailService
    {
        public ContentDetailService(IServiceProvider serviceProvider, IConfiguration configuration) : base(serviceProvider, configuration)
        {
        }

        public List<ContectDetails> lstContentdetails()
        {
            List<ContectDetails> details = new List<ContectDetails>();
            try
            {
                details = _ContentRepository.lstContentdetails();
            }
            catch (Exception ex)
            {

            }
            return details;
        }

        public int SaveContentDetails(ContectDetails obj,int UserId)
        {
            int num = 102;
            try
            {
                num = _ContentRepository.SaveContentDetails(obj,UserId);
            }
            catch (Exception ex)
            {

            }
            return num;
        }

    }
}
