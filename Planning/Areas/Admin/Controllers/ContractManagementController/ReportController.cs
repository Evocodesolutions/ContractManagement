using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using Planning.Areas.Admin.Models;
using Planning.Areas.Admin.Models.ContractManagementViewModel;
using Planning.Areas.Admin.Providers.ContractManagementProvider;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Controllers.ContractManagementController
{
    public class ReportController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        ContractProvider pro = new ContractProvider();
        ContractBhuktani paypro = new ContractBhuktani();

        public ActionResult ReportIndex(int? FiscalYearId, int? DistrictId, int? StateId, int? YojanaId)
        {
          
            ContractViewModel model = new ContractViewModel();
            if(FiscalYearId != null || DistrictId !=null || StateId != null || YojanaId !=null) 
            model.ContractList = pro.GetContractList().Where(x=>x.FiscalYearId==FiscalYearId || x.StateId==StateId || x.DistrictId==DistrictId || x.ProjectId==YojanaId).ToList();
            else
            model.ContractList = pro.GetContractList();
            return View(model);

        }
        //for Samjhauta Report
        public ActionResult ContractReport(int id)
        {
            ReportViewModel model = new ReportViewModel();
            model  = pro.GetContractReportById(id);
            return View(model);
        }
    }
}
