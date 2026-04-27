using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.SetupViewModel;
using System.ComponentModel.DataAnnotations;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class Additional_SourceViewModel
    {

        public int Additional_source_Id { get; set; }
        [Display(Name = "अतिरिक्त स्रोतको नाम")]
        public string AdditionalSourceName { get; set; }
        public string AdditionSourceType { get; set; }
        public Nullable<bool> Status { get; set; }
        public Nullable<System.DateTime> createddate { get; set; }
        public Nullable<System.DateTime> updateDate { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }
        public Nullable<int> createdBy { get; set; }
        public Nullable<int> updateBy { get; set; }
        public Nullable<int> deletedBy { get; set; }
        public List<Additional_SourceViewModel> Additional_SourceViewModelList { get; set; }
    }
}