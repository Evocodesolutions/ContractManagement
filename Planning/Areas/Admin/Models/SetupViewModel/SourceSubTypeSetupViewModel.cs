using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class SourceSubTypeSetupViewModel
    {
        public int Source_Sub_Type_Id { get; set; }
        [Display(Name = "स्रोत")]
        public Nullable<int> Source_Id { get; set; }
        [Display(Name = "स्रोत उपप्रकार (नेपाली)")]
        public string Source_Sub_Type_Name_Nepali { get; set; }
        [Display(Name = "स्रोत उपप्रकार (अङ्ग्रेजि)")]
        public string Source_Sub_Type_Name_English { get; set; }
        [Display(Name = "सक्रिय")]
        public bool Status { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> UpdatedBy { get; set; }
        public Nullable<System.DateTime> UpdatedDate { get; set; }
        public Nullable<int> DeletedBy { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }
        [Display(Name = "स्रोत")]
        public string SourceName { get; set; }

        public string Source_Name_Nepali { get; set; }
        public List<SourceSubTypeSetupViewModel> SourceSubTypeSetupViewModelList { get; set; }
    }
}