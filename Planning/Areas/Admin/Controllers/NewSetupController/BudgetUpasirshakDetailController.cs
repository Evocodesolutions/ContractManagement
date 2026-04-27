using OfficeOpenXml;
using Planning.Areas.Admin.Models;
using Planning.Areas.Admin.Models.NewSetupViewModel;
using Planning.Areas.Admin.Providers.NewSetupProvider;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Windows.Documents;

namespace Planning.Areas.Admin.Controllers.NewSetupController
{
    public class BudgetUpasirshakDetailController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        BudgetUpasirshakProvider pro = new BudgetUpasirshakProvider();
        // GET: Admin/BudgetSirshak
        public ActionResult Index(int? Page)
        {
            int Paged = (Page ?? 0) <= 0 ? 1 : Page.Value;
            BudgetUpasirshakDetailViewModel model = new BudgetUpasirshakDetailViewModel();
            model.list = pro.GetBudgetUpasirshakDetailList();
            model.Pager.CurrentPage = Paged;
            model.Pager.PageSize = 10;

            return View(model);
        }

        public ActionResult Create(int? id)
        {
            BudgetUpasirshakDetailViewModel model = new BudgetUpasirshakDetailViewModel();
            if (id > 0)
            {
                model = pro.GetBudgetUpasirshakDetailById(id ?? 0);
            }

            return View(model);
        }
        [HttpPost]
        public ActionResult Create(BudgetUpasirshakDetailViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            else
            {
                //if (model.NepalSarkar_Chalu != null && model.NepalSarkar_Chalu != "")
                //{
                //    model.NepalSarkar_Chalu = (Convert.ToDecimal(model.NepalSarkar_Chalu) * 1000).ToString();
                //}
                //if (model.NepalSarkar_Punjigat != null && model.NepalSarkar_Punjigat != "")
                //{
                //    model.NepalSarkar_Punjigat = (Convert.ToDecimal(model.NepalSarkar_Punjigat) * 1000).ToString();
                //}

                //if (model.BaidesikAanudan_Chalu != null && model.BaidesikAanudan_Chalu != "")
                //{
                //    model.BaidesikAanudan_Chalu = (Convert.ToDecimal(model.BaidesikAanudan_Chalu) * 1000).ToString();
                //}
                //if (model.BaidesikAanudan_Punjigat != null && model.BaidesikAanudan_Punjigat != "")
                //{
                //    model.BaidesikAanudan_Punjigat = (Convert.ToDecimal(model.BaidesikAanudan_Punjigat) * 1000).ToString();
                //}

                //if (model.BaidesikRin_Chalu != null && model.BaidesikRin_Chalu != "")
                //{
                //    model.BaidesikRin_Chalu = (Convert.ToDecimal(model.BaidesikRin_Chalu) * 1000).ToString();
                //}
                //if (model.BaidesikRin_Punjigat != null && model.BaidesikRin_Punjigat != "")
                //{
                //    model.BaidesikRin_Punjigat = (Convert.ToDecimal(model.BaidesikRin_Punjigat) * 1000).ToString();
                //}

                //if (model.TotalChaluAmount != null && model.TotalChaluAmount != "")
                //{
                //    model.TotalChaluAmount = (Convert.ToDecimal(model.TotalChaluAmount) * 1000).ToString();
                //}
                //if (model.TotalPunjigatAmount != null && model.TotalPunjigatAmount != "")
                //{
                //    model.TotalPunjigatAmount = (Convert.ToDecimal(model.TotalPunjigatAmount) * 1000).ToString();
                //}
                //if (model.TotalAmount != null && model.TotalAmount != "")
                //{
                //    model.TotalAmount = (Convert.ToDecimal(model.TotalAmount) * 1000).ToString();
                //}

                var i = pro.InsertUpdateBudgetUpasirshakDetail(model);
                return RedirectToAction("Index");
            }
        }
        public ActionResult Delete(int id)
        {
            var i = pro.DeleteBudgetUpasirshakDetail(id);
            if (i)
            {
                TempData["SuccessMsg"] = "Success";
            }
            else
            {
                TempData["SuccessMsg"] = "Delete Unsuccess";
            }
            return RedirectToAction("Index");
        }

        public ActionResult Excel()
        {
            BudgetUpasirshakDetailViewModel model = new BudgetUpasirshakDetailViewModel();
            return View(model);
        }
        [HttpPost]
        public ActionResult Excel(HttpPostedFileBase file) 
        {
            var data = new List<BudgetUpasirshakDetailViewModel>();
            var model = new BudgetUpasirshakDetailViewModel();
            List<BudgetUpasirshakDetailViewModel> list = new List<BudgetUpasirshakDetailViewModel>();
            if (file == null || file.ContentLength <= 0)
            {
                ViewBag.error = "<span style=\"color: red\">Please select file</span>";
                return View(list);
            }
            string extension = System.IO.Path.GetExtension(file.FileName).ToLower();
            string[] validFileTypes = { ".xls", ".xlsx", ".csv" };

            string path1 = string.Format("{0}/{1}", Server.MapPath("~/Documents/Uploads"), "EmployeeUpload" + extension);
            if (!Directory.Exists(path1))
            {
                Directory.CreateDirectory(Server.MapPath("~/Documents/Uploads"));
            }
            try
            {
                int rowCount = 0;
                if (validFileTypes.Contains(extension))
                {
                    if (System.IO.File.Exists(path1))
                        System.IO.File.Delete(path1);
                    file.SaveAs(path1);

                    FileInfo existingFile = new FileInfo(path1);
                    ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
                    using (ExcelPackage package = new ExcelPackage(existingFile))
                    {
                        ExcelWorksheet worksheet = package.Workbook.Worksheets[0];

                        rowCount = worksheet.Dimension.End.Row;
                        for (int row = 2; row <= rowCount; row++)
                        {
                            BudgetUpasirshakDetailViewModel emp = new BudgetUpasirshakDetailViewModel();
                            emp.FiscalYearId = Utility.CommonUtility.GetCurrentFiscalYearId();
                            if (worksheet.Cells[row, 1].Text != null || worksheet.Cells[row, 1].Text.Trim() != "")
                            {
                                emp.BudgetUpasirsakId = Utility.CommonUtility.GetBudgetUpasirshakId(worksheet.Cells[row, 1].Text);
                            }
                            else
                            {
                                emp.BudgetUpasirsakId = null;
                            }                     
                            if (worksheet.Cells[row, 2].Text != null || worksheet.Cells[row, 2].Text.Trim() != "")
                            {
                                emp.OfficeId = Utility.CommonUtility.GetOfficeId(worksheet.Cells[row, 2].Text);
                            }
                            else
                            {
                                emp.OfficeId = null;
                            }
                            if (worksheet.Cells[row, 3].Text != null || worksheet.Cells[row, 3].Text.Trim() != "")
                            {
                                emp.ChaluAmount = worksheet.Cells[row, 3].Text.Trim();
                            }
                            else
                            {
                                emp.ChaluAmount = null;
                            }
                            if (worksheet.Cells[row, 4].Text != null || worksheet.Cells[row, 4].Text.Trim() != "")
                            {
                                emp.Punjigat = worksheet.Cells[row, 4].Text.Trim();
                            }
                            else
                            {
                                emp.Punjigat = null;
                            }
                            if (worksheet.Cells[row, 5].Text != null || worksheet.Cells[row, 5].Text.Trim() != "")
                            {
                                emp.TotalAmount = worksheet.Cells[row, 5].Text.Trim();
                            }
                            else
                            {
                                emp.TotalAmount = null;
                            }
                            //emp.ChaluAmount = worksheet.Cells[row, 3].Text.Trim();
                            //emp.Punjigat = worksheet.Cells[row, 4].Text.Trim();
                            // emp.TotalAmount = worksheet.Cells[row, 5].Text.Trim();
                            emp.IsActive = true;

                            list.Add(emp);
                        }
                        data = list;
                    }
                    model.list = data;
                 //   var i = pro.InsertUpdateBudgetUpasirshakDetail(model);
                    var i = pro.InsertExcelUpload(model);
                    if (i>0)
                    {
                        ViewBag.Message = "Data Inserted!!";
                    }
                    else
                    {
                        ViewBag.Message = "Data Not Inserted!!";
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.error = "Excel Data not Formated : Please Verify Your Excel Sheet ";
            }
            return View(model);
        }
    }
}