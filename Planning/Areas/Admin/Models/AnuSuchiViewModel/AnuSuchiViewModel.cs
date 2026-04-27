using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Areas.Admin.Models.PlaningEntryViewModel;
using Planning.Areas.Admin.Models.PaymentRecordViewModel;
using Planning.Areas.Admin.Models.KharchaEntryViewModel;
using Planning.Areas.Admin.Models.BudgetEntryViewModel;
using Planning.Areas.Admin.Models.ProjectsSetupViewModel;
using System.ComponentModel.DataAnnotations;


namespace Planning.Areas.Admin.Models.AnuSuchiViewModel
{
    public class AnuSuchiViewModel
    {

        public int WorkArea { get; set; }
        public string WardNo { get; set; }
        public int WardId { get; set; }
        public int budgetid { get; set; }
        public int SubBudgetId { get; set; }
       
        public string Karyakram_Aayojana { get; set; }
        public string Karyakram { get; set; }
        public int KaryakramId { get; set; }
        public string Kriyakalap { get; set; }
        public decimal Biniyojit_Rakam { get; set; }
        public string Amount_Source { get; set; }
        public string Description { get; set; }
        public string Fiscal_Year { get; set; }
        public int Fiscal_Year_Record_Id { get; set; }
        public int Planning_Entry_Id { get; set; }
        public string PlanningEntryType { get; set; }
        public bool planning_Entry_Acceptance { get; set; }
        public string Source { get; set; }
        public int Source_Id { get; set; }
        public string Source_Sub_Type_Name { get; set; }
        public int Source_Sub_Type_Id { get; set; }
        public string Source_Type { get; set; }
        public string UnitIkai { get; set; }
        public string Kista_Kram { get; set; }
        public decimal? Kista_Rakam { get; set; }
        public decimal? First_Kista { get; set; }
        public decimal? Second_Kista { get; set; }
        public decimal? Third_Kista { get; set; }
        public int Chalu_Punji { get; set; }
        public string Planning_Name { get; set; }

        public int planningid { get; set; }
        public string khrachaNumber { get; set; }
        public int KhrachaId { get; set; }
        //[DisplayFormat(DataFormatString = "{0:0.##}")]
        //[DisplayFormat(DataFormatString = "{0:n0}")]
       // public decimal? Quantity { get; set; }
       // public string Weightage { get; set; }

        public string RunningFiscalYear { get; set; }

        public DateTime? DeletedDate { get; set; }
        public List<PlanningEntryViewModel> PlanningEntryViewModelList { get; set; }
        public List<AnumanitAayeSourceViewModel> AnumanitAayeSourceViewModelList { get; set; }

        public List<AnuSuchiViewModel> AnuSuchiViewModelList { get; set; }
        public List<AnuSuchiViewModel> OdaAnuSuchiViewModelList { get; set; }
        public List<AnuSuchiViewModel> NagarAnuSuchiViewModelList { get; set; }
        public List<AnuSuchiViewModel> AnuSuchiViewModelListByWard { get; set; }
        public List<AnuSuchiViewModel> NagarAnuSuchiBudgetViewModelList { get; set; }
        public List<AnuSuchiViewModel> AnuSuchiViewModelListByChaluPunji { get; set; }
        public List<AnuSuchiViewModel> AnuSuchiViewModelListByWorkArea { get; set; }
        public List<AnuSuchiViewModel> AnuSuchiViewModelListByPlanningName { get; set; }


        public List<AnuSuchiViewModel> PlanningEntryIdList { get; set; }
        public List<AnuSuchiViewModel> SubbudgetList { get; set; }
        public List<AnuSuchiViewModel> KhrachaViewModelList { get; set; }
        public List<AnuSuchiViewModel> KhrachaSourceViewModelList { get; set; }
        public List<AnuSuchiViewModel> TechnicalEstimateList { get; set; }

        public List<AnuSuchiViewModel> OrganizationHeaderContentList { get; set; }

        //Organization Header Section
        public int Organization_Setup_Id { get; set; }
        public string Organization_Name { get; set; }
        public string Organization_Type { get; set; }
        public string District_Name { get; set; }
        public string State_Country { get; set; }

        public AnuSuchiViewModel()
        {
            PlanningEntryViewModelList = new List<PlanningEntryViewModel>();
            AnumanitAayeSourceViewModelList = new List<AnumanitAayeSourceViewModel>();
        }

          [Display(Name = "अन्त्य मिति")]
       // [DataType(DataType.Date)]
        public string EndDate { get; set; }
        public string DatePick { get; set; }
        [Display(Name = "भार")]
        public string Weightage { get; set; }
        [Display(Name = "परिमाण")]
        public decimal? Quantity { get; set; }
        [Display(Name = "स्थिति")]

        public string EndDate2 { get; set; }
        public string DatePick2 { get; set; }
        [Display(Name = "भार")]
        public string Weightage2 { get; set; }
        [Display(Name = "परिमाण")]
        public decimal? Quantity2 { get; set; }
        public string EndDate3 { get; set; }
        public string DatePick3 { get; set; }
        [Display(Name = "भार")]
        public string Weightage3 { get; set; }
        [Display(Name = "परिमाण")]
        public decimal? Quantity3 { get; set; }
        public bool TechnicalStatus { get; set; }
        public string TotalSpendinKhracha { get; set; }

        public string totalweightage { get; set; }
        public string totalBudget { get; set; }

        //for khracha details list
        public int KhrachaEntrySource_Id { get; set; }
        public int source_Id { get; set; }
        public int Sub_source_Id { get; set; }
        public int SourcrType_Id { get; set; }
        public string KhrachaEntrydetailsAmount { get; set; }


        //for chalu and pungi
        public List<AnuSuchiViewModel> ChaluList { get; set; }

        public List<AnuSuchiViewModel> pungiList { get; set; }
        public string totalpungikisthaRakam { get; set; }
        public string totalChalukisthaRakam { get; set; }
        public decimal totalChaluWeight { get; set; }
          public decimal totalpungiWeitage { get; set; }
        //

        //wardwise report
        public int wardid { get; set; }
        public List<AnuSuchiViewModel> WardwiseList { get; set; }
        public List<AnuSuchiViewModel> NagarwiseList { get; set; }
        public List<AnuSuchiViewModel> PlanningwiseWardwiseList { get; set; }
        public bool iscontractedAwarded { get; set; }
        //end
        //
        public decimal EstimatedAmount { get; set; }
        public string TotalKarkatiAmount { get; set; }
        public string TotalAdditionalSourceAmount { get; set; }
        public List<AnuSuchiViewModel> yearlyProgresPlannigList { get; set; }

        public string Padadhikari_Name1 { get; set; }
        public string Padadhikari_Name3 { get; set; }
        public string Padadhikari_Name4 { get; set; }
        //

        //for Full Report
        public int Male { get; set; }
        public int Female { get; set; }

        public int organizatio_detail_id { get; set; }

        public int Beneficiaries_Id { get; set; }

        public decimal estimatedAmount { get; set; }
        public string totalKhracha { get; set; }

        public string ProjectEndData { get; set; }

        public string KaryadeshGivenDate { get; set; }
        public string bahutickLakxya { get; set; }
        public string AccepentanceHeading { get; set; }
        public string ProgressPercentage { get; set; }

        public string  BhuktaniAmountLeft { get; set; }

        public string  ContactNumber { get; set; }

        public string upabhokataSamitiNagad { get; set; }

        public string ShramDanRakam { get; set; }

        public string  JammaRakam { get; set; }

        public string HallSammaKoKhracha { get; set; }

        public int TotalPopulation { get; set; }

        public bool isCompleted { get; set; }
        //End
    }
}