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
    public class BeneficiariesGroupSetupController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        BeneficiariesGroupSetupProvider pro = new BeneficiariesGroupSetupProvider();
        // GET: Admin/BeneficiariesGroupSetup
        public ActionResult Index()
        {
            BeneficiariesGroupSetupViewModel model = new BeneficiariesGroupSetupViewModel();
            model.BeneficiariesGroupSetupViewModelList = pro.BeneficiariesGroupList();
            return View(model);
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(BeneficiariesGroupSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Beneficiaries_Group_Setup.Where(x => x.Beneficiaries_Group_code == model.Beneficiaries_Group_code && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो लाभान्वित समुह पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.InsertBeneficiariesGroupSetup(model))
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
            BeneficiariesGroupSetupViewModel model = new BeneficiariesGroupSetupViewModel();
            model = pro.GetBeneficiariesGroup(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(BeneficiariesGroupSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                //var data = ent.Beneficiaries_Group_Setup.Where(x => x.Beneficiaries_Group_code == model.Beneficiaries_Group_code && x.DeletedDate == null).ToList();
                //if (data.Count() > 0)
                //{
                //    TempData["Msg"] = "यो लाभान्वित समुह पहिलेनेे पेस भेेसकेकोछ ।";
                //}
                //else
                //{
                    try
                    {
                        if (pro.UpdateBeneficiariesGroup(model))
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
                //}
            }
            return RedirectToAction("Index");
        }
        public ActionResult Delete(int id)
        {
            if (pro.DeleteBeneficiariesGroup(id))
            {
                TempData["SuccessMsg"] = "सफल भयो";
            }
            else
            {
                TempData["Msg"] = "असफल भयो ";
            }
            return RedirectToAction("Index");
        }

        public ActionResult GetBeneficiariesGroupView()
        {
            BeneficiariesGroupSetupViewModel model = new BeneficiariesGroupSetupViewModel();
            return PartialView("BeneficiariesGroup_Add", model);
        }

        [HttpPost]
        public ActionResult GetBeneficiariesGroupView(BeneficiariesGroupSetupViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    pro.InsertBeneficiariesGroupSetup(model);
                    var model1 = new BeneficiariesGroupSetupViewModel();
                    return Json(new { success = true, msg = "Successfully updating Item", dropdown = model1.GetBeneficiariesGroupList() }, JsonRequestBehavior.AllowGet);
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