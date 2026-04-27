using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.PaymentRecordViewModel
{
    public class PaymentRecordViewModel
    {
        //Payment Record
        public int Payment_Record_Id { get; set; }
        [Display(Name = "अार्थिक वर्ष")]
        public Nullable<int> Fiscal_Year_Record_Id { get; set; }
        [Display(Name = "योजना")]
        public Nullable<int> Planning_Entry_Id { get; set; }
        [Display(Name = "संगठन")]
        public Nullable<int> Organization_Detail_Id { get; set; }
        [Display(Name = "भुक्तानी प्रकार")]
        public Nullable<int> Payment_Type_Id { get; set; }
        [Display(Name = "उप बजेट  ")]
        public Nullable<int> Budget_Sub_Id { get; set; }
        public Nullable<bool> Status { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> UpdatedBy { get; set; }
        public Nullable<System.DateTime> Updateddate { get; set; }
        public Nullable<int> DeletedBy { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }

        //Payment Record Source Detail
        public int Payment_Record_Source_Detail_Id { get; set; }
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
        [Display(Name = "भुक्तानी रकम")]
        public Nullable<decimal> Payment_Amount { get; set; }

        //Other required
        public string FiscalYear { get; set; }
        public string OrganizationName { get; set; }
        public string PaymentType { get; set; }
        public string SubBudget { get; set; }
        public string Source { get; set; }
        public string SourceSubType { get; set; }
        public string SourceType { get; set; }
        public string LoanGrant { get; set; }
        public string DemandNoDemand { get; set; }
        public int Planning_Source_Approval_Id { get; set; }
        [Display(Name = "आयोजना")]
        public int Project_Id { get; set; }
        public string PlanningEntryType { get; set; }

        //Kista Bibaran
        public string Kista_Kram { get; set; }
        public string Payment_Date { get; set; }
        public decimal? Kista_Rakam { get; set; }
        public decimal? Peski_Bhuktani { get; set; }
        public string Sarta { get; set; }
        public string Remarks { get; set; }
       


        public List<PaymentRecordViewModel> PaymentRecordViewModelList { get; set; }
        public List<PaymentRecordViewModel> PaymentSourceList { get; set; }
        public List<PaymentRecordViewModel> PaymentSourceContractFinancial { get; set; }
        public List<PaymentRecordViewModel> PaymentRecordSourceDetail { get; set; }

        
        public List<PaymentRecordViewModel> PaymentRecordKistaWiseDetail { get; set; }


        public List<PaymentRecordViewModel> ProjectContractFinancialViewModelList1 { get; set; }
        public List<PaymentRecordViewModel> ProjectContractFinancialViewModelList2 { get; set; }
        public List<PaymentRecordViewModel> ProjectContractFinancialViewModelList3 { get; set; }
        public List<PaymentRecordViewModel> ProjectContractFinancialViewModelList4 { get; set; }

    }
}

