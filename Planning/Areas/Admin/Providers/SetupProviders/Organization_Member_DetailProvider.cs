using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class Organization_Member_DetailProvider
    {
        public bool InsertOrganization_Member_Detail(Organization_Member_DetailViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                int? max = ent.Organization_Detail_SetUp.Max(x => (int?)x.Organization_Detail_Id);
                var OmdEntity = new Organization_Member_Detail()
                {
                    Organization_Detail_Id = max,
                    Organization_Member_Name_English = model.Organization_Member_Name_English,
                    Organization_Member_Name_Nepali = model.Organization_Member_Name_Nepali,
                    GrandFather_Name = model.GrandFather_Name,
                    Citizenship_No = model.GrandFather_Name,
                    Father_Husband_Name = model.GrandFather_Name,
                    Gender = model.Gender,
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    DeletedBy = model.DeletedBy,
                    UpdatedBy = model.UpdatedBy,
                    UpdatedDate = model.UpdatedDate,
                    CreatedDate = DateTime.Now,
                };
                ent.Organization_Member_Detail.Add(OmdEntity);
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

        public List<Organization_Member_DetailViewModel> OmdList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<Organization_Member_DetailViewModel> Omd = ent.Organization_Member_Detail.Select(x => new Organization_Member_DetailViewModel()
                {
                    Organization_Member_Detail_Id = x.Organization_Member_Detail_Id,
                    Organization_Detail_Id = x.Organization_Detail_Id,
                    Organization_Member_Name_English = x.Organization_Member_Name_English,
                    Organization_Member_Name_Nepali = x.Organization_Member_Name_Nepali,
                    GrandFather_Name = x.GrandFather_Name,
                    Citizenship_No = x.GrandFather_Name,
                    Father_Husband_Name = x.GrandFather_Name,
                    Gender = x.Gender,
                    Status = x.Status ?? false,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                    UpdatedBy = x.UpdatedBy,
                    UpdatedDate = x.UpdatedDate,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                }).Where(x => x.Status == true && x.DeletedDate == null).ToList();
                return Omd;
            }
        }

        public Organization_Member_DetailViewModel GetOdMemberId(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                Organization_Member_DetailViewModel model = new Organization_Member_DetailViewModel();
                var data = ent.Organization_Member_Detail.Where(x => x.Organization_Member_Detail_Id == id).Select(x => new Organization_Member_DetailViewModel()
                {
                    Organization_Member_Detail_Id = x.Organization_Member_Detail_Id,
                    Organization_Detail_Id = x.Organization_Detail_Id,
                    Organization_Member_Name_English = x.Organization_Member_Name_English,
                    Organization_Member_Name_Nepali = x.Organization_Member_Name_Nepali,
                    GrandFather_Name = x.GrandFather_Name,
                    Citizenship_No = x.GrandFather_Name,
                    Father_Husband_Name = x.GrandFather_Name,
                    Gender = x.Gender,
                    Status = x.Status ?? false,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                    UpdatedBy = x.UpdatedBy,
                    UpdatedDate = x.UpdatedDate,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                }).SingleOrDefault();
                return data;
            }
        }

        public bool UpdateSource(SourceSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Source_Setup.Where(x => x.Source_Id == model.Source_Id).SingleOrDefault();
                data.Source_Id = model.Source_Id;
                data.Source_Name_English = model.Source_Name_English;
                data.Source_Name_Nepali = model.Source_Name_Nepali;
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

        public bool DeleteSource(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                SourceSetupViewModel model = new SourceSetupViewModel();
                var data = ent.Source_Setup.Where(x => x.Source_Id == id).SingleOrDefault();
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