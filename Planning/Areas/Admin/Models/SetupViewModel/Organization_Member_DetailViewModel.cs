using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.SetupViewModel
{
    public class Organization_Member_DetailViewModel
    {
            public int Organization_Member_Detail_Id { get; set; }
            public Nullable<int> Organization_Detail_Id { get; set; }
            public string Organization_Member_Name_Nepali { get; set; }
            public string Organization_Member_Name_English { get; set; }
            public string Citizenship_No { get; set; }
            public Nullable<int> Gender { get; set; }
            public string Father_Husband_Name { get; set; }
            public string GrandFather_Name { get; set; }
            public bool Status { get; set; }
            public Nullable<int> CreatedBy { get; set; }
            public Nullable<System.DateTime> CreatedDate { get; set; }
            public Nullable<int> UpdatedBy { get; set; }
            public Nullable<System.DateTime> UpdatedDate { get; set; }
            public Nullable<int> DeletedBy { get; set; }
            public Nullable<System.DateTime> DeletedDate { get; set; }
            public List<Organization_Member_DetailViewModel> Organization_Member_DetailViewModelList { get; set; }

        
    }
}