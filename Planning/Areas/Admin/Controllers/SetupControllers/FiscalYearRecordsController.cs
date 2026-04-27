using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Planning.Areas.Admin.Providers.SetupProviders;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;
using System.Globalization;

namespace Planning.Areas.Admin.Controllers.SetupControllers
{
    [Authorize]
    public class FiscalYearRecordsController : Controller
    {
        readonly PLANNINGEntities ent = new PLANNINGEntities();
        FiscalYearRecordsProvider pro = new FiscalYearRecordsProvider();
        // GET: Admin/FiscalYearRecords
        public ActionResult Index()
        {
            FiscalYearRecordsSetupViewModel model = new FiscalYearRecordsSetupViewModel
            {
                FiscalYearRecordsSetupViewModelList = pro.FiscalYearList()
            };
            return View(model);
        }
        public ActionResult Create()
        {
            FiscalYearRecordsSetupViewModel model = new FiscalYearRecordsSetupViewModel();   
            return View();
        }
        [HttpPost]
        public ActionResult Create(FiscalYearRecordsSetupViewModel model)
        {
            try
            {
                var hasslashstartdate = model.NepaliStartFrom.ToString().Contains("-");
                var hasslashenddate = model.NepaliEndOn.ToString().Contains("-");
                if (hasslashstartdate == true)
                {
                    // model.NepaliStartFrom = DateTime.ParseExact(model.StartFrom.ToString().Replace("-", "/"),"yyyy-MM-dd", CultureInfo.InvariantCulture,
                    //      DateTimeStyles.None) ;
                    model.NepaliStartFrom = model.NepaliStartFrom.ToString().Replace("-", "/");
                }
                if (hasslashenddate == true)
                {
                    model.NepaliEndOn = model.NepaliEndOn.ToString().Replace("-", "/");
                    // model.NepaliEndOn = DateTime.ParseExact(model.EndOn.ToString().Replace("-", "/"), "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    //   DateTimeStyles.None);
                }

                var data = ent.FiscalYearRecords.Where(x => x.DeletedDate == null).ToList();
                foreach (var item in data)
                {
                    item.isActive = false;
                    ent.SaveChanges();
                }
                model.StartFrom = Convert.ToDateTime(Utility.CommonUtility.GetEnglishDateFromNepali(model.NepaliStartFrom));
                model.EndOn = Convert.ToDateTime(Utility.CommonUtility.GetEnglishDateFromNepali(model.NepaliEndOn));
                if (ModelState.IsValid)
                {
                    if (pro.InsertFiscalYear(model))
                    {
                        TempData["Msg"] = "सफल  भयो ";
                    }
                    else
                    {
                        TempData["Msg"] = "असफल  भयो ";
                        return View(model);
                    }
                }
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                return View(model);
            }

        }

        public ActionResult Edit(int id)
        {
            FiscalYearRecordsSetupViewModel model = new FiscalYearRecordsSetupViewModel();
            model = pro.FiscalYearList().Where(x => x.FiscalYearRecordId == id).SingleOrDefault();
            model.NepaliStartFrom = Utility.CommonUtility.getNepaliDate(model.StartFrom.ToString());
            model.NepaliEndOn = Utility.CommonUtility.getNepaliDate(model.EndOn.ToString());
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(int id, FiscalYearRecordsSetupViewModel model)
        {
            if (model.isActive == true)
            {
                var data = ent.FiscalYearRecords.Where(x => x.isActive == true).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "पहिला सक्रिय आर्थिक वर्षलाई निष्क्रिय गर्नुहोस र यो अार्थिक वर्षलाई सक्रिय गर्नुहोस।";
                    return View(model);
                }
                else
                {
                    try
                    {
                        var hasslashstartdate = model.NepaliStartFrom.ToString().Contains("-");
                        var hasslashenddate = model.NepaliEndOn.ToString().Contains("-");
                        if (hasslashstartdate == true)
                        {
                            // model.NepaliStartFrom = DateTime.ParseExact(model.StartFrom.ToString().Replace("-", "/"),"yyyy-MM-dd", CultureInfo.InvariantCulture,
                            //      DateTimeStyles.None) ;
                            model.NepaliStartFrom = model.NepaliStartFrom.ToString().Replace("-", "/");
                        }
                        if (hasslashenddate == true)
                        {
                            model.NepaliEndOn = model.NepaliEndOn.ToString().Replace("-", "/");
                            // model.NepaliEndOn = DateTime.ParseExact(model.EndOn.ToString().Replace("-", "/"), "yyyy-MM-dd", CultureInfo.InvariantCulture,
                            //   DateTimeStyles.None);
                        }
                    }
                    catch (Exception)
                    {
                        return View(model);
                        //throw;
                    }

                    model.StartFrom = Convert.ToDateTime(Utility.CommonUtility.GetEnglishDateFromNepali(model.NepaliStartFrom));
                    model.EndOn = Convert.ToDateTime(Utility.CommonUtility.GetEnglishDateFromNepali(model.NepaliEndOn));
                    if (ModelState.IsValid)
                    {
                        if (pro.EditFiscalYear(id, model))
                        {
                            TempData["Msg"] = "सफल  भयो ";
                            return RedirectToAction("Index");
                        }
                        else
                        {
                            TempData["Msg"] = "असफल  भयो ";
                            return View(model);
                        }
                    }
                }
            }
            else
            {
                try
                {
                    var hasslashstartdate = model.NepaliStartFrom.ToString().Contains("-");
                    var hasslashenddate = model.NepaliEndOn.ToString().Contains("-");
                    if (hasslashstartdate == true)
                    {
                        // model.NepaliStartFrom = DateTime.ParseExact(model.StartFrom.ToString().Replace("-", "/"),"yyyy-MM-dd", CultureInfo.InvariantCulture,
                        //      DateTimeStyles.None) ;
                        model.NepaliStartFrom = model.NepaliStartFrom.ToString().Replace("-", "/");
                    }
                    if (hasslashenddate == true)
                    {
                        model.NepaliEndOn = model.NepaliEndOn.ToString().Replace("-", "/");
                        // model.NepaliEndOn = DateTime.ParseExact(model.EndOn.ToString().Replace("-", "/"), "yyyy-MM-dd", CultureInfo.InvariantCulture,
                        //   DateTimeStyles.None);
                    }
                }
                catch (Exception)
                {
                    return View(model);
                    //throw;
                }
                model.StartFrom = Convert.ToDateTime(Utility.CommonUtility.GetEnglishDateFromNepali(model.NepaliStartFrom));
                model.EndOn = Convert.ToDateTime(Utility.CommonUtility.GetEnglishDateFromNepali(model.NepaliEndOn));
                try
                {

                }
                catch (Exception)
                {

                    throw;
                }
                if (ModelState.IsValid)
                {
                    if (pro.EditFiscalYear(id, model))
                    {
                        TempData["Msg"] = "सफल  भयो ";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        TempData["Msg"] = "असफल  भयो ";
                        return View(model);
                    }
                }
            }
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            if (pro.DeleteFiscalYearRecord(id))
            {
                TempData["SuccessMsg"] = "सफल भयो";
            }
            else
            {
                TempData["Msg"] = "असफल भयो ";
            }
            return RedirectToAction("Index");
        }
        public ActionResult ActivateFiscalYear(int id)
        {
            if (pro.activateFiscalyear(id))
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
