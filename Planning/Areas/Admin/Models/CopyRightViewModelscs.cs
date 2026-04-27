using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models
{
    public class CopyRightViewModelscs
    {
        public int id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string phone { get; set; }
        public string AboutUs { get; set; }
        public string FilePath { get; set; }
        public string FileName { get; set; }
        public List<CopyRightViewModelscs> CopyRightViewModelscsList { get; set; }
    }
}