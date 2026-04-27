using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;


namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class CompanyProvider
    {
        public bool Insert(CompanyViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var Obj_company = new CompanyDetail()
                {
                    Company_Name = model.Company_Name
                    // updatedate=DateTime.Now,
                    //updatedby=model.updatedby,


                };
                ent.CompanyDetails.Add(Obj_company);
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




        public List<CompanyViewModel> GetList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<CompanyViewModel> Obj_company = ent.CompanyDetails.Select(x => new CompanyViewModel()
                {
                   Company_Name=x.Company_Name,
                   Company_Id=x.Company_Id
                }).ToList();
                return Obj_company;
            }
        }

        public CompanyViewModel GetCompany(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                CompanyViewModel model = new CompanyViewModel();
                var data = ent.CompanyDetails.Where(x => x.Company_Id == id).Select(x => new CompanyViewModel()
                {
                    Company_Id=x.Company_Id,
                    Company_Name=x.Company_Name
                }).SingleOrDefault();
                return data;
            }
        }

        public bool Update(CompanyViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.CompanyDetails.Where(x => x.Company_Id == model.Company_Id).SingleOrDefault();
                data.Company_Name = model.Company_Name;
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
                CompanyViewModel model = new CompanyViewModel();
                var data = ent.CompanyDetails.Where(x => x.Company_Id == id).SingleOrDefault();
                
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