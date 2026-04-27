using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.PlaningEntryViewModel;
using Planning.Planning.Entities;
using System.Data.Entity;


namespace Planning.Areas.Admin.Providers.BudgetEntryProvider
{
    public class BudgetAllocationProvider
    {
        public bool InsertBudgetAllocation(BudgetAllocationViewModel model)
        {
            int BudgetAllocationId = 0;

            if (String.IsNullOrEmpty(model.TotalAmountChaluSting))
            {
                model.TotalAmountChaluSting = "00";
            }     if (String.IsNullOrEmpty(model.TotalAmountPungiString))
            {
                model.TotalAmountPungiString = "00";
            }     if (String.IsNullOrEmpty(model.TotalAmountString))
            {
                model.TotalAmountString = "00";
            }
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var Budget_AllocationEntity = new BudgetAllocation()
                {
                    FiscialYear = model.FiscialYear,
                    KulYogAmount = model.KulYogAmount,
                    KulYogAmountString = model.KulYogAmountString,

                    TotalAmountChalu = Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(model.TotalAmountChaluSting)) ,
                
                    TotalAmountChaluSting = model.TotalAmountChaluSting,
                    TotalAmount = Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(model.TotalAmountString)),
                    TotalAmountString = model.TotalAmountString,
                    TotalAmountPungiString = model.TotalAmountPungiString,
                    TotalAmountPunji = Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(model.TotalAmountPungiString)),
                    wardId=model.wardId
                                       
                };
                ent.BudgetAllocations.Add(Budget_AllocationEntity);
                BudgetAllocationId = Budget_AllocationEntity.BudgetAllocationId;
              

                foreach (var item in model.BudgetWorkAreaViewModellist)
                {
                    if (String.IsNullOrEmpty(item.AmountString))
                    {
                        item.AmountString = "00";
                    }
                    var workAreaWiseBudgetAllocationdata = new WorkAreaWiseBudgetAllocation()
                    {
                        BudgerAllocationId = BudgetAllocationId,
                        AmountString = item.AmountString,
                        WorkAreaId = item.WorkAreaId,
                        Amount = Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(item.AmountString)),
                    };
                    ent.WorkAreaWiseBudgetAllocations.Add(workAreaWiseBudgetAllocationdata);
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

        public bool Update(BudgetAllocationViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                if (String.IsNullOrEmpty(model.TotalAmountChaluSting))
                {
                    model.TotalAmountChaluSting = "00";
                }
                if (String.IsNullOrEmpty(model.TotalAmountPungiString))
                {
                    model.TotalAmountPungiString = "00";
                }
                if (String.IsNullOrEmpty(model.TotalAmountString))
                {
                    model.TotalAmountString = "00";
                }
                var objEntry = ent.BudgetAllocations.Where(x => x.BudgetAllocationId == model.BudgetAllocationId).FirstOrDefault();
                objEntry.FiscialYear = model.FiscialYear;
                objEntry.KulYogAmount = model.KulYogAmount;
                objEntry.KulYogAmountString = model.KulYogAmountString;
                objEntry.TotalAmountChalu = Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(model.TotalAmountChaluSting));
                objEntry.TotalAmountChaluSting = model.TotalAmountChaluSting;
                objEntry.TotalAmount = Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(model.TotalAmountString));
                objEntry.TotalAmountString = model.TotalAmountString;
                //objEntry.TotalAmountChalu = model.TotalAmountChalu;
                objEntry.wardId = model.wardId;
                objEntry.TotalAmountPunji = Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(model.TotalAmountPungiString));
                objEntry.TotalAmountPungiString = model.TotalAmountPungiString;
                ent.Entry(objEntry).State = EntityState.Modified;
                var objDetailList = ent.WorkAreaWiseBudgetAllocations.Where(x => x.BudgerAllocationId == model.BudgetAllocationId).ToList();
                foreach (var item in objDetailList)
                {
                    ent.WorkAreaWiseBudgetAllocations.Remove(item);
                    ent.SaveChanges();
                }
                foreach (var item in model.BudgetWorkAreaViewModellist)
                {
                    if (String.IsNullOrEmpty(item.AmountString))
                    {
                        item.AmountString = "00";
                    }
                    var objWBA = new WorkAreaWiseBudgetAllocation()
                    {
                        Amount = Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(item.AmountString)),
                        AmountString =item.AmountString,
                        BudgerAllocationId=model.BudgetAllocationId,
                        WorkAreaId=item.WorkAreaId,
                    };
                    ent.WorkAreaWiseBudgetAllocations.Add(objWBA);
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

        public List<BudgetAllocationViewModel> Get(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                BudgetAllocationViewModel model = new BudgetAllocationViewModel();
                List<BudgetAllocationViewModel> List = (from k in ent.BudgetAllocations
                                                        where k.BudgetAllocationId==id
                                                    select new BudgetAllocationViewModel()
                                                    {
                                                        BudgetAllocationId=k.BudgetAllocationId,
                                                        FiscialYear = k.FiscialYear,
                                                        KulYogAmount = k.KulYogAmount,
                                                        KulYogAmountString = k.KulYogAmountString,
                                                        TotalAmountChalu = k.TotalAmountChalu,
                                                        TotalAmountChaluSting = k.TotalAmountChaluSting,
                                                        TotalAmount = k.TotalAmount,
                                                        TotalAmountString = k.TotalAmountString,
                                                        TotalAmountPungiString = k.TotalAmountPungiString,
                                                        TotalAmountPunji = k.TotalAmountPunji,
                                                        wardId = k.wardId

                                                    }).ToList();
                return List;
            }
        }
        public List<BudgetWorkAreaViewModel> GetWardWiseList(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                BudgetWorkAreaViewModel model = new BudgetWorkAreaViewModel();
                List<BudgetWorkAreaViewModel> List = (from k in ent.WorkAreaWiseBudgetAllocations
                                                      where k.BudgerAllocationId == id
                                                      select new BudgetWorkAreaViewModel()
                                                      {
                                                          Amount = k.Amount,
                                                          WorkAreaId=k.WorkAreaId,
                                                          AmountString=k.AmountString

                                                          
                                                      }).ToList();
                return List;
            }
        }
        public List<BudgetAllocationViewModel> GetReport()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                BudgetAllocationViewModel model = new BudgetAllocationViewModel();
                List<BudgetAllocationViewModel> List = (from k in ent.BudgetAllocations
                                                        select new BudgetAllocationViewModel()
                                                        {
                                                            BudgetAllocationId = k.BudgetAllocationId,
                                                            FiscialYear = k.FiscialYear,
                                                            KulYogAmount = k.KulYogAmount,
                                                            KulYogAmountString = k.KulYogAmountString,
                                                            TotalAmountChalu = k.TotalAmountChalu,
                                                            TotalAmountChaluSting = k.TotalAmountChaluSting,
                                                            TotalAmount = k.TotalAmount,
                                                            TotalAmountString = k.TotalAmountString,
                                                            TotalAmountPungiString = k.TotalAmountPungiString,
                                                            TotalAmountPunji = k.TotalAmountPunji,
                                                            wardId = k.wardId

                                                        }).ToList();
                foreach (var item in List)
                {
                    item.BudgetWorkAreaViewModellist = (from a in ent.WorkAreaWiseBudgetAllocations
                                                        where a.BudgerAllocationId == item.BudgetAllocationId
                                                        select new BudgetWorkAreaViewModel()
                                                        {
                                                            Amount = a.Amount,
                                                            WorkAreaId = a.WorkAreaId,
                                                            AmountString = a.AmountString


                                                        }).ToList();
                }
                return List;
            }

           
        }
        public  bool delete(int id)
        { using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                try
                {
                    var data = ent.WorkAreaWiseBudgetAllocations.Where(x => x.BudgerAllocationId == id).ToList();
                    foreach (var item in data)
                    {
                        ent.WorkAreaWiseBudgetAllocations.Remove(item);
                    }
                    var datas = ent.BudgetAllocations.Where(x => x.BudgetAllocationId == id).FirstOrDefault();
                    if (datas != null)
                    {
                        ent.BudgetAllocations.Remove(datas);
                    }
                }
                catch (Exception)
                {

                    throw;
                }
              var result= ent.SaveChanges();
                if (result>0)
                {
                    return true; 
                }
                else
                {
                    return false;
                }
               
            }
        }
    }
}