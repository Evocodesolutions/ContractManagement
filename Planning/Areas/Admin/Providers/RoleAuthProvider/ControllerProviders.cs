using Planning.Areas.Admin.Models.RoleAuthViewModel;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Providers.RoleAuthProvider
{
    public class ControllerProviders
    {
        public List<ControllerRecordsViewModel> GetAllControllerRecords()
        {
            using(var con = new PLANNINGEntities())
            {
                var list = con.Controller_Records.Where(x => x.IsDeleted == null)
                    .Select(x => new ControllerRecordsViewModel()
                    {
                        ControllerId = x.ControllerId,
                        ControllerName = x.ControllerName,
                        ControllerNameNepali = x.ControllerNameNepali,
                        Description = x.Description,
                    }).ToList();
                return list;
            }
        }

        public ControllerRecordsViewModel GetControllerRecordsByid(int? id)
        {
            using (var con = new PLANNINGEntities())
            {
                var records = con.Controller_Records.Where(x => x.ControllerId == id && x.IsDeleted == null)
                    .Select(x => new ControllerRecordsViewModel()
                    {
                        ControllerId = x.ControllerId,
                        ControllerName = x.ControllerName,
                        ControllerNameNepali = x.ControllerNameNepali,
                        Description = x.Description,
                    }).FirstOrDefault();
                return records;
            }
        }

        public bool InsertControllerRecords(ControllerRecordsViewModel model)
        {
            using (var con = new PLANNINGEntities())
            {
                Controller_Records controller = new Controller_Records
                {
                    ControllerName = model.ControllerName,
                    ControllerNameNepali = model.ControllerNameNepali,
                    Description = model.Description,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                };
                con.Controller_Records.Add(controller);
                int i = con.SaveChanges();
                if (i > 0)
                    return true;
            }
            return false;
        }

        public bool UpdateControllerRecords(ControllerRecordsViewModel model)
        {
            using (var con = new PLANNINGEntities())
            {
                var records = con.Controller_Records.Where(x => x.ControllerId == model.ControllerId).FirstOrDefault();
                if (records != null)
                {
                    records.ControllerName = model.ControllerName;
                    records.ControllerNameNepali = model.ControllerNameNepali;
                    records.Description = model.Description;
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

        public bool SoftDeleteControllerRecords(ControllerRecordsViewModel model)
        {
            using (var con = new PLANNINGEntities())
            {
                var records = con.Controller_Records.Where(x => x.ControllerId == model.ControllerId).FirstOrDefault();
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

        public int AutoInsertControllerRecords(string ControllerName)
        {
            using (var con = new PLANNINGEntities())
            {
                Controller_Records controller = new Controller_Records
                {
                    ControllerName = ControllerName,
                    CreatedDate = DateTime.Now,
                };
                con.Controller_Records.Add(controller);
                int i = con.SaveChanges();
                if (i > 0)
                    return controller.ControllerId;
            }
            return 0;
        }

        public bool CheckControllerAlreadyPresent(string controllerName)
        {
            using (var con = new PLANNINGEntities())
            {
                return con.Controller_Records.Any(x => x.ControllerName == controllerName);
            }
        }

        public int GetControllerIdByName(string controllerName)
        {
            using (var con = new PLANNINGEntities())
            {
                return con.Controller_Records.Where(x => x.ControllerName == controllerName).FirstOrDefault().ControllerId;
            }
        }
    }
}