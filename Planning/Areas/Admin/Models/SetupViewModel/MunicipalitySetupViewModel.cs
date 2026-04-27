using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class MunicipalitySetupViewModel
    {
        public int Municipality_ID { get; set; }
        [Display(Name = "नगरपालिका किसिम")]
        public int Municipality_Type { get; set; }     
        [Display(Name = "नगरपालिका (अङ्ग्रेजि)")]
        public string Municipality_Name_English { get; set; }
        [Display(Name = "नगरपालिका (नेपाली)")]
        [Required]
        public string Municipality_Name_Nepali { get; set; }
        [Display(Name = "प्रदेश")]
        public Nullable<int> State_ID { get; set; }
        [Display(Name = "जिल्ला")]
        public Nullable<int> District_ID { get; set; }
        [Display(Name = "सक्रिय")]
        public bool Status { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> UpdatedBy { get; set; }
        public Nullable<System.DateTime> UpdatedDate { get; set; }
        public Nullable<int> DeletedBy { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }
        public string StateName { get; set; }
        public string DistrictName { get; set; }

        public bool isActive { get; set; }
        public List<MunicipalitySetupViewModel> MunicipalitySetupViewModelList { get; set; }
    }
}