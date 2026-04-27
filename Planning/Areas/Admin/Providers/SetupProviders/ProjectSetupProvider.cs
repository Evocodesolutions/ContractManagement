using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;
namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class ProjectSetupProvider
    {
        public bool InsertProjectSetup(ProjectSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var Project_SetupEntity = new Project_Setup()
                {
                    Project_Name_Englsih = model.Project_Name_Englsih,
                    Project_Name_Nepali = model.Project_Name_Nepali,
                    //Work_Area_ID = model.Work_Area_ID,
                    Project_Code = model.Project_Code,
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                };
                ent.Project_Setup.Add(Project_SetupEntity);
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

        public List<ProjectSetupViewModel> ProjectList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<ProjectSetupViewModel> Project = ent.Project_Setup.Select(x => new ProjectSetupViewModel()
                {
                    Project_ID = x.Project_ID,
                    Project_Name_Englsih = x.Project_Name_Englsih,
                    Project_Name_Nepali = x.Project_Name_Nepali,
                    //Work_Area_ID = x.Work_Area_ID,
                    Project_Code = x.Project_Code,
                    Status = x.Status,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                }).Where(x => x.DeletedDate == null).ToList();
                return Project;
            }
        }

        public ProjectSetupViewModel GetProject(int ProjectId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                ProjectSetupViewModel model = new ProjectSetupViewModel();
                var data = ent.Project_Setup.Where(x => x.Project_ID == ProjectId).Select(x => new ProjectSetupViewModel()
                {
                    Project_ID = x.Project_ID,
                    Project_Name_Englsih = x.Project_Name_Englsih,
                    Project_Name_Nepali = x.Project_Name_Nepali,
                    //Work_Area_ID = x.Work_Area_ID,
                    Project_Code = x.Project_Code,
                    Status = true,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                }).SingleOrDefault();
                return data;
            }
        }

        public bool UpdateProject(ProjectSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Project_Setup.Where(x => x.Project_ID == model.Project_ID).SingleOrDefault();
                ////data.Work_Area_ID = model.Work_Area_ID;
                data.Project_Name_Nepali = model.Project_Name_Nepali;
                data.Project_Name_Englsih = model.Project_Name_Englsih;
                data.Project_Code = model.Project_Code;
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

        public bool DeleteProject(int ProjectId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                ProjectSetupViewModel model = new ProjectSetupViewModel();
                var data = ent.Project_Setup.Where(x => x.Project_ID == ProjectId).SingleOrDefault();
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