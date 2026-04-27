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
    public class StateSetupController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        StateSetupProvider pro = new StateSetupProvider();
        // GET: Admin/StateSetup
        public ActionResult Index()
        {
            StateSetupViewModel model = new StateSetupViewModel();
            model.StateSetupViewModelList = pro.StateList();
            return View(model);
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(StateSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.State_Setup.Where(x => (x.State_Name_Nepali==model.State_Name_Nepali && x.State_code == model.State_code && x.DeletedDate == null)||(x.State_Name_Nepali==model.State_Name_Nepali && x.DeletedDate == null)).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो प्रदेस पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.InsertStateSetup(model))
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
            StateSetupViewModel model = new StateSetupViewModel();
            model = pro.GetState(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(StateSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.State_Setup.Where(x => (x.State_Name_Nepali==model.State_Name_Nepali && x.State_code == model.State_code && x.DeletedDate == null)||(x.State_Name_Nepali==model.State_Name_Nepali && x.DeletedDate == null)).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो प्रदेस पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.UpdateState(model))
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
                        string msg = e.Message;
                    }
                }
            }
            return RedirectToAction("Index");
        }
        public ActionResult Delete(int id)
        {
            if (pro.DeleteState(id))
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