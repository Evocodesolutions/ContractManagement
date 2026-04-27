using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models
{
    public class PIU_PUDBCViewModel
    {
        public PIU_PUDBCViewModel()
        {
            list = new List<PIU_PUDBCViewModel>();
            karmgatlist = new List<PIU_PUDBC_KramgatViewModel>();
            karyaKaramlist = new List<PIU_PUDBC_New_KaryakaramViewModel>();
        }
        public int Id { get; set; }
        public Nullable<int> FiscalYearRecordId { get; set; }
        public string FiscalYear { get; set; }
        public string YojanaName { get; set; }
        public Nullable<int> BudgetUpasirshakId { get; set; }
        public string BudgetUpaSirshakName { get; set; }
        public string OfficeName { get; set; }
        public Nullable<int> ChaluOrPunjigat { get; set; }
        public Nullable<int> NayaOrKramgat1 { get; set; }
        public string BudgetAmount { get; set; }
        public Nullable<bool> NayaOrKramgat { get; set; }
        public bool KaryaKaramMag_Naya { get; set; }
        public bool KaryaKaramMag_Kramagat { get; set; }
        public string FilePath { get; set; }
        public Nullable<int> OfficeId { get; set; }
        public string OfficeCode { get; set; }
        public Nullable<bool> Status { get; set; }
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
        public List<PIU_PUDBCViewModel>list { get; set; }
        public PIU_PUDBC_KramgatViewModel karmgat { get; set; }
        public List<PIU_PUDBC_KramgatViewModel> karmgatlist { get; set; }
        public PIU_PUDBC_New_KaryakaramViewModel karyaKaram { get; set; }
        public List<PIU_PUDBC_New_KaryakaramViewModel> karyaKaramlist { get; set; }

        //For search 
        //[Required(ErrorMessage = "required")]
        public int FYId { get; set; }      
        public int BUId { get; set; }      
        public int OId { get; set; }       
        public int CorP { get; set; }        
        public int NOrK { get; set; }

        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<bool> IsNotified { get; set; }
    }
    public class PIU_PUDBC_KramgatViewModel
    {
        public PIU_PUDBC_KramgatViewModel()
        {
            karmgatlist = new List<PIU_PUDBC_KramgatViewModel>();
            DPRFileList = new List<DPRFileViewModel>();
            DPRFileList1 = new List<PIU_PUDBC_KramgatViewModel>();

        }
        public int Id { get; set; }
        public int PIU_PUDC_Id { get; set; }
        public Nullable<int> StateId { get; set; }
        public Nullable<int> DistrictId { get; set; }
        public Nullable<int> PalikaId { get; set; }
        public Nullable<int> WardNo { get; set; }
        public string YojanaName { get; set; }
        public string KaryaKaram { get; set; }
        public string Budget { get; set; }
        public Nullable<int> SourceId { get; set; }
        public string KarchaSirshark { get; set; }
        public string KarchaAmount { get; set; }
        public string NibedakFilePath { get; set; }
        public HttpPostedFileBase NibedakFilePath1 { get; set; }
        public string SamjhautaRakam { get; set; }
        public string SamjhautaMiti { get; set; }
        public string SampannaMiti { get; set; }
        public bool BahuBarsiya { get; set; }
        public string DayittwaSrijanRakam { get; set; }
        public string BahuBarisya_Samjhauta_Rakam { get; set; }
        public string Bahubarsiya_Samjhauta_Miti { get; set; }
        public string BahuBarsiya_FilePath { get; set; }
        public HttpPostedFileBase BahuBarsiya_FilePath1 { get; set; }
        public bool Shrot_Sunischit { get; set; }
        public string Shrot_Sunischit_Rakam { get; set; }
        public string Shrot_Sunischit_FilePath { get; set; }
        public HttpPostedFileBase Shrot_Sunischit_FilePath1 { get; set; }
        public Nullable<bool> Status { get; set; }
        public string Contract_FilePath { get; set; }
        public Nullable<bool> IsApprove { get; set; }
        public Nullable<int> ParimanId { get; set; }
        public string ParimanDetail { get; set; }
        public Nullable<int> PrimanId { get; set; }
        public Nullable<int> PrathamTrimasik { get; set; }
        public string PrathamTrimasikAmt { get; set; }
        public Nullable<int> DosroTrimasik { get; set; }
        public string DosroTrimasikAmt { get; set; }
        public Nullable<int> TesroTrimasik { get; set; }
        public string TesroTrimasikAmt { get; set; }
        public Nullable<int> ChauthoTrimasik { get; set; }
        public string ChauthoTrimasikAmt { get; set; }

        public string LMBISCode { get; set; }
        public string SamjhautaDehkiAsarMasantaKharcha { get; set; }
        public string FYBudget { get; set; }
        public string RunningFYEstKharcha { get; set; }
        public Nullable<bool> RunningFYComplition { get; set; }
        public string SirgitDayityo { get; set; }
        public string NextFYEstBudget { get; set; }
        public string BhaubarsiyaShrotSunischitKramgat { get; set; }
        public string Kaifiyat { get; set; }
        public Nullable<int> KaryanawanId { get; set; }
        public List<PIU_PUDBC_KramgatViewModel> karmgatlist { get; set; }
        public List<DPRFileViewModel> DPRFileList { get; set; }
        public List<PIU_PUDBC_KramgatViewModel> DPRFileList1 { get; set; }
        public string EkaiName { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<bool> IsNotified { get; set; }

    }
    public class PIU_PUDBC_New_KaryakaramViewModel
    {
        public PIU_PUDBC_New_KaryakaramViewModel()
        {
            karyaKaramlist = new List<PIU_PUDBC_New_KaryakaramViewModel>();
            DPRFileList = new List<DPRFileViewModel>();
        }
        public int Id { get; set; }
        public Nullable<int> FiscalYearId { get; set; }
        public Nullable<int> PIU_PUDBC_Id { get; set; }
        public string BudgetUpaSirshakNo { get; set; }
        public Nullable<int> StateId { get; set; }
        public Nullable<int> DistrictId { get; set; }
        public Nullable<int> PalikaId { get; set; }
        public Nullable<int> WardNo { get; set; }
        public string Nirwachan_Chhetra { get; set; }
        public string YojanaName { get; set; }
        public string Karyakaram { get; set; }
        public string Rakam { get; set; }
        public string KarchaSirshak { get; set; }
        public string Budget { get; set; }
        public string DRP_FilePath { get; set; }
        public string DPR_FilePath { get; set; }
        public string Nibedak_FilePath { get; set; }
        public HttpPostedFileBase Nibedak_FilePath1 { get; set; }
        public Nullable<int> SourceId { get; set; }
        public Nullable<bool> Status { get; set; }
        public bool MultiYear { get; set; }
        public string LagatAmount { get; set; }
        public Nullable<bool> IsApprove { get; set; }
        public Nullable<int> ParimanId { get; set; }
        public string ParimanDetail { get; set; }
        public Nullable<int> PrimanId { get; set; }
        public Nullable<int> PrathamTrimasik { get; set; }
        public string PrathamTrimasikAmt { get; set; }
        public Nullable<int> DosroTrimasik { get; set; }
        public string DosroTrimasikAmt { get; set; }
        public Nullable<int> TesroTrimasik { get; set; }
        public string TesroTrimasikAmt { get; set; }
        public Nullable<int> ChauthoTrimasik { get; set; }
        public string ChauthoTrimasikAmt { get; set; }
        public List<PIU_PUDBC_New_KaryakaramViewModel> karyaKaramlist { get; set; }
        public List<DPRFileViewModel> DPRFileList { get; set; }
        public DPRFileViewModel DprFile { get; set; }
        public HttpPostedFileBase file1 { get; set; }
        public string EkaiName { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<bool> IsNotified { get; set; }
    }
    public class DPRFileViewModel
    {
        public DPRFileViewModel()
        {
            DPRFileList = new List<DPRFileViewModel>();
        }
        public int DPRFileId { get; set; }
        public string DPRFilePath { get; set; }
        public Nullable<int> PiuPudbcId { get; set; }
        public HttpPostedFileBase file { get; set; }
        // naya=1 , kramgat=0;
        public Nullable<bool> NayaOrKramgat { get; set; }
        public Nullable<bool> Status { get; set; }
        public List<DPRFileViewModel> DPRFileList { get; set; }
        public Nullable<int> PIU_PUDBC_KramgatId { get; set; }
        public Nullable<int> PIU_PUDBC_NayaKaryakarmId { get; set; }
    }

    public class PIU_PUDBCReportByBUIDViewModel
    {
        public PIU_PUDBCReportByBUIDViewModel()
        {
            list = new List<PIU_PUDBCReportByBUIDViewModel>();
        }
        public int Id { get; set; }
        public Nullable<int> FiscalYearRecordId { get; set; }
        public string FiscalYear { get; set; }
        public string YojanaName { get; set; }
        public Nullable<int> BudgetUpasirshakId { get; set; }
        public string BudgetUpaSirshakName { get; set; }
        public string OfficeName { get; set; }
        public Nullable<int> ChaluOrPunjigat { get; set; }
        public Nullable<int> NayaOrKramgat1 { get; set; }
        public string BudgetAmount { get; set; }
        public Nullable<bool> NayaOrKramgat { get; set; }
        public bool KaryaKaramMag_Naya { get; set; }
        public bool KaryaKaramMag_Kramagat { get; set; }
        public string FilePath { get; set; }
        public Nullable<int> OfficeId { get; set; }
        public string OfficeCode { get; set; }
        public string KaryaKaram { get; set; }
        public string KaryaKaram1 { get; set; }
        public string Budget { get; set; }
        public string Budget1 { get; set; }
        public string LMBISCode { get; set; }
        public string LMBISCode1 { get; set; }
        public string KarchaSirshark { get; set; }
        public string KarchaSirshark1 { get; set; }
        public string KarchaAmount { get; set; }
        public string KarchaAmount1 { get; set; }
        public List<PIU_PUDBCReportByBUIDViewModel> list { get; set; }

        //Search
        public int FYId { get; set; }
        public int BUId { get; set; }
        public int OId { get; set; }
        public int CorP { get; set; }
        public int NOrK { get; set; }
    }
}