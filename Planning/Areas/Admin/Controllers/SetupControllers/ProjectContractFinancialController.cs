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
    public class ProjectContractFinancialController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        ProjectContractFinancialProvider pro = new ProjectContractFinancialProvider();
        // GET: Admin/ProjectContractFinancial
        public ActionResult Index()
        {
            ProjectContractFinancialViewModel model = new ProjectContractFinancialViewModel();
            model.ProjectContractFinancialViewModelList = pro.ProjectContractFinancialList();
            return View(model);
        }
        public ActionResult Create(/*int? id*/)
        {
            ProjectContractFinancialViewModel model = new ProjectContractFinancialViewModel();
            //model.SourceList = pro.PlanningEntrySourceList(id??0);
            return View(model);
        }
        [HttpPost]
        public ActionResult Create(ProjectContractFinancialViewModel model)
        {

            if (ModelState.IsValid)
            {
                //var data = ent.Project_Contract_Financial.Where(x => x.Municipality_Name_English.ToLower() == model.Municipality_Name_English.ToLower() && x.DeletedeDate == null).ToList();
                //if (data.Count() > 0)
                //{
                //    TempData["Msg"] = "यो Municipality पहिलेनेे पेस भेेसकेकोछ ।";
                //}
                //else
                //{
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
                    if (pro.InsertProjectContractFinancial(model))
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
                // }
            }
            return RedirectToAction("Index");
        }
        public ActionResult Edit(int id)
        {
            ProjectContractFinancialViewModel model = new ProjectContractFinancialViewModel();
            model = pro.GetProjectContractFinancial(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(ProjectContractFinancialViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (pro.UpdateProjectContractFinancial(model))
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
            if (pro.DeleteProjectContractFinancial(id))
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