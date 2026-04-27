using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.BudgetEntryViewModel
{
    public class BudgetEntryViewModel
    {
         //Budget_Entry
        public int Budget_Entry_Id { get; set; }
        public Nullable<int> Fiscal_Year_Record_Id { get; set; }
        public Nullable<int> Budget_Id { get; set; }
        public Nullable<int> Sub_Budget_Id { get; set; }
        public Nullable<int> Chalu_Punji { get; set; }
        public string BausiUpasirshikNo { get; set; }
        [Display(Name = "सक्रिय")]
        public Nullable<bool> Status { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> UpdatedBy { get; set; }
        public Nullable<System.DateTime> UpdatedDate { get; set; }
        public Nullable<int> DeletedBy { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }

        //Budget_Entry_Source_Detail
        public int Budget_Entry_Source_Detail_Id { get; set; }
        [Display(Name = "स्रोत")]
        public Nullable<int> Source_Id { get; set; }
        [Display(Name = "स्रोत उपप्रकार")]
        public Nullable<int> Source_Sub_Type_Id { get; set; }
        [Display(Name = "स्रोत प्रकार ")]
        public Nullable<int> Source_Type_Id { get; set; }
        [Display(Name = "ऋण/अनुदान")]
        public Nullable<int> Loan_Grant_Id { get; set; }
        [Display(Name = "शसर्त/निशर्त")]
        public Nullable<int> Demand_NoDemand_Id { get; set; }
        [Display(Name = "रकम")]
        public Nullable<decimal> Amount { get; set; }

        //Other
        [Display(Name = "अार्थिक वर्ष")]
        public string FiscalYearRecord { get; set; }
        [Display(Name = "बजेट")]
        public string BudgetName { get; set; }
        [Display(Name = "उप बजेट")]
        public string SubBudgetName { get; set; }
        [Display(Name = "स्रोत")]
        public string SourceName { get; set; }
        [Display(Name = "चालु्/पुँजि")]
        public string ChaluPunji { get; set; }
        public string BudgetCode { get; set; }
        public string SubBudgetCode { get; set; }
        public string SourceSubType { get; set; }
        public string SourceType { get; set; }
        [Display(Name = "अनुमानित रकम")]
        public string estimatedAmount { get; set; }
        [Display(Name = "बाँकी रकम")]
        public string RemainingAmount { get; set; }


        public List<BudgetEntryViewModel> BudgetEntryViewModelList { get; set; }
        public List<BudgetEntryViewModel> SourceList { set; get; }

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
    }
}