using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class WardSetupViewModel
    {
        public int Ward_Id { get; set; }
        [Display(Name ="नगरपालिका")]
        public Nullable<int> Municipality_Id { get; set; }
        [Display(Name = "वडा (अङ्ग्रेजि)")]
        public string Ward_Name_English { get; set; }
        [Display(Name = "वडा (नेपाली)")]
       // [Required]
        public string Ward_Name_Nepali { get; set; }
        [Display(Name = "सक्रिय")]
        public bool Status { get; set; }
        public string  OfficeName { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> UpdatedBy { get; set; }
        public Nullable<System.DateTime> UpdatedDate { get; set; }
        public Nullable<int> DeletedBy { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }
        public string MunicipalityName { get; set; }
        public bool CheckType { get; set; }

        public List<WardSetupViewModel> WardSetupViewModelList { get; set; }

        //pagination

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