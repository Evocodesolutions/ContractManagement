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
    public class ProjectContractBasicInfoController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        ProjectContractBasicInfoProvider pro = new ProjectContractBasicInfoProvider();
        // GET: Admin/ProjectContractBasicInfo
        public ActionResult Index()
        {
            ProjectContractBasicInfoViewModel model = new ProjectContractBasicInfoViewModel();
            model.ProjectContractBasicInfoViewModelList = pro.ProjectContractBasicInfoList();
            return View(model);
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(ProjectContractBasicInfoViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Project_Contract_BasicInfo.Where(x => x.Project_Contract_BasicInfo_Id == model.Project_Contract_BasicInfo_Id  && x.DeletedDate == null).ToList();

                //var data = ent.Project_Contract_BasicInfo.Where(x => x.Contract_Name_English.ToLower() == model.Contract_Name_English.ToLower() && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    //TempData["Msg"] = "यो ProjectContractBasicInfo पहिलेनेे पेस भेेसकेकोछ ।";

                    try
                    {
                        if (pro.UpdateProjectContractBasicInfo(model))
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
                else
                {
                    try
                    {
                        if (pro.InsertProjectContractBasicInfo(model))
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
            //return RedirectToAction("Index");
            return RedirectToAction("Projects","Projects", new { id = model.Planning_Entry_Id, id1 = model.FiscalYearRecordId });
        }
        public ActionResult Edit(int id)
        {
            ProjectContractBasicInfoViewModel model = new ProjectContractBasicInfoViewModel();
            model = pro.GetProjectContractBasicInfo(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(ProjectContractBasicInfoViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Project_Contract_BasicInfo.Where(x => x.Contract_Name_English.ToLower() == model.Contract_Name_English.ToLower() && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो ProjectContractBasicInfo पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.UpdateProjectContractBasicInfo(model))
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
            if (pro.DeleteProjectContractBasicInfo(id))
            {
                TempData["SuccessMsg"] = "सफल भयो";
            }
            else
            {
                TempData["Msg"] = "असफल भयो ";
            }
            return RedirectToAction("Index");
        }


        #region ajax 
        [HttpPost]
        public JsonResult ajaxCreate(ProjectContractBasicInfoViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Project_Contract_BasicInfo.Where(x => x.Project_Contract_BasicInfo_Id == model.Project_Contract_BasicInfo_Id && x.DeletedDate == null).ToList();

                //var data = ent.Project_Contract_BasicInfo.Where(x => x.Contract_Name_English.ToLower() == model.Contract_Name_English.ToLower() && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    //TempData["Msg"] = "यो ProjectContractBasicInfo पहिलेनेे पेस भेेसकेकोछ ।";

                    try
                    {
                        if (pro.UpdateProjectContractBasicInfo(model))
                        {
                            TempData["SuccessMsg"] = "सफल भयो";
                            return Json(new { success = true, msg = "Successfully updating Item" }, JsonRequestBehavior.AllowGet);

                        }
                        else
                        {
                            TempData["Msg"] = "असफल भयो ";
                            return Json(new { success = false, msg = "Error" }, JsonRequestBehavior.AllowGet);

                        }
                    }
                    catch (Exception e)
                    {
                    }
                }
                else
                {
                    try
                    {
                        if (pro.InsertProjectContractBasicInfo(model))
                        {
                            TempData["SuccessMsg"] = "सफल भयो";
                            return Json(new { success = true, msg = "Successfully updating Item"}, JsonRequestBehavior.AllowGet);

                        }
                        else
                        {
                            TempData["Msg"] = "असफल भयो ";
                            return Json(new { success = false, msg = "Error" }, JsonRequestBehavior.AllowGet);

                        }
                    }
                    catch (Exception e)
                    {
                    }
                }
            }
            //return RedirectToAction("Index");
            return Json(new { success = true, msg = "Successfully updating Item" }, JsonRequestBehavior.AllowGet);

        }
        #endregion
    }
}