using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class WardSetupProvider
    {
        public bool InsertWardSetup(WardSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var Ward_SetupEntity = new Ward_Setup()
                {
                    Municipality_Id = model.Municipality_Id,
                    Ward_Name_Nepali = model.Ward_Name_Nepali,
                    Ward_Name_English = model.Ward_Name_English,
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                };
                ent.Ward_Setup.Add(Ward_SetupEntity);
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

        public List<WardSetupViewModel> wardList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<WardSetupViewModel> Ward = ent.Ward_Setup.Select(x => new WardSetupViewModel()
                {
                    Ward_Id = x.Ward_Id,
                    Municipality_Id = x.Municipality_Id,
                    MunicipalityName = x.Municipality_Setup.Municipality_Name_Nepali,
                    Ward_Name_Nepali = x.Ward_Name_Nepali,
                    Ward_Name_English = x.Ward_Name_English,
                    Status = x.Status ?? false,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                }).Where(x => x.DeletedDate == null).ToList();
                return Ward;
            }
        }

        public WardSetupViewModel GetWard(int WardId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                WardSetupViewModel model = new WardSetupViewModel();
                var data = ent.Ward_Setup.Where(x => x.Ward_Id == WardId).Select(x => new WardSetupViewModel()
                {
                    Ward_Id = x.Ward_Id,
                    Municipality_Id = x.Municipality_Id,
                    MunicipalityName = x.Municipality_Setup.Municipality_Name_Nepali,
                    Ward_Name_Nepali = x.Ward_Name_Nepali,
                    Ward_Name_English = x.Ward_Name_English,
                    Status = x.Status ?? false,
                }).SingleOrDefault();
                return data;
            }
        }

        public bool UpdateWard(WardSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Ward_Setup.Where(x => x.Ward_Id == model.Ward_Id).SingleOrDefault();
                data.Ward_Id = model.Ward_Id;
                data.Municipality_Id = model.Municipality_Id;
                data.Ward_Name_Nepali = model.Ward_Name_Nepali;
                data.Ward_Name_English = model.Ward_Name_English;
                data.Status = model.Status;
                data.UpdatedBy = model.UpdatedBy;
                data.UpdatedDate = DateTime.Now;
                int i = ent.SaveChanges();
                if (i > 0)
                    return true;
                else
                    return false;
            }
        }

        public bool DeleteWard(int WardId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                WardSetupViewModel model = new WardSetupViewModel();
                var data = ent.Ward_Setup.Where(x => x.Ward_Id == WardId).SingleOrDefault();
                data.Status = false;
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
    }
}