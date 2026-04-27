using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Planning.Areas.Admin.Models.PlaningEntryViewModel;
using Planning.Areas.Admin.Providers.BudgetEntryProvider;

namespace Planning.Areas.Admin.Controllers
{
    public class BudgectAllocationController : Controller
    {
        BudgetAllocationProvider pro = new BudgetAllocationProvider();
        // GET: Admin/BudgectAllocation
        public ActionResult Index()
        {
            BudgetAllocationViewModel model = new BudgetAllocationViewModel();

            try
            {
                model.BudgetAllocationViewModelList = pro.GetReport();


            }
            catch (Exception)
            {

                throw;
            }

            return View(model);
           
        }
        public ActionResult Create()
        {
            BudgetAllocationViewModel model = new BudgetAllocationViewModel();
            return View(model);
        }
        [HttpPost]
        public ActionResult Create(BudgetAllocationViewModel model)
        {
            try
            {
                if (pro.InsertBudgetAllocation(model))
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
            return RedirectToAction("BudgetAllocationReport");
        }
        public ActionResult Add()
        {
            BudgetWorkAreaViewModel model = new BudgetWorkAreaViewModel();
            return PartialView("WorkAreaWiseBudget", model);
        }
        public ActionResult Edit(int id)
        {
            BudgetAllocationViewModel model = new BudgetAllocationViewModel();
            try
            {
                model = pro.Get(id).FirstOrDefault();
                model.BudgetWorkAreaViewModellist = pro.GetWardWiseList(id);
            }
            catch (Exception)
            {

                throw;
            }
            return View(model);
        }

        [HttpPost]
        public ActionResult Edit(BudgetAllocationViewModel model)
        {

            try
            {
                var result = pro.Update(model);
                if (result==true)
                {
                    return RedirectToAction("index");
                }
                else
                {

                }
            }
            catch (Exception)
            {
                
                throw;
            }
            return RedirectToAction("index");

        }

        public ActionResult BudgetAllocationReport ()
        {
            BudgetAllocationViewModel model = new BudgetAllocationViewModel();

            try
            {
                model.BudgetAllocationViewModelList = pro.GetReport();


            }
            catch (Exception)
            {

                throw;
            }

            return View(model);
        }
        public ActionResult DeleteBudgetAllocation(int id)
        {
            BudgetAllocationViewModel model = new BudgetAllocationViewModel();

            try
            {
                var result = pro.delete(id);
                if (result==true)
                {
                    return RedirectToAction("index");
                }
            }
            catch (Exception)
            {

                throw;
            }

            return View(model);
        }

    }
}