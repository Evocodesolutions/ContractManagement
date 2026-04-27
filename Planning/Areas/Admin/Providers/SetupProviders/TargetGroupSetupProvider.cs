using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class TargetGroupSetupProvider
    {
        public bool InsertTargetGroupSetup(TargetGroupSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var TargetGroup_SetupEntity = new Target_Group_Setup()
                {
                    Target_Group_code = model.Target_Group_code,
                    Target_Group_Name_Nepali = model.Target_Group_Name_Nepali,
                    Target_Group_Name_English = model.Target_Group_Name_English,
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                };
                ent.Target_Group_Setup.Add(TargetGroup_SetupEntity);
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

        public List<TargetGroupSetupViewModel> TargetGroupSetupList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<TargetGroupSetupViewModel> TargetGroupSetup = ent.Target_Group_Setup.Select(x => new TargetGroupSetupViewModel()
                {
                    Target_Group_ID = x.Target_Group_ID,
                    Target_Group_code = x.Target_Group_code,
                    Target_Group_Name_English = x.Target_Group_Name_English,
                    Target_Group_Name_Nepali = x.Target_Group_Name_Nepali,
                    Status = x.Status,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                }).Where(x => x.DeletedDate == null).ToList();
                return TargetGroupSetup;
            }
        }

        public TargetGroupSetupViewModel GetTargetGroupSetup(int TargetGroupId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                TargetGroupSetupViewModel model = new TargetGroupSetupViewModel();
                var data = ent.Target_Group_Setup.Where(x => x.Target_Group_ID == TargetGroupId).Select(x => new TargetGroupSetupViewModel()
                {
                    Target_Group_ID = x.Target_Group_ID,
                    Target_Group_code = x.Target_Group_code,
                    Target_Group_Name_English = x.Target_Group_Name_English,
                    Target_Group_Name_Nepali = x.Target_Group_Name_Nepali,
                    Status = x.Status,
                }).SingleOrDefault();
                return data;
            }
        }

        public bool UpdateTargetGroupSetup(TargetGroupSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Target_Group_Setup.Where(x => x.Target_Group_ID == model.Target_Group_ID).SingleOrDefault();
                data.Target_Group_ID = model.Target_Group_ID;
                data.Target_Group_code = model.Target_Group_code;
                data.Target_Group_Name_English = model.Target_Group_Name_English;
                data.Target_Group_Name_Nepali = model.Target_Group_Name_Nepali;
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

        public bool DeleteTargetGroup(int TargetGroupId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                TargetGroupSetupViewModel model = new TargetGroupSetupViewModel();
                var data = ent.Target_Group_Setup.Where(x => x.Target_Group_ID == TargetGroupId).SingleOrDefault();
                data.Status = model.Status;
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