using Planning.Areas.Admin.Models.RoleAuthViewModel;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Providers.RoleAuthProvider
{
    public class ActionRecordsProvider
    {
        public List<ActionRecordsViewModel> GetAllActionRecords()
        {
            using (var con = new PLANNINGEntities())
            {
                var list = con.Action_Records.Where(x => x.IsDeleted == null)
                    .Select(x => new ActionRecordsViewModel()
                    {
                        ActionId = x.ActionId,
                        ActionName = x.ActionName,
                        ActionNameNepali = x.ActionNameNepali,
                        Description = x.Description,
                        ControllerId = x.ControllerId,
                        ControllerRecords = new ControllerRecordsViewModel()
                        {
                            ControllerId = x.Controller_Records.ControllerId,
                            ControllerName = x.Controller_Records.ControllerName,
                            ControllerNameNepali = x.Controller_Records.ControllerNameNepali,
                        }
                    }).ToList();
                return list;
            }
        }

        public ActionRecordsViewModel GetActionRecordsById(int? id)
        {
            using (var con = new PLANNINGEntities())
            {
                var records = con.Action_Records.Where(x => x.ActionId == id && x.IsDeleted == null)
                    .Select(x => new ActionRecordsViewModel()
                    {
                        ActionId = x.ActionId,
                        ActionName = x.ActionName,
                        ActionNameNepali = x.ActionNameNepali,
                        Description = x.Description,
                        ControllerId = x.ControllerId,
                        ControllerRecords = new ControllerRecordsViewModel()
                        {
                            ControllerId = x.Controller_Records.ControllerId,
                            ControllerName = x.Controller_Records.ControllerName,
                            ControllerNameNepali = x.Controller_Records.ControllerNameNepali,
                        }
                    }).FirstOrDefault();
                return records;
            }
        }

        public bool InsertActionRecords(ActionRecordsViewModel model)
        {
            using (var con = new PLANNINGEntities())
            {
                Action_Records action = new Action_Records()
                {
                    ActionName = model.ActionName,
                    ActionNameNepali = model.ActionNameNepali,
                    Description = model.Description,
                    ControllerId = model.ControllerId,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                };
                con.Action_Records.Add(action);
                int i = con.SaveChanges();
                if (i > 0)
                    return true;
            }
            return false;
        }

        public bool UpdateActionRecords(ActionRecordsViewModel model)
        {
            using (var con = new PLANNINGEntities())
            {
                var records = con.Action_Records.Where(x => x.ActionId == model.ActionId).FirstOrDefault();
                if (records != null)
                {
                    records.ActionName= model.ActionName;
                    records.ActionNameNepali = model.ActionNameNepali;
                    records.Description = model.Description;
                    records.ControllerId = model.ControllerId;
                    records.UpdatedBy = model.UpdatedBy;
                    records.UpdatedDate = DateTime.Now;
                    con.Entry(records).State = System.Data.Entity.EntityState.Modified;
                    int i = con.SaveChanges();
                    if (i > 0)
                        return true;
                }               
            }
            return false;
        }

        public bool SoftDeletActionRecords(ActionRecordsViewModel model)
        {
            using (var con = new PLANNINGEntities())
            {
                var records = con.Action_Records.Where(x => x.ActionId == model.ActionId).FirstOrDefault();
                if (records != null)
                {
                    records.IsDeleted = true;
                    records.DeletedBy = model.DeletedBy;
                    records.DeletedDate = DateTime.Now;
                    con.Entry(records).State = System.Data.Entity.EntityState.Modified;
                    int i = con.SaveChanges();
                    if (i > 0)
                        return true;
                }
            }
            return false;
        }

        public bool CheckActionAlreadyPresent(int cId, string actionName)
        {
            using (var con = new PLANNINGEntities())
            {
                return con.Action_Records.Any(x => x.ControllerId == cId && x.ActionName == actionName);
            }
        }

        public bool AutoInsertActionRecords(int cId, string actionName)
        {
            using (var con = new PLANNINGEntities())
            {
                Action_Records action = new Action_Records()
                {
                    ActionName = actionName,
                    ControllerId = cId,
                    CreatedDate = DateTime.Now,
                };
                con.Action_Records.Add(action);
                int i = con.SaveChanges();
                if (i > 0)
                    return true;
            }
            return false;
        }
    }
}