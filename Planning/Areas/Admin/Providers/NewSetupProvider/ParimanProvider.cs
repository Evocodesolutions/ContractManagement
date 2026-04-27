using Planning.Areas.Admin.Models.NewSetupViewModel;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Providers.NewSetupProvider
{
    public class ParimanProvider
    {
        public List<ParimanViewModel> GetParimanList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<ParimanViewModel> Obj_company = ent.Primen.Where(x => x.IsActive == true).Select(x => new ParimanViewModel()
                {
                    PrimanId = x.PrimanId,
                    IsActive = x.IsActive,
                    PrimanName = x.PrimanName,
                }).ToList();
                return Obj_company;
            }
        }
        public ParimanViewModel GetParimanById(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                ParimanViewModel data = ent.Primen.Where(x => x.PrimanId == id).Select(x => new ParimanViewModel()
                {
                   PrimanId = x.PrimanId,
                   IsActive= x.IsActive,    
                   PrimanName= x.PrimanName,
                }).FirstOrDefault();
                return data;
            }
        }
        public bool InsertUpdate(ParimanViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var i = 0;
                if (model.PrimanId > 0)
                {
                    var data = ent.Primen.Where(x => x.PrimanId == model.PrimanId).FirstOrDefault();
                    if (data != null)
                    {
                       data.PrimanName = model.PrimanName;
                       data.IsActive= true;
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
                    var data = new Priman()
                    {
                        PrimanName = model.PrimanName,
                        IsActive = true,
                    };
                    ent.Primen.Add(data);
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

                var data = ent.Primen.Where(x => x.PrimanId == id).SingleOrDefault();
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
    }
}