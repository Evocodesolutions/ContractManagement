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
    public class DepartmentSetupController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        DepartmentSetupProvider pro = new DepartmentSetupProvider();
        // GET: DepartmentSetup
        public ActionResult Index()
        {
            DepartmentSetupViewModel model = new DepartmentSetupViewModel();
            model.DepartmentSetupViewModelList = pro.DepartmentList();
            return View(model);
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(DepartmentSetupViewModel model)
        {
            //var errors = ModelState.Where(x => x.Value.Errors.Count > 0).Select(x => new { x.Key, x.Value.Errors }).ToArray();
            if (ModelState.IsValid)
            {
                var data = ent.Department_Setup.Where(x => x.Department_Code.ToLower() == model.Department_Code.ToLower() && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो विभाग पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.InsertDepartmentSetup(model))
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
            DepartmentSetupViewModel model = new DepartmentSetupViewModel();
            model = pro.GetDepartment(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(DepartmentSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Department_Setup.Where(x => x.Department_Code.ToLower() == model.Department_Code.ToLower() && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो विभाग पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.UpdateDepartment(model))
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
            if (pro.DeleteDepartment(id))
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