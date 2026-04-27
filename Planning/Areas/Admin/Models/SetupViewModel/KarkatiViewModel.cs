using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class KarkatiViewModel
    {

            public int Karkati_tax_Id { get; set; }
        [Display(Name = "कर कट्टी")]
        public string tax_name { get; set; }
        [Display(Name = "प्रतिशत")]
        public string tax_percentage { get; set; }
            public string tax_ableAmount { get; set; }
            public string tax_Amount { get; set; }
            public Nullable<bool> status { get; set; }
            public Nullable<bool> isActive { get; set; }
            public Nullable<System.DateTime> createdDate { get; set; }
            public Nullable<System.DateTime> deleteddate { get; set; }
            public Nullable<int> createdby { get; set; }
            public Nullable<int> deletedby { get; set; }
            public Nullable<System.DateTime> updatedate { get; set; }
            public Nullable<int> updatedby { get; set; }
            
            public List<KarkatiViewModel> KarkatiViewModelList { get; set; } = new List<KarkatiViewModel>();



    }
}