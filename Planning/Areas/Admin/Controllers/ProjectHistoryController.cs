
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
    public class ProjectHistoryController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        ProjectHistoryProvider pro = new ProjectHistoryProvider();

        public ActionResult Index(int? Page)
        {

            ProjectHistoryViewModel model = new ProjectHistoryViewModel();
            model.ProjectHistoryList = pro.GetProjectHistoryList();
            return View(model);
        }
        public ActionResult Create(int? id)
        {
            ProjectHistoryViewModel model = new ProjectHistoryViewModel();
            if (id > 0)
            {
                model = pro.GetProjectHistoryById(id ?? 0);
            }

            return View(model);
        }
        [HttpPost]
        public ActionResult Create(ProjectHistoryViewModel model)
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
      
    }
}