using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class MunicipalityTypeSetupViewModel
    {
        public int MunicipalityType_ID { get; set; }
        [Display(Name = "नगरपालिका किसिम (नेपाली)")]
        [Required]
        public string MunicipalityType_Name_Nepali { get; set; }
        [Display(Name = "नगरपालिका किसिम (अङ्ग्रेजि)")]
        public string MunicipalityType_Name_English { get; set; }
        [Display(Name = "सक्रिय")]
        public bool Status { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> UpdatedBy { get; set; }
        public Nullable<System.DateTime> UpdatedDate { get; set; }
        public Nullable<int> DeletedBy { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }
        public List<MunicipalityTypeSetupViewModel> MunicipalityTypeSetupViewModelList { get; set; }
    }
}