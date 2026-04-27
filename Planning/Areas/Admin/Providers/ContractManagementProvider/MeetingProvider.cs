using Planning.Areas.Admin.Models.ContractManagementViewModel;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Providers.ContractManagementProvider
{
    public class MeetingProvider
    {
        public List<MeetingViewModel> GetMeetingList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<MeetingViewModel> Obj_Meeting = ent.Meetings.Where(x => x.IsActive == true).Select(x => new MeetingViewModel()
                {
                    Meeting_Id = x.Meeting_Id,
                    ContractId = x.ContractId,
                    FiscalYearId = x.FiscalYearId,
                    Date = x.Date,
                    Title = x.Title,
                    Discription = x.Discription,
                    FilePath = x.FilePath,
                    IsActive = x.IsActive,

                }).ToList();
                return Obj_Meeting;
            }
        }
        public MeetingViewModel GetMeetingById(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                MeetingViewModel data = ent.Meetings.Where(x => x.Meeting_Id == id).Select(x => new MeetingViewModel()
                {
                    Meeting_Id = x.Meeting_Id,
                    ContractId = x.ContractId,
                    FiscalYearId = x.FiscalYearId,
                    Date = x.Date,
                    Title = x.Title,
                    Discription = x.Discription,
                    FilePath = x.FilePath,
                    IsActive = x.IsActive,
                }).FirstOrDefault();
                return data;
            }
        }
        public bool InsertUpdate(MeetingViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var i = 0;
                if (model.Meeting_Id > 0)
                {
                    var data = ent.Meetings.Where(x => x.Meeting_Id == model.Meeting_Id).FirstOrDefault();
                    if (data != null)
                    {
                        data.ContractId = model.ContractId;
                        data.FiscalYearId = model.FiscalYearId;
                        data.Date = model.Date;
                        data.Title = model.Title;
                        data.Discription = model.Discription;
                        data.FilePath = model.FilePath;
                        data.IsActive = true;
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
                    var data = new Meeting()
                    {
                        ContractId = model.ContractId,
                        FiscalYearId = model.FiscalYearId,
                        Date = model.Date,
                        Title = model.Title,
                        Discription = model.Discription,
                        FilePath = model.FilePath,
                        IsActive = true,
                    };
                    ent.Meetings.Add(data);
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
        public bool Delete(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {

                var data = ent.Meetings.Where(x => x.Meeting_Id == id).SingleOrDefault();
                var i = 0;
                if (data != null)
                {
                    data.IsActive = false;
                    ent.Entry(data).State = EntityState.Modified;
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
    }
}
