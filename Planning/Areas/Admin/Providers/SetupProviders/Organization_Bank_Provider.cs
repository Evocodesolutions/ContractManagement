using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class Organization_Bank_Provider
    {
        public List<Orgination_Bank_DetailsViewModel> GetOrginationBankDetailsList()
        {
            using (var con = new PLANNINGEntities())
            {
                var list = con.Orgination_Bank_Details.Where(x => x.IsDeleted == null)
                    .Select(x => new Orgination_Bank_DetailsViewModel()
                    {
                        Orgination_Bank_Id = x.Orgination_Bank_Id,
                        Orgination_Bank_Name = x.Orgination_Bank_Name,
                    }).ToList();
                return list;
            }
        }

        public Orgination_Bank_DetailsViewModel GetOrginationBankDetails(int? id)
        {
            using (var con = new PLANNINGEntities())
            {
                var records = con.Orgination_Bank_Details.Where(x => x.Orgination_Bank_Id == id)
                    .Select(x => new Orgination_Bank_DetailsViewModel()
                    {
                        Orgination_Bank_Id = x.Orgination_Bank_Id,
                        Orgination_Bank_Name = x.Orgination_Bank_Name,
                    }).FirstOrDefault();
                return records;
            }
        }

        public bool InsertOrginationBAnkDetails(Orgination_Bank_DetailsViewModel model)
        {
            using (var con = new PLANNINGEntities())
            {
                Orgination_Bank_Details obd = new Orgination_Bank_Details()
                {
                    Orgination_Bank_Name = model.Orgination_Bank_Name,
                    CreatedDate = DateTime.Now,
                };
                con.Orgination_Bank_Details.Add(obd);
                int i = con.SaveChanges();
                if (i > 0)
                    return true;
            }
            return false;
        }

        public bool UpdateOrginationBAnkDetails(Orgination_Bank_DetailsViewModel model)
        {
            using (var con = new PLANNINGEntities())
            {
                var records = con.Orgination_Bank_Details.Where(x => x.Orgination_Bank_Id == model.Orgination_Bank_Id).FirstOrDefault();
                if (records != null)
                {
                    records.Orgination_Bank_Name = model.Orgination_Bank_Name;
                    records.UpdatedDate = DateTime.Now;
                    int i = con.SaveChanges();
                    if (i > 0)
                        return true;
                }
            }
            return false;
        }


        public bool SoftDeleteOrginationBankDetailsById(int id)
        {
            using (var con = new PLANNINGEntities())
            {
                var records = con.Orgination_Bank_Details.Where(x => x.Orgination_Bank_Id == id).FirstOrDefault();
                if (records != null)
                {
                    records.IsDeleted = true;
                    records.DeletedDate = DateTime.Now;
                    con.Entry(records).State = System.Data.Entity.EntityState.Modified;
                    int i = con.SaveChanges();
                    if (i > 0)
                        return true;
                }
            }
            return false;
        }


    }
}