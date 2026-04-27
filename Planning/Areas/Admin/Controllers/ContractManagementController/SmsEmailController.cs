using Planning.Areas.Admin.Providers.ContractManagementProvider;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Controllers.ContractManagementController
{
    [AllowAnonymous]
    public class SmsEmailController : Controller
    {
        SmsEmailProvider pro = new SmsEmailProvider();
        public ActionResult Sms()
        {
            pro.SmsEmail();
            return Json(true, JsonRequestBehavior.AllowGet);
        }
    }
}