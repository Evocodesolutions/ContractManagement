using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class ProjectContractFinancialViewModel
    {
        public int Project_Contract_Financial_ID { get; set; }
        [Display(Name = "योजना प्रविष्टि")]
        public Nullable<int> Planning_Entry_Id { get; set; }
        [Display(Name = "भुक्तानी प्रकार")]
        public Nullable<int> Payment_Type_Id { get; set; }
        [Display(Name = "रकम")]
        public string Amount_In_Figure { get; set; }
            [Display(Name = "अनुबंध रकम")]
        public string Contract_Amount { get; set; }
        public string PlanningEntryName { get; set; }
        public string PaymentTypeName { get; set; }
        [Display(Name = "स्थिति")]
        public bool Status { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> UpdatedBy { get; set; }
        public Nullable<System.DateTime> UpdatedDate { get; set; }
        public Nullable<int> DeletedBy { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }

        public int PlanningSourceApprovalId { get; set; }
        public int PlanningEntryId { get; set; }
        public int SourceId { get; set; }
        public int SourceTypeId { get; set; }
        public int LoanGrantId { get; set; }
        public int DemandNoDemandId { get; set; }
        //public decimal[] Amount { get; set; }
        public decimal Amount { get; set; }
        public List<ProjectContractFinancialViewModel> SourceList { get; set; }
        public List<ProjectContractFinancialViewModel> AllSourceList { get; set; }

        public bool TechnicalStatus { get; set; }
        public virtual Payment_Type_Setup Payment_Type_Setup { get; set; }
        public virtual Planning_Entry Planning_Entry { get; set; }
        public List<ProjectContractFinancialViewModel> ProjectContractFinancialViewModelList { get; set; }
    }
}