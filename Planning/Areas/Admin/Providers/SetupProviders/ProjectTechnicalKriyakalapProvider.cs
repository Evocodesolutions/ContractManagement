//using Planning.Areas.Admin.Models.SetupViewModel;
//using Planning.Planning.Entities;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web;

//namespace Planning.Areas.Admin.Providers.SetupProviders
//{
//    public class ProjectTechnicalKriyakalapProvider
//    {

//        public bool InsertProjectTechnicalKriyakalap(ProjectTechnicalKriyakalapViewModel model)
//        {
//            using (PLANNINGEntities ent = new PLANNINGEntities())
//            {
//                var Project_Technical_KriyakalapEntity = new Project_Technical_Kriyakalap()
//                {
//                    Project_Technical_ID = model.Project_Technical_ID,
//                    Kriyakalap_ID = model.Kriyakalap_ID,
//                    Status = model.Status,
//                    CreatedBy = model.CreatedBy,
//                    CreatedDate = DateTime.Now,
//                };
//                ent.Project_Technical_Kriyakalap.Add(Project_Technical_KriyakalapEntity);
//                int i = ent.SaveChanges();
//                if (i > 0)
//                {
//                    return true;
//                }
//                else
//                {
//                    return false;
//                }
//            }
//        }

//        public List<ProjectTechnicalKriyakalapViewModel> ProjectTechnicalKriyakalapList()
//        {
//            using (PLANNINGEntities ent = new PLANNINGEntities())
//            {
//                List<ProjectTechnicalKriyakalapViewModel> ProjectTechnicalKriyakalap = ent.Project_Technical_Kriyakalap.Select(x => new ProjectTechnicalKriyakalapViewModel()
//                {
//                    Municipality_ID = x.Municipality_ID,
//                    State_ID = x.State_ID,
//                    District_ID = x.District_ID,
//                    StateName = x.State_Setup.State_Name_Nepali,
//                    DistrictName = x.District_Setup.District_Name_Nepali,
//                    Municipality_Name_Nepali = x.Municipality_Name_Nepali,
//                    Municipality_Name_English = x.Municipality_Name_English,
//                    Municipality_Type = x.Municipality_Type,
//                    Status = x.Status ?? false,
//                    CreatedBy = x.CreatedBy,
//                    CreatedDate = x.CreatedDate,
//                }).Where(x => x.Status == true).ToList();
//                return ProjectTechnicalKriyakalap;
//            }
//        }

//        public ProjectTechnicalKriyakalapViewModel GetProjectTechnicalKriyakalap(int ProjectTechnicalKriyakalapId)
//        {
//            using (PLANNINGEntities ent = new PLANNINGEntities())
//            {
//                ProjectTechnicalKriyakalapViewModel model = new ProjectTechnicalKriyakalapViewModel();
//                var data = ent.Project_Technical_Kriyakalap.Where(x => x.Project_Technical_Kriyakalap_ID == ProjectTechnicalKriyakalapId).Select(x => new ProjectTechnicalKriyakalapViewModel()
//                {
//                    Municipality_ID = x.Municipality_ID,
//                    State_ID = x.State_ID,
//                    District_ID = x.District_ID,
//                    StateName = x.State_Setup.State_Name_Nepali,
//                    DistrictName = x.District_Setup.District_Name_Nepali,
//                    Municipality_Name_Nepali = x.Municipality_Name_Nepali,
//                    Municipality_Name_English = x.Municipality_Name_English,
//                    Municipality_Type = x.Municipality_Type,
//                    Status = x.Status ?? false,
//                }).SingleOrDefault();
//                return data;
//            }
//        }

//        public bool UpdateProjectTechnicalKriyakalap(ProjectTechnicalKriyakalapViewModel model)
//        {
//            using (PLANNINGEntities ent = new PLANNINGEntities())
//            {
//                var data = ent.Project_Technical_Kriyakalap.Where(x => x.Project_Technical_Kriyakalap_ID == model.Project_Technical_Kriyakalap_ID).SingleOrDefault();
//                data.Municipality_ID = model.Municipality_ID;
//                data.State_ID = model.State_ID;
//                data.District_ID = model.District_ID;
//                data.Municipality_Name_Nepali = model.Municipality_Name_Nepali;
//                data.Municipality_Name_English = model.Municipality_Name_English;
//                data.Municipality_Type = model.Municipality_Type;
//                data.Status = model.Status;
//                data.UpdatedBy = model.UpdatedBy;
//                data.UpdatedDate = DateTime.Now;
//                int i = ent.SaveChanges();
//                if (i > 0)
//                    return true;
//                else
//                    return false;
//            }
//        }

//        public bool DeleteProjectTechnicalKriyakalap(int ProjectTechnicalKriyakalapId)
//        {
//            using (PLANNINGEntities ent = new PLANNINGEntities())
//            {
//                ProjectTechnicalKriyakalapViewModel model = new ProjectTechnicalKriyakalapViewModel();
//                var data = ent.Project_Technical_Kriyakalap.Where(x => x.Project_Technical_Kriyakalap_ID == ProjectTechnicalKriyakalapId).SingleOrDefault();
//                data.Status = false;
//                data.DeletedBy = model.DeletedBy;
//                data.DeletedeDate = DateTime.Now;
//                int i = ent.SaveChanges();
//                if (i > 0)
//                {
//                    return true;
//                }
//                else
//                {
//                    return false;
//                }
//            }
//        }
//    }
//}