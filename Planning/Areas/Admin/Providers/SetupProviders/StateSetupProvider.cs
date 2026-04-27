using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class StateSetupProvider
    {
        public bool InsertStateSetup(StateSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var State_SetupEntity = new State_Setup()
                {
                    State_Name_English = model.State_Name_English,
                    State_Name_Nepali = model.State_Name_Nepali,
                    State_code = model.State_code,
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                };
                ent.State_Setup.Add(State_SetupEntity);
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
        public List<StateSetupViewModel> StateList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<StateSetupViewModel> State = ent.State_Setup.Select(x => new StateSetupViewModel()
                {
                    State_ID = x.State_ID,
                    State_Name_English = x.State_Name_English,
                    State_Name_Nepali = x.State_Name_Nepali,
                    State_code = x.State_code,
                    Status = x.Status ?? false,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                }).Where(x => x.DeletedDate == null).ToList();
                return State;
            }
        }
        public StateSetupViewModel GetState(int StateId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                StateSetupViewModel model = new StateSetupViewModel();
                var data = ent.State_Setup.Where(x => x.State_ID == StateId).Select(x => new StateSetupViewModel()
                {
                    State_ID = x.State_ID,
                    State_Name_English = x.State_Name_English,
                    State_Name_Nepali = x.State_Name_Nepali,
                    State_code = x.State_code,
                    Status = x.Status ?? false,
                }).SingleOrDefault();
                return data;
            }
        }
        public bool UpdateState(StateSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.State_Setup.Where(x => x.State_ID == model.State_ID).SingleOrDefault();
                data.State_ID = model.State_ID;
                data.State_Name_English = model.State_Name_English;
                data.State_Name_Nepali = model.State_Name_Nepali;
                data.State_code = model.State_code;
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
        public bool DeleteState(int StateId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                StateSetupViewModel model = new StateSetupViewModel();
                var data = ent.State_Setup.Where(x => x.State_ID == StateId).SingleOrDefault();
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