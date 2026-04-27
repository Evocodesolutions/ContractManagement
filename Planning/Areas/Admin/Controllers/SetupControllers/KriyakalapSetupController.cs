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
    public class KriyakalapSetupController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        KriyakalapSetupProvider pro = new KriyakalapSetupProvider();
        // GET: Admin/KriyakalapSetup
        public ActionResult Index()
        {
            KriyakalapSetupViewModel model = new KriyakalapSetupViewModel();
            model.KriyakalapSetupViewModelList = pro.KriyakalapList();
            return View(model);
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(KriyakalapSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (pro.InsertKriyakalapSetup(model))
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
            KriyakalapSetupViewModel model = new KriyakalapSetupViewModel();
            model = pro.GetKriyakalap(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(KriyakalapSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (pro.UpdateKriyakalap(model))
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
            if (pro.DeleteKriyakalap(id))
            {
                TempData["SuccessMsg"] = "सफल भयो";
            }
            else
            {
                TempData["Msg"] = "असफल भयो ";
            }
            return RedirectToAction("Index");
        }
    }
}