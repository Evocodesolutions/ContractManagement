using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Planning.Areas.Admin.Providers.BudgetEntryProvider;
using Planning.Areas.Admin.Models.BudgetEntryViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Controllers.BudgetEntryController
{
    [Authorize]
    public class BudgetEntryController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        BudgetEntryProvider pro = new BudgetEntryProvider();

        // GET: Admin/BudgetEntry
        public ActionResult Index(int? fiscalyearid,int? budgectId,int? Chalu_Punji , int? Page)
        {
            int Paged = (Page ?? 0) <= 0 ? 1 : Page.Value;
            BudgetEntryViewModel model = new BudgetEntryViewModel();
            model.Pager.CurrentPage = Paged;
            model.Pager.PageSize = 10;
            model.BudgetEntryViewModelList = pro.BudgetEntryList();
            if (fiscalyearid!= null)
            {
                model.BudgetEntryViewModelList = model.BudgetEntryViewModelList.Where(x => x.Fiscal_Year_Record_Id == fiscalyearid ).ToList();
            }
            if (budgectId != null)
            {
                model.BudgetEntryViewModelList = model.BudgetEntryViewModelList.Where(x => x.Budget_Id == budgectId).ToList();

            }
            if (Chalu_Punji!=null)
            {
                model.BudgetEntryViewModelList = model.BudgetEntryViewModelList.Where(x => x.Chalu_Punji == Chalu_Punji).ToList();
            }
            model.Pager.TotalItems = model.BudgetEntryViewModelList.Count();
            model.BudgetEntryViewModelList = model.BudgetEntryViewModelList.Skip((Paged - 1) * 10).Take(10).ToList();
            return View(model);
        }

        public ActionResult Create()
        {
            BudgetEntryViewModel model = new BudgetEntryViewModel();
            return View(model);
        }

        [HttpPost]
        public ActionResult Create(BudgetEntryViewModel model)
        {
            model.Fiscal_Year_Record_Id = Utility.CommonUtility.GetCurrentFiscalYearId();
            if (ModelState.IsValid)
            {
                pro.InsertBudgetEntry(model);
            }
            else
            {
            }
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            BudgetEntryViewModel model = new BudgetEntryViewModel();
            model = pro.GetBudgetEntry(id).SingleOrDefault();
            model.SourceList = pro.GetSourceList(id);
            return View(model);
        }

        [HttpPost]
        public ActionResult Edit(BudgetEntryViewModel model)
        {
            model.Fiscal_Year_Record_Id = Utility.CommonUtility.GetCurrentFiscalYearId();
            if (ModelState.IsValid)
            {
                pro.UpdateBudgetEntry(model);
            }
            else
            {
            }
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            if (pro.DeleteBudgetEntry(id))
            {
                TempData["SuccessMsg"] = "सफल भयो";
            }
            else
            {
                TempData["Msg"] = "असफल भयो ";
            }
            return RedirectToAction("Index");
        }

        public ActionResult AddMore()
        {
            BudgetEntryViewModel model = new BudgetEntryViewModel();
            return PartialView("_Source", model);
        }


        public ActionResult BudgetEntryReport(int? fiscalYearRecordId, int? budgetId, int? budgetSubId, int? chaluPunji, int? sourceId, int? rinAnudan,int? Page)
        {
            int Paged = (Page??0)<=0 ? 1 : Page.Value;
            BudgetEntryViewModel model = new BudgetEntryViewModel();
            model.Pager.CurrentPage =Paged;
            model.Pager.PageSize =10;
            var BudgetEntryViewModelList = pro.BudgetEntryReport(fiscalYearRecordId, budgetId, budgetSubId, chaluPunji, sourceId, rinAnudan);
            model.Pager.TotalItems =BudgetEntryViewModelList.Count();
            model.BudgetEntryViewModelList = BudgetEntryViewModelList.Skip((Paged - 1) * 10).Take(10).ToList();
            return View(model);
        }

        //for showing allocated budget 

        public ActionResult ShowAllocatedBudgets(int id)
        {
            BudgetEntryViewModel model = new BudgetEntryViewModel();
            model.BudgetEntryViewModelList = pro.AlreadyAlocatedBudgetEntryList(id);
            return PartialView("_previousAllocatedBudget", model);
        }

        //budgetct entry detail
        public ActionResult detail(int id)
        {
            BudgetEntryViewModel model = new BudgetEntryViewModel();
            model = pro.GetBudgetEntry(id).SingleOrDefault();
            model.SourceList = pro.GetSourceList(id);
            return PartialView("detail", model);
        }
    }
}