using Planning.Areas.Admin.Models.ContractManagementViewModel;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models
{
    public class BidSecurityViewModel
    {
        public int Id { get; set; }
        [DisplayName("योजनाको नाम")]
        public int YojanaId { get; set; }
        [DisplayName("नाम")]
        public string Name { get; set; }
        [DisplayName("ठेगाना")]
        public string Address { get; set; }
        [DisplayName("रकम")]
        public Nullable<decimal> TotalAmt { get; set; }
        [DisplayName("जम्मा गरेको मिति")]
        public string TotalDate { get; set; }
        [DisplayName("जम्मा गरेको मिति(Eng)")]
        [DataType(DataType.Date, ErrorMessage = "Date only")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? TotalDateEng { get; set; }
        [DisplayName(" बैंकको नाम")]
        public Nullable<int> TotalBankId { get; set; }
        [DisplayName("बैंक खाता नम्बर")]
        public string TotalBankAccountNo { get; set; }
        [DisplayName("बैंक ग्यारेन्टी नम्बर")]
        public string TotalBankGuarantyNo { get; set; }
        [DisplayName("बैंक ग्यारेन्टी रकम")]
        public string TotalBankGuarantyAmt { get; set; }
        [DisplayName("ग्यारेन्टी देखी")]
        public string FromDate { get; set; }
        [DisplayName("ग्यारेन्टी देखी (Eng)")]
        [DataType(DataType.Date, ErrorMessage = "Date only")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public Nullable<System.DateTime> FromDateEng { get; set; }
        [DisplayName("ग्यारेन्टी सम्म")]
        public string ToDate { get; set; }
        [DisplayName("ग्यारेन्टी सम्म(Eng)")]
        [DataType(DataType.Date, ErrorMessage = "Date only")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public Nullable<System.DateTime> ToDateEng { get; set; }
        [DisplayName("जारी गरेको मिति")]
        public string IssueDate { get; set; }
        [DisplayName("जारी गरेको मिति(Eng)")]
        [DataType(DataType.Date, ErrorMessage = "Date only")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? IssueDateEng { get; set; }
        [DisplayName("निर्णय मिति")]
        public string DecisionDate { get; set; }
        [DisplayName("निर्णय मिति(Eng)")]
        [DataType(DataType.Date, ErrorMessage = "Date only")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? DecisionDateEng { get; set; }
        [DisplayName("निर्णय गर्ने अधिकारी")]
        public string DecisionOfficer { get; set; }
        [DisplayName("फुकुवा  रकम")]
        public string FukuwaAmt { get; set; }
        [DisplayName("फुकुवाको माध्यम")]
        public string FukuwaType { get; set; }
        [DisplayName("फुकुवा मिति")]
        public string FukuwaDate { get; set; }
        [DisplayName("समाप्त मिति(Eng)")]
        [DataType(DataType.Date, ErrorMessage = "Date only")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public Nullable<System.DateTime> FukuwaDateEng { get; set; }
        [Display(Name = "बोलपत्र दाता")]
        public List<int> ConsultantIds { get; set; } = new List<int>();
        [DisplayName("जम्मा गरेको मध्यम")]
        public string PaymentType { get; set; }
        [DisplayName("BS रकम")]
        public string BSAmount { get; set; }
        [DisplayName("कागजात अप्लोड")]
        public string FileUpload { get; set; }
        public HttpPostedFileBase BankFile { get; set; }

        public string YojanaName { get; set; }
        public string TotalBankName { get; set; }

        [NotMapped]
        public List<ConsultantViewModel> ConsultantList { get; set; } = new List<ConsultantViewModel>();
    }
}