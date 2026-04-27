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
    public class SourceTypeController : Controller
    {
        //
        // GET: /Admin/SourceType/
        PLANNINGEntities ent = new PLANNINGEntities();
        BudgetSetupProvider pro = new BudgetSetupProvider();
        public ActionResult Index()
        {
            return View();
        }

        #region Source type setup

        public ActionResult SourceTypeIndex()
        {
            SourceTypeSetupViewModel model = new SourceTypeSetupViewModel();
            model.SourceTypeSetupViewModelList = pro.SourceTypeList();
            return View(model);
        }
        public ActionResult CreateSourceType()
        {
            return View();
        }
        [HttpPost]
        public ActionResult CreateSourceType(SourceTypeSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Source_Type_Setup.Where(x => x.Source_Type_Name_Nepali==model.Source_Type_Name_Nepali && x.Source_Id==model.Source_Id && x.Source_Sub_Type_Id==model.Source_Sub_Type_Id && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो स्रोत प्रकार पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.InsertSourceTypeSetup(model))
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
            return RedirectToAction("SourceTypeIndex");
        }

        public ActionResult DeleteSourceType(int id)
        {
            if (pro.DeleteSourceType(id))
            {
                TempData["SuccessMsg"] = "सफल भयो";
            }
            else
            {
                TempData["Msg"] = "असफल भयो ";
            }
            return RedirectToAction("SourceTypeIndex");
        }

        public ActionResult EditSourceType(int id)
        {
            SourceTypeSetupViewModel model = new SourceTypeSetupViewModel();
            model = pro.GetSourceTypeById(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult EditSourceType(SourceTypeSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Source_Type_Setup.Where(x => x.Source_Type_Name_Nepali==model.Source_Type_Name_Nepali && x.Source_Id==model.Source_Id && x.Source_Sub_Type_Id==model.Source_Sub_Type_Id && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो स्रोत प्रकार पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                {
                    if (pro.UpdateSourceType(model))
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
            return RedirectToAction("SourceTypeIndex");
        }

        public ActionResult GetSourceTypeView()
        {
            SourceTypeSetupViewModel model = new SourceTypeSetupViewModel();
            return PartialView("sourceType_Add", model);
        }

        [HttpPost]
        public ActionResult GetSourceTypeView(SourceTypeSetupViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    pro.InsertSourceTypeSetup(model);
                    var model1 = new SourceTypeSetupViewModel();
                    return Json(new { success = true, msg = "Successfully updating Item", dropdown = model1.GetSourceTypeList() }, JsonRequestBehavior.AllowGet);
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

        #endregion
    }
}