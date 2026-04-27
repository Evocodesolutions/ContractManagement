using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;



namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class KaryakramSetupProvider
    {
        public bool InsertKaryakramSetup(KaryakramSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var KaryakramEntity = new Karyakram_Setup()
                {
                    Karyakram_Name_English = model.Karyakram_Name_English,
                    Karyakram_Name_Nepali = model.Karyakram_Name_Nepali,
                    Project_Id = model.Project_Id,
                    Planning_Id = model.Planning_Id,
                    Description = model.Description,
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                };
                ent.Karyakram_Setup.Add(KaryakramEntity);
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

        public List<KaryakramSetupViewModel> KaryakramList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<KaryakramSetupViewModel> karyakram = ent.Karyakram_Setup.Select(x => new KaryakramSetupViewModel()
                {
                    Karyakram_Id = x.Karyakram_Id,
                    Karyakram_Name_English = x.Karyakram_Name_English,
                    Karyakram_Name_Nepali = x.Karyakram_Name_Nepali,
                    Project_Id = x.Project_Id,
                    ProjectName = x.Project_Setup.Project_Name_Nepali,
                    Planning_Id = x.Planning_Id,
                    Description = x.Description,
                    Status = x.Status,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                }).Where(x => x.DeletedDate == null).ToList();
                return karyakram;
            }
        }

        public KaryakramSetupViewModel GetKaryakram(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                KaryakramSetupViewModel model = new KaryakramSetupViewModel();
                var data = ent.Karyakram_Setup.Where(x => x.Karyakram_Id == id).Select(x => new KaryakramSetupViewModel()
                {
                    Karyakram_Id = x.Karyakram_Id,
                    Karyakram_Name_English = x.Karyakram_Name_English,
                    Karyakram_Name_Nepali = x.Karyakram_Name_Nepali,
                    Project_Id = x.Project_Id,
                    Planning_Id = x.Planning_Id,
                    Description = x.Description,
                    Status = x.Status,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                }).SingleOrDefault();
                return data;
            }
        }

        public bool UpdateKaryakram(KaryakramSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Karyakram_Setup.Where(x => x.Karyakram_Id == model.Karyakram_Id).SingleOrDefault();
                data.Karyakram_Id = model.Karyakram_Id;
                data.Karyakram_Name_English = model.Karyakram_Name_English;
                data.Karyakram_Name_Nepali = model.Karyakram_Name_Nepali;
                data.Project_Id = model.Project_Id;
                data.Planning_Id = model.Planning_Id;
                data.Description = model.Description;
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

        public bool DeleteKaryakram(int Id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                KaryakramSetupViewModel model = new KaryakramSetupViewModel();
                var data = ent.Karyakram_Setup.Where(x => x.Karyakram_Id == Id).SingleOrDefault();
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