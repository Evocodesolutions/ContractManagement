using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class Sub_Budget_SetupViewModel
    {
        public int Budget_Sub_Id { get; set; }
        [Display(Name = "बजेट  ")]
        public int Budget_Id { get; set; }
        [Display(Name = "उप बजेट (नेपाली)  ")]
        public string Budget_Sub_Id_Name_Nepali { get; set; }
        [Display(Name = "उप बजेट (अंग्रेजी)  ")]
        public string Budget_Sub_Id_Name_English { get; set; }
        [Display(Name = "उप बजेट सङ्केत")]
        public string Budget_Sub_Code { get; set; }
        [Display(Name = "स्थिति ")]
        public bool Status { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> DeletedBy { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }
        public Nullable<int> UpDatedBy { get; set; }
        public Nullable<System.DateTime> UpdatedDate { get; set; }
        [Display(Name = " बजेट   ")]
        public string BudgetName { get; set; }
        public List<Sub_Budget_SetupViewModel> Sub_Budget_SetupViewModelList { get; set; }

        public List<Sub_Budget_SetupViewModel> SubBudgetNameList { get; set; }


        public IEnumerable<SelectListItem> GetSubBudgetList()
        {
            List<object> obj = new List<object>();
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var vitem = ent.Sub_Budget_Setup.ToList();
                foreach (var item in vitem)
                {
                    obj.Add(new
                    {
                        id = item.Budget_Sub_Id,
                        Name = item.Budget_Sub_Id_Name_Nepali
                    });
                }
                return new SelectList(obj, "id", "Name");
            }
        }


    }
}