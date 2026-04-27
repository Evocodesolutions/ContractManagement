using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class WorkAreaSetupViewModel
    {
       
        [Display(Name="कार्यक्षेत्र")]
       
        
        public int Work_Area_ID { get; set; }
        [Display(Name = "कार्यक्षेत्रको नाम (अङ्ग्रेजि)")]
        public string Work_Area_Name_English { get; set; }
    //    [Required(ErrorMessage = "First name is required")]
     //   [RegularExpression(@"^[१२३४५६७८९०]+(\.[१२३४५६७८९०])?[१२३४५६७८९०]*$", ErrorMessage = "Please enter up to 15 digits for a contact number")]
        [Display(Name = "कार्यक्षेत्रको नाम (नेपाली)")]
        public string Work_Area_Name_Nepali { get; set; }
        [Display(Name = "सक्रिय")]
        public Nullable<bool> Status { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> UpdateBy { get; set; }
        public Nullable<System.DateTime> UpdateDate { get; set; }
        public Nullable<int> DeletedBy { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }
        public List<WorkAreaSetupViewModel> WorkAreaSetupViewModelList { get; set; }

        public IEnumerable<SelectListItem> GetWorkAreaList()
        {
            List<object> obj = new List<object>();
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var vitem = ent.Work_Area_setup.ToList();
                foreach (var item in vitem)
                {
                    obj.Add(new
                    {
                        id = item.Work_Area_ID,
                        Name = item.Work_Area_Name_Nepali
                    });
                }
                return new SelectList(obj, "id", "Name");
            }
        }

    }
}