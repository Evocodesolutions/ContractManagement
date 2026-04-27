using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Areas.Admin.Providers.SetupProviders;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Controllers.SetupControllers
{
    [Authorize]
    public class ExecuterSetupController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        ExecuterSetupProvider pro = new ExecuterSetupProvider();
        // GET: Admin/ExecuterSetup
        public ActionResult Index()
        {
            ExecuterSetupViewModel model = new ExecuterSetupViewModel();
            model.ExecuterSetupViewModelList = pro.ExecuterList();
            return View(model);
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(ExecuterSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Executer_Setup.Where(x => x.Executer_Name_English.ToLower() == model.Executer_Name_English.ToLower() && x.Executer_Name_Nepali==model.Executer_Name_Nepali && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो कार्यान्वयन पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.InsertExecuterSetup(model))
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
            return RedirectToAction("Index");
        }
        public ActionResult Edit(int id)
        {
            ExecuterSetupViewModel model = new ExecuterSetupViewModel();
            model = pro.GetExecuter(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(ExecuterSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Executer_Setup.Where(x => x.Executer_Name_English.ToLower() == model.Executer_Name_English.ToLower() && x.Executer_Name_Nepali == model.Executer_Name_Nepali && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो कार्यान्वयन पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.UpdateExecuter(model))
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
                        string msg = e.Message;
                    }
                }
            }
            return RedirectToAction("Index");
        }
        public ActionResult Delete(int id)
        {
            if (pro.DeleteExecuter(id))
            {
                TempData["SuccessMsg"] = "सफल भयो";
            }
            else
            {
                TempData["Msg"] = "असफल भयो ";
            }
            return RedirectToAction("Index");
        }

        public ActionResult GetExecuterView()
        {
            ExecuterSetupViewModel model = new ExecuterSetupViewModel();
            return PartialView("Executer_Add", model);
        }

        [HttpPost]
        public ActionResult GetExecuterView(ExecuterSetupViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    pro.InsertExecuterSetup(model);
                    var model1 = new ExecuterSetupViewModel();
                    return Json(new { success = true, msg = "Successfully updating Item", dropdown = model1.GetExecuterList() }, JsonRequestBehavior.AllowGet);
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

    }
}