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
    public class Shratha_SetupController : Controller
    {
        // GET: Admin/Shratha_Setup
        PLANNINGEntities ent = new PLANNINGEntities();
        ShrathaSetupProvider pro = new ShrathaSetupProvider();
      
        public ActionResult Index()
        {
            ShrathaViewModel model = new ShrathaViewModel();
            model.ShrathaViewModelList = pro.ShrathaList();
            return View(model);
        }

        public ActionResult Create()
        {
            ShrathaViewModel model = new ShrathaViewModel();
            //  model.KarkatiViewModelList = pro.KarkatiList();
            return View(model);
        }
        [ValidateInput(false)]
        [HttpPost]
        public ActionResult Create(ShrathaViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Shratha_Setup.Where(x => x.ShrathaName == model.ShrathaName && x.DeletedDate == null).ToList();

                //var data = ent.Project_Contract_BasicInfo.Where(x => x.Contract_Name_English.ToLower() == model.Contract_Name_English.ToLower() && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो Sharatha पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.InsertShratha(model))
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
            // return RedirectToAction("Projects", "Projects", new { id = model.Planning_Entry_Id, id1 = model.FiscalYearRecordId });
        }


        public ActionResult Edit(int id)
        {
            ShrathaViewModel model = new ShrathaViewModel();
            model = pro.GetShratha(id);
            return View(model);
        }
        [ValidateInput(false)]
        [HttpPost]
        public ActionResult Edit(ShrathaViewModel model)
        {
            if (ModelState.IsValid)
            {
                // var data = ent.Karkatis.Where(x => x.tax_name == model.tax_name && x.deleteddate == null).ToList();
                //  if (data.Count() > 0)
                //  {
                //       TempData["Msg"] = "यो karkati पहिलेनेे पेस भेेसकेकोछ ।";
                //    }
                //  else
                // {
                try
                {
                    if (pro.UpdateShratha(model))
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
                //}
            }
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            if (pro.Delete(id))
            {
                TempData["SuccessMsg"] = "सफल भयो";
            }
            else
            {
                TempData["Msg"] = "असफल भयो ";
            }
            return RedirectToAction("Index");
        }
        public ActionResult ShrathaDetail(int id)
        {
            ShrathaViewModel model = new ShrathaViewModel();
           
            model = pro.GetShratha(id);
         
            // return View(model);

            return PartialView("_ShrathaDetail", model);
        }
    }
}