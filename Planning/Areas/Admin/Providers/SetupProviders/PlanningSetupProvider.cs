using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class PlanningSetupProvider
    {
        public bool InserPlanningSetup(PlanningSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var Planning_SetupEntity = new Planning_Setup()
                {

                    Planning_Name_Englsih = model.Planning_Name_Englsih,
                    Planning_Name_Nepali = model.Planning_Name_Nepali,
                    Planning_Code = model.Planning_Code,
                    Project_ID = model.Project_ID,
                    Work_Area_ID = model.Work_Area_ID,
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                };
                ent.Planning_Setup.Add(Planning_SetupEntity);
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

        public List<PlanningSetupViewModel> PlanningSetupList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<PlanningSetupViewModel> Planning = ent.Planning_Setup.Select(x => new PlanningSetupViewModel()
                {
                    Plannning_ID = x.Plannning_ID,
                    Planning_Code = x.Planning_Code,
                    ProjectName = x.Project_Setup.Project_Name_Nepali,
                    Planning_Name_Nepali = x.Planning_Name_Nepali,
                    Planning_Name_Englsih = x.Planning_Name_Englsih,
                    Work_Area_ID = x.Work_Area_ID,
                    Status = x.Status,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                }).Where(x => x.DeletedDate == null).ToList();
                return Planning;
            }
        }

        public PlanningSetupViewModel GetPlanning(int PlanningId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                PlanningSetupViewModel model = new PlanningSetupViewModel();
                var data = ent.Planning_Setup.Where(x => x.Plannning_ID == PlanningId).Select(x => new PlanningSetupViewModel()
                {
                    Plannning_ID = x.Plannning_ID,
                    Planning_Name_Englsih = x.Planning_Name_Englsih,
                    Planning_Name_Nepali = x.Planning_Name_Nepali,
                    Planning_Code = x.Planning_Code,
                    Work_Area_ID = x.Work_Area_ID,
                    Project_ID = x.Project_ID,
                    Status = x.Status,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                }).SingleOrDefault();
                return data;
            }
        }

        public bool UpdateWorkArea(PlanningSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Planning_Setup.Where(x => x.Plannning_ID == model.Plannning_ID).SingleOrDefault();
                data.Plannning_ID = model.Plannning_ID;
                data.Planning_Name_Nepali = model.Planning_Name_Nepali;
                data.Planning_Name_Englsih = model.Planning_Name_Englsih;
                data.Work_Area_ID = model.Work_Area_ID;
                data.Planning_Code = model.Planning_Code;
                data.Project_ID = model.Project_ID;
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

        public bool DeletePlanning(int PlanningId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                DepartmentSetupViewModel model = new DepartmentSetupViewModel();
                var data = ent.Planning_Setup.Where(x => x.Plannning_ID == PlanningId).SingleOrDefault();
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