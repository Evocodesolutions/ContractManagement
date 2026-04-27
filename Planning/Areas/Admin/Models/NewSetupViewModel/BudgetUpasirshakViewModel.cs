
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.NewSetupViewModel
{
    public class BudgetUpasirshakViewModel
    {
        public BudgetUpasirshakViewModel()
        {
            list = new List<BudgetUpasirshakViewModel>();
        }
        public int BudgetUpaSirshakId { get; set; }
        public string UpaSirshakCode { get; set; }
        public string UpaSirshakName { get; set; }
        public Nullable<bool> Status { get; set; }
        public Nullable<int> FiscalYearId { get; set; }
        //public bool Chalu_Punjigat { get; set; }
        //public bool Chalu { get; set; }
        //public bool Punjigat { get; set; }
        //public string ChaluAmount { get; set; }
        //public string PunjigatAmount { get; set; }
        //public string TotalAmount { get; set; }
        public List<BudgetUpasirshakViewModel> list { get; set; }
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
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
    }

    public class BudgetUpasirshakDetailViewModel
    {
        public BudgetUpasirshakDetailViewModel()
        {
            list = new List<BudgetUpasirshakDetailViewModel>();
        }
        public int Id { get; set; }
        public Nullable<int> BudgetUpasirsakId { get; set; }
        public Nullable<int> FiscalYearId { get; set; }
        public Nullable<int> OfficeId { get; set; }
        public string ChaluAmount { get; set; }
        public string Punjigat { get; set; }
        public string TotalAmount { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public bool NepalSarkar { get; set; }
        public string NepalSarkar_Chalu { get; set; }
        public string NepalSarkar_Punjigat { get; set; }
        public bool BaidesikAanudan { get; set; }
        public string BaidesikAanudan_Chalu { get; set; }
        public string BaidesikAanudan_Punjigat { get; set; }
        public bool BaidesikRin { get; set; }
        public string BaidesikRin_Chalu { get; set; }
        public string BaidesikRin_Punjigat { get; set; }
        public string TotalChaluAmount { get; set; }
        public string TotalPunjigatAmount { get; set; }
        public string OfficeName { get; set; }
        public string BudgetUpasirshakName { get; set; }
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
        public List<BudgetUpasirshakDetailViewModel> list { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
    }
}