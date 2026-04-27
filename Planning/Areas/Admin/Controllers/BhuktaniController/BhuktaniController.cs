using Planning.Areas.Admin.Models.BhuktaniViewModel;
using Planning.Areas.Admin.Models.PlaningEntryViewModel;
using Planning.Areas.Admin.Providers.BhuktaniProvider;
using Planning.Areas.Admin.Providers.PlanningEntryProvider;
using Planning.Areas.Admin.Providers.ProjectsSetupProvider;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Controllers.BhuktaniController
{
    public class BhuktaniController : Controller
    {
        BhuktaniProvider pro = new BhuktaniProvider();
        PlanningEntryProvider pros = new PlanningEntryProvider();
        ProjectsSetupProvider pross = new ProjectsSetupProvider();
        PLANNINGEntities ent = new PLANNINGEntities();
        public ActionResult BhuktaniIndex(int? fiscalyearid, int? WorkArea_Id, int? planningId, string PlaningEntrytypeID, int? Page)
        {
            int Paged = (Page ?? 0) <= 0 ? 1 : Page.Value;
            PlanningEntryViewModel model = new PlanningEntryViewModel();
            model.Pager.CurrentPage = Paged;
            model.Pager.PageSize = 10;
            // model.KharchaEntryViewModelList = proKhracha.KharchaEntryList();
            model.PlanningEntryViewModelList = pro.PlanningEntryList();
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
                model.PlanningEntryViewModelList = model.PlanningEntryViewModelList.Where(x => x.Planning_Id == planningId).ToList();
            }
            if (!String.IsNullOrEmpty(PlaningEntrytypeID))
            {
                model.PlanningEntryViewModelList = model.PlanningEntryViewModelList.Where(x => x.PlanningEntryType == PlaningEntrytypeID).ToList();

            }
            model.Pager.TotalItems = model.PlanningEntryViewModelList.Count();
            model.PlanningEntryViewModelList = model.PlanningEntryViewModelList.Skip((Paged - 1) * 10).Take(10).ToList();
            return View(model);
        }
        public ActionResult BhuktaniDetails(int id)
        {
            BhuktaniViewModel model = new BhuktaniViewModel();
            model.BhuktaniViewModelList= pro.GetBhuktaniByPlanningEntryId(id);
            model.PlanningEntry_Id = id;
            var UpabhoktaSamiti_obj= pro.GetUpabhoktaSamitiByPlanningEntryId(id);
            if (UpabhoktaSamiti_obj!=null)
            {
                model.UpabhoktaSamitiName = UpabhoktaSamiti_obj.UpabhoktaSamitiName;
            }
           
            return View(model);
        }
        public ActionResult BhuktaniCreate(int id)
        {
            BhuktaniViewModel model = new BhuktaniViewModel();
           // model.PlanningEntryViewModelList = pro.PlanningEntryList();
            model.BhuktaniViewModelList = pro.GetBhuktaniByPlanningEntryId(id);
            model.PlanningEntry_Id = id;
            model.PlanningEntryKarkatiList = pro.GetPlanningEntryKarkatiListbyPlanningEntryId(id);
            return View(model);
        }
        public ActionResult AddMore()
        {
            return PartialView();
        }
        public ActionResult AddBhuktaniBankDetail()
        {
            return PartialView();
        }
        public ActionResult AddBhuktaniDocument()
        {
            BhuktaniViewModel model = new BhuktaniViewModel();
            return PartialView(model);
        }
        [HttpPost]
        public ActionResult BhuktaniCreate(BhuktaniViewModel model)
        {
            int id = model.PlanningEntry_Id;
            if (ModelState.IsValid)
            {
              int bhuktaniId= pro.InsertBhuktani(model);
                if (model.fileDocument !=null)
                {
                    foreach (var fileItem in model.fileDocument)
                    {
                        string filename = System.IO.Path.GetFileName(fileItem.FileName);
                        Guid guidFileName = Guid.NewGuid();
                        string path = System.IO.Path.Combine(Server.MapPath("~/Documents/BhuktaniFiles"), bhuktaniId + "_" + filename);
                        model.fileLocation = "/Documents/BhuktaniFiles/" + bhuktaniId + "_" + filename;
                        model.fileDetail = filename;
                        model.fileGuid = guidFileName;
                        fileItem.SaveAs(path);
                        var BhuktaniDocumentEntity = new BhuktaniDocument()
                        {
                            BhuktaniId = bhuktaniId,
                            fileDetail = model.fileDetail,
                            filePath = model.fileLocation,
                            DocumentName = model.fileGuid
                        };
                        ent.BhuktaniDocuments.Add(BhuktaniDocumentEntity);
                    }
                }
                
                ent.SaveChanges();
            }
            else
            {
            }
            return RedirectToAction("BhuktaniDetails",new { id=id});
        }
        public ActionResult BhuktaniEdit(int BhuktaniId)
        {
            BhuktaniViewModel model = new BhuktaniViewModel();           
            model = pro.GetBhuktaniModelByBhuktaniId(BhuktaniId);
            if (model.Status==false)
            {
                int planningEntryId = pro.GetPlanningEntryIdByBhuktaniId(BhuktaniId);
                model.PlanningEntryKarkatiList = pro.GetPlanningEntryKarkatiListbyPlanningEntryId(planningEntryId);
                model.BhuktaniViewModelList = pro.GetBhuktaniByPlanningEntryId(planningEntryId);
                model.PlanningBhuktaniKattiList = pro.GetBhuktaniDetailByBhuktaniId(BhuktaniId);
                model.BhuktaniBankDetailList = pro.GetBhuktaniBankDetailList(BhuktaniId);
                model.BhuktaniDocumentList = pro.GetBhuktaniDocumentList(BhuktaniId);
                model.PlanningEntry_Id = planningEntryId;
                return View(model);
            }
            else
            {
                return RedirectToAction("BhuktaniDetails",new { id=model.PlanningEntry_Id });
            }
            
        }
        [HttpPost]
        public ActionResult BhuktaniEdit(BhuktaniViewModel model)
        {
            int id = model.PlanningEntry_Id;
            if (ModelState.IsValid)
            {
                //var modelEntity = ent.BhuktaniDocuments.Where(x => x.BhuktaniId == model.Bhuktani_Id).ToList();
                //foreach (var item in modelEntity)
                //{
                //    ent.BhuktaniDocuments.Remove(item);
                //    ent.SaveChanges();
                //}
                pro.UpdateBhuktani(model);
                int bhuktaniId = model.Bhuktani_Id;
                if (model.fileDocument != null) {  
                foreach (var fileItem in model.fileDocument)
                {
                    string filename = System.IO.Path.GetFileName(fileItem.FileName);
                    Guid guidFileName = Guid.NewGuid();
                  //string path = System.IO.Path.Combine(Server.MapPath("~/Documents/BhuktaniFiles"), filename);
                    string path = System.IO.Path.Combine(Server.MapPath("~/Documents/BhuktaniFiles"), bhuktaniId+"_"+ filename);
                    model.fileLocation = "/Documents/BhuktaniFiles/"+bhuktaniId + "_" + filename;
                    model.fileDetail =filename;
                    model.fileGuid = guidFileName;
                    fileItem.SaveAs(path);
                    var BhuktaniDocumentEntity = new BhuktaniDocument()
                    {
                        BhuktaniId=bhuktaniId,
                        fileDetail = model.fileDetail,
                        filePath = model.fileLocation,
                        DocumentName = model.fileGuid
                    };
                    ent.BhuktaniDocuments.Add(BhuktaniDocumentEntity);
                }
                }
                ent.SaveChanges();
            }
            else
            {
            }
            return RedirectToAction("BhuktaniDetails", new { id = id });           
        }
        public ActionResult BhuktaniReport(int id)
        {
            BhuktaniViewModel model = new BhuktaniViewModel();
            model.BhuktaniViewModelList = pro.GetBhuktaniByBhuktaniId(id);
            model.PlanningBhuktaniKattiList = pro.GetBhuktaniDetailByBhuktaniId(id);

            int planningEntryId = pro.GetPlanningEntryIdByBhuktaniId(id);
            model.BhuktaniAdditionalSourceList = pro.GetAdditionalSourceByPlanningEntryId(planningEntryId);           
            model.KharchaRakam = Utility.CommonUtility.totalSourceAmountbyPlaningEntryid(planningEntryId);
            model.PlanningEntryKarkatiList = pro.GetPlanningEntryKarkatiListbyPlanningEntryId(planningEntryId);

            decimal sumKattiAtSamjhauta = model.PlanningEntryKarkatiList.Select(x => Convert.ToDecimal(x.TaxAmount)).Sum();
            model.NapaBiniyojit=(Convert.ToDecimal(model.KharchaRakam) - sumKattiAtSamjhauta).ToString();
            model.EstimateAmount = pro.GetPlanningEstimateAmountbyPlanningEntryId(planningEntryId);
            model.BudgetName = pro.GetKharchaEntryDetailByPlanningEntryId(planningEntryId).BudgetName;
            model.BudgetTitleNo = pro.GetKharchaEntryDetailByPlanningEntryId(planningEntryId).BudgetTitleNo;
            model.UpabhoktaSamitiName = pro.GetUpabhoktaSamitiByPlanningEntryId(planningEntryId).UpabhoktaSamitiName;
            model.OrganizationSetupList = pro.GetOrganizationDtailForBhuktaniList();
            return View(model);
        }      
        public ActionResult getKarkatiPercent(int karkatiId)
        {                   
           string percent;
            percent = ent.Karkatis.Where(x => x.Karkati_tax_Id == karkatiId).Select(x => x.tax_percentage).FirstOrDefault();           
            return Json(percent,JsonRequestBehavior.AllowGet);
        }
        public  ActionResult BhuktaniAllReport()
        {
            BhuktaniViewModel model = new BhuktaniViewModel();
            List<BhuktaniViewModel> modelList = new List<BhuktaniViewModel>();
            SelectList fiscalYear = Utility.CommonUtility.GetCurrentFiscalYear();           
            foreach (var item in pro.GetBhuktaniAllReport())
            {
                model.KharchaRakam = Utility.CommonUtility.totalSourceAmountbyPlaningEntryid(item.PlanningEntry_Id);
                model.PlanningEntryKarkatiList = pro.GetPlanningEntryKarkatiListbyPlanningEntryId(item.PlanningEntry_Id);
                decimal sumKattiAtSamjhauta = model.PlanningEntryKarkatiList.Select(x => Convert.ToDecimal(x.TaxAmount)).Sum();
                string SwikritRakam = (Convert.ToDecimal(model.KharchaRakam) - sumKattiAtSamjhauta).ToString();              
                modelList.Add(new BhuktaniViewModel()
                {
                    Bhuktani_Id = item.Bhuktani_Id,
                    PlanningEntry_Id = item.PlanningEntry_Id,
                    SwikritRakam = SwikritRakam
                });
            }
            model.BhuktaniViewModelList = modelList;
            model.FiscalYear = fiscalYear.First().Text;
            model.OrganizationSetupList = pro.GetOrganizationDtailForBhuktaniList();
            return View(model);
        }
        public string SaveBhuktaniDocument(HttpPostedFileBase file)
        {
            string path = null;
            if (file != null)
            {
                string pic = System.IO.Path.GetFileName(file.FileName);
                path = System.IO.Path.Combine(Server.MapPath("~/Documents/BhuktaniFiles"), pic);
                file.SaveAs(path);
            }
            return path;
        }
        public void RemoveBhuktaniDocument(int BhuktaniDocumentId,string filepath)
        {
            var modelEntity = ent.BhuktaniDocuments.Where(x => x.BhuktaniDocumentId == BhuktaniDocumentId).ToList();
            foreach (var item in modelEntity)
            {
                ent.BhuktaniDocuments.Remove(item);
                ent.SaveChanges();
            }
            if (filepath != null)
            {
                string path = System.IO.Path.Combine(Server.MapPath(filepath));
                System.IO.File.Delete(path);
            }
        }

        public ActionResult BhuktaniDelete(int BhuktaniId)
        {
            int planningEntryId = pro.GetPlanningEntryIdByBhuktaniId(BhuktaniId);
            var modelEntity = ent.BhuktaniDocuments.Where(x => x.BhuktaniId == BhuktaniId).ToList();
            foreach (var item in modelEntity)
            {
                string path = System.IO.Path.Combine(Server.MapPath(item.filePath));
                System.IO.File.Delete(path);
                ent.BhuktaniDocuments.Remove(item);
                ent.SaveChanges();
            }
            var BhuktaniBankEntity = ent.BhuktaniBankDetails.Where(x => x.BhuktaniId == BhuktaniId).ToList();
            foreach(var item in BhuktaniBankEntity)
            {
                ent.BhuktaniBankDetails.Remove(item);
                ent.SaveChanges();
            }
            var BhuktaniDetailEntity = ent.BhuktaniDetails.Where(x => x.Bhuktani_Id == BhuktaniId).ToList();
            foreach (var item in BhuktaniDetailEntity)
            {
                ent.BhuktaniDetails.Remove(item);
                ent.SaveChanges();
            }
            var BhuktaniEntity = ent.Bhuktanis.Where(x => x.Bhuktani_Id == BhuktaniId).ToList();
            foreach (var item in BhuktaniEntity)
            {
                ent.Bhuktanis.Remove(item);
                ent.SaveChanges();
            }
            ent.SaveChanges();
            return RedirectToAction("BhuktaniDetails", new { id = planningEntryId });
        }
        #region for mahakali
        public ActionResult MahakaliBhuktaniReport(int id)
        {
            BhuktaniViewModel model = new BhuktaniViewModel();
            model.BhuktaniViewModelList = pro.GetBhuktaniByBhuktaniId(id);
            model.PlanningBhuktaniKattiList = pro.GetBhuktaniDetailByBhuktaniId(id);
        
            int planningEntryId = pro.GetPlanningEntryIdByBhuktaniId(id);
            model.PlanningEntry_Id = planningEntryId;
            model.BhuktaniAdditionalSourceList = pro.GetAdditionalSourceByPlanningEntryId(planningEntryId);
            model.KharchaRakam = Utility.CommonUtility.totalSourceAmountbyPlaningEntryid(planningEntryId);
            model.PlanningEntryKarkatiList = pro.GetPlanningEntryKarkatiListbyPlanningEntryId(planningEntryId);

            decimal sumKattiAtSamjhauta = model.PlanningEntryKarkatiList.Select(x => Convert.ToDecimal(x.TaxAmount)).Sum();
            model.NapaBiniyojit = (Convert.ToDecimal(model.KharchaRakam) - sumKattiAtSamjhauta).ToString();
            model.EstimateAmount = pro.GetPlanningEstimateAmountbyPlanningEntryId(planningEntryId);
            model.BudgetName = pro.GetKharchaEntryDetailByPlanningEntryId(planningEntryId).BudgetName;
            model.BudgetTitleNo = pro.GetKharchaEntryDetailByPlanningEntryId(planningEntryId).BudgetTitleNo;
            model.UpabhoktaSamitiName = pro.GetUpabhoktaSamitiByPlanningEntryId(planningEntryId).UpabhoktaSamitiName;
            model.OrganizationSetupList = pro.GetOrganizationDtailForBhuktaniList();
            model.planningType = pros.GetPlanningEntry(planningEntryId ).FirstOrDefault().PlanningEntryType;
            model.stardate = pross.GetReportByPlainingId(planningEntryId).Start_Date;
            model.enddat = pross.GetReportByPlainingId(planningEntryId).End_Date;
            if (model.planningType == "N")
            {
                ViewBag.wardlist = ent.Planning_Entry_Ward_Detail.Where(x => x.Planning_Entry_Id == model.PlanningEntry_Id).ToList();
            }
            else
            {
                var khrachaid = ent.Planning_Entry.Where(x => x.Planning_Entry_Id == planningEntryId).FirstOrDefault();
                if (khrachaid!=null)
                {

                ViewBag.wardlist = ent.Kharcha_Entry.Where(x => x.Kharcha_Entry_Id ==khrachaid.KhrachaEntry_Id).FirstOrDefault().ward ?? 0;
                }
            }
            return View(model);
        }
        #endregion

        #region sisnea
        public ActionResult sisneaBhuktaniReport(int id)
        {
            BhuktaniViewModel model = new BhuktaniViewModel();
            model.BhuktaniViewModelList = pro.GetBhuktaniByBhuktaniId(id);
            model.PlanningBhuktaniKattiList = pro.GetBhuktaniDetailByBhuktaniId(id);

            int planningEntryId = pro.GetPlanningEntryIdByBhuktaniId(id);
            model.PlanningEntry_Id = planningEntryId;
            model.BhuktaniAdditionalSourceList = pro.GetAdditionalSourceByPlanningEntryId(planningEntryId);
            model.KharchaRakam = Utility.CommonUtility.totalSourceAmountbyPlaningEntryid(planningEntryId);
            model.PlanningEntryKarkatiList = pro.GetPlanningEntryKarkatiListbyPlanningEntryId(planningEntryId);

            decimal sumKattiAtSamjhauta = model.PlanningEntryKarkatiList.Select(x => Convert.ToDecimal(x.TaxAmount)).Sum();
            model.NapaBiniyojit = (Convert.ToDecimal(model.KharchaRakam) - sumKattiAtSamjhauta).ToString();
            model.EstimateAmount = pro.GetPlanningEstimateAmountbyPlanningEntryId(planningEntryId);
            model.BudgetName = pro.GetKharchaEntryDetailByPlanningEntryId(planningEntryId).BudgetName;
            model.BudgetTitleNo = pro.GetKharchaEntryDetailByPlanningEntryId(planningEntryId).BudgetTitleNo;
            model.UpabhoktaSamitiName = pro.GetUpabhoktaSamitiByPlanningEntryId(planningEntryId).UpabhoktaSamitiName;
            model.member= pro.GetUpabhoktaSamitiByPlanningEntryId(planningEntryId).member;
            model.OrganizationSetupList = pro.GetOrganizationDtailForBhuktaniList();
            model.planningType = pros.GetPlanningEntry(planningEntryId).FirstOrDefault().PlanningEntryType;
            model.stardate = pross.GetReportByPlainingId(planningEntryId).Start_Date;
            model.enddat = pross.GetReportByPlainingId(planningEntryId).End_Date;
            model.signatureDate= pross.GetReportByPlainingId(planningEntryId).MniciaplitySignatureDate;
            if (model.planningType == "N")
            {
                ViewBag.wardlist = ent.Planning_Entry_Ward_Detail.Where(x => x.Planning_Entry_Id == model.PlanningEntry_Id).ToList();
            }
            else
            {
                var khrachaid = ent.Planning_Entry.Where(x => x.Planning_Entry_Id == planningEntryId).FirstOrDefault();
                if (khrachaid != null)
                {

                    ViewBag.wardlist = ent.Kharcha_Entry.Where(x => x.Kharcha_Entry_Id == khrachaid.KhrachaEntry_Id).FirstOrDefault().ward ?? 0;
                }
            }
            return View(model);
        }
        #endregion
    }
}