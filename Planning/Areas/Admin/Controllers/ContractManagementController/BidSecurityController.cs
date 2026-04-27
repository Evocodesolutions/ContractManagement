using Planning.Areas.Admin.Models;
using Planning.Areas.Admin.Models.ContractManagementViewModel;
using Planning.Areas.Admin.Providers.ContractManagementProvider;
using Planning.Areas.Admin.Providers.NewSetupProvider;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Controllers.ContractManagementController
{
    public class BidSecurityController : Controller
    {
        BidSecurityProvider pro = new BidSecurityProvider();
        // GET: Admin/BidSecurity
        public ActionResult List()
        {
            return View(pro.GetAllList());
        }
        public ActionResult Create(int id = 0)
        {
            return View(pro.GetById(id));
        }

        [HttpPost]
        public ActionResult Create(BidSecurityViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            if (pro.InsertUpdate(model))
            {
                return RedirectToAction("List");
            }
            return View(model);
        }

        public ActionResult GetYojanDetail(int id)
        {
            var yojan = new YojanaSetupProvider();
            return Json(yojan.GetYojanaById(id), JsonRequestBehavior.AllowGet);
        }

        public ActionResult Detail(int id)
        {
            return View(pro.GetById(id));
        }

    }
}