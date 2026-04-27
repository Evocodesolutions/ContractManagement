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
    public class MunicipalitySetupController : Controller
    {

        PLANNINGEntities ent = new PLANNINGEntities();
        MunicipalitySetupProvider pro = new MunicipalitySetupProvider();
        // GET: Admin/MunicipalitySetup
        public ActionResult Index()
        {
            MunicipalitySetupViewModel model = new MunicipalitySetupViewModel();
            model.MunicipalitySetupViewModelList = pro.MunicipalityList();
            return View(model);
        }
        public ActionResult Create()
        {
            MunicipalitySetupViewModel model = new MunicipalitySetupViewModel();
            return View(model);
        }
        [HttpPost]
        public ActionResult Create(MunicipalitySetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Municipality_Setup.Where(x => (x.Municipality_Name_English.ToLower() == model.Municipality_Name_English.ToLower() && x.Municipality_Name_Nepali == model.Municipality_Name_Nepali) && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो Municipality पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.InsertMunicipality(model))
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
            MunicipalitySetupViewModel model = new MunicipalitySetupViewModel();
            model = pro.GetMunicipality(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(MunicipalitySetupViewModel model)
        {
            if (ModelState.IsValid)
            {
              //  var data = ent.Municipality_Setup.Where(x => (x.Municipality_Name_English.ToLower() == model.Municipality_Name_English.ToLower() && x.Municipality_Name_Nepali == model.Municipality_Name_Nepali) && x.DeletedDate == null).ToList();
                //if (data.Count() > 0)
                //{
                //    TempData["Msg"] = "यो Municipality पहिलेनेे पेस भेेसकेकोछ ।";
                //}
                //else
                //{
                    try
                    {
                        if (pro.UpdateMunicipality(model))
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
         //   }
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            if (pro.DeleteMunicipality(id))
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