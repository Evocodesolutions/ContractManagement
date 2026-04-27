using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class DistrictSetupViewModel
    {
        public int District_ID { get; set; }
        [Display(Name = "जिल्ला सङ्केत")]
        public Nullable<int> District_Code { get; set; }
        [Display(Name = "जिल्ला (नेपाली)")]
        [Required]
        public string District_Name_Nepali { get; set; }
        [Display(Name = "जिल्ला (अङ्ग्रेजि)")]
        public string District_Name_English { get; set; }
        [Display(Name = "प्रदेश")]
        public int State_ID { get; set; }
        [Display(Name = "सक्रिय")]
        public bool Status { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> UpdatedBy { get; set; }
        public Nullable<System.DateTime> UpdatedDate { get; set; }
        public Nullable<int> DeletedBy { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }
        [Display(Name = "प्रदेस")]
        public string StateName { get; set; }
        public List<DistrictSetupViewModel> DistrictSetupViewModelList { get; set; }

    }
}