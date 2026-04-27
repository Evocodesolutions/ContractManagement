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
    public class Organization_Detail_SetUpController : Controller
    {
        //
        // GET: /Admin/Organization_Detail_SetUp/
        PLANNINGEntities ent = new PLANNINGEntities();
        Organization_Detail_SetUpProvider pro = new Organization_Detail_SetUpProvider();
        public ActionResult Index()
        {
            Organization_Detail_SetUpViewModel model = new Organization_Detail_SetUpViewModel();
            model.Organization_Detail_SetUpViewModelList = pro.OrganigationDetailList();
            return View(model);
        }

        public ActionResult CreateOrganization_Detail(int? id)
        {
            Organization_Detail_SetUpViewModel model = new Organization_Detail_SetUpViewModel();
            model.OrganizationTypes = pro.GetOrganizationTypes();
            model.SadashyaSamitiList = pro.GetUpabhoktaSadashyaSamitiList(id ?? 0);
            return View(model);
        }
        [HttpPost]
        public ActionResult CreateOrganization_Detail(Organization_Detail_SetUpViewModel model)
        {
            var errors = ModelState.Where(x => x.Value.Errors.Count > 0).Select(x => new { x.Key, x.Value.Errors }).ToArray();
            if (ModelState.IsValid)
            {
                var data = ent.Organization_Detail_SetUp.Where(x => x.Organization_Detail_Id == model.Organization_Detail_Id && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो संगठन पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.InsertOrganization_Detail(model))
                        {
                            TempData["SuccessMsg"] = "सफल भयो";
                        }
                        else
                        {
                            TempData["Msg"] = "असफल भयो !!! कृपया नागरिकता नम्बर जाँच गर्नुहोस्";
                        }
                    }
                    catch (Exception e)
                    {
                    }
                }
            }
            return RedirectToAction("Index");
        }



        public ActionResult ajaxCreateOrganization_Detail(int? id)
        {
            Organization_Detail_SetUpViewModel model = new Organization_Detail_SetUpViewModel();
            model.OrganizationTypes = pro.GetOrganizationTypes();
            model.SadashyaSamitiList = pro.GetUpabhoktaSadashyaSamitiList(id ?? 0);
            // return Json(model, JsonRequestBehavior.AllowGet);
            return PartialView("_AddOrganizationDetails", model);
        }
        [HttpPost]
        public ActionResult ajaxCreateOrganization_Detail(Organization_Detail_SetUpViewModel model)
        {
            var errors = ModelState.Where(x => x.Value.Errors.Count > 0).Select(x => new { x.Key, x.Value.Errors }).ToArray();
            //if (ModelState.IsValid)
            //{
            model.Organization_Detail_Id = 0;
            var data = ent.Organization_Detail_SetUp.Where(x => x.Organization_Detail_Id == model.Organization_Detail_Id && x.DeletedDate == null).ToList();
            if (data.Count() > 0)
            {
                TempData["Msg"] = "यो संगठन पहिलेनेे पेस भेेसकेकोछ ।";
            }
            else
            {
                try
                {
                    if (pro.InsertOrganization_Detail(model))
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
                    return Json("error", JsonRequestBehavior.AllowGet);
                }
            }
            // }
            return Json(new { success = true, msg = "Successfully updating Item" }, JsonRequestBehavior.AllowGet);
            //return Json("1", JsonRequestBehavior.AllowGet);
        }

        public ActionResult EditOrganizationDetail(int id)
        {
            Organization_Detail_SetUpViewModel model = new Organization_Detail_SetUpViewModel();
            model = pro.GetOrganizationById(id);
            // var list =

            model.SadashyaSamitiList = pro.GetUpabhoktaSadashyaSamitiList(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult EditOrganizationDetail(Organization_Detail_SetUpViewModel model)
            {
            var errors = ModelState.Where(x => x.Value.Errors.Count > 0).Select(x => new { x.Key, x.Value.Errors }).ToArray();
            if (ModelState.IsValid)
            {
                try
                {
                    if (pro.UpdateOrganigationDetail(model))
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
            if (pro.DeleteOrganigationDetail(id))
            {
                TempData["SuccessMsg"] = "सफल भयो";
            }
            else
            {
                TempData["Msg"] = "असफल भयो ";
            }
            return RedirectToAction("Index");
        }

        public ActionResult loadformByTypeId(int id)
        {
            Organization_Detail_SetUpViewModel model = new Organization_Detail_SetUpViewModel();
            // model.SadashyaSamitiList = pro.GetUpabhoktaSadashyaSamitiList();
            if (id == 1)
            {
                return PartialView("_UpabhoktaSamiti", model);
            }
            else
            {
                return PartialView("Organization_Detail_Add", model);
            }

        }
        public ActionResult ProjectViewloadformByTypeIdp(int id)
        {
            Organization_Detail_SetUpViewModel model = new Organization_Detail_SetUpViewModel();
            // model.SadashyaSamitiList = pro.GetUpabhoktaSadashyaSamitiList();
            if (id == 1)
            {
                model.Organization_Type_Id = 1;
                return PartialView("_newUpabhoktaSamithi", model);
            }
            else
            {
                model.Organization_Type_Id = 2;
                return PartialView("_newOrganization_Detail_add", model);
            }

        }
        public ActionResult AddMore()
        {
            Organization_Detail_SetUpViewModel model = new Organization_Detail_SetUpViewModel();
            return PartialView("_UpabhoktaSamitiSadashya", model);
        }

        public ActionResult GetOrganigationView(int? id)
        {
            Organization_Detail_SetUpViewModel model = new Organization_Detail_SetUpViewModel();
            model.OrganizationTypes = pro.GetOrganizationTypes();
            model.SadashyaSamitiList = pro.GetUpabhoktaSadashyaSamitiList(id ?? 0);
            return PartialView("_AddOrganizationDetails", model);
        }
        [HttpPost]
        public ActionResult GetOrganigationView(Organization_Detail_SetUpViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    pro.InsertOrganization_Detail(model);
                    var model1 = new Organization_Detail_SetUpViewModel();
                    return Json(new { success = true, msg = "Successfully updating Item", dropdown = model1.GetList() }, JsonRequestBehavior.AllowGet);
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


        public ActionResult DetailOrganizationDetail(int id)
        {
            _ = new Organization_Detail_SetUpViewModel();
            Organization_Detail_SetUpViewModel model = pro.GetOrganizationById(id);
            // var list =

            model.SadashyaSamitiList = pro.GetUpabhoktaSadashyaSamitiList(id);
            return PartialView("_detailOrganizations", model);
        }

        public ActionResult OrganizationDetailDescription(int id)
        {
            _ = new Organization_Detail_SetUpViewModel();
            Organization_Detail_SetUpViewModel model = pro.GetOrganizationById(id);
            model.SadashyaSamitiList = pro.GetUpabhoktaSadashyaSamitiList(id);
            return View(model);
        }
    }
}