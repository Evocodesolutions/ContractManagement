using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Areas.Admin.Providers.SetupProviders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Controllers.SetupControllers
{
    public class Organization_BankController : Controller
    {
        Organization_Bank_Provider pro = new Organization_Bank_Provider();
        // GET: Admin/Organization_Bank
        public ActionResult Index()
        {
            return View(pro.GetOrginationBankDetailsList());
        }

        public ActionResult CreateOrganizationBankDetails(int? id)
        {
            Orgination_Bank_DetailsViewModel model = new Orgination_Bank_DetailsViewModel();
            if (id != null)
            {
                model = pro.GetOrginationBankDetails(id);
            }
            else
            {
                model.Orgination_Bank_Id = 0;
            }
            return View(model);
        }

        [HttpPost]
        public ActionResult CreateOrganizationBankDetails(Orgination_Bank_DetailsViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            if (model.Orgination_Bank_Id > 0)
            {
                if (pro.UpdateOrginationBAnkDetails(model))
                {
                    TempData["SuccessMsg"] = "सफल भयो";
                }
                else
                {
                    TempData["Msg"] = "असफल भयो ";
                }
            }
            else
            {
                if (pro.InsertOrginationBAnkDetails(model))
                {
                    TempData["SuccessMsg"] = "सफल भयो";
                }
                else
                {
                    TempData["Msg"] = "असफल भयो ";
                }
            }
            return RedirectToAction("Index");
        }

        public ActionResult DeteteOrginationBankDetails(int id)
        {
            if (pro.SoftDeleteOrginationBankDetailsById(id))
            {
                TempData["SuccessMsg"] = "सफल भयो";
            }
            else
            {
                TempData["Msg"] = "असफल भयो ";
            }
            return RedirectToAction("Index");
        }
    }
}