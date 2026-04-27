using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class ExecuterSetupViewModel
    {
        public int Executer_ID { get; set; }
        [Display(Name = "कार्यान्वयन कर्ता  (नेपाली) ")]
        public string Executer_Name_Nepali { get; set; }
        [Display(Name = "कार्यान्वयन कर्ता (अङ्ग्रेजि)")]
        public string Executer_Name_English { get; set; }
        [Display(Name = "सक्रिय")]
        public bool Status { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> UpdatedBy { get; set; }
        public Nullable<System.DateTime> UpdatedDate { get; set; }
        public Nullable<int> DeletedBy { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }
        public List<ExecuterSetupViewModel> ExecuterSetupViewModelList { get; set; }

        public IEnumerable<SelectListItem> GetExecuterList()
        {
            List<object> obj = new List<object>();
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var vitem = ent.Executer_Setup.ToList();
                foreach (var item in vitem)
                {
                    obj.Add(new
                    {
                        id = item.Executer_ID,
                        Name = item.Executer_Name_Nepali
                    });
                }
                return new SelectList(obj, "id", "Name");
            }
        }

    }
}