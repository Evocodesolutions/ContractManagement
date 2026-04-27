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
    public class DistrictSetupController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        DistrictSetupProvider pro = new DistrictSetupProvider();
        // GET: Admin/DistrictSetup
        public ActionResult Index()
        {
            DistrictSetupViewModel model = new DistrictSetupViewModel();
            model.DistrictSetupViewModelList = pro.DistrictList();
            return View(model);
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(DistrictSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.District_Setup.Where(x => (x.District_Code == model.District_Code && x.State_ID == model.State_ID && x.DeletedDate == null)||( x.District_Name_Nepali==model.District_Name_Nepali && x.State_ID == model.State_ID && x.DeletedDate == null)).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो जिल्ला पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.InsertDistrictSetup(model))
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
            DistrictSetupViewModel model = new DistrictSetupViewModel();
            model = pro.GetDistrict(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(DistrictSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.District_Setup.Where(x => x.District_Name_Nepali==model.District_Name_Nepali && x.State_ID == model.State_ID && x.DeletedDate == null && x.District_Code==model.District_Code).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो जिल्ला पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.UpdateDistrict(model))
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
            if (pro.DeleteDistrict(id))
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