using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.KharchaEntryViewModel;
using Planning.Planning.Entities;
using System.Data.Entity;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Providers.KharchaEntryProvider
{
    public class KharchaEntryProvider
    {
        public List<KharchaEntryViewModel> KharchaEntryList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<KharchaEntryViewModel> Kharcha = ent.Kharcha_Entry.Select(x => new KharchaEntryViewModel()
                {
                    Kharcha_Entry_Id = x.Kharcha_Entry_Id,
                    Fiscal_Year_Record_Id = x.Fiscal_Year_Record_Id,
                    FiscalYearRecord = x.FiscalYearRecord.Title,
                    Kharcha_Name_Nepali = x.Kharcha_Name_Nepali,
                    Planning_Id = x.Planning_Id,
                    WorkAreaId = x.WorkAreaId,
                    ward = x.ward,
                    KaryekamId = x.KaryekamId,
                    PlanningEntryType = x.PlanningEntryType,
                    Kharcha_Code = x.Kharcha_Code,
                    // Amount = x.Amount,
                    Status = x.Status ?? false,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                }).Where(x => x.DeletedDate == null).ToList();
                
                foreach (var item in Kharcha)
                {
                    var planningentry = ent.Planning_Entry.Where(x => x.KhrachaEntry_Id == item.Kharcha_Entry_Id).ToList();
                    if (planningentry.Count>0)
                    {
                        item.karyeneanStatus = true;
                    }
                    else
                    {
                        item.karyeneanStatus = false;
                    }
                }

                return Kharcha;
            }
        }
        public bool InsertKharchaEntry(KharchaEntryViewModel model)
        {
            int kharchaEntryId = 0;
            int varsubnudgetid = 0;
            int varbudgetid = 0;
            int varchalupunji = 0;

            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var Kharcha_EntryEntity = new Kharcha_Entry()
                {
                    Fiscal_Year_Record_Id = model.Fiscal_Year_Record_Id,
                    Kharcha_Name_Nepali = model.Kharcha_Name_Nepali,
                    Kharcha_Code = model.Kharcha_Code,
                    //  Amount = model.Amount,
                    RemainingAmount = model.RemainingAmount,
                    WorkAreaId = model.WorkAreaId,
                    Planning_Id = model.Planning_Id,
                    PlanningEntryType = model.PlanningEntryType,
                    KaryekamId = model.KaryekamId,
                    ward = model.ward,
                    BudgetId = model.BudgetId,
                    SubBudgetId = model.SubBudgetId,
                    Chalu_Punji = model.Chalu_Punji,
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                };
                ent.Kharcha_Entry.Add(Kharcha_EntryEntity);
                kharchaEntryId = Kharcha_EntryEntity.Kharcha_Entry_Id;
                varsubnudgetid = Kharcha_EntryEntity.SubBudgetId ?? 0;
                varbudgetid = Kharcha_EntryEntity.BudgetId ?? 0;
                varchalupunji = Kharcha_EntryEntity.Chalu_Punji ?? 0;

                foreach (var item in model.KharchaSourceList)
                {
                    var Kharcha_Entry_Source_DetailEntity = new Kharcha_Entry_Source_Detail()
                    {
                        Kharcha_Entry_Id = kharchaEntryId,
                        Source_Id = item.Source_Id,
                        Source_Sub_Type_Id = item.Source_Sub_Type_Id,
                        Source_Type_Id = item.Source_Type_Id,
                        Loan_Grant_Id = item.Loan_Grant_Id,
                        Demand_NoDemand_Id = item.Demand_NoDemand_Id,
                        Amount = item.Amount.ToString(),
                        ReamainingAmount = item.RemainingAmount.ToString(),
                        Budget_id = varbudgetid,
                        SubBudget_id = varsubnudgetid,
                        Chalu_Punji = varchalupunji,
                        budgetAmount = item.budgetAmount,
                        Status = true,
                        CreatedBy = model.CreatedBy,
                        CreatedDate = DateTime.Now,
                    };
                    ent.Kharcha_Entry_Source_Detail.Add(Kharcha_Entry_Source_DetailEntity);
                }

                int i = ent.SaveChanges();
                if (i > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
        public List<KharchaEntryViewModel> GetKharchaEntry(int kharchaEntryId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                KharchaEntryViewModel model = new KharchaEntryViewModel();
                List<KharchaEntryViewModel> List = (from k in ent.Kharcha_Entry
                                                    where k.Kharcha_Entry_Id == kharchaEntryId
                                                    select new KharchaEntryViewModel()
                                                    {
                                                        Kharcha_Entry_Id = k.Kharcha_Entry_Id,
                                                        Fiscal_Year_Record_Id = k.Fiscal_Year_Record_Id,
                                                        Kharcha_Name_Nepali = k.Kharcha_Name_Nepali,
                                                        Kharcha_Code = k.Kharcha_Code,
                                                        //Amount = k.Amount,
                                                        Status = k.Status ?? false,
                                                        ward = k.ward,
                                                        WorkAreaId = k.WorkAreaId,
                                                        KaryekamId = k.KaryekamId,
                                                        Planning_Id = k.Planning_Id,
                                                        PlanningEntryType = k.PlanningEntryType,
                                                        BudgetId = k.BudgetId,
                                                        SubBudgetId = k.SubBudgetId,
                                                        Chalu_Punji = k.Chalu_Punji

                                                    }).ToList();
                return List;
            }
        }
        public List<KharchaEntryViewModel> GetKharchaSourceList(int kharchaEntryId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<KharchaEntryViewModel> List = ent.Kharcha_Entry_Source_Detail.Where(x => x.Kharcha_Entry_Id == kharchaEntryId).Select(x => new KharchaEntryViewModel()
                {
                    Kharcha_Entry_Source_Detail_Id = x.Kharcha_Entry_Source_Detail_Id,
                    Kharcha_Entry_Id = x.Kharcha_Entry_Id ?? 0,
                    Source_Id = x.Source_Id,
                    Source_Sub_Type_Id = x.Source_Sub_Type_Id,
                    Source_Type_Id = x.Source_Type_Id,
                    Loan_Grant_Id = x.Loan_Grant_Id,
                    Demand_NoDemand_Id = x.Demand_NoDemand_Id,
                    Status = x.Status,
                    budgetAmount = x.budgetAmount,
                    //   Amount=Convert.ToDecimal(x.Amount),
                    RemainingAmount = x.ReamainingAmount,
                    Chalu_Punji = x.Chalu_Punji,
                    //budgetAmount=x.bud
                    BudgetId=x.Budget_id,
                    SubBudgetId=x.SubBudget_id

                }).ToList();
                foreach (var item in List)
                {
                    var sourcelist = ent.Kharcha_Entry_Source_Detail.Where(x => x.Kharcha_Entry_Source_Detail_Id == item.Kharcha_Entry_Source_Detail_Id).FirstOrDefault();
                    var amount = sourcelist.Amount == null ? "0" : sourcelist.Amount;
                    item.Amount = amount;
                    decimal remainingamount = 00;
                    decimal totalKhrachaamount = 00;

                    //var alocatedkhracha = ent.Kharcha_Entry_Source_Detail.Where(x => x.Source_Type_Id == item.Source_Type_Id && x.Chalu_Punji == item.Chalu_Punji).ToList();
                    var alocatedkhracha = ent.Kharcha_Entry_Source_Detail.Where(x => x.Source_Type_Id == item.Source_Type_Id && x.Chalu_Punji == item.Chalu_Punji && x.Budget_id==item.BudgetId && x.SubBudget_id==item.SubBudgetId).ToList();

                    foreach (var item2 in alocatedkhracha)
                    {

                        totalKhrachaamount = (totalKhrachaamount + Convert.ToDecimal(item2.Amount));
                    }
                    item.RemainingAmount = (Convert.ToDecimal(item.budgetAmount) - totalKhrachaamount + Convert.ToDecimal(item.Amount)).ToString();

                    //var amountonsorcelist = ent.Budget_Entry_Source_Detail.Where(x => x.Source_Id == item.Source_Id && x.Source_Sub_Type_Id == item.Source_Sub_Type_Id && x.Source_Type_Id == item.Source_Type_Id && x.Sub_Budget_Id == item.SubBudgetId && x.Budget_Id == item.BudgetId).ToList();
                    //string amountTotal = "00";
                    //foreach (var item2 in amountonsorcelist)
                    //{
                    //    var decamount = Convert.ToDecimal(amountTotal);
                    //    amountTotal = (Convert.ToDecimal(amountTotal) + Convert.ToDecimal(item2.Amount)).ToString();
                    //}
                    //var amounttdec = Convert.ToDecimal(amountTotal);
                    //item.budgetAmount = amounttdec.ToString();

                }
                return List;
            }
        }
        public bool UpdateKharchaEntry(KharchaEntryViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var objEditKharchaEntry = ent.Kharcha_Entry.Where(x => x.Kharcha_Entry_Id == model.Kharcha_Entry_Id).SingleOrDefault();
                objEditKharchaEntry.Fiscal_Year_Record_Id = model.Fiscal_Year_Record_Id;
                objEditKharchaEntry.Kharcha_Name_Nepali = model.Kharcha_Name_Nepali;
                objEditKharchaEntry.Kharcha_Code = model.Kharcha_Code;
                objEditKharchaEntry.PlanningEntryType = model.PlanningEntryType;
                objEditKharchaEntry.RemainingAmount = model.RemainingAmount;
                objEditKharchaEntry.Planning_Id = model.Planning_Id;
                objEditKharchaEntry.WorkAreaId = model.WorkAreaId;
                objEditKharchaEntry.KaryekamId = model.KaryekamId;
                // objEditKharchaEntry.Amount = model.Amount;
                objEditKharchaEntry.UpdatedBy = model.UpdatedBy;
                objEditKharchaEntry.UpdatedDate = DateTime.Now;
                objEditKharchaEntry.ward = model.ward;
                objEditKharchaEntry.BudgetId = model.BudgetId;
                objEditKharchaEntry.SubBudgetId = model.SubBudgetId;
                objEditKharchaEntry.Chalu_Punji = model.Chalu_Punji;

                ent.Entry(objEditKharchaEntry).State = EntityState.Modified;

                var objEditKharchaEntrySourceDetail = ent.Kharcha_Entry_Source_Detail.Where(x => x.Kharcha_Entry_Id == model.Kharcha_Entry_Id).ToList();
                foreach (var item in objEditKharchaEntrySourceDetail)
                {
                    ent.Kharcha_Entry_Source_Detail.Remove(item);
                    ent.SaveChanges();
                }
                foreach (var item in model.KharchaSourceList)
                {
                    var Kharcha_Entry_Source_DetailEntity = new Kharcha_Entry_Source_Detail()
                    {
                        Kharcha_Entry_Id = model.Kharcha_Entry_Id,
                        Source_Id = item.Source_Id,
                        Source_Sub_Type_Id = item.Source_Sub_Type_Id,
                        Source_Type_Id = item.Source_Type_Id,
                        Loan_Grant_Id = item.Loan_Grant_Id,
                        Demand_NoDemand_Id = item.Demand_NoDemand_Id,
                        Amount = item.Amount.ToString(),
                        ReamainingAmount = item.RemainingAmount.ToString(),
                        Budget_id = model.BudgetId,
                        SubBudget_id = model.SubBudgetId,
                        Chalu_Punji = model.Chalu_Punji,
                        budgetAmount = item.budgetAmount,
                        Status = true,
                        UpdatedBy = model.UpdatedBy,
                        UpdatedDate = DateTime.Now,
                    };
                    ent.Kharcha_Entry_Source_Detail.Add(Kharcha_Entry_Source_DetailEntity);
                }

                int i = ent.SaveChanges();

                if (i > 0)
                {
                    return true;
                }
                else
                {
                    return false;

                }
            }
        }
        public bool DeleteKharchaEntry(int kharchaEntryId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                KharchaEntryViewModel model = new KharchaEntryViewModel();
                var data = ent.Kharcha_Entry.Where(x => x.Kharcha_Entry_Id == kharchaEntryId).SingleOrDefault();
                data.DeletedBy = model.DeletedBy;
                data.DeletedDate = DateTime.Now;
                int i = ent.SaveChanges();
                if (i > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
        public List<KharchaEntryViewModel> AlreadyAlocatedKhrahaEntryList(int id, int budgecttypeid)
        {

            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                KharchaEntryViewModel model = new KharchaEntryViewModel();
                List<KharchaEntryViewModel> List = (from b in ent.Kharcha_Entry
                                                    join bs in ent.Kharcha_Entry_Source_Detail on b.Kharcha_Entry_Id equals bs.Kharcha_Entry_Id
                                                    select new KharchaEntryViewModel()
                                                    {
                                                        //   Budget_Entry_Id = b.Budget_Entry_Id,
                                                        Fiscal_Year_Record_Id = b.Fiscal_Year_Record_Id,
                                                        //   Budget_Id = b.Budget_Id,
                                                        //   Sub_Budget_Id = b.Sub_Budget_Id,
                                                        FiscalYearRecord = b.FiscalYearRecord.Title,
                                                        //  BudgetName = b.Budget_Setup.Budget_Name_Nepali,
                                                        //  SubBudgetName = b.Sub_Budget_Setup.Budget_Sub_Id_Name_Nepali,
                                                        Planning_Id = b.Planning_Id,
                                                        WorkAreaId = b.WorkAreaId,
                                                        ward = b.ward,
                                                        KaryekamId = b.KaryekamId,
                                                        PlanningEntryType = b.PlanningEntryType,
                                                        Kharcha_Code = b.Kharcha_Code,

                                                        Chalu_Punji = b.Chalu_Punji,
                                                        Status = b.Status ?? false,
                                                        DeletedDate = b.DeletedDate,
                                                        Amount = bs.Amount,
                                                        Source_Id = bs.Source_Id,
                                                        Source_Type_Id = bs.Source_Type_Id,
                                                        Source_Sub_Type_Id = bs.Source_Sub_Type_Id,
                                                        RemainingAmount = bs.ReamainingAmount,
                                                        budgetAmount = bs.budgetAmount,
                                                    }).Where(x => x.DeletedDate == null && x.Source_Type_Id == id && x.Chalu_Punji == budgecttypeid).ToList();
                return List;
            }

        }



      

    }
}