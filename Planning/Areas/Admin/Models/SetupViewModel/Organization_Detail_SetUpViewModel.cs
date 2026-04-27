using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class Organization_Detail_SetUpViewModel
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
        [Display(Name = "उपभोक्ता समिति गठन गरेको मिति")]
        public string Ghatan_Date { get; set; }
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
        [Display(Name = "कैफियत")]
        public string Remarks { get; set; }
        [Display(Name = "बैंकको नाम")]
        public Nullable<int> Orgination_Bank_Id { get; set; }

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

        //added for male female 
        public int Male  { get; set; }
        public int Female  { get; set; }

        //ended 

        public List<Organization_Detail_SetUpViewModel> Organization_Detail_SetUpViewModelList { get; set; }

        public Organization_Member_DetailViewModel objOrganization_Member_DetailViewModel { get; set; }

        public List<Organization_Detail_SetUpViewModel> SadashyaSamitiList { get; set; }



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
       // public string Address { get; set; }
        public string JariJilla { get; set; }
        public string JariMiti { get; set; }
        public string Citizenship_No { get; set; }
        public bool khataStatus { get; set; }

        public IEnumerable<SelectListItem> GetList()
        {
            List<object> obj = new List<object>();
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var vitem = ent.Organization_Detail_SetUp.ToList();
                foreach (var item in vitem)
                {
                    obj.Add(new
                    {
                        id = item.Organization_Detail_Id,
                        Name = item.Organization_Name_Nepali
                    });
                }
                return new SelectList(obj, "id", "Name");
            }
        }

        public Organization_Detail_SetUpViewModel()
        {
            objOrganization_Member_DetailViewModel = new Organization_Member_DetailViewModel();
            Organization_Detail_SetUpViewModelList = new List<Organization_Detail_SetUpViewModel>();
           // SadashyaSamitiList=new List<Organization_Detail_SetUpViewModel>();
        }
        public List<Organization_Member_DetailViewModel> Organization_Member_DetailViewModelList { get; set; }

        public List<Organization_Detail_SetUpViewModel> OrganizationTypes { get; set; }


        public int fiscalid { get; set; }
        public int planingid { get; set; }
    }
}