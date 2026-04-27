using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.BudgetEntryViewModel;
using Planning.Planning.Entities;
using System.Data.Entity;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Providers.BudgetEntryProvider
{
    public class BudgetEntryProvider
    {
        public List<BudgetEntryViewModel> BudgetEntryList()
        {

            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                BudgetEntryViewModel model = new BudgetEntryViewModel();
                List<BudgetEntryViewModel> List = (from b in ent.Budget_Entry
                                                   join bs in ent.Budget_Entry_Source_Detail on b.Budget_Entry_Id equals bs.Budget_Entry_Id
                                                   select new BudgetEntryViewModel()
                                                   {
                                                       Budget_Entry_Id = b.Budget_Entry_Id,
                                                       Fiscal_Year_Record_Id = b.Fiscal_Year_Record_Id,
                                                       Budget_Id = b.Budget_Id,
                                                       Sub_Budget_Id = b.Sub_Budget_Id,
                                                       FiscalYearRecord = b.FiscalYearRecord.Title,
                                                       BudgetName = b.Budget_Setup.Budget_Name_Nepali,
                                                       SubBudgetName = b.Sub_Budget_Setup.Budget_Sub_Id_Name_Nepali,
                                                       Chalu_Punji = b.Chalu_Punji,
                                                       Status = b.Status ?? false,
                                                       DeletedDate = b.DeletedDate,
                                                       Amount=bs.Amount,
                                                   }).Where(x => x.DeletedDate == null).ToList();
                return List;
            }

            //using (PLANNINGEntities ent = new PLANNINGEntities())
            //{
            //    List<BudgetEntryViewModel> Budget = ent.Budget_Entry.Select(x => new BudgetEntryViewModel()
            //    {
            //        Budget_Entry_Id = x.Budget_Entry_Id,
            //        Fiscal_Year_Record_Id = x.Fiscal_Year_Record_Id,
            //        Budget_Id = x.Budget_Id,
            //        Sub_Budget_Id = x.Sub_Budget_Id,
            //        FiscalYearRecord = x.FiscalYearRecords.Title,
            //        BudgetName = x.Budget_Setup.Budget_Name_Nepali,
            //        SubBudgetName = x.Sub_Budget_Setup.Budget_Sub_Id_Name_Nepali,
            //        Chalu_Punji = x.Chalu_Punji,
            //        Status = x.Status ?? false,
            //        CreatedBy = x.CreatedBy,
            //        CreatedDate = x.CreatedDate,
            //        DeletedBy = x.DeletedBy,
            //        DeletedDate = x.DeletedDate,
            //    }).Where(x => x.DeletedDate == null).ToList();
            //    return Budget;
            //}
        }


        public List<BudgetEntryViewModel> AlreadyAlocatedBudgetEntryList( int id)
        {

            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                BudgetEntryViewModel model = new BudgetEntryViewModel();
                List<BudgetEntryViewModel> List = (from b in ent.Budget_Entry
                                                   join bs in ent.Budget_Entry_Source_Detail on b.Budget_Entry_Id equals bs.Budget_Entry_Id
                                                   select new BudgetEntryViewModel()
                                                   {
                                                       Budget_Entry_Id = b.Budget_Entry_Id,
                                                       Fiscal_Year_Record_Id = b.Fiscal_Year_Record_Id,
                                                       Budget_Id = b.Budget_Id,
                                                       Sub_Budget_Id = b.Sub_Budget_Id,
                                                       FiscalYearRecord = b.FiscalYearRecord.Title,
                                                       BudgetName = b.Budget_Setup.Budget_Name_Nepali,
                                                       SubBudgetName = b.Sub_Budget_Setup.Budget_Sub_Id_Name_Nepali,
                                                       Chalu_Punji = b.Chalu_Punji,
                                                       Status = b.Status ?? false,
                                                       DeletedDate = b.DeletedDate,
                                                       Amount = bs.Amount,
                                                       Source_Id=bs.Source_Id,
                                                       Source_Type_Id=bs.Source_Type_Id,
                                                       Source_Sub_Type_Id=bs.Source_Sub_Type_Id
                                                   }).Where(x => x.DeletedDate == null && x.Source_Type_Id==id ).ToList();
                return List;
            }
            
        }

        public bool InsertBudgetEntry(BudgetEntryViewModel model)
        {
            int budgetEntryId = 0;
            string BUNo = "";
            int SubBudgetId = 0;
            int budgetid = 0;
            int chalupunji = 0;
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var Budget_EntryEntity = new Budget_Entry()
                {
                    Fiscal_Year_Record_Id = model.Fiscal_Year_Record_Id,
                    Budget_Id = model.Budget_Id,
                    Sub_Budget_Id = model.Sub_Budget_Id,
                    Chalu_Punji = model.Chalu_Punji,
                    BausiUpasirshikNo = Utility.CommonUtility.GetBausiUpaSirskikNoById(model.Sub_Budget_Id ?? 0),
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                };
                ent.Budget_Entry.Add(Budget_EntryEntity);
                budgetEntryId = Budget_EntryEntity.Budget_Entry_Id;
                BUNo = Budget_EntryEntity.BausiUpasirshikNo;
                SubBudgetId = Budget_EntryEntity.Sub_Budget_Id??0;
                budgetid = Budget_EntryEntity.Budget_Id ?? 0;
                chalupunji = Budget_EntryEntity.Chalu_Punji ?? 0;

                foreach (var item in model.SourceList)
                {
                    var Budget_Entry_Source_DetailEntity = new Budget_Entry_Source_Detail()
                    {
                        Budget_Entry_Id = budgetEntryId,
                        Budget_Id= budgetid,
                        Chalu_Punji=chalupunji,
                        Source_Id = item.Source_Id,
                        Source_Sub_Type_Id = item.Source_Sub_Type_Id,
                        Source_Type_Id = item.Source_Type_Id,
                        Loan_Grant_Id = item.Loan_Grant_Id,
                        Demand_NoDemand_Id = item.Demand_NoDemand_Id,
                        Amount = item.Amount,
                        BausiUpasirshikNo = BUNo,
                        Sub_Budget_Id= SubBudgetId,
                        RemainigAmount=item.RemainingAmount,
                        EstimatedAmount=item.estimatedAmount,
                        Status = true,
                        CreatedBy = model.CreatedBy,
                        CreatedDate = DateTime.Now,
                    };
                    ent.Budget_Entry_Source_Detail.Add(Budget_Entry_Source_DetailEntity);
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

        public List<BudgetEntryViewModel> GetBudgetEntry(int BudgetEntryId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                BudgetEntryViewModel model = new BudgetEntryViewModel();
                List<BudgetEntryViewModel> List = (from b in ent.Budget_Entry
                                                   where b.Budget_Entry_Id == BudgetEntryId
                                                   select new BudgetEntryViewModel()
                                                   {
                                                       Budget_Entry_Id = b.Budget_Entry_Id,
                                                       Fiscal_Year_Record_Id = b.Fiscal_Year_Record_Id,
                                                       Budget_Id = b.Budget_Id,
                                                       Sub_Budget_Id = b.Sub_Budget_Id,
                                                       Chalu_Punji = b.Chalu_Punji,
                                                       Status = b.Status ?? false,
                                                   }).ToList();
                return List;
            }
        }
        public List<BudgetEntryViewModel> GetSourceList(int BudgetEntryId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<BudgetEntryViewModel> List = ent.Budget_Entry_Source_Detail.Where(x => x.Budget_Entry_Id == BudgetEntryId && x.DeletedDate==null).Select(x => new BudgetEntryViewModel()
                {
                    Budget_Entry_Source_Detail_Id = x.Budget_Entry_Source_Detail_Id,
                    Budget_Entry_Id = x.Budget_Entry_Id ?? 0,
                    Source_Id = x.Source_Id,
                    Source_Sub_Type_Id = x.Source_Sub_Type_Id,
                    Source_Type_Id = x.Source_Type_Id,
                    Loan_Grant_Id = x.Loan_Grant_Id,
                    Demand_NoDemand_Id = x.Demand_NoDemand_Id,
                    Amount = x.Amount,
                    estimatedAmount=x.EstimatedAmount,
                    RemainingAmount=x.RemainigAmount,
                    Status = x.Status
                }).ToList();

                foreach (var item in List)
                {
                   // string editremainingAmount="00";
                    //decimal deceditremainingAmount=00;
                   // string stotalspendamount = "00";
                    decimal totalspendamount = 00;

                    var entrybudgectlist = ent.Budget_Entry_Source_Detail.Where(x => x.Source_Type_Id == item.Source_Type_Id).ToList();
                    foreach (var item2 in entrybudgectlist)
                    {
                        decimal spendamount =Convert.ToDecimal(item2.Amount) ;
                         totalspendamount = totalspendamount + spendamount;

                    }
                    item.RemainingAmount = (Convert.ToDecimal(item.estimatedAmount) - totalspendamount + Convert.ToDecimal(item.Amount)).ToString();

                }
                return List;
            }
        }


        public bool UpdateBudgetEntry(BudgetEntryViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var objEditBudgetEntry = ent.Budget_Entry.Where(x => x.Budget_Entry_Id == model.Budget_Entry_Id).SingleOrDefault();
                objEditBudgetEntry.Fiscal_Year_Record_Id = model.Fiscal_Year_Record_Id;
                objEditBudgetEntry.Budget_Id = model.Budget_Id;
                objEditBudgetEntry.Sub_Budget_Id = model.Sub_Budget_Id;
                objEditBudgetEntry.Chalu_Punji = model.Chalu_Punji;
                objEditBudgetEntry.UpdatedBy = model.UpdatedBy;
                objEditBudgetEntry.UpdatedDate = DateTime.Now;
                ent.Entry(objEditBudgetEntry).State = EntityState.Modified;

                var objEditBudgetEntrySourceDetail = ent.Budget_Entry_Source_Detail.Where(x => x.Budget_Entry_Id == model.Budget_Entry_Id).ToList();
                foreach (var item in objEditBudgetEntrySourceDetail)
                {
                    ent.Budget_Entry_Source_Detail.Remove(item);
                    ent.SaveChanges();
                }
                foreach (var item in model.SourceList)
                {
                    var Budget_Entry_Source_DetailEntity = new Budget_Entry_Source_Detail()
                    {
                        Budget_Entry_Id = model.Budget_Entry_Id,
                        Budget_Id=model.Budget_Id,
                        Sub_Budget_Id=model.Sub_Budget_Id,
                        Chalu_Punji=model.Chalu_Punji,
                        Source_Id = item.Source_Id,
                        Source_Sub_Type_Id = item.Source_Sub_Type_Id,
                        Source_Type_Id = item.Source_Type_Id,
                        Loan_Grant_Id = item.Loan_Grant_Id,
                        Demand_NoDemand_Id = item.Demand_NoDemand_Id,
                        Amount = item.Amount,
                        RemainigAmount=item.RemainingAmount,
                        EstimatedAmount=item.estimatedAmount,
                        Status = true,
                        UpdatedBy = model.UpdatedBy,
                        UpdatedDate = DateTime.Now,
                    };
                    ent.Budget_Entry_Source_Detail.Add(Budget_Entry_Source_DetailEntity);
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
        public bool DeleteBudgetEntry(int BudgetEntryId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                BudgetEntryViewModel model = new BudgetEntryViewModel();
                var data = ent.Budget_Entry.Where(x => x.Budget_Entry_Id == BudgetEntryId).SingleOrDefault();
                data.DeletedBy = model.DeletedBy;
                data.DeletedDate = DateTime.Now;
                int i = ent.SaveChanges();

                try
                {
                    var sourcedata = ent.Budget_Entry_Source_Detail.Where(x => x.Budget_Entry_Id == BudgetEntryId).ToList();
                    if (sourcedata.Count > 0)
                    {
                        foreach (var item in sourcedata)
                        {
                            item.DeletedBy = model.DeletedBy;
                            item.DeletedDate = DateTime.Now;
                            ent.SaveChanges();
                        }
                    }
                }
                catch (Exception)
                {
                    return false;
                    throw;
                }
         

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

        public static SelectList PopulateBudgetList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<BudgetEntryViewModel> List = (from b in ent.Budget_Setup
                                                   select new BudgetEntryViewModel()
                                                   {
                                                       Budget_Id = b.Budget_Id,
                                                       BudgetCode = b.Budget_Code,
                                                       BudgetName = b.Budget_Name_Nepali,
                                                       DeletedDate = b.DeletedDate,
                                                   }).Where(x => x.DeletedDate == null).ToList();
                BudgetEntryViewModel model = new BudgetEntryViewModel();
                List<BudgetEntryViewModel> List1 = new List<BudgetEntryViewModel>();
                foreach (var item in List)
                {
                    model.BudgetName = item.BudgetName + "(" + item.BudgetCode + ")";
                    List1.Add(new BudgetEntryViewModel { Budget_Id = item.Budget_Id, BudgetName = model.BudgetName });
                }
                return new SelectList(List1.ToList(), "Budget_Id", "BudgetName");
            }
        }

        public static SelectList PopulateSubBudgetList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<BudgetEntryViewModel> List = (from sb in ent.Sub_Budget_Setup
                                                   select new BudgetEntryViewModel()
                                                   {
                                                       Sub_Budget_Id = sb.Budget_Sub_Id,
                                                       Budget_Id = sb.Budget_Id,
                                                       SubBudgetCode = sb.Budget_Sub_Code,
                                                       SubBudgetName = sb.Budget_Sub_Id_Name_Nepali,
                                                       DeletedDate = sb.DeletedDate,
                                                   }).Where(x => x.DeletedDate == null).ToList();
                BudgetEntryViewModel model = new BudgetEntryViewModel();
                List<BudgetEntryViewModel> List1 = new List<BudgetEntryViewModel>();
                foreach (var item in List)
                {
                    model.SubBudgetName = item.SubBudgetName + "(" + item.SubBudgetCode + ")";
                    List1.Add(new BudgetEntryViewModel { Sub_Budget_Id = item.Sub_Budget_Id, SubBudgetName = model.SubBudgetName });
                }
                return new SelectList(List1.ToList(), "Sub_Budget_Id", "SubBudgetName");
            }
        }

        //public static SelectList PopulateSubBudgetListFromBudgetEntry(int id)
        //{
        //    using (PLANNINGEntities ent = new PLANNINGEntities())
        //    {
        //        List<BudgetEntryViewModel> List = (from sb in ent.Budget_Entry
        //                                           where sb.Fiscal_Year_Record_Id == id
        //                                           select new BudgetEntryViewModel()
        //                                           {
        //                                               Fiscal_Year_Record_Id = sb.Fiscal_Year_Record_Id,
        //                                               Sub_Budget_Id = sb.Sub_Budget_Id,
        //                                               SubBudgetCode = sb.BausiUpasirshikNo,
        //                                               SubBudgetName = sb.Sub_Budget_Setup.Budget_Sub_Id_Name_Nepali,
        //                                               Budget_Id = sb.Budget_Id,
        //                                               DeletedDate = sb.DeletedDate,
        //                                           }).Where(x => x.DeletedDate == null).ToList();
        //        BudgetEntryViewModel model = new BudgetEntryViewModel();
        //        List<BudgetEntryViewModel> List1 = new List<BudgetEntryViewModel>();
        //        foreach (var item in List)
        //        {
        //            model.SubBudgetName = item.SubBudgetName + "(" + item.SubBudgetCode + ")";
        //            List1.Add(new BudgetEntryViewModel { Sub_Budget_Id = item.Sub_Budget_Id, SubBudgetName = model.SubBudgetName });
        //        }
        //        return new SelectList(List1.ToList(), "Sub_Budget_Id", "SubBudgetName");
        //    }
        //}


        public static SelectList PopulateSubBudgetListFromBudgetEntry(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<BudgetEntryViewModel> List = (from sb in ent.Budget_Entry
                                                   where sb.Fiscal_Year_Record_Id == id
                                                   select new BudgetEntryViewModel()
                                                   {
                                                       Fiscal_Year_Record_Id = sb.Fiscal_Year_Record_Id,
                                                       Sub_Budget_Id = sb.Sub_Budget_Id,
                                                       SubBudgetCode = sb.BausiUpasirshikNo,
                                                       SubBudgetName = sb.Sub_Budget_Setup.Budget_Sub_Id_Name_Nepali,
                                                       Budget_Id = sb.Budget_Id,
                                                       DeletedDate = sb.DeletedDate,
                                                   }).Where(x => x.DeletedDate == null).GroupBy(x=>x.Sub_Budget_Id).Select(g=>g.FirstOrDefault()).ToList();
                //}).Where(x => x.DeletedDate == null).Distinct().ToList();
                BudgetEntryViewModel model = new BudgetEntryViewModel();
                List<BudgetEntryViewModel> List1 = new List<BudgetEntryViewModel>();
                foreach (var item in List)
                {
                    model.SubBudgetName = item.SubBudgetName + "(" + item.SubBudgetCode + ")";
                    List1.Add(new BudgetEntryViewModel { Sub_Budget_Id = item.Sub_Budget_Id, SubBudgetName = model.SubBudgetName });
                }
                return new SelectList(List1.ToList(), "Sub_Budget_Id", "SubBudgetName");
            }
        }


        public List<BudgetEntryViewModel> BudgetEntryReport(int? fiscalYearRecordId, int? budgetId, int? budgetSubId, int? chaluPunji, int? sourceId, int? rinAnudan)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                BudgetEntryViewModel model = new BudgetEntryViewModel();
                List<BudgetEntryViewModel> listResult = (from b in ent.Budget_Entry
                                                         join bs in ent.Budget_Entry_Source_Detail on b.Budget_Entry_Id equals bs.Budget_Entry_Id
                                                         select new BudgetEntryViewModel()
                                                         {
                                                             Budget_Entry_Id = b.Budget_Entry_Id,
                                                             Fiscal_Year_Record_Id = b.Fiscal_Year_Record_Id,
                                                             FiscalYearRecord = b.FiscalYearRecord.Title,
                                                             Budget_Id = b.Budget_Id,
                                                             BudgetName = b.Budget_Setup.Budget_Name_Nepali,
                                                             Sub_Budget_Id = b.Sub_Budget_Id,
                                                             SubBudgetName = b.Sub_Budget_Setup.Budget_Sub_Id_Name_Nepali,
                                                             Chalu_Punji = b.Chalu_Punji,
                                                             BausiUpasirshikNo = b.BausiUpasirshikNo,
                                                             Source_Id = bs.Source_Id,
                                                             SourceName = bs.Source_Setup.Source_Name_Nepali,
                                                             Source_Sub_Type_Id = bs.Source_Sub_Type_Id,
                                                             SourceSubType = bs.Source_Sub_Type.Source_Sub_Type_Name_Nepali,
                                                             Source_Type_Id = bs.Source_Type_Id,
                                                             SourceType = bs.Source_Type_Setup.Source_Type_Name_Nepali,
                                                             Loan_Grant_Id = bs.Loan_Grant_Id,
                                                             Demand_NoDemand_Id = bs.Demand_NoDemand_Id,
                                                             Amount = bs.Amount,
                                                             DeletedDate = b.DeletedDate,
                                                         }).Where(x => x.DeletedDate == null).ToList();

                if (!String.IsNullOrEmpty(fiscalYearRecordId.ToString()))
                {
                    listResult = listResult.Where(x => x.Fiscal_Year_Record_Id == fiscalYearRecordId).ToList();
                }
                if (!String.IsNullOrEmpty(budgetId.ToString()))
                {
                    listResult = listResult.Where(x => x.Budget_Id == budgetId).ToList();
                }
                if (!String.IsNullOrEmpty(budgetSubId.ToString()))
                {
                    listResult = listResult.Where(x => x.Sub_Budget_Id == budgetSubId).ToList();
                }
                if (!String.IsNullOrEmpty(chaluPunji.ToString()))
                {
                    listResult = listResult.Where(x => x.Chalu_Punji == chaluPunji).ToList();
                }
                if (!String.IsNullOrEmpty(sourceId.ToString()))
                {
                    listResult = listResult.Where(x => x.Source_Id == sourceId).ToList();
                }
                if (!String.IsNullOrEmpty(rinAnudan.ToString()))
                {
                    listResult = listResult.Where(x => x.Loan_Grant_Id == rinAnudan).ToList();
                }

                return listResult;
            }
        }

    }
}