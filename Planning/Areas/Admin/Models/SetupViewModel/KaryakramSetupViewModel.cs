using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class KaryakramSetupViewModel
    {
        public int Karyakram_Id { get; set; }
        [Display(Name = "आयोजना")]
        public Nullable<int> Project_Id { get; set; }
        [Display(Name = "योजना")]
        public Nullable<int> Planning_Id { get; set; }
        [Display(Name = "कार्यक्रम (अङ्ग्रेजि)")]
        public string Karyakram_Name_English { get; set; }
        [Display(Name = "कार्यक्रम (नेपाली)")]
        public string Karyakram_Name_Nepali { get; set; }
        [Display(Name = "विवरण")]
        public string Description { get; set; }
        [Display(Name = "स्थिति")]
        public Nullable<bool> Status { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> UpdatedBy { get; set; }
        public Nullable<System.DateTime> UpdatedDate { get; set; }
        public Nullable<int> DeletedBy { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }
        public string ProjectName { get; set; }
        public string PlanningName { get; set; }
        public List<KaryakramSetupViewModel> KaryakramSetupViewModelList { get; set; }


        public IEnumerable<SelectListItem> GetKaryakramList()
        {
            List<object> obj = new List<object>();
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var vitem = ent.Karyakram_Setup.ToList();
                foreach (var item in vitem)
                {
                    obj.Add(new
                    {
                        id = item.Karyakram_Id,
                        Name = item.Karyakram_Name_Nepali
                    });
                }
                return new SelectList(obj, "id", "Name");
            }
        }

    }
}