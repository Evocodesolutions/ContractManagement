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
    public class BudgetUpasirshakController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        BudgetUpasirshakProvider pro = new BudgetUpasirshakProvider();
        // GET: Admin/BudgetSirshak
        public ActionResult Index(int?Page)
        {
            int Paged = (Page ?? 0) <= 0 ? 1 : Page.Value;
            BudgetUpasirshakViewModel model = new BudgetUpasirshakViewModel();
            model.list = pro.GetBudgetUpasirshakList();
            model.Pager.CurrentPage = Paged;
            model.Pager.PageSize = 10;

            return View(model);
        }

        public ActionResult Create(int? id)
        {
            BudgetUpasirshakViewModel model = new BudgetUpasirshakViewModel();
            if (id > 0)
            {
                model = pro.GetBudgetUpasirshakById(id ?? 0);
            }

            return View(model);
        }
        [HttpPost]
        public ActionResult Create(BudgetUpasirshakViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            else
            {
                var i = pro.InsertUpdate(model);
               return  RedirectToAction("Index");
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