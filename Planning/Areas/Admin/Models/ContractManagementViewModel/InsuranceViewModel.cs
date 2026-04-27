using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.ContractManagementViewModel
{
    public class InsuranceViewModel
    {
        public int Id { get; set; }
        [Display(Name="बिमाको नाम")]
        public string InsuranceName { get; set; }
        public string InsuranceType { get; set; }
        [Display(Name = "बिमा रकम")]
        public string InsuranceAmount { get; set; }
        public string PolicyNo { get; set; }
        [Display(Name = "मान्य अबधि(देखि)")]
        public string ValidFrom { get; set; }
        [Display(Name = "मान्य अबधि(देखि)(Eng)")]
        [DataType(DataType.Date, ErrorMessage = "Date only")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? ValidFromEng { get; set; }
        [Display(Name = "मान्य अबधि(सम्म)")]
        public string ValidTo { get; set; }
        [Display(Name = "मान्य अबधि(सम्म)(Eng)")]
        [DataType(DataType.Date, ErrorMessage = "Date only")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? ValidToEng { get; set; }
        [Display(Name = "बिमाको नाम")]
        public string Amount { get; set; }
        [Display(Name = "बिमा कम्पनिको नाम")]
        public string CompanyName { get; set; }
        [Display(Name = "जारी मिति")]
        public string IssueDate { get; set; }
        [Display(Name = "जारी मिति(Eng)")]
        [DataType(DataType.Date, ErrorMessage = "Date only")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? IssueDateEng { get; set; }
        [Display(Name = "कैफियत")]
        public string Remarks { get; set; }
        public Nullable<bool> Status { get; set; }
        public Nullable<int> ContractId { get; set; }
        public string ContractName { get; set; }
        public List<InsuranceViewModel> InsuranceList { get; set; } = new List<InsuranceViewModel>();
    }
}