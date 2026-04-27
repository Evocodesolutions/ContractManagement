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
    public class WorkAreaSetupController : Controller
    {
        // GET: Admin/WorkAreaSetup
        PLANNINGEntities ent = new PLANNINGEntities();
        WorkAreaSetupProvider pro = new WorkAreaSetupProvider();

        public ActionResult Index()
        {
            WorkAreaSetupViewModel model = new WorkAreaSetupViewModel();
            model.WorkAreaSetupViewModelList = pro.WorkAreaList();
            return View(model);
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(WorkAreaSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Work_Area_setup.Where(x =>  x.Work_Area_Name_Nepali == model.Work_Area_Name_Nepali && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो विभाग पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.InsertWorkAreaSetup(model))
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
            WorkAreaSetupViewModel model = new WorkAreaSetupViewModel();
            model = pro.GetWorkArea(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(WorkAreaSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Work_Area_setup.Where(x =>  x.Work_Area_Name_Nepali == model.Work_Area_Name_Nepali && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो विभाग पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.UpdateWorkArea(model))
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
            if (pro.DeleteWorkArea(id))
            {
                TempData["SuccessMsg"] = "सफल भयो";
            }
            else
            {
                TempData["Msg"] = "असफल भयो ";
            }
            return RedirectToAction("Index");
        }

        public ActionResult GetWorkAreaView()
        {
            WorkAreaSetupViewModel model = new WorkAreaSetupViewModel();
            return PartialView("WorkArea_Add", model);
        }

        [HttpPost]
        public ActionResult GetWorkAreaView(WorkAreaSetupViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    pro.InsertWorkAreaSetup(model);
                    var model1 = new WorkAreaSetupViewModel();
                    return Json(new { success = true, msg = "Successfully updating Item", dropdown = model1.GetWorkAreaList() }, JsonRequestBehavior.AllowGet);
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