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
    public class ProjectTechnicalController : Controller
    {

        PLANNINGEntities ent = new PLANNINGEntities();
        ProjectTechnicalProvider pro = new ProjectTechnicalProvider();
        // GET: Admin/ProjectTechnical
        public ActionResult Index()
        {
            ProjectTechnicalViewModel model = new ProjectTechnicalViewModel();
            model.ProjectTechnicalViewModelList = pro.ProjectTechnicalList();
            return View(model);
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(ProjectTechnicalViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (model.Status == true)
                    {
                        model.Status = model.Status;
                    }
                    else
                    {
                        model.Status = model.TechnicalStatus;
                    }
                    if (pro.InsertProjectTechnical(model))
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
        public ActionResult Edit(int id)
        {
            ProjectTechnicalViewModel model = new ProjectTechnicalViewModel();
            model = pro.GetProjectTechnical(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(ProjectTechnicalViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (pro.UpdateProjectTechnical(model))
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
            if (pro.DeleteProjectTechnical(id))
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