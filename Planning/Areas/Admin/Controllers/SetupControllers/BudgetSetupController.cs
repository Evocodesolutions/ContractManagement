using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Planning.Areas.Admin.Providers.SetupProviders;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;


namespace Planning.Areas.Admin.Controllers.SetupControllers
{
    [Authorize]
    public class BudgetSetupController : Controller
    {
        //
        // GET: /Admin/BudgetSetup/
        PLANNINGEntities ent = new PLANNINGEntities();
        BudgetSetupProvider pro = new BudgetSetupProvider();


        #region Budget

        public ActionResult BudgetIndex()
        {
            BudgetSetupViewModel model = new BudgetSetupViewModel();
            model.BudgetSetupViewModelList = pro.BudgetList();
            return View(model);
        }
        public ActionResult CreateBudget()
        {
            return View();
        }
        [HttpPost]
        public ActionResult CreateBudget(BudgetSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Budget_Setup.Where(x => x.Budget_Id == model.Budget_Id && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो बजेट पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.InsertBudgetSetup(model))
                        {
                            TempData["SuccessMsg"] = "सफल भयो";
                        }
                        else
                        {
                            TempData["Msg"] = "असफल भयो ";
                        }
                    }
                    catch (Exception e)
                    {
                    }
                }
            }
            //return RedirectToAction("BudgetIndex");
            return RedirectToAction("Index","BudgetEntry");
        }

        public ActionResult DeleteBudget(int id)
        {
            if (pro.Deletebudget(id))
            {
                TempData["SuccessMsg"] = "सफल भयो";
            }
            else
            {
                TempData["Msg"] = "असफल भयो ";
            }
            return RedirectToAction("BudgetIndex");
        }

        public ActionResult EditBudget(int id)
        {
            BudgetSetupViewModel model = new BudgetSetupViewModel();
            model = pro.GetBudgetById(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult EditBudget(BudgetSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (pro.UpdateBudjet(model))
                    {
                        TempData["SuccessMsg"] = "सफल भयो";
                    }
                    else
                    {
                        TempData["Msg"] = "असफल भयो ";
                    }
                }
                catch (Exception e)
                {
                }
            }
            return RedirectToAction("BudgetIndex");
        }
        #endregion


        public ActionResult GetBudgetView()
        {
            BudgetSetupViewModel model = new BudgetSetupViewModel();
            return PartialView("budget_Add", model);
        }

        [HttpPost]
        public ActionResult GetBudgetView(BudgetSetupViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    pro.InsertBudgetSetup(model);
                    var model1 = new BudgetSetupViewModel();
                    return Json(new { success = true, msg = "Successfully updating Item", dropdown = model1.GetBudgetList() }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { success = false, msg = "Error, Model State not Valid" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception e)
            {
                return Json(new { success = false, msg = "Error Updating Item" }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult AddMore()
        {
            BudgetSetupViewModel model = new BudgetSetupViewModel();
            return PartialView("_BudgetName", model);
        }


    }
}