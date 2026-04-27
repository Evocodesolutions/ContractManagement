using Planning.Areas.Admin.Models.NewSetupViewModel;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Providers.NewSetupProvider
{
    public class KaryanawanProvider
    {
        public List<KaryanawanViewModel> GetKaryanawanList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<KaryanawanViewModel> Obj_company = ent.Karyanawans.Where(x => x.IsActive == true).Select(x => new KaryanawanViewModel()
                {
                  KaryanawanId = x.KaryanawanId,
                  IsActive = x.IsActive,
                  Name = x.Name
                  
                }).ToList();
                return Obj_company;
            }
        }
        public KaryanawanViewModel GetKaryanawanById(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                KaryanawanViewModel Obj_company = ent.Karyanawans.Where(x => x.KaryanawanId == id).Select(x => new KaryanawanViewModel()
                {
                    Name = x.Name,
                    IsActive = x.IsActive,
                    KaryanawanId = x.KaryanawanId,                
                }).FirstOrDefault();
                return Obj_company;
            }
        }
        public bool InsertUpdate(KaryanawanViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var i = 0;
                if (model.KaryanawanId > 0)
                {
                    var data = ent.Karyanawans.Where(x => x.KaryanawanId == model.KaryanawanId).FirstOrDefault();
                    if (data != null)
                    {
                        data.KaryanawanId = model.KaryanawanId;
                        data.Name = model.Name;                      
                        data.IsActive = true;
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
                    var data = new Karyanawan()
                    {
                        Name = model.Name,
                        IsActive = true,
                    };
                    ent.Karyanawans.Add(data);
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

                var data = ent.Karyanawans.Where(x => x.KaryanawanId == id).SingleOrDefault();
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