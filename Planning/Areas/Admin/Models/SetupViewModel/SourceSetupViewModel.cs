using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class SourceSetupViewModel
    {
        public int Source_Id { get; set; }
        [Display(Name = "स्रोत (अंग्रेजी)")]
        public string Source_Name_English { get; set; }
        [Display(Name = "स्रोत (नेपाली) ")]
        [Required]
        public string Source_Name_Nepali { get; set; }
        [Display(Name = "स्थिति ")]
        public bool Status { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> UpdatedBy { get; set; }
        public Nullable<System.DateTime> UpdatedDate { get; set; }
        public Nullable<int> DeletedBy { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }
        public List<SourceSetupViewModel> SourceSetupViewModelList { get; set; }


        public IEnumerable<SelectListItem> GetSourceList()
        {
            List<object> obj = new List<object>();
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var vitem = ent.Source_Setup.ToList();
                foreach (var item in vitem)
                {
                    obj.Add(new
                    {
                        id = item.Source_Id,
                        Name = item.Source_Name_Nepali
                    });
                }
                return new SelectList(obj, "id", "Name");
            }
        }

    }
}