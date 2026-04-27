using Planning.Areas.Admin.Models.PlaningEntryViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.BhuktaniViewModel
{
    public class BhuktaniViewModel
    {
        public int Bhuktani_Id { get; set; }
        public int PlanningEntry_Id { get; set; }
        //Payment type
        public int BhuktaniPrakarId { get; set; }
        public string BhuktaniPrakar { get; set; }
        public string BhuktaniDate { get; set; }
        public int FiscalYearId { get; set; }
        public string FiscalYear { get; set; }
        public bool Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }  
        public DateTime UpdatedDate { get; set; }
        public int UpdatedBy { get; set; }
        public int DeletedBy { get; set; }
        public DateTime DeletedDate { get; set; }
        public string BhuktaniAmount { get; set; }
        public string TaxAmount { get; set; }
        public string ActualBhuktaniAmount { get; set; }
        public string TechnicalAssessmenet { get; set; }
        public string AnyaRaya { get; set; }
        public string checkBank { get; set; }
        public string BankName { get; set; }
        public string ChequeNumber { get; set; }
        public string ReceivedBy { get; set; }
        public string ContactReceiver { get; set; }
        public List<BhuktaniViewModel> BhuktaniBankDetailList { get; set; }
        public List<BhuktaniViewModel> BhuktaniViewModelList { get; set; }
        public List<BhuktaniViewModel> BhuktaniEditViewModelList { get; set; }
        public List<PlanningEntryViewModel> PlanningEntryViewModelList { get; set; }
        public List<PlanningEntryKarkati> PlanningEntryKarkatiList { get; set; }
        public List<PlanningBhuktaniKatti> PlanningBhuktaniKattiList { get; set; }
        //Bhuktani Document
        public string fileLocation { get; set; } 
        public IEnumerable<HttpPostedFileBase> fileDocument { get; set; }   
        public string fileDetail { get; set;}
        public Guid? fileGuid { get; set;}
        public int BhuktaniDocumentId { get; set; }
        public List<BhuktaniViewModel> BhuktaniDocumentList { get; set; }
        //Additional Source
        public int AdditionalSourceId { get; set; }
        public int ProjectAdditionalSourceId { get; set; }
        public string AdditionalSourceName { get; set; }
        public string SourceAmount { get; set; }
        public bool AdditionalSourceStatus { get; set; }
        public List<BhuktaniViewModel> BhuktaniAdditionalSourceList { get; set; }

        public string NapaBiniyojit { get; set;}
        public string EstimateAmount { get; set; }
        public string KharchaRakam { get; set; }
        public string BudgetName { get; set; }
        public string BudgetTitleNo { get; set; }
        public string SubBudgetName { get; set; }
        public string SubBudgetTitleNo { get; set; }
        public int UpabhoktaSamitiId { get; set; }
        public string UpabhoktaSamitiName { get; set; }
        public string planningType { get; set; }

        public int? member { get; set; }
        public string signatureDate { get; set; }

        //ORGANIZATION SETUP
        public int Organization_Setup_Id { get; set; }
        public string Organization_Name { get; set; }
        public string Organization_Type { get; set; }
        public string District_Name { get; set; }
        public string State_Country { get; set; }
        public List<BhuktaniViewModel> OrganizationSetupList { get; set; }

        public int BhuktaniDetails_Id { get; set; }
        public int Karkatti_Id { get; set; }
        public string KarkattiAmount { get; set; }
        public double? KarkattiPercent { get; set; }
        public string SwikritRakam { get; set; }
        public string PlanningYojanaName { get; set;}

        public string  KamKoMulanakan { get; set; }

        public string stardate { get; set; }
        public string enddat { get; set; }

    }
    public class PlanningBhuktaniKatti
    {
        public int Karkatti_Id { get; set; }
        public string KarkattiAmount { get; set; }
        public double? KarkattiPercent { get; set; }
    }
    public class PlanningEntryKarkati
    {
        public int PlanningEntryKarkati_Id { get; set; }
        public int Karkati_Id { get; set; }
        public string TaxName { get; set; }
        public string TaxPercentage { get; set; }
        public string TaxableAmount { get; set; }
        public string TaxAmount { get; set;}
        public bool status { get; set; }
        public bool isActive { get; set;}
        public int PlanningEntry_Id { get; set;}
    }
}