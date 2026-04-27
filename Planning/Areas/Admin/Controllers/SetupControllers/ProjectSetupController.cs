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
    public class ProjectSetupController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        ProjectSetupProvider pro = new ProjectSetupProvider();
        
        // GET: Admin/ProjectSetup
        public ActionResult Index()
        {
            ProjectSetupViewModel model = new ProjectSetupViewModel();
            model.ProjectSetupViewModelList = pro.ProjectList();
            return View(model);
        }
        public ActionResult Create()
        {
            ProjectSetupViewModel model = new ProjectSetupViewModel();
            return View(model);
        }
        [HttpPost]
        public ActionResult Create(ProjectSetupViewModel model)
        {
            //var errors = ModelState.Where(x => x.Value.Errors.Count > 0).Select(x => new { x.Key, x.Value.Errors }).ToArray();

            if (ModelState.IsValid)
            {
                var data = ent.Project_Setup.Where(x => x.Project_Code.ToLower() == model.Project_Code.ToLower() && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो योजना पहिलानै राखिसकेको छ!!";
                }
                else
                {
                    try
                    {
                        if (pro.InsertProjectSetup(model))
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
            ProjectSetupViewModel model = new ProjectSetupViewModel();
            model = pro.GetProject(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(ProjectSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Project_Setup.Where(x => x.Project_Code.ToLower() == model.Project_Code.ToLower() && x.DeletedDate == null).FirstOrDefault();
                if (data != null && data.Project_Code != model.Project_Code)
                {
                    TempData["Msg"] = "यो योजना पहिलानै राखिसकेको छ!!";
                }
                else
                {
                    try
                    {
                        if (pro.UpdateProject(model))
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
            if (pro.DeleteProject(id))
            {
                TempData["SuccessMsg"] = "सफल भयो";
            }
            else
            {
                TempData["Msg"] = "असफल भयो ";
            }
            return RedirectToAction("Index");
        }

        public ActionResult GetProjectView()
        {
            ProjectSetupViewModel model = new ProjectSetupViewModel();
            return PartialView("Project_Add", model);
        }
        
        [HttpPost]
        public ActionResult GetProjectView(ProjectSetupViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    pro.InsertProjectSetup(model);
                    var model1 = new ProjectSetupViewModel();
                    return Json(new { success = true, msg = "Successfully updating Item", dropdown = model1.GetProjectList() }, JsonRequestBehavior.AllowGet);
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