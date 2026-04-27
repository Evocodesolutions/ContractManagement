using Planning.Areas.Admin.Models.SetupViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.PlaningEntryViewModel
{
    public class PlanningEntryViewModel
    {
        public int Planning_Entry_Id { get; set; }
        //[Required(ErrorMessage = "कुनै एक विकल्प छान्नुहोस्")]
        public string PlanningEntryType { get; set; }
        [Display(Name = "आर्थिक वर्ष")]
        public int? FiscalYearRecordId { get; set; }
        public Nullable<int> KhrachaEntry_Id { get; set; }
        [Display(Name = "कार्यक्षेत्र")]
        public int? WorkAreaId { get; set; }
        [Display(Name = "आयोजना")]
        public int? Project_Id { get; set; }
        [Display(Name = "योजना")]
        public int? Planning_Id { get; set; }
        [Display(Name = "कार्यक्रम")]
        public int? Karyakram_Id { get; set; }
        [Display(Name = "कार्यान्वयन कर्ता")]
        public int? Executer_Id { get; set; }
        [Display(Name = "युनिट एकाई")]
        public int? Unit_Ikai_Id { get; set; }
        [Display(Name = "प्रदेश")]
        public int? State_Id { get; set; }
        [Display(Name = "जिल्ला")]
        public int? District_Id { get; set; }
        [Display(Name = "नगरपालिका")]
        public int? Municipality_Id { get; set; }
        [Display(Name = "कागजात")]
        public string FilePath { get; set; }
        [Display(Name = "अन्य कागजात")]
        public string OtherFile { get; set; }
        [Display(Name = "योजना अनुमानित रकम")]
        public decimal? Planning_Estimated_Amount { get; set; }
        [Display(Name = "अनुमानित दिनहरू")]
        public int? Estimated_Days { get; set; }
        [Display(Name = "मात्रा")]
        public decimal? Quantity { get; set; }
        [Display(Name = "टिप्पणीहरू")]
        public string Remarks { get; set; }
        [Display(Name = "कुल खर्च रकम")]
        public string TotalSpendinKhracha { get; set; }
        [Display(Name = "योजना एन्ट्री स्वीकृति")]
        //[Range(typeof(bool), "true", "true", ErrorMessage = "पहिला योजना एन्ट्री स्वीकृति गर्नुहोस")]
        public bool Planing_Entry_Acceptance { get; set; }
        [Display(Name = "स्तरीय")]
        public string Planning_Entry_Type { get; set; }
        [Display(Name = "सक्रिय")]
        public bool Status { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> UpdatedBy { get; set; }
        public Nullable<System.DateTime> UpdatedDate { get; set; }
        public Nullable<int> DeletedBy { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }
        public int WardId { get; set; }
        [Display(Name = "वडा")]
        public string WardName { get; set; }
        public int NirwachanChetraId { get; set; }
        [Display(Name = "निर्वाचन क्षेत्र")]
        public string NirwachanChetraName { get; set; }
        [Display(Name = "समुदाय")]
        public int BeneficiariesGroupId { get; set; }
        [Display(Name = "लाभान्वित समुह")]
        public string BeneficiariesGroupName { get; set; }
        public int KriyakalapId { get; set; }
        [Display(Name = "कृयाकलाप")]
        public string KriyakalapName { get; set; }
        public int BudgetId { get; set; }
        [Display(Name = "स्रोत")]
        public string BudgetName { get; set; }
        public int SourceId { get; set; }
        [Display(Name = "स्राेत")]
        public string SourceName { get; set; }
        [Display(Name = "कार्यक्रम")]
        public int KaryakramId { get; set; }
        [Display(Name = "कार्यक्रम")]
        public string KaryakramNepali { get; set; }
        [Display(Name = "लाभान्वित समुह")]
        public int[] BeneficiariesGroup { get; set; }
        [Display(Name = "बउसि न.")]
        public int[] BausiNo { get; set; }
        public string SourceBausiNo { get; set; }
        [Display(Name = "स्राेत उपप्रकार")]
        public string Source_Type { get; set; }
        [Display(Name = "कार्यादेशदिएको मिती  ")]
        public string KaryadeshGivenDate { get; set; }
        [Display(Name = "भौतिक लक्षय  ")]
        public string bahutickLakxya { get; set; }
        [Display(Name = "स्वीकृति शीर्षक ")]
        public string AccepentanceHeading { get; set; }
        [Display(Name = "प्रगति प्रतिशत")]
        public string ProgressPercentage { get; set; }

        public string FiscalYearRecord { get; set; }
        public string Project { get; set; }
        public string Executer { get; set; }
        public string UnitIkai { get; set; }
        public string State { get; set; }
        public string District { get; set; }
        public string Municipality { get; set; }

        public int? SourceTypeId { get; set; }
        public int LoanGrantId { get; set; }
        public int DemandNoDemandId { get; set; }
        public bool CheckType { get; set; }
        [Display(Name = "चालु्/पुँजि")]
        public int? Chalu_Punji { get; set; }

        [Display(Name = "ऋण/अनुदान")]
        public string LoanOrGrant { get; set; }
        [Display(Name = "शसर्त/निशर्त")]
        public string DemandOrDemandless { get; set; }
        [Display(Name = "स्राेत रकम")]
        public decimal SourceAmount { get; set; }
        public string ProjectName { get; set; }
        //public int WorkAreaId { get; set; }
        [Display(Name = "कार्यक्षेत्र")]
        public string WorkAreaName { get; set; }
        [Display(Name = "योजना")]
        public string PlanningName { get; set; }
        [Display(Name = "कार्येकम ")]
        public string KaryekamName { get; set; }
        public int PlanningId { get; set; }

        [Display(Name = "वर्ष")]
        public int year { get; set; }
        [Display(Name = "महिना")]
        public int month { get; set; }
        [Display(Name = "दिन")]
        public int day { get; set; }
        [Display(Name = "जम्मा दिन")]
        public int totalDays { get; set; }
        [Display(Name = "ब.उ.सि.न.")]
        public int subBudgetId { get; set; }

        public int ProjectEntryBeneficiariesDetailId { get; set; }
        [Display(Name = "घरधुरी")]
        public int GharDhuri { get; set; }
        [Display(Name = "पुरुष")]
        public int TotalMale { get; set; }
        [Display(Name = "महिला")]
        public int TotalFemale { get; set; }
        [Display(Name = "जनसंख्या")]
        public int TotalPopulation { get; set; }


        public bool? isverified { get; set; }
        public bool? iscontractAwarded { get; set; }

        public bool? isCompleted { get; set; }

        //

        public int PlanningEntryDateId { get; set; }
        [Display(Name = "भुक्तानी टिप्पणी ")]
        public string BhuktaniDate { get; set; }
        [Display(Name = "टिप्पणी ")]
        public string Tipani_1_Date { get; set; }
        [Display(Name = "फरफारक ")]
        public string FarFarkhDate { get; set; }
        [Display(Name = "म्याद थप  ")]
        public string MayadDate { get; set; }
        [Display(Name = "सम्झौता गरि पाउ टिप्पणी ")]
        public string SamJhautaTipani_Date { get; set; }
        [Display(Name = "खाता सन्चालन टिप्पणी ")]
        public string KhataSanchalan_Date { get; set; }
        //
        public List<PlanningEntryViewModel> PlanningEntryViewModelList { get; set; }

        public List<WardSetupViewModel> WardSetupViewModelList { get; set; }
        public List<WardSetupViewModel> WardCheckedSetupViewModelList { get; set; }
        public List<NirwachanChetraSetupViewModel> NirwachanChetraSetupViewModelList { get; set; }
        public List<NirwachanChetraSetupViewModel> NirwachanChetraCheckedSetupViewModelList { get; set; }
        public List<KriyakalapSetupViewModel> KriyakalapSetupViewModelList { get; set; }
        public List<KriyakalapSetupViewModel> KriyakalapCheckedSetupViewModelList { get; set; }
        public List<BudgetSetupViewModel> BudgetSetupViewModelList { get; set; }
        public List<BudgetSetupViewModel> SourceSetupViewModelList { get; set; }

        public List<WardSetupViewModel> TempWardSetupViewModelList { get; set; }
        public List<NirwachanChetraSetupViewModel> TempNirwachanChetraSetupViewModelList { get; set; }
        public List<KriyakalapSetupViewModel> TempKriyakalapSetupViewModelList { get; set; }

        public List<PlanningEntryViewModel> SourceList { set; get; }
        public List<PlanningEntryViewModel> BausiNoList { set; get; }
        public List<PlanningEntryViewModel> PlanningSourceApproval { set; get; }
        public List<PlanningEntryViewModel> BeneficiariesGroupList { set; get; }
        public List<KharchaEntryViewModel.KharchaEntryViewModel> KharchaEntryViewModelList { get; set; }


        public PlanningEntryViewModel()
        {
            WardSetupViewModelList = new List<WardSetupViewModel>();
            NirwachanChetraSetupViewModelList = new List<NirwachanChetraSetupViewModel>();
            KriyakalapSetupViewModelList = new List<KriyakalapSetupViewModel>();
            BudgetSetupViewModelList = new List<BudgetSetupViewModel>();
            SourceSetupViewModelList = new List<BudgetSetupViewModel>();
            TempWardSetupViewModelList = new List<WardSetupViewModel>();
            KharchaEntryViewModelList = new List<KharchaEntryViewModel.KharchaEntryViewModel>();
        }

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

        //public AddnewProjectViewModel AddnewProjectViewModel { get; set; }

    }

    public class EndDtaeExtended
    {
        public int id { get; set; }
        public int Planning_Entry_Id { get; set; }

        public string Enddate { get; set; }

        public List<EndDtaeExtended> EndDtaeExtendedList { get; set; }
    }


    public class BudgetAllocationViewModel
    {
        public int BudgetAllocationId { get; set; }
        [Display(Name = "आर्थिक वर्ष")]
        public Nullable<int> FiscialYear { get; set; }
        [Display(Name = "रकम")]
        public Nullable<decimal> TotalAmount { get; set; }
        
        public string TotalAmountString { get; set; }
        [Display(Name = "चालु ")]
        public Nullable<decimal> TotalAmountChalu { get; set; }
        [Display(Name = "चालु ")]
        public string TotalAmountChaluSting { get; set; }
        [Display(Name = "पुंजी ")]
        public Nullable<decimal> TotalAmountPunji { get; set; }
        [Display(Name = "पुंजी ")]
        public string TotalAmountPungiString { get; set; }
        [Display(Name = "कुल योग")]

        public string KulYogAmountString { get; set; }
        [Display(Name = "कुल योग ")]

        public Nullable<decimal> KulYogAmount { get; set; }
        [Display(Name = "वडा")]

        public Nullable<int> wardId { get; set; }

        public List<BudgetAllocationViewModel> BudgetAllocationViewModelList { get; set;}
        public List<BudgetWorkAreaViewModel> BudgetWorkAreaViewModellist { get; set;}
        public BudgetWorkAreaViewModel objBudgetWorkAreaViewModel { get; set; }
        public BudgetAllocationViewModel()
        {
            BudgetWorkAreaViewModellist = new List<BudgetWorkAreaViewModel>();
            objBudgetWorkAreaViewModel = new BudgetWorkAreaViewModel();
        }

    }

    public class BudgetWorkAreaViewModel
    {
        public int BudgetWorkAreaId { get; set; }
        public Nullable<int> BudgerAllocationId { get; set; }
        [Display(Name = "कार्यक्षेत्र")]
        public Nullable<int> WorkAreaId { get; set; }
        [Display(Name = "रकम")]
        public Nullable<decimal> Amount { get; set; }
        [Display(Name = "रकम")]
        public string AmountString { get; set; }

    }
    //public class AddnewProjectViewModel
    //{
    //    public int txtWorkArea { get; set; }
    //    public string txtProjectName { get; set; }
    //    public string txtProjectCode { get; set; }

    //}


}