using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class EthinicSetupViewModel
    {
        public int Ethnic_ID { get; set; }
         [Display(Name = "जातीय  कोड")]
        public string Etnic_code { get; set; }
         [Display(Name = "जातीय नाम (नेपाली)   ")]
        public string Ethnic_Name_Nepali { get; set; }
        [Display(Name = "जातीय नाम (अंग्रेजी) ")]
        public string Ethnic_Name_English { get; set; }
        [Display(Name = "स्थिति")]
        public bool Status { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> UpdatedBy { get; set; }
        public Nullable<System.DateTime> UpdatedDate { get; set; }
        public Nullable<int> DeletedBy { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }
        public List<EthinicSetupViewModel> EthinicSetupViewModelLIst { get; set; }

    }
}