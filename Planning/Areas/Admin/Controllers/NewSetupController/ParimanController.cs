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
    public class ParimanController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        ParimanProvider pro = new ParimanProvider();
     
        public ActionResult Index(int? Page)
        {
            int Paged = (Page ?? 0) <= 0 ? 1 : Page.Value;
            ParimanViewModel model = new ParimanViewModel();
            model.list = pro.GetParimanList();
            model.Pager.CurrentPage = Paged;
            model.Pager.PageSize = 10;
            return View(model);
        }
        public ActionResult Create(int? id)
        {
            ParimanViewModel model = new ParimanViewModel();
            if (id > 0)
            {
                model = pro.GetParimanById(id ?? 0);
            }

            return View(model);
        }
        [HttpPost]
        public ActionResult Create(ParimanViewModel model)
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

    }
}