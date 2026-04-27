using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Planning.Planning.Entities;
using Planning.Areas.Admin.Models.PaymentRecordViewModel;
using Planning.Areas.Admin.Providers.PaymentRecordProvider;

namespace Planning.Areas.Admin.Controllers.PaymentRecordController
{
    public class PaymentRecordController : Controller
    {
        // GET: Admin/PaymentRecord
        PLANNINGEntities ent = new PLANNINGEntities();
        PaymentRecordProvider pro = new PaymentRecordProvider();
        public ActionResult Index()
        {
            PaymentRecordViewModel model = new PaymentRecordViewModel();
            model.PaymentRecordViewModelList = pro.PaymentRecordList();
            return View(model);
        }

        public ActionResult Create()
        {
            PaymentRecordViewModel model = new PaymentRecordViewModel();
            //model.Fiscal_Year_Record_Id = Utility.CommonUtility.GetCurrentFiscalYearId();
            //model.PaymentSourceContractFinancial = pro.FinancialPaymentSource(model.Fiscal_Year_Record_Id);
            return View(model);
        }

        [HttpPost]
        public ActionResult Create(PaymentRecordViewModel model)
        {
            if (ModelState.IsValid)
            {
                pro.InsertPaymentRecord(model);
            }
            else
            {
            }
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            PaymentRecordViewModel model = new PaymentRecordViewModel();
            model = pro.GetPaymentRecord(id).SingleOrDefault();
            model.PaymentRecordSourceDetail = pro.GetPaymentRecordSourceDetail(id);
            return View(model);
        }

        public ActionResult GetSourceListFromSubBudgetType(int fiscalYearId, int subBudgetId)
        {
            PaymentRecordViewModel model = new PaymentRecordViewModel();
            model.PaymentSourceList = pro.GetSourceListFromSubBudgetType(fiscalYearId, subBudgetId);
            model.Fiscal_Year_Record_Id = Utility.CommonUtility.GetCurrentFiscalYearId();
            model.PaymentSourceContractFinancial = pro.FinancialPaymentSource(model.Fiscal_Year_Record_Id);
            return View(model);
        }

        public ActionResult GetContractFinancial(int fiscalYearId, int subBudgetId,string PlanningEntryType,int orgId)
        {
            PaymentRecordViewModel model = new PaymentRecordViewModel();
            model.ProjectContractFinancialViewModelList1 = pro.GetProjectContractFinancialListByPlanningEntryId(fiscalYearId, subBudgetId,PlanningEntryType, orgId).Where(x => x.Kista_Kram == "पहिलो").ToList();
            model.ProjectContractFinancialViewModelList2 = pro.GetProjectContractFinancialListByPlanningEntryId(fiscalYearId, subBudgetId,PlanningEntryType, orgId).Where(x => x.Kista_Kram == "दोश्राे").ToList();
            model.ProjectContractFinancialViewModelList3 = pro.GetProjectContractFinancialListByPlanningEntryId(fiscalYearId, subBudgetId,PlanningEntryType, orgId).Where(x => x.Kista_Kram == "तेश्रो").ToList();
            model.ProjectContractFinancialViewModelList4 = pro.GetProjectContractFinancialListByPlanningEntryId(fiscalYearId, subBudgetId,PlanningEntryType, orgId).Where(x => x.Kista_Kram == "अन्तिम").ToList();
            return View(model);
        }


    }
}