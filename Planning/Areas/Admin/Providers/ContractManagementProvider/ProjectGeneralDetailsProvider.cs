using System;
using System.Activities;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.ContractManagementViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Providers.ContractManagementProvider
{
    public class ProjectGeneralDetailsProvider
    {
        public List<ProjectGeneralDetailsViewModel> GetProjectGeneralDetailsList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<ProjectGeneralDetailsViewModel> Obj_ProjectGeneralDetails = ent.ProjectGeneralDetails.Select(x => new ProjectGeneralDetailsViewModel()
                
                {
                    ProjectGendetailId = x.ProjectGendetailId,
                    FiscalYearId = x.FiscalYearId,
                    ProjectTypeId=x.ProjectTypeId,
                    ProjectName=x.ProjectName,
                    StateId=x.StateId,
                    DistrictId=x.DistrictId,
                    PalikaId=x.PalikaId,
                    Length = x.Length,
                    Width = x.Width,
                    Location = x.Location,
                    LoadRestriction = x.LoadRestriction,
                    HeightRestriction = x.HeightRestriction,
                    Carriageway=x.Carriageway,
                    LeftDistrictId=x.LeftDistrictId,
                    LeftPalikaId=x.LeftPalikaId,
                    RightDistrictId=x.RightDistrictId,
                    RightPalikaId=x.RightPalikaId,
                    StateName = ent.States.Where(z => z.StateId == x.StateId).Select(z => z.StateNameNep).FirstOrDefault(),
                    DistrictName = ent.Districts.Where(z => z.DistrictId == x.DistrictId).Select(z => z.DistrictNameNep).FirstOrDefault(),
                    PalikaName = ent.Palikas.Where(z => z.PalikaId == x.PalikaId).Select(z => z.PalikaNameNep).FirstOrDefault(),
                    LeftDistrictName= ent.Districts.Where(z => z.DistrictId == x.DistrictId).Select(z => z.DistrictNameNep).FirstOrDefault(),
                    LeftPalikaName = ent.States.Where(z => z.StateId == x.StateId).Select(z => z.StateNameNep).FirstOrDefault(),
                    RightDistrictName= ent.Districts.Where(z => z.DistrictId == x.DistrictId).Select(z => z.DistrictNameNep).FirstOrDefault(),
                    RightPalikaName = ent.States.Where(z => z.StateId == x.StateId).Select(z => z.StateNameNep).FirstOrDefault(),
                }).ToList();
                return Obj_ProjectGeneralDetails;
            }
        }
        public ProjectGeneralDetailsViewModel GetProjectDetailsId(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                ProjectGeneralDetailsViewModel data = ent.ProjectGeneralDetails.Where(x => x.ProjectGendetailId == id).Select(x => new ProjectGeneralDetailsViewModel()
                {
                    ProjectGendetailId = x.ProjectGendetailId,
                    FiscalYearId = x.FiscalYearId,
                    ProjectTypeId = x.ProjectTypeId,
                    ProjectName = x.ProjectName,
                    StateId = x.StateId,
                    DistrictId = x.DistrictId,
                    PalikaId = x.PalikaId,
                    Length = x.Length,
                    Width = x.Width,
                    Location = x.Location,
                    LoadRestriction = x.LoadRestriction,
                    HeightRestriction = x.HeightRestriction,
                    Carriageway = x.Carriageway,
                    LeftDistrictId = x.LeftDistrictId,
                    LeftPalikaId = x.LeftPalikaId,
                    RightDistrictId = x.RightDistrictId,
                    RightPalikaId = x.RightPalikaId,
                    StateName = ent.States.Where(z => z.StateId == x.StateId).Select(z => z.StateNameNep).FirstOrDefault(),
                    DistrictName = ent.Districts.Where(z => z.DistrictId == x.DistrictId).Select(z => z.DistrictNameNep).FirstOrDefault(),
                    PalikaName = ent.Palikas.Where(z => z.PalikaId == x.PalikaId).Select(z => z.PalikaNameNep).FirstOrDefault(),
                    LeftDistrictName = ent.Districts.Where(z => z.DistrictId == x.DistrictId).Select(z => z.DistrictNameNep).FirstOrDefault(),
                    LeftPalikaName = ent.States.Where(z => z.StateId == x.StateId).Select(z => z.StateNameNep).FirstOrDefault(),
                    RightDistrictName = ent.Districts.Where(z => z.DistrictId == x.DistrictId).Select(z => z.DistrictNameNep).FirstOrDefault(),
                    RightPalikaName = ent.States.Where(z => z.StateId == x.StateId).Select(z => z.StateNameNep).FirstOrDefault(),
                    Document = ent.Documents.Where(z => z.ProjectGendetailId == id).Select(i => new ImageViewModel()
                    {
                        ImagePath = i.ImagePath,
                        ProjectGendetailId = i.ProjectGendetailId,
                        DoucmentTypeId=i.DocumentTypeId,
                    }).ToList(),


                }).FirstOrDefault();
                return data;
            }
        }
        public bool InsertUpdate(ProjectGeneralDetailsViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var i = 0;
                if (model.ProjectGendetailId > 0)
                {
                    var data = ent.ProjectGeneralDetails.Where(x => x.ProjectGendetailId == model.ProjectGendetailId).FirstOrDefault();
                    if (data != null)
                    {
                        data.FiscalYearId = model.FiscalYearId;
                        data.ProjectTypeId = model.ProjectTypeId;
                        data.ProjectName = model.ProjectName;
                        data.StateId = model.StateId;
                        data.DistrictId = model.DistrictId;
                        data.PalikaId = model.PalikaId;
                        data.Length = model.Length;
                        data.Width = model.Width;
                        data.Location = model.Location;
                        data.LoadRestriction = model.LoadRestriction;
                        data.HeightRestriction = model.HeightRestriction;
                        data.Carriageway = model.Carriageway;
                        data.LeftDistrictId = model.LeftDistrictId;
                        data.LeftPalikaId = model.LeftPalikaId;
                        data.RightDistrictId = model.RightDistrictId;
                        data.RightPalikaId = model.RightPalikaId;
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
                    var data = new ProjectGeneralDetail()
                    {

                        //ProjectGendetailId = model.ProjectGendetailId,
                        FiscalYearId = model.FiscalYearId,
                        ProjectTypeId = model.ProjectTypeId,
                        ProjectName = model.ProjectName,
                        StateId = model.StateId,
                        DistrictId = model.DistrictId,
                        PalikaId = model.PalikaId,
                        Length = model.Length,
                        Width = model.Width,
                        Location = model.Location,
                        LoadRestriction = model.LoadRestriction,
                        HeightRestriction = model.HeightRestriction,
                        Carriageway = model.Carriageway,
                        LeftDistrictId = model.LeftDistrictId,
                        LeftPalikaId = model.LeftPalikaId,
                        RightDistrictId =    model.RightDistrictId,
                        RightPalikaId = model.RightPalikaId,
                    };
                    ent.ProjectGeneralDetails.Add(data);
                    i = ent.SaveChanges();
                }
                var J = 0;
                if (model.ProjectConstructionDetailsViewModel.Id > 0)
                {
                    var data = ent.ProjectConstructionDetails.Where(x => x.Id == model.ProjectConstructionDetailsViewModel.Id).FirstOrDefault();
                    if (data != null)
                    {
                        data.Id = model.ProjectConstructionDetailsViewModel.Id;
                        data.ProjectGendetailId = model.ProjectConstructionDetailsViewModel.ProjectGendetailId;
                        data.NoOfSpan = model.ProjectConstructionDetailsViewModel.NoOfSpan;
                        data.AbutmentType = model.ProjectConstructionDetailsViewModel.AbutmentType;
                        data.AbutmentFoundation = model.ProjectConstructionDetailsViewModel.AbutmentFoundation;
                        data.PierType = model.ProjectConstructionDetailsViewModel.PierType;
                        data.PierFoundation = model.ProjectConstructionDetailsViewModel.PierFoundation;
                        data.SuperStructure = model.ProjectConstructionDetailsViewModel.SuperStructure;
                        data.Bearings = model.ProjectConstructionDetailsViewModel.Bearings;
                        data.Railings = model.ProjectConstructionDetailsViewModel.Railings;
                        data.Movement = model.ProjectConstructionDetailsViewModel.Movement;
                        data.RiverTraining = model.ProjectConstructionDetailsViewModel.RiverTraining;
                        data.RunningSurface = model.ProjectConstructionDetailsViewModel.RunningSurface;
                        data.RoadSigns = model.ProjectConstructionDetailsViewModel.RoadSigns;
                        data.Services = model.ProjectConstructionDetailsViewModel.Services;
                        ent.Entry(data).State = EntityState.Modified;
                        J = ent.SaveChanges();
                    }
                    else
                    {
                        J = 0;
                    }
                }
                else
                {
                    var data = new ProjectConstructionDetail()
                    {

                        Id = model.ProjectConstructionDetailsViewModel.Id,
                        ProjectGendetailId = model.ProjectConstructionDetailsViewModel.ProjectGendetailId,
                        NoOfSpan = model.ProjectConstructionDetailsViewModel.NoOfSpan,
                        AbutmentType = model.ProjectConstructionDetailsViewModel.AbutmentType,
                        AbutmentFoundation = model.ProjectConstructionDetailsViewModel.AbutmentFoundation,
                        PierType = model.ProjectConstructionDetailsViewModel.PierType,
                        PierFoundation = model.ProjectConstructionDetailsViewModel.PierFoundation,
                        SuperStructure = model.ProjectConstructionDetailsViewModel.SuperStructure,
                        Bearings = model.ProjectConstructionDetailsViewModel.Bearings,
                        Railings = model.ProjectConstructionDetailsViewModel.Railings,
                        Movement = model.ProjectConstructionDetailsViewModel.Movement,
                        RiverTraining = model.ProjectConstructionDetailsViewModel.RiverTraining,
                        RunningSurface = model.ProjectConstructionDetailsViewModel.RunningSurface,
                        RoadSigns = model.ProjectConstructionDetailsViewModel.RoadSigns,
                        Services = model.ProjectConstructionDetailsViewModel.Services,
                    };
                    ent.ProjectConstructionDetails.Add(data);
                    J = ent.SaveChanges();
                }

                if (i > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
                if (J > 0)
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
