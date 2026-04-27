using Microsoft.Ajax.Utilities;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using Planning.Areas.Admin.Models;
using Planning.Areas.Admin.Providers;
using Planning.Planning.Entities;
using System;
using System.Activities.Validation;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;
using System.Web.UI;
using System.Windows.Documents;

namespace Planning.Areas.Admin.Controllers
{
    public class PIU_PUDBCController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        PIU_PUDBCProvider pro = new PIU_PUDBCProvider();

        // GET: Admin/PIU_PUDBC
        public ActionResult Index(int? Page, int? FiscalYearId, int? OfficeId, int? BudgetUpasirshakId)
        {
            int Paged = (Page ?? 0) <= 0 ? 1 : Page.Value;
            PIU_PUDBCViewModel model = new PIU_PUDBCViewModel();
            model.list = pro.PIUList();

            // OfficeId = Ward_No (Office User is considered as ward user according to old coding table. )
            var officeId = Utility.CommonUtility.GetCurrentUserOfficeId();
            if (officeId != null)
            {
                model.list = model.list.Where(x => x.OfficeId == officeId).ToList();
            }
            if (FiscalYearId != null)
            {
                model.list = model.list.Where(x => x.FiscalYearRecordId == FiscalYearId).ToList();
            }
            if (OfficeId != null && OfficeId > 0)
            {
                model.list = model.list.Where(x => x.OfficeId == OfficeId).ToList();
            }
            if (BudgetUpasirshakId != null && BudgetUpasirshakId > 0)
            {
                model.list = model.list.Where(x => x.BudgetUpasirshakId == BudgetUpasirshakId).ToList();
            }
            model.Pager.CurrentPage = Paged;
            model.Pager.PageSize = 10;

            return View(model);
        }

        public ActionResult Create(int? id)
        {
            PIU_PUDBCViewModel model = new PIU_PUDBCViewModel();
            if (id > 0)
            {
                model = pro.GetPIUById(id ?? 0);
            }

            return View(model);
        }
        [HttpPost]
        public ActionResult Create(PIU_PUDBCViewModel model, HttpPostedFileBase FilePath)
        {

            if (FilePath != null)
            {
                var file = Utility.CommonUtility.GetUploadedImagePath(FilePath, "/Documents/PIUFiles/");
                model.FilePath = file.RelativePath;
                //var imagePath = "/Documents/PIUFiles/";
                //string filename = Guid.NewGuid().ToString() + "_" + System.IO.Path.GetFileName(FilePath.FileName);
                //string serverPath = HttpContext.Server.MapPath("~" + imagePath);
                //if (!Directory.Exists(serverPath))
                //{
                //    Directory.CreateDirectory(serverPath);
                //}
                //string path = Path.Combine(Server.MapPath(imagePath) + filename);
                //FilePath.SaveAs(path);
                //model.FilePath = path;

            }
            if (model.karyaKaramlist.Count > 0)
            {
                foreach (var item in model.karyaKaramlist)
                {
                    if (item.Nibedak_FilePath1 != null)
                    {
                        var file = Utility.CommonUtility.GetUploadedImagePath(item.Nibedak_FilePath1, "/Documents/PIUFiles/");
                        item.Nibedak_FilePath = file.RelativePath;
                    }

                    //var imagePath = "/Documents/PIUFiles/";
                    //string filename = Guid.NewGuid().ToString() + "_" + System.IO.Path.GetFileName(item.Nibedak_FilePath1.FileName);
                    //string serverPath = HttpContext.Server.MapPath("~" + imagePath);
                    //if (!Directory.Exists(serverPath))
                    //{
                    //    Directory.CreateDirectory(serverPath);
                    //}
                    //string path = Path.Combine(Server.MapPath(imagePath) + filename);
                    //item.Nibedak_FilePath1.SaveAs(path);
                    //item.Nibedak_FilePath = imagePath + filename;
                    foreach (var item1 in item.DPRFileList)
                    {
                        if (item1.file != null)
                        {
                            var file = Utility.CommonUtility.GetUploadedImagePath(item1.file, "/Documents/PIUFiles/");
                            item1.DPRFilePath = file.RelativePath;
                        }
                        else
                        {
                            item.DPRFileList.Remove(item1);
                        }
                    }

                }
            }
            if (model.karmgatlist.Count > 0)
            {
                foreach (var item in model.karmgatlist)
                {
                    if (item.BahuBarsiya_FilePath1 != null)
                    {
                        var file = Utility.CommonUtility.GetUploadedImagePath(item.BahuBarsiya_FilePath1, "/Documents/PIUFiles/");
                        item.BahuBarsiya_FilePath = file.RelativePath;
                    }
                    if (item.NibedakFilePath1 != null)
                    {
                        var file = Utility.CommonUtility.GetUploadedImagePath(item.NibedakFilePath1, "/Documents/PIUFiles/");
                        item.NibedakFilePath = file.RelativePath;
                    }
                    if (item.Shrot_Sunischit_FilePath1 != null)
                    {
                        var file = Utility.CommonUtility.GetUploadedImagePath(item.Shrot_Sunischit_FilePath1, "/Documents/PIUFiles/");
                        item.Shrot_Sunischit_FilePath = file.RelativePath;
                    }
                    //var imagePath = "/Documents/PIUFiles/";
                    //string filename = Guid.NewGuid().ToString() + "_" + System.IO.Path.GetFileName(item.Nibedak_FilePath1.FileName);
                    //string serverPath = HttpContext.Server.MapPath("~" + imagePath);
                    //if (!Directory.Exists(serverPath))
                    //{
                    //    Directory.CreateDirectory(serverPath);
                    //}
                    //string path = Path.Combine(Server.MapPath(imagePath) + filename);
                    //item.Nibedak_FilePath1.SaveAs(path);
                    //item.Nibedak_FilePath = imagePath + filename;

                    foreach (var item1 in item.DPRFileList)
                    {
                        if (item1.file != null)
                        {
                            var file = Utility.CommonUtility.GetUploadedImagePath(item1.file, "/Documents/PIUFiles/");
                            item1.DPRFilePath = file.RelativePath;
                        }
                    }

                }
            }
            var id = pro.InsertUpdatePIU_PUDBC(model);
            if (id > 0)
            {
                return RedirectToAction("Create", new { id = id });
            }
            else
            {
                return View(model);
            }
        }

        public ActionResult AddKramgat(int? id)
        {
            PIU_PUDBC_KramgatViewModel model = new PIU_PUDBC_KramgatViewModel();
            if (id > 0)
            {
                model = pro.GetDetailOfKramgat((int)id);
            }
            return PartialView("_AddKramgat", model);
        }

        public ActionResult AddNayaKaryakaram(int? id)
        {
            PIU_PUDBC_New_KaryakaramViewModel model = new PIU_PUDBC_New_KaryakaramViewModel();
            if (id > 0)
            {
                model = pro.GetDetailOfNewKaryaKaram((int)id);


            }
            return PartialView("_AddNayaKaryakaram", model);
        }
        public ActionResult AddDPRFile()
        {
            DPRFileViewModel model = new DPRFileViewModel();
            //  PIU_PUDBC_KramgatViewModel model = new PIU_PUDBC_KramgatViewModel();
            return PartialView("_AddDPRFile", model);
        }

        public ActionResult DetailNew(int id)
        {
            var data = pro.GetDetailOfNewKaryaKaram(id);

            return View(data);
        }
        public ActionResult DetailKramgat(int id)
        {
            var data = pro.GetDetailOfKramgat(id);

            return View(data);
        }

        public ActionResult ExcelUpload()
        {
            PIU_PUDBCViewModel model = new PIU_PUDBCViewModel();
            return View(model);
        }

        [HttpPost]
        public ActionResult ExcelUpload(PIU_PUDBCViewModel m, HttpPostedFileBase file)
        {
            var data = new List<PIU_PUDBC_KramgatViewModel>();
            var fiscalYearId = Utility.CommonUtility.GetCurrentFiscalYearId();
            var model1 = new PIU_PUDBCViewModel();
            var m1 = new List<PIU_PUDBCViewModel>();
            List<PIU_PUDBC_KramgatViewModel> list = new List<PIU_PUDBC_KramgatViewModel>();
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
                        var columncount = worksheet.Columns.Count();
                        var budgetUpasirshakId = 0;
                        //var budgetSirshak = worksheet.Cells[1, 1].Text.Remove(0, 10).Trim();
                        //if (budgetSirshak != null && budgetSirshak != "")
                        //{
                        // budgetUpasirshakId = Utility.CommonUtility.GetBudgetUpasirshakId(budgetSirshak.Trim());
                        //}

                        var m2 = new List<PIU_PUDBCViewModel>();
                        for (int row = 5; row <= rowCount; row++)
                        {
                            var officeId = 0;
                            var officeName = worksheet.Cells[row, 1].Text.Trim();
                            if (officeName != null && officeName != "")
                            {
                                officeId = Utility.CommonUtility.GetOfficeId(officeName.Trim());
                            }
                            var checkData1 = worksheet.Cells[row, 1].Text.Trim();
                            var checkData2 = worksheet.Cells[row, 2].Text.Trim();
                            var model = new PIU_PUDBCViewModel();
                            if (checkData1 != "")
                            {
                                model.BudgetAmount = m.BudgetAmount;
                                model.FiscalYearRecordId = fiscalYearId;
                                //   model.KaryaKaramMag_Kramagat = true;                               
                                model.Status = true;
                                model.OfficeId = officeId;
                                model.OfficeName = officeName;
                                model.BudgetUpasirshakId = m.BudgetUpasirshakId;
                                model.ChaluOrPunjigat = 2;

                                // true = naya || false = kramgat
                                if (m.NayaOrKramgat1 == 1)
                                {
                                    model.NayaOrKramgat = true;
                                    model.KaryaKaramMag_Naya = true;
                                    model.NayaOrKramgat1 = 1;
                                }
                                if (m.NayaOrKramgat1 == 2)
                                {
                                    model.NayaOrKramgat = false;
                                    model.KaryaKaramMag_Kramagat = true;
                                    model.NayaOrKramgat1 = 2;
                                }
                                m2.Add(model);
                            }
                        }

                        foreach (var item in m2)
                        {
                            var officeName2 = "";
                            for (int row = 5; row <= rowCount; row++)
                            {

                                var checkData1 = worksheet.Cells[row, 1].Text.Trim();
                                var checkData2 = worksheet.Cells[row, 2].Text.Trim();
                                if (checkData1 != "")
                                {
                                    officeName2 = worksheet.Cells[row, 1].Text.Trim();
                                }
                                if (checkData1 == "" && checkData2 != "")
                                {
                                    var officeName = worksheet.Cells[row, 1].Text.Trim();
                                    var m3 = new PIU_PUDBC_KramgatViewModel();
                                    if (item.OfficeName.Trim() == officeName2.Trim())
                                    {

                                        m3.LMBISCode = worksheet.Cells[row, 2].Text.Trim();
                                        m3.KaryaKaram = worksheet.Cells[row, 3].Text.Trim();
                                        m3.KarchaSirshark = worksheet.Cells[row, 4].Text.Trim();
                                        if (!string.IsNullOrWhiteSpace(worksheet.Cells[row, 5].Text.Trim()))
                                        {
                                            if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 5].Text.Trim()) == true)
                                            {
                                                m3.Budget = Convert.ToString(Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 5].Text.Trim())));

                                            }
                                            else
                                            {
                                                m3.Budget = Convert.ToString(Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 5].Text.Trim())));
                                            }

                                        }
                                        else
                                        {
                                            m3.Budget = null;
                                        }
                                        if (!string.IsNullOrWhiteSpace(worksheet.Cells[row, 6].Text.Trim()))
                                        {
                                            if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 6].Text.Trim()) == true)
                                            {
                                                m3.SamjhautaRakam = Convert.ToString(Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 6].Text.Trim())));

                                            }
                                            else
                                            {
                                                m3.SamjhautaRakam = Convert.ToString(Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 6].Text.Trim())));
                                            }
                                        }
                                        else
                                        {
                                            m3.SamjhautaRakam = null;
                                        }

                                        if ((worksheet.Cells[row, 7].Text.Trim()) != "")
                                        {
                                            m3.SamjhautaMiti = worksheet.Cells[row, 7].Text.Trim();

                                        }
                                        else
                                        {
                                            m3.SamjhautaMiti = "";
                                        }
                                        if (worksheet.Cells[row, 8].Text.Trim() != "")
                                        {
                                            m3.SampannaMiti = worksheet.Cells[row, 8].Text.Trim();

                                        }
                                        else
                                        {
                                            m3.SampannaMiti = "";
                                        }
                                        if (worksheet.Cells[row, 9].Text.Trim() != "")
                                        {
                                            m3.KaryanawanId = Utility.CommonUtility.GetKaryanawanId(worksheet.Cells[row, 9].Text.Trim());

                                        }
                                        else
                                        {
                                            m3.KaryanawanId = null;
                                        }
                                        if (worksheet.Cells[row, 10].Text.Trim() != "")
                                        {

                                            if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 10].Text.Trim()) == true)
                                            {
                                                m3.SamjhautaDehkiAsarMasantaKharcha = Convert.ToString(Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 10].Text.Trim())));

                                            }
                                            else
                                            {
                                                m3.SamjhautaDehkiAsarMasantaKharcha = Convert.ToString(Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 10].Text.Trim())));
                                            }
                                        }
                                        else
                                        {
                                            m3.SamjhautaDehkiAsarMasantaKharcha = null;
                                        }
                                        if (!string.IsNullOrWhiteSpace(worksheet.Cells[row, 11].Text.Trim()))
                                        {
                                            if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 11].Text.Trim()) == true)
                                            {
                                                m3.KarchaAmount = Convert.ToString(Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 11].Text.Trim())));

                                            }
                                            else
                                            {
                                                m3.KarchaAmount = Convert.ToString(Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 11].Text.Trim())));
                                            }
                                        }
                                        else
                                        {
                                            m3.KarchaAmount = null;
                                        }
                                        if (!string.IsNullOrWhiteSpace(worksheet.Cells[row, 12].Text.Trim()))
                                        {
                                            if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 12].Text.Trim()) == true)
                                            {
                                                m3.FYBudget = Convert.ToString(Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 12].Text.Trim())));

                                            }
                                            else
                                            {
                                                m3.FYBudget = Convert.ToString(Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 12].Text.Trim())));
                                            }
                                        }
                                        else
                                        {
                                            m3.FYBudget = null;
                                        }
                                        //if(row == 51)
                                        //{

                                        //}
                                        if (!string.IsNullOrWhiteSpace(worksheet.Cells[row, 13].Text.Trim()))
                                        {

                                            if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 13].Text.Trim()) == true)
                                            {
                                                m3.RunningFYEstKharcha = Convert.ToString(Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 13].Text.Trim())));

                                            }
                                            else
                                            {

                                                m3.RunningFYEstKharcha = Convert.ToString(Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 13].Text.Trim())));
                                            }
                                        }
                                        else
                                        {
                                            m3.RunningFYEstKharcha = null;
                                        }

                                        if (worksheet.Cells[row, 14].Text.Trim() != "")
                                        {
                                            if (Utility.CommonUtility.GetSampannaHuneNahuney(worksheet.Cells[row, 14].Text.Trim()) == 1)
                                            {
                                                m3.RunningFYComplition = true;
                                            }
                                            else if (Utility.CommonUtility.GetSampannaHuneNahuney(worksheet.Cells[row, 14].Text.Trim()) == 2)
                                            {
                                                m3.RunningFYComplition = false;
                                            }
                                            else
                                            {
                                                m3.RunningFYComplition = null;
                                            }
                                        }
                                        else
                                        {
                                            m3.RunningFYComplition = null;
                                        }


                                        if (!string.IsNullOrWhiteSpace(worksheet.Cells[row, 15].Text.Trim()) && worksheet.Cells[row, 15].Text.Trim() != "")
                                        {
                                            m3.SirgitDayityo = Convert.ToString(Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 15].Text.Trim())));
                                        }
                                        else
                                        {
                                            //calculation needed 6-(10+11+13)
                                            if (m3.SamjhautaRakam != null && (m3.SamjhautaDehkiAsarMasantaKharcha != null || m3.KarchaAmount != null || m3.RunningFYEstKharcha != null))
                                            {
                                                m3.SirgitDayityo = (Convert.ToDecimal(m3.SamjhautaRakam) - (Convert.ToDecimal(m3.SamjhautaDehkiAsarMasantaKharcha) + Convert.ToDecimal(m3.KarchaAmount) + Convert.ToDecimal(m3.RunningFYEstKharcha))).ToString();
                                            }
                                            else
                                            {
                                                m3.SirgitDayityo = null;
                                            }

                                        }
                                        if (!string.IsNullOrWhiteSpace(worksheet.Cells[row, 16].Text.Trim()))
                                        {
                                            if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 16].Text.Trim()) == true)
                                            {
                                                m3.NextFYEstBudget = Convert.ToString(Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 16].Text.Trim())));

                                            }
                                            else
                                            {
                                                m3.NextFYEstBudget = Convert.ToString(Convert.ToDecimal(worksheet.Cells[row, 16].Text.Trim()));
                                            }
                                        }
                                        else
                                        {
                                            m3.NextFYEstBudget = null;
                                        }
                                        if (!string.IsNullOrWhiteSpace(worksheet.Cells[row, 17].Text.Trim()))
                                        {
                                            if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 17].Text.Trim()) == true)
                                            {
                                                m3.PrathamTrimasik = (int)Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 17].Text.Trim()));
                                            }
                                            else
                                            {
                                                m3.PrathamTrimasik = (int)Convert.ToDecimal(worksheet.Cells[row, 17].Text.Trim());
                                            }
                                        }
                                        else
                                        {
                                            m3.PrathamTrimasik = null;
                                        }
                                        if (!string.IsNullOrWhiteSpace(worksheet.Cells[row, 18].Text.Trim()))
                                        {
                                            if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 18].Text.Trim()) == true)
                                            {
                                                m3.DosroTrimasik = (int)Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 18].Text.Trim()));
                                            }
                                            else
                                            {
                                                m3.DosroTrimasik = (int)Convert.ToDecimal(worksheet.Cells[row, 18].Text.Trim());

                                            }
                                        }
                                        else
                                        {
                                            m3.DosroTrimasik = null;
                                        }
                                        if (!string.IsNullOrWhiteSpace(worksheet.Cells[row, 19].Text.Trim()))
                                        {
                                            if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 19].Text.Trim()) == true)
                                            {
                                                m3.TesroTrimasik = (int)Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 19].Text.Trim()));
                                            }
                                            else
                                            {
                                                m3.TesroTrimasik = (int)Convert.ToDecimal(worksheet.Cells[row, 19].Text.Trim());
                                            }
                                        }
                                        else
                                        {
                                            m3.TesroTrimasik = null;
                                        }
                                        if (!string.IsNullOrWhiteSpace(worksheet.Cells[row, 20].Text.Trim()))
                                        {
                                            if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 20].Text.Trim()) == true)
                                            {
                                                m3.ChauthoTrimasik = (int)Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 20].Text.Trim()));
                                            }
                                            else
                                            {
                                                m3.ChauthoTrimasik = (int)Convert.ToDecimal(worksheet.Cells[row, 20].Text.Trim());
                                            }
                                        }
                                        else
                                        {
                                            m3.ChauthoTrimasik = null;
                                        }

                                        if (worksheet.Cells[row, 21].Text.Trim() != "")
                                        {
                                            m3.BhaubarsiyaShrotSunischitKramgat = worksheet.Cells[row, 21].Text.Trim();
                                        }
                                        else
                                        {
                                            m3.BhaubarsiyaShrotSunischitKramgat = null;
                                        }
                                        if (worksheet.Cells[row, 22].Text.Trim() != "")
                                        {
                                            m3.Kaifiyat = worksheet.Cells[row, 22].Text.Trim();
                                        }
                                        else
                                        {
                                            m3.Kaifiyat = null;
                                        }
                                        item.karmgatlist.Add(m3);
                                    }
                                }

                            }
                        }
                        m1 = m2;
                        //    data = list;
                    }
                    // model1 = data1;
                    var i = pro.InsertUpdateExcelPIU_PUDBCNew(m1);
                    if (i > 0)
                    {
                        ViewBag.Status = 1;
                        ViewBag.Message = "Data Inserted[" + i + "कार्यक्रम ].";
                    }
                    else
                    {
                        ViewBag.Status = 0;
                        ViewBag.Message = "Data Not Inserted.";
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.error = "Excel Data not Formated : Please Verify Your Excel Sheet ";
            }
            return View(model1);
        }

        [HttpPost] //Backup
        public ActionResult ExcelUpload1(PIU_PUDBCViewModel m, HttpPostedFileBase file)
        {
            var data = new List<PIU_PUDBC_KramgatViewModel>();
            var model = new PIU_PUDBCViewModel();
            model.BudgetAmount = m.BudgetAmount;
            model.FiscalYearRecordId = m.FiscalYearRecordId;
            model.YojanaName = m.YojanaName;
            model.FilePath = m.FilePath;
            if (m.NayaOrKramgat1 == 1)
            {
                model.KaryaKaramMag_Naya = true;
            }
            else
            {
                model.KaryaKaramMag_Kramagat = true;
            }
            model.Status = m.Status;
            //model.KaryaKaramMag_Naya = m.KaryaKaramMag_Naya;
            //model.KaryaKaramMag_Kramagat = true;
            model.OfficeId = m.OfficeId;
            model.BudgetUpasirshakId = m.BudgetUpasirshakId;
            model.ChaluOrPunjigat = 2;
            //if (m.ChaluOrPunjigat == 1)
            //{
            //    model.ChaluOrPunjigat = 1;
            //}
            //else
            //{
            //    model.ChaluOrPunjigat = 2;
            //}
            List<PIU_PUDBC_KramgatViewModel> list = new List<PIU_PUDBC_KramgatViewModel>();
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
                            var amount = "";
                            var ward = "";
                            //  var  columns = worksheet.Columns.Count();

                            PIU_PUDBC_KramgatViewModel emp = new PIU_PUDBC_KramgatViewModel();
                            emp.KaryaKaram = worksheet.Cells[row, 1].Text.Trim();
                            emp.KarchaSirshark = worksheet.Cells[row, 2].Text.Trim();

                            if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 3].Text.Trim()) == true)
                            {
                                emp.Budget = Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 3].Text.Trim());
                            }
                            else
                            {
                                emp.Budget = worksheet.Cells[row, 3].Text.Trim();
                            }
                            //if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 4].Text.Trim()) == true)
                            //{
                            //    emp.KarchaAmount = Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 4].Text.Trim());
                            //}
                            //else
                            //{
                            //    emp.KarchaAmount = worksheet.Cells[row, 4].Text.Trim();
                            //}
                            if (worksheet.Cells[row, 4].Text != null || worksheet.Cells[row, 4].Text.Trim() != "")
                            {
                                emp.PrimanId = Utility.CommonUtility.GetEkaiId(worksheet.Cells[row, 4].Text);
                            }
                            else
                            {
                                emp.PrimanId = null;
                            }
                            if (worksheet.Cells[row, 5].Text != null || worksheet.Cells[row, 5].Text.Trim() != "")
                            {
                                emp.ParimanDetail = worksheet.Cells[row, 5].Text;
                            }
                            else
                            {
                                emp.ParimanDetail = null;
                            }
                            if (worksheet.Cells[row, 6].Text != null || worksheet.Cells[row, 6].Text.Trim() != "")
                            {
                                emp.SourceId = Utility.CommonUtility.GetShrotId(worksheet.Cells[row, 6].Text);
                            }
                            else
                            {
                                emp.SourceId = null;
                            }
                            if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 7].Text.Trim()) == true)
                            {
                                emp.SamjhautaRakam = Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 7].Text.Trim());
                            }
                            else
                            {
                                emp.SamjhautaRakam = worksheet.Cells[row, 7].Text.Trim();
                            }
                            emp.SamjhautaMiti = worksheet.Cells[row, 8].Text.Trim();
                            emp.SampannaMiti = worksheet.Cells[row, 9].Text.Trim();
                            if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 10].Text.Trim()) == true)
                            {
                                emp.PrathamTrimasikAmt = Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 10].Text.Trim());
                            }
                            else
                            {
                                emp.PrathamTrimasikAmt = worksheet.Cells[row, 10].Text.Trim();
                            }
                            if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 11].Text.Trim()) == true)
                            {
                                emp.DosroTrimasikAmt = Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 11].Text.Trim());
                            }
                            else
                            {
                                emp.DosroTrimasikAmt = worksheet.Cells[row, 11].Text.Trim();
                            }
                            if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 12].Text.Trim()) == true)
                            {
                                emp.TesroTrimasikAmt = Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 12].Text.Trim());
                            }
                            else
                            {
                                emp.TesroTrimasikAmt = worksheet.Cells[row, 12].Text.Trim();
                            }
                            if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 13].Text.Trim()) == true)
                            {
                                emp.ChauthoTrimasikAmt = Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 13].Text.Trim());
                            }
                            else
                            {
                                emp.ChauthoTrimasikAmt = worksheet.Cells[row, 13].Text.Trim();
                            }
                            //     emp.SamjhautaRakam = worksheet.Cells[row, 3].Text.Trim();
                            //  emp.Amount = Convert.ToDecimal(amount);
                            list.Add(emp);
                        }
                        data = list;
                    }
                    model.karmgatlist = data;
                    var i = pro.InsertUpdatePIU_PUDBC(model);
                    if (i > 0)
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

        [HttpPost]
        public ActionResult ExcelUploadApprove()
        {
            return View();
        }
        public ActionResult ChaluExcelUpload()
        {
            PIU_PUDBCViewModel model = new PIU_PUDBCViewModel();
            return View(model);
        }
        [HttpPost]
        public ActionResult ChaluExcelUpload(PIU_PUDBCViewModel m, HttpPostedFileBase file)
        {
            var data = new List<PIU_PUDBC_KramgatViewModel>();
            var fiscalYearId = Utility.CommonUtility.GetCurrentFiscalYearId();
            var model1 = new PIU_PUDBCViewModel();
            var m1 = new List<PIU_PUDBCViewModel>();
            List<PIU_PUDBC_KramgatViewModel> list = new List<PIU_PUDBC_KramgatViewModel>();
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
                        var columncount = worksheet.Columns.Count();
                        var budgetUpasirshakId = 0;
                        //var budgetSirshak = worksheet.Cells[1, 1].Text.Remove(0, 10).Trim();
                        //if (budgetSirshak != null && budgetSirshak != "")
                        //{
                        // budgetUpasirshakId = Utility.CommonUtility.GetBudgetUpasirshakId(budgetSirshak.Trim());
                        //}

                        var m2 = new List<PIU_PUDBCViewModel>();
                        for (int row = 5; row <= rowCount; row++)
                        {
                            var officeId = 0;
                            var officeName = worksheet.Cells[row, 1].Text.Trim();
                            if (officeName != null && officeName != "")
                            {
                                officeId = Utility.CommonUtility.GetOfficeId(officeName.Trim());
                            }
                            var checkData1 = worksheet.Cells[row, 1].Text.Trim();
                            var checkData2 = worksheet.Cells[row, 2].Text.Trim();
                            var model = new PIU_PUDBCViewModel();
                            if (checkData1 != "")
                            {
                                model.BudgetAmount = m.BudgetAmount;
                                model.FiscalYearRecordId = fiscalYearId;
                                //   model.KaryaKaramMag_Kramagat = true;
                                model.Status = true;
                                model.OfficeId = officeId;
                                model.OfficeName = officeName;
                                model.BudgetUpasirshakId = m.BudgetUpasirshakId;
                                model.ChaluOrPunjigat = 1;

                                //true=naya || false = kramgat
                                if (m.NayaOrKramgat1 == 1)
                                {
                                    model.NayaOrKramgat = true;
                                    model.KaryaKaramMag_Naya = true;
                                    model.NayaOrKramgat1 = 1;
                                }
                                if (m.NayaOrKramgat1 == 2)
                                {
                                    model.NayaOrKramgat = false;
                                    model.KaryaKaramMag_Kramagat = true;
                                    model.NayaOrKramgat1 = 2;
                                }
                                m2.Add(model);
                            }
                        }

                        foreach (var item in m2)
                        {
                            var officeName2 = "";
                            for (int row = 5; row <= rowCount; row++)
                            {

                                var checkData1 = worksheet.Cells[row, 1].Text.Trim();
                                var checkData2 = worksheet.Cells[row, 2].Text.Trim();
                                if (checkData1 != "")
                                {
                                    officeName2 = worksheet.Cells[row, 1].Text.Trim();
                                }
                                if (checkData1 == "" && checkData2 != "")
                                {
                                    var officeName = worksheet.Cells[row, 1].Text.Trim();
                                    var m3 = new PIU_PUDBC_KramgatViewModel();
                                    if (item.OfficeName.Trim() == officeName2.Trim())
                                    {

                                        m3.LMBISCode = worksheet.Cells[row, 2].Text.Trim();
                                        m3.KaryaKaram = worksheet.Cells[row, 3].Text.Trim();
                                        m3.KarchaSirshark = worksheet.Cells[row, 4].Text.Trim();
                                        if (!string.IsNullOrWhiteSpace(worksheet.Cells[row, 5].Text.Trim()))
                                        {
                                            if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 5].Text.Trim()) == true)
                                            {
                                                m3.Budget = Convert.ToString(Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 5].Text.Trim())));

                                            }
                                            else
                                            {
                                                m3.Budget = Convert.ToString(Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 5].Text.Trim())));
                                            }

                                        }
                                        else
                                        {
                                            m3.Budget = null;
                                        }
                                        if (!string.IsNullOrWhiteSpace(worksheet.Cells[row, 6].Text.Trim()))
                                        {
                                            if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 6].Text.Trim()) == true)
                                            {
                                                m3.SamjhautaRakam = Convert.ToString(Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 6].Text.Trim())));

                                            }
                                            else
                                            {
                                                m3.SamjhautaRakam = Convert.ToString(Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 6].Text.Trim())));
                                            }
                                        }
                                        else
                                        {
                                            m3.SamjhautaRakam = null;
                                        }

                                        if ((worksheet.Cells[row, 7].Text.Trim()) != "")
                                        {
                                            m3.SamjhautaMiti = worksheet.Cells[row, 7].Text.Trim();

                                        }
                                        else
                                        {
                                            m3.SamjhautaMiti = "";
                                        }
                                        if (worksheet.Cells[row, 8].Text.Trim() != "")
                                        {
                                            m3.SampannaMiti = worksheet.Cells[row, 8].Text.Trim();

                                        }
                                        else
                                        {
                                            m3.SampannaMiti = "";
                                        }
                                        if (worksheet.Cells[row, 9].Text.Trim() != "")
                                        {
                                            m3.KaryanawanId = Utility.CommonUtility.GetKaryanawanId(worksheet.Cells[row, 9].Text.Trim());

                                        }
                                        else
                                        {
                                            m3.KaryanawanId = null;
                                        }
                                        if (worksheet.Cells[row, 10].Text.Trim() != "")
                                        {

                                            if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 10].Text.Trim()) == true)
                                            {
                                                m3.SamjhautaDehkiAsarMasantaKharcha = Convert.ToString(Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 10].Text.Trim())));

                                            }
                                            else
                                            {
                                                m3.SamjhautaDehkiAsarMasantaKharcha = Convert.ToString(Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 10].Text.Trim())));
                                            }
                                        }
                                        else
                                        {
                                            m3.SamjhautaDehkiAsarMasantaKharcha = null;
                                        }
                                        if (!string.IsNullOrWhiteSpace(worksheet.Cells[row, 11].Text.Trim()))
                                        {
                                            if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 11].Text.Trim()) == true)
                                            {
                                                m3.KarchaAmount = Convert.ToString(Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 11].Text.Trim())));

                                            }
                                            else
                                            {
                                                m3.KarchaAmount = Convert.ToString(Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 11].Text.Trim())));
                                            }
                                        }
                                        else
                                        {
                                            m3.KarchaAmount = null;
                                        }
                                        if (!string.IsNullOrWhiteSpace(worksheet.Cells[row, 12].Text.Trim()))
                                        {
                                            if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 12].Text.Trim()) == true)
                                            {
                                                m3.FYBudget = Convert.ToString(Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 12].Text.Trim())));

                                            }
                                            else
                                            {
                                                m3.FYBudget = Convert.ToString(Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 12].Text.Trim())));
                                            }
                                        }
                                        else
                                        {
                                            m3.FYBudget = null;
                                        }
                                        //if(row == 51)
                                        //{

                                        //}
                                        if (!string.IsNullOrWhiteSpace(worksheet.Cells[row, 13].Text.Trim()))
                                        {

                                            if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 13].Text.Trim()) == true)
                                            {
                                                m3.RunningFYEstKharcha = Convert.ToString(Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 13].Text.Trim())));

                                            }
                                            else
                                            {

                                                m3.RunningFYEstKharcha = Convert.ToString(Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 13].Text.Trim())));
                                            }
                                        }
                                        else
                                        {
                                            m3.RunningFYEstKharcha = null;
                                        }

                                        if (worksheet.Cells[row, 14].Text.Trim() != "")
                                        {
                                            if (Utility.CommonUtility.GetSampannaHuneNahuney(worksheet.Cells[row, 14].Text.Trim()) == 1)
                                            {
                                                m3.RunningFYComplition = true;
                                            }
                                            else if (Utility.CommonUtility.GetSampannaHuneNahuney(worksheet.Cells[row, 14].Text.Trim()) == 2)
                                            {
                                                m3.RunningFYComplition = false;
                                            }
                                            else
                                            {
                                                m3.RunningFYComplition = null;
                                            }
                                        }
                                        else
                                        {
                                            m3.RunningFYComplition = null;
                                        }


                                        if (!string.IsNullOrWhiteSpace(worksheet.Cells[row, 15].Text.Trim()) && worksheet.Cells[row, 15].Text.Trim() != "")
                                        {
                                            m3.SirgitDayityo = Convert.ToString(Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 15].Text.Trim())));
                                        }
                                        else
                                        {
                                            //calculation needed 6-(10+11+13)
                                            if (m3.SamjhautaRakam != null && (m3.SamjhautaDehkiAsarMasantaKharcha != null || m3.KarchaAmount != null || m3.RunningFYEstKharcha != null))
                                            {
                                                m3.SirgitDayityo = (Convert.ToDecimal(m3.SamjhautaRakam) - (Convert.ToDecimal(m3.SamjhautaDehkiAsarMasantaKharcha) + Convert.ToDecimal(m3.KarchaAmount) + Convert.ToDecimal(m3.RunningFYEstKharcha))).ToString();
                                            }
                                            else
                                            {
                                                m3.SirgitDayityo = null;
                                            }

                                        }
                                        if (!string.IsNullOrWhiteSpace(worksheet.Cells[row, 16].Text.Trim()))
                                        {
                                            if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 16].Text.Trim()) == true)
                                            {
                                                m3.NextFYEstBudget = Convert.ToString(Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 16].Text.Trim())));

                                            }
                                            else
                                            {
                                                m3.NextFYEstBudget = Convert.ToString(Convert.ToDecimal(worksheet.Cells[row, 16].Text.Trim()));
                                            }
                                        }
                                        else
                                        {
                                            m3.NextFYEstBudget = null;
                                        }
                                        if (!string.IsNullOrWhiteSpace(worksheet.Cells[row, 17].Text.Trim()))
                                        {
                                            if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 17].Text.Trim()) == true)
                                            {
                                                m3.PrathamTrimasik = (int)Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 17].Text.Trim()));
                                            }
                                            else
                                            {
                                                m3.PrathamTrimasik = (int)Convert.ToDecimal(worksheet.Cells[row, 17].Text.Trim());
                                            }
                                        }
                                        else
                                        {
                                            m3.PrathamTrimasik = null;
                                        }
                                        if (!string.IsNullOrWhiteSpace(worksheet.Cells[row, 18].Text.Trim()))
                                        {
                                            if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 18].Text.Trim()) == true)
                                            {
                                                m3.DosroTrimasik = (int)Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 18].Text.Trim()));
                                            }
                                            else
                                            {
                                                m3.DosroTrimasik = (int)Convert.ToDecimal(worksheet.Cells[row, 18].Text.Trim());

                                            }
                                        }
                                        else
                                        {
                                            m3.DosroTrimasik = null;
                                        }
                                        if (!string.IsNullOrWhiteSpace(worksheet.Cells[row, 19].Text.Trim()))
                                        {
                                            if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 19].Text.Trim()) == true)
                                            {
                                                m3.TesroTrimasik = (int)Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 19].Text.Trim()));
                                            }
                                            else
                                            {
                                                m3.TesroTrimasik = (int)Convert.ToDecimal(worksheet.Cells[row, 19].Text.Trim());
                                            }
                                        }
                                        else
                                        {
                                            m3.TesroTrimasik = null;
                                        }
                                        if (!string.IsNullOrWhiteSpace(worksheet.Cells[row, 20].Text.Trim()))
                                        {
                                            if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 20].Text.Trim()) == true)
                                            {
                                                m3.ChauthoTrimasik = (int)Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 20].Text.Trim()));
                                            }
                                            else
                                            {
                                                m3.ChauthoTrimasik = (int)Convert.ToDecimal(worksheet.Cells[row, 20].Text.Trim());
                                            }
                                        }
                                        else
                                        {
                                            m3.ChauthoTrimasik = null;
                                        }

                                        if (worksheet.Cells[row, 21].Text.Trim() != "")
                                        {
                                            m3.BhaubarsiyaShrotSunischitKramgat = worksheet.Cells[row, 21].Text.Trim();
                                        }
                                        else
                                        {
                                            m3.BhaubarsiyaShrotSunischitKramgat = null;
                                        }
                                        if (worksheet.Cells[row, 22].Text.Trim() != "")
                                        {
                                            m3.Kaifiyat = worksheet.Cells[row, 22].Text.Trim();
                                        }
                                        else
                                        {
                                            m3.Kaifiyat = null;
                                        }
                                        item.karmgatlist.Add(m3);
                                    }

                                }

                            }
                        }
                        m1 = m2;
                        //    data = list;
                    }
                    // model1 = data1;
                    var i = pro.InsertUpdateExcelPIU_PUDBCNew(m1);
                    if (i > 0)
                    {
                        ViewBag.Status = 1;
                        ViewBag.Message = "Data Inserted[" + i + "कार्यक्रम ].";
                    }
                    else
                    {
                        ViewBag.Status = 0;
                        ViewBag.Message = "Data Not Inserted.";
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.error = "Excel Data not Formated : Please Verify Your Excel Sheet ";
            }
            return View(model1);
        }
        //Backup
        [HttpPost]
        public ActionResult ChaluExcelUpload1(PIU_PUDBCViewModel m, HttpPostedFileBase file)
        {
            var data = new List<PIU_PUDBC_New_KaryakaramViewModel>();
            var model = new PIU_PUDBCViewModel();
            model.BudgetAmount = m.BudgetAmount;
            model.FiscalYearRecordId = m.FiscalYearRecordId;
            model.YojanaName = m.YojanaName;
            model.FilePath = m.FilePath;
            model.Status = m.Status;
            if (m.NayaOrKramgat1 == 1)
            {
                model.KaryaKaramMag_Naya = true;
            }
            else
            {
                model.KaryaKaramMag_Kramagat = true;
            }
            //   model.KaryaKaramMag_Kramagat = true;
            model.OfficeId = m.OfficeId;
            model.BudgetUpasirshakId = m.BudgetUpasirshakId;
            model.ChaluOrPunjigat = 1;
            //if (m.ChaluOrPunjigat == 1)
            //{
            //    model.ChaluOrPunjigat = 1;
            //}
            //else
            //{
            //    model.ChaluOrPunjigat = 2;
            //}
            List<PIU_PUDBC_New_KaryakaramViewModel> list = new List<PIU_PUDBC_New_KaryakaramViewModel>();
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
                            var amount = "";
                            var ward = "";

                            PIU_PUDBC_New_KaryakaramViewModel emp = new PIU_PUDBC_New_KaryakaramViewModel();
                            emp.Karyakaram = worksheet.Cells[row, 1].Text.Trim();
                            emp.KarchaSirshak = worksheet.Cells[row, 2].Text.Trim();
                            //emp.StateId =1;
                            //emp.DistrictId = 2;
                            //emp.PalikaId = 2;
                            if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 3].Text.Trim()) == true)
                            {
                                emp.Rakam = Convert.ToString(Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 3].Text.Trim())));

                            }
                            else
                            {
                                emp.Rakam = Convert.ToString(Convert.ToDecimal(worksheet.Cells[row, 3].Text.Trim()));
                            }
                            if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 4].Text.Trim()) == true)
                            {
                                emp.LagatAmount = Convert.ToString(Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 4].Text.Trim())));

                            }
                            else
                            {
                                emp.LagatAmount = Convert.ToString(Convert.ToDecimal(worksheet.Cells[row, 4].Text.Trim()));
                            }
                            if (worksheet.Cells[row, 5].Text != null || worksheet.Cells[row, 5].Text.Trim() != "")
                            {
                                emp.PrimanId = Utility.CommonUtility.GetEkaiId(worksheet.Cells[row, 5].Text);
                            }
                            else
                            {
                                emp.PrimanId = null;
                            }
                            if (worksheet.Cells[row, 6].Text != null || worksheet.Cells[row, 6].Text.Trim() != "")
                            {
                                emp.ParimanDetail = worksheet.Cells[row, 6].Text;
                            }
                            else
                            {
                                emp.ParimanDetail = null;
                            }
                            if (worksheet.Cells[row, 7].Text != null || worksheet.Cells[row, 7].Text.Trim() != "")
                            {
                                emp.SourceId = Utility.CommonUtility.GetShrotId(worksheet.Cells[row, 7].Text);
                            }
                            else
                            {
                                emp.SourceId = null;
                            }
                            if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 8].Text.Trim()) == true)
                            {
                                emp.PrathamTrimasikAmt = Convert.ToString(Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 8].Text.Trim())));

                            }
                            else
                            {
                                emp.PrathamTrimasikAmt = Convert.ToString(Convert.ToDecimal(worksheet.Cells[row, 8].Text.Trim()));
                            }
                            if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 9].Text.Trim()) == true)
                            {
                                emp.DosroTrimasikAmt = Convert.ToString(Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 9].Text.Trim())));

                            }
                            else
                            {
                                emp.DosroTrimasikAmt = Convert.ToString(Convert.ToDecimal(worksheet.Cells[row, 9].Text.Trim()));
                            }
                            if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 10].Text.Trim()) == true)
                            {
                                emp.TesroTrimasikAmt = Convert.ToString(Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 10].Text.Trim())));

                            }
                            else
                            {
                                emp.TesroTrimasikAmt = Convert.ToString(Convert.ToDecimal(worksheet.Cells[row, 10].Text.Trim()));
                            }
                            if (Utility.NepaliEnglishNumber.CheckNumber(worksheet.Cells[row, 11].Text.Trim()) == true)
                            {
                                emp.ChauthoTrimasikAmt = Convert.ToString(Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(worksheet.Cells[row, 11].Text.Trim())));

                            }
                            else
                            {
                                emp.ChauthoTrimasikAmt = Convert.ToString(Convert.ToDecimal(worksheet.Cells[row, 11].Text.Trim()));
                            }
                            //     emp.SamjhautaRakam = worksheet.Cells[row, 3].Text.Trim();
                            //  emp.Amount = Convert.ToDecimal(amount);
                            list.Add(emp);
                        }
                        data = list;
                    }
                    model.karyaKaramlist = data;
                    var i = pro.InsertUpdatePIU_PUDBC(model);
                    if (i > 0)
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
        public JsonResult EditRakam(int id, string propertyName, string value)
        {
            var status = false;
            var message = "";
            //Update data to database 
            using (var con = new PLANNINGEntities())
            {
                var records = con.PIU_PUDBC_Kramgat.Find(id);

                if (records != null)
                {
                    con.Entry(records).Property(propertyName).CurrentValue = value;
                    con.SaveChanges();
                }
                else
                {
                    message = "Error!";
                }

                return Json(new { value = value, status = status, message = message }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult EditKaryaKaram(int id, string propertyName, string value)
        {
            var status = false;
            var message = "";
            //Update data to database 
            using (var con = new PLANNINGEntities())
            {
                var records = con.PIU_PUDBC_Kramgat.Find(id);

                if (records != null)
                {
                    con.Entry(records).Property(propertyName).CurrentValue = value;
                    con.SaveChanges();
                }
                else
                {
                    message = "Error!";
                }

                return Json(new { value = value, status = status, message = message }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult ApproveDisapprove(int id, string data, int chaluPunjigat, bool work)
        {
            var status = false;
            var message = "";
            if (id > 0 && data != null && chaluPunjigat > 0)
            {
                var result = pro.ApproveDisapprove(id, data, chaluPunjigat, work);
                message = result;
                return Json(new { message = message }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { message = message }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult EditNayaRakam(int id, string propertyName, string value)
        {
            var status = false;
            var message = "";
            //Update data to database 
            using (var con = new PLANNINGEntities())
            {
                var records = con.PIU_PUDBC_New_Karyakarm.Find(id);

                if (records != null)
                {
                    con.Entry(records).Property(propertyName).CurrentValue = value;
                    con.SaveChanges();
                }
                else
                {
                    message = "Error!";
                }

                return Json(new { value = value, status = status, message = message }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult EditNayaKaram(int id, string propertyName, string value)
        {
            var status = false;
            var message = "";
            //Update data to database 
            using (var con = new PLANNINGEntities())
            {
                var records = con.PIU_PUDBC_New_Karyakarm.Find(id);

                if (records != null)
                {
                    con.Entry(records).Property(propertyName).CurrentValue = value;
                    con.SaveChanges();
                }
                else
                {
                    message = "Error!";
                }

                return Json(new { value = value, status = status, message = message }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult AllKaryakaram(PIU_PUDBCViewModel m)
        {
            PIU_PUDBCViewModel model = new PIU_PUDBCViewModel();

            if (m.BUId > 0 && m.OId <= 0 && m.FYId <= 0 && m.CorP <= 0)
            {
                PIU_PUDBCReportByBUIDViewModel m1 = new PIU_PUDBCReportByBUIDViewModel();
                m1 = pro.GetAllKaryakaramByBUID(m);
                m1.BUId = m.BUId;
                return View("AllKaryakaram_BUID", m1);
            }
            if (m.BUId > 0 && m.OId > 0 && m.FYId <= 0 && m.CorP <= 0)
            {
                PIU_PUDBCReportByBUIDViewModel m1 = new PIU_PUDBCReportByBUIDViewModel();
                m1 = pro.GetAllKaryakaramByBUID(m);
                m1.BUId = m.BUId;
                return View("AllKaryakaram_BUID", m1);
            }
            if (m.BUId > 0 && m.OId > 0 && m.FYId > 0 && m.CorP > 0)
            {
                if (ModelState.IsValid)
                {
                    model.ChaluOrPunjigat = m.CorP;
                    model.OfficeName = Utility.CommonUtility.GetOfficeName(m.OfficeId ?? 0);
                    model.BudgetUpaSirshakName = Utility.CommonUtility.GetBudgetUpasirshakName(m.BudgetUpasirshakId ?? 0);
                    if (m.OId > 0 && m.BUId > 0)
                    {
                        model = pro.AllKaryakaramList_Old(m);

                    }

                    // OfficeId = Ward_No (Office User is considered as ward user according to old coding table. )
                    var officeId = Utility.CommonUtility.GetCurrentUserOfficeId();
                    if (model != null)
                    {
                        model.OId = officeId ?? 0;
                        model.CorP = m.CorP;
                        model.BUId = m.BUId;
                    }
                    //if (officeId != null)
                    //{
                    //    model.list = model.list.Where(x => x.OfficeId == officeId).ToList();
                    //}          
                    return View("AllKaryakaram", model);
                }


            }
            return View(model);

        }
        public ActionResult AllKaryakaram_Old(PIU_PUDBCViewModel m)
        {

            PIU_PUDBCViewModel model = new PIU_PUDBCViewModel();
            if (ModelState.IsValid)
            {
                model.ChaluOrPunjigat = m.CorP;
                model.OfficeName = Utility.CommonUtility.GetOfficeName(m.OfficeId ?? 0);
                model.BudgetUpaSirshakName = Utility.CommonUtility.GetBudgetUpasirshakName(m.BudgetUpasirshakId ?? 0);
                if (m.OId > 0 && m.BUId > 0)
                {
                    model = pro.AllKaryakaramList_Old(m);

                }

                // OfficeId = Ward_No (Office User is considered as ward user according to old coding table. )
                var officeId = Utility.CommonUtility.GetCurrentUserOfficeId();
                if (model != null)
                {
                    model.OId = officeId ?? 0;
                    model.CorP = m.CorP;
                    model.BUId = m.BUId;
                }
                //if (officeId != null)
                //{
                //    model.list = model.list.Where(x => x.OfficeId == officeId).ToList();
                //}          
                return View(model);
            }
            return View(m);
        }

        public ActionResult GetAllKaryakaramByPIUId(int id)
        {
            //var data = value.Split('-');
            //var id = data[0];
            //var NayaOrKramgat = data[1];
            //if (id != null && NayaOrKramgat == "1")
            //{

            //}
            //if (id != null && NayaOrKramgat == "2")
            //{

            //}
            var data = pro.GetPIUById(id);
            if (data.NayaOrKramgat1 == 1)
            {
                return View("ListOfNayaKaryakaram", data);
            }
            if (data.NayaOrKramgat1 == 2)
            {
                return View("ListOfKramgatKaryakaram", data);
            }
            return View("Index");
        }

        public ActionResult GetDataFromNotification(int? Page)
        {
            int Paged = (Page ?? 0) <= 0 ? 1 : Page.Value;
            PIU_PUDBCViewModel model = new PIU_PUDBCViewModel();
            model.list = pro.PIUList().Where(x => x.IsNotified == false).ToList();
            var officeId = Utility.CommonUtility.GetCurrentUserOfficeId();
            if (officeId != null)
            {
                model.list = model.list.Where(x => x.OfficeId == officeId).ToList();
            }

            model.Pager.CurrentPage = Paged;
            model.Pager.PageSize = 10;

            return View(model);
        }

        public ActionResult GetDetailOfPIU_PUDBCFromNotification(int? id)
        {
            PIU_PUDBCViewModel m = new PIU_PUDBCViewModel();
            ViewBag.Result = 2;
            if (id > 0)
            {
                ViewBag.Result = pro.RemoveFromNotification(id ?? 0);
                m = pro.GetPIUById(id ?? 0);
            }
            return View(m);
        }
    }
}