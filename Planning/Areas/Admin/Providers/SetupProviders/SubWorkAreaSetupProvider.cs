using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class SubWorkAreaSetupProvider
    {
        public bool InsertSubWorkArea(SubWorkAreaSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var Sub_Work_Area_SetupEntity = new Sub_Work_Area_Setup()
                {
                    Work_Area_Id = model.Work_Area_Id,
                    Sub_Work_Area_Name_Nepali = model.Sub_Work_Area_Name_Nepali,
                    Sub_Work_Area_Name_English = model.Sub_Work_Area_Name_English,
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                };
                ent.Sub_Work_Area_Setup.Add(Sub_Work_Area_SetupEntity);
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
        public List<SubWorkAreaSetupViewModel> SubWorkAreaList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<SubWorkAreaSetupViewModel> SubWorkArea = ent.Sub_Work_Area_Setup.Select(x => new SubWorkAreaSetupViewModel()
                {
                    Sub_Work_Area_SetupId = x.Sub_Work_Area_SetupId,
                    Work_Area_Id = x.Work_Area_Id,
                    WorkArea = x.Work_Area_setup.Work_Area_Name_Nepali,
                    Sub_Work_Area_Name_Nepali = x.Sub_Work_Area_Name_Nepali,
                    Sub_Work_Area_Name_English = x.Sub_Work_Area_Name_English,
                    Status = x.Status ?? false,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                }).Where(x => x.DeletedDate == null).ToList();
                return SubWorkArea;
            }
        }

        public SubWorkAreaSetupViewModel GetSubWorkArea(int SubWorkAreaId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                SubWorkAreaSetupViewModel model = new SubWorkAreaSetupViewModel();
                var data = ent.Sub_Work_Area_Setup.Where(x => x.Sub_Work_Area_SetupId == SubWorkAreaId).Select(x => new SubWorkAreaSetupViewModel()
                {
                    Sub_Work_Area_SetupId = x.Sub_Work_Area_SetupId,
                    Work_Area_Id = x.Work_Area_Id,
                    Sub_Work_Area_Name_Nepali = x.Sub_Work_Area_Name_Nepali,
                    Sub_Work_Area_Name_English = x.Sub_Work_Area_Name_English,
                    Status = x.Status ?? false,
                }).SingleOrDefault();
                return data;
            }
        }

        public bool UpdateSubWorkArea(SubWorkAreaSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Sub_Work_Area_Setup.Where(x => x.Sub_Work_Area_SetupId == model.Sub_Work_Area_SetupId).SingleOrDefault();
                data.Sub_Work_Area_SetupId = model.Sub_Work_Area_SetupId;
                data.Work_Area_Id = model.Work_Area_Id;
                data.Sub_Work_Area_Name_Nepali = model.Sub_Work_Area_Name_Nepali;
                data.Sub_Work_Area_Name_English = model.Sub_Work_Area_Name_English;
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

        public bool DeleteSubWorkArea(int SubWorkAreaId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                SubWorkAreaSetupViewModel model = new SubWorkAreaSetupViewModel();
                var data = ent.Sub_Work_Area_Setup.Where(x => x.Sub_Work_Area_SetupId == SubWorkAreaId).SingleOrDefault();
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