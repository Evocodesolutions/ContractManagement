using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Planning.Areas.Admin.Providers.KharchaEntryProvider;
using Planning.Areas.Admin.Models.KharchaEntryViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Controllers.KharchaEntryController
{
    [Authorize]
    public class KharchaEntryController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        KharchaEntryProvider pro = new KharchaEntryProvider();
        // GET: Admin/KharchaEntry
        public ActionResult Index(int? fiscalyearid, int? WorkArea_Id, int? planningId, string PlaningEntrytypeID ,bool? karyeneanStatus, int? ward,  int? Page)
        {
            int Paged = (Page ?? 0) <= 0 ? 1 : Page.Value;
            KharchaEntryViewModel model = new KharchaEntryViewModel();
            model.Pager.CurrentPage = Paged;
            model.Pager.PageSize = 10;
            model.KharchaEntryViewModelList = pro.KharchaEntryList();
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
            if (ward != null)
            {
                model.KharchaEntryViewModelList = model.KharchaEntryViewModelList.Where(x => x.ward == ward).ToList();
            }
            if (!String.IsNullOrEmpty(PlaningEntrytypeID))
            {
                model.KharchaEntryViewModelList = model.KharchaEntryViewModelList.Where(x => x.PlanningEntryType == PlaningEntrytypeID).ToList();

            }
            if (karyeneanStatus != null)
            {
                model.KharchaEntryViewModelList = model.KharchaEntryViewModelList.Where(x => x.karyeneanStatus == karyeneanStatus).ToList();
            }
            model.Pager.TotalItems = model.KharchaEntryViewModelList.Count();
            model.KharchaEntryViewModelList = model.KharchaEntryViewModelList.Skip((Paged - 1) * 10).Take(10).ToList();
            return View(model);
        }
        public ActionResult Create()
        {
            try
            {
                KharchaEntryViewModel model = new KharchaEntryViewModel();
                var activenagarpalika = ent.Municipality_Setup.Where(x => x.isActive == true).FirstOrDefault();
                if (activenagarpalika!=null)
                {
                    var mun_id = activenagarpalika.Municipality_ID;
                    var wardlist = ent.Ward_Setup.Where(x => x.Municipality_Id == mun_id && x.DeletedDate==null).ToList();
                    var wardllistDropdown = Utility.CommonUtility.GetDropDownList<Ward_Setup>("Ward_Name_Nepali", "Ward_Id", wardlist, "3");
                    ViewBag.wardllistDropdown = wardllistDropdown;
                    return View(model);
                 
                }
                else
                {
                    var wardlist = ent.Ward_Setup.Where(x=>x.DeletedDate==null).ToList();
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

        [HttpPost]
        public ActionResult Create(KharchaEntryViewModel model)
        {
            model.Fiscal_Year_Record_Id = Utility.CommonUtility.GetCurrentFiscalYearId();
            if (ModelState.IsValid)
            {

                pro.InsertKharchaEntry(model);
            }
            else
            {
            }
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            KharchaEntryViewModel model = new KharchaEntryViewModel();
            var activenagarpalika = ent.Municipality_Setup.Where(x => x.isActive == true).FirstOrDefault().Municipality_ID;
            var wardlist = ent.Ward_Setup.Where(x => x.Municipality_Id == activenagarpalika).ToList();
            var wardllistDropdown = Utility.CommonUtility.GetDropDownList<Ward_Setup>("Ward_Name_Nepali", "Ward_Id", wardlist, "3");
            ViewBag.wardllistDropdown = wardllistDropdown;
            model = pro.GetKharchaEntry(id).SingleOrDefault();
            model.KharchaSourceList = pro.GetKharchaSourceList(id);
            return View(model);
        }

        [HttpPost]
        public ActionResult Edit(KharchaEntryViewModel model)
        {
            model.Fiscal_Year_Record_Id = Utility.CommonUtility.GetCurrentFiscalYearId();
            if (ModelState.IsValid)
            {
                pro.UpdateKharchaEntry(model);
            }
            else
            {
            }
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            if (pro.DeleteKharchaEntry(id))
            {
                TempData["SuccessMsg"] = "सफल भयो";
            }
            else
            {
                TempData["Msg"] = "असफल भयो ";
            }
            return RedirectToAction("Index");
        }

        public ActionResult AddMore()
        {
            KharchaEntryViewModel model = new KharchaEntryViewModel();
            return PartialView("_KharchaSource", model);
        }

        public JsonResult getsourcermaing(int Source_Id, int Source_Sub_Type_Id, int Source_Type_Id)
        {
            string[] Sourcearray = new string[3];
            var amountonsorcelist = ent.Budget_Entry_Source_Detail.Where(x => x.Source_Id == Source_Id && x.Source_Sub_Type_Id == Source_Sub_Type_Id && x.Source_Type_Id == Source_Type_Id).ToList();
            //     var amountonsorcelist = ent.Budget_Entry_Source_Detail.Where(x => x.Source_Id == Source_Id && x.Source_Sub_Type_Id == Source_Sub_Type_Id && x.Source_Sub_Type_Id == Source_Type_Id).ToList();
            var amountkharchaalist = ent.Kharcha_Entry_Source_Detail.Where(x => x.Source_Id == Source_Id && x.Source_Sub_Type_Id == x.Source_Sub_Type_Id && x.Source_Type_Id == Source_Type_Id).ToList();
            string amount = "00";
            string amountkarchavayeko = "00";
            foreach (var item in amountonsorcelist)
            {
                var decamount = Convert.ToDecimal(amount);
                amount = (Convert.ToDecimal(amount) + Convert.ToDecimal(item.Amount)).ToString();
            }
            foreach (var item in amountkharchaalist)
            {
                var decamountKharcha = Convert.ToDecimal(amountkarchavayeko);
                amountkarchavayeko = (Convert.ToDecimal(amountkarchavayeko) + Convert.ToDecimal(item.Amount)).ToString();
            }


            // if (amountonsorcelist.Count()>0 && amountkharchaalist.Count()>0)
            //  {
            var amounttdec = Convert.ToDecimal(amount);
            var amountKharcha = Convert.ToDecimal(amountkarchavayeko);
            var remainingAmount = amounttdec - amountKharcha;
            Sourcearray[0] = amounttdec.ToString();
            Sourcearray[1] = amountKharcha.ToString();
            Sourcearray[2] = remainingAmount.ToString();
            // }



            return Json(Sourcearray, JsonRequestBehavior.AllowGet);
        }


        public ActionResult loadBudgetEntrySource(int id, int subbudgetid, int budgecttype)
        {
            KharchaEntryViewModel model = new KharchaEntryViewModel();
            model.KharchaSourceList = ent.Budget_Entry_Source_Detail.Where(x => x.Budget_Id == id && x.Sub_Budget_Id == subbudgetid && x.Chalu_Punji == budgecttype && x.DeletedDate == null).Select(x => new KharchaEntryViewModel()
            {
                BudgetId = x.Budget_Id,
                SubBudgetId = x.Sub_Budget_Id,
                Source_Id = x.Source_Id,
                Source_Type_Id = x.Source_Type_Id,
                Source_Sub_Type_Id = x.Source_Sub_Type_Id,
                //budgetAmount=x.Amount.ToString(),
                Chalu_Punji = x.Chalu_Punji,
            })
            .ToList();
            if (model.KharchaSourceList.Count <= 0)
            {
                return null;
            }
            model.KharchaSourceList = model.KharchaSourceList.GroupBy(x => x.Source_Type_Id).Select(g => g.First()).ToList();
            foreach (var item in model.KharchaSourceList)
            {
                var amountonsorcelist = ent.Budget_Entry_Source_Detail.Where(x => x.Source_Id == item.Source_Id && x.Source_Sub_Type_Id == item.Source_Sub_Type_Id && x.Source_Type_Id == item.Source_Type_Id && x.Sub_Budget_Id == item.SubBudgetId && x.Budget_Id == item.BudgetId && x.Chalu_Punji == budgecttype).ToList();
                //     var amountonsorcelist = ent.Budget_Entry_Source_Detail.Where(x => x.Source_Id == Source_Id && x.Source_Sub_Type_Id == Source_Sub_Type_Id && x.Source_Sub_Type_Id == Source_Type_Id).ToList();
                var amountkharchaalist = ent.Kharcha_Entry_Source_Detail.Where(x => x.Source_Id == item.Source_Id && x.Source_Sub_Type_Id == item.Source_Sub_Type_Id && x.Source_Type_Id == item.Source_Type_Id && x.SubBudget_id == item.SubBudgetId && x.Budget_id == item.BudgetId && x.Chalu_Punji == budgecttype).ToList();
                string amount = "00";
                string amountkarchavayeko = "00";
                foreach (var item2 in amountonsorcelist)
                {
                    var decamount = Convert.ToDecimal(amount);
                    amount = (Convert.ToDecimal(amount) + Convert.ToDecimal(item2.Amount)).ToString();
                }
                foreach (var item3 in amountkharchaalist)
                {
                    var decamountKharcha = Convert.ToDecimal(amountkarchavayeko);
                    amountkarchavayeko = (Convert.ToDecimal(amountkarchavayeko) + Convert.ToDecimal(item3.Amount)).ToString();
                }
                var amounttdec = Convert.ToDecimal(amount);
                var amountKharcha = Convert.ToDecimal(amountkarchavayeko);
                var remainingAmount = amounttdec - amountKharcha;
                item.budgetAmount = amounttdec.ToString();
                item.RemainingAmount = remainingAmount.ToString();




            }

            //model.sourcelist = ent.Budget_Entry_Source_Detail.Where(x => x.Budget_Entry_Id == id).ToList();
            return PartialView("_KharchaSourceByBudget", model);
        }
        public JsonResult getremainingAmountFromEstimatedAmount(int Source_Id, int Source_Sub_Type_Id, int Source_Type_Id)
        {
            string[] Sourcearray = new string[3];
            var amountonsorcelist = ent.Budget_Entry_Source_Detail.Where(x => x.Source_Id == Source_Id && x.Source_Sub_Type_Id == Source_Sub_Type_Id && x.Source_Type_Id == Source_Type_Id && x.Status == true).ToList();
            //     var amountonsorcelist = ent.Budget_Entry_Source_Detail.Where(x => x.Source_Id == Source_Id && x.Source_Sub_Type_Id == Source_Sub_Type_Id && x.Source_Sub_Type_Id == Source_Type_Id).ToList();
            // var amountkharchaalist = ent.Kharcha_Entry_Source_Detail.Where(x => x.Source_Id == Source_Id && x.Source_Sub_Type_Id == x.Source_Sub_Type_Id && x.Source_Type_Id == Source_Type_Id).ToList();
            var estimatedSourcedata = ent.Anumanit_Aaye_Source.Where(x => x.Source_Id == Source_Id && x.Source_Sub_Type_Id == Source_Sub_Type_Id && x.Source_Type_Id == Source_Type_Id && x.Status == true).FirstOrDefault();
            var estimatedSource = estimatedSourcedata == null ? 0 : estimatedSourcedata.Amount;

            string amount = "00";
            string amountkarchavayeko = "00";
            foreach (var item in amountonsorcelist)
            {
                var decamount = Convert.ToDecimal(amount);
                amount = (Convert.ToDecimal(amount) + Convert.ToDecimal(item.Amount)).ToString();
            }



            // if (amountonsorcelist.Count()>0 && amountkharchaalist.Count()>0)
            //  {
            var amounttdec = Convert.ToDecimal(amount);
            var estimatedAmount = Convert.ToDecimal(estimatedSource);
            var remainingAmount = estimatedAmount - amounttdec;
            Sourcearray[0] = amounttdec.ToString();
            Sourcearray[1] = estimatedAmount.ToString();
            Sourcearray[2] = remainingAmount.ToString();
            // }



            return Json(Sourcearray, JsonRequestBehavior.AllowGet);
        }


        public ActionResult KhrachaDetails(int id)
        {
            KharchaEntryViewModel model = new KharchaEntryViewModel();
            var activenagarpalika = ent.Municipality_Setup.Where(x => x.isActive == true).FirstOrDefault().Municipality_ID;
            var wardlist = ent.Ward_Setup.Where(x => x.Municipality_Id == activenagarpalika).ToList();
            var wardllistDropdown = Utility.CommonUtility.GetDropDownList<Ward_Setup>("Ward_Name_Nepali", "Ward_Id", wardlist, "3");
            ViewBag.wardllistDropdown = wardllistDropdown;
            model = pro.GetKharchaEntry(id).SingleOrDefault();
            model.KharchaSourceList = pro.GetKharchaSourceList(id);
            // return View(model);

            return PartialView("KhrachaDetails", model);
        }
        public ActionResult AlreadyAlocatedKhrahaEntryList(int id, int budgecttypeid)
        {
            KharchaEntryViewModel model = new KharchaEntryViewModel();
            model.KharchaEntryViewModelList = pro.AlreadyAlocatedKhrahaEntryList(id, budgecttypeid);
            return PartialView("_AlreadyAlocatedKhrahaEntryList", model);
        }
        public ActionResult KhrachaDetailsforplaningentryid(int id)
        {
            KharchaEntryViewModel model = new KharchaEntryViewModel();
            var activenagarpalika = ent.Municipality_Setup.Where(x => x.isActive == true).FirstOrDefault().Municipality_ID;
            var wardlist = ent.Ward_Setup.Where(x => x.Municipality_Id == activenagarpalika).ToList();
            var wardllistDropdown = Utility.CommonUtility.GetDropDownList<Ward_Setup>("Ward_Name_Nepali", "Ward_Id", wardlist, "3");
            ViewBag.wardllistDropdown = wardllistDropdown;

            var planingentry = ent.Planning_Entry.Where(x => x.Planning_Entry_Id == id).FirstOrDefault();
            var khrachaid = planingentry == null ? 0 : planingentry.KhrachaEntry_Id;
            if (khrachaid!=null)
            {
                model = pro.GetKharchaEntry(khrachaid ?? 0).SingleOrDefault();
                model.KharchaSourceList = pro.GetKharchaSourceList(khrachaid ?? 0);
                return PartialView("PlaningIDwiseKhracha", model);
            }
         
             return null;

          
        }
    }
}