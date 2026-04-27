using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class SubWorkAreaSetupViewModel
    {
        public int Sub_Work_Area_SetupId { get; set; }
        [Display(Name = "कार्यक्षेत्र")]
        public int? Work_Area_Id { get; set; }
        [Display(Name = "उप कार्यक्षेत्रको नाम (नेपाली)")]
        public string Sub_Work_Area_Name_Nepali { get; set; }
        [Display(Name = "उप कार्यक्षेत्रको नाम (अङ्ग्रेजि)")]
        public string Sub_Work_Area_Name_English { get; set; }
        [Display(Name = "सक्रिय")]
        public bool Status { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> UpdatedBy { get; set; }
        public Nullable<System.DateTime> UpdatedDate { get; set; }
        public Nullable<int> DeletedBy { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }
        public string WorkArea { get; set; }

        public List<SubWorkAreaSetupViewModel> SubWorkAreaSetupViewModelList { get; set; }
    }
}