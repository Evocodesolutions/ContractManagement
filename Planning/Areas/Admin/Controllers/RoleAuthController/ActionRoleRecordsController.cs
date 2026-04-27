using Microsoft.AspNet.Identity;
using Planning.Areas.Admin.Models.RoleAuthViewModel;
using Planning.Areas.Admin.Providers.RoleAuthProvider;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Controllers.RoleAuthController
{
    public class ActionRoleRecordsController : Controller
    {
        ActionRoleRecordsProvider pro = new ActionRoleRecordsProvider();
        // GET: Admin/ActionRoleRecords
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Create(string id)
        {
            ActionRoleRecordsViewModel model = new ActionRoleRecordsViewModel(); ;
            model.Role_Id = id;
            model.ActionRoleBaseStatusList = pro.GetRoleWiseDataByRoleId(id);
            return View(model);
        }

        [HttpPost]
        public ActionResult Create(ActionRoleRecordsViewModel model)
        {
            if (model.Role_Id != null)
            {
                model.Role_Id.ToString();
            }
            else
            {
                ModelState.AddModelError("", "कृपया सब्ये डाटा भर्नुहोस्!");
                return View(model);
            }
            bool status = false;

            var errors = ModelState.Select(x => x.Value.Errors).Where(y => y.Count > 0).ToList();
            try
            {
                if (model.ActionRoleBaseStatusList != null)
                {
                    foreach (var item in model.ActionRoleBaseStatusList)
                    {
                        if (item.Controller_Id > 0)
                        {
                            using (var con = new PLANNINGEntities())
                            {
                                var list = con.Action_Roles_Records.Where(x => x.Controller_Id == item.Controller_Id && x.Role_Id == model.Role_Id).ToList();
                                if (list != null)
                                {
                                    foreach (var rolestatus in list)
                                    {
                                        rolestatus.Status = false;
                                        rolestatus.IsDeleted = true;
                                        con.Entry(rolestatus).State = System.Data.Entity.EntityState.Modified;
                                    }
                                    con.SaveChanges();
                                }
                            }
                        }

                        if (item.Action_MultiPle != null)
                        {
                            var length = item.Action_MultiPle.Count();
                            for (int i = 0; i < length; i++)
                            {
                                status = false;
                                if (item.Controller_Id > 0)
                                {
                                    model.Id = item.Id;
                                    model.Role_Id = model.Role_Id;
                                    model.Controller_Id = item.Controller_Id;
                                    model.Action_Id = item.Action_MultiPle[i];
                                    model.Description = item.Description;
                                    model.Status = true;
                                    model.CreatedBy = User.Identity.GetUserId();
                                    if (pro.InsertActionRoleBaseRecords(model))
                                    {
                                        status = true;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception){            }
            if (status)
            {
                TempData["msg"] = "Save SuccessFully";
                return RedirectToAction("RoleLists", "Account", new { area = "" });
            }
            ModelState.AddModelError("", "कृपया सब्ये डाटा भर्नुहोस्!");
            return View(model);
        }

        public ActionResult ActionRecordsRoleWithStatus()
        {
            ActionRoleRecordsViewModel model = new ActionRoleRecordsViewModel();
            return PartialView("ActionRecordsRoleWithStatus", model);
        }

        public JsonResult Delete(int cId, string roleId)
        {
            bool status = false;
            if (pro.SoftDeleteRoleORControllerId(cId, roleId))
            {
                status = true;
            }
            return Json(status, JsonRequestBehavior.AllowGet);
        }      
        

    }
}