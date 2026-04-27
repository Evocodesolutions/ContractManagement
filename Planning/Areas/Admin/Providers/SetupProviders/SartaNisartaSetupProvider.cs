using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class SartaNisartaSetupProvider
    {
        public bool InsertSartaNisarta(SartaNisartaSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var Demand_NoDemandEntity = new Demand_NoDemand()
                {
                    Name_English = model.Name_English,
                    Name_Nepali = model.Name_Nepali,
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                };
                ent.Demand_NoDemand.Add(Demand_NoDemandEntity);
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

        public List<SartaNisartaSetupViewModel> SartaNisartaList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<SartaNisartaSetupViewModel> SartaNisarta = ent.Demand_NoDemand.Select(x => new SartaNisartaSetupViewModel()
                {
                    Demand_NoDemand_Id = x.Demand_NoDemand_Id,
                    Name_English = x.Name_English,
                    Name_Nepali = x.Name_Nepali,
                    Status = x.Status ?? false,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                }).Where(x => x.DeletedDate == null).ToList();
                return SartaNisarta;
            }
        }
        public SartaNisartaSetupViewModel GetSartaNisarta(int SartaNisartaId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                SartaNisartaSetupViewModel model = new SartaNisartaSetupViewModel();
                var data = ent.Demand_NoDemand.Where(x => x.Demand_NoDemand_Id == SartaNisartaId).Select(x => new SartaNisartaSetupViewModel()
                {
                    Demand_NoDemand_Id = x.Demand_NoDemand_Id,
                    Name_English = x.Name_English,
                    Name_Nepali = x.Name_Nepali,
                    Status = x.Status ?? false,
                }).SingleOrDefault();
                return data;
            }
        }
        public bool UpdateSartaNisarta(SartaNisartaSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Demand_NoDemand.Where(x => x.Demand_NoDemand_Id == model.Demand_NoDemand_Id).SingleOrDefault();
                data.Demand_NoDemand_Id = model.Demand_NoDemand_Id;
                data.Name_English = model.Name_English;
                data.Name_Nepali = model.Name_Nepali;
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
        public bool DeleteSartaNisarta(int SartaNisartaId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                SartaNisartaSetupViewModel model = new SartaNisartaSetupViewModel();
                var data = ent.Demand_NoDemand.Where(x => x.Demand_NoDemand_Id == SartaNisartaId).SingleOrDefault();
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