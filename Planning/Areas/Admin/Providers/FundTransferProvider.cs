using Planning.Areas.Admin.Models;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Providers
{
    public class FundTransferProvider
    {
        public int InsertFundTransferBudget(FundTransferViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            { 
                int budgetEntrySourceDetailId = model.BudgetEntrySourceFrom;
                var SourceDetail = ent.Budget_Entry_Source_Detail.Where(x => x.Budget_Entry_Source_Detail_Id == budgetEntrySourceDetailId).FirstOrDefault();
                int sourceid = SourceDetail.Source_Id??0;
                int sourceTypeId = SourceDetail.Source_Type_Id ?? 0;
                int sourcesubTypeId = SourceDetail.Source_Sub_Type_Id ?? 0;
                var To_Source = ent.Budget_Entry_Source_Detail.Where(x => x.Budget_Entry_Id == model.BudgetEntryIdTo && x.Source_Id == sourceid && x.Source_Type_Id == sourceTypeId && x.Source_Sub_Type_Id == sourcesubTypeId).FirstOrDefault();
                if (To_Source == null)
                {
                    var sourceArray = getremainingAmountFromEstimatedAmount(sourceid, sourceTypeId, sourcesubTypeId);
                    var budgetInfo = ent.Budget_Entry.Where(x => x.Budget_Entry_Id == model.BudgetEntryIdTo).FirstOrDefault();
                    decimal TransferAmount = Convert.ToDecimal(model.BudgetTransferAmount);
                    var Budget_Entry_Source_Detail = new Budget_Entry_Source_Detail()
                    {
                        Budget_Entry_Id = model.BudgetEntryIdTo,
                        Budget_Id =budgetInfo.Budget_Id,
                        Sub_Budget_Id =budgetInfo.Sub_Budget_Id,
                        Chalu_Punji =budgetInfo.Chalu_Punji,
                        Source_Id =sourceid,
                        Source_Type_Id =sourceTypeId,
                        Source_Sub_Type_Id =sourcesubTypeId,
                        EstimatedAmount= sourceArray[1],
                        RemainigAmount= sourceArray[2],
                        Amount= TransferAmount,
                        Status=true,
                        CreatedBy=null,
                        CreatedDate=DateTime.Now
                    };
                    ent.Budget_Entry_Source_Detail.Add(Budget_Entry_Source_Detail);
                    ent.SaveChanges();

                    var budgetEntrySourceFrom = ent.Budget_Entry_Source_Detail.Where(x => x.Budget_Entry_Source_Detail_Id == model.BudgetEntrySourceFrom).FirstOrDefault();
                   // budgetEntrySourceFrom.RemainigAmount = Convert.ToString(Convert.ToDecimal(budgetEntrySourceFrom.RemainigAmount) + Convert.ToDecimal(model.BudgetTransferAmount));
                    budgetEntrySourceFrom.Amount = Convert.ToDecimal(budgetEntrySourceFrom.Amount) - Convert.ToDecimal(model.BudgetTransferAmount);
                    ent.SaveChanges();

                    int To_BudgetentrySourceId = Budget_Entry_Source_Detail.Budget_Entry_Source_Detail_Id;

                    var FundTransferBudget = new FundTransfer_Budget()
                    {
                        From_BudgetEntryId=model.BudgetEntryIdFrom,
                        From_BudgetEntrySourceId=model.BudgetEntrySourceFrom,
                        From_InitialAmount=model.BudgetAmountFrom,
                        To_BudgetEntryId=model.BudgetEntryIdTo,
                        To_BudgetEntrySourceId= Budget_Entry_Source_Detail.Budget_Entry_Source_Detail_Id,
                        To_InitialAmount="0",
                        Amount_Transfer=model.BudgetTransferAmount,
                        Kaifiyat=model.Kaifiyat_BudgetTransfer,
                        TransferDate=model.BudgetTransferDate,
                        FiscalYearId=model.FiscalYearId,
                        Status=true,
                        CreatedBy=null,
                        CreatedDate=DateTime.Now
                    };
                    ent.FundTransfer_Budget.Add(FundTransferBudget);
                    ent.SaveChanges();
                }
                else
                {

                    var sourceArray1 = getremainingAmountFromEstimatedAmount(sourceid, sourceTypeId, sourcesubTypeId);
                    var budgetEntrySourceFrom = ent.Budget_Entry_Source_Detail.Where(x => x.Budget_Entry_Source_Detail_Id == model.BudgetEntrySourceFrom).FirstOrDefault();
                    budgetEntrySourceFrom.RemainigAmount = sourceArray1[2];
                    budgetEntrySourceFrom.EstimatedAmount = sourceArray1[1];
                    budgetEntrySourceFrom.Amount = Convert.ToDecimal(budgetEntrySourceFrom.Amount) - Convert.ToDecimal(model.BudgetTransferAmount);
                    ent.SaveChanges();

                    model.NewBudgetAmountFrom = budgetEntrySourceFrom.Amount.ToString();
                    model.NewBudgetAmountTo = To_Source.Amount.ToString();
                    model.Budget_Entry_Source_Id = To_Source.Budget_Entry_Source_Detail_Id;
                    var sourceArray2 = getremainingAmountFromEstimatedAmount(sourceid, sourceTypeId, sourcesubTypeId);
                    var budgetEntrySourceTo = ent.Budget_Entry_Source_Detail.Where(x => x.Budget_Entry_Source_Detail_Id == model.Budget_Entry_Source_Id).FirstOrDefault();
                    budgetEntrySourceTo.RemainigAmount = sourceArray2[2]; ;
                    budgetEntrySourceTo.EstimatedAmount = sourceArray2[1]; ;
                    budgetEntrySourceTo.Amount = Convert.ToDecimal(budgetEntrySourceTo.Amount) + Convert.ToDecimal(model.BudgetTransferAmount);
                    ent.SaveChanges();
                    var FundTransferBudget = new FundTransfer_Budget()
                    {
                        From_BudgetEntryId = model.BudgetEntryIdFrom,
                        From_BudgetEntrySourceId = model.BudgetEntrySourceFrom,
                        From_InitialAmount =model.NewBudgetAmountFrom ,
                        To_BudgetEntryId = model.BudgetEntryIdTo,
                        To_BudgetEntrySourceId = model.BudgetEntrySourceTo,
                        To_InitialAmount = model.NewBudgetAmountTo,
                        Amount_Transfer = model.BudgetTransferAmount,
                        Kaifiyat = model.Kaifiyat_BudgetTransfer,
                        TransferDate = model.BudgetTransferDate,
                        FiscalYearId = model.FiscalYearId,
                        Status = true,
                        CreatedBy = null,
                        CreatedDate = DateTime.Now
                    };
                    ent.FundTransfer_Budget.Add(FundTransferBudget);
                    ent.SaveChanges();
                }
             }           
            return 0;
        }
        public string[] getremainingAmountFromEstimatedAmount(int Source_Id, int Source_Type_Id, int Source_Sub_Type_Id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                string[] Sourcearray = new string[3];
                var amountonsorcelist = ent.Budget_Entry_Source_Detail.Where(x => x.Source_Id == Source_Id && x.Source_Sub_Type_Id == Source_Sub_Type_Id && x.Source_Type_Id == Source_Type_Id && x.Status == true).ToList();
                //     var amountonsorcelist = ent.Budget_Entry_Source_Detail.Where(x => x.Source_Id == Source_Id && x.Source_Sub_Type_Id == Source_Sub_Type_Id && x.Source_Sub_Type_Id == Source_Type_Id).ToList();
                // var amountkharchaalist = ent.Kharcha_Entry_Source_Detail.Where(x => x.Source_Id == Source_Id && x.Source_Sub_Type_Id == x.Source_Sub_Type_Id && x.Source_Type_Id == Source_Type_Id).ToList();
                var estimatedSourcedata = ent.Anumanit_Aaye_Source.Where(x => x.Source_Id == Source_Id && x.Source_Sub_Type_Id == Source_Sub_Type_Id && x.Source_Type_Id == Source_Type_Id && x.Status == true).FirstOrDefault();
                var estimatedSource = estimatedSourcedata == null ? 0 : estimatedSourcedata.Amount;
                string amount = "00";
                string amountkarchavayeko = "00";
                foreach (var item in amountonsorcelist)
                {
                    var decamount = Convert.ToDecimal(amount);
                    amount = (Convert.ToDecimal(amount) + Convert.ToDecimal(item.Amount)).ToString();
                }
                // if (amountonsorcelist.Count()>0 && amountkharchaalist.Count()>0)
                //  {
                var amounttdec = Convert.ToDecimal(amount);
                var estimatedAmount = Convert.ToDecimal(estimatedSource);
                var remainingAmount = estimatedAmount - amounttdec;
                Sourcearray[0] = amounttdec.ToString();
                Sourcearray[1] = estimatedAmount.ToString();
                Sourcearray[2] = remainingAmount.ToString();
                // }
                return Sourcearray;
            }
        }
        public List<FundTransferViewModel> GetBudgetTransferList(int fiscalYearId)
        {
            List<FundTransferViewModel> modelList = new List<FundTransferViewModel>();
            using (PLANNINGEntities ent=new PLANNINGEntities())
            {
                var list= ent.FundTransfer_Budget.Where(x => x.Status == true && x.FiscalYearId == fiscalYearId).ToList();
                foreach(var item in list)
                {
                    FundTransferViewModel model = new FundTransferViewModel();

                    //var From_BudgetEntryDetail = Utility.CommonUtility.GetBudgetEntryDetailById(item.From_BudgetEntryId ?? 0);
                    //var To_BudgetEntryDetail = Utility.CommonUtility.GetBudgetEntryDetailById(item.To_BudgetEntryId ?? 0);
                    //var SourceDetail = Utility.CommonUtility.GetBudgetEntrySourceDetailById(item.To_BudgetEntrySourceId ?? 0);
                    model.BudgetEntryIdFrom = item.From_BudgetEntryId??0;
                    model.BudgetEntrySourceFrom = item.From_BudgetEntrySourceId ?? 0;
                    model.BudgetEntryIdTo = item.To_BudgetEntryId ?? 0;
                    model.BudgetEntrySourceTo = item.To_BudgetEntrySourceId ?? 0;
                    model.BudgetTransferAmount = item.Amount_Transfer;
                    model.BudgetTransferDate = item.TransferDate;
                    model.Kaifiyat_BudgetTransfer = item.Kaifiyat;
                    model.BudgetAmountFrom = item.From_InitialAmount;
                    model.BudgetAmountTo = item.To_InitialAmount;
                    modelList.Add(model);
                }
            }
            return modelList;
        }
    }
}