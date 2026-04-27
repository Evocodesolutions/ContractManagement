using Planning.Areas.Admin.Models.ContractManagementViewModel;
using Planning.Areas.Admin.Providers.ContractManagementProvider;
using Planning.Planning.Entities;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Controllers.ContractManagementController
{
    public class EmployeeController : Controller
    {
        EmployeeProvider pro = new EmployeeProvider();
        // GET: Admin/Employee
        public ActionResult List()
        {
            return View(pro.GetAllEmployees());
        }

        public ActionResult Create(int id = 0)
        {
            return View(pro.GetEmployeeById(id));
        }
        [HttpPost]
        public ActionResult Create(EmployeeViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (pro.InsertUpdate(model))
                {
                    return RedirectToAction("List");
                }
            }
            return View(model);
        }

    }
}