using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class ShrathaViewModel
    {

        public int Shartha_Id { get; set; }
        [Display(Name = "शर्तको नाम ")]
        public string ShrathaName { get; set; }
        [Display(Name = "शर्तको विवरण ")]
        public string ShrathaDetails { get; set; }
        public Nullable<bool> Status { get; set; }
        public List<ShrathaViewModel> ShrathaViewModelList { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<System.DateTime> DeletedDate { get; set; }
        public Nullable<System.DateTime> UpdatedDate { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<int> DeletedBy { get; set; }
        public Nullable<int> Updatedby { get; set; }
    }
}