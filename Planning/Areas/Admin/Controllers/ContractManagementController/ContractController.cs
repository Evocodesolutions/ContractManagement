using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Web;
using System.Web.Mvc;
using Planning.Areas.Admin.Models;
using Planning.Areas.Admin.Models.AnuSuchiViewModel;
using Planning.Areas.Admin.Models.BudgetEntryViewModel;
using Planning.Areas.Admin.Models.ContractManagementViewModel;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Areas.Admin.Providers.ContractManagementProvider;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Controllers
{
    public class ContractController : Controller
    {
        ContractProvider pro = new ContractProvider();

        public ActionResult ContractIndex(int? fiscalyearid, int? yojanaid, string fromdate, string todate, int? Page)
        {
            int Paged = (Page ?? 0) <= 0 ? 1 : Page.Value;
            ContractViewModel model = new ContractViewModel();
            model.Pager.CurrentPage = Paged;
            model.Pager.PageSize = 10;
            model.ContractList = pro.GetContractList();
            if (fiscalyearid != null)
            {
                model.ContractList = model.ContractList.Where(x => x.FiscalYearId == fiscalyearid).ToList();
            }
            if (yojanaid != null)
            {
                model.ContractList = model.ContractList.Where(x => x.ProjectId == yojanaid).ToList();
            }


            //if (budgectId != null)
            //{
            //    model.BudgetEntryViewModelList = model.BudgetEntryViewModelList.Where(x => x.Budget_Id == budgectId).ToList();

            //}
            //if (Chalu_Punji != null)
            //{
            //    model.BudgetEntryViewModelList = model.BudgetEntryViewModelList.Where(x => x.Chalu_Punji == Chalu_Punji).ToList();
            //}
            //model.Pager.TotalItems = model.ContractList.Count();
            //model.MilestoneList = model.MilestoneList.Skip((Paged - 1) * 10).Take(10).ToList();
            return View(model);
        }

        public ActionResult Create(int? id)
        {
            ViewBag.id = id;
            var model = pro.GetContractById(id ?? 0) ?? new ContractTab1ViewModel();
            return View(model);
        }

        [HttpPost]
        public ActionResult Create(ContractTab1ViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (pro.InsertUpdateContract(model) > 0)
                {
                    return RedirectToAction("ContractIndex");
                }
            }
            return View(model);
        }

        public ActionResult GetEmployeeList(int id)
        {
            return Json(Utility.CommonUtility.GetAllEmployeeList(id), JsonRequestBehavior.AllowGet);
        }

        public ActionResult ThapDates(int id)
        {
            ViewBag.ContractId = id;
            return View(pro.GetThapDateListByContractId(id));
        }
        
        public ActionResult InsertThapDate(int id, int contractId)
        {
            return View(pro.GetThapDateById(id, contractId));
        }

        [HttpPost]
        public ActionResult InsertThapDate(ContractThapDateViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (pro.InsertUpdateThapDate(model))
                {
                    return RedirectToAction("ThapDates", new { id = model.ContractId });
                }
            }
            return View(model);
        }

        public ActionResult InsertThapDateAjax(int ContractId, string ThapDate, DateTime ThapDateEng, string Remarks)
        {
            var model = new ContractThapDateViewModel()
            {
                ContractId = ContractId,
                ThapDate = ThapDate,
                ThapDateEng = ThapDateEng,
                Remarks = Remarks,
                IsCompleted = true
            };
            return Json(pro.InsertUpdateThapDate(model), JsonRequestBehavior.AllowGet);
        }

        public ActionResult Variations(int id)
        {
            ViewBag.ContractId = id;
            return View(pro.GetAllVariationListByContractId(id));
        }
        
        public ActionResult InsertVariation(int id, int contractId)
        {
            return View(pro.GetVariationById(id, contractId));
        }

        [HttpPost]
        public ActionResult InsertVariation(VariationDetailViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (pro.InsertUpdateVariation(model))
                {
                    return RedirectToAction("Variations", new { id = model.ContractId });
                }
            }
            return View(model);
        }

        public ActionResult ContractDocs(int id)
        {
            ViewBag.ContractId = id;
            return View(pro.GetAllDocsByContractId(id));
        }
        public ActionResult InsertContractDocs(int id, int contractId)
        {
            return View(pro.GetDocsById(id, contractId));
        }

        [HttpPost]
        public ActionResult InsertContractDocs(ContractDocViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (pro.InsertUpdateDocs(model))
                {
                    return RedirectToAction("ContractDocs", new { id = model.ContractId });
                }
            }
            return View(model);
        }

        public ActionResult ContractDetails(int id)
        {
            return View(pro.ContractDetailsById(id));
        }

        public ActionResult ContractBhukataniReportByType(int id, int typeId)
        {
            ViewBag.TypeId = typeId;
            return View(pro.ContractDetailsById(id));
        }

        public ActionResult ContractReport(int id)
        {
            return View(pro.ContractDetailsById(id));
        }

        public ActionResult ContractReporttwo(int id)
        {
            return View(pro.ContractDetailsById(id));
        }

        public ActionResult NirmanSellBookLog(int id)
        {
            return View(pro.ContractDetailsById(id));
        }

        public ActionResult BankJamanatAbhilakhan(int id)
        {
            return View(pro.ContractDetailsById(id));
        }

        public ActionResult AayojanaGatAvilakhan(int id)
        {
            return View(pro.ContractDetailsById(id));
        }
        public ActionResult KharidSambandhi(int id)
        {
            return View(pro.ContractDetailsById(id));
        }
        public ActionResult BisheshagyaSamuhaGathan(int id)
        {
            return View(pro.ContractDetailsById(id));
        }
        public ActionResult SamjhautaGarnaAune(int id)
        {
            return View(pro.ContractDetailsById(id));
        }
        public ActionResult KaryadeshDiyeko(int id)
        {
            return View(pro.ContractDetailsById(id));
        }
        public ActionResult YojanaSamjhautaGarne(int id)
        {
            return View(pro.ContractDetailsById(id));
        }
        public ActionResult VhiOhGarnaSambandhit(int id)
        {
            return View(pro.ContractDetailsById(id));
        }
        public ActionResult DharautiRakamFirta(int id)
        {
            return View(pro.ContractDetailsById(id));
        }
        public ActionResult AgrimPeshKhiJamanatFukuwa(int id)
        {
            return View(pro.ContractDetailsById(id));
        }
        public ActionResult MyadThapGarne(int id)
        {
            return View(pro.ContractDetailsById(id));
        }
        public ActionResult MyadThapGariyeko(int id)
        {
            return View(pro.ContractDetailsById(id));
        }
        public ActionResult AntimBhuktani(int id)
        {
            return View(pro.ContractDetailsById(id));
        }













        #region test

        //[HttpPost]
        //public ActionResult TabOnePartialView(ContractTab1ViewModel model)
        //{
        //    var status = false;
        //    if (ModelState.IsValid)
        //    {
        //        int resId = pro.InsertUpdateContract(model);
        //        status = resId > 0;
        //        return Json(new { status, data = resId, msg = status ? "Data Save Successfully" : "Please try again" }, JsonRequestBehavior.AllowGet);
        //    }
        //    return Json(new { status, msg = "Model not valid Please Enter valid Data" }, JsonRequestBehavior.AllowGet);
        //}

        //public ActionResult BankPartial(int contractId)
        //{
        //    return PartialView("_BankPartial", pro.GetContractBankUpdateData(contractId) ?? new ContractBankViewModel());
        //}

        //public ActionResult BankGuarantee1(int contractId)
        //{
        //    return PartialView("_BankGuarantee1", new BankGuaranteeViewModel());
        //}

        //[HttpPost]
        //public ActionResult BankGuarantee(ContractBankViewModel model)
        //{
        //    var status = false;
        //    var tab = "tab2";
        //    if (ModelState.IsValid)
        //    {
        //        status = pro.InsertUpdateContractBank(model);
        //        tab = status ? "tab3" : tab;
        //    }
        //    TempData["status"] = status;
        //    TempData["redirectFrom"] = tab;
        //    return RedirectToAction("Create");
        //}

        //public ActionResult MileStonePartial(int contractId)
        //{
        //    return PartialView("_MileStonePartial", pro.GetContractMilestoneUpdateData(contractId) ?? new ContractMilestoneViewModel());
        //}
        //public ActionResult Milestone(int contractId)
        //{
        //    return PartialView("_Milestone", new MilestoneViewModel() { ContractId = contractId });
        //}

        //[HttpPost]
        //public ActionResult Milestone(ContractMilestoneViewModel model)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        var data = pro.InsertUpdateContractMilestone(model);
        //        if (data)
        //        {
        //            return RedirectToAction("ContractIndex");
        //        }
        //    }
        //    TempData["status"] = false;
        //    TempData["redirectFrom"] = "tab3";
        //    return RedirectToAction("Create", new { id = model.MilestoneList.Select(x => x.ContractId).FirstOrDefault() });
        //} 
        #endregion

    }
}