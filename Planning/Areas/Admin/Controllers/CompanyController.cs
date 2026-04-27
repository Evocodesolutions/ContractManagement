using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Areas.Admin.Models.ProjectsSetupViewModel;
using Planning.Areas.Admin.Providers.ProjectsSetupProvider;
using Planning.Planning.Entities;
using Planning.Areas.Admin.Providers.SetupProviders;

namespace Planning.Areas.Admin.Controllers
{
    public class CompanyController : Controller
    {
        // GET: Admin/Company
    
        CompanyProvider pro = new CompanyProvider();
        public ActionResult Index()
        {
            CompanyViewModel model = new CompanyViewModel();
            model.CompanyViewModelList = pro.GetList();
            return View(model);
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(CompanyViewModel model)
        {
            if (ModelState.IsValid)
            {
                    try
                    {
                        if (pro.Insert(model))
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
        public ActionResult Edit(int id)
        {
            CompanyViewModel model = new CompanyViewModel();
           
            model = pro.GetCompany(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(CompanyViewModel model)
        {
            
            if (ModelState.IsValid)
            {
               
                try
                {
                    if (pro.Update(model))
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
            
            return RedirectToAction("Index");
        }
    }
}