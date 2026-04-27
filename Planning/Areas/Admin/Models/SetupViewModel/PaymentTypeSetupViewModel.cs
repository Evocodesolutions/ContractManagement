using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class PaymentTypeSetupViewModel
    {
        public int Payment_Type_Id { get; set; }
        [Display(Name = "भुक्तानी सङ्केत")]
        public string Payment_Type_Code { get; set; }
        [Display(Name = "भुक्तानी प्रकार(नेपाली)")]
        public string Payment_Type_Name_Nepali { get; set; }
        [Display(Name = "भुक्तानी प्रकार(अङ्ग्रेजि)")]
        public string Payment_Type_Name_English { get; set; }
        [Display(Name = "सक्रिय")]
        public Nullable<bool> Status { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> UpdatedBy { get; set; }
        public Nullable<System.DateTime> UpdatedDate { get; set; }
        public Nullable<int> DeletedBy { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }
        public List<PaymentTypeSetupViewModel> PaymentTypeSetupViewModelList { get; set; }
    }
}