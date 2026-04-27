using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class ProjectContractBasicInfoViewModel
    {
        public int Project_Contract_BasicInfo_Id { get; set; }
        [Display(Name = "योजना प्रविष्टि")]
        public Nullable<int> Planning_Entry_Id { get; set; }
        [Display(Name = "संगठन विवरण")]
        public Nullable<int> Organization_Detail_Id { get; set; }
        [Display(Name = "अनुबंध प्रकार")]
        public Nullable<int> Contract_Type_Id { get; set; }
        [Display(Name = "सुरू मिति")]
        //[DataType(DataType.Date)]
        public string Start_Date { get; set; }
        [Display(Name = "अन्त्य मिति")]
       // [DataType(DataType.Date)]
        public string End_Date { get; set; }
        [Display(Name = "अनुबंध नाम (नेपालि)")]
        public string Contract_Name_Nepali { get; set; }
        [Display(Name = "अनुबंध नाम (अङ्ग्रेजि)")]
        public string Contract_Name_English { get; set; }
        [Display(Name = "अनुबंध संख्या")]
        public string Contract_Number { get; set; }
        [Display(Name = "संगठन प्रतिनिधि पद")]
        public string Organization_Repesentative_Post { get; set; }
        [Display(Name = "संगठन प्रतिनिधि नाम")]
        public string Organization_representative_Name { get; set; }
        [Display(Name = "संगठन प्रतिनिधि ठेगाना")]
        public string Organization_representative_address { get; set; }
        [Display(Name = "आयोजना संचालन सम्बन्धि आनुभव ")]
        public string Organization_ProjectExperience { get; set; }

        [Display(Name = "स्थिति")]
        public bool Status { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> UpdatedBy { get; set; }
        public Nullable<System.DateTime> UpdatedDate { get; set; }
        public Nullable<int> DeletedBy { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }
        public virtual Planning_Entry Planning_Entry { get; set; }
        public string DatePick { get; set; }
        public int FiscalYearRecordId { get; set; }
        public List<ProjectContractBasicInfoViewModel> ProjectContractBasicInfoViewModelList { get; set; }
    }
}