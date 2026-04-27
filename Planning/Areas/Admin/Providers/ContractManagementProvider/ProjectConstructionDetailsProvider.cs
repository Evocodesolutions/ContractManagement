using System;
using System.Activities;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Services.Description;
using Planning.Areas.Admin.Models.ContractManagementViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Providers.ContractManagementProvider
{
    public class ProjectConstructionDetailsProvider
    {
        public List<ProjectConstructionDetailsViewModel> GetProjectConstructionDetailsList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<ProjectConstructionDetailsViewModel> Obj_ProjectConstruuctionDetails = ent.ProjectConstructionDetails.Select(x => new ProjectConstructionDetailsViewModel()
                {
                 Id=x.Id,
                    ProjectGendetailId = x.ProjectGendetailId,
                    NoOfSpan = x.NoOfSpan,
                    AbutmentType = x.AbutmentType,
                    AbutmentFoundation = x.AbutmentFoundation,
                    PierType = x.PierType,
                    PierFoundation = x.PierFoundation,
                    SuperStructure = x.SuperStructure,
                    Bearings = x.Bearings,
                    Railings = x.Railings,
                    Movement = x.Movement,
                    RiverTraining = x.RiverTraining,
                    RunningSurface = x.RunningSurface,
                    RoadSigns = x.RoadSigns,
                    Services = x.Services,
                }).ToList();
                return Obj_ProjectConstruuctionDetails;
            }
        }
        public ProjectConstructionDetailsViewModel GetProjectConDetailsId(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                ProjectConstructionDetailsViewModel data = ent.ProjectConstructionDetails.Where(x => x.Id == id).Select(x => new ProjectConstructionDetailsViewModel()
                {
                    Id = x.Id,
                    ProjectGendetailId = x.ProjectGendetailId,
                    NoOfSpan = x.NoOfSpan,
                    AbutmentType = x.AbutmentType,
                    AbutmentFoundation = x.AbutmentFoundation,
                    PierType = x.PierType,
                    PierFoundation = x.PierFoundation,
                    SuperStructure = x.SuperStructure,
                    Bearings = x.Bearings,
                    Railings = x.Railings,
                    Movement = x.Movement,
                    RiverTraining = x.RiverTraining,
                    RunningSurface = x.RunningSurface,
                    RoadSigns = x.RoadSigns,
                    Services = x.Services,
                }).FirstOrDefault();
                return data;
            }
        }
        public bool InsertUpdate(ProjectConstructionDetailsViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var i = 0;
                if (model.Id > 0)
                {
                    var data = ent.ProjectConstructionDetails.Where(x => x.Id == model.Id).FirstOrDefault();
                    if (data != null)
                    {
                  data.Id = model.Id;
                  data.ProjectGendetailId = model.ProjectGendetailId;
                  data.NoOfSpan = model.NoOfSpan;
                  data.AbutmentType = model.AbutmentType;
                  data.AbutmentFoundation = model.AbutmentFoundation;
                  data.PierType = model.PierType;
                  data.PierFoundation = model.PierFoundation;
                  data.SuperStructure = model.SuperStructure;
                  data.Bearings = model.Bearings;
                  data.Railings = model.Railings;
                  data.Movement = model.Movement;
                  data.RiverTraining = model.RiverTraining;
                  data.RunningSurface = model.RunningSurface;
                  data.RoadSigns = model.RoadSigns;
                  data.Services = model.Services;
                        ent.Entry(data).State = EntityState.Modified;
                        i = ent.SaveChanges();
                    }
                    else
                    {
                        i = 0;
                    }
                }
                else
                {
                    var data = new ProjectConstructionDetail()
                    {

                       Id = model.Id,
                       ProjectGendetailId = model.ProjectGendetailId,
                       NoOfSpan = model.NoOfSpan,
                       AbutmentType = model.AbutmentType,
                       AbutmentFoundation = model.AbutmentFoundation,
                       PierType = model.PierType,
                       PierFoundation = model.PierFoundation,
                       SuperStructure = model.SuperStructure,
                       Bearings = model.Bearings,
                       Railings = model.Railings,
                       Movement = model.Movement,
                       RiverTraining = model.RiverTraining,
                       RunningSurface = model.RunningSurface,
                       RoadSigns = model.RoadSigns,
                       Services = model.Services,
                    };
                    ent.ProjectConstructionDetails.Add(data);
                    i = ent.SaveChanges();
                }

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
        //public bool Delete(int id)
        //{
        //    using (PLANNINGEntities ent = new PLANNINGEntities())
        //    {

        //        var data = ent.Meetings.Where(x => x.Meeting_Id == id).SingleOrDefault();
        //        var i = 0;
        //        if (data != null)
        //        {
        //            data.IsActive = false;
        //            ent.Entry(data).State = EntityState.Modified;
        //            i = ent.SaveChanges();
        //        }
        //        if (i > 0)
        //        {
        //            return true;
        //        }
        //        else
        //        {
        //            return false;
        //        }
        //    }
        //}
    }
}
