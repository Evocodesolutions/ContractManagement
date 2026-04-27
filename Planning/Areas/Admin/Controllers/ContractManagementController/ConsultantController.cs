using Planning.Areas.Admin.Models.ContractManagementViewModel;
using Planning.Areas.Admin.Models.NewSetupViewModel;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Areas.Admin.Providers.ContractManagementProvider;
using Planning.Areas.Admin.Providers.SetupProviders;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Controllers.ContractManagementController
{
    public class ConsultantController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        ConsultantProvider pro = new ConsultantProvider();

        public ActionResult Index(int? Page)
        {
            int Paged = (Page ?? 0) <= 0 ? 1 : Page.Value;
            ConsultantViewModel model = new ConsultantViewModel();
            model.ConsultantList = pro.GetConsultantList();
            model.Pager.CurrentPage = Paged;
            model.Pager.PageSize = 10;
            return View(model);
        }
     
        public ActionResult CreateConsultant(int? id)
        {
            ConsultantViewModel model = new ConsultantViewModel();
            if (id > 0)
            {
                model = pro.GetConsultantById(id ?? 0);
            }

            return View(model);
        }
        [HttpPost]
        public ActionResult CreateConsultant(ConsultantViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Msg"] = "बोलपत्र दाता सुरछित हुन सकेन! कृपया पु:न प्रयास गर्नुहोस। ";
                return View(model);
            }
            else
            {
                var i = pro.InsertUpdate(model);
                TempData["Msg"] = "निर्माण ब्यबसायी सुरक्क्षित भयो";
                return RedirectToAction("Index");
            }
        }
		public ActionResult JVCreate()
		{
			ConsultantViewModel model = new ConsultantViewModel();
			return PartialView("_AddJV", model);
		}
        public ActionResult Details(int id)
        {
            ConsultantViewModel model = new ConsultantViewModel();
            model = pro.GetConsultantById(id);
            return View("Details", model );
        }
	}
}