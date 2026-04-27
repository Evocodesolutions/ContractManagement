using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class WardSetupByNagarpalikaViewModel
    {
        public int Ward_Id { get; set; }
        [Display(Name ="नगरपालिका")]
        public Nullable<int> Municipality_Id { get; set; }
        [Required]
        [Display(Name = "वडा (संख्या)")]
        [Range(1, 30)]
        public int WardCount { get; set; }
        public List<WardSetupByNagarpalikaViewModel> TotalWardSetupViewModelList { get; set; }
        public string MunicipalityName { get; set; }

    }
}