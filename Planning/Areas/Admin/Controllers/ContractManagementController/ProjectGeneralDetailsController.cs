
using Planning.Areas.Admin.Models.ContractManagementViewModel;
using Planning.Areas.Admin.Models.NewSetupViewModel;
using Planning.Areas.Admin.Providers.ContractManagementProvider;
using Planning.Areas.Admin.Providers.NewSetupProvider;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Controllers.ContractManagementController
{
    public class ProjectGeneralDetailsController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        ProjectGeneralDetailsProvider pro = new ProjectGeneralDetailsProvider();

        public ActionResult Index(int? Page)
        {
            ProjectGeneralDetailsViewModel model = new ProjectGeneralDetailsViewModel();
            model.ProjectGeneralDetailsList = pro.GetProjectGeneralDetailsList();
            return View(model);
        }

        [HttpGet]
        public ActionResult Create(int? id)
        {
            ProjectGeneralDetailsViewModel model = new ProjectGeneralDetailsViewModel();
            if (id > 0)
            {
                model = pro.GetProjectDetailsId(id ?? 0);
            }

            return View(model);
        }
        [HttpPost]
        public ActionResult Create(ProjectGeneralDetailsViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            else
            {
                var i = pro.InsertUpdate(model);
                return RedirectToAction("Index");
            }
        }
        public ActionResult Details(int id)
        {
            ProjectGeneralDetailsViewModel model = new ProjectGeneralDetailsViewModel();
            model = pro.GetProjectDetailsId(id);
            return View(model);
        }

        //public ActionResult Delete(int id)
        //{
        //    var i = pro.Delete(id);
        //    if (i)
        //    {
        //        TempData["SuccessMsg"] = "Success";

        //    }
        //    else
        //    {
        //        TempData["SuccessMsg"] = "Delete Unsuccess";
        //    }
        //    return RedirectToAction("MeetingIndex");
        //}

    }
}