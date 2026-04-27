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
    public class AdditionalSourceController : Controller
    {
        // GET: Admin/AdditionalSource
        PLANNINGEntities ent = new PLANNINGEntities();
        Additional_SourceProvider pro = new Additional_SourceProvider();
        public ActionResult Index()
        {
            Additional_SourceViewModel model = new Additional_SourceViewModel();
            model.Additional_SourceViewModelList = pro.AdditionalSourceList();
            return View(model);
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(Additional_SourceViewModel model)
        {
            //var errors = ModelState.Where(x => x.Value.Errors.Count > 0).Select(x => new { x.Key, x.Value.Errors }).ToArray();
            //model.Fiscal_Year_Record_Id = Utility.CommonUtility.GetCurrentFiscalYearId();
            if (ModelState.IsValid)
            {
                var data = ent.Additional_Source.Where(x => x.AdditionalSourceName == model.AdditionalSourceName  && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो शिर्षक पहिलेनेे पेस भएको छ ।";
                }
                else
                {
                    try
                    {
                        if (pro.InsertAdditionalSource(model))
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
            Additional_SourceViewModel model = new Additional_SourceViewModel();
        //    model.Fiscal_Year_Record_Id = Utility.CommonUtility.GetCurrentFiscalYearId();
            model = pro.GetAdditionalSourceById(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(Additional_SourceViewModel model)
        {
          //  model.Fiscal_Year_Record_Id = Utility.CommonUtility.GetCurrentFiscalYearId();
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
                    if (pro.UpdateAdditionalSource(model))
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
            if (pro.DeleteAdditionalSource(id))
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