using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Providers.UnitIkaiProviders
{
    public class UnitIkaiSetupProvider
    {
        public bool InsertUnitIkaiSetup(UnitIkaiSetupModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var UnitIkai_SetupEntity = new Unit_Ikai_Setup()
                {
                    Unit_Ikai_Name_Nepali = model.Unit_Ikai_Name_Nepali,
                    Unit_Ikai_Name_English = model.Unit_Ikai_Name_English,
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                };
                ent.Unit_Ikai_Setup.Add(UnitIkai_SetupEntity);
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

        public List<UnitIkaiSetupModel> UnitIkaiSetupList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<UnitIkaiSetupModel> UnitIkaiSetup = ent.Unit_Ikai_Setup.Select(x => new UnitIkaiSetupModel()
                {
                    Unit_Ikai_Id = x.Unit_Ikai_Id,
                    Unit_Ikai_Name_English = x.Unit_Ikai_Name_English,
                    Unit_Ikai_Name_Nepali = x.Unit_Ikai_Name_Nepali,
                    Status = x.Status,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                }).Where(x => x.DeletedDate == null).ToList();
                return UnitIkaiSetup;
            }
        }

        public UnitIkaiSetupModel GetUnitIkaiSetup(int UnitIkaiId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                UnitIkaiSetupModel model = new UnitIkaiSetupModel();
                var data = ent.Unit_Ikai_Setup.Where(x => x.Unit_Ikai_Id == UnitIkaiId).Select(x => new UnitIkaiSetupModel()
                {
                    Unit_Ikai_Id = x.Unit_Ikai_Id,
                    Unit_Ikai_Name_English = x.Unit_Ikai_Name_English,
                    Unit_Ikai_Name_Nepali = x.Unit_Ikai_Name_Nepali,
                    Status = x.Status,
                }).SingleOrDefault();
                return data;
            }
        }

        public bool UpdateUnitIkaiSetup(UnitIkaiSetupModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Unit_Ikai_Setup.Where(x => x.Unit_Ikai_Id == model.Unit_Ikai_Id).SingleOrDefault();
                data.Unit_Ikai_Id = model.Unit_Ikai_Id;
                data.Unit_Ikai_Name_English = model.Unit_Ikai_Name_English;
                data.Unit_Ikai_Name_Nepali = model.Unit_Ikai_Name_Nepali;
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

        public bool DeleteUnitIkaiSetup(int UnitIkaiId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                UnitIkaiSetupModel model = new UnitIkaiSetupModel();
                var data = ent.Unit_Ikai_Setup.Where(x => x.Unit_Ikai_Id == UnitIkaiId).SingleOrDefault();
                data.Status = model.Status;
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