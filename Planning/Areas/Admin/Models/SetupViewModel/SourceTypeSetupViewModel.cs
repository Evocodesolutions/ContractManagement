using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class SourceTypeSetupViewModel
    {
        [Display(Name = "स्रोत प्रकार ")]
        public int Source_Type_Id { get; set; }
        [Display(Name = "स्रोत  ")]
        public Nullable<int> Source_Id { get; set; }
        [Display(Name = "उप स्रोत ")]
        public Nullable<int> Source_Sub_Type_Id { get; set; }
        [Display(Name = "ऋण/अनुदान")]
        public Nullable<int> Loan_Grant_Id { get; set; }
        [Display(Name = "शसर्त/निशर्त")]
        public Nullable<int> Demand_NoDemand_Id { get; set; }
        [Display(Name = "स्रोत प्रकार (अंग्रेजी)")]
        public string Source_Type_Name_English { get; set; }
        [Display(Name = "उप स्रोत प्रकार (नेपाली) ")]
        [Required]
        public string Source_Type_Name_Nepali { get; set; }
        [Display(Name = "स्थिति ")]
        public bool Status { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> UpdatedBy { get; set; }
        public Nullable<System.DateTime> UpdatedDate { get; set; }
        public Nullable<int> DeletedBy { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }
        [Display(Name = "स्रोत ")]
        public String SourceName { get; set; }
        public string SourceSubType { get; set; }
        public string LoanGrant { get; set; }
        public string DemandNoDemand { get; set; }

        public List<SourceTypeSetupViewModel> SourceTypeSetupViewModelList { get; set; }

        public IEnumerable<SelectListItem> GetSourceTypeList()
        {
            List<object> obj = new List<object>();
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var vitem = ent.Source_Type_Setup.ToList();
                foreach (var item in vitem)
                {
                    obj.Add(new
                    {
                        id = item.Source_Type_Id,
                        Name = item.Source_Type_Name_Nepali
                    });
                }
                return new SelectList(obj, "id", "Name");
            }
        }

    }
}