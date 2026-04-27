using Planning.Areas.Admin.Models.NewSetupViewModel;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Providers.NewSetupProvider
{
    public class BudgetUpasirshakProvider
    {
        public List<BudgetUpasirshakViewModel> GetBudgetUpasirshakList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<BudgetUpasirshakViewModel> data = ent.BudgetUpasirshaks.Where(x => x.Status == true).Select(x => new BudgetUpasirshakViewModel()
                {
                    BudgetUpaSirshakId = x.BudgetUpaSirshakId,
                    //  ChaluAmount = x.ChaluAmount,
                    //   Chalu_Punjigat = x.Chalu_Punjigat??false,
                    FiscalYearId = x.FiscalYearId,
                    //   PunjigatAmount = x.PunjigatAmount,
                    //   TotalAmount = x.TotalAmount,
                    UpaSirshakCode = x.UpaSirshakCode,
                    UpaSirshakName = x.UpaSirshakName,
                    Status = x.Status
                }).ToList();
                return data;
            }
        }
        public BudgetUpasirshakViewModel GetBudgetUpasirshakById(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                BudgetUpasirshakViewModel data = ent.BudgetUpasirshaks.Where(x => x.BudgetUpaSirshakId == id).Select(x => new BudgetUpasirshakViewModel()
                {
                    BudgetUpaSirshakId = x.BudgetUpaSirshakId,
                    //    ChaluAmount = x.ChaluAmount,
                    //   Chalu_Punjigat = x.Chalu_Punjigat ?? false,
                    FiscalYearId = x.FiscalYearId,
                    //    PunjigatAmount = x.PunjigatAmount,
                    //   TotalAmount = x.TotalAmount,
                    UpaSirshakCode = x.UpaSirshakCode,
                    UpaSirshakName = x.UpaSirshakName,
                    Status = x.Status
                }).FirstOrDefault();
                return data;
            }
        }

        public bool InsertUpdate(BudgetUpasirshakViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var i = 0;
                if (model.BudgetUpaSirshakId > 0)
                {
                    var data = ent.BudgetUpasirshaks.Where(x => x.BudgetUpaSirshakId == model.BudgetUpaSirshakId).FirstOrDefault();
                    if (data != null)
                    {
                        //    data.ChaluAmount = model.ChaluAmount;
                        //    data.Chalu_Punjigat = model.Chalu_Punjigat;
                        data.FiscalYearId = model.FiscalYearId;
                        //   data.PunjigatAmount = model.PunjigatAmount;
                        data.UpaSirshakCode = model.UpaSirshakCode;
                        data.UpaSirshakName = model.UpaSirshakName;
                        //   data.TotalAmount = model.TotalAmount;
                        data.Status = true;
                        ent.Entry(data).State = EntityState.Modified;
                        i = ent.SaveChanges();
                    }
                    else
                    {
                        i = 0;
                    }
                }
                else
                {
                    var data = new BudgetUpasirshak()
                    {
                        //    ChaluAmount = model.ChaluAmount,
                        //   Chalu_Punjigat = model.Chalu_Punjigat,
                        FiscalYearId = model.FiscalYearId,
                        //    PunjigatAmount = model.PunjigatAmount,
                        UpaSirshakCode = model.UpaSirshakCode,
                        UpaSirshakName = model.UpaSirshakName,
                        //   TotalAmount = model.TotalAmount,
                        Status = true,
                    };
                    ent.BudgetUpasirshaks.Add(data);
                    i = ent.SaveChanges();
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
        public bool Delete(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {

                var data = ent.BudgetUpasirshaks.Where(x => x.BudgetUpaSirshakId == id).SingleOrDefault();
                var i = 0;
                if (data != null)
                {
                    data.Status = false;
                    ent.Entry(data).State = EntityState.Modified;
                    i = ent.SaveChanges();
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

        public List<BudgetUpasirshakDetailViewModel> GetBudgetUpasirshakDetailList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<BudgetUpasirshakDetailViewModel> data = ent.BudgetUpasirshakDetails.Where(x => x.IsActive == true).Select(x => new BudgetUpasirshakDetailViewModel()
                {
                    Id = x.Id,
                    ChaluAmount = x.TotalChaluAmount,
                    BudgetUpasirsakId = x.BudgetUpasirsakId,
                    FiscalYearId = x.FiscalYearId,
                    Punjigat = x.TotalPunjigatAmount,
                    TotalAmount = x.TotalAmount,
                    OfficeId = x.OfficeId,
                    IsActive = x.IsActive,
                    BaidesikAanudan = x.BaidesikAanudan??false,
                    BaidesikAanudan_Chalu= x.BaidesikAanudan_Chalu,
                    BaidesikAanudan_Punjigat= x.BaidesikAanudan_Punjigat,
                    NepalSarkar = x.NepalSarkar ?? false,
                    NepalSarkar_Chalu = x.NepalSarkar_Chalu,
                    NepalSarkar_Punjigat = x.NepalSarkar_Punjigat,
                    BaidesikRin = x.BaidesikRin ?? false,
                    BaidesikRin_Chalu = x.BaidesikRin_Chalu,
                    BaidesikRin_Punjigat = x.BaidesikRin_Punjigat,
                    OfficeName = ent.OfficeSetups.Where(y => y.OfficeId == x.OfficeId).Select(y => y.OfficeName).FirstOrDefault(),
                    BudgetUpasirshakName = ent.BudgetUpasirshaks.Where(y => y.BudgetUpaSirshakId == x.BudgetUpasirsakId).Select(y => y.UpaSirshakName).FirstOrDefault(),
                }).ToList();
                return data;
            }
        }

        public BudgetUpasirshakDetailViewModel GetBudgetUpasirshakDetailById(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                BudgetUpasirshakDetailViewModel data = ent.BudgetUpasirshakDetails.Where(x => x.Id == id).Select(x => new BudgetUpasirshakDetailViewModel()
                {
                    Id = x.Id,
                    ChaluAmount = x.TotalChaluAmount,
                    BudgetUpasirsakId = x.BudgetUpasirsakId,

                    //   Chalu_Punjigat = x.Chalu_Punjigat ?? false,
                    FiscalYearId = x.FiscalYearId,
                    Punjigat = x.TotalPunjigatAmount,
                    IsActive = x.IsActive,
                    OfficeId = x.OfficeId,
                    TotalAmount = x.TotalAmount,
                    BaidesikAanudan = x.BaidesikAanudan ?? false,
                    BaidesikAanudan_Chalu = x.BaidesikAanudan_Chalu,
                    BaidesikAanudan_Punjigat = x.BaidesikAanudan_Punjigat,
                    NepalSarkar = x.NepalSarkar ?? false,
                    NepalSarkar_Chalu = x.NepalSarkar_Chalu,
                    NepalSarkar_Punjigat = x.NepalSarkar_Punjigat,
                    BaidesikRin = x.BaidesikRin ?? false,
                    BaidesikRin_Chalu = x.BaidesikRin_Chalu,
                    BaidesikRin_Punjigat = x.BaidesikRin_Punjigat,
                    OfficeName = ent.OfficeSetups.Where(y => y.OfficeId == x.OfficeId).Select(y => y.OfficeName).FirstOrDefault(),
                    BudgetUpasirshakName = ent.BudgetUpasirshaks.Where(y => y.BudgetUpaSirshakId == x.BudgetUpasirsakId).Select(y => y.UpaSirshakName).FirstOrDefault(),
                }).FirstOrDefault();
                return data;
            }
        }

        public bool InsertUpdateBudgetUpasirshakDetail(BudgetUpasirshakDetailViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
               
                var i = 0;
                if (model.Id > 0)
                {
                    var data = ent.BudgetUpasirshakDetails.Where(x => x.Id == model.Id).FirstOrDefault();
                    if (data != null)
                    {
                        data.FiscalYearId = model.FiscalYearId;
                        data.TotalPunjigatAmount = model.TotalPunjigatAmount;
                        data.IsActive = true;
                        data.OfficeId = model.OfficeId;
                        data.TotalChaluAmount = model.TotalChaluAmount;
                        data.TotalAmount = model.TotalAmount;
                        data.BudgetUpasirsakId = model.BudgetUpasirsakId;
                        data.NepalSarkar = model.NepalSarkar;
                        data.NepalSarkar_Chalu = model.NepalSarkar_Chalu;
                        data.NepalSarkar_Punjigat = model.NepalSarkar_Punjigat;
                        data.BaidesikAanudan = model.BaidesikAanudan;
                        data.BaidesikAanudan_Chalu = model.BaidesikAanudan_Chalu;
                        data.BaidesikAanudan_Punjigat = model.BaidesikAanudan_Punjigat;
                        data.BaidesikRin = model.BaidesikRin;
                        data.BaidesikRin_Chalu = model.BaidesikRin_Chalu;
                        data.BaidesikRin_Punjigat = model.BaidesikRin_Punjigat;
                        ent.Entry(data).State = EntityState.Modified;
                        i = ent.SaveChanges();
                    }
                    else
                    {
                        i = 0;
                    }
                }
                else
                {
                    var data = new BudgetUpasirshakDetail()
                    {
                        BudgetUpasirsakId = model.BudgetUpasirsakId,
                        TotalAmount = model.TotalAmount,
                        TotalChaluAmount = model.TotalChaluAmount,
                        TotalPunjigatAmount = model.TotalPunjigatAmount,
                        FiscalYearId = model.FiscalYearId,
                        OfficeId = model.OfficeId,
                        IsActive = true,
                        NepalSarkar = model.NepalSarkar,
                        NepalSarkar_Chalu = model.NepalSarkar_Chalu,
                        NepalSarkar_Punjigat = model.NepalSarkar_Punjigat,
                        BaidesikAanudan = model.BaidesikAanudan,
                        BaidesikAanudan_Chalu = model.BaidesikAanudan_Chalu,
                        BaidesikAanudan_Punjigat = model.BaidesikAanudan_Punjigat,
                        BaidesikRin = model.BaidesikRin,
                        BaidesikRin_Chalu = model.BaidesikRin_Chalu,
                        BaidesikRin_Punjigat = model.BaidesikRin_Punjigat,
                     };
                    ent.BudgetUpasirshakDetails.Add(data);
                    i = ent.SaveChanges();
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
        public bool DeleteBudgetUpasirshakDetail(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {

                var data = ent.BudgetUpasirshakDetails.Where(x => x.Id == id).SingleOrDefault();
                var i = 0;
                if (data != null)
                {
                    data.IsActive = false;
                    ent.Entry(data).State = EntityState.Modified;
                    i = ent.SaveChanges();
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

        public int InsertExcelUpload(BudgetUpasirshakDetailViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var i = 0;
                using (var transaction = ent.Database.BeginTransaction())
                {
                    try
                    {

                        if (model.list.Count > 0)
                        {
                            foreach (var item in model.list)
                            {
                                var data = new BudgetUpasirshakDetail()
                                {
                                    BudgetUpasirsakId = model.BudgetUpasirsakId,
                                    TotalAmount = model.TotalAmount,
                                    TotalChaluAmount = model.ChaluAmount,
                                    TotalPunjigatAmount = model.Punjigat,
                                    FiscalYearId = model.FiscalYearId,
                                    OfficeId = model.OfficeId,
                                    IsActive = true,
                                };
                                ent.BudgetUpasirshakDetails.Add(data);
                                i = ent.SaveChanges();
                            }
                            transaction.Commit();
                            return i;
                        }
                        else
                        {
                            return i;
                        }

                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        return i;
                    }

                }
            }
        }
    }
}