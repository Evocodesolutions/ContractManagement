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
    public class SubBudgetSetupController : Controller
    {
        //
        // GET: /Admin/SubBudgetSetup/
        PLANNINGEntities ent = new PLANNINGEntities();
        BudgetSetupProvider pro = new BudgetSetupProvider();
        public ActionResult Index()
        {
            return View();
        }

        #region Sub Budget

        public ActionResult SubBudgetIndex()
        {
            Sub_Budget_SetupViewModel model = new Sub_Budget_SetupViewModel();
            model.Sub_Budget_SetupViewModelList = pro.SubBudgetList();
            return View(model);
        }

        public ActionResult CreateSubBudget()
        {
            return View();
        }
        [HttpPost]
        public ActionResult CreateSubBudget(Sub_Budget_SetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Sub_Budget_Setup.Where(x => x.Budget_Sub_Id == model.Budget_Sub_Id && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो उप बजेट पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.InsertSubBudgetSetup(model))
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
            //return RedirectToAction("SubBudgetIndex");
            return RedirectToAction("Index", "BudgetEntry");
        }

        public ActionResult DeleteSubBudget(int id)
        {
            if (pro.DeleteSubBudget(id))
            {
                TempData["SuccessMsg"] = "सफल भयो";
            }
            else
            {
                TempData["Msg"] = "असफल भयो ";
            }
            return RedirectToAction("SubBudgetIndex");
        }

        public ActionResult EditSubBudget(int id)
        {
            Sub_Budget_SetupViewModel model = new Sub_Budget_SetupViewModel();
            model = pro.GetSubBudgetById(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult EditSubBudget(Sub_Budget_SetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                //var data = ent.Ethnic_Setup.Where(x => x.Unit_code.ToLower() == model.Unit_code.ToLower() && x.DeletedDate == null).ToList();
                //if (data.Count() > 0)
                //{
                //    TempData["Msg"] = "यो उप बजेट पहिलेनेे पेस भेेसकेकोछ ।";
                //}
                //else
                //{
                try
                {
                    if (pro.UpdateSubBudjet(model))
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
            //}
            return RedirectToAction("SubBudgetIndex");
        }

        #endregion

        public ActionResult GetSubBudgetView()
        {
            Sub_Budget_SetupViewModel model = new Sub_Budget_SetupViewModel();
            return PartialView("SubBudget_Add", model);
        }

        [HttpPost]
        public ActionResult GetSubBudgetView(Sub_Budget_SetupViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    pro.InsertSubBudgetSetup(model);
                    var model1 = new Sub_Budget_SetupViewModel();
                    return Json(new { success = true, msg = "Successfully updating Item", dropdown = model1.GetSubBudgetList() }, JsonRequestBehavior.AllowGet);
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
            Sub_Budget_SetupViewModel model = new Sub_Budget_SetupViewModel();
            return PartialView("_SubBudgetName", model);
        }



    }
}