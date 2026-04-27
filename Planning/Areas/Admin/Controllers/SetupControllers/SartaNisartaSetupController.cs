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
    public class SartaNisartaSetupController : Controller
    {
        // GET: Admin/SartaNisartaSetup
        PLANNINGEntities ent = new PLANNINGEntities();
        SartaNisartaSetupProvider pro = new SartaNisartaSetupProvider();
        public ActionResult Index()
        {
            SartaNisartaSetupViewModel model = new SartaNisartaSetupViewModel();
            model.SartaNisartaSetupViewModellist = pro.SartaNisartaList();
            return View(model);
        }
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(SartaNisartaSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Demand_NoDemand.Where(x => (x.Name_English.ToLower() == model.Name_English.ToLower() && x.Name_Nepali == model.Name_Nepali) && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो शसर्त/निशर्त पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.InsertSartaNisarta(model))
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
            SartaNisartaSetupViewModel model = new SartaNisartaSetupViewModel();
            model = pro.GetSartaNisarta(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(SartaNisartaSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Demand_NoDemand.Where(x => (x.Name_English.ToLower() == model.Name_English.ToLower() && x.Name_Nepali == model.Name_Nepali) && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो शसर्त/निशर्त पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.UpdateSartaNisarta(model))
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
            if (pro.DeleteSartaNisarta(id))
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