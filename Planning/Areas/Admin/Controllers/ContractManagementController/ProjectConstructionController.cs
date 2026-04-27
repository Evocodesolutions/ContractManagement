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
    public class ProjectConstructionController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        ProjectConstructionDetailsProvider pro = new ProjectConstructionDetailsProvider();

        public ActionResult Index(int? Page)
        {

            ProjectConstructionDetailsViewModel model = new ProjectConstructionDetailsViewModel();
            model.ProjectConstructionDetailsList = pro.GetProjectConstructionDetailsList();
            return View(model);
        }
        public ActionResult Create(int? id)
        {
            ProjectConstructionDetailsViewModel model = new ProjectConstructionDetailsViewModel();
            if (id > 0)
            {
                model = pro.GetProjectConDetailsId(id ?? 0);
            }

            return View(model);
        }
        [HttpPost]
        public ActionResult Create(ProjectConstructionDetailsViewModel model)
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