using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.ContractManagementViewModel
{
    public class SmsEmailViewModel
    {
        public string Email { get; set; }

        public string PhoneNo { get; set; }
    }
    public class EmailViewModel
    {
        public string From { get; set; }
        public string To { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
    }
}