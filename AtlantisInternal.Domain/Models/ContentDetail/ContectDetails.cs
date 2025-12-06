using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtlantisInternal.Domain.Models.ContentDetail
{
    public class ContectDetails
    {
        public int Id { get; set; }
        public string ContentName { get; set; }
        public string ContentIcon { get; set; }
        public string ContentURL { get; set; }
        public string ContentDescription { get; set; }
        public bool STATUS { get; set; }
        public DateTime DownloadedDate { get; set; }
        public string Version { get; set; }
        public string ManualPath { get; set; }
        public string DownloadType { get; set; }
        public string limitedContentDescription { get; set; }

    }
}
