using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Planning.Areas.Admin.Providers.SetupProviders
{
    //dipen
    public class WardSetupByNagarpalikaProvider
    {
        public bool InsertWardSetup(WardSetupByNagarpalikaViewModel model,string wardPref)
        {            
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                using (var transaction = ent.Database.BeginTransaction())
                {
                    try
                    {
                        for(int j=1;j<=model.WardCount;j++)
                        {
                            var Ward_SetupEntity = new Ward_Setup()
                            {
                                Municipality_Id = model.Municipality_Id,
                                Ward_Name_Nepali = wardPref +Utility.NepaliEnglishNumber.English_Nepali(j.ToString()),//"वडा नं. "
                                Ward_Name_English = "Ward No. "+j.ToString(),
                                Status = true,
                                //CreatedBy = model.CreatedBy,
                                CreatedDate = DateTime.Now,
                            };
                            ent.Ward_Setup.Add(Ward_SetupEntity);                            
                        }
                        int i = ent.SaveChanges();
                        if (i != model.WardCount)
                        {
                            throw new Exception();
                        }
                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        return false;
                    }
                }
            }
        }

        public List<WardSetupByNagarpalikaViewModel> wardListByNagarpalika()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var wardgroup = ent.Ward_Setup.Where(x => x.DeletedDate == null).GroupBy(x => x.Municipality_Id);
                List<WardSetupByNagarpalikaViewModel> Ward = ent.Ward_Setup.Where(x=>x.DeletedDate==null).GroupBy(x=>x.Municipality_Id).Select(x => new WardSetupByNagarpalikaViewModel()
                {
                    Municipality_Id = x.Key,
                    MunicipalityName = x.FirstOrDefault().Municipality_Setup.Municipality_Name_Nepali,
                    WardCount=x.Count()
                }).ToList();
                return Ward;
            }
        }

        public WardSetupByNagarpalikaViewModel GetWardByNagarId(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                WardSetupByNagarpalikaViewModel Ward = ent.Ward_Setup.Where(x => x.DeletedDate == null && x.Municipality_Id == id).GroupBy(x => x.Municipality_Id).Select(x => new WardSetupByNagarpalikaViewModel()
                {
                    Municipality_Id = x.Key,
                    MunicipalityName = x.FirstOrDefault().Municipality_Setup.Municipality_Name_Nepali,
                    WardCount=x.Count()
                }).FirstOrDefault();
                return Ward;
            }
        }
        public bool UpdateWardByNagarpalikaId(WardSetupByNagarpalikaViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                using (var transaction = ent.Database.BeginTransaction())
                {
                    try
                    {
                        #region delete the existing first
                        int i=0;
                        int wardCount = ent.Ward_Setup.Where(x => x.Municipality_Id == model.Municipality_Id && x.DeletedDate==null).Count();
                        if (wardCount != 0)
                        {
                            var data = ent.Ward_Setup.Where(x => x.Municipality_Id == model.Municipality_Id && x.DeletedDate==null);
                            foreach(var item in data)
                            {
                                item.Status = false;
                                //item.DeletedBy = ;
                                item.DeletedDate = DateTime.Now;                                
                            }
                            i=ent.SaveChanges();
                            if(i!=wardCount)
                            {
                                throw new Exception();
                            }
                            i = 0;
                        }
                        #endregion
                        #region then insert as modify
                        for (int j=1;j<=model.WardCount;j++)
                        {
                            var Ward_SetupEntity = new Ward_Setup()
                            {
                                Municipality_Id = model.Municipality_Id,
                                Ward_Name_Nepali = "वडा नं. "+Utility.NepaliEnglishNumber.English_Nepali(j.ToString()),
                                Ward_Name_English = "Ward No. "+j.ToString(),
                                Status = true,
                                //CreatedBy = model.CreatedBy,
                                CreatedDate = DateTime.Now,
                            };
                            ent.Ward_Setup.Add(Ward_SetupEntity);                            
                        }
                        i = ent.SaveChanges();
                        if (!(i == model.WardCount))
                        {
                            throw new Exception();
                        }
                        #endregion
                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        return false;
                    }
                }
            }
        }

        public bool DeleteWardByNagarpalikaId(int NagarId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                using (var transaction = ent.Database.BeginTransaction())
                {
                    try
                    {
                        WardSetupViewModel model = new WardSetupViewModel();
                        var data = ent.Ward_Setup.Where(x => x.Municipality_Id == NagarId && x.DeletedDate==null);
                        foreach(var item in data)
                        {
                            item.Status = false;
                            //item.DeletedBy = ;
                            item.DeletedDate = DateTime.Now;
                            int i=ent.SaveChanges();
                            if (!(i>0))
                            {
                                throw new Exception();
                            }
                        }
                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        return false;
                    }
                }
            }
        }
    }
}