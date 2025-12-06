using AtlantisInternal.Domain.Models.ContentDetail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtlantisInternal.Application.Core.Interfaces.ContentDetail
{
    public interface IContentDetailService
    {
        public List<ContectDetails> lstContentdetails();
        public int SaveContentDetails(ContectDetails obj,int UserId);
    }
}
