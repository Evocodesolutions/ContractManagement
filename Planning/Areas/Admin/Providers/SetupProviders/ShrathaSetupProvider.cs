using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class ShrathaSetupProvider
    {
        public bool InsertShratha(ShrathaViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var shratha = new Shratha_Setup()
                {
                    ShrathaName = model.ShrathaName,
                    ShrathaDetails = model.ShrathaDetails,
                   
                    Status = true,
                   
                    CreatedDate = DateTime.Now,
                    DeletedDate = model.DeletedDate,
                    CreatedBy = model.CreatedBy,
                    DeletedBy = model.DeletedBy,
                    // updatedate=DateTime.Now,
                    //updatedby=model.updatedby,


                };
                ent.Shratha_Setup.Add(shratha);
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




        public List<ShrathaViewModel> ShrathaList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<ShrathaViewModel> shrathalist = ent.Shratha_Setup.Select(x => new ShrathaViewModel()
                {
                    Shartha_Id=x.Shartha_Id,
                    ShrathaName = x.ShrathaName,
                    ShrathaDetails = x.ShrathaDetails,
                    Status = x.Status,
                    CreatedDate = DateTime.Now,
                    DeletedDate = x.DeletedDate,
                    CreatedBy = x.CreatedBy,
                    DeletedBy = x.DeletedBy,
                }).Where(x => x.Status == true).ToList();
                return shrathalist;
            }
        }

        public ShrathaViewModel GetShratha(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                ShrathaViewModel model = new ShrathaViewModel();
                var data = ent.Shratha_Setup.Where(x => x.Shartha_Id == id).Select(x => new ShrathaViewModel()
                {
                    Shartha_Id = x.Shartha_Id,
                    ShrathaName = x.ShrathaName,
                    ShrathaDetails = x.ShrathaDetails,
                    Status = true,
                    CreatedDate = DateTime.Now,
                    DeletedDate = x.DeletedDate,
                    CreatedBy = x.CreatedBy,
                    DeletedBy = x.DeletedBy,
                }).FirstOrDefault();
                return data;
            }
        }

        public bool UpdateShratha(ShrathaViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Shratha_Setup.Where(x => x.Shartha_Id == model.Shartha_Id).SingleOrDefault();
                data.ShrathaName = model.ShrathaName;
                data.ShrathaDetails = model.ShrathaDetails;
             
                data.Status = true;
             
                data.UpdatedDate = DateTime.Now;
                data.Updatedby = model.Updatedby;
                int i = ent.SaveChanges();
                if (i > 0)
                    return true;
                else
                    return false;
            }
        }

        public bool Delete(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                ShrathaViewModel model = new ShrathaViewModel();
                var data = ent.Shratha_Setup.Where(x => x.Shartha_Id == id).FirstOrDefault();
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