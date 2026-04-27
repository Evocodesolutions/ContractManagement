using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class TargetGroupSetupViewModel
    {
        public int Target_Group_ID { get; set; }
        [Display(Name = "ग्रुप कोड")]
        public string Target_Group_code { get; set; }
        [Display(Name = "लक्षित बर्ग(नेपाली)")]
        public string Target_Group_Name_Nepali { get; set; }
        [Display(Name = "लक्षित बर्ग(अङ्ग्रेजि)")]
        public string Target_Group_Name_English { get; set; }
        [Display(Name = "स्थिति")]
        public Nullable<bool> Status { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> UpdatedBy { get; set; }
        public Nullable<System.DateTime> UpdatedDate { get; set; }
        public Nullable<int> DeletedBy { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }
        public List<TargetGroupSetupViewModel> TargetGroupSetupViewModelList { get; set; }

    }
}