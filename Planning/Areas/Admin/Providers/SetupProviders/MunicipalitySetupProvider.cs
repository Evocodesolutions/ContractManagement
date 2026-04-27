using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class MunicipalitySetupProvider
    {
        public bool InsertMunicipality(MunicipalitySetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var Municipality_SetupEntity = new Municipality_Setup()
                {
                    State_ID = model.State_ID,
                    District_ID = model.District_ID,
                    Municipality_Name_Nepali = model.Municipality_Name_Nepali,
                    Municipality_Name_English = model.Municipality_Name_English,
                    Municipality_Type = model.Municipality_Type,
                    Status = true,
                    isActive=true,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                };
                ent.Municipality_Setup.Add(Municipality_SetupEntity);
                int i = ent.SaveChanges();

                try
                {
                    int? intmaxMunId = ent.Municipality_Setup.Max(u => (int?)u.Municipality_ID);

                    var listmun = ent.Municipality_Setup.Where(x => x.Municipality_ID != intmaxMunId).ToList();

                    foreach (var item in listmun)
                    {
                        item.isActive = false;
                        ent.SaveChanges();
                    }

                }
                catch (Exception)
                {

                    throw;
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

        public List<MunicipalitySetupViewModel> MunicipalityList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<MunicipalitySetupViewModel> Municipality = ent.Municipality_Setup.Select(x => new MunicipalitySetupViewModel()
                {
                    Municipality_ID = x.Municipality_ID,
                    State_ID = x.State_ID,
                    District_ID = x.District_ID,
                    StateName = x.State_Setup.State_Name_Nepali,
                    DistrictName = x.District_Setup.District_Name_Nepali,
                    Municipality_Name_Nepali = x.Municipality_Name_Nepali,
                    Municipality_Name_English = x.Municipality_Name_English,
                    Municipality_Type = x.Municipality_Type,
                    Status = x.Status ?? false,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                }).Where(x => x.DeletedDate == null).ToList();
                return Municipality;
            }
        }

        public MunicipalitySetupViewModel GetMunicipality(int MunicipalityId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                MunicipalitySetupViewModel model = new MunicipalitySetupViewModel();
                var data = ent.Municipality_Setup.Where(x => x.Municipality_ID == MunicipalityId).Select(x => new MunicipalitySetupViewModel()
                {
                    Municipality_ID = x.Municipality_ID,
                    State_ID = x.State_ID,
                    District_ID = x.District_ID,
                    StateName = x.State_Setup.State_Name_Nepali,
                    DistrictName = x.District_Setup.District_Name_Nepali,
                    Municipality_Name_Nepali = x.Municipality_Name_Nepali,
                    Municipality_Name_English = x.Municipality_Name_English,
                    Municipality_Type = x.Municipality_Type,
                    Status = x.Status ?? false,
                    isActive=x.isActive??false,
                }).SingleOrDefault();
                return data;
            }
        }

        public bool UpdateMunicipality(MunicipalitySetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Municipality_Setup.Where(x => x.Municipality_ID == model.Municipality_ID).SingleOrDefault();
                data.Municipality_ID = model.Municipality_ID;
                data.State_ID = model.State_ID;
                data.District_ID = model.District_ID;
                data.Municipality_Name_Nepali = model.Municipality_Name_Nepali;
                data.Municipality_Name_English = model.Municipality_Name_English;
                data.Municipality_Type = model.Municipality_Type;
                data.Status = model.Status;
                data.UpdatedBy = model.UpdatedBy;
                data.UpdatedDate = DateTime.Now;
                data.isActive = model.isActive;
                int i = ent.SaveChanges();
                try
                {
                    // int? intmaxMunId = ent.Municipality_Setup.Max(u => (int?)u.Municipality_ID);
                    if (model.isActive==true)
                    {
                        var listmun = ent.Municipality_Setup.Where(x => x.Municipality_ID != model.Municipality_ID).ToList();

                        foreach (var item in listmun)
                        {
                            item.isActive = false;
                            ent.SaveChanges();
                        }
                    }
                   

                }
                catch (Exception)
                {

                    throw;
                }


                if (i > 0)
                    return true;
                else
                    return false;
            }
        }

        public bool DeleteMunicipality(int MunicipalityId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                DepartmentUnitSetupViewModel model = new DepartmentUnitSetupViewModel();
                var data = ent.Municipality_Setup.Where(x => x.Municipality_ID == MunicipalityId).SingleOrDefault();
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