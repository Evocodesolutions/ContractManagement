using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class ProjectContractBasicInfoProvider
    {
        public bool InsertProjectContractBasicInfo(ProjectContractBasicInfoViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var Project_Contract_BasicInfoEntity = new Project_Contract_BasicInfo()
                {
                    Planning_Entry_Id = model.Planning_Entry_Id,
                    Organization_Detail_Id = model.Organization_Detail_Id,
                    Contract_Type_Id = model.Contract_Type_Id,
                    Start_Date = model.Start_Date,
                    End_Date = model.End_Date,
                    Contract_Name_Nepali = model.Contract_Name_Nepali,
                    Contract_Name_English = model.Contract_Name_English,
                    Contract_Number = model.Contract_Number,
                    Organization_representative_Name=model.Organization_representative_Name,
                    Organization_Repesentative_Post=model.Organization_Repesentative_Post,
                    Organization_representative_address=model.Organization_representative_address,
                    Organization_ProjectExperience=model.Organization_ProjectExperience,
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                };
                ent.Project_Contract_BasicInfo.Add(Project_Contract_BasicInfoEntity);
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

        public List<ProjectContractBasicInfoViewModel> ProjectContractBasicInfoList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<ProjectContractBasicInfoViewModel> ProjectContractBasicInfo = ent.Project_Contract_BasicInfo.Select(x => new ProjectContractBasicInfoViewModel()
                {
                    Project_Contract_BasicInfo_Id = x.Project_Contract_BasicInfo_Id,
                    Planning_Entry_Id = x.Planning_Entry_Id,
                    Organization_Detail_Id = x.Organization_Detail_Id,
                    Contract_Type_Id = x.Contract_Type_Id,
                    Start_Date = x.Start_Date,
                    End_Date = x.End_Date,
                    Contract_Name_Nepali = x.Contract_Name_Nepali,
                    Contract_Name_English = x.Contract_Name_English,
                    Contract_Number = x.Contract_Number,
                    Status = x.Status ?? false,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                }).Where(x => x.Status == true).ToList();
                return ProjectContractBasicInfo;
            }
        }

        public ProjectContractBasicInfoViewModel GetProjectContractBasicInfo(int ProjectContractBasicInfoId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                ProjectContractBasicInfoViewModel model = new ProjectContractBasicInfoViewModel();
                var data = ent.Project_Contract_BasicInfo.Where(x => x.Project_Contract_BasicInfo_Id == ProjectContractBasicInfoId).Select(x => new ProjectContractBasicInfoViewModel()
                {
                    Project_Contract_BasicInfo_Id = x.Project_Contract_BasicInfo_Id,
                    Planning_Entry_Id = x.Planning_Entry_Id,
                    Organization_Detail_Id = x.Organization_Detail_Id,
                    Contract_Type_Id = x.Contract_Type_Id,
                    Start_Date = x.Start_Date,
                    End_Date = x.End_Date,
                    Contract_Name_Nepali = x.Contract_Name_Nepali,
                    Contract_Name_English = x.Contract_Name_English,
                    Contract_Number = x.Contract_Number,
                    Status = x.Status ?? false,
                }).SingleOrDefault();
                return data;
            }
        }

        public bool UpdateProjectContractBasicInfo(ProjectContractBasicInfoViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Project_Contract_BasicInfo.Where(x => x.Project_Contract_BasicInfo_Id == model.Project_Contract_BasicInfo_Id).SingleOrDefault();
                data.Project_Contract_BasicInfo_Id = model.Project_Contract_BasicInfo_Id;
                data.Planning_Entry_Id = model.Planning_Entry_Id;
                data.Organization_Detail_Id = model.Organization_Detail_Id;
                data.Contract_Type_Id = model.Contract_Type_Id;
                data.Start_Date = model.Start_Date;
                data.End_Date = model.End_Date;
                data.Contract_Name_Nepali = model.Contract_Name_Nepali;
                data.Contract_Name_English = model.Contract_Name_English;
                data.Contract_Number = model.Contract_Number;
                data.Organization_representative_Name = model.Organization_representative_Name;
                data.Organization_Repesentative_Post = model.Organization_Repesentative_Post;
                data.Organization_representative_address = model.Organization_representative_address;
                data.Organization_ProjectExperience = model.Organization_ProjectExperience;
                data.Status = true;
                data.UpdatedBy = model.UpdatedBy;
                data.UpdatedDate = DateTime.Now;
                int i = ent.SaveChanges();
                if (i > 0)
                    return true;
                else
                    return false;
            }
        }

        public bool DeleteProjectContractBasicInfo(int ProjectContractBasicInfoId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                ProjectContractBasicInfoViewModel model = new ProjectContractBasicInfoViewModel();
                var data = ent.Project_Contract_BasicInfo.Where(x => x.Project_Contract_BasicInfo_Id == ProjectContractBasicInfoId).SingleOrDefault();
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