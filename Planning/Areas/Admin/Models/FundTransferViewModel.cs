using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models
{
    public class FundTransferViewModel
    {
        public int BudgetTransferId { get; set; }
        public int? BudgetId { get; set; }
        public int? SubBudgetId { get; set; }
        public int? BudgetCategoryId { get; set; }
        public string BudgetInfo { get; set; }
        public int FiscalYearId { get; set; }


        public int Budget_Entry_Id { get; set;}
        public int Budget_Entry_Source_Id { get; set; }
        public int SourceId { get; set; }
        public int SourceTypeId { get; set; }
        public int SourceSubTypeId { get; set; }
        public string SourceName { get; set; }


        public string BudgetTransferAmount { get; set; }
        public int BudgetEntryIdFrom { get; set; }
        public int BudgetEntryIdTo { get; set; }
        public int BudgetEntrySourceFrom { get; set; }
        public int BudgetEntrySourceTo { get; set; }
        public string BudgetAmountFrom { get; set; }
        public string BudgetAmountTo { get; set; }
        public string NewBudgetAmountFrom { get; set; }
        public string NewBudgetAmountTo { get; set; }
        public int From_BudgetEntryId { get; set; }
        public int To_BudgetEntryId { get; set; }
        public string BudgetTransferDate { get; set; }
        public string Kaifiyat_BudgetTransfer { get; set; }


        public int KharchaTransferId { get; set; }
        public int Kharcha_Entry_Id { get; set; }
        public int KharchaEntryIdFrom { get; set; }
        public int KharchaEntryIdTo { get; set; }
        public int KharchaEntrySourceFrom { get; set; }
        public int KharchaEntrySourceTo { get; set; }
        public string KharchaTransferAmount { get; set; }
        public string KharchaAmountFrom { get; set; }
        public string KharchaAmountTo { get; set; }
        public string NewKharchaAmountFrom { get; set; }
        public string NewKharchaAmountTo { get; set; }
        public string KharchaTransferDate { get; set; }
        public string Kaifiyat_KharchaTransfer { get; set; }

        public string KharchaNameNepali { get; set; }
        public int Planning_Ward { get; set; }
        public string PlanningEntryType { get; set;}
        public int Planning_Id { get; set;}
        public int KaryakramId { get; set; }
        public int WorkAreaId { get; set; }


        public List<FundTransferViewModel> FundTransferViewModelBudgetList { get; set; }
        public List<FundTransferViewModel> FundTransferViewModelKharchaList { get; set; }

        public bool status { get; set; }        
        public string FundTransferDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}