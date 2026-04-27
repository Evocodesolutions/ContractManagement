using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class NirwachanChetraSetupViewModel
    {
        public int Nirwachan_Chetra_Id { get; set; }
        [Display(Name = "नगरपालिका")]
        public int Municipality_Id { get; set; }
        [Display(Name = "निर्वाचन क्षेत्र (अङ्ग्रेजि)")]
        public string Nirwachan_Chetra_Name_English { get; set; }
        [Display(Name = "निर्वाचन क्षेत्र (नेपाली)")]
        //[Required]
        public string Nirwachan_Chetra_Name_Nepali { get; set; }
        [Display(Name = "सक्रिय")]
        public bool Status { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
        public string MunicipalityName { get; set; }
        public bool CheckType { get; set; }
        public List<NirwachanChetraSetupViewModel> NirwachanChetraSetupViewModelList { get; set; }
    }
}