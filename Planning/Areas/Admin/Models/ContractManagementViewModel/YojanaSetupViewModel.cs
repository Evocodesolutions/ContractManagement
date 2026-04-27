using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Xml.Linq;

namespace Planning.Areas.Admin.Models.ContractManagementViewModel
{
    public class YojanaSetupViewModel
    {
        public int Yojana_Id { get; set; }
        [Display(Name = "योजनाको नाम")]
        [Required]
        public string YojanaNameNepali { get; set; }
        [Display(Name = "योजनाको नाम अंग्रेजीमा")]
        public string YojanaNameEnglish { get; set; }
        [Display(Name = "लागत अनुमान")]
        public Nullable<decimal> EstimatedAmt { get; set; }
        [Display(Name = "योजना को कोड")]
        public string YojanaCode { get; set; }
        [Display(Name = "सक्रिय")]
        public Nullable<bool> IsActive { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        [Display(Name = "ठेगाना")]
        public string Address { get; set; }
        public List<YojanaSetupViewModel> YojanaList { get; set; } = new List<YojanaSetupViewModel>();
        public List<YojanaShrotViewModel> ShrotList { get; set; } = new List<YojanaShrotViewModel>();
    }
    public class YojanaShrotViewModel
    {
        public int Id { get; set; }
        [Required]
        public int YojanaId { get; set; }
        [Required]
        [Display(Name = "बजेट व्यहोर्ने श्रोतको नाम")]
        public string Name { get; set; }
        [Required]
        [Display(Name = "बजेट रकम")]
        public decimal Amount { get; set; }
    }

}

