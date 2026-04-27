using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class SartaNisartaSetupViewModel
    {
        public int Demand_NoDemand_Id { get; set; }
        [Display(Name = "शसर्त/निशर्त (नेपाली)")]
        public string Name_Nepali { get; set; }
        [Display(Name = "शसर्त/निशर्त (अङ्ग्रेजि)")]
        public string Name_English { get; set; }
        [Display(Name = "सक्रिय")]
        public bool Status { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> UpdatedBy { get; set; }
        public Nullable<System.DateTime> UpdatedDate { get; set; }
        public Nullable<int> DeletedBy { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }
        public List<SartaNisartaSetupViewModel> SartaNisartaSetupViewModellist { get; set; }
    }
}