using Planning.Areas.Admin.Models.ContractManagementViewModel;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Providers.ContractManagementProvider
{
    public class ProjectHistoryProvider
    {
        public List<ProjectHistoryViewModel> GetProjectHistoryList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<ProjectHistoryViewModel> Obj_History = ent.ProjectHistories.Select(x => new ProjectHistoryViewModel()
                {
                    Id = x.Id,
                    DesignedBy = x.DesignedBy,
                    YearOfCompletion = x.YearOfCompletion,
                    ConultantId = x.ConultantId,
                }).ToList();
                return Obj_History;
            }
        }
        public ProjectHistoryViewModel GetProjectHistoryById(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                ProjectHistoryViewModel data = ent.ProjectHistories.Select(x => new ProjectHistoryViewModel()
                {
                    Id = x.Id,
                    DesignedBy = x.DesignedBy,
                    YearOfCompletion = x.YearOfCompletion,
                    ConultantId = x.ConultantId,
                }).FirstOrDefault();
                return data;
            }
        }
        public bool InsertUpdate(ProjectHistoryViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var i = 0;
                if (model.Id > 0)
                {
                    var data = ent.ProjectHistories.Where(x => x.Id == model.Id).FirstOrDefault();
                    if (data != null)
                    {
                        data.Id = model.Id;
                        data.DesignedBy = model.DesignedBy;
                        data.YearOfCompletion = model.YearOfCompletion;
                        data.ConultantId = model.ConultantId;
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
                    var data = new ProjectHistory()
                    {
                    Id = model.Id,
                    DesignedBy = model.DesignedBy,
                    YearOfCompletion = model.YearOfCompletion,
                    ConultantId = model.ConultantId,
                };
                    ent.ProjectHistories.Add(data);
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
