using Planning.Areas.Admin.Models;
using Planning.Areas.Admin.Models.NewSetupViewModel;
using Planning.Areas.Admin.Providers.NewSetupProvider;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Controllers.NewSetupController
{
    public class OfficeSetupController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        OfficeSetupProvider pro = new OfficeSetupProvider();
        // GET: Admin/OfficeSetup
        public ActionResult Index(int? Page)
        {
            int Paged = (Page ?? 0) <= 0 ? 1 : Page.Value;
            OfficeSetupViewModel model = new OfficeSetupViewModel();
            model.list = pro.GetOfficeList();
            model.Pager.CurrentPage = Paged;
            model.Pager.PageSize = 10;

            return View(model);
        }
        public ActionResult Create(int? id)
        {
            OfficeSetupViewModel model = new OfficeSetupViewModel();
            if (id > 0)
            {
                model = pro.GetOfficeById(id ?? 0);
            }

            return View(model);
        }
        [HttpPost]
        public ActionResult Create(OfficeSetupViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            else
            {
                var i = pro.InsertUpdate(model);
                return RedirectToAction("Index");
            }
        }

        public ActionResult Delete(int id)
        {
            var i = pro.Delete(id);
            if (i)
            {
                TempData["SuccessMsg"] = "Success";

            }
            else
            {
                TempData["SuccessMsg"] = "Delete Unsuccess";
            }
            return RedirectToAction("Index");
        }
        public ActionResult AddOfficeAddress(int? id)
        {
            OfficeAddressViewModel model = new OfficeAddressViewModel();
            if(id > 0)
            {
                model = pro.GetDetailOfficeAddress((int)id);
            }
            return PartialView("_AddOfficeAddress", model);
        }
    }
}