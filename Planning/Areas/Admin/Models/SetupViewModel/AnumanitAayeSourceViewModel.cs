using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class AnumanitAayeSourceViewModel
    {
        public int Anumanit_Aaye_Source_Id { get; set; }
        [Display(Name = "अार्थिक वर्ष")]
        public int? Fiscal_Year_Record_Id { get; set; }
        [Display(Name = "स्रोत")]
        public int? Source_Id { get; set; }
        [Display(Name = "स्रोत उपप्रकार")]
        public int? Source_Sub_Type_Id { get; set; }
        [Display(Name = "स्रोत  प्रकार ")]
        public int? Source_Type_Id { get; set; }
        [Display(Name = "ऋण/अनुदान")]
        public int? Loan_Grant_Id { get; set; }
        [Display(Name = "शसर्त/निशर्त")]
        public int? Demand_NoDemand_Id { get; set; }
        [Display(Name = "रकम")]
        public decimal? Amount { get; set; }
        [Display(Name = "सक्रिय")]
        public bool Status { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> UpdatedBy { get; set; }
        public Nullable<System.DateTime> UpdatedDate { get; set; }
        public Nullable<int> DeletedBy { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }
        public string FiscalYearRecord { get; set; }
        public string Source { get; set; }
        public string SourceSubType { get; set; }
        public string SourceType { get; set; }
        public string LoanGrant { get; set; }
        public string DemandNoDdemand { get; set; }
        public string DemandLoan { get; set; }
        public PaginationViewModel Pager
        {
            get
            {
                if (this.pager != null)
                    return this.pager;
                else
                {
                    this.pager = new PaginationViewModel();
                    return this.pager;
                }
            }
        }
        private PaginationViewModel pager { get; set; }
        public List<AnumanitAayeSourceViewModel> AnumanitAayeSourceViewModelList { get; set; }
    }
}