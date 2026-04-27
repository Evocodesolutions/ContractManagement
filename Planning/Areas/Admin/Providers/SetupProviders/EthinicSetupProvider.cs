using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class EthinicSetupProvider
    {
        public bool InsertEthinicSetup(EthinicSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var EthinicSetupEntity = new Ethnic_Setup()
                {
                    Etnic_code = model.Etnic_code,
                    Ethnic_Name_English = model.Ethnic_Name_English,
                    Ethnic_Name_Nepali = model.Ethnic_Name_Nepali,
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    DeletedBy = model.DeletedBy,
                    UpdatedBy = model.UpdatedBy,
                    UpdatedDate = model.DeletedDate,
                    CreatedDate = DateTime.Now,
                };
                ent.Ethnic_Setup.Add(EthinicSetupEntity);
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

        public List<EthinicSetupViewModel> EthinicList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<EthinicSetupViewModel> Ethnic = ent.Ethnic_Setup.Select(x => new EthinicSetupViewModel()
                {
                    Ethnic_ID = x.Ethnic_ID,
                    Ethnic_Name_English = x.Ethnic_Name_English,
                    Ethnic_Name_Nepali = x.Ethnic_Name_Nepali,
                    Etnic_code = x.Etnic_code,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                    UpdatedBy = x.UpdatedBy,
                    UpdatedDate = x.UpdatedDate,
                    Status = x.Status ?? false,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                }).Where(x => x.DeletedDate == null).ToList();
                return Ethnic;
            }
        }

        public EthinicSetupViewModel GetEthinicById(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                EthinicSetupViewModel model = new EthinicSetupViewModel();
                var data = ent.Ethnic_Setup.Where(x => x.Ethnic_ID == id).Select(x => new EthinicSetupViewModel()
                {
                    Ethnic_ID = x.Ethnic_ID,
                    Ethnic_Name_English = x.Ethnic_Name_English,
                    Ethnic_Name_Nepali = x.Ethnic_Name_Nepali,
                    Etnic_code = x.Etnic_code,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                    UpdatedBy = x.UpdatedBy,
                    UpdatedDate = x.UpdatedDate,
                    Status = x.Status ?? false,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                }).SingleOrDefault();
                return data;
            }
        }

        public bool UpdateEthinic(EthinicSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Ethnic_Setup.Where(x => x.Ethnic_ID == model.Ethnic_ID).SingleOrDefault();
                data.Ethnic_ID = model.Ethnic_ID;
                data.Ethnic_Name_English = model.Ethnic_Name_English;
                data.Ethnic_Name_Nepali = model.Ethnic_Name_Nepali;
                data.Etnic_code = model.Etnic_code;
                data.UpdatedDate = DateTime.Now;
                data.Status = model.Status;
                data.UpdatedBy = model.UpdatedBy;
                int i = ent.SaveChanges();
                if (i > 0)
                    return true;
                else
                    return false;
            }
        }

        public bool DeleteEthnic(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                EthinicSetupViewModel model = new EthinicSetupViewModel();
                var data = ent.Ethnic_Setup.Where(x => x.Ethnic_ID == id).SingleOrDefault();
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