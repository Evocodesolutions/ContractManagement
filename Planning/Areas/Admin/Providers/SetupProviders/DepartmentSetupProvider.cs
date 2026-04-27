using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class DepartmentSetupProvider
    {
        public bool InsertDepartmentSetup(DepartmentSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var Department_SetupEntity = new Department_Setup()
                {
                    Department_Name_English = model.Department_Name_English,
                    Department_Name_Nepali = model.Department_Name_Nepali,
                    Department_Code = model.Department_Code,
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                };
                ent.Department_Setup.Add(Department_SetupEntity);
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

        public List<DepartmentSetupViewModel> DepartmentList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<DepartmentSetupViewModel> Department = ent.Department_Setup.Select(x => new DepartmentSetupViewModel()
                {
                    Department_ID = x.Department_ID,
                    Department_Name_English = x.Department_Name_English,
                    Department_Name_Nepali = x.Department_Name_Nepali,
                    Department_Code = x.Department_Code,
                    Status = x.Status ?? false,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                }).Where(x => x.DeletedDate == null && x.Status==true).ToList();
                return Department;
            }
        }

        public DepartmentSetupViewModel GetDepartment(int DepartmentId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                DepartmentSetupViewModel model = new DepartmentSetupViewModel();
                var data = ent.Department_Setup.Where(x => x.Department_ID == DepartmentId).Select(x => new DepartmentSetupViewModel()
                {
                    Department_ID = x.Department_ID,
                    Department_Name_English = x.Department_Name_English,
                    Department_Name_Nepali = x.Department_Name_Nepali,
                    Department_Code = x.Department_Code,
                    Status = x.Status ?? false,
                }).SingleOrDefault();
                return data;
            }
        }

        public bool UpdateDepartment(DepartmentSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Department_Setup.Where(x => x.Department_ID == model.Department_ID).SingleOrDefault();
                data.Department_ID = model.Department_ID;
                data.Department_Name_English = model.Department_Name_English;
                data.Department_Name_Nepali = model.Department_Name_Nepali;
                data.Department_Code = model.Department_Code;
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

        public bool DeleteDepartment(int DepartmentId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                DepartmentSetupViewModel model = new DepartmentSetupViewModel();
                var data = ent.Department_Setup.Where(x => x.Department_ID == DepartmentId).SingleOrDefault();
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