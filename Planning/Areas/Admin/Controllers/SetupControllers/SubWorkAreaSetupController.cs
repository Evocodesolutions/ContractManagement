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
    public class SubWorkAreaSetupController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        SubWorkAreaSetupProvider pro = new SubWorkAreaSetupProvider();
        // GET: Admin/SubWorkAreaSetup
        public ActionResult Index()
        {
            SubWorkAreaSetupViewModel model = new SubWorkAreaSetupViewModel();
            model.SubWorkAreaSetupViewModelList = pro.SubWorkAreaList();
            return View(model);
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(SubWorkAreaSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Sub_Work_Area_Setup.Where(x => x.Sub_Work_Area_Name_English.ToLower() == model.Sub_Work_Area_Name_English.ToLower() && x.Sub_Work_Area_Name_Nepali == model.Sub_Work_Area_Name_Nepali && x.Sub_Work_Area_SetupId == model.Sub_Work_Area_SetupId && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो उप कार्य क्षेत्र पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.InsertSubWorkArea(model))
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
            SubWorkAreaSetupViewModel model = new SubWorkAreaSetupViewModel();
            model = pro.GetSubWorkArea(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(SubWorkAreaSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Sub_Work_Area_Setup.Where(x => x.Sub_Work_Area_Name_English.ToLower() == model.Sub_Work_Area_Name_English.ToLower() && x.Sub_Work_Area_Name_Nepali == model.Sub_Work_Area_Name_Nepali && x.Sub_Work_Area_SetupId == model.Sub_Work_Area_SetupId && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो उप कार्य क्षेत्र पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.UpdateSubWorkArea(model))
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
            if (pro.DeleteSubWorkArea(id))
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