using Microsoft.AspNet.Identity;
using Planning.Areas.Admin.Models.RoleAuthViewModel;
using Planning.Areas.Admin.Providers.RoleAuthProvider;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Controllers.RoleAuthController
{
    public class ActionRecordsController : Controller
    {
        ActionRecordsProvider pro = new ActionRecordsProvider();
        // GET: Admin/ActionRecords
        public ActionResult Index()
        {
            return View(pro.GetAllActionRecords());
        }

        public ActionResult Create(int? id)
        {
            ActionRecordsViewModel model = new ActionRecordsViewModel();
            if (id != null)
            {
                model = pro.GetActionRecordsById(id);
            }
            else
            {
                model.ActionId = 0;
            }
            return View(model);
        }

        [HttpPost]
        public ActionResult Create(ActionRecordsViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["msg"] = "Please Fill All Mendatory Fields";
                return View(model);
            }

            if (model.ActionId > 0)
            {
                model.UpdatedBy = User.Identity.GetUserId();
                if (pro.UpdateActionRecords(model))
                {
                    TempData["msg"] = "Update SuccessFully";
                }
            }
            else
            {
                model.CreatedBy = User.Identity.GetUserId();
                if (pro.InsertActionRecords(model))
                {
                    TempData["msg"] = "Insert SuccessFully";
                }
            }
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            ActionRecordsViewModel model = new ActionRecordsViewModel();
            model.ActionId = id;
            model.DeletedBy = User.Identity.GetUserId();
            if (pro.SoftDeletActionRecords(model))
            {
                TempData["msg"] = "Delete SuccessFully";
            }
            return RedirectToAction("Index");
        }
    }
}