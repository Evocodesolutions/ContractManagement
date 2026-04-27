using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models
{
    public class PaginationViewModel
    {
        public PaginationViewModel()
        {
            PageSize = 0;
            TotalItems = 0;
            TotalPage = 0;
            PageToShow = 0;
            CurrentPage = 0;
        }
        public int PageSize { get; set; }
        public int TotalPage { get; set; }
        public int CurrentPage { get; set; }
        public int PageToShow { get; set; }
        public int TotalItems { get; set; }
    }
}