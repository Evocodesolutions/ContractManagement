using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class Karkati_setup_Provider
    {
        public bool InsertKarkat( KarkatiViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var karkati_tax = new Karkati()
                {
                    tax_name = model.tax_name,
                    tax_percentage=model.tax_percentage,
                    tax_Amount=model.tax_Amount,
                    tax_ableAmount = model.tax_ableAmount,
                    status=true,
                    isActive=true,
                    createdDate=DateTime.Now,
                    deleteddate=model.deleteddate,
                    createdby=model.createdby,
                    deletedby=model.deletedby,
                   // updatedate=DateTime.Now,
                    //updatedby=model.updatedby,
                    

                };
                ent.Karkatis.Add(karkati_tax);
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




        public List<KarkatiViewModel> KarkatiList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<KarkatiViewModel> Karkatlist = ent.Karkatis.Select(x => new KarkatiViewModel()
                {
                    Karkati_tax_Id=x.Karkati_tax_Id,
                    tax_name = x.tax_name,
                    tax_percentage = x.tax_percentage,
                    tax_Amount = x.tax_Amount,
                    tax_ableAmount = x.tax_ableAmount,
                    status = x.status,
                    isActive = x.isActive,
                    createdDate = DateTime.Now,
                    deleteddate = x.deleteddate,
                    createdby = x.createdby,
                    deletedby = x.deletedby,
                    updatedate = DateTime.Now,
                    updatedby = x.updatedby,
                }).Where(x => x.status == true).ToList();
                return Karkatlist;
            }
        }

        public KarkatiViewModel GetKarkati(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                KarkatiViewModel model = new KarkatiViewModel();
                var data = ent.Karkatis.Where(x => x.Karkati_tax_Id == id).Select(x => new KarkatiViewModel()
                {
                    Karkati_tax_Id=x.Karkati_tax_Id,
                    tax_name = x.tax_name,
                    tax_percentage = x.tax_percentage,
                    tax_Amount = x.tax_Amount,
                    tax_ableAmount = x.tax_ableAmount,
                    status = x.status,
                    isActive = x.isActive,
                    createdDate = DateTime.Now,
                    deleteddate = x.deleteddate,
                    createdby = x.createdby,
                    deletedby = x.deletedby,
                    updatedate = DateTime.Now,
                    updatedby = x.updatedby,
                }).SingleOrDefault();
                return data;
            }
        }

        public bool UpdateKarkati(KarkatiViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Karkatis.Where(x => x.Karkati_tax_Id == model.Karkati_tax_Id).SingleOrDefault();
                data.tax_name = model.tax_name;
                data.tax_percentage = model.tax_percentage;
                data.tax_Amount = model.tax_Amount;
                data.tax_ableAmount = model.tax_ableAmount;
                data.status = true;
                data.isActive = true;
                //data.createdDate = DateTime.Now,
                //   deleteddate = model.deleteddate,
                //  createdby = model.createdby,
                // deletedby = model.deletedby,
                data.updatedate = DateTime.Now;
                data.updatedby = model.updatedby;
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
                KarkatiViewModel model = new KarkatiViewModel();
                var data = ent.Karkatis.Where(x => x.Karkati_tax_Id == id).SingleOrDefault();
                data.status = false;
                data.deletedby = model.deletedby;
                data.deleteddate = DateTime.Now;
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