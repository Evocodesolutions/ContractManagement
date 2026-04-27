using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class BeneficiariesGroupSetupViewModel
    {
        public int Beneficiaries_Group_ID { get; set; }
        [Display(Name = "लाभान्वित समुह सङ्केत")]
        public string Beneficiaries_Group_code { get; set; }
        [Display(Name = "लाभान्वित समुह (नेपाली)")]
        public string Beneficiaries_Group_Name_Nepali { get; set; }
        [Display(Name = "लाभान्वित समुह (अङ्ग्रेजि)")]
        public string Beneficiaries_Group_Name_English { get; set; }
        [Display(Name = "सक्रिय")]
        public bool Status { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> UpdatedBy { get; set; }
        public Nullable<System.DateTime> UpdatedDate { get; set; }
        public Nullable<int> DeletedBy { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }
        public List<BeneficiariesGroupSetupViewModel> BeneficiariesGroupSetupViewModelList { get; set; }


        public IEnumerable<SelectListItem> GetBeneficiariesGroupList()
        {
            List<object> obj = new List<object>();
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var vitem = ent.Beneficiaries_Group_Setup.ToList();
                foreach (var item in vitem)
                {
                    obj.Add(new
                    {
                        id = item.Beneficiaries_Group_ID,
                        Name = item.Beneficiaries_Group_Name_Nepali
                    });
                }
                return new SelectList(obj, "id", "Name");
            }
        }

    }
}