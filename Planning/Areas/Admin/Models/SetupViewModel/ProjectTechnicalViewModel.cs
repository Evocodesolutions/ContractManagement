using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class ProjectTechnicalViewModel
    {
        public int Project_Technical_ID { get; set; }
        [Display(Name = "योजना प्रविष्टि")]
        public int Planning_Entry_ID { get; set; }
        [Display(Name = "अन्त्य मिति")]
        //[DataType(DataType.Date)]
        public string EndDate { get; set; }
        public string DatePick { get; set; }
        [Display(Name = "वजन")]
        public string Weightage { get; set; }
        [Display(Name = "मात्रा")]
        public Nullable<decimal> Quantity { get; set; }
        [Display(Name = "स्थिति")]
        public bool Status { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> UpdatedBy { get; set; }
        public Nullable<System.DateTime> UpdatedDate { get; set; }
        public Nullable<int> DeletedBy { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }
        public bool TechnicalStatus { get; set; }
        public List<ProjectTechnicalViewModel> ProjectTechnicalViewModelList { get; set; }
    }
}