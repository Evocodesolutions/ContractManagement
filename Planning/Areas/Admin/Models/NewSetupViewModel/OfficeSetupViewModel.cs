using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.NewSetupViewModel
{
    public class OfficeSetupViewModel
    {
        public OfficeSetupViewModel()
        {
            list = new List<OfficeSetupViewModel>();
            OfficeAddressList = new List<OfficeAddressViewModel>();
        }
        public int OfficeId { get; set; }
        public string OfficeName { get; set; }
        public string OfficeCode { get; set; }
        public Nullable<int> StateId { get; set; }
        public Nullable<int> DistrictId { get; set; }
        public Nullable<int> Palika { get; set; }
        public Nullable<bool> Status { get; set; }
        public string Address { get; set; }
        public List<OfficeSetupViewModel> list { get; set; }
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

        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }

        public List <OfficeAddressViewModel> OfficeAddressList { get; set; } 
    }
    public class OfficeAddressViewModel
    {

        public int Id { get; set; }
        public Nullable<int> OfficeId { get; set; }
        public Nullable<int> StateId { get; set; }
        public Nullable<int> DistrictId { get; set; }
        public Nullable<int> PalikaId { get; set; }
        public string Address { get; set; }
        public List<OfficeAddressViewModel> list { get; set; }
    }
}