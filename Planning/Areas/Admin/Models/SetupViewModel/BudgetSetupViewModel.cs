using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class BudgetSetupViewModel
    {
        public int Budget_Id { get; set; }
        [Display(Name = "स्रोत  ")]
        public Nullable<int> Source_Id { get; set; }
        [Display(Name = "स्रोत  ")]
        public string SourceName { get; set; }
        [Display(Name = "स्रोत  प्रकार ")]
        public string SourceTypeName { get; set; }
        [Display(Name = "स्रोत  प्रकार ")]
        public Nullable<int> Source_Type_Id { get; set; }
        [Display(Name = "बजेटको नाम (अंग्रेजीमा)")]
        public string Budget_Name_English { get; set; }
        [Display(Name = "बजेटको नाम (नेपाली) ")]
        public string Budget_Name_Nepali { get; set; }
        [Display(Name = "बजेट सङ्केत")]
        public string Budget_Code { get; set; }
        [Display(Name = "स्थिति ")]
        public bool Status { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> UpdatedBy { get; set; }
        public Nullable<System.DateTime> UpdatedDate { get; set; }
        public Nullable<int> DeletedBy { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }
        public List<BudgetSetupViewModel> BudgetSetupViewModelList { get; set; }

        public List<BudgetSetupViewModel> BudgetNameList { get; set; }


        public IEnumerable<SelectListItem> GetBudgetList()
        {
            List<object> obj = new List<object>();
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var vitem = ent.Budget_Setup.ToList();
                foreach (var item in vitem)
                {
                    obj.Add(new
                    {
                        id = item.Budget_Id,
                        Name = item.Budget_Name_Nepali
                    });
                }
                return new SelectList(obj, "id", "Name");
            }
        }

    }
}