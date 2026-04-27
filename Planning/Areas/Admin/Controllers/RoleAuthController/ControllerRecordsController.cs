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
    public class ControllerRecordsController : Controller
    {
        ControllerProviders pro = new ControllerProviders();
        // GET: Admin/ControllerRecords
        public ActionResult Index()
        {
            return View(pro.GetAllControllerRecords());
        }

        public ActionResult Create(int? id)
        {
            ControllerRecordsViewModel model = new ControllerRecordsViewModel();
            if (id != null)
            {
                model = pro.GetControllerRecordsByid(id);
            }
            else
            {
                model.ControllerId = 0;
            }
            return View(model);
        }

        [HttpPost]
        public ActionResult Create(ControllerRecordsViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["msg"] = "Please Fill All Mendatory Fields";
                return View(model);
            }
            if (model.ControllerId > 0)
            {
                model.UpdatedBy = User.Identity.GetUserId();
                if (pro.UpdateControllerRecords(model))
                {
                    TempData["msg"] = "Update SuccessFully";
                }
            }
            else
            {
                model.CreatedBy = User.Identity.GetUserId();
                if (pro.InsertControllerRecords(model))
                {
                    TempData["msg"] = "Insert SuccessFully";
                }
            }
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            ControllerRecordsViewModel model = new ControllerRecordsViewModel();
            model.ControllerId = id;
            model.DeletedBy = User.Identity.GetUserId();
            if (pro.SoftDeleteControllerRecords(model))
            {
                TempData["msg"] = "Delete SuccessFully";
            }
            return RedirectToAction("Index");
        }
    }
}