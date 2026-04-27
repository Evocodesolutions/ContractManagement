using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Xml.Linq;

namespace Planning.Areas.Admin.Models.ContractManagementViewModel
{
    public class ProjectGeneralDetailsViewModel
    {
        public int ProjectGendetailId { get; set; }
        [Display(Name = "आर्थिक बर्ष")]
        public int? FiscalYearId { get; set; }
      
        public string ProjectName { get; set; }
        [Display(Name = "प्रदेश")]
        public int? StateId { get; set; }
        [Display(Name = "जिल्ला")]
        public int? DistrictId { get; set; }
        [Display(Name = "पालिका")]
        public int? PalikaId { get; set; }
        [Display(Name = "लम्बाइ")]
        public string Length { get; set; }
        [Display(Name = "चौडाइ")]
        public string Width { get; set; }
        [Display(Name = "ठेगाना")]
        public string Location { get; set; }

        public string LoadRestriction { get; set; }
        public string HeightRestriction { get; set; }
        public string Carriageway { get; set; }
        [Display(Name = "बायाँ सिमानामा पर्ने जिल्ला")]
        public Nullable<int> LeftDistrictId { get; set; }
        [Display(Name = "बायाँ सिमानामा पर्ने पालिका")]
        public Nullable<int> LeftPalikaId { get; set; }
        [Display(Name = "दाया सिमानामा पर्ने जिल्ला")]
        public Nullable<int> RightDistrictId { get; set; }
        [Display(Name = "दाया सिमानामा पर्ने पालिका")]
        public Nullable<int> RightPalikaId { get; set; }
        public string StateName { get; set; }
        public string DistrictName { get; set; }
        public string PalikaName { get; set; }
        public int? ProjectTypeId { get; set; }
        public string LeftDistrictName { get; set; }
        public string LeftPalikaName { get; set; }
        public string RightDistrictName { get; set; }
        public string RightPalikaName { get; set; }
        public List<ProjectGeneralDetailsViewModel> ProjectGeneralDetailsList { get; set; } = new List<ProjectGeneralDetailsViewModel>();
       public ProjectConstructionDetailsViewModel ProjectConstructionDetailsViewModel { get; set; }= new ProjectConstructionDetailsViewModel();
        public ProjectHistoryViewModel ProjectHistoryViewModel { get; set; } = new ProjectHistoryViewModel();
        public ImageViewModel ImageViewModel { get; set; } = new ImageViewModel();
        public List<ImageViewModel> Document { get; set; } = new List<ImageViewModel>();


    }
    public class ProjectConstructionDetailsViewModel
    {
        public int Id { get; set; }
        public Nullable<int> ProjectGendetailId { get; set; }
        public string NoOfSpan { get; set; }
        public string AbutmentType { get; set; }
        public string AbutmentFoundation { get; set; }
        public string PierType { get; set; }
        public string PierFoundation { get; set; }
        public string SuperStructure { get; set; }
        public string Bearings { get; set; }
        public string Railings { get; set; }
        public string Movement { get; set; }
        public string RiverTraining { get; set; }
        public string RunningSurface { get; set; }
        public string RoadSigns { get; set; }
        public string Services { get; set; }
       
        public List<ProjectConstructionDetailsViewModel> ProjectConstructionDetailsList { get; set; } = new List<ProjectConstructionDetailsViewModel>();
    }
    public class ProjectHistoryViewModel
    {
        public int Id { get; set; }
        public string DesignedBy { get; set; }
        public string YearOfCompletion { get; set; }
        public int? ConultantId { get; set; }
        public List<ProjectHistoryViewModel> ProjectHistoryList { get; set; } = new List<ProjectHistoryViewModel>();
    }
    public class ImageViewModel
    {
        public int Id { get; set; }
        public int? ProjectGendetailId { get; set; }
        public string ImagePath { get; set; }
        public int? DoucmentTypeId { get; set; }

        public List<ImageViewModel> DocumentList { get; set; } = new List<ImageViewModel>();
    }
}