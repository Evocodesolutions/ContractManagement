using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class CompanyViewModel
    {
        public int Company_Id { get; set; }
        public string Company_Name { get; set; }
        public List<CompanyViewModel> CompanyViewModelList { get; set; }
    }
}