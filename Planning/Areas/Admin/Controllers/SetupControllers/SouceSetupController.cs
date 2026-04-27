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
    public class SourceSetupController : Controller
    {
        //
        // GET: /Admin/SouceSetup/
        PLANNINGEntities ent = new PLANNINGEntities();
        BudgetSetupProvider pro = new BudgetSetupProvider();
        public ActionResult Index()
        {
            SourceSetupViewModel model = new SourceSetupViewModel();
            model.SourceSetupViewModelList = pro.SourceList();
            return View(model);
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(SourceSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Source_Setup.Where(x => (x.Source_Id == model.Source_Id && x.DeletedDate == null)||(x.Source_Name_Nepali == model.Source_Name_Nepali && x.DeletedDate == null)).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो स्रोत पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.InsertSourceSetup(model))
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


        public ActionResult Delete(int id)
        {
            if (pro.DeleteSource(id))
            {
                TempData["SuccessMsg"] = "सफल भयो";
            }
            else
            {
                TempData["Msg"] = "असफल भयो ";
            }
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            SourceSetupViewModel model = new SourceSetupViewModel();
            model = pro.GetSourceById(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(SourceSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Source_Setup.Where(x => x.Source_Name_Nepali == model.Source_Name_Nepali && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो स्रोत पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.UpdateSource(model))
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

        public ActionResult GetSourceView()
        {
            SourceSetupViewModel model = new SourceSetupViewModel();
            return PartialView("source_Add", model);
        }

        [HttpPost]
        public ActionResult GetSourceView(SourceSetupViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    pro.InsertSourceSetup(model);
                    var model1 = new SourceSetupViewModel();
                    return Json(new { success = true, msg = "Successfully updating Item", dropdown = model1.GetSourceList() }, JsonRequestBehavior.AllowGet);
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