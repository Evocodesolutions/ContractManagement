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
    public class MunicipalityTypeSetupController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        MunicipalityTypeSetupProvider pro = new MunicipalityTypeSetupProvider();
        // GET: Admin/MunicipalityTypeSetup
        public ActionResult Index()
        {
            MunicipalityTypeSetupViewModel model = new MunicipalityTypeSetupViewModel();
            model.MunicipalityTypeSetupViewModelList = pro.MunicipalityTypeList();
            return View(model);
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(MunicipalityTypeSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.MunicipalityType_Setup.Where(x => (x.MunicipalityType_Name_English.ToLower() == model.MunicipalityType_Name_English.ToLower() && x.MunicipalityType_Name_Nepali == model.MunicipalityType_Name_Nepali) && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो विभाग पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.InsertMunicipalityType(model))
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
            MunicipalityTypeSetupViewModel model = new MunicipalityTypeSetupViewModel();
            model = pro.GetMunicipalityType(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(MunicipalityTypeSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.MunicipalityType_Setup.Where(x => (x.MunicipalityType_Name_English.ToLower() == model.MunicipalityType_Name_English.ToLower() && x.MunicipalityType_Name_Nepali == model.MunicipalityType_Name_Nepali) && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो विभाग पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.UpdateMunicipalityType(model))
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
            if (pro.DeleteMunicipalityType(id))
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