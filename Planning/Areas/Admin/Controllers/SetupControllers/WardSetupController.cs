using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Areas.Admin.Providers.SetupProviders;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Controllers.SetupControllers
{
    [Authorize]
    public class WardSetupController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        WardSetupProvider pro = new WardSetupProvider();
        // GET: WardSetup
        public ActionResult Index( int? Page)
        {
            int Paged = (Page ?? 0) <= 0 ? 1 : Page.Value;
            WardSetupViewModel model = new WardSetupViewModel();
            model.Pager.CurrentPage = Paged;
            model.Pager.PageSize = 10;
            model.WardSetupViewModelList = pro.wardList();
            model.Pager.TotalItems = model.WardSetupViewModelList.Count();
            model.WardSetupViewModelList = model.WardSetupViewModelList.Skip((Paged - 1) * 10).Take(10).ToList();
            return View(model);
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(WardSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Ward_Setup.Where(x => (x.Ward_Name_English.ToLower() == model.Ward_Name_English.ToLower() && x.Ward_Name_Nepali == model.Ward_Name_Nepali) && x.Municipality_Id == model.Municipality_Id && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो वडा पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.InsertWardSetup(model))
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
            WardSetupViewModel model = new WardSetupViewModel();
            model = pro.GetWard(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(WardSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Ward_Setup.Where(x => (x.Ward_Name_English.ToLower() == model.Ward_Name_English.ToLower() && x.Ward_Name_Nepali == model.Ward_Name_Nepali) && x.Municipality_Id == model.Municipality_Id && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो वडा पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.UpdateWard(model))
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
            if (pro.DeleteWard(id))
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