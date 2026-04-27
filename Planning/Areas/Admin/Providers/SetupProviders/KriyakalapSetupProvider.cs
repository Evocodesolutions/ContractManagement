using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;
namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class KriyakalapSetupProvider
    {
        public bool InsertKriyakalapSetup(KriyakalapSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var Kriyakalap = new Kriyakalap_Setup()
                {
                    Karyakram_Id = model.Karyakram_Id,
                    Project_Id = model.Project_Id,
                    WorkArea_Id = model.WorkArea_Id,
                    Kriyakalap_Name_English = model.Kriyakalap_Name_English,
                    Kriyakalap_Name_Nepali = model.Kriyakalap_Name_Nepali,
                    Description = model.Description,
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                };
                ent.Kriyakalap_Setup.Add(Kriyakalap);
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

        public List<KriyakalapSetupViewModel> KriyakalapList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<KriyakalapSetupViewModel> kriyakalap = ent.Kriyakalap_Setup.Select(x => new KriyakalapSetupViewModel()
                {
                    Kriyakalap_Id = x.Kriyakalap_Id,
                    Karyakram_Id = x.Karyakram_Id,
                    KaryakramName = x.Karyakram_Setup.Karyakram_Name_Nepali,
                    Project_Id = x.Project_Id,
                    WorkArea_Id = x.WorkArea_Id,
                    Kriyakalap_Name_English = x.Kriyakalap_Name_English,
                    Kriyakalap_Name_Nepali = x.Kriyakalap_Name_Nepali,
                    Description = x.Description,
                    ProjectName = x.Project_Setup.Project_Name_Nepali,
                    Status = x.Status,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                }).Where(x => x.DeletedDate == null).ToList();
                return kriyakalap;
            }
        }

        public KriyakalapSetupViewModel GetKriyakalap(int Id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                KriyakalapSetupViewModel model = new KriyakalapSetupViewModel();
                var data = ent.Kriyakalap_Setup.Where(x => x.Kriyakalap_Id == Id).Select(x => new KriyakalapSetupViewModel()
                {
                    Kriyakalap_Id = x.Kriyakalap_Id,
                    Karyakram_Id = x.Karyakram_Id,
                    Project_Id = x.Project_Id,
                    WorkArea_Id = x.WorkArea_Id,
                    Kriyakalap_Name_English = x.Kriyakalap_Name_English,
                    Kriyakalap_Name_Nepali = x.Kriyakalap_Name_Nepali,
                    Description = x.Description,
                    Status = x.Status,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                }).SingleOrDefault();
                return data;
            }
        }

        public bool UpdateKriyakalap(KriyakalapSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Kriyakalap_Setup.Where(x => x.Kriyakalap_Id == model.Kriyakalap_Id).SingleOrDefault();
                data.Kriyakalap_Id = model.Kriyakalap_Id;
                data.Karyakram_Id = model.Karyakram_Id;
                data.Project_Id = model.Project_Id;
                data.WorkArea_Id = model.WorkArea_Id;
                data.Kriyakalap_Name_English = model.Kriyakalap_Name_English;
                data.Kriyakalap_Name_Nepali = model.Kriyakalap_Name_Nepali;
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

        public bool DeleteKriyakalap(int Id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                KriyakalapSetupViewModel model = new KriyakalapSetupViewModel();
                var data = ent.Kriyakalap_Setup.Where(x => x.Kriyakalap_Id == Id).SingleOrDefault();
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