using AtlantisInternal.Domain.Models.ContentDetail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtlantisInternal.Domain.Interfaces.ContentDetail
{
    public interface IContentDetailRepository
    {
        public List<ContectDetails> lstContentdetails();
        public int SaveContentDetails(ContectDetails obj,int UserId);

    }
}
