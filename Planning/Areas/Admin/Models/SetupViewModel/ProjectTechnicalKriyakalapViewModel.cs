using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class ProjectTechnicalKriyakalapViewModel
    {
        public int Project_Technical_Kriyakalap_ID { get; set; }
        [Display(Name ="Project_Technical")]
        public int Project_Technical_ID { get; set; }
        public int Kriyakalap_ID { get; set; }
        public bool Status { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> UpdatedBy { get; set; }
        public Nullable<System.DateTime> UpdatedDate { get; set; }
        public Nullable<int> DeletedBy { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }
        public List<ProjectTechnicalKriyakalapViewModel> ProjectTechnicalKriyakalapList { get; set; }
    }
}