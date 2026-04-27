using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.SetupViewModel;
using System.ComponentModel.DataAnnotations;
using Planning.Areas.Admin.Models.ContractManagementViewModel;

namespace Planning.Areas.Admin.Models.ProjectsSetupViewModel
{
    public class ProjectsSetupViewModel
    {
        //For Project_Contract_BasicInfo
        public int Project_Contract_BasicInfo_Id { get; set; }
        [Display(Name = "बोलपत्र दाताको नाम")]
        public Nullable<int> Planning_Entry_Id { get; set; }
        [Display(Name = "संगठन विवरण")]
        public Nullable<int> Organization_Detail_Id { get; set; }
        [Display(Name = "टेन्डरको प्रकार")]
        public Nullable<int> Contract_Type_Id { get; set; }
        [Display(Name = "सम्झौता मिति")]
        // [DataType(DataType.Date)]
        public string Start_Date { get; set; }
        [Display(Name = "सम्झौता अन्त्य मिति")]
       // [DataType(DataType.Date)]
        public string End_Date { get; set; }
        [Display(Name = "सम्झौताको नाम (नेपाली)")]
        public string Contract_Name_Nepali { get; set; }
        [Display(Name = "Contract Name English")]
        public string Contract_Name_English { get; set; }
        [Display(Name = "टेन्डर नम्बर")]
        public string Contract_Number { get; set; }
        [Display(Name = "स्थिति")]
        public bool Status { get; set; }
        public string Organization_Repesentative_Post { get; set; }
        [Display(Name = "संगठन प्रतिनिधि नाम")]
        public string Organization_representative_Name { get; set; }
        [Display(Name = "संगठन प्रतिनिधि ठेगाना")]
        public string Organization_representative_address { get; set; }
        [Display(Name = "आयोजना संचालन सम्बन्धि अनुभव ")]
        public string Organization_ProjectExperience { get; set; }
        public Nullable<int> Consultant_Id { get; set; }


        //For Project_Contract_Financial_ID
        public int Project_Contract_Financial_ID { get; set; }
        [Display(Name = "भुक्तानी प्रकार")]
        public Nullable<int> Payment_Type_Id { get; set; }
        [Display(Name = "रकम")]
        public string Amount_In_Figure { get; set; }
        [Display(Name = "योजना रकम")]
        public string Contract_Amount { get; set; }
        public string PlanningEntryName { get; set; }
        public string PaymentTypeName { get; set; }
        [Display(Name = "स्थिति")]
        public bool FinancialStatus { get; set; }
        public int UpdatedBy { get; set; }
        public int CreatedBy { get; set; }


        //For Project_Technical
        public int Project_Technical_ID { get; set; }
        [Display(Name = "अन्त्य मिति")]
       // [DataType(DataType.Date)]
        public string EndDate { get; set; }
        public string DatePick { get; set; }
        [Display(Name = "भार")]
        public string Weightage { get; set; }
        [Display(Name = "परिमाण")]
        public decimal? Quantity { get; set; }
        [Display(Name = "स्थिति")]
        public bool TechnicalStatus { get; set; }

        //SourceList
        public int PlanningSourceApprovalId { get; set; }
        public int PlanningEntryId { get; set; }
        public int SourceId { get; set; }
        [Display(Name = "स्रोत ")]
        public int SourceTypeId { get; set; }
        [Display(Name = "ऋण/अनुदान")]
        public int LoanGrantId { get; set; }
        [Display(Name = "शसर्त/निशर्त")]
        public int DemandNoDemandId { get; set; }
        [Display(Name = "रकम")]
        [DisplayFormat(DataFormatString = "{0:0.##}", ApplyFormatInEditMode = true)]
        public decimal Amount { get; set; }
        public int FiscalYearRecordId { get; set; }

        //For KaryakramList
        public int KaryakramId { get; set; }
        [Display(Name = "कार्यक्रम")]
        public string KaryakramName { get; set; }
        public DateTime? DeletedDate { get; set; }

        //For PlanningEntry
        public bool IsContractAwarded { get; set; }
        public DateTime ContractAwardedDate { get; set; }
        public int PlanningEntryBausiNoId { get; set; }

        //For BudgetEntry
        public int Budget_Entry_Id { get; set; }
        public int Budget_Entry_Source_Detail_Id { get; set; }
        public int Source_Sub_Type_Id { get; set; }
        public string BausiNumber { get; set; }
        public string SubBudgetName { get; set; }
        public int Sub_Budget_Id { get; set; }
        public int ProjectContractFinancialSourceDetailId { get; set; }

        //Kista Bibaran
        public string Kista_Kram { get; set; }
        public string Payment_Date { get; set; }
        public decimal? Kista_Rakam { get; set; }
        public decimal? Peski_Bhuktani { get; set; }
        public string Sarta { get; set; }
        public string Remarks { get; set; }

        //added
        public Nullable<System.Int32> Type { get; set; }
        //for taxes
        public int PlaningKarkati_id { get; set; }
        public int Karkati_Id { get; set; }
        [Display(Name = "कर कट्टी")]
        public string karkatiname { get; set; }
        [Display(Name = "प्रतिशत")]
        public string Karkatipercntage { get; set; }
        [Display(Name = "कुल राशि")]
        public string taxableamount { get; set; }
        [Display(Name = "कर कट्टी रकम ")]

        public string taxamount { get; set; }
        public string conti { get; set; }
        public string contipercentage { get; set; }
        public int AmtAftertax { get; set; }

        public string kaarkatipercentagenepali { get; set; }
        public string taxamountnepali { get; set; }
        public string  taxableamounteng { get; set; }
        
               [Display(Name = "स्थिति")]
        public bool taxStatus { get; set; }
        public bool taxIsactive { get; set; }

        public string TaxRemainingAount { get; set; }
        //for shratha member
        public int SharthaMember_id { get; set; }
        public Nullable<int> Shratha_id { get; set; }
        public string MniciaplityMemberName { get; set; }
        public string MniciaplityMemberPost { get; set; }
        public string MniciaplitySignatureDate { get; set; }
        public string OrganiztionMemberPrrsidientName { get; set; }
        public string OrganizationSignatureDate { get; set; }
        public string OrganizationSecretaryName { get; set; }
        public string Organizationrohar { get; set; }

        //for additional source

        public int Project_additional_source_Id { get; set; }
        [Display(Name = "अतिरिक्त स्रोतको नाम")]
        public Nullable<int> additional_SourceId { get; set; }
        [Display(Name = "कुल रकम")]
        public string AdditionnalTotaoAmount { get; set; }
        [Display(Name = "रकम")]
        public string AdditionalAmount { get; set; }
        public Nullable<int> AdditionalSourceStatus { get; set; }

        public string billdoorhazirRakam { get; set; }

        //added
        //for report
        [Display(Name = "कार्यक्षेत्र")]
        public int WorkArea { get; set; }
        [Display(Name = "योजना")]
        public int palnning { get; set; }
        [Display(Name = "कार्यक्रम")]
        public int KaryekamID { get; set; }
        [Display(Name = "बजेट")]
        public int KhrachaBudgectID { get; set; }
        public string KhrachaCode { get; set; }

 
        [Display(Name = "उप बजेट")]
        public int KhrachaSubBudgectID { get; set; }
        [Display(Name = "चालु/पुंजी")]
        public int Chalupungi { get; set; }
        [Display(Name = "प्रदेश")]
        public int stateid { get; set; }
        [Display(Name = "जिल्ला")]
        public int districtid { get; set; }
        [Display(Name = "नगरपालिका")]
        public int miuncipality { get; set; }
        [Display(Name = "वार्ड")]
        public int WardID { get; set; }
        [Display(Name = "KhrachaSourceID")]
        public int KhrachaSourceID { get; set; }
        [Display(Name = "KhrachaSubSourceID")]
        public int KhrachaSubSourceID { get; set; }
        [Display(Name = "KhrachaSourcetype")]
        public int KhrachaSourcetype { get; set; }
        [Display(Name = "योजना अनुमानित रकम")]
        public string PlanningEntryAnumanitAmount { get; set; }
        [Display(Name = "टिप्पणीहरू")]
        public string tipanni { get; set; }
        [Display(Name = "स्तरीय")]
        public string PlaningEntTypess { get; set; }
        public int KhrachaId { get; set; }
        public string KhrachaAmout { get; set; }
        public List<ProjectsSetupViewModel> KhrachaSourceList { get; set; }
        //benifiries

        public int ProjectEntryBeneficiariesDetailId { get; set; }
        public int Beneficiaries_Group_Id { get; set; }
        [Display(Name = "घरधुरी")]
        public int GharDhuri { get; set; }
        [Display(Name = "पुरुष")]
        public int TotalMale { get; set; }
        [Display(Name = "महिला")]
        public int TotalFemale { get; set; }
        [Display(Name = "जनसंख्या")]
        public int TotalPopulation { get; set; }
        public List<ProjectsSetupViewModel> benificireslist { get; set; }
        //

        //ended 
        public List<ProjectsSetupViewModel> SourceList { get; set; }
        public List<ProjectsSetupViewModel> AllSourceList { get; set; }
        public List<ProjectsSetupViewModel> AllSourceListForBUNo { get; set; }


        public List<ProjectsSetupViewModel> KaryakramList { get; set; }
        public List<ProjectsSetupViewModel> ProjectTechnicalKaryakramList { get; set; }

        public List<ProjectsSetupViewModel> NewProjectTechnicalKaryakramList { get; set; }

        public List<ProjectsSetupViewModel> ProjectsSetupViewModelList { get; set; }
        public List<ProjectsSetupViewModel> ProjectContractBasicInfoViewModelList { get; set; }
        public List<ProjectsSetupViewModel> ProjectContractFinancialViewModelList { get; set; }
        public List<ProjectsSetupViewModel> ProjectTechnicalViewModelList { get; set; }

        public List<ProjectsSetupViewModel> BudgetSourceList { get; set; }
        public List<ProjectsSetupViewModel> ProjectContractFinancialSourceAmountList { get; set; }


        public List<ProjectsSetupViewModel> ProjectContractFinancialViewModelList1 { get; set; }
        public List<ProjectsSetupViewModel> ProjectContractFinancialViewModelList2 { get; set; }
        public List<ProjectsSetupViewModel> ProjectContractFinancialViewModelList3 { get; set; }
        public List<ProjectsSetupViewModel> ProjectContractFinancialViewModelList4 { get; set; }

        //added list for karkati
        public List<ProjectsSetupViewModel> karkatiViewModelList { get; set; }
        public List<ProjectsSetupViewModel> ProjectEntry_karkatiViewModelList { get; set; }
        public List<ProjectsSetupViewModel> ProjectEntry_Additional_SourceViewModelList { get; set; }
        public List<ProjectsSetupViewModel> ProjectEntry_WardlList { get; set; }

        public int Organization_Setup_Id { get; set; }
        public string Organization_Name { get; set; }
        public string Organization_Type { get; set; }
        public string District_Name { get; set; }
        public string State_Country { get; set; }
        public List<ProjectsSetupViewModel> OrganizationHeaderList { get; set; }
        //for estimated budget
        public decimal EstimatedBudget { get; set; }
        public string  organizationHeadName { get; set; }
        [DisplayFormat(DataFormatString = "{0:0.##}", ApplyFormatInEditMode = true)]
        public string ShramDanRakam { get; set; }
        [DisplayFormat(DataFormatString = "{0:0.##}", ApplyFormatInEditMode = true)]

        public decimal ShramDanRakamPercentage { get; set; }
        [DisplayFormat(DataFormatString = "{0:0.##}", ApplyFormatInEditMode = true)]
        public string upabhoktaRakam { get; set; }
        [DisplayFormat(DataFormatString = "{0:0.##}", ApplyFormatInEditMode = true)]
        public decimal upabhoktaRakamPerecntage { get; set; }

        [DisplayFormat(DataFormatString = "{0:0.##}", ApplyFormatInEditMode = true)]
        public decimal TotalKhrachaPercentage { get; set; }

        public string karydeshdate { get; set; }

        public int budgetId { get; set; }
        public int SubBudgetId { get; set; }


        public decimal TotalKhracha { get; set; }

        public string HallSammaKoKhracha { get; set; }
        public string BhuktaniAmountLeft { get; set; }

        public string  ExtendedDate { get; set; }


        //forBankGurentee
        public string Bank_guarantee_Name { get; set; }
        
        public string FromDate { get; set; }
        public string Todate { get; set; }
        public string IssueDate { get; set; }
        public List<BankGuaranteeViewModel> Bank_guarantee_List { get; set; } = new List<BankGuaranteeViewModel>();
        //Ended Bank Gaurantee



        //     

        //for karyadesh
        public bool? isverified { get; set; }
        // 

        //for organizationHeader

        //
        //for cutiengis
        public string  cutiengies { get; set; }
        //ended

        public Organization_Detail_SetUpViewModel2 objOrganization_Detail_SetUpViewModel { get; set; }
        public List<Organization_Detail_SetUpViewModel2> Organization_Detail_SetUpViewModel { get; set; }

        public ProjectsSetupViewModel()
        {
            objOrganization_Detail_SetUpViewModel = new Organization_Detail_SetUpViewModel2();
            Organization_Detail_SetUpViewModel = new List<Organization_Detail_SetUpViewModel2>();
            WastugatAnudanDetailsList = new List<Planning_Entry_WastugatAnudanDetailsViewModel>();
            // SadashyaSamitiList=new List<Organization_Detail_SetUpViewModel>();
        }

        //for bhuktaniKarkati
        public int BhuktaniType { get; set; }
        public string BhuktaniAmount { get; set; }

        public string ActualBhuktaniAmount { get; set; }

        public string Bhuktanicontengencies { get; set; }
        public string BhuktaniAgrimKarRakam { get; set; }
        public string BhuktaniBahalKarRakam { get; set; }
        public string BhuktaniMaramrSamarRakam { get; set; }
        public string KamKoMuleankan { get; set; }

        public string NikashaRakam { get; set; }

        //end

        // new requirement 
        public List<Planning_Entry_WastugatAnudanDetailsViewModel> WastugatAnudanDetailsList{ get; set; }

    }

    public class Organization_Detail_SetUpViewModel2
    {
        public int Organization_Detail_Id { get; set; }
        [Display(Name = "संगठनको प्रकार")]
        public int Organization_Type_Id { get; set; }
        [Display(Name = "संगठनको नाम (अङ्ग्रेजि) ")]
        public string Organization_Name_English { get; set; }
        [Display(Name = "संगठनको नाम (नेपाली) ")]
        public string Organization_Name_Nepali { get; set; }
        [Display(Name = "दर्ता नम्बर")]
        public string Registration_Number { get; set; }
        [Display(Name = "दर्ता मिति")]
        public string Registration_Date { get; set; }
        [Display(Name = "संगठन अनुमोदित एजेन्सी ")]
        public string Organization_Approved_Agency { get; set; }
        [Display(Name = "कार्यालयको फोन ")]
        public Nullable<int> Office_Phone { get; set; }
        [Display(Name = "कार्यालयको इमेल ")]
        public string Office_Email { get; set; }
        [Display(Name = "फैक्स नम्बर ")]
        public string Office_Fax { get; set; }
        [Display(Name = "प्यान नम्बर ")]
        public string Office_Pan_Number { get; set; }
        [Display(Name = "वेब ठेगाना ")]
        public string WebAddress { get; set; }
        [Display(Name = "सम्पर्क व्यक्तिको नाम ")]
        public string Contact_Person_Name { get; set; }
        [Display(Name = "सम्पर्क व्यक्तिको नम्बर")]
        public Nullable<int> Contact_Person_Number { get; set; }
        [Display(Name = "सम्पर्क व्यक्तिको फाेन  ")]
        public Nullable<int> Contact_Person_Phone { get; set; }
        [Display(Name = "राज्य ")]
        public Nullable<int> Organization_State_Id { get; set; }
        [Display(Name = "जिल्ला ")]
        public Nullable<int> Organization_District_Id { get; set; }
        [Display(Name = "नगरपालिका")]
        public int? Organization_Municipality_Id { get; set; }
        [Display(Name = " वार्ड")]
        public Nullable<int> Organization_Ward_Id { get; set; }

        [Display(Name = "समिति गठन गर्दा उपस्थित लाभान्वितको संख्या")]
        public string Absent_beneficiaries { get; set; }

        public string Remarks { get; set; }

        [Display(Name = "समिति गठन गर्दा अनुपस्थित लाभान्वितको संख्याः")]
        public string Present_beneficiaries { get; set; }
        public string Gathan_Process { get; set; }
        public string Adhachyata { get; set; }
        public string Address { get; set; }
        public Nullable<int> PresentTotal { get; set; }
        [Display(Name = "स्थिति ")]
        public bool Status { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }
        public Nullable<int> DeletedBy { get; set; }
        public Nullable<int> UpDatedBy { get; set; }
        public Nullable<System.DateTime> UpDatedDate { get; set; }
        [Display(Name = "संगठन प्रकार")]
        public string Organizatin_Type_Name { get; set; }

        public int OrgTypeId { get; set; }
        public int? MemberDesignition { get; set; }

        public List<Organization_Detail_SetUpViewModel2> Organization_Detail_SetUpViewModelList { get; set; }

        public Organization_Member_DetailViewModel objOrganization_Member_DetailViewModel { get; set; }

        public List<Organization_Detail_SetUpViewModel2> SadashyaSamitiList { get; set; }

      
        // public string Address { get; set; }
        public string JariJilla { get; set; }
        public string JariMiti { get; set; }
        public string Citizenship_No { get; set; }
        public bool khataStatus { get; set; }

        #region member

        public int mOrganization_Member_Detail_Id { get; set; }
        public Nullable<int> mOrganization_Detail_Id { get; set; }
        [Display(Name = "संगठनको सदस्यको नाम (नेपालि) ")]
        public string mOrganization_Member_Name_Nepali { get; set; }
        [Display(Name = "संगठनको सदस्यको नाम (अङ्ग्रेजि)")]
        public string mOrganization_Member_Name_English { get; set; }
        [Display(Name = "नागरिकता नम्बर ")]
        public string mCitizenship_No { get; set; }
        [Display(Name = "लिङ्ग")]
        public Nullable<int> mGender { get; set; }
        [Display(Name = " पति/बुबा")]
        public string mFather_Husband_Name { get; set; }
        [Display(Name = "बाजे ")]
        public string mGrandFather_Name { get; set; }
        [Display(Name = "स्थिति")]
        public bool mStatus { get; set; }
        public Nullable<int> mCreatedBy { get; set; }
        public Nullable<System.DateTime> mCreatedDate { get; set; }
        public Nullable<int> mUpdatedBy { get; set; }
        public Nullable<System.DateTime> mUpdatedDate { get; set; }
        public Nullable<int> mDeletedBy { get; set; }
        public Nullable<System.DateTime> mDeletedDate { get; set; }
        #endregion

        public string Organiation_Type_Name_Nepali { get; set; }
        public string Organization_Type_Code { get; set; }

        //Organization_Upabhokta_Member
        public int Organization_Upabhokta_Member_List_Id { get; set; }
        public string Padadhikari_Name { get; set; }
        public Nullable<int> Gender { get; set; }
        public Nullable<int> Position { get; set; }
        public string Father_Husband_Name { get; set; }
        public string Grand_Father_Name { get; set; }
        public string Mobile_No { get; set; }

   


        public Organization_Detail_SetUpViewModel2()
        {
            objOrganization_Member_DetailViewModel = new Organization_Member_DetailViewModel();
            Organization_Detail_SetUpViewModelList = new List<Organization_Detail_SetUpViewModel2>();
            // SadashyaSamitiList=new List<Organization_Detail_SetUpViewModel>();
        }
        public List<Organization_Member_DetailViewModel> Organization_Member_DetailViewModelList { get; set; }

        public List<Organization_Detail_SetUpViewModel2> OrganizationTypes { get; set; }


        public int fiscalid { get; set; }
        public int planingid { get; set; }
    }


    public class Planning_Entry_WastugatAnudanDetailsViewModel
    {
        public int Id { get; set; }
        public string WastugatDetails { get; set; }
        public string WastuName { get; set; }
        public string Unit { get; set; }
        public int Planning_Entry_ID { get; set; }
    }  
  
       
    

}