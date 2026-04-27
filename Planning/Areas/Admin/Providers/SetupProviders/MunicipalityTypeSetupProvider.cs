using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class MunicipalityTypeSetupProvider
    {
        public bool InsertMunicipalityType(MunicipalityTypeSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var MunicipalityType_SetupEntity = new MunicipalityType_Setup()
                {
                    MunicipalityType_Name_English = model.MunicipalityType_Name_English,
                    MunicipalityType_Name_Nepali = model.MunicipalityType_Name_Nepali,
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                };
                ent.MunicipalityType_Setup.Add(MunicipalityType_SetupEntity);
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
        public List<MunicipalityTypeSetupViewModel> MunicipalityTypeList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<MunicipalityTypeSetupViewModel> MunicipalityType = ent.MunicipalityType_Setup.Select(x => new MunicipalityTypeSetupViewModel()
                {
                    MunicipalityType_ID = x.MunicipalityType_ID,
                    MunicipalityType_Name_English = x.MunicipalityType_Name_English,
                    MunicipalityType_Name_Nepali = x.MunicipalityType_Name_Nepali,
                    Status = x.Status ?? false,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                }).Where(x => x.DeletedDate == null).ToList();
                return MunicipalityType;
            }
        }
        public MunicipalityTypeSetupViewModel GetMunicipalityType(int MunicipalityTypeId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                MunicipalityTypeSetupViewModel model = new MunicipalityTypeSetupViewModel();
                var data = ent.MunicipalityType_Setup.Where(x => x.MunicipalityType_ID == MunicipalityTypeId).Select(x => new MunicipalityTypeSetupViewModel()
                {
                    MunicipalityType_ID = x.MunicipalityType_ID,
                    MunicipalityType_Name_English = x.MunicipalityType_Name_English,
                    MunicipalityType_Name_Nepali = x.MunicipalityType_Name_Nepali,
                    Status = x.Status ?? false,
                }).SingleOrDefault();
                return data;
            }
        }
        public bool UpdateMunicipalityType(MunicipalityTypeSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.MunicipalityType_Setup.Where(x => x.MunicipalityType_ID == model.MunicipalityType_ID).SingleOrDefault();
                data.MunicipalityType_ID = model.MunicipalityType_ID;
                data.MunicipalityType_Name_English = model.MunicipalityType_Name_English;
                data.MunicipalityType_Name_Nepali = model.MunicipalityType_Name_Nepali;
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
        public bool DeleteMunicipalityType(int MunicipalityTypeId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                DepartmentSetupViewModel model = new DepartmentSetupViewModel();
                var data = ent.MunicipalityType_Setup.Where(x => x.MunicipalityType_ID == MunicipalityTypeId).SingleOrDefault();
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