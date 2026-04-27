using Planning.Areas.Admin.Models.RoleAuthViewModel;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Providers.RoleAuthProvider
{
    public class ActionRoleRecordsProvider
    {
        public List<ActionRoleRecordsViewModel> GetRoleWiseDataByRoleId(string roleId)
        {
            List<ActionRoleRecordsViewModel> list = new List<ActionRoleRecordsViewModel>();
            List<int> actioArryId = new List<int>();
            using (var con = new PLANNINGEntities())
            {
                var records = con.Action_Roles_Records.Where(x => x.Role_Id == roleId && x.IsDeleted == null).OrderBy(x => x.Controller_Id).ToList();
                if (records != null)
                {
                    var controllerData = records.GroupBy(x => x.Controller_Id).Select(x => x.FirstOrDefault()).ToList();
                    foreach (var item in controllerData)
                    {
                        var controllerId = item.Controller_Id;
                        foreach (var item1 in records)
                        {
                            if (controllerId == item.Controller_Id)
                            {
                                actioArryId.Add(item1.Action_Id);
                            }
                        }
                        list = controllerData.Select(x => new ActionRoleRecordsViewModel()
                        {
                            Id = x.Id,
                            Role_Id = x.Role_Id,
                            Controller_Id = x.Controller_Id,
                            Action_Id = x.Action_Id,
                            Description = x.Description,
                            Status = x.Status ?? false,
                            Action_MultiPle = actioArryId.ToArray(),
                        }).ToList();
                    }
                }
                return list;
            }
        }


        public bool InsertActionRoleBaseRecords(ActionRoleRecordsViewModel model)
        {
            using (var con = new PLANNINGEntities())
            {
                var records = con.Action_Roles_Records.Where(x => x.Role_Id == model.Role_Id && x.Controller_Id == model.Controller_Id && x.Action_Id == model.Action_Id).FirstOrDefault();
                if (records != null)
                {
                    records.Role_Id = model.Role_Id;
                    records.Controller_Id = model.Controller_Id;
                    records.Action_Id = model.Action_Id;
                    records.Description = model.Description;
                    records.Status = model.Status;
                    records.UpdateBy = model.CreatedBy;
                    records.UpdatedDate = DateTime.Now;
                    records.IsDeleted = null;
                    con.Entry(records).State = System.Data.Entity.EntityState.Modified;
                }
                else
                {
                    Action_Roles_Records action = new Action_Roles_Records()
                    {
                        Role_Id = model.Role_Id,
                        Controller_Id = model.Controller_Id,
                        Action_Id = model.Action_Id,
                        Description = model.Description,
                        Status = model.Status,
                        CreatedBy = model.CreatedBy,
                        CreatedDate = DateTime.Now,
                    };
                    con.Action_Roles_Records.Add(action);
                }
                int i = con.SaveChanges();
                if (i > 0)
                    return true;
            }
            return false;
        }


        public bool SoftDeleteRoleORControllerId(int cId, string roleId)
        {
            using (var con = new PLANNINGEntities())
            {
                var records = con.Action_Roles_Records.Where(x => x.Role_Id == roleId && x.Controller_Id == cId).ToList();
                if (records != null)
                {
                    foreach (var item in records)
                    {
                        item.Status = false;
                        item.IsDeleted = true;
                        con.Entry(item).State = System.Data.Entity.EntityState.Modified;
                    }
                    int i = con.SaveChanges();
                    if (i > 0)
                        return true;
                }
                return false;
            }
        }

    }
}