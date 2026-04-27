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
    public class OrganizationTypeSetupController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        OrganizationTypeSetupProvider pro = new OrganizationTypeSetupProvider();
        // GET: Admin/Organization_TypeSetup
        public ActionResult Index()
        {
            OrganizationTypeSetupViewModel model = new OrganizationTypeSetupViewModel();
            model.OrganizationTypeSetupViewModelList = pro.OrganiationTypeList();
            return View(model);
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(OrganizationTypeSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Organiation_Type_Setup.Where(x => x.Organiation_Type_Name_Nepali.ToLower() == model.Organiation_Type_Name_Nepali.ToLower() && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो विभाग पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.InsertOrganization(model))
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
            OrganizationTypeSetupViewModel model = new OrganizationTypeSetupViewModel();
            model = pro.GetOrganizationType(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(OrganizationTypeSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Organiation_Type_Setup.Where(x => x.Organiation_Type_Name_Nepali.ToLower() == model.Organiation_Type_Name_Nepali.ToLower() && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो विभाग पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.UpdateOrganizationType(model))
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
            if (pro.DeleteOrganizationType(id))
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