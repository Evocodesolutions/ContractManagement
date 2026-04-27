using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Planning.Areas.Admin.Providers.PlanningEntryProvider;
using Planning.Areas.Admin.Models.PlaningEntryViewModel;
using Planning.Planning.Entities;
using Planning.Areas.Admin.Providers.SetupProviders;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Areas.Admin.Models.ProjectsSetupViewModel;
using Planning.Areas.Admin.Providers.ProjectsSetupProvider;

namespace Planning.Areas.Admin.Controllers
{
    [Authorize]
    public class PlanningEntryController : Controller
    {
        // GET: Admin/PlanningEntry
        PLANNINGEntities ent = new PLANNINGEntities();
        PlanningEntryProvider pro = new PlanningEntryProvider();
        Providers.KharchaEntryProvider.KharchaEntryProvider proKhracha = new Providers.KharchaEntryProvider.KharchaEntryProvider();
        WardSetupProvider proWard = new WardSetupProvider();
        NirwachanChetraSetupProvider proNirwachan = new NirwachanChetraSetupProvider();
        KriyakalapSetupProvider proKriyakalap = new KriyakalapSetupProvider();
        BudgetSetupProvider proBudget = new BudgetSetupProvider();
        ProjectsSetupProvider Ppro = new ProjectsSetupProvider();

        public ActionResult Index(int? fiscalyearid, int? WorkArea_Id, int? planningId, string PlaningEntrytypeID, int? Page)
        {
            int Paged = (Page ?? 0) <= 0 ? 1 : Page.Value;
            PlanningEntryViewModel model = new PlanningEntryViewModel();
            model.Pager.CurrentPage = Paged;
            model.Pager.PageSize = 10;
            model.KharchaEntryViewModelList = proKhracha.KharchaEntryList();
            model.PlanningEntryViewModelList = pro.PlanningEntryList();
            if (fiscalyearid != null)
            {
                model.KharchaEntryViewModelList = model.KharchaEntryViewModelList.Where(x => x.Fiscal_Year_Record_Id == fiscalyearid).ToList();
            }
            if (WorkArea_Id != null)
            {
                model.KharchaEntryViewModelList = model.KharchaEntryViewModelList.Where(x => x.WorkAreaId == WorkArea_Id).ToList();
            }
            if (planningId != null)
            {
                model.KharchaEntryViewModelList = model.KharchaEntryViewModelList.Where(x => x.Planning_Id == planningId).ToList();
            }
            if (!String.IsNullOrEmpty(PlaningEntrytypeID))
            {
                model.KharchaEntryViewModelList = model.KharchaEntryViewModelList.Where(x => x.PlanningEntryType == PlaningEntrytypeID).ToList();

            }
            model.Pager.TotalItems = model.KharchaEntryViewModelList.Count();
            model.KharchaEntryViewModelList = model.KharchaEntryViewModelList.Skip((Paged - 1) * 10).Take(10).ToList();
            return View(model);
        }
        public ActionResult PlaningEntrySamjauthaIndex(int? fiscalyearid, int? WorkArea_Id, int? planningId, string PlaningEntrytypeID, bool? isapproved, int? Page)
        {
            int Paged = (Page ?? 0) <= 0 ? 1 : Page.Value;

            PlanningEntryViewModel model = new PlanningEntryViewModel();
            model.Pager.CurrentPage = Paged;
            model.Pager.PageSize = 10;
            model.KharchaEntryViewModelList = proKhracha.KharchaEntryList();
            model.PlanningEntryViewModelList = pro.PlanningEntryList();
            PLANNINGEntities ent = new PLANNINGEntities();
            if (fiscalyearid != null)
            {
                model.PlanningEntryViewModelList = model.PlanningEntryViewModelList.Where(x => x.FiscalYearRecordId == fiscalyearid).ToList();
            }
            if (WorkArea_Id != null)
            {
                model.PlanningEntryViewModelList = model.PlanningEntryViewModelList.Where(x => x.WorkAreaId == WorkArea_Id).ToList();
            }
            if (planningId != null)
            {
                model.PlanningEntryViewModelList = model.PlanningEntryViewModelList.Where(x => x.PlanningId == planningId).ToList();
            }
            if (!String.IsNullOrEmpty(PlaningEntrytypeID))
            {
                model.PlanningEntryViewModelList = model.PlanningEntryViewModelList.Where(x => x.PlanningEntryType == PlaningEntrytypeID).ToList();

            }
            if (isapproved != null)
            {
                model.PlanningEntryViewModelList = model.PlanningEntryViewModelList.Where(x => x.iscontractAwarded == isapproved).ToList();

            }
            model.Pager.TotalItems = model.PlanningEntryViewModelList.Count();
            model.PlanningEntryViewModelList = model.PlanningEntryViewModelList.Skip((Paged - 1) * 10).Take(10).ToList();

            return View(model);
        }

        public ActionResult Create(int? id)
        {
            PlanningEntryViewModel model = new PlanningEntryViewModel();
            Models.KharchaEntryViewModel.KharchaEntryViewModel khrachamodel = new Models.KharchaEntryViewModel.KharchaEntryViewModel();
            khrachamodel = proKhracha.GetKharchaEntry(id ?? 0).FirstOrDefault();
            model.Karyakram_Id = khrachamodel.KaryekamId;
            model.Planning_Id = khrachamodel.Planning_Id ?? 0;
            model.Planning_Entry_Type = khrachamodel.PlanningEntryType;
            model.WorkAreaId = khrachamodel.WorkAreaId;
            model.KhrachaEntry_Id = id;
            model.PlanningEntryType = khrachamodel.PlanningEntryType;
            model.Municipality_Id = Utility.CommonUtility.getCurrentnagarpalika()[0];
            model.District_Id = Utility.CommonUtility.getCurrentnagarpalika()[1];
            model.State_Id = Utility.CommonUtility.getCurrentnagarpalika()[2];

            // model.WardCheckedSetupViewModelList = pro.PopulateCheckedWard(id);
            // model.NirwachanChetraCheckedSetupViewModelList = pro.PopulateCheckedNirwachanChetra(id);


            model.WardSetupViewModelList = pro.PopulateWard(model.Municipality_Id ?? 0);
            model.NirwachanChetraSetupViewModelList = pro.PopulateNirwachanChetra(model.Municipality_Id ?? 0);







            var KharchaList = ent.Planning_Entry.Where(x => x.KhrachaEntry_Id == model.KhrachaEntry_Id && x.Status == true).ToList();
            if (KharchaList.Count > 0)
            {
                var planingid = KharchaList.FirstOrDefault().Planning_Entry_Id;
                //TempData["Msg"] = " सुरु भैसकेको छ क्रिपया  जाचनु   ";
                return RedirectToAction("Edit", new { id = planingid });
            }

            model.BeneficiariesGroupList = pro.GetBeneficiariesGroupList(model.Planning_Entry_Id);
            return View(model);
            // return RedirectToAction("Index", "KharchaEntry");
        }

        [HttpPost]
        public ActionResult Create(PlanningEntryViewModel model, string[] wardList, string[] nirwachanChetraList, string[] kriyakalapList, string[] budgetList, HttpPostedFileBase file, HttpPostedFileBase file1)
        {
            model.FiscalYearRecordId = Utility.CommonUtility.GetCurrentFiscalYearId();

            model.FilePath = SaveImage(file);
            model.OtherFile = SaveImage(file1);
            if (wardList != null)
            {
                foreach (var item in wardList)
                {
                    var data = new WardSetupViewModel();
                    data.Ward_Id = Convert.ToInt32(item);
                    model.WardSetupViewModelList.Add(data);
                }
            }
            List<WardSetupViewModel> ward = new List<WardSetupViewModel>();
            foreach (var item in model.WardSetupViewModelList)
            {
                if (item.CheckType)
                {
                    var data = new WardSetupViewModel();
                    data.Ward_Id = item.Ward_Id;
                    ward.Add(data);
                }
            }
            model.WardSetupViewModelList = null;
            model.WardSetupViewModelList = ward;


            if (nirwachanChetraList != null)
            {
                foreach (var item in nirwachanChetraList)
                {
                    var data = new NirwachanChetraSetupViewModel();
                    data.Nirwachan_Chetra_Id = Convert.ToInt32(item);
                    model.NirwachanChetraSetupViewModelList.Add(data);
                }
            }
            List<NirwachanChetraSetupViewModel> nirwachanChetra = new List<NirwachanChetraSetupViewModel>();
            foreach (var item in model.NirwachanChetraSetupViewModelList)
            {
                if (item.CheckType)
                {
                    var data = new NirwachanChetraSetupViewModel();
                    data.Nirwachan_Chetra_Id = item.Nirwachan_Chetra_Id;
                    nirwachanChetra.Add(data);
                }
            }
            model.NirwachanChetraSetupViewModelList = null;
            model.NirwachanChetraSetupViewModelList = nirwachanChetra;

            if (kriyakalapList != null)
            {
                foreach (var item in kriyakalapList)
                {
                    var data = new KriyakalapSetupViewModel();
                    data.Kriyakalap_Id = Convert.ToInt32(item);
                    model.KriyakalapSetupViewModelList.Add(data);
                }
            }
            if (budgetList != null)
            {
                foreach (var item in budgetList)
                {
                    var data = new BudgetSetupViewModel();
                    data.Budget_Id = Convert.ToInt32(item);
                    model.BudgetSetupViewModelList.Add(data);
                }
            }
            var errors = ModelState.Where(x => x.Value.Errors.Count > 0).Select(x => new { x.Key, x.Value.Errors }).ToArray();
            if (!ModelState.IsValid)
            {
                TempData["Msg"] = "प्रविष्टि योजना सुरछित भएन! कृपया पु:न प्रयास गर्नुहोस। ";
                return View(model);
            }
            else
            {

                pro.InsertPlanningEntry(model);
                TempData["Msg"] = "प्रविष्टि योजना सफलतापूर्वक सुरछित भयो। ";
                // return RedirectToAction("PlaningEntrySamjauthaIndex");
                return RedirectToAction("Index", "KharchaEntry", new { area = "Admin" });
            }
        }

        public ActionResult Edit(int id)
        {
            PlanningEntryViewModel model = new PlanningEntryViewModel();
            model = pro.GetPlanningEntry(id).SingleOrDefault();
            model.WardCheckedSetupViewModelList = pro.PopulateCheckedWard(id);
            model.WardSetupViewModelList = pro.PopulateWard(model.Municipality_Id ?? 0);
            model.NirwachanChetraCheckedSetupViewModelList = pro.PopulateCheckedNirwachanChetra(id);
            model.NirwachanChetraSetupViewModelList = pro.PopulateNirwachanChetra(model.Municipality_Id ?? 0);
            //   model.KriyakalapCheckedSetupViewModelList = pro.PopulateCheckedKriyakalap(id);
            //   model.KriyakalapSetupViewModelList = pro.PopulateKriyakalap(model.Karyakram_Id ?? 0);

            model.BeneficiariesGroupList = pro.GetBeneficiariesGroupList(id);

            foreach (var item in model.WardSetupViewModelList)
            {
                if (model.WardCheckedSetupViewModelList.Select(x => x.Ward_Id).Contains(item.Ward_Id))
                {
                    model.TempWardSetupViewModelList.Add(new WardSetupViewModel() { Ward_Id = item.Ward_Id, Ward_Name_Nepali = item.Ward_Name_Nepali, CheckType = true });
                }
                else
                {
                    model.TempWardSetupViewModelList.Add(new WardSetupViewModel() { Ward_Id = item.Ward_Id, Ward_Name_Nepali = item.Ward_Name_Nepali, CheckType = false });
                }
            }

            foreach (var item in model.NirwachanChetraSetupViewModelList)
            {
                if (model.NirwachanChetraCheckedSetupViewModelList.Select(x => x.Nirwachan_Chetra_Id).Contains(item.Nirwachan_Chetra_Id))
                {
                    item.CheckType = true;
                    //model.TempNirwachanChetraSetupViewModelList.Add(new NirwachanChetraSetupViewModel() { Nirwachan_Chetra_Id = item.Nirwachan_Chetra_Id, Nirwachan_Chetra_Name_Nepali = item.Nirwachan_Chetra_Name_Nepali, CheckType = true });
                }
                else
                {
                    item.CheckType = false;
                }
            }

            foreach (var item in model.KriyakalapSetupViewModelList)
            {
                if (model.KriyakalapCheckedSetupViewModelList.Select(x => x.Kriyakalap_Id).Contains(item.Kriyakalap_Id))
                {
                    item.CheckType = true;
                    //model.TempKriyakalapSetupViewModelList.Add(new KriyakalapSetupViewModel() { Kriyakalap_Id = item.Kriyakalap_Id, Kriyakalap_Name_Nepali = item.Kriyakalap_Name_Nepali, CheckType = true });
                }
                else
                {
                    item.CheckType = false;
                    //model.TempKriyakalapSetupViewModelList.Add(new KriyakalapSetupViewModel() { Kriyakalap_Id = item.Kriyakalap_Id, Kriyakalap_Name_Nepali = item.Kriyakalap_Name_Nepali, CheckType = false });
                }
            }

            model.WardSetupViewModelList = model.TempWardSetupViewModelList;
            model.NirwachanChetraSetupViewModelList = model.NirwachanChetraSetupViewModelList;
            model.KriyakalapSetupViewModelList = model.KriyakalapSetupViewModelList;

            return View(model);
        }

        [HttpPost]
        public ActionResult Edit(PlanningEntryViewModel model, string[] wardList, string[] nirwachanChetraList, string[] kriyakalapList, string[] budgetList, HttpPostedFileBase file, HttpPostedFileBase file1)
        {
            model.FiscalYearRecordId = Utility.CommonUtility.GetCurrentFiscalYearId();
            List<WardSetupViewModel> ward = new List<WardSetupViewModel>();
            foreach (var item in model.WardSetupViewModelList)
            {
                if (item.CheckType)
                {
                    var data = new WardSetupViewModel();
                    data.Ward_Id = item.Ward_Id;
                    ward.Add(data);
                }
            }
            model.WardSetupViewModelList = null;
            model.WardSetupViewModelList = ward;

            List<NirwachanChetraSetupViewModel> nirwachanChetra = new List<NirwachanChetraSetupViewModel>();
            foreach (var item in model.NirwachanChetraSetupViewModelList)
            {
                if (item.CheckType)
                {
                    var data = new NirwachanChetraSetupViewModel();
                    data.Nirwachan_Chetra_Id = item.Nirwachan_Chetra_Id;
                    nirwachanChetra.Add(data);
                }
            }
            model.NirwachanChetraSetupViewModelList = null;
            model.NirwachanChetraSetupViewModelList = nirwachanChetra;

            List<KriyakalapSetupViewModel> kriyakalap = new List<KriyakalapSetupViewModel>();
            foreach (var item in model.KriyakalapSetupViewModelList)
            {
                if (item.CheckType)
                {
                    var data = new KriyakalapSetupViewModel();
                    data.Kriyakalap_Id = item.Kriyakalap_Id;
                    kriyakalap.Add(data);
                }
            }
            model.KriyakalapSetupViewModelList = null;
            model.KriyakalapSetupViewModelList = kriyakalap;

            model.FilePath = SaveImage(file);
            model.OtherFile = SaveImage(file1);

            if (!ModelState.IsValid)
            {
                var query = from state in ModelState.Values
                            from error in state.Errors
                            select error.ErrorMessage;
                var errors = query.ToArray(); // ToList() and so on...
            }
            else
            {
                pro.UpdatePlanningEntry(model);
            }
            return RedirectToAction("Index", "KharchaEntry", new { area = "Admin" });
            // return RedirectToAction("PlaningEntrySamjauthaIndex");
        }
        public ActionResult Delete(int id)
        {
            if (pro.DeleteProjectEntry(id))
            {
                TempData["SuccessMsg"] = "सफल भयो";
            }
            else
            {
                TempData["Msg"] = "असफल भयो ";
            }
            return RedirectToAction("PlaningEntrySamjauthaIndex");
        }
        public ActionResult ApprovedPlanningEnry(int id)
        {
            if (pro.aprovedProjectEntry(id))
            {
                TempData["SuccessMsg"] = "सफल भयो";
            }
            else
            {
                TempData["Msg"] = "असफल भयो ";
            }
            return RedirectToAction("PlaningEntrySamjauthaIndex");
        }

        public ActionResult GetWardListFromMunicipalityId(int id)
        {
            PlanningEntryViewModel model = new PlanningEntryViewModel();
            model = pro.GetWardListFromMunicipalityId(id);
            return View(model);
        }

        public ActionResult GetKriyakalapListFromKaryakramId(int id)
        {
            PlanningEntryViewModel model = new PlanningEntryViewModel();
            model = pro.GetKriyakalapListFromKaryakaramId(id);
            return View(model);
        }

        public string SaveImage(HttpPostedFileBase file)
        {
            string path = null;
            if (file != null)
            {
                string pic = System.IO.Path.GetFileName(file.FileName);
                path = System.IO.Path.Combine(Server.MapPath("~/Documents/PlanningEntryFiles"), pic);
                file.SaveAs(path);
            }
            return path;
        }


        public ActionResult PlanningEntryAcceptanceIndex(int? fiscalyearid, int? WorkArea_Id, int? planningId, string PlaningEntrytypeID, bool? isapproved, int? Page)
        {
            int Paged = (Page ?? 0) <= 0 ? 1 : Page.Value;
            PlanningEntryViewModel model = new PlanningEntryViewModel();
            model.Pager.CurrentPage = Paged;
            model.Pager.PageSize = 10;
            model.PlanningEntryViewModelList = pro.PlanningEntryList().OrderByDescending(x => x.iscontractAwarded).ToList();
            if (fiscalyearid != null)
            {
                model.PlanningEntryViewModelList = model.PlanningEntryViewModelList.Where(x => x.FiscalYearRecordId == fiscalyearid).ToList();
            }
            if (WorkArea_Id != null)
            {
                model.PlanningEntryViewModelList = model.PlanningEntryViewModelList.Where(x => x.WorkAreaId == WorkArea_Id).ToList();
            }
            if (planningId != null)
            {
                model.PlanningEntryViewModelList = model.PlanningEntryViewModelList.Where(x => x.PlanningId == planningId).ToList();
            }
            if (!String.IsNullOrEmpty(PlaningEntrytypeID))
            {
                model.PlanningEntryViewModelList = model.PlanningEntryViewModelList.Where(x => x.PlanningEntryType == PlaningEntrytypeID).ToList();

            }
            if (isapproved != null)
            {
                model.PlanningEntryViewModelList = model.PlanningEntryViewModelList.Where(x => x.iscontractAwarded == isapproved).ToList();

            }
            model.Pager.TotalItems = model.PlanningEntryViewModelList.Count();
            model.PlanningEntryViewModelList = model.PlanningEntryViewModelList.Skip((Paged - 1) * 10).Take(10).ToList();
            return View(model);
        }

        public ActionResult PlanningEntryAcceptance(int id, int? id1)
        {
            PlanningEntryViewModel model = new PlanningEntryViewModel();
            model = pro.GetPlanningEntry(id).SingleOrDefault();
            model.WardCheckedSetupViewModelList = pro.PopulateCheckedWard(id);
            model.WardSetupViewModelList = pro.PopulateWard(model.Municipality_Id ?? 0);
            model.NirwachanChetraCheckedSetupViewModelList = pro.PopulateCheckedNirwachanChetra(id);
            model.NirwachanChetraSetupViewModelList = pro.PopulateNirwachanChetra(model.Municipality_Id ?? 0);
            model.KriyakalapCheckedSetupViewModelList = pro.PopulateCheckedKriyakalap(id);
            model.KriyakalapSetupViewModelList = pro.PopulateKriyakalap(model.Karyakram_Id ?? 0);
            model.FiscalYearRecordId = id1;

            model.BausiNoList = pro.GetPlanningEntryAcceptanceBausiList(id, id1 ?? 0);
            model.BeneficiariesGroupList = pro.GetBeneficiariesGroupList(id);

            foreach (var item in model.WardSetupViewModelList)
            {
                if (model.WardCheckedSetupViewModelList.Select(x => x.Ward_Id).Contains(item.Ward_Id))
                {
                    model.TempWardSetupViewModelList.Add(new WardSetupViewModel() { Ward_Id = item.Ward_Id, Ward_Name_Nepali = item.Ward_Name_Nepali, CheckType = true });
                }
                else
                {
                    model.TempWardSetupViewModelList.Add(new WardSetupViewModel() { Ward_Id = item.Ward_Id, Ward_Name_Nepali = item.Ward_Name_Nepali, CheckType = false });
                }
            }

            foreach (var item in model.NirwachanChetraSetupViewModelList)
            {
                if (model.NirwachanChetraCheckedSetupViewModelList.Select(x => x.Nirwachan_Chetra_Id).Contains(item.Nirwachan_Chetra_Id))
                {
                    item.CheckType = true;
                }
                else
                {
                    item.CheckType = false;
                }
            }

            foreach (var item in model.KriyakalapSetupViewModelList)
            {
                if (model.KriyakalapCheckedSetupViewModelList.Select(x => x.Kriyakalap_Id).Contains(item.Kriyakalap_Id))
                {
                    item.CheckType = true;
                }
                else
                {
                    item.CheckType = false;
                }
            }

            model.WardSetupViewModelList = model.TempWardSetupViewModelList;
            model.NirwachanChetraSetupViewModelList = model.NirwachanChetraSetupViewModelList;
            model.KriyakalapSetupViewModelList = model.KriyakalapSetupViewModelList;

            return View(model);
        }

        [HttpPost]
        public ActionResult PlanningEntryAcceptance(PlanningEntryViewModel model, string[] wardList, string[] nirwachanChetraList, string[] kriyakalapList, string[] budgetList)
        {
            int id = model.Planning_Entry_Id;
            int id1 = model.FiscalYearRecordId ?? 0;
            if (!ModelState.IsValid)
            {
            }
            else
            {
                pro.UpdatePlanningEntryAcceptance(model);
            }
            //return RedirectToAction("PlanningEntryAcceptanceIndex");
            return RedirectToAction("Projects", "Projects", new { id, id1 });
        }

        public ActionResult PlaningEntryDetail(int id)
        {
            PlanningEntryViewModel model = new PlanningEntryViewModel();
            model = pro.GetPlanningEntry(id).SingleOrDefault();
            model.WardCheckedSetupViewModelList = pro.PopulateCheckedWard(id);
            model.WardSetupViewModelList = pro.PopulateWard(model.Municipality_Id ?? 0);
            model.NirwachanChetraCheckedSetupViewModelList = pro.PopulateCheckedNirwachanChetra(id);
            model.NirwachanChetraSetupViewModelList = pro.PopulateNirwachanChetra(model.Municipality_Id ?? 0);
            //   model.KriyakalapCheckedSetupViewModelList = pro.PopulateCheckedKriyakalap(id);
            //   model.KriyakalapSetupViewModelList = pro.PopulateKriyakalap(model.Karyakram_Id ?? 0);

            model.BeneficiariesGroupList = pro.GetBeneficiariesGroupList(id);

            foreach (var item in model.WardSetupViewModelList)
            {
                if (model.WardCheckedSetupViewModelList.Select(x => x.Ward_Id).Contains(item.Ward_Id))
                {
                    model.TempWardSetupViewModelList.Add(new WardSetupViewModel() { Ward_Id = item.Ward_Id, Ward_Name_Nepali = item.Ward_Name_Nepali, CheckType = true });
                }
                else
                {
                    model.TempWardSetupViewModelList.Add(new WardSetupViewModel() { Ward_Id = item.Ward_Id, Ward_Name_Nepali = item.Ward_Name_Nepali, CheckType = false });
                }
            }

            foreach (var item in model.NirwachanChetraSetupViewModelList)
            {
                if (model.NirwachanChetraCheckedSetupViewModelList.Select(x => x.Nirwachan_Chetra_Id).Contains(item.Nirwachan_Chetra_Id))
                {
                    item.CheckType = true;
                    //model.TempNirwachanChetraSetupViewModelList.Add(new NirwachanChetraSetupViewModel() { Nirwachan_Chetra_Id = item.Nirwachan_Chetra_Id, Nirwachan_Chetra_Name_Nepali = item.Nirwachan_Chetra_Name_Nepali, CheckType = true });
                }
                else
                {
                    item.CheckType = false;
                }
            }

            foreach (var item in model.KriyakalapSetupViewModelList)
            {
                if (model.KriyakalapCheckedSetupViewModelList.Select(x => x.Kriyakalap_Id).Contains(item.Kriyakalap_Id))
                {
                    item.CheckType = true;
                    //model.TempKriyakalapSetupViewModelList.Add(new KriyakalapSetupViewModel() { Kriyakalap_Id = item.Kriyakalap_Id, Kriyakalap_Name_Nepali = item.Kriyakalap_Name_Nepali, CheckType = true });
                }
                else
                {
                    item.CheckType = false;
                    //model.TempKriyakalapSetupViewModelList.Add(new KriyakalapSetupViewModel() { Kriyakalap_Id = item.Kriyakalap_Id, Kriyakalap_Name_Nepali = item.Kriyakalap_Name_Nepali, CheckType = false });
                }
            }

            model.WardSetupViewModelList = model.TempWardSetupViewModelList;
            model.NirwachanChetraSetupViewModelList = model.NirwachanChetraSetupViewModelList;
            model.KriyakalapSetupViewModelList = model.KriyakalapSetupViewModelList;
            return PartialView("PlaningDetail", model);
        }

        public ActionResult AddMoreBeneficiariesGroup()
        {
            PlanningEntryViewModel model = new PlanningEntryViewModel();
            return PartialView("_BeneficiariesGroupName", model);
        }

        public ActionResult AddMore()
        {
            PlanningEntryViewModel model = new PlanningEntryViewModel();
            return PartialView("_Source", model);
        }

        public ActionResult PlanningEntryReport(int? FiscalYearRecordId, string source, int? WorkArea, int? Planning, int? NirwachanChetra, int? BeneficiariesGroup, int? Page)
        {
            int Paged = (Page ?? 0) <= 0 ? 1 : Page.Value;
            PlanningEntryViewModel model = new PlanningEntryViewModel();
            model.Pager.CurrentPage = Paged;
            model.Pager.PageSize = 10;
            var PlanningEntryViewModelList = pro.PlanningEntryReport(FiscalYearRecordId, source, WorkArea, Planning, NirwachanChetra, BeneficiariesGroup);
            model.Pager.TotalItems = PlanningEntryViewModelList.Count();
            model.PlanningEntryViewModelList = PlanningEntryViewModelList.Skip((Paged - 1) * 10).Take(10).ToList();
            return View(model);
        }

        public ActionResult AddMoreBausiNo(int? id)
        {
            PlanningEntryViewModel model = new PlanningEntryViewModel();
            model.FiscalYearRecordId = id;
            return PartialView("_BausiList", model);
        }

        //[HttpPost]
        //public ActionResult AddNewProject(AddnewProjectViewModel model)
        //{
        //    Project_Setup ps = new Project_Setup();
        //    ps.Work_Area_ID = model.txtWorkArea;
        //    ps.Project_Name_Nepali = model.txtProjectName;
        //    ps.Project_Code = model.txtProjectCode;
        //    ps.CreatedDate = DateTime.Now;
        //    ps.Status = true;
        //    ent.Project_Setup.Add(ps);
        //    ent.SaveChanges();
        //    return RedirectToAction("Create");
        //}
        #region forKaryadesh

        public ActionResult KarayadeshIndex(int? fiscalyearid, int? WorkArea_Id, int? planningId, string PlaningEntrytypeID, bool? isapproved, int? Page)
        {
            int Paged = (Page ?? 0) <= 0 ? 1 : Page.Value;
            PlanningEntryViewModel model = new PlanningEntryViewModel();
            model.Pager.CurrentPage = Paged;
            model.Pager.PageSize = 10;
            model.KharchaEntryViewModelList = proKhracha.KharchaEntryList();
            model.PlanningEntryViewModelList = pro.PlanningEntryList().Where(x => x.iscontractAwarded == true).ToList();
            PLANNINGEntities ent = new PLANNINGEntities();
            if (fiscalyearid != null)
            {
                model.PlanningEntryViewModelList = model.PlanningEntryViewModelList.Where(x => x.FiscalYearRecordId == fiscalyearid).ToList();
            }
            if (WorkArea_Id != null)
            {
                model.PlanningEntryViewModelList = model.PlanningEntryViewModelList.Where(x => x.WorkAreaId == WorkArea_Id).ToList();
            }
            if (planningId != null)
            {
                model.PlanningEntryViewModelList = model.PlanningEntryViewModelList.Where(x => x.PlanningId == planningId).ToList();
            }
            if (!String.IsNullOrEmpty(PlaningEntrytypeID))
            {
                model.PlanningEntryViewModelList = model.PlanningEntryViewModelList.Where(x => x.PlanningEntryType == PlaningEntrytypeID).ToList();

            }
            if (isapproved != null)
            {
                model.PlanningEntryViewModelList = model.PlanningEntryViewModelList.Where(x => x.isverified == isapproved).ToList();

            }
            model.PlanningEntryViewModelList = model.PlanningEntryViewModelList.Skip((Paged - 1) * 10).Take(10).ToList();

            return View(model);
        }


        #endregion

        #region download file
        public FileResult DownloadFiles(string imagepath)
        {
            // PLANNINGEntities ent = new PLANNINGEntities();
            // var imagepath = ent.Upload_File.Where(x => x.Upload_File_Id == id).Select(x => x.File_Path).FirstOrDefault();
            //return new FilePathResult((imagepath), "application");
            //return File(System.IO.Path.Combine(@"c:\path", fileFromDB.FileNameOnDisk), MimeMapping.GetMimeMapping(fileFromDB.FileName), fileFromDB.FileName);
            return File(imagepath, System.Net.Mime.MediaTypeNames.Application.Octet, System.IO.Path.GetFileName(imagepath));
        }

        #endregion

        #region for project completion
        public ActionResult PlanningCompletionIndex(int? fiscalyearid, int? WorkArea_Id, int? planningId, string PlaningEntrytypeID, bool? isCompleted, int? Page)
        {
            int Paged = (Page ?? 0) <= 0 ? 1 : Page.Value;
            PlanningEntryViewModel model = new PlanningEntryViewModel();
            model.Pager.CurrentPage = Paged;
            model.Pager.PageSize = 10;
            model.PlanningEntryViewModelList = pro.PlanningEntryList().Where(x => x.iscontractAwarded == true).OrderByDescending(x => x.iscontractAwarded).ToList();
            if (fiscalyearid != null)
            {
                model.PlanningEntryViewModelList = model.PlanningEntryViewModelList.Where(x => x.FiscalYearRecordId == fiscalyearid).ToList();
            }
            if (WorkArea_Id != null)
            {
                model.PlanningEntryViewModelList = model.PlanningEntryViewModelList.Where(x => x.WorkAreaId == WorkArea_Id).ToList();
            }
            if (planningId != null)
            {
                model.PlanningEntryViewModelList = model.PlanningEntryViewModelList.Where(x => x.PlanningId == planningId).ToList();
            }
            if (!String.IsNullOrEmpty(PlaningEntrytypeID))
            {
                model.PlanningEntryViewModelList = model.PlanningEntryViewModelList.Where(x => x.PlanningEntryType == PlaningEntrytypeID).ToList();

            }
            if (isCompleted != null)
            {
                model.PlanningEntryViewModelList = model.PlanningEntryViewModelList.Where(x => x.isCompleted == isCompleted).ToList();

            }
            model.Pager.TotalItems = model.PlanningEntryViewModelList.Count();
            model.PlanningEntryViewModelList = model.PlanningEntryViewModelList.Skip((Paged - 1) * 10).Take(10).ToList();
            return View(model);
        }
        #endregion
        public JsonResult ChangeProjectCmpletionStatus(int id)
        {

            try
            {
                var changeCompletion = pro.ChangeProjectCmpletionStatus(id);
                if (changeCompletion)
                {
                    return Json(new { success = true, msg = "Successfully updating Item" }, JsonRequestBehavior.AllowGet);

                }

            }
            catch (Exception)
            {
                return Json(new { success = false, msg = "error" }, JsonRequestBehavior.AllowGet);
                throw;
            }
            return Json(new { success = false, msg = "error" }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult TipaniIndex(int? fiscalyearid, int? WorkArea_Id, int? planningId, string PlaningEntrytypeID, bool? isapproved, int? Page)
        {
            int Paged = (Page ?? 0) <= 0 ? 1 : Page.Value;
            PlanningEntryViewModel model = new PlanningEntryViewModel();
            model.Pager.CurrentPage = Paged;
            model.Pager.PageSize = 10;
            model.KharchaEntryViewModelList = proKhracha.KharchaEntryList();
            model.PlanningEntryViewModelList = pro.PlanningEntryList().Where(x => x.iscontractAwarded == true).ToList();
            PLANNINGEntities ent = new PLANNINGEntities();
            if (fiscalyearid != null)
            {
                model.PlanningEntryViewModelList = model.PlanningEntryViewModelList.Where(x => x.FiscalYearRecordId == fiscalyearid).ToList();
            }
            if (WorkArea_Id != null)
            {
                model.PlanningEntryViewModelList = model.PlanningEntryViewModelList.Where(x => x.WorkAreaId == WorkArea_Id).ToList();
            }
            if (planningId != null)
            {
                model.PlanningEntryViewModelList = model.PlanningEntryViewModelList.Where(x => x.PlanningId == planningId).ToList();
            }
            if (!String.IsNullOrEmpty(PlaningEntrytypeID))
            {
                model.PlanningEntryViewModelList = model.PlanningEntryViewModelList.Where(x => x.PlanningEntryType == PlaningEntrytypeID).ToList();

            }
            if (isapproved != null)
            {
                model.PlanningEntryViewModelList = model.PlanningEntryViewModelList.Where(x => x.isverified == isapproved).ToList();

            }
            model.PlanningEntryViewModelList = model.PlanningEntryViewModelList.Skip((Paged - 1) * 10).Take(10).ToList();

            return View(model);
        }
        //विषय: योजना / कार्यकम स्वीकृत सम्बनधमा ।
        public ActionResult Tipani(int id)
        {
            PlanningEntryViewModel model = new PlanningEntryViewModel();

            ProjectsSetupViewModel model2 = new ProjectsSetupViewModel();
            PLANNINGEntities ent = new PLANNINGEntities();

            #region for Header 

            var nagarpalikaDetail = ent.Organization_Header_Setup.FirstOrDefault();
            if (nagarpalikaDetail != null)
            {
                model2.Organization_Name = nagarpalikaDetail.Organization_Name;
                model2.Organization_Type = nagarpalikaDetail.Organization_Type;
                model2.District_Name = nagarpalikaDetail.District_Name;
                model2.State_Country = nagarpalikaDetail.State_Country;
            }
            #endregion
            var data = ent.Planning_Entry.Where(x=>x.Planning_Entry_Id==id)    // your starting point - table in the "from" statement
             .Join(ent.Project_Contract_BasicInfo, // the source table of the inner join
             Planning_Entry => Planning_Entry.Planning_Entry_Id,        // Select the primary key (the first part of the "on" clause in an sql "join" statement)
            Project_Contract_BasicInfo => Project_Contract_BasicInfo.Planning_Entry_Id,   // Select the foreign key (the second part of the "on" clause)
            (Planning_Entry, Project_Contract_BasicInfo) => new { Planning_Entry = Planning_Entry, Project_Contract_BasicInfo = Project_Contract_BasicInfo }).FirstOrDefault(); // selection

            if (data!=null)
            {
                model2.Planning_Entry_Id = data.Planning_Entry.Planning_Entry_Id;
                model2.FiscalYearRecordId = data.Planning_Entry.FiscalYearRecordId??0;
                model2.WorkArea = data.Planning_Entry.WorkAreaId ?? 0;
                model2.palnning = data.Planning_Entry.Planning_Id ?? 0;
                model2.KaryakramId = data.Planning_Entry.Karyakram_Id ?? 0;
                model2.EstimatedBudget = data.Planning_Entry.Planning_Estimated_Amount ?? 0;
                model2.PlaningEntTypess = data.Planning_Entry.PlanningEntryType;
                model2.KhrachaId = data.Planning_Entry.KhrachaEntry_Id??0;

                model2.objOrganization_Detail_SetUpViewModel.Organization_Detail_Id = data.Project_Contract_BasicInfo.Organization_Detail_Id ?? 0;
                model2.Amount = Convert.ToDecimal(Utility.CommonUtility.totalSourceAmountbyPlaningEntryid(model2.Planning_Entry_Id ?? 0));
                if (model2.Amount>0 && model2.EstimatedBudget>0)
                {
                    model2.TotalKhrachaPercentage= (model2.Amount/model2.EstimatedBudget) * 100;

                }

                if (model2.PlaningEntTypess=="N")
                {
                    ViewBag.wardlist = ent.Planning_Entry_Ward_Detail.Where(x => x.Planning_Entry_Id == model2.Planning_Entry_Id).ToList();
                }
                else
                {
                    model2.WardID = ent.Kharcha_Entry.Where(x => x.Kharcha_Entry_Id == data.Planning_Entry.KhrachaEntry_Id).FirstOrDefault().ward ?? 0;
                }

                var organizationDetail = ent.Organization_Detail_SetUp.Where(x => x.Organization_Detail_Id == model2.objOrganization_Detail_SetUpViewModel.Organization_Detail_Id).FirstOrDefault();
                if (organizationDetail!= null)
                {
                    model2.objOrganization_Detail_SetUpViewModel.Organization_Name_Nepali = organizationDetail.Organization_Name_Nepali;
                    var organizationHeadname_obj = ent.Organization_Upabhokta_Member_List.Where(x => x.Position == 1 && x.Organization_Detail_Id == model2.objOrganization_Detail_SetUpViewModel.Organization_Detail_Id).FirstOrDefault();
                    if (organizationHeadname_obj!=null)
                    {
                        model2.organizationHeadName = organizationHeadname_obj.Padadhikari_Name;
                    }

                }
                //for shramdan and upabhoktaSamiti Rakam
                var AdditionalSource = ent.Project_Additional_source.Where(x => x.PlaningEntry_id == id).ToList();
                if (AdditionalSource.Any())
                {
                    //var a1 = AdditionalSource.Where(x => x.additional_SourceId == 1).Sum(g => decimal.Parse(g.Amount)).ToString("F");
                    model2.ShramDanRakam = AdditionalSource.Where(x => x.additional_SourceId == 1).Sum(g => decimal.Parse(g.Amount)).ToString("F");
                    //var a2 = AdditionalSource.Where(x => x.additional_SourceId == 3).Sum(g => decimal.Parse(g.Amount)).ToString("f");
                    model2.upabhoktaRakam = AdditionalSource.Where(x => x.additional_SourceId == 3).Sum(g => decimal.Parse(g.Amount)).ToString("F");
                    if (model2.ShramDanRakam != null && model2.EstimatedBudget > 0)
                    {
                        var dec_ShramDan = Convert.ToDecimal(model2.ShramDanRakam);
                        if (dec_ShramDan>0)
                        {
                            model2.ShramDanRakamPercentage = (dec_ShramDan / model2.EstimatedBudget) * 100;
                        }
                    }
                    if (model2.upabhoktaRakam != null && model2.EstimatedBudget > 0)
                    {
                        var dec_upabhoktaRakam = Convert.ToDecimal(model2.upabhoktaRakam);
                        if (dec_upabhoktaRakam > 0)
                        {
                            model2.upabhoktaRakamPerecntage = (dec_upabhoktaRakam / model2.EstimatedBudget) * 100;
                        }
                    }
                }
                //for budget and subBudget
                var obj_Khracha = ent.Kharcha_Entry.Where(x => x.Kharcha_Entry_Id == model2.KhrachaId).FirstOrDefault();
                if (obj_Khracha!=null)
                {
                    model2.budgetId = obj_Khracha.BudgetId ?? 0;
                    model2.SubBudgetId = obj_Khracha.SubBudgetId ?? 0;

                }

               //Ended
                //Ended
            }

            return PartialView("_tipani", model2);
        }
        //विषय: योजना फरफारक सम्बनधमा ।

        //lalghdi
        public ActionResult TipaniLalghadi(int id)
        {
            PlanningEntryViewModel model = new PlanningEntryViewModel();

            ProjectsSetupViewModel model2 = new ProjectsSetupViewModel();
            PLANNINGEntities ent = new PLANNINGEntities();

            #region for Header 

            var nagarpalikaDetail = ent.Organization_Header_Setup.FirstOrDefault();
            if (nagarpalikaDetail != null)
            {
                model2.Organization_Name = nagarpalikaDetail.Organization_Name;
                model2.Organization_Type = nagarpalikaDetail.Organization_Type;
                model2.District_Name = nagarpalikaDetail.District_Name;
                model2.State_Country = nagarpalikaDetail.State_Country;
            }
            #endregion
            var data = ent.Planning_Entry.Where(x => x.Planning_Entry_Id == id)    // your starting point - table in the "from" statement
             .Join(ent.Project_Contract_BasicInfo, // the source table of the inner join
             Planning_Entry => Planning_Entry.Planning_Entry_Id,        // Select the primary key (the first part of the "on" clause in an sql "join" statement)
            Project_Contract_BasicInfo => Project_Contract_BasicInfo.Planning_Entry_Id,   // Select the foreign key (the second part of the "on" clause)
            (Planning_Entry, Project_Contract_BasicInfo) => new { Planning_Entry = Planning_Entry, Project_Contract_BasicInfo = Project_Contract_BasicInfo }).FirstOrDefault(); // selection

            if (data != null)
            {
                model2.Planning_Entry_Id = data.Planning_Entry.Planning_Entry_Id;
                model2.FiscalYearRecordId = data.Planning_Entry.FiscalYearRecordId ?? 0;
                model2.WorkArea = data.Planning_Entry.WorkAreaId ?? 0;
                model2.palnning = data.Planning_Entry.Planning_Id ?? 0;
                model2.KaryakramId = data.Planning_Entry.Karyakram_Id ?? 0;
                model2.EstimatedBudget = data.Planning_Entry.Planning_Estimated_Amount ?? 0;
                model2.PlaningEntTypess = data.Planning_Entry.PlanningEntryType;
                model2.KhrachaId = data.Planning_Entry.KhrachaEntry_Id ?? 0;
                model2.End_Date = data.Project_Contract_BasicInfo.End_Date;
                model2.objOrganization_Detail_SetUpViewModel.Organization_Detail_Id = data.Project_Contract_BasicInfo.Organization_Detail_Id ?? 0;
                model2.Amount = Convert.ToDecimal(Utility.CommonUtility.totalSourceAmountbyPlaningEntryid(model2.Planning_Entry_Id ?? 0));
                if (model2.Amount > 0 && model2.EstimatedBudget > 0)
                {
                    model2.TotalKhrachaPercentage = (model2.Amount / model2.EstimatedBudget) * 100;

                }

                if (model2.PlaningEntTypess == "N")
                {
                    ViewBag.wardlist = ent.Planning_Entry_Ward_Detail.Where(x => x.Planning_Entry_Id == model2.Planning_Entry_Id).ToList();
                }
                else
                {
                    model2.WardID = ent.Kharcha_Entry.Where(x => x.Kharcha_Entry_Id == data.Planning_Entry.KhrachaEntry_Id).FirstOrDefault().ward ?? 0;
                }

                var organizationDetail = ent.Organization_Detail_SetUp.Where(x => x.Organization_Detail_Id == model2.objOrganization_Detail_SetUpViewModel.Organization_Detail_Id).FirstOrDefault();
                if (organizationDetail != null)
                {
                    model2.objOrganization_Detail_SetUpViewModel.Organization_Name_Nepali = organizationDetail.Organization_Name_Nepali;
                    var organizationHeadname_obj = ent.Organization_Upabhokta_Member_List.Where(x => x.Position == 1 && x.Organization_Detail_Id == model2.objOrganization_Detail_SetUpViewModel.Organization_Detail_Id).FirstOrDefault();
                    if (organizationHeadname_obj != null)
                    {
                        model2.organizationHeadName = organizationHeadname_obj.Padadhikari_Name;
                    }

                }
                //for shramdan and upabhoktaSamiti Rakam
                var AdditionalSource = ent.Project_Additional_source.Where(x => x.PlaningEntry_id == id).ToList();
                if (AdditionalSource.Any())
                {
                    //var a1 = AdditionalSource.Where(x => x.additional_SourceId == 1).Sum(g => decimal.Parse(g.Amount)).ToString("F");
                    model2.ShramDanRakam = AdditionalSource.Where(x => x.additional_SourceId == 1).Sum(g => decimal.Parse(g.Amount)).ToString("F");
                    //var a2 = AdditionalSource.Where(x => x.additional_SourceId == 3).Sum(g => decimal.Parse(g.Amount)).ToString("f");
                    model2.upabhoktaRakam = AdditionalSource.Where(x => x.additional_SourceId == 3).Sum(g => decimal.Parse(g.Amount)).ToString("F");
                    if (model2.ShramDanRakam != null && model2.EstimatedBudget > 0)
                    {
                        var dec_ShramDan = Convert.ToDecimal(model2.ShramDanRakam);
                        if (dec_ShramDan > 0)
                        {
                            model2.ShramDanRakamPercentage = (dec_ShramDan / model2.EstimatedBudget) * 100;
                        }
                    }
                    if (model2.upabhoktaRakam != null && model2.EstimatedBudget > 0)
                    {
                        var dec_upabhoktaRakam = Convert.ToDecimal(model2.upabhoktaRakam);
                        if (dec_upabhoktaRakam > 0)
                        {
                            model2.upabhoktaRakamPerecntage = (dec_upabhoktaRakam / model2.EstimatedBudget) * 100;
                        }
                    }
                }
                //for budget and subBudget
                var obj_Khracha = ent.Kharcha_Entry.Where(x => x.Kharcha_Entry_Id == model2.KhrachaId).FirstOrDefault();
                if (obj_Khracha != null)
                {
                    model2.budgetId = obj_Khracha.BudgetId ?? 0;
                    model2.SubBudgetId = obj_Khracha.SubBudgetId ?? 0;
                    model2.WardID = obj_Khracha.ward??1;

                }
                var conten = ent.Karkatis.Where(x => x.tax_name == "कन्टजेन्सी").FirstOrDefault();
                if (conten!=null)
                {
                    model2.conti = conten.tax_Amount;
                    model2.contipercentage = conten.tax_percentage;
                }
                var amountaftertax = int.Parse(Utility.CommonUtility.totalSourceAmountbyPlaningEntryid(model2.Planning_Entry_Id ?? 1)) - int.Parse(Utility.CommonUtility.totaltaxAmountbyPlaningEntryid(model2.Planning_Entry_Id ?? 1));
                model2.AmtAftertax = amountaftertax;
                    //Ended
                //Ended
            }
            return View(model2);
            //return PartialView("_tipani", model2);
        }
        //end
        public ActionResult ForFarrakh(int id)
        {
            ProjectsSetupViewModel model2 = new ProjectsSetupViewModel();
            #region for Header 

            var nagarpalikaDetail = ent.Organization_Header_Setup.FirstOrDefault();
            if (nagarpalikaDetail != null)
            {
                model2.Organization_Name = nagarpalikaDetail.Organization_Name;
                model2.Organization_Type = nagarpalikaDetail.Organization_Type;
                model2.District_Name = nagarpalikaDetail.District_Name;
                model2.State_Country = nagarpalikaDetail.State_Country;
            }
            #endregion
            var data = ent.Planning_Entry.Where(x => x.Planning_Entry_Id == id)    // your starting point - table in the "from" statement
             .Join(ent.Project_Contract_BasicInfo, // the source table of the inner join
             Planning_Entry => Planning_Entry.Planning_Entry_Id,        // Select the primary key (the first part of the "on" clause in an sql "join" statement)
            Project_Contract_BasicInfo => Project_Contract_BasicInfo.Planning_Entry_Id,   // Select the foreign key (the second part of the "on" clause)
            (Planning_Entry, Project_Contract_BasicInfo) => new { Planning_Entry = Planning_Entry, Project_Contract_BasicInfo = Project_Contract_BasicInfo }).FirstOrDefault(); // selection

            if (data != null)
            {
                model2.Planning_Entry_Id = data.Planning_Entry.Planning_Entry_Id;
                model2.FiscalYearRecordId = data.Planning_Entry.FiscalYearRecordId ?? 0;
                model2.WorkArea = data.Planning_Entry.WorkAreaId ?? 0;
                model2.palnning = data.Planning_Entry.Planning_Id ?? 0;
                model2.KaryakramId = data.Planning_Entry.Karyakram_Id ?? 0;
                model2.EstimatedBudget = data.Planning_Entry.Planning_Estimated_Amount ?? 0;
                model2.PlaningEntTypess = data.Planning_Entry.PlanningEntryType;
                model2.KhrachaId = data.Planning_Entry.KhrachaEntry_Id ?? 0;
                model2.Start_Date = data.Project_Contract_BasicInfo.Start_Date;
                model2.End_Date = data.Project_Contract_BasicInfo.End_Date;
                model2.karydeshdate =Utility.CommonUtility.getNepaliDate(data.Planning_Entry.KaryadeshDate) ;

                model2.objOrganization_Detail_SetUpViewModel.Organization_Detail_Id = data.Project_Contract_BasicInfo.Organization_Detail_Id ?? 0;
                model2.Amount = Convert.ToDecimal(Utility.CommonUtility.totalSourceAmountbyPlaningEntryid(model2.Planning_Entry_Id ?? 0));
                if (model2.Amount > 0 && model2.EstimatedBudget > 0)
                {
                    model2.TotalKhrachaPercentage = (model2.Amount / model2.EstimatedBudget) * 100;

                }

                if (model2.PlaningEntTypess == "N")
                {
                    ViewBag.wardlist = ent.Planning_Entry_Ward_Detail.Where(x => x.Planning_Entry_Id == model2.Planning_Entry_Id).ToList();
                }
                else
                {
                    model2.WardID = ent.Kharcha_Entry.Where(x => x.Kharcha_Entry_Id == data.Planning_Entry.KhrachaEntry_Id).FirstOrDefault().ward ?? 0;
                }

                var organizationDetail = ent.Organization_Detail_SetUp.Where(x => x.Organization_Detail_Id == model2.objOrganization_Detail_SetUpViewModel.Organization_Detail_Id).FirstOrDefault();
                if (organizationDetail != null)
                {
                    model2.objOrganization_Detail_SetUpViewModel.Organization_Name_Nepali = organizationDetail.Organization_Name_Nepali;
                    var organizationHeadname_obj = ent.Organization_Upabhokta_Member_List.Where(x => x.Position == 1 && x.Organization_Detail_Id == model2.objOrganization_Detail_SetUpViewModel.Organization_Detail_Id).FirstOrDefault();
                    if (organizationHeadname_obj != null)
                    {
                        model2.organizationHeadName = organizationHeadname_obj.Padadhikari_Name;
                    }

                }
                //for shramdan and upabhoktaSamiti Rakam
                var AdditionalSource = ent.Project_Additional_source.Where(x => x.PlaningEntry_id == id).ToList();
                if (AdditionalSource.Any())
                {
                    //var a1 = AdditionalSource.Where(x => x.additional_SourceId == 1).Sum(g => decimal.Parse(g.Amount)).ToString("F");
                    model2.ShramDanRakam = AdditionalSource.Where(x => x.additional_SourceId == 1).Sum(g => decimal.Parse(g.Amount)).ToString("F");
                    //var a2 = AdditionalSource.Where(x => x.additional_SourceId == 3).Sum(g => decimal.Parse(g.Amount)).ToString("f");
                    model2.upabhoktaRakam = AdditionalSource.Where(x => x.additional_SourceId == 3).Sum(g => decimal.Parse(g.Amount)).ToString("F");
                    if (model2.ShramDanRakam != null && model2.EstimatedBudget > 0)
                    {
                        var dec_ShramDan = Convert.ToDecimal(model2.ShramDanRakam );
                        if (dec_ShramDan > 0)
                        {
                            model2.ShramDanRakamPercentage = (dec_ShramDan / model2.EstimatedBudget) * 100;
                        }
                    }
                    if (model2.upabhoktaRakam != null && model2.EstimatedBudget > 0)
                    {
                        var dec_upabhoktaRakam = Convert.ToDecimal(model2.upabhoktaRakam);
                        if (dec_upabhoktaRakam > 0)
                        {
                            model2.ShramDanRakamPercentage = (dec_upabhoktaRakam / model2.EstimatedBudget) * 100;
                        }
                    }
                }
                //for budget and subBudget
                var obj_Khracha = ent.Kharcha_Entry.Where(x => x.Kharcha_Entry_Id == model2.KhrachaId).FirstOrDefault();
                if (obj_Khracha != null)
                {
                    model2.budgetId = obj_Khracha.BudgetId ?? 0;
                    model2.SubBudgetId = obj_Khracha.SubBudgetId ?? 0;

                }




                //Ended
                //Ended
            }

            return PartialView("_ForFarrakh", model2);

        }
        //विषय: योजना स्वीकृत सम्बनधमा ।
        public ActionResult Tipani2(int id , int TypeId )
        {
            ProjectsSetupViewModel model2 = new ProjectsSetupViewModel();
            #region for Header 

            var nagarpalikaDetail = ent.Organization_Header_Setup.FirstOrDefault();
            if (nagarpalikaDetail != null)
            {
                model2.Organization_Name = nagarpalikaDetail.Organization_Name;
                model2.Organization_Type = nagarpalikaDetail.Organization_Type;
                model2.District_Name = nagarpalikaDetail.District_Name;
                model2.State_Country = nagarpalikaDetail.State_Country;
            }
            #endregion
            var data = ent.Planning_Entry.Where(x => x.Planning_Entry_Id == id)    // your starting point - table in the "from" statement
             .Join(ent.Project_Contract_BasicInfo, // the source table of the inner join
             Planning_Entry => Planning_Entry.Planning_Entry_Id,        // Select the primary key (the first part of the "on" clause in an sql "join" statement)
            Project_Contract_BasicInfo => Project_Contract_BasicInfo.Planning_Entry_Id,   // Select the foreign key (the second part of the "on" clause)
            (Planning_Entry, Project_Contract_BasicInfo) => new { Planning_Entry = Planning_Entry, Project_Contract_BasicInfo = Project_Contract_BasicInfo }).FirstOrDefault(); // selection

            if (data != null)
            {
                model2.Planning_Entry_Id = data.Planning_Entry.Planning_Entry_Id;
                model2.FiscalYearRecordId = data.Planning_Entry.FiscalYearRecordId ?? 0;
                model2.WorkArea = data.Planning_Entry.WorkAreaId ?? 0;
                model2.palnning = data.Planning_Entry.Planning_Id ?? 0;
                model2.KaryakramId = data.Planning_Entry.Karyakram_Id ?? 0;
                model2.EstimatedBudget = data.Planning_Entry.Planning_Estimated_Amount ?? 0;
                model2.PlaningEntTypess = data.Planning_Entry.PlanningEntryType;
                model2.KhrachaId = data.Planning_Entry.KhrachaEntry_Id ?? 0;
                model2.Start_Date = data.Project_Contract_BasicInfo.Start_Date;
                model2.End_Date = data.Project_Contract_BasicInfo.End_Date;
                model2.karydeshdate = Utility.CommonUtility.getNepaliDate(data.Planning_Entry.KaryadeshDate);

                model2.objOrganization_Detail_SetUpViewModel.Organization_Detail_Id = data.Project_Contract_BasicInfo.Organization_Detail_Id ?? 0;
                model2.Amount = Convert.ToDecimal(Utility.CommonUtility.totalSourceAmountbyPlaningEntryid(model2.Planning_Entry_Id ?? 0));
                if (model2.Amount > 0 && model2.EstimatedBudget > 0)
                {
                    model2.TotalKhrachaPercentage = (model2.Amount / model2.EstimatedBudget) * 100;

                }

                if (model2.PlaningEntTypess == "N")
                {
                    ViewBag.wardlist = ent.Planning_Entry_Ward_Detail.Where(x => x.Planning_Entry_Id == model2.Planning_Entry_Id).ToList();
                }
                else
                {
                    model2.WardID = ent.Kharcha_Entry.Where(x => x.Kharcha_Entry_Id == data.Planning_Entry.KhrachaEntry_Id).FirstOrDefault().ward ?? 0;
                }

                var organizationDetail = ent.Organization_Detail_SetUp.Where(x => x.Organization_Detail_Id == model2.objOrganization_Detail_SetUpViewModel.Organization_Detail_Id).FirstOrDefault();
                if (organizationDetail != null)
                {
                    model2.objOrganization_Detail_SetUpViewModel.Organization_Name_Nepali = organizationDetail.Organization_Name_Nepali;
                    var organizationHeadname_obj = ent.Organization_Upabhokta_Member_List.Where(x => x.Position == 1 && x.Organization_Detail_Id == model2.objOrganization_Detail_SetUpViewModel.Organization_Detail_Id).FirstOrDefault();
                    if (organizationHeadname_obj != null)
                    {
                        model2.organizationHeadName = organizationHeadname_obj.Padadhikari_Name;
                    }

                }
                //for shramdan and upabhoktaSamiti Rakam
                var AdditionalSource = ent.Project_Additional_source.Where(x => x.PlaningEntry_id == id).ToList();
                if (AdditionalSource.Any())
                {
                    //var a1 = AdditionalSource.Where(x => x.additional_SourceId == 1).Sum(g => decimal.Parse(g.Amount)).ToString("F");
                    model2.ShramDanRakam = AdditionalSource.Where(x => x.additional_SourceId == 1).Sum(g => decimal.Parse(g.Amount)).ToString("F");
                    //var a2 = AdditionalSource.Where(x => x.additional_SourceId == 3).Sum(g => decimal.Parse(g.Amount)).ToString("f");
                    model2.upabhoktaRakam = AdditionalSource.Where(x => x.additional_SourceId == 3).Sum(g => decimal.Parse(g.Amount)).ToString("F");
                    if (model2.ShramDanRakam != null)
                    {
                        var dec_ShramDan = Convert.ToDecimal(model2.ShramDanRakam);
                        if (dec_ShramDan > 0 && model2.EstimatedBudget > 0)
                        {
                            model2.ShramDanRakamPercentage = (dec_ShramDan / model2.EstimatedBudget) * 100;
                        }
                    }
                    if (model2.upabhoktaRakam != null)
                    {
                        var dec_upabhoktaRakam = Convert.ToDecimal(model2.upabhoktaRakam);
                        if (dec_upabhoktaRakam > 0 && model2.EstimatedBudget > 0)
                        {
                            model2.ShramDanRakamPercentage = (dec_upabhoktaRakam / model2.EstimatedBudget) * 100;
                        }
                    }
                }
                //for budget and subBudget
                var obj_Khracha = ent.Kharcha_Entry.Where(x => x.Kharcha_Entry_Id == model2.KhrachaId).FirstOrDefault();
                if (obj_Khracha != null)
                {
                    model2.budgetId = obj_Khracha.BudgetId ?? 0;
                    model2.SubBudgetId = obj_Khracha.SubBudgetId ?? 0;
                    model2.Chalupungi = obj_Khracha.Chalu_Punji ?? 0;

                }




                //Ended
                //Ended
            }

            if (TypeId == 1)
            {
                return PartialView("tipani2", model2);
            }
            else 
            {
            return PartialView("SamjhauthaGariPau_Tipani", model2);
            }    
        }


        public ActionResult Tipani3Maydthap(int id)
        {
            ProjectsSetupViewModel model2 = new ProjectsSetupViewModel();
            #region for Header 

            var nagarpalikaDetail = ent.Organization_Header_Setup.FirstOrDefault();
            if (nagarpalikaDetail != null)
            {
                model2.Organization_Name = nagarpalikaDetail.Organization_Name;
                model2.Organization_Type = nagarpalikaDetail.Organization_Type;
                model2.District_Name = nagarpalikaDetail.District_Name;
                model2.State_Country = nagarpalikaDetail.State_Country;
            }
            #endregion
            var data = ent.Planning_Entry.Where(x => x.Planning_Entry_Id == id)    // your starting point - table in the "from" statement
             .Join(ent.Project_Contract_BasicInfo, // the source table of the inner join
             Planning_Entry => Planning_Entry.Planning_Entry_Id,        // Select the primary key (the first part of the "on" clause in an sql "join" statement)
            Project_Contract_BasicInfo => Project_Contract_BasicInfo.Planning_Entry_Id,   // Select the foreign key (the second part of the "on" clause)
            (Planning_Entry, Project_Contract_BasicInfo) => new { Planning_Entry = Planning_Entry, Project_Contract_BasicInfo = Project_Contract_BasicInfo }).FirstOrDefault(); // selection

            if (data != null)
            {
                model2.Planning_Entry_Id = data.Planning_Entry.Planning_Entry_Id;
                model2.FiscalYearRecordId = data.Planning_Entry.FiscalYearRecordId ?? 0;
                model2.WorkArea = data.Planning_Entry.WorkAreaId ?? 0;
                model2.palnning = data.Planning_Entry.Planning_Id ?? 0;
                model2.KaryakramId = data.Planning_Entry.Karyakram_Id ?? 0;
                model2.EstimatedBudget = data.Planning_Entry.Planning_Estimated_Amount ?? 0;
                model2.PlaningEntTypess = data.Planning_Entry.PlanningEntryType;
                model2.KhrachaId = data.Planning_Entry.KhrachaEntry_Id ?? 0;
                model2.Start_Date = data.Project_Contract_BasicInfo.Start_Date;
                model2.End_Date = data.Project_Contract_BasicInfo.End_Date;
                model2.karydeshdate = Utility.CommonUtility.getNepaliDate(data.Planning_Entry.KaryadeshDate);

                model2.objOrganization_Detail_SetUpViewModel.Organization_Detail_Id = data.Project_Contract_BasicInfo.Organization_Detail_Id ?? 0;
                model2.Amount = Convert.ToDecimal(Utility.CommonUtility.totalSourceAmountbyPlaningEntryid(model2.Planning_Entry_Id ?? 0));
                model2.TotalKhracha= Convert.ToDecimal(Utility.CommonUtility.GetToTalKhrachaWithAdditionalSource(model2.Planning_Entry_Id ?? 0));
                if (model2.Amount > 0 && model2.EstimatedBudget > 0)
                {
                    model2.TotalKhrachaPercentage = (model2.Amount / model2.EstimatedBudget) * 100;

                }

                if (model2.PlaningEntTypess == "N")
                {
                    ViewBag.wardlist = ent.Planning_Entry_Ward_Detail.Where(x => x.Planning_Entry_Id == model2.Planning_Entry_Id).ToList();
                }
                else
                {
                    model2.WardID = ent.Kharcha_Entry.Where(x => x.Kharcha_Entry_Id == data.Planning_Entry.KhrachaEntry_Id).FirstOrDefault().ward ?? 0;
                }

                var organizationDetail = ent.Organization_Detail_SetUp.Where(x => x.Organization_Detail_Id == model2.objOrganization_Detail_SetUpViewModel.Organization_Detail_Id).FirstOrDefault();
                if (organizationDetail != null)
                {
                    model2.objOrganization_Detail_SetUpViewModel.Organization_Name_Nepali = organizationDetail.Organization_Name_Nepali;
                    var organizationHeadname_obj = ent.Organization_Upabhokta_Member_List.Where(x => x.Position == 1 && x.Organization_Detail_Id == model2.objOrganization_Detail_SetUpViewModel.Organization_Detail_Id).FirstOrDefault();
                    if (organizationHeadname_obj != null)
                    {
                        model2.organizationHeadName = organizationHeadname_obj.Padadhikari_Name;
                    }

                }
                //for shramdan and upabhoktaSamiti Rakam
                var AdditionalSource = ent.Project_Additional_source.Where(x => x.PlaningEntry_id == id).ToList();
                if (AdditionalSource.Any())
                {
                    //var a1 = AdditionalSource.Where(x => x.additional_SourceId == 1).Sum(g => decimal.Parse(g.Amount)).ToString("F");
                    model2.ShramDanRakam = AdditionalSource.Where(x => x.additional_SourceId == 1).Sum(g => decimal.Parse(g.Amount)).ToString("F");
                    //var a2 = AdditionalSource.Where(x => x.additional_SourceId == 3).Sum(g => decimal.Parse(g.Amount)).ToString("f");
                    model2.upabhoktaRakam = AdditionalSource.Where(x => x.additional_SourceId == 3).Sum(g => decimal.Parse(g.Amount)).ToString("F");
                    if (model2.ShramDanRakam != null)
                    {
                        var dec_ShramDan = Convert.ToDecimal(model2.ShramDanRakam);
                        if (dec_ShramDan > 0 && model2.EstimatedBudget > 0)
                        {
                            model2.ShramDanRakamPercentage = (dec_ShramDan / model2.EstimatedBudget) * 100;
                        }
                    }
                    if (model2.upabhoktaRakam != null)
                    {
                        var dec_upabhoktaRakam = Convert.ToDecimal(model2.upabhoktaRakam);
                        if (dec_upabhoktaRakam > 0 && model2.EstimatedBudget > 0)
                        {
                            model2.ShramDanRakamPercentage = (dec_upabhoktaRakam / model2.EstimatedBudget) * 100;
                        }
                    }
                }
                //for budget and subBudget
                var obj_Khracha = ent.Kharcha_Entry.Where(x => x.Kharcha_Entry_Id == model2.KhrachaId).FirstOrDefault();
                if (obj_Khracha != null)
                {
                    model2.budgetId = obj_Khracha.BudgetId ?? 0;
                    model2.SubBudgetId = obj_Khracha.SubBudgetId ?? 0;
                    model2.Chalupungi = obj_Khracha.Chalu_Punji ?? 0;

                }



                                            #region for BhuKtani
                            var Obj_Bhuktani = ent.Bhuktanis.Where(x => x.PlanningEntry_Id == id).ToList();
                            if (Obj_Bhuktani.Any())
                            {
                                decimal TotalBhuktaniRakam = 00;
                                decimal RemainingBhuktaniRakam = 00;
                                decimal number = 00;
                                //decimal KharchaNumber = 00;
                                foreach (var itemBhuktani in Obj_Bhuktani)
                                {
                                    var BhuktaniAmount = Decimal.TryParse(itemBhuktani.BhuktaniAmount, out number) ? number : 0;
                                    TotalBhuktaniRakam += BhuktaniAmount;
                                }
                               // var dec_totalKhracha =  ? KharchaNumber : 0;
                                model2.HallSammaKoKhracha = TotalBhuktaniRakam.ToString("0.##");
                                RemainingBhuktaniRakam = model2.TotalKhracha - TotalBhuktaniRakam;
                                RemainingBhuktaniRakam = RemainingBhuktaniRakam >= 0 ? RemainingBhuktaniRakam : 0;
                                model2.BhuktaniAmountLeft = RemainingBhuktaniRakam.ToString("0.##");
                            }
                #endregion
                //Ended

                #region for ExtendedDate
                var obj_extDate = ent.Planning_ExtendedDate.Where(x => x.PlanningId == id).ToList();
                if (obj_extDate.Any())
                {
                    foreach (var item in obj_extDate)
                    {
                    model2.ExtendedDate = item.ExtendedDate;
                    }
                }
                #endregion
                //Ended
            }

            return PartialView("_Tipani3Maydthap", model2);

        }

        //for adding extedndeddate
        public ActionResult PlanningEndDateExtendForm(int id)
        {
            EndDtaeExtended model = new EndDtaeExtended();
            model.Planning_Entry_Id = id;
            model.EndDtaeExtendedList = pro.getListForAdditionDate(id);
            return PartialView("_PlanningEndDateExtendForm", model);

        }
        [HttpPost]
        public JsonResult PlanningEndDateExtendForm(EndDtaeExtended model )
        {
            // EndDtaeExtended model = new EndDtaeExtended();

             pro.insertUpdate(model);
            if (pro.insertUpdate(model))
            {
                return Json(new { success = true, msg = "Successfully updating Item" }, JsonRequestBehavior.AllowGet);

            }
            else
            {
                return Json(new { success = false, msg = "Error" }, JsonRequestBehavior.AllowGet);
            }

            //return PartialView("_PlanningEndDateExtendForm", model);

        }
        public ActionResult AddMoreEndDates()
        {
            EndDtaeExtended model = new EndDtaeExtended();
            return PartialView("_AddEndDates", model);
        }

       
        //for sateybati nagarpaklica Bhuktani tipani 
        public ActionResult Tipani4(int id ,int bhuktaniId ,int bhuktaniIdType)
        {
            ProjectsSetupViewModel model2 = new ProjectsSetupViewModel();
            #region for Header 

            var nagarpalikaDetail = ent.Organization_Header_Setup.FirstOrDefault();
            if (nagarpalikaDetail != null)
            {
                model2.Organization_Name = nagarpalikaDetail.Organization_Name;
                model2.Organization_Type = nagarpalikaDetail.Organization_Type;
                model2.District_Name = nagarpalikaDetail.District_Name;
                model2.State_Country = nagarpalikaDetail.State_Country;
            }
            #endregion
            var data = ent.Planning_Entry.Where(x => x.Planning_Entry_Id == id)    // your starting point - table in the "from" statement
             .Join(ent.Project_Contract_BasicInfo, // the source table of the inner join
             Planning_Entry => Planning_Entry.Planning_Entry_Id,        // Select the primary key (the first part of the "on" clause in an sql "join" statement)
            Project_Contract_BasicInfo => Project_Contract_BasicInfo.Planning_Entry_Id,   // Select the foreign key (the second part of the "on" clause)
            (Planning_Entry, Project_Contract_BasicInfo) => new { Planning_Entry = Planning_Entry, Project_Contract_BasicInfo = Project_Contract_BasicInfo }).FirstOrDefault(); // selection

            if (data != null)
            {
                model2.Planning_Entry_Id = data.Planning_Entry.Planning_Entry_Id;
                model2.FiscalYearRecordId = data.Planning_Entry.FiscalYearRecordId ?? 0;
                model2.WorkArea = data.Planning_Entry.WorkAreaId ?? 0;
                model2.palnning = data.Planning_Entry.Planning_Id ?? 0;
                model2.KaryakramId = data.Planning_Entry.Karyakram_Id ?? 0;
                model2.EstimatedBudget = data.Planning_Entry.Planning_Estimated_Amount ?? 0;
                model2.PlaningEntTypess = data.Planning_Entry.PlanningEntryType;
                model2.KhrachaId = data.Planning_Entry.KhrachaEntry_Id ?? 0;
                model2.Start_Date = data.Project_Contract_BasicInfo.Start_Date;
                model2.End_Date = data.Project_Contract_BasicInfo.End_Date;
                model2.karydeshdate = Utility.CommonUtility.getNepaliDate(data.Planning_Entry.KaryadeshDate);

                model2.objOrganization_Detail_SetUpViewModel.Organization_Detail_Id = data.Project_Contract_BasicInfo.Organization_Detail_Id ?? 0;
                model2.Amount = Convert.ToDecimal(Utility.CommonUtility.totalSourceAmountbyPlaningEntryid(model2.Planning_Entry_Id ?? 0));
                model2.TotalKhracha = Convert.ToDecimal(Utility.CommonUtility.GetToTalKhrachaWithAdditionalSource(model2.Planning_Entry_Id ?? 0));
                if (model2.Amount > 0 && model2.EstimatedBudget > 0)
                {
                    model2.TotalKhrachaPercentage = (model2.Amount / model2.EstimatedBudget) * 100;

                }

                if (model2.PlaningEntTypess == "N")
                {
                    ViewBag.wardlist = ent.Planning_Entry_Ward_Detail.Where(x => x.Planning_Entry_Id == model2.Planning_Entry_Id).ToList();
                }
                else
                {
                    model2.WardID = ent.Kharcha_Entry.Where(x => x.Kharcha_Entry_Id == data.Planning_Entry.KhrachaEntry_Id).FirstOrDefault().ward ?? 0;
                }

                var organizationDetail = ent.Organization_Detail_SetUp.Where(x => x.Organization_Detail_Id == model2.objOrganization_Detail_SetUpViewModel.Organization_Detail_Id).FirstOrDefault();
                if (organizationDetail != null)
                {
                    model2.objOrganization_Detail_SetUpViewModel.Organization_Name_Nepali = organizationDetail.Organization_Name_Nepali;
                    var organizationHeadname_obj = ent.Organization_Upabhokta_Member_List.Where(x => x.Position == 1 && x.Organization_Detail_Id == model2.objOrganization_Detail_SetUpViewModel.Organization_Detail_Id).FirstOrDefault();
                    if (organizationHeadname_obj != null)
                    {
                        model2.organizationHeadName = organizationHeadname_obj.Padadhikari_Name;
                    }

                }
                //for shramdan and upabhoktaSamiti Rakam
                var AdditionalSource = ent.Project_Additional_source.Where(x => x.PlaningEntry_id == id).ToList();
                if (AdditionalSource.Any())
                {
                    //var a1 = AdditionalSource.Where(x => x.additional_SourceId == 1).Sum(g => decimal.Parse(g.Amount)).ToString("F");
                    model2.ShramDanRakam = AdditionalSource.Where(x => x.additional_SourceId == 1).Sum(g => decimal.Parse(g.Amount)).ToString("F");
                    //var a2 = AdditionalSource.Where(x => x.additional_SourceId == 3).Sum(g => decimal.Parse(g.Amount)).ToString("f");
                    model2.upabhoktaRakam = AdditionalSource.Where(x => x.additional_SourceId == 3).Sum(g => decimal.Parse(g.Amount)).ToString("F");
                    model2.billdoorhazirRakam=AdditionalSource.Where(x=>x.additional_SourceId==4).Sum(g => decimal.Parse(g.Amount)).ToString("F");
                    if (model2.ShramDanRakam != null)
                    {
                        var dec_ShramDan = Convert.ToDecimal(model2.ShramDanRakam);
                        if (dec_ShramDan > 0 && model2.EstimatedBudget > 0)
                        {
                            model2.ShramDanRakamPercentage = (dec_ShramDan / model2.EstimatedBudget) * 100;
                        }
                    }
                    if (model2.upabhoktaRakam != null)
                    {
                        var dec_upabhoktaRakam = Convert.ToDecimal(model2.upabhoktaRakam);
                        if (dec_upabhoktaRakam > 0 && model2.EstimatedBudget > 0)
                        {
                            model2.ShramDanRakamPercentage = (dec_upabhoktaRakam / model2.EstimatedBudget) * 100;
                        }
                    }
                  
                    
                }
                //for budget and subBudget
                var obj_Khracha = ent.Kharcha_Entry.Where(x => x.Kharcha_Entry_Id == model2.KhrachaId).FirstOrDefault();
                if (obj_Khracha != null)
                {
                    model2.budgetId = obj_Khracha.BudgetId ?? 0;
                    model2.SubBudgetId = obj_Khracha.SubBudgetId ?? 0;
                    model2.Chalupungi = obj_Khracha.Chalu_Punji ?? 0;

                }

                //for signaturedate
                var shratha = ent.ProjectEntry_SharthaMemberDeatail.Where(x => x.PlaningEntry_Id == id).FirstOrDefault();
                if (shratha != null)
                {
                    model2.MniciaplitySignatureDate = shratha.MniciaplitySignatureDate;
                }

                #region For bhuktani tipani 

                var obj_Bhuktani = ent.Bhuktanis.Where(x => x.PlanningEntry_Id == id && x.BhuktaniPrakar_Id == bhuktaniIdType).FirstOrDefault();
                if (obj_Bhuktani!=null)
                {
                    model2.BhuktaniType = obj_Bhuktani.BhuktaniPrakar_Id??0;
                    model2.BhuktaniAmount = obj_Bhuktani.BhuktaniAmount; 
                    model2.ActualBhuktaniAmount=obj_Bhuktani.ActualBhuktaniAmount;
                    model2.KamKoMuleankan = obj_Bhuktani.KamKoMuleanKan;

                    #region For nikasha diyeko rakam 

                    var obj_nikasha = ent.Bhuktanis.Where(x => x.PlanningEntry_Id == id && x.BhuktaniPrakar_Id == 2).FirstOrDefault();
                    if (obj_nikasha!=null)
                    {
                        model2.NikashaRakam = obj_nikasha.ActualBhuktaniAmount;
                    }
                    #endregion
                    var obj_BhuktaniKarkati = ent.BhuktaniDetails.Where(x => x.Bhuktani_Id == bhuktaniId).ToList();
                    if (obj_BhuktaniKarkati.Any())
                    {
                        model2.Bhuktanicontengencies = obj_BhuktaniKarkati.Where(x=>x.Karkatti_Id==1).Sum(x => decimal.Parse(x.KarkattiAmount)).ToString();
                        model2.BhuktaniBahalKarRakam = obj_BhuktaniKarkati.Where(x => x.Karkatti_Id == 5).Sum(x => decimal.Parse(x.KarkattiAmount)).ToString();
                        model2.BhuktaniAgrimKarRakam = obj_BhuktaniKarkati.Where(x => x.Karkatti_Id == 4).Sum(x => decimal.Parse(x.KarkattiAmount)).ToString();
                        model2.BhuktaniMaramrSamarRakam = obj_BhuktaniKarkati.Where(x => x.Karkatti_Id == 2).Sum(x => decimal.Parse(x.KarkattiAmount)).ToString();
                    }
                }

                #endregion

            }

            return PartialView("tipani4", model2);
        }

        public ActionResult LetterFromUpovoktaSamitiBankDetails(int id)
        {
            ProjectsSetupViewModel model = new ProjectsSetupViewModel();
            model = Ppro.GetReportByPlainingId(id);
            return View(model);
        }
        public ActionResult PlanningEntryDate(int id,int pid)
        {
            PlanningEntryViewModel model = new PlanningEntryViewModel();
             model = pro.getPlanningEntryDates(id,pid);
            model.Planning_Entry_Id = id;
           model.PlanningId = pid;


            return View(model);
        }
        [HttpPost]
        public ActionResult PlanningEntryDate(PlanningEntryViewModel model)
        {
            //PlanningEntryViewModel model = new PlanningEntryViewModel();
              var a= pro.InsertUpdatePlannigEntryDate(model);
            //   return View(model);]
           return RedirectToAction("tipaniindex");
        }
        //mahakali report


        public ActionResult MahakaliTipani(int id)
        {
            PlanningEntryViewModel model = new PlanningEntryViewModel();
            ProjectsSetupViewModel model2 = new ProjectsSetupViewModel();
            PLANNINGEntities ent = new PLANNINGEntities();
            #region for Header
            var nagarpalikaDetail = ent.Organization_Header_Setup.FirstOrDefault();
            if (nagarpalikaDetail != null)
            {
                model2.Organization_Name = nagarpalikaDetail.Organization_Name;
                model2.Organization_Type = nagarpalikaDetail.Organization_Type;
                model2.District_Name = nagarpalikaDetail.District_Name;
                model2.State_Country = nagarpalikaDetail.State_Country;
            }
            #endregion
            var data = ent.Planning_Entry.Where(x => x.Planning_Entry_Id == id)    // your starting point - table in the "from" statement
             .Join(ent.Project_Contract_BasicInfo, // the source table of the inner join
             Planning_Entry => Planning_Entry.Planning_Entry_Id,        // Select the primary key (the first part of the "on" clause in an sql "join" statement)
            Project_Contract_BasicInfo => Project_Contract_BasicInfo.Planning_Entry_Id,   // Select the foreign key (the second part of the "on" clause)
            (Planning_Entry, Project_Contract_BasicInfo) => new { Planning_Entry = Planning_Entry, Project_Contract_BasicInfo = Project_Contract_BasicInfo }).FirstOrDefault(); // selection
            if (data != null)
            {
                model2.Planning_Entry_Id = data.Planning_Entry.Planning_Entry_Id;
                model2.FiscalYearRecordId = data.Planning_Entry.FiscalYearRecordId ?? 0;
                model2.WorkArea = data.Planning_Entry.WorkAreaId ?? 0;
                model2.palnning = data.Planning_Entry.Planning_Id ?? 0;
                model2.KaryakramId = data.Planning_Entry.Karyakram_Id ?? 0;
                model2.EstimatedBudget = data.Planning_Entry.Planning_Estimated_Amount ?? 0;
                model2.PlaningEntTypess = data.Planning_Entry.PlanningEntryType;
                model2.KhrachaId = data.Planning_Entry.KhrachaEntry_Id ?? 0;
                model2.Start_Date = data.Project_Contract_BasicInfo.Start_Date;
                model2.objOrganization_Detail_SetUpViewModel.Organization_Detail_Id = data.Project_Contract_BasicInfo.Organization_Detail_Id ?? 0;
                model2.Amount = Convert.ToDecimal(Utility.CommonUtility.totalSourceAmountbyPlaningEntryid(model2.Planning_Entry_Id ?? 0));
                if (model2.Amount > 0 && model2.EstimatedBudget > 0)
                {
                    model2.TotalKhrachaPercentage = (model2.Amount / model2.EstimatedBudget) * 100;
                }
                if (model2.PlaningEntTypess == "N")
                {
                    ViewBag.wardlist = ent.Planning_Entry_Ward_Detail.Where(x => x.Planning_Entry_Id == model2.Planning_Entry_Id).ToList();
                }
                else
                {
                    model2.WardID = ent.Kharcha_Entry.Where(x => x.Kharcha_Entry_Id == data.Planning_Entry.KhrachaEntry_Id).FirstOrDefault().ward ?? 0;
                }
                var organizationDetail = ent.Organization_Detail_SetUp.Where(x => x.Organization_Detail_Id == model2.objOrganization_Detail_SetUpViewModel.Organization_Detail_Id).FirstOrDefault();
                if (organizationDetail != null)
                {
                    model2.objOrganization_Detail_SetUpViewModel.Organization_Name_Nepali = organizationDetail.Organization_Name_Nepali;
                    var organizationHeadname_obj = ent.Organization_Upabhokta_Member_List.Where(x => x.Position == 1 && x.Organization_Detail_Id == model2.objOrganization_Detail_SetUpViewModel.Organization_Detail_Id).FirstOrDefault();
                    if (organizationHeadname_obj != null)
                    {
                        model2.organizationHeadName = organizationHeadname_obj.Padadhikari_Name;
                    }
                }
                //for shramdan and upabhoktaSamiti Rakam
                var AdditionalSource = ent.Project_Additional_source.Where(x => x.PlaningEntry_id == id).ToList();
                if (AdditionalSource.Any())
                {
                    //var a1 = AdditionalSource.Where(x => x.additional_SourceId == 1).Sum(g => decimal.Parse(g.Amount)).ToString("F");
                    model2.ShramDanRakam = AdditionalSource.Where(x => x.additional_SourceId == 1).Sum(g => decimal.Parse(g.Amount)).ToString("F");
                    //var a2 = AdditionalSource.Where(x => x.additional_SourceId == 3).Sum(g => decimal.Parse(g.Amount)).ToString("f");
                    model2.upabhoktaRakam = AdditionalSource.Where(x => x.additional_SourceId == 3).Sum(g => decimal.Parse(g.Amount)).ToString("F");
                    if (model2.ShramDanRakam != null && model2.EstimatedBudget > 0)
                    {
                        var dec_ShramDan = Convert.ToDecimal(model2.ShramDanRakam);
                        if (dec_ShramDan > 0)
                        {
                            model2.ShramDanRakamPercentage = (dec_ShramDan / model2.EstimatedBudget) * 100;
                        }
                    }
                    if (model2.upabhoktaRakam != null && model2.EstimatedBudget > 0)
                    {
                        var dec_upabhoktaRakam = Convert.ToDecimal(model2.upabhoktaRakam);
                        if (dec_upabhoktaRakam > 0)
                        {
                            model2.upabhoktaRakamPerecntage = (dec_upabhoktaRakam / model2.EstimatedBudget) * 100;
                        }
                    }
                }
                //for budget and subBudget
                var obj_Khracha = ent.Kharcha_Entry.Where(x => x.Kharcha_Entry_Id == model2.KhrachaId).FirstOrDefault();
                if (obj_Khracha != null)
                {
                    model2.budgetId = obj_Khracha.BudgetId ?? 0;
                    model2.SubBudgetId = obj_Khracha.SubBudgetId ?? 0;
                    model2.KhrachaCode = obj_Khracha.Kharcha_Code;
                }
                //Ended
                //Ended
            }
            return PartialView("MAhakaliTipani4", model2);
        }



        // सिस्ने ----- उपभोक्ता समितिको खाता सन्चालन सम्बन्धमा
        public ActionResult SisneLetterFromUpovoktaSamitiBankDetails(int id)
        {
            ProjectsSetupViewModel model = new ProjectsSetupViewModel();
            model = Ppro.GetReportByPlainingId(id);
            return View(model);

        }
    }
}