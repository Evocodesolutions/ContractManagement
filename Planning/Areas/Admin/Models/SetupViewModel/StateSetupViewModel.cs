using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class StateSetupViewModel
    {
        public int State_ID { get; set; }
        [Display(Name = "प्रदेश सङ्केत")]
        [Required]
        public Nullable<int> State_code { get; set; }
        [Required]
        [Display(Name = "प्रदेश (नेपाली)")]
        public string State_Name_Nepali { get; set; }
        [Display(Name = "प्रदेश (अङ्ग्रेजि)")]
        public string State_Name_English { get; set; }
        [Display(Name = "सक्रिय")]
        public bool Status { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> UpdatedBy { get; set; }
        public Nullable<System.DateTime> UpdatedDate { get; set; }
        public Nullable<int> DeletedBy { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }

        public List<StateSetupViewModel> StateSetupViewModelList { get; set; }
    }
}