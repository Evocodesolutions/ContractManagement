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
    public class EthinicSetupController : Controller
    {
        //
        // GET: /Admin/EthinicSetup/
        PLANNINGEntities ent = new PLANNINGEntities();
        EthinicSetupProvider pro = new EthinicSetupProvider();
        public ActionResult Index()
        {
            EthinicSetupViewModel model = new EthinicSetupViewModel();
            model.EthinicSetupViewModelLIst = pro.EthinicList();
            return View(model);
        }

        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(EthinicSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Ethnic_Setup.Where(x => x.Ethnic_ID == model.Ethnic_ID && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो विभाग पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.InsertEthinicSetup(model))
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
            EthinicSetupViewModel model = new EthinicSetupViewModel();
            model = pro.GetEthinicById(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(EthinicSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (pro.UpdateEthinic(model))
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
            if (pro.DeleteEthnic(id))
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