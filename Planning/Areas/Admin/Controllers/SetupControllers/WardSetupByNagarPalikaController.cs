using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Areas.Admin.Providers.SetupProviders;
using Planning.Planning.Entities;
using System;
using System.Linq;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Controllers.SetupControllers
{
    //dipen
    public class WardSetupByNagarPalikaController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        WardSetupByNagarpalikaProvider pro = new WardSetupByNagarpalikaProvider();
        // GET: WardSetup
        public ActionResult Index()
        {
            WardSetupByNagarpalikaViewModel model = new WardSetupByNagarpalikaViewModel();
            model.TotalWardSetupViewModelList = pro.wardListByNagarpalika().Select(x=>new WardSetupByNagarpalikaViewModel() {Municipality_Id= x.Municipality_Id,WardCount=x.WardCount,MunicipalityName=x.MunicipalityName}).ToList();
            return View(model);
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(WardSetupByNagarpalikaViewModel model)
        {
            if (ModelState.IsValid)
            {
               // var data = ent.Ward_Setup.Where(x => x.Municipality_Id == model.Municipality_Id && x.Status==true && x.DeletedDate == null).ToList();
               // if (data.Count() > 0)
              //  {
              //      TempData["Msg"] = "यो वडा पहिलेनेे पेस भेेसकेकोछ ।";
              //  }
               // else
               // {
                    try
                    {
                        if (pro.InsertWardSetup(model,"वडा नं. "))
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
           // }
            return RedirectToAction("Index");
        }
        public ActionResult Edit(int id)
        {
            WardSetupByNagarpalikaViewModel model = new WardSetupByNagarpalikaViewModel();
            model = pro.GetWardByNagarId(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(WardSetupByNagarpalikaViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (pro.UpdateWardByNagarpalikaId(model))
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
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            if (pro.DeleteWardByNagarpalikaId(id))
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