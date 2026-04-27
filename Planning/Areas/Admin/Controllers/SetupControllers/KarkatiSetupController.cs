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
    public class KarkatiSetupController : Controller
    {
        // GET: Admin/KarkatiSetup
        PLANNINGEntities ent = new PLANNINGEntities();
        Karkati_setup_Provider pro = new Karkati_setup_Provider();
        public ActionResult Index()
        {
            KarkatiViewModel model = new KarkatiViewModel();
            model.KarkatiViewModelList = pro.KarkatiList();
            return View( model);
        }

        public ActionResult Create()
        {
            KarkatiViewModel model = new KarkatiViewModel();
          //  model.KarkatiViewModelList = pro.KarkatiList();
            return View(model);
        }
        [HttpPost]
        public ActionResult Create(KarkatiViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Karkatis.Where(x => x.tax_name == model.tax_name && x.deleteddate == null).ToList();

                //var data = ent.Project_Contract_BasicInfo.Where(x => x.Contract_Name_English.ToLower() == model.Contract_Name_English.ToLower() && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो karkati पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.InsertKarkat(model))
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
            KarkatiViewModel model = new KarkatiViewModel();
            model = pro.GetKarkati(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(KarkatiViewModel model)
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
                        if (pro.UpdateKarkati(model))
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
    }
}