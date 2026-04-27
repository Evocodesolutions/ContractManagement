using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class OrganizationTypeSetupViewModel
    {
        public int Organiation_Type_Id { get; set; }
        [Display(Name= "संगठन प्रकार (अङ्ग्रेजि)")]
        public string Organiation_Type_Name_English { get; set; }
        [Display(Name = "संगठन प्रकार (नेपाली)")]
        public string Organiation_Type_Name_Nepali { get; set; }
        [Display(Name = "संगठन प्रकार सङ्केत")]
        public string Organization_Type_Code { get; set; }
        [Display(Name="सक्रिय")]
        public bool Status { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
        public List<OrganizationTypeSetupViewModel> OrganizationTypeSetupViewModelList { get; set; }
    }
}