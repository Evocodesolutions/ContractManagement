using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Planning.Areas.Admin.Models.AnuSuchiViewModel;
using Planning.Areas.Admin.Providers.AnuSuchiProvider;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Controllers.AnuSuchiController
{
    public class AnuSuchiController : Controller
    {
        AnuSuchiProvider pro = new AnuSuchiProvider();
        // GET: Admin/AnuSuchi
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Anusuchi8(int fiscalYearId)
        {
            Planning_Entry model = new Planning_Entry();
            model = pro.GetAnuSuchi8(fiscalYearId);
            return View(model);
        }

        public ActionResult Anusuchi1(int fiscalYearId)
        {
            AnuSuchiViewModel model= new AnuSuchiViewModel();
            model.OdaAnuSuchiViewModelList = pro.GetAnusuchi1List(fiscalYearId).Where(x=>x.PlanningEntryType=="O").ToList();
            model.AnuSuchiViewModelListByWard = pro.GetAnusuchi1WardList(fiscalYearId).Where(x => x.PlanningEntryType == "O").GroupBy(x=>x.WardId).Select(g=>g.FirstOrDefault()).ToList();
            model.Fiscal_Year = model.OdaAnuSuchiViewModelList.Select(x => x.Fiscal_Year).FirstOrDefault();
            model.OrganizationHeaderContentList = pro.GetOrganizationHeaderList();
            model.Organization_Name = model.OrganizationHeaderContentList.Select(x => x.Organization_Name).FirstOrDefault();
            model.RunningFiscalYear = Utility.CommonUtility.GetFiscalYearById(fiscalYearId);
            return View(model);
        }


        public ActionResult Anusuchi2(int fiscalYearId)
        {
            AnuSuchiViewModel model = new AnuSuchiViewModel();
            model.NagarAnuSuchiViewModelList = pro.GetAnusuchi2List(fiscalYearId).Where(x => x.PlanningEntryType == "N").Distinct().ToList();
            //model.AnuSuchiViewModelListByWard = pro.GetAnusuchi1WardList(fiscalYearId).Where(x => x.PlanningEntryType == "N").GroupBy(x => x.WardId).Select(g => g.FirstOrDefault()).ToList();
            model.Fiscal_Year = model.NagarAnuSuchiViewModelList.Select(x => x.Fiscal_Year).FirstOrDefault();

            model.AnuSuchiViewModelListByWorkArea = pro.GetAnusuchi2List(fiscalYearId).Where(x => x.PlanningEntryType == "N").GroupBy(x => x.WorkArea).Select(g => g.FirstOrDefault()).ToList();
            model.AnuSuchiViewModelListByPlanningName = pro.GetAnusuchi2List(fiscalYearId).Where(x => x.PlanningEntryType == "N").GroupBy(x => x.Planning_Name).Select(g => g.FirstOrDefault()).ToList();

            model.AnuSuchiViewModelListByChaluPunji = pro.GetAnusuchi2List(fiscalYearId).Where(x => x.PlanningEntryType == "N").GroupBy(x => x.Chalu_Punji).Select(g => g.FirstOrDefault()).ToList();
            model.PlanningEntryIdList = pro.GetAnusuchi2List(fiscalYearId).Where(x => x.PlanningEntryType == "N").GroupBy(x => x.Planning_Entry_Id).Select(g => g.FirstOrDefault()).ToList();

            model.NagarAnuSuchiBudgetViewModelList = pro.GetAnusuchi2BudgetList(fiscalYearId).Where(x => x.PlanningEntryType == "N").Distinct().ToList();
            //model.First_Kista = model.NagarAnuSuchiBudgetViewModelList.Where(x => x.Kista_Kram == "पहिलो").Select(x => x.Kista_Rakam).FirstOrDefault();
            //model.Second_Kista = model.NagarAnuSuchiBudgetViewModelList.Where(x => x.Kista_Kram == "दोश्राे").Select(x => x.Kista_Rakam).FirstOrDefault();
            //model.Third_Kista = model.NagarAnuSuchiBudgetViewModelList.Where(x => x.Kista_Kram == "तेश्रो").Select(x => x.Kista_Rakam).FirstOrDefault();
            model.OrganizationHeaderContentList = pro.GetOrganizationHeaderList();
            model.Organization_Name = model.OrganizationHeaderContentList.Select(x => x.Organization_Name).FirstOrDefault();
            model.RunningFiscalYear = Utility.CommonUtility.GetFiscalYearById(fiscalYearId);
            return View(model);
        }


        public ActionResult Anusuchi2New(int? fiscalYearId, int? budgetid,int? subbudgetid  )
        {
            AnuSuchiViewModel model = new AnuSuchiViewModel();
            ViewBag.fischalyear = Utility.CommonUtility.GetCurrentFiscalYearId();

            model.SubbudgetList = pro.GetAnusuchi2NewList("N");

          //  model.SubbudgetList = model.SubbudgetList.Where(x => x.PlanningEntryType == "N").ToList();
            if (fiscalYearId != null)
            {
                ViewBag.fischalyear = fiscalYearId ?? 0;
                model.SubbudgetList = model.SubbudgetList.Where(x => x.Fiscal_Year_Record_Id == fiscalYearId).ToList();
            }
            if (budgetid != null)
            {
                model.SubbudgetList = model.SubbudgetList.Where(x => x.budgetid == budgetid).ToList();
            }
            if (subbudgetid != null)
            {
                model.SubbudgetList = model.SubbudgetList.Where(x => x.SubBudgetId == subbudgetid).ToList();
            }
            return View(model);
        }

        public ActionResult Anusuchi1New(int? fiscalYearId, int? budgetid, int? subbudgetid)
        {
            AnuSuchiViewModel model = new AnuSuchiViewModel();
            ViewBag.fischalyear = Utility.CommonUtility.GetCurrentFiscalYearId();

            model.SubbudgetList = pro.GetAnusuchi2NewList("O");

            //  model.SubbudgetList = model.SubbudgetList.Where(x => x.PlanningEntryType == "N").ToList();
            if (fiscalYearId != null)
            {
                ViewBag.fischalyear = fiscalYearId ?? 0;
                model.SubbudgetList = model.SubbudgetList.Where(x => x.Fiscal_Year_Record_Id == fiscalYearId).ToList();
            }
            if (budgetid != null)
            {
                model.SubbudgetList = model.SubbudgetList.Where(x => x.budgetid == budgetid).ToList();
            }
            if (subbudgetid != null)
            {
                model.SubbudgetList = model.SubbudgetList.Where(x => x.SubBudgetId == subbudgetid).ToList();
            }
            return View(model);
        }

        public ActionResult Anusuchi2ForAllNew(int? fiscalyearid, int? WorkArea_Id, int? planningId, string PlaningEntrytypeID, bool? isapproved ,int? budgetid ,int?subbudget ,int?chalu_punnji )
        {
           
            AnuSuchiViewModel model = new AnuSuchiViewModel();
            ViewBag.fischalyear = Utility.CommonUtility.GetCurrentFiscalYearId();
            model.AnuSuchiViewModelList = pro.GetListPlannig();
            if (fiscalyearid!=null)
            {
                ViewBag.fischalyear = fiscalyearid ?? 0;
                model.AnuSuchiViewModelList = model.AnuSuchiViewModelList.Where(x => x.Fiscal_Year_Record_Id == fiscalyearid).ToList();
            }
            if (budgetid!=null)
            {
                model.AnuSuchiViewModelList = model.AnuSuchiViewModelList.Where(x => x.budgetid == budgetid).ToList();
            }
            if (subbudget != null)
            {
                model.AnuSuchiViewModelList = model.AnuSuchiViewModelList.Where(x => x.SubBudgetId == subbudget).ToList();
            }
            if (chalu_punnji != null)
            {
                model.AnuSuchiViewModelList = model.AnuSuchiViewModelList.Where(x => x.Chalu_Punji == chalu_punnji).ToList();
            }
            return View(model);
        }

        public ActionResult Anusuchi2ForAllNewNew(int? fiscalyearid, int? WorkArea_Id, int? planningId, string PlaningEntrytypeID, bool? isapproved, int? budgetid, int? subbudget, int? chalu_punnji)
        {

            AnuSuchiViewModel model = new AnuSuchiViewModel();
            model.AnuSuchiViewModelList = pro.GetAnusuchi2NewList("N");
            if (fiscalyearid != null)
            {
                model.AnuSuchiViewModelList = model.AnuSuchiViewModelList.Where(x => x.Fiscal_Year_Record_Id == fiscalyearid).ToList();
            }
            if (budgetid != null)
            {
                model.AnuSuchiViewModelList = model.AnuSuchiViewModelList.Where(x => x.budgetid == budgetid).ToList();
            }
            if (subbudget != null)
            {
                model.AnuSuchiViewModelList = model.AnuSuchiViewModelList.Where(x => x.SubBudgetId == subbudget).ToList();
            }
            if (chalu_punnji != null)
            {
                model.AnuSuchiViewModelList = model.AnuSuchiViewModelList.Where(x => x.Chalu_Punji == chalu_punnji).ToList();
            }
            return View(model);
        }

        public ActionResult WardwiseReport()
        {
            try
            {
                PLANNINGEntities ent = new PLANNINGEntities();
                AnuSuchiViewModel model = new AnuSuchiViewModel();
                var activenagarpalika = ent.Municipality_Setup.Where(x => x.isActive == true).FirstOrDefault();
                if (activenagarpalika != null)
                {
                    var mun_id = activenagarpalika.Municipality_ID;
                    var wardlist = ent.Ward_Setup.Where(x => x.Municipality_Id == mun_id && x.DeletedDate == null).ToList();
                    var wardllistDropdown = Utility.CommonUtility.GetDropDownList<Ward_Setup>("Ward_Name_Nepali", "Ward_Id", wardlist, "3");
                    ViewBag.wardllistDropdown = wardllistDropdown;
                    return View(model);
                }
                else
                {
                    var wardlist = ent.Ward_Setup.Where(x => x.DeletedDate == null).ToList();
                    var wardllistDropdown = Utility.CommonUtility.GetDropDownList<Ward_Setup>("Ward_Name_Nepali", "Ward_Id", wardlist, "3");
                    ViewBag.wardllistDropdown = wardllistDropdown;
                    return View(model);
                }

            }
            catch (Exception)
            {
                return View();
                throw;
            }
        }
        public ActionResult  WardwiseReportList(int? fischalyearid , int? wardid )
        {
            PLANNINGEntities ent = new PLANNINGEntities();
            AnuSuchiViewModel model = new AnuSuchiViewModel();
            model.Organization_Name = Utility.CommonUtility.getNagarpalikaName()[0];
            model.Organization_Type= Utility.CommonUtility.getNagarpalikaName()[1];
            model.District_Name = Utility.CommonUtility.getNagarpalikaName()[2];
            model.State_Country = Utility.CommonUtility.getNagarpalikaName()[3];
            model.Fiscal_Year_Record_Id = fischalyearid ?? 0;
            model.WardwiseList = pro.getprojectlistbyward(fischalyearid,wardid);
            if (model.WardwiseList.Count<=0)
            {
                return Json("", JsonRequestBehavior.AllowGet);
            }
            return PartialView("_WardwiseReport", model);
        }

        public ActionResult NagarwiseReport()
        {
            try
            {
                AnuSuchiViewModel model = new AnuSuchiViewModel();
                
            }
            catch (Exception)
            {

                throw;
            }

            return View();
        }

        public ActionResult NagarWiseReportList(int? fischalyearid, int? workareaid)
        {
            PLANNINGEntities ent = new PLANNINGEntities();
            AnuSuchiViewModel model = new AnuSuchiViewModel();
            model.Organization_Name = Utility.CommonUtility.getNagarpalikaName()[0];
            model.Organization_Type = Utility.CommonUtility.getNagarpalikaName()[1];
            model.District_Name = Utility.CommonUtility.getNagarpalikaName()[2];
            model.State_Country = Utility.CommonUtility.getNagarpalikaName()[3];
            model.Fiscal_Year_Record_Id = fischalyearid ?? 0;
            model.NagarwiseList = pro.getprojectlistForNagarwise(fischalyearid, workareaid);
            if (model.NagarwiseList.Count <= 0)
            {
                return Json("", JsonRequestBehavior.AllowGet);
            }
            return PartialView("_NagarWiseReportList", model);
        }

        public ActionResult FischalYearWiseReport()
        {
            AnuSuchiViewModel model = new AnuSuchiViewModel();

            return View(model);
        }
        public ActionResult FischalYearWiseReportList(int? fischalyearid)
        {
            AnuSuchiViewModel model = new AnuSuchiViewModel();
            model.Organization_Name = Utility.CommonUtility.getNagarpalikaName()[0];
            model.Organization_Type = Utility.CommonUtility.getNagarpalikaName()[1];
            model.District_Name = Utility.CommonUtility.getNagarpalikaName()[2];
            model.State_Country = Utility.CommonUtility.getNagarpalikaName()[3];
            model.Fiscal_Year_Record_Id = fischalyearid ?? 0;
            model.yearlyProgresPlannigList = pro.getprojectlistForYearlyProgress(fischalyearid);
            if (model.yearlyProgresPlannigList.Count <= 0)
            {
                return Json("", JsonRequestBehavior.AllowGet);
            }
            return PartialView("_FischalYearWiseReport", model);

        }

        public ActionResult Anusuchi3ForAllNew(int? fiscalYearId, int? budgetid, int? subbudgetid)
        {

            AnuSuchiViewModel model = new AnuSuchiViewModel();
            ViewBag.fischalyear = Utility.CommonUtility.GetCurrentFiscalYearId();

            model.SubbudgetList = pro.GetAnusuchi3NewList("O");

            //  model.SubbudgetList = model.SubbudgetList.Where(x => x.PlanningEntryType == "N").ToList();
            if (fiscalYearId != null)
            {
                ViewBag.fischalyear = fiscalYearId ?? 0;
                model.SubbudgetList = model.SubbudgetList.Where(x => x.Fiscal_Year_Record_Id == fiscalYearId).ToList();
            }
            if (budgetid != null)
            {
                model.SubbudgetList = model.SubbudgetList.Where(x => x.budgetid == budgetid).ToList();
            }
            if (subbudgetid != null)
            {
                model.SubbudgetList = model.SubbudgetList.Where(x => x.SubBudgetId == subbudgetid).ToList();
            }
            return View(model);
        }
    }
}