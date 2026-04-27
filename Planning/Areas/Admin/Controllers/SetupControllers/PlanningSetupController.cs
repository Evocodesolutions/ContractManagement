using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Planning.Areas.Admin.Providers.SetupProviders;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;
using Planning.Helpers;
using OfficeOpenXml;
using System.IO;
using OfficeOpenXml.Style;
using System.Drawing;
//using 

namespace Planning.Areas.Admin.Controllers.SetupControllers
{
    [Authorize]
    public class PlanningSetupController : Controller
    {
        // GET: Admin/PlanningSetup
        PLANNINGEntities ent = new PLANNINGEntities();
        PlanningSetupProvider pro = new PlanningSetupProvider();
        // GET: Admin/ProjectSetup/{Page=0}
        public ActionResult Index(int? Page)
        {
            PlanningSetupViewModel model = new PlanningSetupViewModel();
            var PlanningSetupViewModelList = pro.PlanningSetupList();
            int Paged = (Page??0)<=0 ? 1 : Page.Value;
            model.PlanningSetupViewModelList = PlanningSetupViewModelList.Skip((Paged- 1) * 10).Take(10).ToList();
            model.Pager.PageSize = 10;
            model.Pager.CurrentPage = Paged;
            model.Pager.TotalItems = PlanningSetupViewModelList.Count();
            return View(model);
        }
        public ActionResult CreateFromCSV()
        {
            return View();
        }
        [HttpPost]
        public ActionResult CreateFromCSV(PlanningSetupViewModel model,HttpPostedFileBase filename)
        {
            
            System.Data.DataSet ds = new System.Data.DataSet();
            string Errorlist = "Error On Rows:";
            int succes = 0;
            if (Request.Files["filename"].ContentLength > 0)
            {
                string fileExtension =
                                     System.IO.Path.GetExtension(Request.Files["filename"].FileName);
                if (fileExtension == ".xls" || fileExtension == ".xlsx")
                {
                    List<PlanningSetupViewModel> fromExcel = new List<PlanningSetupViewModel>();
                    using (var package = new ExcelPackage(filename.InputStream))
                    {
                        ExcelWorksheet worksheet = package.Workbook.Worksheets[1];
                        int Records = worksheet.Dimension.End.Row;     //get row count
                        var Planning_Name_Nepali = (worksheet.Cells[1, 1].Value == null ? "" : worksheet.Cells[1, 1].Value.ToString());
                        var Planning_Code = (worksheet.Cells[1, 2].Value == null ? "" : worksheet.Cells[1, 2].Value.ToString());
                        #region 2 columns only and header validation
                        if (worksheet.Dimension.End.Column==2 && Records>1 && Planning_Name_Nepali.Trim(' ')=="योजना (नेपाली)" && Planning_Code.Trim(' ')=="योजनाको कोड")
                        {
                            for (int rec = 2; rec <= Records; rec++)
                            {
                                if(worksheet.Cells[rec, 1].Value == null || worksheet.Cells[rec,2].Value==null)
                                {
                                    Errorlist += rec.ToString()+" ";
                                    worksheet.Cells[rec, 1].Style.Fill.PatternType = ExcelFillStyle.DarkDown;
                                    worksheet.Cells[rec, 1].Style.Fill.BackgroundColor.SetColor(Color.Red);
                                    worksheet.Cells[rec, 2].Style.Fill.PatternType = ExcelFillStyle.DarkDown;
                                    worksheet.Cells[rec, 2].Style.Fill.BackgroundColor.SetColor(Color.Red);
                                }
                                else
                                {
                                    PlanningSetupViewModel add1 = new PlanningSetupViewModel();
                                    add1.Planning_Name_Nepali = worksheet.Cells[rec,1].Value.ToString();
                                    add1.Planning_Code=worksheet.Cells[rec,2].Value.ToString();
                                    add1.Work_Area_ID = model.Work_Area_ID;
                                    var data = ent.Planning_Setup.Where(x => x.Planning_Code.ToLower() == add1.Planning_Code.ToLower() && x.DeletedDate == null).ToList();
                                    if (data.Count() > 0)
                                    {
                                        Errorlist += rec.ToString()+" ";
                                        worksheet.Cells[rec, 1].Style.Fill.PatternType = ExcelFillStyle.DarkDown;
                                        worksheet.Cells[rec, 1].Style.Fill.BackgroundColor.SetColor(Color.Orange);
                                        worksheet.Cells[rec, 2].Style.Fill.PatternType = ExcelFillStyle.DarkDown;
                                        worksheet.Cells[rec, 2].Style.Fill.BackgroundColor.SetColor(Color.Orange);
                                    }
                                    else
                                    {
                                        try
                                        {
                                            if (pro.InserPlanningSetup(add1))
                                            {
                                                TempData["SuccessMsg"] = "सफल भयो";
                                                succes += 1;
                                            }
                                            else
                                            {
                                                TempData["Msg"] = "असफल भयो ";
                                                Errorlist += rec.ToString()+" ";
                                                worksheet.Cells[rec, 1].Style.Fill.PatternType = ExcelFillStyle.DarkDown;
                                                worksheet.Cells[rec, 1].Style.Fill.BackgroundColor.SetColor(Color.Orange);
                                                worksheet.Cells[rec, 2].Style.Fill.PatternType = ExcelFillStyle.DarkDown;
                                                worksheet.Cells[rec, 2].Style.Fill.BackgroundColor.SetColor(Color.Orange);
                                            }
                                        }
                                        catch (Exception e)
                                        {
                                        }
                                    }
                                
                                    //fromExcel.Add(add1);
                                }
                            }
                            worksheet.Cells[Records+1,1].Style.Fill.PatternType = ExcelFillStyle.DarkDown;
                            worksheet.Cells[Records+1,1].Style.Fill.BackgroundColor.SetColor(Color.Orange);
                            worksheet.Cells[Records+2,1].Style.Fill.PatternType = ExcelFillStyle.DarkDown;
                            worksheet.Cells[Records+2,1].Style.Fill.BackgroundColor.SetColor(Color.Red);
                            worksheet.Cells[Records+2, 2].Value = "Invalid Record";
                            worksheet.Cells[Records + 1, 2].Value = "Already Exist";
                            string filePath = Server.MapPath("/FolderForExcellReader/ExcelError.xlsx");
                            if(System.IO.File.Exists(filePath))
                            {
                                System.IO.File.Delete(filePath);
                            }
                            FileInfo fi = new FileInfo(filePath);
                            package.SaveAs(fi);
                        }
                        #endregion
                        else
                        {
                            TempData["SuccessMsg"] = "excel को फोर्मात मिलेन";
                            //return View();
                        }
                        
                    }
                    string Succeslist = "records Inserted:"+succes.ToString();
                    if(succes>0)
                    {
                        TempData["SuccessMsg"] = Succeslist;
                    }
                    var abc=Errorlist.Split(':');
                    if(Errorlist.Split(':')[1]!="" )
                    {
                        TempData["Msg"] = Errorlist;
                    }
                }
                #region error
                else
                {
                    Errorlist += "not a excel format";
                    //return View();
                }
                #endregion
            }
            return RedirectToAction("Index");
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(PlanningSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Planning_Setup.Where(x => x.Planning_Code.ToLower() == model.Planning_Code.ToLower() && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो विभाग पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.InserPlanningSetup(model))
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
            PlanningSetupViewModel model = new PlanningSetupViewModel();
            model = pro.GetPlanning(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(PlanningSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Planning_Setup.Where(x => x.Planning_Code.ToLower() == model.Planning_Code.ToLower() && x.DeletedDate == null).FirstOrDefault();
                if (data != null && data.Planning_Code != model.Planning_Code)
                {
                    TempData["Msg"] = "यो विभाग पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.UpdateWorkArea(model))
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

        public ActionResult Delete(int id)
        {
            if (pro.DeletePlanning(id))
            {
                TempData["SuccessMsg"] = "सफल भयो";
            }
            else
            {
                TempData["Msg"] = "असफल भयो ";
            }
            return RedirectToAction("Index");
        }

        public ActionResult GetPlanningView()
        {
            PlanningSetupViewModel model = new PlanningSetupViewModel();
            return PartialView("Planning_Add", model);
        }

        [HttpPost]
        public ActionResult GetPlanningView(PlanningSetupViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    pro.InserPlanningSetup(model);
                    var model1 = new PlanningSetupViewModel();
                    return Json(new { success = true, msg = "Successfully updating Item", dropdown = model1.GetPlanningList() }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { success = false, msg = "Error, Model State not Valid" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception e)
            {
                return Json(new { success = false, msg = "Error Updating Item" }, JsonRequestBehavior.AllowGet);
            }
        }

    }
}