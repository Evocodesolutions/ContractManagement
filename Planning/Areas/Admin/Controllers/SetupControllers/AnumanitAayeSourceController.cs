using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Planning.Areas.Admin.Providers.SetupProviders;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Controllers.SetupControllers
{
    [Authorize]
    public class AnumanitAayeSourceController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        AnumanitAayeSourceProvider pro = new AnumanitAayeSourceProvider();
        // GET: Admin/AnumanitAayeSource
        //public ActionResult Index()
        //{
        //    AnumanitAayeSourceViewModel model = new AnumanitAayeSourceViewModel();
        //    model.AnumanitAayeSourceViewModelList = pro.AnumanitAayeSourceList();
        //    return View(model);
        //}
        public ActionResult Index(int? FiscalYearRecordId,int? Page)
        {
            int Paged = (Page??0)<=0 ? 1 : Page.Value;
            AnumanitAayeSourceViewModel model = new AnumanitAayeSourceViewModel();
            model.Pager.CurrentPage =Paged;
            model.Pager.PageSize =20;
            var PlanningEntryViewModelList = pro.AnumanitAayeSourceListByFiscal(FiscalYearRecordId);
            model.Pager.TotalItems =PlanningEntryViewModelList.Count();
            model.AnumanitAayeSourceViewModelList = PlanningEntryViewModelList.Skip((Paged - 1) * 20).Take(20).ToList();
            return View(model);;
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(AnumanitAayeSourceViewModel model)
        {
            //var errors = ModelState.Where(x => x.Value.Errors.Count > 0).Select(x => new { x.Key, x.Value.Errors }).ToArray();
            model.Fiscal_Year_Record_Id = Utility.CommonUtility.GetCurrentFiscalYearId();
            if (ModelState.IsValid)
            {
                var data = ent.Anumanit_Aaye_Source.Where(x => x.Fiscal_Year_Record_Id == model.Fiscal_Year_Record_Id && x.Source_Id == model.Source_Id && x.Source_Sub_Type_Id == model.Source_Sub_Type_Id && x.Source_Type_Id == model.Source_Type_Id && x.Loan_Grant_Id == model.Loan_Grant_Id && x.Demand_NoDemand_Id == model.Demand_NoDemand_Id && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो शिर्षक पहिलेनेे पेस भएको छ ।";
                }
                else
                {
                    try
                    {
                        if (pro.InsertAnumanitAayeSource(model))
                        {
                            TempData["SuccessMsg"] = "सफल भयो";
                        }
                        else
                        {
                            TempData["Msg"] = "असफल भयो ";
                        }
                    }
                    catch (Exception e)
                    {
                    }
                }
            }
            return RedirectToAction("Index");
        }
        public ActionResult Edit(int id)
        {
            AnumanitAayeSourceViewModel model = new AnumanitAayeSourceViewModel();
            model.Fiscal_Year_Record_Id = Utility.CommonUtility.GetCurrentFiscalYearId();
            model = pro.GetAnumanitAayeSource(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(AnumanitAayeSourceViewModel model)
        {
            model.Fiscal_Year_Record_Id = Utility.CommonUtility.GetCurrentFiscalYearId();
            if (ModelState.IsValid)
            {
               // var data = ent.Anumanit_Aaye_Source.Where(x => x.Fiscal_Year_Record_Id == model.Fiscal_Year_Record_Id && x.Source_Id == model.Source_Id && x.Source_Sub_Type_Id == model.Source_Sub_Type_Id && x.Source_Type_Id == model.Source_Type_Id && x.Loan_Grant_Id == model.Loan_Grant_Id && x.Demand_NoDemand_Id == model.Demand_NoDemand_Id && x.DeletedDate == null).ToList();
               // if (data.Count() > 0)
                //{
                //    TempData["Msg"] = "यो शिर्षक पहिलेनेे पेस भएको छ ।";
                //}
                //else
                //{
                    try
                    {
                        if (pro.UpdateAnumanitAayeSource(model))
                        {
                            TempData["SuccessMsg"] = "सफल भयो";
                        }
                        else
                        {
                            TempData["Msg"] = "असफल भयो ";
                        }
                    }
                    catch (Exception e)
                    {
                    }
                }
            
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            if (pro.DeleteAnumanitAayeSource(id))
            {
                TempData["SuccessMsg"] = "सफल भयो";
            }
            else
            {
                TempData["Msg"] = "असफल भयो ";
            }
            return RedirectToAction("Index");
        }

    }
}