using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class ExecuterSetupProvider
    {
        public bool InsertExecuterSetup(ExecuterSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var Executer_SetupEntity = new Executer_Setup()
                {
                    Executer_Name_English = model.Executer_Name_English,
                    Executer_Name_Nepali = model.Executer_Name_Nepali,
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                };
                ent.Executer_Setup.Add(Executer_SetupEntity);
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
        public List<ExecuterSetupViewModel> ExecuterList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<ExecuterSetupViewModel> Executer = ent.Executer_Setup.Select(x => new ExecuterSetupViewModel()
                {
                    Executer_ID = x.Executer_ID,
                    Executer_Name_English = x.Executer_Name_English,
                    Executer_Name_Nepali = x.Executer_Name_Nepali,
                    Status = x.Status ?? false,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                }).Where(x => x.DeletedDate == null).ToList();
                return Executer;
            }
        }
        public ExecuterSetupViewModel GetExecuter(int ExecuterId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                StateSetupViewModel model = new StateSetupViewModel();
                var data = ent.Executer_Setup.Where(x => x.Executer_ID == ExecuterId).Select(x => new ExecuterSetupViewModel()
                {
                    Executer_ID = x.Executer_ID,
                    Executer_Name_English = x.Executer_Name_English,
                    Executer_Name_Nepali = x.Executer_Name_Nepali,
                    Status = x.Status ?? false,
                }).SingleOrDefault();
                return data;
            }
        }
        public bool UpdateExecuter(ExecuterSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Executer_Setup.Where(x => x.Executer_ID == model.Executer_ID).SingleOrDefault();
                data.Executer_ID = model.Executer_ID;
                data.Executer_Name_English = model.Executer_Name_English;
                data.Executer_Name_Nepali = model.Executer_Name_Nepali;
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
        public bool DeleteExecuter(int ExecuterId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                ExecuterSetupViewModel model = new ExecuterSetupViewModel();
                var data = ent.Executer_Setup.Where(x => x.Executer_ID == ExecuterId).SingleOrDefault();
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