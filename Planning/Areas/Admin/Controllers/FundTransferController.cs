using Planning.Areas.Admin.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Planning.Planning.Entities;
using Planning.Areas.Admin.Models.KharchaEntryViewModel;
using Planning.Areas.Admin.Providers;

namespace Planning.Areas.Admin.Controllers
{
    public class FundTransferController : Controller
    {
        FundTransferProvider pro = new FundTransferProvider();
        // GET: Admin/FundTransfer
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult FundTransferBudget()
        {
            FundTransferViewModel model = new FundTransferViewModel();
            return PartialView("FundTransfer_Budget", model);
        }
        public ActionResult FundTransferKharcha()
        {
            FundTransferViewModel model = new FundTransferViewModel();
            return PartialView("FundTransfer_Kharcha", model);
        }
        public string BudgetAmount(int id)
        {
            string budgetAmount;
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
               budgetAmount = ent.Budget_Entry_Source_Detail.Where(x => x.Budget_Entry_Source_Detail_Id == id).Select(x => x.Amount).FirstOrDefault().ToString();
            }
            return budgetAmount;
        }
        public JsonResult BudgetEntrySourceList(int budgetEntryId)
        {
            var list = Utility.CommonUtility.GetBudgetEntrySourceList(budgetEntryId);
            return Json(list,JsonRequestBehavior.AllowGet);
        }
        public ActionResult RemainingBudgetAmountBySource(int BudgetSourceDetailId)
        {
            PLANNINGEntities ent = new PLANNINGEntities();
            int budgetEntryId = ent.Budget_Entry_Source_Detail.Where(x => x.Budget_Entry_Source_Detail_Id == BudgetSourceDetailId && x.DeletedDate == null).Select(x => x.Budget_Entry_Id).FirstOrDefault()??0;
            KharchaEntryViewModel model = new KharchaEntryViewModel();
            model.KharchaSourceList = ent.Budget_Entry_Source_Detail.Where(x => x.Budget_Entry_Source_Detail_Id==BudgetSourceDetailId && x.DeletedDate == null).Select(x => new KharchaEntryViewModel()
            {
                BudgetId = x.Budget_Id,
                SubBudgetId = x.Sub_Budget_Id,
                Source_Id = x.Source_Id,
                Source_Type_Id = x.Source_Type_Id,
                Source_Sub_Type_Id = x.Source_Sub_Type_Id,
                //budgetAmount=x.Amount.ToString(),
                Chalu_Punji = x.Chalu_Punji,
                
            })
            .ToList();
            if (model.KharchaSourceList.Count <= 0)
            {
                return null;
            }
            model.KharchaSourceList = model.KharchaSourceList.GroupBy(x => x.Source_Type_Id).Select(g => g.First()).ToList();
            foreach (var item in model.KharchaSourceList)
            {
                var amountonsorcelist = ent.Budget_Entry_Source_Detail.Where(x => x.Source_Id == item.Source_Id && x.Source_Sub_Type_Id == item.Source_Sub_Type_Id && x.Source_Type_Id == item.Source_Type_Id && x.Sub_Budget_Id == item.SubBudgetId && x.Budget_Id == item.BudgetId && x.Chalu_Punji == item.Chalu_Punji && x.Budget_Entry_Id==budgetEntryId ).ToList();
                //     var amountonsorcelist = ent.Budget_Entry_Source_Detail.Where(x => x.Source_Id == Source_Id && x.Source_Sub_Type_Id == Source_Sub_Type_Id && x.Source_Sub_Type_Id == Source_Type_Id).ToList();
                var amountkharchaalist = ent.Kharcha_Entry_Source_Detail.Where(x => x.Source_Id == item.Source_Id && x.Source_Sub_Type_Id == item.Source_Sub_Type_Id && x.Source_Type_Id == item.Source_Type_Id && x.SubBudget_id == item.SubBudgetId && x.Budget_id == item.BudgetId && x.Chalu_Punji == item.Chalu_Punji).ToList();
                string amount = "00";
                string amountkarchavayeko = "00";
                foreach (var item2 in amountonsorcelist)
                {
                    var decamount = Convert.ToDecimal(amount);
                    amount = (Convert.ToDecimal(amount) + Convert.ToDecimal(item2.Amount)).ToString();
                }
                foreach (var item3 in amountkharchaalist)
                {
                    var decamountKharcha = Convert.ToDecimal(amountkarchavayeko);
                    amountkarchavayeko = (Convert.ToDecimal(amountkarchavayeko) + Convert.ToDecimal(item3.Amount)).ToString();
                }
                var amounttdec = Convert.ToDecimal(amount);
                var amountKharcha = Convert.ToDecimal(amountkarchavayeko);
                var remainingAmount = amounttdec - amountKharcha;
                item.budgetAmount = amounttdec.ToString();
                item.RemainingAmount = remainingAmount.ToString();


            }

            //model.sourcelist = ent.Budget_Entry_Source_Detail.Where(x => x.Budget_Entry_Id == id).ToList();
            return Json(model,JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetAmountsAfterTransfer(int budgetEntryIdFrom, int budgetSourceIdFrom, int budgetEntryIdTo)
        {
            PLANNINGEntities ent = new PLANNINGEntities();
            var sourceDetail =ent.Budget_Entry_Source_Detail.Where(x=>x.Budget_Entry_Source_Detail_Id==budgetSourceIdFrom).SingleOrDefault();
            int sourceId = sourceDetail.Source_Id??0;
            int sourceTypeId = sourceDetail.Source_Type_Id ?? 0;
            int sourceSubTypeId = sourceDetail.Source_Sub_Type_Id ?? 0;

            var TargetBudget = ent.Budget_Entry_Source_Detail.Where(x=>x.Budget_Entry_Id==budgetEntryIdTo && x.Source_Id==sourceId && x.Source_Type_Id==sourceTypeId && x.Source_Sub_Type_Id==sourceSubTypeId).FirstOrDefault();
            if (TargetBudget != null)
            {
                return RemainingBudgetAmountBySource(TargetBudget.Budget_Entry_Source_Detail_Id);
            }
            else
            {
                return Json("", JsonRequestBehavior.AllowGet);
            }           
        }
        [HttpPost]
        public ActionResult FundTransfer_Budget(FundTransferViewModel model)
        {
            var insert = pro.InsertFundTransferBudget(model);
            //return Json("");
            return RedirectToAction("FundTransfer_Budget_List");
        }
        public ActionResult FundTransfer_Budget_List()
        {
            FundTransferViewModel model = new FundTransferViewModel();
            int fiscalYearId = Utility.CommonUtility.GetCurrentFiscalYearId();
            model.FundTransferViewModelBudgetList = pro.GetBudgetTransferList(fiscalYearId);
            return View(model);
        }
    }
}