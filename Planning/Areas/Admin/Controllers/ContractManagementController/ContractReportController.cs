using Planning.Areas.Admin.Models.ContractManagementViewModel;
using Planning.Areas.Admin.Providers.ContractManagementProvider;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Controllers.ContractManagementController
{
    public class ContractReportController : Controller
    {
        ContractProvider pro = new ContractProvider();
        // GET: Admin/ContractReport
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult FindReport(int id, string actionName)
        {
            return PartialView(actionName, pro.ContractDetailsById(id));
        }

        public ActionResult ContractReport(int id)
        {
            return PartialView("ContractReport", pro.ContractDetailsById(id));
        }

        public ActionResult Bodharth(int id, string reportName)
        {
            return PartialView("_Bodharth", pro.GetBodharthByYojanOrReportName(id, reportName));
        }
        
        public ActionResult BodharthDataOnly(int id, string reportName)
        {
            return Json(pro.GetBodharthByYojanOrReportName(id, reportName), JsonRequestBehavior.AllowGet);
        }

        public ActionResult PartialBodharth()
        {
            return PartialView("_PartialBodharth", new BodharthForReportViewModel());
        }
        [HttpPost]
        public ActionResult Bodharth(BodharthForReportListViewModel model)
        {
            return Json(pro.InsertUpdateBodharthByYojanOrReportName(model), JsonRequestBehavior.AllowGet);
        }
        public ActionResult RemoveBodharth(int id)
        {
            return Json(pro.RemoveBodharth(id), JsonRequestBehavior.AllowGet);
        }

    }
}