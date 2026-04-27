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
    public class NirwachanChetraSetupController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        NirwachanChetraSetupProvider pro = new NirwachanChetraSetupProvider();
        // GET: Admin/NirwachanChetraSetup
        public ActionResult Index()
        {
            NirwachanChetraSetupViewModel model = new NirwachanChetraSetupViewModel();
            model.NirwachanChetraSetupViewModelList = pro.NirwachanChetraList();
            return View(model);
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(NirwachanChetraSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Nirwachan_Chetra_Setup.Where(x => x.Nirwachan_Chetra_Name_Nepali.ToLower() == model.Nirwachan_Chetra_Name_Nepali.ToLower() && x.Municipality_Id == model.Municipality_Id && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो निर्वाचन क्षेत्र पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.InsertNirwachanChetra(model))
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
            NirwachanChetraSetupViewModel model = new NirwachanChetraSetupViewModel();
            model = pro.GetNirwachanChetra(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(NirwachanChetraSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Nirwachan_Chetra_Setup.Where(x => x.Nirwachan_Chetra_Name_Nepali.ToLower() == model.Nirwachan_Chetra_Name_Nepali.ToLower() && x.Municipality_Id == model.Municipality_Id && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो निर्वाचन क्षेत्र पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.UpdateNirwachanChetra(model))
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
            if (pro.DeleteNirwachanChetra(id))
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