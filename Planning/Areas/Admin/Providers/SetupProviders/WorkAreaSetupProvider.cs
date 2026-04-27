using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class WorkAreaSetupProvider
    {
        public bool InsertWorkAreaSetup(WorkAreaSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var WorkArea_SetupEntity = new Work_Area_setup()
                {
                    Work_Area_Name_English = model.Work_Area_Name_English,
                    Work_Area_Name_Nepali = model.Work_Area_Name_Nepali,
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                };
                ent.Work_Area_setup.Add(WorkArea_SetupEntity);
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

        public List<WorkAreaSetupViewModel> WorkAreaList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<WorkAreaSetupViewModel> WorkArea = ent.Work_Area_setup.Select(x => new WorkAreaSetupViewModel()
                {
                    Work_Area_ID = x.Work_Area_ID,
                    Work_Area_Name_English = x.Work_Area_Name_English,
                    Work_Area_Name_Nepali = x.Work_Area_Name_Nepali,
                    Status = x.Status,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                }).Where(x => x.DeletedDate == null).ToList();
                return WorkArea;
            }
        }

        public WorkAreaSetupViewModel GetWorkArea(int WorkAreaId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                WorkAreaSetupViewModel model = new WorkAreaSetupViewModel();
                var data = ent.Work_Area_setup.Where(x => x.Work_Area_ID == WorkAreaId).Select(x => new WorkAreaSetupViewModel()
                {
                    Work_Area_ID = x.Work_Area_ID,
                    Work_Area_Name_English = x.Work_Area_Name_English,
                    Work_Area_Name_Nepali = x.Work_Area_Name_Nepali,
                    Status = x.Status,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                }).SingleOrDefault();
                return data;
            }
        }

        public bool UpdateWorkArea(WorkAreaSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Work_Area_setup.Where(x => x.Work_Area_ID == model.Work_Area_ID).SingleOrDefault();
                data.Work_Area_ID = model.Work_Area_ID;
                data.Work_Area_Name_English = model.Work_Area_Name_English;
                data.Work_Area_Name_Nepali = model.Work_Area_Name_Nepali;
                data.Status = model.Status;
                data.UpdateBy = model.UpdateBy;
                data.UpdateDate = DateTime.Now;
                int i = ent.SaveChanges();
                if (i > 0)
                    return true;
                else
                    return false;
            }
        }

        public bool DeleteWorkArea(int WorkAreaId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                WorkAreaSetupViewModel model = new WorkAreaSetupViewModel();
                var data = ent.Work_Area_setup.Where(x => x.Work_Area_ID == WorkAreaId).SingleOrDefault();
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