using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class UnitIkaiSetupModel
    {
        public int Unit_Ikai_Id { get; set; }
        [Display(Name = "युनिट एकाई(नेपाली)")]
        public string Unit_Ikai_Name_Nepali { get; set; }
        [Display(Name = "युनिट एकाई(अङ्ग्रेजि)")]
        public string Unit_Ikai_Name_English { get; set; }
        [Display(Name = "स्थिति")]
        public Nullable<bool> Status { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> UpdatedBy { get; set; }
        public Nullable<System.DateTime> UpdatedDate { get; set; }
        public Nullable<int> DeletedBy { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }
        public List<UnitIkaiSetupModel> UnitIkaiSetupList { get; set; }

        public IEnumerable<SelectListItem> GetUnitIkaiList()
        {
            List<object> obj = new List<object>();
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var vitem = ent.Unit_Ikai_Setup.ToList();
                foreach (var item in vitem)
                {
                    obj.Add(new
                    {
                        id = item.Unit_Ikai_Id,
                        Name = item.Unit_Ikai_Name_Nepali
                    });
                }
                return new SelectList(obj, "id", "Name");
            }
        }

    }
}