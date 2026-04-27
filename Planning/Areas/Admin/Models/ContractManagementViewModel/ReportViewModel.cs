using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Windows.Documents;
using System.Xml.Linq;
using Planning.Areas.Admin.Models;

namespace Planning.Areas.Admin.Models.ContractManagementViewModel
{
    public class ReportViewModel
    {
      
        //contract
        public int ContractId { get; set; }
        [Display(Name = "आर्थिक बर्ष")]
        public Nullable<int> FiscalYearId { get; set; }
        [Display(Name = "योजनाको नाम")]
        public int ProjectId { get; set; }
        [Display(Name = "योजनाको रकम")]
        public string ContractPerson { get; set; }
        [Display(Name = " ठेक्का नम्बर")]
        public string ThekkaNumber { get; set; }
        [Display(Name = "बोलपत्र आव्हान मिति")]
        public string BolpatraDate { get; set; }
        [Display(Name = "सम्झौता मिति")]
        public string ContractDate { get; set; }
        [Display(Name = "योजनाको रकम")]
        [Required]
        public string EstimatedAmount { get; set; }
        [Display(Name = "रहोबर")]
        public string Rahobar { get; set; }
        [Display(Name = "सम्झौता रकम")]
        public string ContractAmt { get; set; }
        [Display(Name = "वडा नं")]
        public int? WardId { get; set; }
        [Display(Name = "प्रदेश")]
        public int? StateId { get; set; }
        [Display(Name = "जिल्ला")]
        public int? DistrictId { get; set; }
        [Display(Name = "स्थानिय पालिका")]
        public int? PalikaId { get; set; }
        public string ProjectName { get; set; }
        public string ConsultantName { get; set; }
        public string WardName { get; set; }
        public string State‍Name { get; set; }
        public string DistrictName { get; set; }
        public string PalikaName { get; set; }
        public List <ContractViewModel> ContractList { get; set; }
        //Milestone
        public List<MilestoneViewModel> MilestoneList { get; set; }
        //LegalComplaint
        public List<LegalComplaintViewModel> LegalComplaintList { get; set; }
        //Consultants view Model
        
        public string ConsultantNameNepali { get; set; }
        [Display(Name = "Consultant")]
        public string ConsultantNameEng { get; set; }
        [RegularExpression("^\\d{10}$", ErrorMessage = "Phone Number Must be 10 Numbers")]
        [Display(Name = "सम्पर्क नम्बर")]
        public string conContactNumber { get; set; }
        [Display(Name = "ई-मेल")]
        public string conEmail { get; set; }
        [Display(Name = "मुख्य व्यक्तिको नाम")]
        public string conMainPerson { get; set; }
        [Display(Name = "मुख्य व्यक्तिको सम्पर्क नम्बर")]
        public string conMainPersonPhoneNumber { get; set; }
        [Display(Name = "मुख्य व्यक्तिको ई-मेल")]
        public string conMainPersonEmail { get; set; }
        [Display(Name = "ठेगाना")]
        public string conAddress { get; set; }
        [Display(Name = "स्थायी लेखा नम्बर")]
        public string conOffice_Pan_Number { get; set; }
        [Display(Name = "कम्पनी दर्ता नम्बर")]
        public string conRegistration_Number { get; set; }
        [Display(Name = "कम्पनी दर्ता मिति")]
        public string conRegistration_Date { get; set; }
        [Display(Name = "कार्यालयको फोन नम्बर")]
        public string conOffice_Phone { get; set; }
        [Display(Name = "VAT समाप्त हुने मिति")]
        public string conVatEndDate { get; set; }
        [Display(Name = "इजाजत नम्बर")]
        public string conEjajatNumber { get; set; }
        [Display(Name = "इजाजत वर्ग")]
        public string conEjajatType { get; set; }
        public List<ConsultantViewModel> ConsultantList { get; set; }        
        public List<ContractBhuktaniViewModel> ContractBhuktaniList { get; set; }
        //Insurance      
        public List<InsuranceViewModel> InsuranceList { get; set; }
        //Meeting        
        public List<MeetingViewModel> MeetingList { get; set; }
        //Bank Guarantee
        public List <BankGuaranteeViewModel> BankGauranteeList { get; set; }
        //Variation 
        public List <VariationViewModel> VariationList { get; set; }

        public List<ReportViewModel> ReportList { get; set; } = new List<ReportViewModel>();

    }
}
