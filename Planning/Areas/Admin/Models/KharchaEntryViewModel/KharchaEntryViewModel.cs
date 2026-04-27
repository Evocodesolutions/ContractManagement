using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.KharchaEntryViewModel
{
    public class KharchaEntryViewModel
    {
        //Kharcha Entry
        public int Kharcha_Entry_Id { get; set; }
        [Display(Name = "आर्थिक वर्ष")]
        public Nullable<int> Fiscal_Year_Record_Id { get; set; }
        [Display(Name = "खर्च (नेपाली)")]
        public string Kharcha_Name_Nepali { get; set; }
        [Display(Name = "खर्च सङ्केत")]
        public string Kharcha_Code { get; set; }
        [Display(Name = "रकम")]
        public string Amount { get; set; }
        [Display(Name = "सक्रिय")]

        public Nullable<bool> Status { get; set; }
        [Display(Name = "बाँकी रकम")]
        public string RemainingAmount { get; set; }
        [Display(Name = "PlanningEntryType")]
        public string PlanningEntryType { get; set; }
        [Display(Name = "योजना")]
        public Nullable<int> Planning_Id { get; set; }
        [Display(Name = "कार्यक्षेत्र")]
        public Nullable<int> WorkAreaId { get; set; }
        [Display(Name = "कार्येकम")]

        public Nullable<int> KaryekamId { get; set; }

        [Display(Name = "वार्ड ")]
        public Nullable<int> ward { get; set; }
        [Display(Name = "बजेट रकम")]
        public string  budgetAmount { get; set; }
        [Display(Name = "उप बजेट ")]
        public Nullable<int> SubBudgetId { get; set; }
        [Display(Name = "बजेट ")]
        public Nullable<int> BudgetId { get; set; }

        [Display(Name = "चालु/पुंजी  ")]
        public Nullable<int> Chalu_Punji { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> UpdatedBy { get; set; }
        public Nullable<System.DateTime> UpdatedDate { get; set; }
        public Nullable<int> DeletedBy { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }

        [Display(Name = "सिथिति")]

        public Nullable<bool> karyeneanStatus { get; set; }

        //Kharcha_Entry_Source_Detail
        public int Kharcha_Entry_Source_Detail_Id { get; set; }
        [Display(Name = "स्रोत")]
        public Nullable<int> Source_Id { get; set; }
        [Display(Name = "उप स्रोत")]
        public Nullable<int> Source_Sub_Type_Id { get; set; }
        [Display(Name = "स्रोत प्रकार ")]
        public Nullable<int> Source_Type_Id { get; set; }
        [Display(Name = "ऋण/अनुदान")]
        public Nullable<int> Loan_Grant_Id { get; set; }
        [Display(Name = "शसर्त/निशर्त")]
        public Nullable<int> Demand_NoDemand_Id { get; set; }

        //Other
        public string FiscalYearRecord { get; set; }
        public string SourceName { get; set; }
        public string SourceSubType { get; set; }
        public string SourceType { get; set; }
        public string LoanGrant { get; set; }
        public string DemandNoDemand { get; set; }


        //List
        public List<KharchaEntryViewModel> KharchaEntryViewModelList { get; set; }
        public List<KharchaEntryViewModel> KharchaSourceList { set; get; }
        public List<BudgetEntryViewModel2> sourcelist { get; set; }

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
    public class BudgetEntryViewModel2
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


        public List<BudgetEntryViewModel2> BudgetEntryViewModelList { get; set; }
        public List<BudgetEntryViewModel2> SourceList { set; get; }
    }
}