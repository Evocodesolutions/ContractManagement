using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Planning.Areas.Admin.Models.ContractManagementViewModel;
using Planning.Areas.Admin.Providers.ContractManagementProvider;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Controllers.ContractManagementController
{

    public class InsuranceController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        InsuranceProvider pro = new InsuranceProvider();
        public ActionResult Index(int? ContractId)
        {
            InsuranceViewModel model = new InsuranceViewModel();
            model.InsuranceList = pro.GetInsuranceById(ContractId ?? 0);
            model.ContractId = ContractId;
            return View(model);
        }

        public ActionResult Create(int? id, int? contractId)
        {
            InsuranceViewModel model = new InsuranceViewModel();
            model.ContractId = contractId;
            if (id > 0)
            {
                model = pro.GetInsuranceId(id ?? 0);
            }

            return View(model);
        }
        [HttpPost]
        public ActionResult Create(InsuranceViewModel model)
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
        public ActionResult Details(int id)
        {
            InsuranceViewModel model = new InsuranceViewModel();
            model = pro.GetInsuranceId(id);

            return View("Details", model);
        }
        public ActionResult Delete(int id)
        {
            var i = pro.Delete(id);
            if (i)
            {
                TempData["SuccessMsg"] = "Success";

            }
            else
            {
                TempData["SuccessMsg"] = "Delete Unsuccess";
            }
            return RedirectToAction("Index");
        }
        //useless
        public ActionResult IndexDharauti(int? ContractId)
        {
            InsuranceViewModel model = new InsuranceViewModel();
            model.InsuranceList = pro.GetInsuranceById(ContractId ?? 0);
            model.ContractId = ContractId;
            return View(model);
        }

    }
}