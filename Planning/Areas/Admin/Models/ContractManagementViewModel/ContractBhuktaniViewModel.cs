using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.BhuktaniViewModel;

namespace Planning.Areas.Admin.Models.ContractManagementViewModel
{
    public class ContractBhuktaniViewModel
	{
		public int Id { get; set; }
		[Display(Name = "योजनाको नाम")]
		public int ContractId { get; set; }
		[Display(Name = "आर्थिक बर्ष")]
		public int FiscalYearId { get; set; }
		[Display(Name = "भुकतानी प्रकार")]
		public int PaymentTypeId { get; set; }
		[Display(Name = "सम्झौता रकम VAT बाहेक")]
		public Nullable<decimal> ContractAmt { get; set; }
		[Display(Name = "भुकतानी रकम")]
		public Nullable<decimal> BhuktaniAmount { get; set; }
		[Display(Name = "भुकतानी मिति")]
		public string BhuktaniDate { get; set; }
		[Display(Name = "प्राविधिक रकम")]
		public Nullable<decimal> PrabidhikDetailsAmount { get; set; }
		[Display(Name = "रनिङ्ग बिल VAT बाहेक")]
		public Nullable<decimal> RunningBill { get; set; }
		[Display(Name = "रनिङ्ग बिल PS")]
		public Nullable<decimal> RunningBillPs { get; set; }
		[Display(Name = "PS रकम")]
		public string PsAmount { get; set; }
		[Display(Name = "सम्झौता VAT")]
		public string ContractVAT { get; set; }
		[Display(Name = "रनिङ्ग बिल VAT")]
		public string VAT { get; set; }
		[Display(Name = "पेस्की मिति")]
		public string PrabidhikDetailsMiti { get; set; }
		public Nullable<System.DateTime> PrabidhikDetailsMitiEng { get; set; }
		[Display(Name = "पेस्की कट्टी रकम")]
		public string PaskiAmount { get; set; }
		[Display(Name = "कार्यदेश दिएको रकम")]
		public string KaryDiyekoAmount { get; set; }
		[Display(Name = "योजनाको मुल्यांकन मिति")]
		public string YojanaMulykanDate { get; set; }
		[Display(Name = "योजनाको मुल्यांकन मिति(Eng)")]
		public Nullable<System.DateTime> YojanaMulykanDateEng { get; set; }
		[Display(Name = "पेस्की रकम")]
		public string DharutiAmount { get; set; }
		[Display(Name = "गोश्वारा भौचर नं./भुक्तानी आदेश नं.")]
		public string GoshwaraVoucherNo { get; set; }
		[Display(Name = "बिल नं")]
		public string BillNo { get; set; }

		public string ContractName { get; set; }
        public string FiscalYearName { get; set; }
        public string PaymentTypeName { get; set; }
        public List<BhuktaniTaxDeductionViewModel> BhuktaniTaxList { get; set; } = new List<BhuktaniTaxDeductionViewModel>();
    }

    public class BhuktaniTaxDeductionViewModel
    {
        public int Id { get; set; }
        public int ContractBhuktaniId { get; set; }
        [Display(Name = "करकट्टी प्रकार")]
        public int KarkatiId { get; set; }
        [Display(Name = "रकम")]
        public decimal Amount { get; set; }
        public string KarkatiName { get; set; }
    }
}