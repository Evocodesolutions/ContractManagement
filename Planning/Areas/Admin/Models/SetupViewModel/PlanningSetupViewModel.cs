using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class PlanningSetupViewModel
    {
        [Display(Name = "योजना")]
        public int Plannning_ID { get; set; }
        [Display(Name = "कार्यक्षेत्र")]
        public Nullable<int> Work_Area_ID { get; set; }
        [Display(Name = "आयोजना")]
        public Nullable<int> Project_ID { get; set; }
        [Display(Name = "योजना (नेपाली)")]
        public string Planning_Name_Nepali { get; set; }
        [Display(Name = "योजना (अङ्ग्रेजि)")]
        public string Planning_Name_Englsih { get; set; }
        [Display(Name = "योजनाको कोड")]
        public string Planning_Code { get; set; }
        [Display(Name = "सक्रिय")]
        public Nullable<bool> Status { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> UpdateBy { get; set; }
        public Nullable<System.DateTime> UpdateDate { get; set; }
        public Nullable<int> DeletedBy { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }
        public String ProjectName { get; set; }
        public List<PlanningSetupViewModel> PlanningSetupViewModelList { get; set; }

        public IEnumerable<SelectListItem> GetPlanningList()
        {
            List<object> obj = new List<object>();
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var vitem = ent.Planning_Setup.ToList();
                foreach (var item in vitem)
                {
                    obj.Add(new
                    {
                        id = item.Plannning_ID,
                        Name = item.Planning_Name_Nepali
                    });
                }
                return new SelectList(obj, "id", "Name");
            }
        }
        public PaginationViewModel Pager
        {
            get
            {
                if (this.pager != null)
                    return this.pager;
                else
                {
                    this.pager = new PaginationViewModel();
                    return this.pager;
                }
            }
        }
        private PaginationViewModel pager { get; set; }

    }
}