using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class FiscalYearRecordsSetupViewModel
    {
        public int FiscalYearRecordId { get; set; }
        [DisplayName("आर्थिक वर्ष")]
        public string Title { get; set; }
        [DisplayName("सुरू मिति")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public Nullable<System.DateTime> StartFrom { get; set; }
        public string NepaliStartFrom { get; set; }
        [DisplayName("अन्त्य मिति")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]

        public Nullable<System.DateTime> EndOn { get; set; }
        public string NepaliEndOn { get; set; }
        [DisplayName("सक्रिय")]
        public bool isActive { get; set; }
        public System.Guid UNQRow { get; set; }
        [DisplayName("अघिल्लाे आर्थिक वर्ष")]
        public Nullable<int> PreviousFiscalYearRecordId { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }

        public List<FiscalYearRecordsSetupViewModel> FiscalYearRecordsSetupViewModelList { get; set; }
    }
}