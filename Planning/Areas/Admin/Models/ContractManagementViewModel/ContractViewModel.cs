using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Models.ContractManagementViewModel
{
    public class ContractTab1ViewModel
    {
        public int Id { get; set; }
        [Display(Name = "आर्थिक बर्ष")]
        public Nullable<int> FiscalYearId { get; set; }
        [Display(Name = "योजनाको नाम")]
        public int ProjectId { get; set; }
        [Required]
        [Display(Name = "लागत रकम")]
        public string EstimatedAmount { get; set; }
        [Display(Name = " ठेक्का नम्बर")]
        public string ThekkaNumber { get; set; }
        [Display(Name = "बोलपत्र आव्हान मिति")]
        public string BolpatraDate { get; set; }
        [Display(Name = "सम्झौता मिति")]
        public string ContractDate { get; set; }
        [Display(Name = "सम्झौता रकम VAT बाहेक")]
        public string ContractAmt { get; set; }
        [Display(Name = "सम्झौता मिति (ENG)")]
        public Nullable<System.DateTime> ContractDataEng { get; set; }
        [Display(Name = "सम्झौता गर्न आउने ब्यक्तिको नाम")]
        public string ContractPerson { get; set; }
        [Display(Name = "रहोबर")]
        public string Rahobar { get; set; }
        [Display(Name = "वडा नं")]
        public Nullable<int> WardId { get; set; }
        [Display(Name = "प्रदेश")]
        public Nullable<int> StateId { get; set; }
        [Display(Name = "जिल्ला")]
        public Nullable<int> DistrictId { get; set; }
        [Display(Name = "स्थानिय पालिका")]
        public Nullable<int> PalikaId { get; set; }
        [Display(Name = "योजनाको ठेगाना")]
        public string ProjectAddress { get; set; }
        [Display(Name = "सम्झौता नं.")]
        public string SamjhautaNo { get; set; }
        [Display(Name = "योजनाको सुरु मिति")]
        public string ProjectStartDate { get; set; }
        [Display(Name = "योजनाको अन्तिम मिति")]
        public Nullable<System.DateTime> ProjectStartDateEng { get; set; }
        [Display(Name = "आयोजना सम्पन्न मिति")]
        public string ProjectEndDate { get; set; }
        [Display(Name = "PS रकम")]
        public string PsAmount { get; set; }
        public string VAT { get; set; }
        public Nullable<System.DateTime> ProjectEndDateEng { get; set; }
        public List<int> ConIds { get; set; } = new List<int>();
        public string Employeer { get; set; }
        public string Contractor { get; set; }
        [Required]
        [Display(Name = "ठेक्काको प्रकार")]
        public Nullable<int> ThekkaTypeId { get; set; }
        public string ThekkaTypeName { get; set; }

        public ContractEmployeeViewModel ContractEmployees { get; set; } = new ContractEmployeeViewModel();
    }



    public class ContractViewModel
    {
        public int Id { get; set; }
        [Display(Name = "आर्थिक बर्ष")]
        public Nullable<int> FiscalYearId { get; set; }
        [Display(Name = "बोलपत्र दाता")]
        public Nullable<int> ConsultantId { get; set; }
        [Display(Name = "योजनाको नाम")]
        public int ProjectId { get; set; }
        [Display(Name = "सम्झौता गर्न आउने ब्यक्तिको नाम")]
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
        public string WardName { get; set; }
        public string State‍Name { get; set; }
        public string DistrictName { get; set; }
        public string PalikaName { get; set; }
        public string ProjectAddress { get; set; }
        public bool IsDeleted { get; set; }
        [Display(Name = "बोलपत्र दाता")]
        public List<Consultant> ConsultantList { get; set; }
        [Display(Name = "आर्थिक बर्ष")]
        public virtual FiscalYearRecord FiscalYearRecord { get; set; }
        public string ProjectName { get; set; }
        [Display(Name = "योजनाको सुरु मिति")]
        public string ProjectStartDate { get; set; }
        [Display(Name = "योजनाको सम्पन्न मिति")]
        public string ProjectEndDate { get; set; }
        public string SamjhautaNo { get; set; }
        public bool IsCompleted { get; set; }
        [Display(Name = "PS रकम")]
        public string PsAmount { get; set; }
        public string VAT { get; set; }

        public string Employeer { get; set; }
        public string Contractor { get; set; }
        public Nullable<System.DateTime> ProjectStartDateEng { get; set; }
        public Nullable<System.DateTime> ProjectEndDateEng { get; set; }
        public string FiscalYearName { get; set; }
        [Display(Name = "ठेक्काको प्रकार")]
        public Nullable<int> ThekkaTypeId { get; set; }
        public string ThekkaTypeName { get; set; }

        public EmployeeViewModel Tayargarne { get; set; } = new EmployeeViewModel();
        public EmployeeViewModel JanchGarne { get; set; } = new EmployeeViewModel();
        public EmployeeViewModel PeshGarne { get; set; } = new EmployeeViewModel();
        public EmployeeViewModel SifarishGarne { get; set; } = new EmployeeViewModel();
        public EmployeeViewModel SwikritGarne { get; set; } = new EmployeeViewModel();

        public List<Karkati> Karkatis { get; set; } = new List<Karkati>();

        public List<ContractViewModel> ContractList { get; set; } = new List<ContractViewModel>();

        public IEnumerable<int> ConIds { get; set; }
        public IEnumerable<string> ConsultantName { get; set; }
        public List<ConsultantViewModel> ConList { get; set; }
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
        public List<BankGuaranteeViewModel> Bank_guarantee_List { get; set; } = new List<BankGuaranteeViewModel>();
        public List<MilestoneViewModel> MilestoneList { get; set; } = new List<MilestoneViewModel>();
        public List<LegalComplaintViewModel> LegalComplaintList { get; set; } = new List<LegalComplaintViewModel>();
        public YojanaSetupViewModel YojanDetails { get; set; } = new YojanaSetupViewModel();
        public BidSecurityViewModel BidSecurities { get; set; } = new BidSecurityViewModel();
        public ConsultantViewModel Consultants { get; set; } = new ConsultantViewModel();
        public ContractThapDateViewModel ThapDates { get; set; } = new ContractThapDateViewModel();
        public List<ContractThapDateViewModel> ThapDateList { get; set; } = new List<ContractThapDateViewModel>();
        public List<InsuranceViewModel> insuranceList { get; set; } = new List<InsuranceViewModel>();
        public List<VariationDetailViewModel> VariationList { get; set; } = new List<VariationDetailViewModel>();
        public List<ContractBhuktaniViewModel> ContractBhuktaniList { get; set; } = new List<ContractBhuktaniViewModel>();
        public List<ContractDocViewModel> ContractDocList { get; set; } = new List<ContractDocViewModel>();
    }

    public class ContractMilestoneViewModel
    {
        public List<MilestoneViewModel> MilestoneList { get; set; } = new List<MilestoneViewModel>();
    }

    public class EmployeeViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int PostId { get; set; }
        [NotMapped]
        public string Post { get; set; }
    }

    public class MilestoneViewModel
    {
        public int Id { get; set; }

        public int? ContractId { get; set; }

        public int ConsultantId { get; set; }
        [Display(Name = "नाम")]
        public string Name { get; set; }
        [Display(Name = "विवरण")]
        public string Discription { get; set; }
        [Display(Name = "मिति")]
        public string DeliveryDate { get; set; }
        [Display(Name = "कैफियत")]
        public string Remarks { get; set; }
        [Display(Name = "फाइल")]
        public string FilePath { get; set; }
        public HttpPostedFileBase MileStoneFile { get; set; }
        public List<MilestoneViewModel> MilestoneList { get; set; } = new List<MilestoneViewModel>();
        public int count { get; set; }
    }

    public class LegalComplaintViewModel
    {
        public int Id { get; set; }
        public int ContractId { get; set; }
        [Display(Name = "कानुनि गुनासोहरु")]
        public string Discription { get; set; }
        public List<MilestoneViewModel> LegalComplaintList { get; set; } = new List<MilestoneViewModel>();
    }

    public class ContractThapDateViewModel
    {
        public int Id { get; set; }
        public int ContractId { get; set; }
        [Display(Name = "थप मिति")]
        public string ThapDate { get; set; }
        [Display(Name = "थप मिति(Eng)")]
        public System.DateTime ThapDateEng { get; set; }
        [Display(Name = "कैफियत")]
        public string Remarks { get; set; }
        [Display(Name = "निर्णय मिति")]
        public string NirnayDate { get; set; }
        [Display(Name = "निर्णय मिति(Eng)")]
        public Nullable<System.DateTime> NirnayDateEng { get; set; }
        [Display(Name = "निर्णय गर्ने अधिकारी")]
        public string NirnayAdikari { get; set; }
        public string ContractName { get; set; }
        public Nullable<bool> IsCompleted { get; set; }

    }
    public class VariationDetailViewModel
    {
        public int Id { get; set; }
        public int ContractId { get; set; }
        [Display(Name = "VO प्रतिसत")]
        public string VariationNumber { get; set; }
        [Display(Name = "VO पछि कायम भएको सम्झौता रकम")]
        public string ContractAmt { get; set; }
        [Display(Name = "VO कायम भएको रकम")]
        public string Amount { get; set; }
        [Display(Name = "VO कायम भएको मिति")]
        public string VoDate { get; set; }
        [Display(Name = "voको मिति(अंग्रेजीमा)")]
        public Nullable<System.DateTime> VoDateEng { get; set; }
        [Display(Name = "कैफियत")]
        public string Remarks { get; set; }
        [Display(Name = "VO पछि आयोजना सम्पन्न मिति")]
        public string SamjhautaEndDate { get; set; }
        [Display(Name = "VO पछि आयोजना सम्पन्न मिति(अंग्रेजीमा)")]
        public Nullable<System.DateTime> SamjhautaEndDateEng { get; set; }
        public string ContractName { get; set; }
    }

    public class BodharthForReportListViewModel
    {
        public int YojanId { get; set; }
        public string ReportId { get; set; }
        public List<BodharthForReportViewModel> BodharthForReportList { get; set; } = new List<BodharthForReportViewModel>();
    }
    public class BodharthForReportViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class ContractDocViewModel
    {
        public int Id { get; set; }
        public int ContractId { get; set; }
        [Display(Name = "कागजातका प्रकार")]
        public int DocTypeId { get; set; }
        [Display(Name = "कागजात अपलोड गर्नुहोस")]
        public string Docs { get; set; }
        public HttpPostedFileBase DocsFile { get; set; }

        [NotMapped]
        public string ContractName { get; set; }
        [NotMapped]
        public string DocsTypeName { get; set; }
    }

    public class ContractEmployeeViewModel
    {
        public int ContractId { get; set; }
        [Display(Name = "पद")]
        public Nullable<int> TayargarnePostId { get; set; }
        [Display(Name = "नामः")]
        public Nullable<int> TayargarneEmployeeId { get; set; }
        [Display(Name = "पद")]
        public Nullable<int> JanchGarnePostId { get; set; }
        [Display(Name = "नामः")]
        public Nullable<int> JanchGarneEmployeeId { get; set; }
        [Display(Name = "पद")]
        public Nullable<int> PeshGarnePostId { get; set; }
        [Display(Name = "नामः")]
        public Nullable<int> PeshGarneEmployeeId { get; set; }
        [Display(Name = "पद")]
        public Nullable<int> SifarishGarnePostId { get; set; }
        [Display(Name = "नामः")]
        public Nullable<int> SifarishGarneEmployeeId { get; set; }
        [Display(Name = "पद")]
        public Nullable<int> SwikritGarnePostId { get; set; }
        [Display(Name = "नामः")]
        public Nullable<int> SwikritGarneEmployeeId { get; set; }
    }

}