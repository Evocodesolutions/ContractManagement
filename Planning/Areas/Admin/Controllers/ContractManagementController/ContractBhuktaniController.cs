using Planning.Areas.Admin.Models.ContractManagementViewModel;
using Planning.Areas.Admin.Models.NewSetupViewModel;
using Planning.Areas.Admin.Providers.ContractManagementProvider;
using Planning.Areas.Admin.Providers.NewSetupProvider;
using Planning.Areas.Admin.Providers.SetupProviders;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Controllers.ContractManagementController
{

    public class ContractBhuktaniController : Controller
    {
        ContractBhuktaniProvider pro = new ContractBhuktaniProvider();

        public ActionResult Index(int contractId = 0)
        {
            ViewBag.ContractId = contractId;
            return View(pro.GetBhuktaniListByContract(contractId));
        }

        public ActionResult CreateBhuktani(int? id, int contractId)
        {
            ViewBag.ContractId = contractId;
            return View(pro.GetBhuktaniId(id ?? 0, contractId));
        }
        [HttpPost]
        public ActionResult CreateBhuktani(ContractBhuktaniViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            else
            {
                var i = pro.InsertUpdate(model);
                if (i)
                    return RedirectToAction("Index", new { ContractId = model.ContractId });
                else
                    return View(model);
            }
        }

        public ActionResult PartialBhuktaniTax()
        {
            return PartialView("_PartialBhuktaniTax", new BhuktaniTaxDeductionViewModel());
        }

        public ActionResult BhuktaniDetails(int id)
        {
            ContractBhuktaniViewModel model = new ContractBhuktaniViewModel();
            model = pro.GetBhuktaniId(id, 0);
            //var data = pro.GetBhuktaniListByContract(id);
            return View("BhuktaniDetails", model);
        }
        public ActionResult Delete(int id)
        {
            //var i = pro.Delete(id);
            //if (i)
            //{
            //    TempData["SuccessMsg"] = "Success";

            //}
            //else
            //{
            //    TempData["SuccessMsg"] = "Delete Unsuccess";
            //}
            return RedirectToAction("Index");
        }

        public ActionResult GetKarkatiValueById(int id)
        {
            return Json(pro.GetKarkatiValueById(id), JsonRequestBehavior.AllowGet);
        }

    }
}