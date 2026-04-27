using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class DepartmentUnitSetupProvider
    {
        public bool InsertDepartmentUnitSetup(DepartmentUnitSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var Department_Unit_SetupEntity = new Department_Unit_Setup()
                {
                    Department_ID = model.Department_ID,
                    Unit_Name_Nepali = model.Unit_Name_Nepali,
                    Unit_Name_English = model.Unit_Name_English,
                    Unit_code = model.Unit_code,
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                };
                ent.Department_Unit_Setup.Add(Department_Unit_SetupEntity);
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

        public List<DepartmentUnitSetupViewModel> DepartmentUnitList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<DepartmentUnitSetupViewModel> DepartmentUnit = ent.Department_Unit_Setup.Select(x => new DepartmentUnitSetupViewModel()
                {
                    Unit_ID = x.Unit_ID,
                    Department_ID = x.Department_ID,
                    DepartmentName = x.Department_Setup.Department_Name_Nepali,
                    Unit_Name_Nepali = x.Unit_Name_Nepali,
                    Unit_Name_English = x.Unit_Name_English,
                    Unit_code = x.Unit_code,
                    Status = x.Status,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                }).Where(x => x.DeletedDate == null).ToList();
                return DepartmentUnit;
            }
        }

        public DepartmentUnitSetupViewModel GetDepartmentUnit(int DepartmentUnitId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                DepartmentUnitSetupViewModel model = new DepartmentUnitSetupViewModel();
                var data = ent.Department_Unit_Setup.Where(x => x.Unit_ID == DepartmentUnitId).Select(x => new DepartmentUnitSetupViewModel()
                {
                    Unit_ID = x.Unit_ID,
                    Department_ID = x.Department_ID,
                    Unit_Name_Nepali = x.Unit_Name_Nepali,
                    Unit_Name_English = x.Unit_Name_English,
                    Unit_code = x.Unit_code,
                    Status = x.Status,
                }).SingleOrDefault();
                return data;
            }
        }

        public bool UpdateDepartmentUnit(DepartmentUnitSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Department_Unit_Setup.Where(x => x.Unit_ID == model.Unit_ID).SingleOrDefault();
                data.Unit_ID = model.Unit_ID;
                data.Department_ID = model.Department_ID;
                data.Unit_Name_Nepali = model.Unit_Name_Nepali;
                data.Unit_Name_English = model.Unit_Name_English;
                data.Unit_code = model.Unit_code;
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

        public bool DeleteDepartmentUnit(int DepartmentUnitId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                DepartmentUnitSetupViewModel model = new DepartmentUnitSetupViewModel();
                var data = ent.Department_Unit_Setup.Where(x => x.Unit_ID == DepartmentUnitId).SingleOrDefault();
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