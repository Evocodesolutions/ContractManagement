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
    public class KaryakramSetupController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        KaryakramSetupProvider pro = new KaryakramSetupProvider();
        // GET: Admin/KaryakramSetup
        public ActionResult Index()
        {
            KaryakramSetupViewModel model = new KaryakramSetupViewModel();
            model.KaryakramSetupViewModelList = pro.KaryakramList();
            return View(model);
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(KaryakramSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (pro.InsertKaryakramSetup(model))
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
            return RedirectToAction("Index");
        }
        public ActionResult Edit(int id)
        {
            KaryakramSetupViewModel model = new KaryakramSetupViewModel();
            model = pro.GetKaryakram(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(KaryakramSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (pro.UpdateKaryakram(model))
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
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            if (pro.DeleteKaryakram(id))
            {
                TempData["SuccessMsg"] = "सफल भयो";
            }
            else
            {
                TempData["Msg"] = "असफल भयो ";
            }
            return RedirectToAction("Index");
        }

        public ActionResult GetKaryakramView()
        {
            KaryakramSetupViewModel model = new KaryakramSetupViewModel();
            return PartialView("Karyakram_Add", model);
        }

        [HttpPost]
        public ActionResult GetKaryakramView(KaryakramSetupViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    pro.InsertKaryakramSetup(model);
                    var model1 = new KaryakramSetupViewModel();
                    return Json(new { success = true, msg = "Successfully updating Item", dropdown = model1.GetKaryakramList() }, JsonRequestBehavior.AllowGet);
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