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
    public class TargetGroupSetupController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        TargetGroupSetupProvider pro = new TargetGroupSetupProvider();

        public ActionResult Index()
        {
            TargetGroupSetupViewModel model = new TargetGroupSetupViewModel();
            model.TargetGroupSetupViewModelList = pro.TargetGroupSetupList();
            return View(model);
        }

        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(TargetGroupSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Target_Group_Setup.Where(x => x.Target_Group_code.ToLower() == model.Target_Group_code.ToLower() && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो विभाग पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.InsertTargetGroupSetup(model))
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
            TargetGroupSetupViewModel model = new TargetGroupSetupViewModel();
            model = pro.GetTargetGroupSetup(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(TargetGroupSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Target_Group_Setup.Where(x => x.Target_Group_code.ToLower() == model.Target_Group_code.ToLower() && x.DeletedDate == null).ToList();
                if (data.Count() < 0)
                {
                    TempData["Msg"] = "यो विभाग पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.UpdateTargetGroupSetup(model))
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
            if (pro.DeleteTargetGroup(id))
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