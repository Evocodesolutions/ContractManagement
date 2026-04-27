using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.ContractManagementViewModel
{
    public class DocumentViewModel
    {
        public DocumentViewModel()
        {
            List = new List<DocumentViewModel>();
        }
        public int Id { get; set; }
        public int? DoucmentTypeId { get; set; }
        public int? ProjectGendetailId { get; set; }
        public string ProjectName { get; set; }
        public string ImagePath { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public Nullable<bool> IsDeleted { get; set; }
        public HttpPostedFileBase File { get; set; }
        public List<DocumentViewModel> List { get; set; }

    }
    public class DocumentTypeViewModel
    {
        public DocumentTypeViewModel()
        {
            List = new List<DocumentTypeViewModel>();
        }
        public int Id { get; set; }
        public string DocumentTypeName { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public Nullable<bool> IsDeleted { get; set; }
        public List<DocumentTypeViewModel> List { get; set; }
    }
}