using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class KriyakalapSetupViewModel
    {
        public int Kriyakalap_Id { get; set; }
        [Display(Name="कार्यक्रम")]
        public Nullable<int> Karyakram_Id { get; set; }
        [Display(Name = "आयोजना")]
        public Nullable<int> Project_Id { get; set; }
        [Display(Name = "योजना")]
        public Nullable<int> Planning_Id { get; set; }
        [Display(Name = "क्षेत्र")]
        public Nullable<int> WorkArea_Id { get; set; }
        [Display(Name = "कृयाकलाप (अङ्ग्रेजि)")]
        public string Kriyakalap_Name_English { get; set; }
        [Display(Name = "कृयाकलाप (नेपाली)")]
        public string Kriyakalap_Name_Nepali { get; set; }
        [Display(Name = "विवरण")]
        public string Description { get; set; }
        [Display(Name = "स्थिति")]
        public Nullable<bool> Status { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> UpdatedBy { get; set; }
        public Nullable<System.DateTime> UpdatedDate { get; set; }
        public Nullable<int> DeletedBy { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }
        public List<KriyakalapSetupViewModel> KriyakalapSetupViewModelList { get; set; }
        public string KaryakramName { get; set; }
        public string ProjectName { get; set; }
        public string WorkArea { get; set; }
        public bool CheckType { get; set; }
    }
}