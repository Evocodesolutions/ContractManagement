using Newtonsoft.Json;
using Planning.Areas.Admin.Models.ContractManagementViewModel;
using Planning.Areas.Admin.Models.NewSetupViewModel;
using Planning.Areas.Admin.Providers.NewSetupProvider;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Controllers.ContractManagementController
{
    public class YojanaController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        YojanaSetupProvider pro = new YojanaSetupProvider();

        public ActionResult YojanaIndex(int? Page)
        {            
            YojanaSetupViewModel model = new YojanaSetupViewModel();
            model.YojanaList = pro.GetYojanaList();            
            return View(model);
        }
        public ActionResult CreateYojana(int? id)
        {
            YojanaSetupViewModel model = new YojanaSetupViewModel();
            if (id > 0)
            {
                model = pro.GetYojanaById(id ?? 0);
            }

            return View(model);
        }
        [HttpPost]
        public ActionResult CreateYojana(YojanaSetupViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Msg"] = "योजना सुरछित हुन सकेन। ";
                return View(model);
            }
            else
            {
                var i = pro.InsertUpdate(model);
                TempData["Msg"] = "योजना सफलतापूर्वक सुरछित भयो। ";
                return RedirectToAction("YojanaIndex");
            }
        }


        public ActionResult PartialShrot() { return PartialView("_PartialShrot", new YojanaShrotViewModel()); }



        public ActionResult Delete(int id)
        {
            var i = pro.Delete(id);
            if (i)
            {
                TempData["SuccessMsg"] = "Success";
            }
            else
            {
                TempData["SuccessMsg"] = "Delete Unsuccess";
            }
            return RedirectToAction("Index");
        }
        public ActionResult Details(int id)
        {
            return View("Details", pro.GetYojanaById(id));
        }

        [AllowAnonymous]
        public ActionResult GetYojanListForGisMap()
        {
            return Json(pro.GetYojanListForGisMap(), JsonRequestBehavior.AllowGet);
        }
        
    }
}