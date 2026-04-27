using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Xml.Linq;

namespace Planning.Areas.Admin.Models.ContractManagementViewModel
{
    public class VariationViewModel
    {
        public int Id { get; set; }
        [Display(Name = "भेरियसन प्रतिसत")]
        public Nullable<int> VariationPercent { get; set; }
        [Display(Name = "भेरियसन रकम")]
        public string Amount { get; set; }
        [Display(Name = "मिति")]
        public string VariationDate { get; set; }
        public Nullable<bool> Status { get; set; }
        [Display(Name = "सम्झौताको नाम")]
        public Nullable<int> ContractId { get; set; }
        public string ContractName { get; set; }
        public List<VariationViewModel> VariationList { get; set; } = new List<VariationViewModel>();
    }
}

