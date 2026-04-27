using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class DepartmentUnitSetupViewModel
    {
        public int Unit_ID { get; set; }
        [Display(Name = "शाखा")]
        public int Department_ID { get; set; }
        [Display(Name = "उप शाखा (नेपाली)")]
        public string Unit_Name_Nepali { get; set; }
        [Display(Name = "उप शाखा (अङ्ग्रेजि)")]
        public string Unit_Name_English { get; set; }
        [Display(Name = "उप शाखा सङ्केत")]
        public string Unit_code { get; set; }
        [Display(Name = "सक्रिय")]
        public bool Status { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
        public string DepartmentName { get; set; }
        public List<DepartmentUnitSetupViewModel> DepartmentUnitSetupViewModelList { get; set; }
    }
}