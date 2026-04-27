using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class ProjectTechnicalProvider
    {

        public bool InsertProjectTechnical(ProjectTechnicalViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var Project_TechnicalEntity = new Project_Technical()
                {
                    Planning_Entry_ID = 1,
                    EndDate = model.EndDate,
                    Weightage = model.Weightage,
                    Quantity = model.Quantity,
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now
                };
                ent.Project_Technical.Add(Project_TechnicalEntity);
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

        public List<ProjectTechnicalViewModel> ProjectTechnicalList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<ProjectTechnicalViewModel> ProjectTechnical = ent.Project_Technical.Select(x => new ProjectTechnicalViewModel()
                {
                    Project_Technical_ID = x.Project_Technical_ID,
                    Planning_Entry_ID = x.Planning_Entry_ID,
                    EndDate = x.EndDate,
                    Weightage = x.Weightage,
                    Quantity = x.Quantity,
                    Status = x.Status ?? false,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                }).Where(x => x.Status == true).ToList();
                return ProjectTechnical;
            }
        }

        public ProjectTechnicalViewModel GetProjectTechnical(int ProjectTechnicalId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                ProjectTechnicalViewModel model = new ProjectTechnicalViewModel();
                var data = ent.Project_Technical.Where(x => x.Project_Technical_ID == ProjectTechnicalId).Select(x => new ProjectTechnicalViewModel()
                {
                    Project_Technical_ID = x.Project_Technical_ID,
                    Planning_Entry_ID = x.Planning_Entry_ID,
                    EndDate = x.EndDate,
                    Weightage = x.Weightage,
                    Quantity = x.Quantity,
                    Status = x.Status ?? false,
                }).SingleOrDefault();
                return data;
            }
        }

        public bool UpdateProjectTechnical(ProjectTechnicalViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Project_Technical.Where(x => x.Project_Technical_ID == model.Project_Technical_ID).SingleOrDefault();
                data.Project_Technical_ID = model.Project_Technical_ID;
                data.Planning_Entry_ID = model.Planning_Entry_ID;
                data.EndDate = model.EndDate;
                data.Weightage = model.Weightage;
                data.Quantity = model.Quantity;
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

        public bool DeleteProjectTechnical(int ProjectTechnicalId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                ProjectTechnicalViewModel model = new ProjectTechnicalViewModel();
                var data = ent.Project_Technical.Where(x => x.Project_Technical_ID == ProjectTechnicalId).SingleOrDefault();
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