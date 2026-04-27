using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.ContractManagementViewModel
{
    public class MeetingViewModel
    {
        public int Meeting_Id { get; set; }
        public int? ContractId { get; set; }
        public int? FiscalYearId { get; set; }
        public string Date { get; set; }
        public string Title { get; set; }
        public string Discription { get; set; }
        public string FilePath { get; set; }
        public bool? IsActive { get; set; }
        public List <MeetingViewModel> MeetingList { get; set; }
    }
}