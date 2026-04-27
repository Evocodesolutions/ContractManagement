using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;


namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class OrganizationTypeSetupProvider
    {
        public bool InsertOrganization(OrganizationTypeSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var Organiation_Type_SetupEntity = new Organiation_Type_Setup()
                {
                    Organiation_Type_Name_Nepali = model.Organiation_Type_Name_Nepali,
                    Organiation_Type_Name_English = model.Organiation_Type_Name_English,
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                };
                ent.Organiation_Type_Setup.Add(Organiation_Type_SetupEntity);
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
        public List<OrganizationTypeSetupViewModel> OrganiationTypeList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<OrganizationTypeSetupViewModel> OrganizationType = ent.Organiation_Type_Setup.Select(x => new OrganizationTypeSetupViewModel()
                {
                    Organiation_Type_Id = x.Organiation_Type_Id,
                    Organiation_Type_Name_English = x.Organiation_Type_Name_English,
                    Organiation_Type_Name_Nepali = x.Organiation_Type_Name_Nepali,
                    Status = x.Status ?? false,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                }).Where(x => x.DeletedDate == null).ToList();
                return OrganizationType;
            }
        }
        public OrganizationTypeSetupViewModel GetOrganizationType(int OrganizationTypeId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                OrganizationTypeSetupViewModel model = new OrganizationTypeSetupViewModel();
                var data = ent.Organiation_Type_Setup.Where(x => x.Organiation_Type_Id == OrganizationTypeId).Select(x => new OrganizationTypeSetupViewModel()
                {
                    Organiation_Type_Id = x.Organiation_Type_Id,
                    Organiation_Type_Name_English = x.Organiation_Type_Name_English,
                    Organiation_Type_Name_Nepali = x.Organiation_Type_Name_Nepali,
                    Status = x.Status ?? false,
                }).SingleOrDefault();
                return data;
            }
        }
        public bool UpdateOrganizationType(OrganizationTypeSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Organiation_Type_Setup.Where(x => x.Organiation_Type_Id == model.Organiation_Type_Id).SingleOrDefault();
                data.Organiation_Type_Id = model.Organiation_Type_Id;
                data.Organiation_Type_Name_English = model.Organiation_Type_Name_English;
                data.Organiation_Type_Name_Nepali = model.Organiation_Type_Name_Nepali;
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
        public bool DeleteOrganizationType(int OrganizationTypeId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                OrganizationTypeSetupViewModel model = new OrganizationTypeSetupViewModel();
                var data = ent.Organiation_Type_Setup.Where(x => x.Organiation_Type_Id == OrganizationTypeId).SingleOrDefault();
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