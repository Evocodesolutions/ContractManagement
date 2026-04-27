using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.NewSetupViewModel
{
    public class KaryanawanViewModel
    {
        public KaryanawanViewModel()
        {
            list = new List<KaryanawanViewModel>();
        }
        public int KaryanawanId { get; set; }
        public string Name { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public List<KaryanawanViewModel> list { get; set; }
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