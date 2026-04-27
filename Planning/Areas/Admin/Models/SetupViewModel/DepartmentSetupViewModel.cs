using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class DepartmentSetupViewModel
    {
        public int Department_ID { get; set; }
        [Display(Name= "शाखा (नेपाली)")]
        public string Department_Name_Nepali { get; set; }
        [Display(Name = "शाखा (अङ्ग्रेजि)")]
        public string Department_Name_English { get; set; }
        [Display(Name = "शाखा सङ्केत")]
        public string Department_Code { get; set; }
        //[Display(Name = "स्थिति")]
        [Display(Name = "सक्रिय")]
        public bool Status { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
        public List<DepartmentSetupViewModel> DepartmentSetupViewModelList { get; set; }
    }
}