using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Xml.Linq;

namespace Planning.Areas.Admin.Models.ContractManagementViewModel
{
    public class ContractBankViewModel
    {
        public List<BankGuaranteeViewModel> Bank_guarantee_List { get; set; } = new List<BankGuaranteeViewModel>();

    }
    public class BankGuaranteeViewModel
    {      
        public int Id { get; set; }
        [Display(Name = "बैंकको नाम")]
        public int? Bank_Id { get; set; }
        [Display(Name = "ग्यारेन्टी प्रकार")]
        public int? BGType { get; set; }
        [Display(Name = "जम्मा गरेको मध्यम")]
        public string PaymentType { get; set; }
        [Display(Name = "ग्यारेन्टिको नाम")]
        public string Bank_guarantee_Name { get; set; }
        [Display(Name = "रकम")]
        public string Amount { get; set; } = "0";
        [Display(Name = "बैंक ग्यारेन्टी सुरु मिति")]
        public string FromDate { get; set; }
        [Display(Name = "बैंक ग्यारेन्टी अन्तिम मिति")]
        public string ToDate { get; set; }
        [Display(Name = "बैंक ग्यारेन्टी नम्बर")]
        public string BGNumber { get; set; }
        [Display(Name = "फाइल अपलोड")]
        public string FileUpload { get; set; }
        public HttpPostedFileBase BankFile { get; set; }
        [Display(Name = "योजनाको नाम")]
        public int YojanaId { get; set; }
        [Display(Name = "बैंकको नाम")]
        public string BankName { get; set; }
        [Display(Name = "मुद्रा")]
        public string Currency { get; set; }
        [Display(Name = "फुकुवा मिति")]
        public string FukwaDate { get; set; }
        public Nullable<System.DateTime> FukwaDateEng { get; set; }
        [Display(Name = "फुकुवा रकम")]
        public string FukwaAmount { get; set; }
        [Display(Name = "कैफियत")]
        public string Remarks { get; set; }
        public Nullable<System.DateTime> ToDateEng { get; set; }
        [Display(Name = "जम्मा गरेको मिति")]
        public string JammaDate { get; set; }
        public Nullable<System.DateTime> JammaDateEng { get; set; }
        [Display(Name = "बैंकको खाता नं.")]
        public string BankAccount { get; set; }
        [Display(Name = "पेस्की भुक्तानी मिति")]
        public string PaskiDate { get; set; }
        [Display(Name = "पेस्की मिति(Eng)")]
        public Nullable<System.DateTime> PaskiDateEng { get; set; }
        [Display(Name = "पेश्की फर्छ्यौट रकम")]
        public string PaskiAmount { get; set; }
        [Display(Name = "पेस्की बाकी रकम")]
        public string PaskiRemaining { get; set; } = "0";
        [Display(Name = "निर्णय मिति")]
        public string NirnayDate { get; set; }
        [Display(Name = "निर्णय मिति(Eng)")]
        public Nullable<System.DateTime> NirnayDateEng { get; set; }
        [Display(Name = "निर्णय गर्ने अधिकारी")]
        public string NirnayAdikari { get; set; }
        [Display(Name = "फुकुवाको माध्यम")]
        public string FukuwaType { get; set; }
        [Display(Name = "बोलपत्र दाता")]
        public int ConsultantId { get; set; }
        [Display(Name = "जारी मिति")]
        public string JariMiti { get; set; }
        [Display(Name = "जारी मिति (eng)")]
        public Nullable<System.DateTime> JariMitiEng { get; set; }
        [Display(Name = "बैंक जमानत न.")]
        public string MyadThapType { get; set; }
        [Display(Name = "म्याद थप गरेको सुरु मिति")]
        public string MyadThapStartDate { get; set; }
        public Nullable<System.DateTime> MyadThapStartDateEng { get; set; }
        [Display(Name = "म्याद थप गरेको अन्तिम मिति")]
        public string MyadThapEndDate { get; set; }
        public Nullable<System.DateTime> MyadThapEndDateEng { get; set; }

        public string ConsultantName { get; set; }
        public string BGTypeName { get; set; }
        public string YojanaName { get; set; }
        public string ToDateOfLastMyadThap { get; set; }

        public List<BankGuaranteeViewModel> BankGuaranteeList { get; set; } = new List<BankGuaranteeViewModel>();
    }

}
