using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class ProjectSetupViewModel
    {
        [Display(Name = "आयोजना")]
        public int Project_ID { get; set; }
        //[Display(Name = "कार्यक्षेत्र")]
        //public int Work_Area_ID { get; set; }
        [Display(Name = "आयोजना (नेपाली)")]
        public string Project_Name_Nepali { get; set; }
        [Display(Name = "आयोजना (अङ्ग्रेजि)")]
        public string Project_Name_Englsih { get; set; }
        [Display(Name = "आयोजनाको रकम")]
        public string Project_Code { get; set; }
        [Display(Name = "सक्रिय")]
        public Nullable<bool> Status { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> UpdateBy { get; set; }
        public Nullable<System.DateTime> UpdateDate { get; set; }
        public Nullable<int> DeletedBy { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }
        public  List<ProjectSetupViewModel> ProjectSetupViewModelList { get; set; } = new List<ProjectSetupViewModel>();


        public IEnumerable<SelectListItem> GetProjectList()
        {
            List<object> obj = new List<object>();
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var vitem = ent.Project_Setup.ToList();
                foreach (var item in vitem)
                {
                    obj.Add(new
                    {
                        id = item.Project_ID,
                        Name = item.Project_Name_Nepali
                    });
                }
                return new SelectList(obj, "id", "Name");
            }
        }

    }

}