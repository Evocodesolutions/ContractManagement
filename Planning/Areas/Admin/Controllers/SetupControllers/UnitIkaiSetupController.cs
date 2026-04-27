using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Planning.Areas.Admin.Providers.UnitIkaiProviders;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Controllers.UnitIkaiSetupController
{
    [Authorize]
    public class UnitIkaiSetupController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        UnitIkaiSetupProvider pro = new UnitIkaiSetupProvider();
        // GET: UnitIkaiSetup
        public ActionResult Index()
        {
            UnitIkaiSetupModel model = new UnitIkaiSetupModel();
            model.UnitIkaiSetupList = pro.UnitIkaiSetupList();
            return View(model);
        }

        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(UnitIkaiSetupModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (pro.InsertUnitIkaiSetup(model))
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
            UnitIkaiSetupModel model = new UnitIkaiSetupModel();
            model = pro.GetUnitIkaiSetup(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(UnitIkaiSetupModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (pro.UpdateUnitIkaiSetup(model))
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
            if (pro.DeleteUnitIkaiSetup(id))
            {
                TempData["SuccessMsg"] = "सफल भयो";
            }
            else
            {
                TempData["Msg"] = "असफल भयो ";
            }
            return RedirectToAction("Index");
        }

        public ActionResult GetUnitIkaiView()
        {
            UnitIkaiSetupModel model = new UnitIkaiSetupModel();
            return PartialView("UnitIkaiSetup_Add", model);
        }

        [HttpPost]
        public ActionResult GetUnitIkaiView(UnitIkaiSetupModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    pro.InsertUnitIkaiSetup(model);
                    var model1 = new UnitIkaiSetupModel();
                    return Json(new { success = true, msg = "Successfully updating Item", dropdown = model1.GetUnitIkaiList() }, JsonRequestBehavior.AllowGet);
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