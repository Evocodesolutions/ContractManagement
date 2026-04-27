using Planning.Areas.Admin.Models.ContractManagementViewModel;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Providers.ContractManagementProvider
{
    public class EmployeeProvider
    {
        public List<EmployeeViewModel> GetAllEmployees()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return ent.Employees
                    .Select(x=> new EmployeeViewModel()
                    {
                        Id = x.Id,
                        Name = x.Name,
                        PostId = x.PostId,
                        Post = x.Post.Name,
                    }).ToList() ?? new List<EmployeeViewModel>();
            }
        }

        public EmployeeViewModel GetEmployeeById(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return ent.Employees.Where(x=> x.Id == id)
                     .Select(x => new EmployeeViewModel()
                     {
                         Id = x.Id,
                         Name = x.Name,
                         PostId = x.PostId,
                         Post = x.Post.Name,
                     }).FirstOrDefault() ?? new EmployeeViewModel();
            }
        }

        public bool InsertUpdate(EmployeeViewModel model)
        {
            try
            {
                using (PLANNINGEntities ent = new PLANNINGEntities())
                {
                    var data = ent.Employees.FirstOrDefault(x => x.Id == model.Id);
                    if (data != null)
                    {
                        data.Name = model.Name;
                        data.PostId = model.PostId;

                        ent.Entry(data).State = System.Data.Entity.EntityState.Modified;
                    }
                    else
                    {
                        var emp = new Employee()
                        {
                            Name = model.Name,
                            PostId = model.PostId,
                        };
                        ent.Employees.Add(emp);
                    }
                    ent.SaveChanges();
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}