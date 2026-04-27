using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;



namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class DistrictSetupProvider
    {
        public bool InsertDistrictSetup(DistrictSetupViewModel model)
        {
            //var user = Utility.CommonUtility.GetCurrentLoginUserId();
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var District_SetupEntity = new District_Setup()
                {
                    State_ID = model.State_ID,
                    District_Name_Nepali = model.District_Name_Nepali,
                    District_Name_English = model.District_Name_English,
                    District_Code = model.District_Code,
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    //CreatedBy = user.userId,
                    CreatedDate = DateTime.Now,
                };
                ent.District_Setup.Add(District_SetupEntity);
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
        public List<DistrictSetupViewModel> DistrictList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<DistrictSetupViewModel> District = ent.District_Setup.Select(x => new DistrictSetupViewModel()
                {
                    District_ID = x.District_ID,
                    State_ID = x.State_ID,
                    StateName = x.State_Setup.State_Name_Nepali,
                    District_Name_Nepali = x.District_Name_Nepali,
                    District_Name_English = x.District_Name_English,
                    District_Code = x.District_Code,
                    Status = x.Status ?? false,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                }).Where(x => x.DeletedDate == null).ToList();
                return District;
            }
        }
        public DistrictSetupViewModel GetDistrict(int DistrictId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                DistrictSetupViewModel model = new DistrictSetupViewModel();
                var data = ent.District_Setup.Where(x => x.District_ID == DistrictId).Select(x => new DistrictSetupViewModel()
                {
                    District_ID = x.District_ID,
                    State_ID = x.State_ID,
                    StateName = x.State_Setup.State_Name_Nepali,
                    District_Name_English = x.District_Name_English,
                    District_Name_Nepali = x.District_Name_Nepali,
                    District_Code = x.District_Code,
                    Status = x.Status ?? false,
                }).SingleOrDefault();
                return data;
            }
        }
        public bool UpdateDistrict(DistrictSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.District_Setup.Where(x => x.District_ID == model.District_ID).SingleOrDefault();
                data.District_ID = model.District_ID;
                data.State_ID = model.State_ID;
                data.District_Name_Nepali = model.District_Name_Nepali;
                data.District_Name_English = model.District_Name_English;
                data.District_Code = model.District_Code;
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
        public bool DeleteDistrict(int DistrictId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                DistrictSetupViewModel model = new DistrictSetupViewModel();
                var data = ent.District_Setup.Where(x => x.District_ID == DistrictId).SingleOrDefault();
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