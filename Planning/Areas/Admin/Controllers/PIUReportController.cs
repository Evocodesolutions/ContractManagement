using Planning.Areas.Admin.Models;
using Planning.Areas.Admin.Providers;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Controllers
{
    public class PIUReportController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        PIU_PUDBCProvider pro = new PIU_PUDBCProvider();
        // GET: Admin/PIUReport
        public ActionResult Index()
        {
            return View();
        }

      //  public ActionResult Report(int? FiscalYearRecordId, int?OfficeId, int? BudgetUpasirshakId)
        public ActionResult Report(PIU_PUDBCViewModel m)
        {
            PIU_PUDBCViewModel model= new PIU_PUDBCViewModel();
            if(m.FiscalYearRecordId>0 || m.OfficeId>0 || m.BudgetUpasirshakId>0) 
            {
                model.list = pro.Report(m.FiscalYearRecordId, m.OfficeId, m.BudgetUpasirshakId);
                foreach(var item in model.list)
                {
                    if (item.ChaluOrPunjigat == 1)
                    {
                        model.karyaKaramlist = item.karyaKaramlist;
                    }
                    else if(item.ChaluOrPunjigat==2)
                    {
                        model.karmgatlist= item.karmgatlist;
                    }
                }
                return View(model);
            }
            else
            {
                return View(model);
            }
           
        }
    }
}