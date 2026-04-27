using Planning.Areas.Admin.Models.NewSetupViewModel;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Areas.Admin.Providers.NewSetupProvider;
using Planning.Areas.Admin.Providers.ContractManagementProvider;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Planning.Areas.Admin.Models.ContractManagementViewModel;

namespace Planning.Areas.Admin.Controllers.ContractManagementController
{
    public class BankGuaranteeController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        BankGuaranteeProvider pro = new BankGuaranteeProvider();
        // GET: Admin/BankGuarantee
        public ActionResult List(int? Page)
        {
            int Paged = (Page ?? 0) <= 0 ? 1 : Page.Value;
            return View(pro.Bank_guarantee_List());
        }
        public ActionResult Create(int? id)
        {
            return View(pro.GetBankGuaranteeById(id ?? 0));
        }

        [HttpPost]
        public ActionResult Create(BankGuaranteeViewModel model)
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

        public ActionResult Detail(int id)
        {
            return View(pro.GetBankGuaranteeById(id));
        }

        public ActionResult PartialThapDate()
        {
            return PartialView("_PartialThapDate", new BankGuaranteeViewModel());
        }
                
        public ActionResult GetConsultantListForBankGuarentee(int yojanaId, int id)
        {
            return Json(Utility.CommonUtility.GetConsultantListForBankGuarentee(yojanaId, id), JsonRequestBehavior.AllowGet);
        }


    }
}