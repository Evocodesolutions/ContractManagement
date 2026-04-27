using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Planning.Entities;
using System.Web.Mvc;

using Microsoft.AspNet.Identity;
using System.Threading;
using System.Security.Claims;
using Planning.Areas.Admin.Models;

using Planning.Areas.Admin.Models.ProjectsSetupViewModel;

using Planning.Models;
using System.IO;
using Planning.Areas.Admin.Models.ContractManagementViewModel;
using System.Net.Mail;
using System.Collections.Specialized;
using System.Configuration;
using System.Net;
using System.Text;

namespace Planning.Utility
{
    public class CommonUtility
    {
        public static List<ReportModel> GetReportList()
        {
            var list = new List<ReportModel>()
            {
                new ReportModel() {Id = 1, Name = "Contract Agreement", Action = "ContractReport"},
                new ReportModel() {Id = 2, Name = "निर्माण तथा खरीद कार्यको अभिलेख खाता", Action = "NirmanSellBookLog"},
                new ReportModel() {Id = 3, Name = "बैंक जमानत अभिलेखन खाता", Action = "BankJamanatAbhilakhan"},
                new ReportModel() {Id = 4, Name = "कार्यक्रम/आयोजनाको प्रतिबद्धता/कार्यान्वयन व्यक्तिगत अभिलेख खाता", Action = "AayojanaGatAvilakhan"},
                new ReportModel() {Id = 5, Name = "खरिद सम्बन्धी गोस्वारा लगत", Action = "KharidSambandhi"},
                new ReportModel() {Id = 5, Name = "Bid Security अभिलेख किताब", Action = "BidSecurityAbhilekh"},
                new ReportModel() {Id = 6, Name = "जाँचबुझ प्रतिवेदन", Action = "ContractReporttwo"},
                new ReportModel() {Id = 7, Name = "बिषेशज्ञ समुह गठन", Action = "BisheshagyaSamuhaGathan"},
                new ReportModel() {Id = 8, Name = "सम्झौता गर्न आउने", Action = "SamjhautaGarnaAune"},
                new ReportModel() {Id = 9, Name = "कार्यादेश दिइएको", Action = "KaryadeshDiyeko"},
                new ReportModel() {Id = 10, Name = "योजना सम्झौता गर्ने", Action = "YojanaSamjhautaGarne"},
                new ReportModel() {Id = 11, Name = "भि.ओ गर्ने", Action = "VhiOhGarnaSambandhit"},
                new ReportModel() {Id = 12, Name = "धरौटी रकम फिर्ता गर्ने", Action = "DharautiRakamFirta"},
                new ReportModel() {Id = 13, Name = "अग्रीम पेश्की जमानत फुकुवा", Action = "AgrimPeshKhiJamanatFukuwa"},
                new ReportModel() {Id = 14, Name = "म्याद थप गर्ने", Action = "MyadThapGarne"},
                new ReportModel() {Id = 15, Name = "म्याद थप गरिएको", Action = "MyadThapGariyeko"},
                new ReportModel() {Id = 16, Name = "भुक्तानी विवरण", Action = "AntimBhuktani"},
            };
            return list;
        }

        public static AgeModel GetAgeYearMonth(DateTime start, DateTime end)
        {
            var result = new AgeModel();
            var diff = end - start;
            result.Year = diff.Days / 365;
            var remaingDays = diff.Days % 365;
            result.Month = remaingDays / 30;
            return result;
        }

        public class AgeModel
        {
            public int Year { get; set; }
            public int Month { get; set; }
        }
        public class ReportModel
        {
            public int Id { get; set; }
            public string Action { get; set; }
            public string Name { get; set; }
        }

        public static Organization_Header_Setup GetOrganization_HeaderData()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return ent.Organization_Header_Setup.FirstOrDefault();
            }
        }

        public static SelectList GetDepartmentListEnglish()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Department_Setup.Where(x => x.Status == true && x.DeletedDate == null).ToList(), "Department_ID", "Department_Name_English");
            }
        }
        public static SelectList GetDepartmentListNepali()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Department_Setup.Where(x => x.Status == true && x.DeletedDate == null).ToList(), "Department_ID", "Department_Name_Nepali");
            }
        }
        public static DateTime GetEnglishDateFromNepali(string NepaliDate)
        {
            DateTime engdate;
            DateTime temp;
            string date = string.Empty;
            DateTime TodayDateDefault = DateTime.Now;
            try
            {
                if (DateTime.TryParse(NepaliDate, out temp))
                {
                    date = NepaliDate;
                    using (PLANNINGEntities ent = new PLANNINGEntities())
                    {
                        string[] arry = date.Split(new char[] { '/', '-' });
                        string yr = arry[0];
                        string mm = arry[1];//This is date
                        string dd = arry[2];//This is month...
                        int LastDateOfNepaliMonth = ent.Database.SqlQuery<int>("IsNepaliDateExist " + yr + "," + mm + "").FirstOrDefault<int>();
                        int ParameterDD = Convert.ToInt32(dd);

                        if (LastDateOfNepaliMonth >= ParameterDD)
                        {
                            engdate = ent.Database.SqlQuery<DateTime>("sp_GetRomanDate " + yr + "," + mm + "," + dd + "").FirstOrDefault<DateTime>();
                        }
                        else
                        {
                            engdate = DateTime.Now;
                        }
                    }
                    return engdate;
                }
                else
                {
                    if (NepaliDate != "")
                    {
                        using (PLANNINGEntities ent = new PLANNINGEntities())
                        {
                            date = NepaliDate;
                            string[] arry = date.Split('/');
                            string yr = arry[0];
                            string mm = arry[1];
                            string dd = arry[2];
                            if (Convert.ToInt32(dd) <= 32)
                            {
                                engdate = ent.Database.SqlQuery<DateTime>("sp_GetRomanDate " + yr + "," + mm + "," + dd + "").FirstOrDefault<DateTime>();
                                return engdate;
                            }
                            else
                            {
                                return DateTime.Now;
                            }
                        }
                    }
                    else
                    {
                        return DateTime.Now;
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public static string getNepaliDate(string EnglishDate)
        {
            if (EnglishDate == "N/A")
            {
                EnglishDate = DateTime.Now.ToShortDateString();
            }
            if (EnglishDate == "1/1/0001")
            {
                EnglishDate = DateTime.Now.ToShortDateString();
            }
            if (EnglishDate == "")
            {
                EnglishDate = DateTime.Now.ToShortDateString();
            }
            if (EnglishDate == null)
            {
                EnglishDate = DateTime.Now.ToShortDateString();
            }
            string date = EnglishDate;
            int Pos = date.IndexOf(" ");
            if (Pos == -1)
            {
                Pos = 0;
            }
            string checkdate = EnglishDate.Substring(0, Pos);

            if (checkdate == "1/1/0001")
            {
                date = DateTime.Now.ToShortDateString();
            }
            if (date.Length > 10)
            {
                int position = date.IndexOf(" ");
                date = date.Substring(0, position);
            }
            string Nepalidate = "";
            var finalDate = Convert.ToDateTime(date).ToString("MM-dd-yyyy");
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                Nepalidate = ent.Database.SqlQuery<string>("sp_GetLocalDate '" + finalDate + "', 1").FirstOrDefault<string>();
            }
            string nepaliD = Nepalidate.Replace("-", "-");
            //string nepaliD = Nepalidate.Replace("-", "-");
            return nepaliD;
        }
        public static SelectList GetFiscalYear()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.FiscalYearRecords.OrderByDescending(x => x.isActive).ToList(), "FiscalYearRecordId", "Title");
            }
        }
        public static SelectList GetCurrentFiscalYear()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.FiscalYearRecords.Where(x => x.isActive == true).ToList(), "FiscalYearRecordId", "Title");
            }
        }

        public static string GetCurrentFiscalYearTitle()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var FiscalYear = ent.FiscalYearRecords.ToList().Where(x => x.isActive == true).SingleOrDefault();
                if (FiscalYear != null)
                    return FiscalYear.Title;
                else
                    return "N/A";
            }
        }

        public static string GetFiscalYearById(int FiscalYearId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var FiscalYear = ent.FiscalYearRecords.Where(x => x.FiscalYearRecordId == FiscalYearId).SingleOrDefault();
                if (FiscalYear != null)
                {
                    return FiscalYear.Title.ToString();
                }
                else
                    return "N/A";
            }
        }

        public static int GetCurrentFiscalYearId()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var obj = ent.FiscalYearRecords.Where(x => x.isActive == true).SingleOrDefault();
                if (obj != null)
                {
                    return obj.FiscalYearRecordId;
                }
                else
                    return 0;
            }
        }

        public static SelectList GetWorkAreaListNepali()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Work_Area_setup.Where(x => x.Status == true && x.DeletedDate == null).ToList(), "Work_Area_ID", "Work_Area_Name_Nepali");
            }
        }
        public static SelectList GetPlanningListNepali()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var list = ent.Planning_Entry.Join(ent.Planning_Setup, (x => x.Planning_Id), (y => y.Plannning_ID), ((x, y) => new
                {
                    Plannning_ID = x.Planning_Id,
                    Planning_Name_Nepali = y.Planning_Name_Nepali,
                    Planning_Entry_Id = x.Planning_Entry_Id
                })).ToList();

                return new SelectList(ent.Planning_Setup.Where(x => x.Status == true && x.DeletedDate == null).ToList(), "Plannning_ID", "Planning_Name_Nepali");
            }
        }

        //for  name of planningid 
        public static SelectList GetPlanningEntryNameListNepali()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var list = ent.Planning_Entry.Join(ent.Planning_Setup, (x => x.Planning_Id), (y => y.Plannning_ID), ((x, y) => new
                {
                    Plannning_ID = x.Planning_Id,
                    Planning_Name_Nepali = y.Planning_Name_Nepali,
                    Planning_Entry_Id = x.Planning_Entry_Id,
                    IsContractAwarded = x.IsContractAwarded
                })).ToList();

                return new SelectList(ent.Planning_Entry.Where(x => x.DeletedDate == null).Join(ent.Planning_Setup, (x => x.Planning_Id), (y => y.Plannning_ID), ((x, y) => new
                {
                    Plannning_ID = x.Planning_Id,
                    Planning_Name_Nepali = y.Planning_Name_Nepali,
                    Planning_Entry_Id = x.Planning_Entry_Id,
                    IsContractAwarded = x.IsContractAwarded
                })).Where(x => x.IsContractAwarded == true).ToList(), "Planning_Entry_Id", "Planning_Name_Nepali");
            }
        }


        public static string GetWorkAreaNameNepalibyWorkAreaID(int? id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var workareaname = ent.Work_Area_setup.Where(x => x.Work_Area_ID == id).Select(x => x.Work_Area_Name_Nepali).FirstOrDefault();
                return workareaname;

            }
        }
        public static string GetPlanningNameNepalibyID(int? id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                try
                {
                    var PlanningName = ent.Planning_Setup.Where(x => x.Plannning_ID == id).Select(x => x.Planning_Name_Nepali).FirstOrDefault();
                    return PlanningName;
                }
                catch (Exception)
                {
                    return null;
                    throw;
                }
            }
        }
        public static string GetPlanningEntryNameNepalibyID(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                try
                {
                    var PlanningName = ent.Planning_Entry.Where(x => x.Planning_Entry_Id == id).Select(x => x.Planning_Setup.Planning_Name_Nepali).FirstOrDefault();
                    return PlanningName;
                }
                catch (Exception)
                {
                    return null;
                    throw;
                }
            }
        }
        public static SelectList GetBhuktaniPrakar()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Payment_Type_Setup.Where(x => x.Status == true && x.DeletedDate == null).ToList(), "Payment_Type_Id", "Payment_Type_Name_Nepali");
            }
        }
        public static string GetBhuktaniPrakarbyID(int? id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                try
                {
                    var BhuktaniprakarName = ent.Payment_Type_Setup.Where(x => x.Payment_Type_Id == id).Select(x => x.Payment_Type_Name_Nepali).FirstOrDefault();
                    return BhuktaniprakarName;
                }
                catch (Exception)
                {
                    return null;
                    throw;
                }
            }
        }
        public static string GetWorkAreabyWorkID(int? id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                try
                {
                    var WorkAreaName = ent.Work_Area_setup.Where(x => x.Work_Area_ID == id).Select(x => x.Work_Area_Name_Nepali).FirstOrDefault();
                    return WorkAreaName;
                }
                catch (Exception)
                {
                    return null;
                    throw;
                }
            }
        }
        public static SelectList GetProjectListNepali()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Project_Setup.Where(x => x.Status == true && x.DeletedDate == null).ToList(), "Project_ID", "Project_Name_Nepali");
            }
        }



        public static SelectList GetKaryakramListNepali()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Karyakram_Setup.Where(x => x.Status == true && x.DeletedDate == null).ToList(), "Karyakram_Id", "Karyakram_Name_Nepali");
            }
        }
        public static string GetKaryakramNameNepalibyID(int? id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var KaryakramName = ent.Karyakram_Setup.Where(x => x.Karyakram_Id == id).Select(x => x.Karyakram_Name_Nepali).FirstOrDefault();
                return KaryakramName;

            }
        }
        public static string GetProjectNameNepalibyID(int? id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var Project = ent.Project_Setup.Where(x => x.Project_ID == id).Select(x => x.Project_Name_Nepali).FirstOrDefault();
                return Project;

            }
        }

        public static SelectList GetStateListEnglish()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.States.ToList(), "StateId", "StateName");
            }
        }
        public static SelectList GetStateListNepali()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.States.ToList(), "StateId", "StateNameNep");
            }
        }
        public static SelectList GetMunicipalityTypeListEnglish()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.MunicipalityType_Setup.Where(x => x.Status == true && x.DeletedDate == null).ToList(), "MunicipalityType_ID", "MunicipalityType_Name_English");
            }
        }
        public static SelectList GetMunicipalityTypeListNepali()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.MunicipalityType_Setup.Where(x => x.Status == true && x.DeletedDate == null).ToList(), "MunicipalityType_ID", "MunicipalityType_Name_Nepali");
            }
        }

        public static SelectList GetDistrictTypeListNepali()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Districts.ToList(), "DistrictId", "DistrictNameNep");
            }
        }
        public static SelectList GetDistrictTypeListNepali(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                if (id > 0)
                {
                    return new SelectList(ent.Districts.ToList(), "DistrictId", "DistrictName");

                }
                return new SelectList(ent.Districts.ToList(), "DistrictId", "DistrictName");
            }
        }
        public static SelectList GetDistrictTypeListEnglish()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.District_Setup.Where(x => x.Status == true && x.DeletedDate == null).ToList(), "District_ID", "District_Name_English");
            }
        }
        public static SelectList GetMunicipalityListEnglish()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Palikas.ToList(), "PalikaId", "PalikaName");
            }
        }
        //dipen
        public static int GetWardCountByNagarId(int id)
        {
            try
            {
                using (PLANNINGEntities ent = new PLANNINGEntities())
                {
                    return ent.Ward_Setup.Where(x => x.Status == true && x.DeletedDate == null && x.Municipality_Id == id).ToList().Count();
                }
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        public static SelectList GetMunicipalityListNepali()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Palikas.ToList(), "PalikaId", "PalikaNameNep");
            }
        }
        public static SelectList GetMunicipalityListNepali(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                if (id > 0)
                {
                    return new SelectList(ent.Municipality_Setup.Where(x => x.Status == true && x.DeletedDate == null && x.District_ID == id).ToList(), "Municipality_ID", "Municipality_Name_Nepali");

                }
                return new SelectList(ent.Municipality_Setup.Where(x => x.Status == true && x.DeletedDate == null).ToList(), "Municipality_ID", "Municipality_Name_Nepali");
            }
        }
        public static SelectList GetWardListNepali()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Ward_Setup.Where(x => x.Status == true && x.DeletedDate == null).ToList(), "Ward_Id", "Ward_Name_Nepali");
            }
        }
        public static SelectList GetWardListNepali(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                if (id > 0)
                {
                    return new SelectList(ent.Ward_Setup.Where(x => x.Status == true && x.DeletedDate == null && x.Municipality_Id == id).ToList(), "Ward_Id", "Ward_Name_Nepali");

                }
                return new SelectList(ent.Ward_Setup.Where(x => x.Status == true && x.DeletedDate == null).ToList(), "Ward_Id", "Ward_Name_Nepali");
            }
        }

        public static SelectList GetSourceList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Source_Setup.Where(x => x.Status == true && x.DeletedDate == null).ToList(), "Source_Id", "Source_Name_Nepali");
            }
        }

        public static SelectList GetSourceSubTypeList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {

                return new SelectList(ent.Source_Sub_Type.Where(x => x.Status == true && x.DeletedDate == null).ToList(), "Source_Sub_Type_Id", "Source_Sub_Type_Name_Nepali");
            }
        }
        public static SelectList GetSourceSubTypeList(int? id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                if (id != null)
                {
                    return new SelectList(ent.Source_Sub_Type.Where(x => x.Status == true && x.DeletedDate == null && x.Source_Id == id).ToList(), "Source_Sub_Type_Id", "Source_Sub_Type_Name_Nepali");

                }
                return new SelectList(ent.Source_Sub_Type.Where(x => x.Status == true && x.DeletedDate == null).ToList(), "Source_Sub_Type_Id", "Source_Sub_Type_Name_Nepali");
            }
        }
        public static SelectList GetSourceTypeList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {

                return new SelectList(ent.Source_Type_Setup.Where(x => x.Status == true && x.DeletedDate == null).ToList(), "Source_Type_Id", "Source_Type_Name_Nepali");
            }
        }

        public static SelectList GetSourceTypeList(int? id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                if (id != null)
                {
                    return new SelectList(ent.Source_Type_Setup.Where(x => x.Status == true && x.DeletedDate == null && x.Source_Sub_Type_Id == id).ToList(), "Source_Type_Id", "Source_Type_Name_Nepali");

                }
                return new SelectList(ent.Source_Type_Setup.Where(x => x.Status == true && x.DeletedDate == null).ToList(), "Source_Type_Id", "Source_Type_Name_Nepali");
            }
        }


        public static SelectList GetBudgetList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Budget_Setup.Where(x => x.Status == true && x.DeletedDate == null).ToList(), "Budget_Id", "Budget_Name_Nepali");
            }
        }
        public static SelectList GetSubBudgetList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Sub_Budget_Setup.Where(x => x.Status == true && x.DeletedDate == null).ToList(), "Budget_Sub_Id", "Budget_Sub_Id_Name_Nepali");
            }
        }
        public static SelectList GetProjectList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Project_Setup.Where(x => x.Status == true && x.DeletedDate == null).ToList(), "Project_ID", "Project_Name_Nepali");
            }
        }

        public static SelectList GetPlanningEntry()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Planning_Entry.Where(x => x.Status == true && x.DeletedDate == null).ToList(), "Planning_Entry_Id", "Planning_Entry_Id");
            }
        }



        public static SelectList GetPaymentType()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Payment_Type_Setup.Where(x => x.Status == true && x.DeletedDate == null).ToList(), "Payment_Type_Id", "Payment_Type_Name_Nepali");
            }
        }

        public static SelectList GetOrganizationDetail()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Organization_Detail_SetUp.Where(x => x.Status == true && x.DeletedDate == null).ToList(), "Organization_Detail_Id", "Organization_Name_Nepali");
            }
        }
        public static SelectList GetConsultantDetail()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Consultants.ToList(), "Id", "NameNep");
            }
        }
        //public static SelectList GetContractType()
        //{
        //    using (PLANNINGEntities ent = new PLANNINGEntities())
        //    {
        //        return new SelectList("", "");
        //    }
        //}

        public static IEnumerable<SelectListItem> GetContractType()
        {
            return new SelectList(new[]
            {
                new {Id="1",Value="EOI"},
                new {Id="2",Value="RFP"},
                new {Id="3",Value="RFQ"},
            }, "Id", "Value");
        }
        //planingEntrryType

        public static IEnumerable<SelectListItem> GetPlanningtype()
        {
            return new SelectList(new[]
            {
                new {Id="N",Value="नगरस्तररिय"},
                new {Id="O",Value="वार्ड स्तरीय"},

            }, "Id", "Value");
        }
        public static IEnumerable<SelectListItem> GetStatus()
        {
            return new SelectList(new[]
            {
                new {Id="True",Value="प्रमाणित भएको"},
                new {Id="False",Value="प्रमाणित नभएको"},

            }, "Id", "Value");
        }
        public static IEnumerable<SelectListItem> GetKaryenayanStatus()
        {
            return new SelectList(new[]
            {
                new {Id="True",Value="कार्यान्वयन भएको"},
                new {Id="False",Value="कार्यान्वयन नभएको"},

            }, "Id", "Value");
        }
        //end
        public static IEnumerable<SelectListItem> GetGenderList()
        {
            return new SelectList(new[]
            {
                new {Id="1",Value="महिला"},
                new {Id="2",Value="पुरुष"},
            }, "Id", "Value");
        }

        public static string getgenderbyid(int id)
        {
            if (id == 1)
            {
                return "महिला";
            }
            if (id == 2)
            {
                return "पुरुष";
            }
            return "";
        }

        public static SelectList GetExecuterListNepali()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Executer_Setup.Where(x => x.Status == true && x.DeletedDate == null).ToList(), "Executer_ID", "Executer_Name_Nepali");
            }
        }

        public static SelectList GetUnitIkaiListNepali()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Unit_Ikai_Setup.Where(x => x.Status == true && x.DeletedDate == null).ToList(), "Unit_Ikai_Id", "Unit_Ikai_Name_Nepali");
            }
        }

        public static SelectList GetOrganigationTypeId()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Organiation_Type_Setup.Where(x => x.Status == true && x.DeletedDate == null).ToList(), "Organiation_Type_Id", "Organiation_Type_Name_Nepali");
            }
        }

        public static SelectList GetBeneficiariesGroupNepali()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Beneficiaries_Group_Setup.Where(x => x.Status == true && x.DeletedDate == null).ToList(), "Beneficiaries_Group_ID", "Beneficiaries_Group_Name_Nepali");
            }
        }
        public static string GetBeneficiariesGroupNepaliByID(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var FiscalYear = ent.Beneficiaries_Group_Setup.Where(x => x.Beneficiaries_Group_ID == id).SingleOrDefault();
                if (FiscalYear != null)
                {
                    return FiscalYear.Beneficiaries_Group_Name_Nepali.ToString();
                }
                else
                    return "N/A";
            }
        }

        //public static SelectList GetBeneficiariesGroupNepali(int id)
        //{
        //    using (PLANNINGEntities ent = new PLANNINGEntities())
        //    {
        //        if(id!=0)
        //        {
        //            return new SelectList(ent.Beneficiaries_Group_Setup.Where(x => x.Status == true && x.DeletedDate == null &&x.Beneficiaries_Group_ID==id).ToList(), "Beneficiaries_Group_ID", "Beneficiaries_Group_Name_Nepali");
        //        }
        //        else {
        //        return new SelectList(ent.Beneficiaries_Group_Setup.Where(x => x.Status == true && x.DeletedDate == null).ToList(), "Beneficiaries_Group_ID", "Beneficiaries_Group_Name_Nepali");
        //        }
        //    }
        //}

        public static SelectList GetNirwachanChetraList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Nirwachan_Chetra_Setup.Where(x => x.Status == true && x.DeletedDate == null).ToList(), "Nirwachan_Chetra_Id", "Nirwachan_Chetra_Name_Nepali");
            }
        }
        public static SelectList GetLoanGrantTypeNepali()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Loan_Grant.Where(x => x.Status == true && x.DeletedDate == null).ToList(), "Loan_Grant_Id", "Name_Nepali");
            }
        }
        public static SelectList GetDemandNoDemandNepali()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Demand_NoDemand.Where(x => x.Status == true && x.DeletedDate == null).ToList(), "Demand_NoDemand_Id", "Name_Nepali");
            }
        }

        public static string GetLoanGrantNameById(int LoanGrantId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var LoanGrant = ent.Loan_Grant.ToList().Where(x => x.Loan_Grant_Id == LoanGrantId).SingleOrDefault();
                if (LoanGrant != null)
                    return LoanGrant.Name_Nepali;
                else
                    return "N/A";
            }
        }
        public static string GetDemandOrNoDemand(int DemandNoDemandId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var DemandNoDemand = ent.Demand_NoDemand.ToList().Where(x => x.Demand_NoDemand_Id == DemandNoDemandId).SingleOrDefault();
                if (DemandNoDemand != null)
                    return DemandNoDemand.Name_Nepali;
                else
                    return "N/A";
            }
        }
        public static string GetSourceTypeById(int SourceTypeId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var SourceType = ent.Source_Type_Setup.ToList().Where(x => x.Source_Type_Id == SourceTypeId).SingleOrDefault();
                if (SourceType != null)
                    return SourceType.Source_Type_Name_Nepali;
                else
                    return "N/A";
            }
        }

        public static string GetSourceNameById(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var SourceName = ent.Source_Setup.ToList().Where(x => x.Source_Id == id).SingleOrDefault();
                if (SourceName != null)
                    return SourceName.Source_Name_Nepali;
                else
                    return "N/A";
            }
        }
        public static string GetAddiitionalSourceNameById(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var addSourceName = ent.Additional_Source.ToList().Where(x => x.Additional_source_Id == id).FirstOrDefault();
                if (addSourceName != null)
                    return addSourceName.AdditionalSourceName;
                else
                    return "N/A";
            }
        }

        public static string GetSourceSubTypeNameById(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var SourceSubTypeName = ent.Source_Sub_Type.ToList().Where(x => x.Source_Sub_Type_Id == id).SingleOrDefault();
                if (SourceSubTypeName != null)
                    return SourceSubTypeName.Source_Sub_Type_Name_Nepali;
                else
                    return "N/A";
            }
        }

        public static string GetStateNameById(int StateId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var StateName = ent.State_Setup.ToList().Where(x => x.State_ID == StateId).FirstOrDefault();
                if (StateName != null)
                    return StateName.State_Name_Nepali;
                else
                    return "N/A";
            }
        }
        public static string GetDistrictNameById(int DistrictId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var DistrictName = ent.District_Setup.ToList().Where(x => x.District_ID == DistrictId).FirstOrDefault();
                if (DistrictName != null)
                    return DistrictName.District_Name_Nepali;
                else
                    return "N/A";
            }
        }
        public static string GetMunicipalityNameById(int MunicipalityId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var MunicipalityName = ent.Municipality_Setup.ToList().Where(x => x.Municipality_ID == MunicipalityId).FirstOrDefault();
                if (MunicipalityName != null)
                    return MunicipalityName.Municipality_Name_Nepali;
                else
                    return "N/A";
            }
        }
        public static string GetWardNameById(int wardID)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var Wardname = ent.Ward_Setup.ToList().Where(x => x.Ward_Id == wardID).SingleOrDefault();
                if (Wardname != null)
                    return Wardname.Ward_Name_Nepali;
                else
                    return "N/A";
            }
        }
        //added
        public static string GetBudgetNameById(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var budgect = ent.Budget_Setup.ToList().Where(x => x.Budget_Id == id).FirstOrDefault();
                if (budgect != null)
                    return budgect.Budget_Name_Nepali;
                else
                    return "N/A";
            }
        }
        public static string GetchalupunjiById(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                if (id == 1)
                {
                    return "चालु ";
                }
                if (id == 2)
                {
                    return "पुंजी";
                }
                else
                    return "N/A";
            }
        }
        public static string GetsubBudgetname(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var name = ent.Sub_Budget_Setup.ToList().Where(x => x.Budget_Sub_Id == id).FirstOrDefault();
                if (name != null)
                    return name.Budget_Sub_Id_Name_Nepali;
                else
                    return "N/A";
            }
        }
        public static string GetsourceNameBySourceID(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var name = ent.Source_Setup.ToList().Where(x => x.Source_Id == id).FirstOrDefault();
                if (name != null)
                    return name.Source_Name_Nepali;
                else
                    return "N/A";
            }
        }
        public static string GetsubsourceNameBysubSourceID(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var name = ent.Source_Sub_Type.ToList().Where(x => x.Source_Sub_Type_Id == id).FirstOrDefault();
                if (name != null)
                    return name.Source_Sub_Type_Name_Nepali;
                else
                    return "N/A";
            }
        }
        public static string GetsourcetypeBytypeID(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var name = ent.Source_Type_Setup.ToList().Where(x => x.Source_Type_Id == id).FirstOrDefault();
                if (name != null)
                    return name.Source_Type_Name_Nepali;
                else
                    return "N/A";
            }
        }

        public static IEnumerable<SelectListItem> GetBudgetCategoryList()
        {
            return new SelectList(new[]
            {
                new {Id="1",Value="चालु्"},
                new {Id="2",Value="पुँजि"},
            }, "Id", "Value");
        }

        public static string GetBausiUpaSirskikNoById(int SubBudjetIdId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var SubBudgetType = ent.Sub_Budget_Setup.ToList().Where(x => x.Budget_Sub_Id == SubBudjetIdId).SingleOrDefault();
                if (SubBudgetType != null)
                    return SubBudgetType.Budget_Sub_Code;
                else
                    return "N/A";
            }
        }
        public static string GetKarkatiNameById(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var Karkati = ent.Karkatis.ToList().Where(x => x.Karkati_tax_Id == id).FirstOrDefault();
                if (Karkati != null)
                    return Karkati.tax_name;
                else
                    return "N/A";
            }
        }
        public static SelectList GetKarkatiList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Karkatis.Where(x => x.status == true).ToList(), "Karkati_tax_Id", "tax_name");
            }
        }
        public static string GetShrathaDetailNameById(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var ShrathaDetail = ent.Shratha_Setup.ToList().Where(x => x.Shartha_Id == id).FirstOrDefault();
                if (ShrathaDetail != null)
                    return ShrathaDetail.ShrathaDetails;
                else
                    return "N/A";
            }
        }
        public static string GetorganizationtypebyId(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var organization = ent.Organization_Detail_SetUp.ToList().Where(x => x.Organization_Detail_Id == id).FirstOrDefault();
                if (organization != null)
                {
                    var organizationtyep = ent.Organiation_Type_Setup.Where(x => x.Organiation_Type_Id == organization.Organization_Type_Id).FirstOrDefault();
                    if (organizationtyep != null)
                    {
                        return organizationtyep.Organiation_Type_Name_Nepali;
                    }
                    else
                    {
                        return "N/A";
                    }

                }
                else
                    return "N/A";
            }
        }

        public static string GetorganizationNamebyId(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var organization = ent.Organization_Detail_SetUp.Where(x => x.Organization_Detail_Id == id).FirstOrDefault();
                if (organization != null)
                {
                    return organization.Organization_Name_Nepali;
                }
                else
                    return "N/A";
            }
        }
        public static int InsertLoanGrant(string searchLoanGrant)
        {
            using (PLANNINGEntities db = new PLANNINGEntities())
            {
                Loan_Grant a = new Loan_Grant();
                a.Name_Nepali = searchLoanGrant;
                a.Status = true;
                db.Loan_Grant.Add(a);
                int result = db.SaveChanges();
                return a.Loan_Grant_Id;
            }
        }

        public static IEnumerable<SelectListItem> GetMemberDesignition()
        {
            return new SelectList(new[]
            {
                new {Id="1",Value="अध्यक्ष"},
                new {Id="2",Value="उपाध्यक्ष"},
                new {Id="3",Value="सचिव"},
                new {Id="4",Value="कोषाध्यक्ष"},
                new {Id="5",Value="महासचिव"},
                new {Id="6",Value="सदस्य"},
            }, "Id", "Value");
        }
        public static string getmemberbyid(int id)
        {

            if (id == 1)
            {
                return "अध्यक्ष";
            }
            if (id == 2)
            {
                return "उपाध्यक्ष";
            }
            if (id == 3)
            {
                return "सचिव";
            }
            if (id == 4)
            {
                return "कोषाध्यक्ष";
            }
            if (id == 5)
            {
                return "महासचिव";
            }
            if (id == 6)
            {
                return "सदस्य";
            }


            return "";
        }

        public static IEnumerable<SelectListItem> GetDropDownList<T>(string text, string value, IEnumerable<T> lst, string selected) where T : class
        {
            List<SelectListItem> list = new List<SelectListItem>();
            list.Add(new SelectListItem { Text = "-- छान्नुहोस --", Value = string.Empty });
            IEnumerable<T> result = lst;
            var lisData = (from items in result
                           select items).AsEnumerable().Select(m => new SelectListItem
                           {
                               Text = (string)m.GetType().GetProperty(text).GetValue(m),
                               Value = Convert.ToString(m.GetType().GetProperty(value).GetValue(m)),
                               Selected = (selected != "") ? (Convert.ToString(
                                 m.GetType().GetProperty(value).GetValue(m)) ==
                                 selected ? true : false) : false,
                           }).ToList();
            list.AddRange(lisData);
            return list;
        }

        //public static string getFirstKista(int planningEntryId)
        //{
        //    using (PLANNINGEntities ent = new PLANNINGEntities())
        //    {
        //        var FirstKista = ent.Project_Contract_Financial.ToList().Where(x => x.Planning_Entry_Id == planningEntryId && x.Kista_Kram == "पहिलो").SingleOrDefault();
        //        if (FirstKista != null)
        //            return FirstKista.Kista_Rakam.ToString();
        //        else
        //            return "N/A";
        //    }
        //}

        //public static string getSecondKista(int planningEntryId)
        //{
        //    using (PLANNINGEntities ent = new PLANNINGEntities())
        //    {
        //        var FirstKista = ent.Project_Contract_Financial.ToList().Where(x => x.Planning_Entry_Id == planningEntryId && x.Kista_Kram == "दोश्राे").SingleOrDefault();
        //        if (FirstKista != null)
        //            return FirstKista.Kista_Rakam.ToString();
        //        else
        //            return "N/A";
        //    }
        //}
        //public static string getThirdKista(int planningEntryId)
        //{
        //    using (PLANNINGEntities ent = new PLANNINGEntities())
        //    {
        //        var FirstKista = ent.Project_Contract_Financial.ToList().Where(x => x.Planning_Entry_Id == planningEntryId && x.Kista_Kram == "तेश्रो").SingleOrDefault();
        //        if (FirstKista != null)
        //            return FirstKista.Kista_Rakam.ToString();
        //        else
        //            return "N/A";
        //    }
        //}

        public static decimal getFirstKista(int planningEntryId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var FirstKista = ent.Project_Contract_Financial.ToList().Where(x => x.Planning_Entry_Id == planningEntryId && x.Kista_Kram == "पहिलो").SingleOrDefault();
                if (FirstKista != null)
                    return FirstKista.Kista_Rakam ?? 0;
                else
                    return 0;
            }
        }
        public static decimal getSecondKista(int planningEntryId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var FirstKista = ent.Project_Contract_Financial.ToList().Where(x => x.Planning_Entry_Id == planningEntryId && x.Kista_Kram == "दोश्राे").SingleOrDefault();
                if (FirstKista != null)
                    return FirstKista.Kista_Rakam ?? 0;
                else
                    return 0;
            }
        }
        public static decimal getThirdKista(int planningEntryId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var FirstKista = ent.Project_Contract_Financial.ToList().Where(x => x.Planning_Entry_Id == planningEntryId && x.Kista_Kram == "तेश्रो").SingleOrDefault();
                if (FirstKista != null)
                    return FirstKista.Kista_Rakam ?? 0;
                else
                    return 0;
            }
        }

        public static int[] getCurrentnagarpalika()
        {
            try
            {
                PLANNINGEntities ent = new PLANNINGEntities();
                var nagarpalikalist = ent.Municipality_Setup.Where(x => x.isActive == true).FirstOrDefault();
                var distric = nagarpalikalist == null ? null : nagarpalikalist.District_ID;
                var nagarpalik = nagarpalikalist == null ? 0 : nagarpalikalist.Municipality_ID;
                var state = nagarpalikalist == null ? 0 : nagarpalikalist.State_ID;
                int[] Narpalikadetail = new int[5];
                Narpalikadetail[0] = nagarpalik;
                Narpalikadetail[1] = distric ?? 0;
                Narpalikadetail[2] = state ?? 0;
                return Narpalikadetail;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static string totalSourceAmountbyPlaningEntryid(int id)
        {
            PLANNINGEntities ent = new PLANNINGEntities();
            var planingentry = ent.Planning_Entry.Where(x => x.Planning_Entry_Id == id).FirstOrDefault();
            var khrachaid = planingentry == null ? 0 : planingentry.KhrachaEntry_Id;
            var khrachaSourcelist = ent.Kharcha_Entry_Source_Detail.Where(x => x.Kharcha_Entry_Id == khrachaid).ToList();
            string totalkhracha = "00";
            decimal dectotalkhracha = 00;
            foreach (var item in khrachaSourcelist)
            {
                dectotalkhracha = dectotalkhracha + Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(item.Amount));
            }
            totalkhracha = dectotalkhracha.ToString();
            return totalkhracha;
        }
        public static string totalSourceAmountbyKhrachaEntryId(int id)
        {
            PLANNINGEntities ent = new PLANNINGEntities();
            //   var planingentry = ent.Planning_Entry.Where(x => x.Planning_Entry_Id == id).FirstOrDefault();
            //   var khrachaid = planingentry == null ? 0 : planingentry.KhrachaEntry_Id;
            var khrachaSourcelist = ent.Kharcha_Entry_Source_Detail.Where(x => x.Kharcha_Entry_Id == id).ToList();
            string totalkhracha = "00";
            decimal dectotalkhracha = 00;
            foreach (var item in khrachaSourcelist)
            {
                dectotalkhracha = dectotalkhracha + Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(item.Amount));
            }
            totalkhracha = dectotalkhracha.ToString();
            return totalkhracha;
        }

        public static string totaltaxAmountbyPlaningEntryid(int id)
        {
            PLANNINGEntities ent = new PLANNINGEntities();
            var KarkatiList = ent.PlaningEntry_karkat.Where(x => x.PlaningEntry_Id == id).ToList();
            string totalAmount = "00";
            decimal dectotalAmount = 00;
            foreach (var item in KarkatiList)
            {
                dectotalAmount = dectotalAmount + Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(item.tax_Amount));
            }
            totalAmount = dectotalAmount.ToString();
            return totalAmount;
        }
        //for shratha
        public static SelectList GetShrathaList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Shratha_Setup.Where(x => x.Status == true && x.DeletedDate == null).ToList(), "Shartha_Id", "ShrathaName");
            }
        }
        public static SelectList GetAdditionalSourceList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Additional_Source.Where(x => x.Status == true && x.DeletedDate == null).ToList(), "Additional_source_Id ", "AdditionalSourceName");
            }
        }
        //<<<<<<< HEAD

        //for geting nagarpalika name
        public static string[] getNagarpalikaName()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                string[] nagrapalika = new string[5];
                var nagarpalikainfo = ent.Organization_Header_Setup.FirstOrDefault();
                if (nagarpalikainfo != null)
                {
                    nagrapalika[0] = nagarpalikainfo.Organization_Name;
                    nagrapalika[1] = nagarpalikainfo.Organization_Type;
                    nagrapalika[2] = nagarpalikainfo.District_Name;
                    nagrapalika[3] = nagarpalikainfo.State_Country;
                }
                return nagrapalika;
            }

        }

        public static string GetToTalKhrachaWithAdditionalSource(int id)
        {
            PLANNINGEntities ent = new PLANNINGEntities();
            var totalkhracha = totalSourceAmountbyPlaningEntryid(id);
            try
            {
                decimal dec_totalkhracha = Convert.ToDecimal(totalkhracha);
                decimal totalKhrachaWithAdditionaSource = 00;
                var additionalsourcelist = ent.Project_Additional_source.Where(x => x.PlaningEntry_id == id).ToList();
                if (additionalsourcelist.Count > 0)
                {
                    decimal additionalsourceTotal = 00;
                    foreach (var item in additionalsourcelist)
                    {
                        var amount = item.Amount;
                        additionalsourceTotal = additionalsourceTotal + Convert.ToDecimal(amount);
                    }
                    totalKhrachaWithAdditionaSource = dec_totalkhracha + additionalsourceTotal;
                    return totalKhrachaWithAdditionaSource.ToString();
                }
                else
                {
                    return dec_totalkhracha.ToString();
                }
            }
            catch (Exception)
            {
                return null;
                throw;
            }
        }

        //=======
        public static string GetAdditionalSourceNameById(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                string name = ent.Additional_Source.Where(x => x.Status == true && x.DeletedDate == null && x.Additional_source_Id == id).Select(x => x.AdditionalSourceName).FirstOrDefault();
                return name;
            }
        }
        public static string getUpabhoktaSamitiName(int id)
        {
            PLANNINGEntities ent = new PLANNINGEntities();
            string name = ent.Organization_Detail_SetUp.Where(x => x.Organization_Detail_Id == id).Select(x => x.Organization_Name_Nepali).FirstOrDefault();
            return name;
        }
        public static string GetAmountFromProjectAddition(int plannId, int sourceId)
        {
            PLANNINGEntities ent = new PLANNINGEntities();
            var amount = ent.Project_Additional_source.Where(x => x.PlaningEntry_id == plannId && x.additional_SourceId == sourceId).Select(x => x.Amount).FirstOrDefault();
            if (amount != null)
            {
                return amount.ToString();
            }
            else
            {
                return null;
            }

        }
        public static string GetAmountFromBhuktani(int PlannentryId, int BhuktaniPrakarId)
        {
            PLANNINGEntities ent = new PLANNINGEntities();
            var amount = ent.Bhuktanis.Where(x => x.PlanningEntry_Id == PlannentryId && x.BhuktaniPrakar_Id == BhuktaniPrakarId).Select(x => x.ActualBhuktaniAmount).FirstOrDefault();
            if (amount != null)
            {
                return amount.ToString();
            }
            else
            {
                return null;
            }
            //>>>>>>> origin/meher

        }
        public static SelectList GetBankList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Bank_Setup.OrderBy(X=> X.BankLavel).ThenByDescending(x=> x.BankName).Where(x => x.Status == true).ToList(), "BankId", "BankName");
            }
        }

        public static string GetTotalKarkatiAmount(int PlaningEntryId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var karkatilist = ent.PlaningEntry_karkat.Where(x => x.PlaningEntry_Id == PlaningEntryId && x.status == true).ToList();
                decimal total = 00;
                string stotal;
                try
                {
                    foreach (var item in karkatilist)
                    {
                        decimal taxamount;
                        decimal.TryParse(item.tax_Amount, out taxamount);
                        total += taxamount;
                    }
                    stotal = total.ToString();

                    return stotal;
                }
                catch (Exception)
                {
                    return "error";
                    throw;
                }
            }
        }

        public static string GetAdditionalSourceAmount(int PlaningEntryId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var AdditionalSourcea = ent.Project_Additional_source.Where(x => x.PlaningEntry_id == PlaningEntryId).ToList();
                decimal total = 00;
                string stotal;
                try
                {
                    foreach (var item in AdditionalSourcea)
                    {
                        decimal amount;
                        decimal.TryParse(item.Amount, out amount);
                        total += amount;
                    }
                    stotal = total.ToString();

                    return stotal;
                }
                catch (Exception)
                {
                    return "error";
                    throw;
                }
            }
        }

        public static SelectList GetBudgetEntryList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var list = (from x in ent.Budget_Entry
                            where x.Status == true && x.DeletedDate == null
                            select new FundTransferViewModel
                            {
                                Budget_Entry_Id = x.Budget_Entry_Id,
                                BudgetId = x.Budget_Id,
                                SubBudgetId = x.Sub_Budget_Id,
                                BudgetCategoryId = x.Chalu_Punji

                            }).ToList();
                foreach (var item in list)
                {
                    var budgetname = CommonUtility.GetBudgetNameById(item.BudgetId ?? 0);
                    var subBudgetName = GetsubBudgetname(item.SubBudgetId ?? 0);
                    var budgetCategory = " ";
                    if (item.BudgetCategoryId == 1)
                    {
                        budgetCategory = "चालु्";
                    }
                    else if (item.BudgetCategoryId == 2)
                    {
                        budgetCategory = "पुँजि";
                    }
                    item.BudgetInfo = budgetname + " / " + subBudgetName + " / " + budgetCategory;

                }
                return new SelectList(list, "Budget_Entry_Id", "BudgetInfo");
            }
        }
        public static string[] GetBudgetEntryDetailById(int budgetEntryId)
        {
            string[] Detail = new string[3];
            string budgetname;
            string subBudgetName;
            string budgetCategory;
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var list = (from x in ent.Budget_Entry
                            where x.Status == true && x.DeletedDate == null && x.Budget_Entry_Id == budgetEntryId
                            select new FundTransferViewModel
                            {
                                Budget_Entry_Id = x.Budget_Entry_Id,
                                BudgetId = x.Budget_Id,
                                SubBudgetId = x.Sub_Budget_Id,
                                BudgetCategoryId = x.Chalu_Punji

                            }).ToList();
                foreach (var item in list)
                {
                    budgetname = CommonUtility.GetBudgetNameById(item.BudgetId ?? 0);
                    subBudgetName = GetsubBudgetname(item.SubBudgetId ?? 0);
                    budgetCategory = " ";
                    if (item.BudgetCategoryId == 1)
                    {
                        budgetCategory = "चालु्";
                    }
                    else if (item.BudgetCategoryId == 2)
                    {
                        budgetCategory = "पुँजि";
                    }
                    Detail[0] = budgetname;
                    Detail[1] = subBudgetName;
                    Detail[2] = budgetCategory;

                }

            }
            return Detail;
        }
        public static SelectList GetBudgetEntrySourceList(int BudgetEntryId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var list = (from x in ent.Budget_Entry_Source_Detail
                            where x.Status == true && x.DeletedDate == null && x.Budget_Entry_Id == BudgetEntryId
                            select new FundTransferViewModel
                            {
                                Budget_Entry_Source_Id = x.Budget_Entry_Source_Detail_Id,
                                SourceId = x.Source_Id ?? 0,
                                SourceTypeId = x.Source_Type_Id ?? 0,
                                SourceSubTypeId = x.Source_Sub_Type_Id ?? 0
                            }).ToList();
                foreach (var item in list)
                {
                    var sourceName = CommonUtility.GetSourceNameById(item.SourceId);
                    var sourceTypeName = CommonUtility.GetSourceTypeById(item.SourceTypeId);
                    var sourceSubTypeName = CommonUtility.GetSourceSubTypeNameById(item.SourceSubTypeId);
                    item.SourceName = sourceName + " / " + sourceTypeName + " / " + sourceSubTypeName;

                }
                return new SelectList(list, "Budget_Entry_Source_Id", "SourceName");
            }
        }
        public static string[] GetBudgetEntrySourceDetailById(int id)
        {
            string[] Detail = new string[3];
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var list = (from x in ent.Budget_Entry_Source_Detail
                            where x.Status == true && x.DeletedDate == null && x.Budget_Entry_Source_Detail_Id == id
                            select new FundTransferViewModel
                            {
                                Budget_Entry_Source_Id = x.Budget_Entry_Source_Detail_Id,
                                SourceId = x.Source_Id ?? 0,
                                SourceTypeId = x.Source_Type_Id ?? 0,
                                SourceSubTypeId = x.Source_Sub_Type_Id ?? 0
                            }).ToList();
                foreach (var item in list)
                {
                    var sourceName = CommonUtility.GetSourceNameById(item.SourceId);
                    var sourceTypeName = CommonUtility.GetSourceTypeById(item.SourceTypeId);
                    var sourceSubTypeName = CommonUtility.GetSourceSubTypeNameById(item.SourceSubTypeId);
                    Detail[0] = sourceName;
                    Detail[1] = sourceTypeName;
                    Detail[2] = sourceSubTypeName;
                }
                return Detail;
            }
        }

        public static SelectList GetKharchaEntryList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var list = (from x in ent.Kharcha_Entry
                            where x.Status == true && x.DeletedDate == null
                            select new FundTransferViewModel
                            {
                                Kharcha_Entry_Id = x.Kharcha_Entry_Id,
                                BudgetId = x.BudgetId,
                                SubBudgetId = x.SubBudgetId,
                                BudgetCategoryId = x.Chalu_Punji,
                                KharchaNameNepali = x.Kharcha_Name_Nepali,
                                Planning_Ward = x.ward ?? 0,
                                PlanningEntryType = x.PlanningEntryType,
                                Planning_Id = x.Planning_Id ?? 0,
                                KaryakramId = x.KaryekamId ?? 0,
                                WorkAreaId = x.WorkAreaId ?? 0
                            }).ToList();
                foreach (var item in list)
                {
                    var budgetname = CommonUtility.GetBudgetNameById(item.BudgetId ?? 0);
                    var subBudgetName = GetsubBudgetname(item.SubBudgetId ?? 0);
                    var budgetCategory = " ";
                    if (item.BudgetCategoryId == 1)
                    {
                        budgetCategory = "चालु्";
                    }
                    else if (item.BudgetCategoryId == 2)
                    {
                        budgetCategory = "पुँजि";
                    }
                    item.BudgetInfo = budgetname + " / " + subBudgetName + " / " + budgetCategory;

                }
                return new SelectList(list, "Kharcha_Entry_Id", "BudgetInfo");
            }
        }

        public static string getNumberFromOrganizationId(int id)
        {

            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var obj_OrganizationMember = ent.Organization_Upabhokta_Member_List.Where(x => x.Organization_Detail_Id == id).ToList();
                if (obj_OrganizationMember.Any())
                {
                    if (obj_OrganizationMember.Any(x => x.Position == 1))
                    {
                        return obj_OrganizationMember.Where(x => x.Position == 1).Select(x => x.Mobile_No).FirstOrDefault();
                    }
                    else
                    {
                        return obj_OrganizationMember.Select(x => x.Mobile_No).FirstOrDefault();

                    }

                }
                else
                {
                    return "N/A";
                }
            }

        }




        public static string GetMemberNameByPosition(int id, int positionId)
        {
            var position = "";
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var result = (from pe in ent.Planning_Entry
                              join psbi in ent.Project_Contract_BasicInfo on pe.Planning_Entry_Id equals psbi.Planning_Entry_Id
                              join ods in ent.Organization_Detail_SetUp on psbi.Organization_Detail_Id equals ods.Organization_Detail_Id
                              join ouml in ent.Organization_Upabhokta_Member_List on ods.Organization_Detail_Id equals ouml.Organization_Detail_Id into ALLCOLUMNS
                              from entry in ALLCOLUMNS
                              where pe.Planning_Entry_Id == id
                              select entry).ToList();
                foreach (var item in result)
                {
                    if (positionId == item.Position)
                    {
                        position = item.Padadhikari_Name;
                    }
                }

            }
            return position;
        }

        public static string GetOrginationBankName(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var result = (from pe in ent.Planning_Entry
                              join psbi in ent.Project_Contract_BasicInfo on pe.Planning_Entry_Id equals psbi.Planning_Entry_Id
                              join ods in ent.Organization_Detail_SetUp on psbi.Organization_Detail_Id equals ods.Organization_Detail_Id
                              join obd in ent.Orgination_Bank_Details on ods.Orgination_Bank_Id equals obd.Orgination_Bank_Id
                              //from entry in ALLCOLUMNS
                              where pe.Planning_Entry_Id == id
                              select obd.Orgination_Bank_Name).FirstOrDefault();
                return result;
            }
        }

        public static SelectList GetOrginationBankList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Orgination_Bank_Details.Where(x => x.IsDeleted == null).ToList(), "Orgination_Bank_Id", "Orgination_Bank_Name");
            }
        }


        public static SelectList GetuserList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var context = new ApplicationDbContext();

                var allUsers = context.Users.ToList();
                return new SelectList(allUsers, "Id", "UserName");
            }
        }
        public static SelectList GetRolesList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var context = new ApplicationDbContext();

                var allUsers = context.Roles.ToList();
                return new SelectList(allUsers, "Name", "Name");
            }
        }
        public static SelectList GetControllerRecordsList()
        {
            using (PLANNINGEntities con = new PLANNINGEntities())
            {
                return new SelectList(con.Controller_Records.Where(x => x.IsDeleted == null).ToList(), "ControllerId", "ControllerName");
            }
        }

        //public static string GetCompanyName()
        //{
        //    using (PLANNINGEntities ent = new PLANNINGEntities())
        //    {
        //        var Company_Obj = ent.CopyRights.FirstOrDefault();
        //        if (Company_Obj != null)
        //        {
        //            return Company_Obj.Name;
        //        }
        //        else
        //        {
        //            return "N/A";
        //        }
        //    }
        //}

        public static SelectList GetActionRecordsList(int? controllerId)
        {
            using (PLANNINGEntities con = new PLANNINGEntities())
            {
                var list = con.Action_Records.Where(x => x.IsDeleted == null).ToList();
                if (controllerId != null)
                {
                    list = list.Where(x => x.ControllerId == controllerId).ToList();
                }
                return new SelectList(list, "ActionId", "ActionName");
            }
        }

        public static SelectList GetRoleListWithID()
        {
            using (PLANNINGEntities con = new PLANNINGEntities())
            {
                return new SelectList(con.AspNetRoles.ToList(), "Id", "Name");
            }
        }

        public static string GetTipanidate(int id)
        {
            using (PLANNINGEntities con = new PLANNINGEntities())
            {
                var dateToday = DateTime.Now.ToString("yyyy-MM-dd");
                var nepdate = Utility.CommonUtility.getNepaliDate(dateToday);
                var nepdatetoneplai = Utility.NepaliEnglishNumber.English_Nepali(nepdate);
                try
                {
                    var dateData = con.PlanningEntryDates.Where(x => x.PlanningEntryId == id).FirstOrDefault();
                    if (dateData != null)
                    {
                        var date = Utility.NepaliEnglishNumber.English_Nepali(dateData.Tipani_1_Date);
                        return date;

                    }
                }
                catch (Exception)
                {
                    return "";
                    throw;
                }
                return nepdatetoneplai;
            }
        }
        public static string GetBhuktanidate(int id)
        {
            using (PLANNINGEntities con = new PLANNINGEntities())
            {
                var dateToday = DateTime.Now.ToString("yyyy-MM-dd");
                var nepdate = Utility.CommonUtility.getNepaliDate(dateToday);
                var nepdatetoneplai = Utility.NepaliEnglishNumber.English_Nepali(nepdate);
                try
                {
                    var dateData = con.PlanningEntryDates.Where(x => x.PlanningEntryId == id).FirstOrDefault();
                    if (dateData != null)
                    {
                        var date = Utility.NepaliEnglishNumber.English_Nepali(dateData.BhuktaniDate);
                        return date;

                    }
                }
                catch (Exception)
                {
                    return "";
                    throw;
                }
                return nepdatetoneplai;
            }
        }
        public static string GetSamjhauthaGariPaudate(int id)
        {
            using (PLANNINGEntities con = new PLANNINGEntities())
            {
                var dateToday = DateTime.Now.ToString("yyyy-MM-dd");
                var nepdate = Utility.CommonUtility.getNepaliDate(dateToday);
                var nepdatetoneplai = Utility.NepaliEnglishNumber.English_Nepali(nepdate);
                try
                {
                    var dateData = con.PlanningEntryDates.Where(x => x.PlanningEntryId == id).FirstOrDefault();
                    if (dateData != null)
                    {
                        var date = Utility.NepaliEnglishNumber.English_Nepali(dateData.SamJhautaTipani_Date);
                        return date;

                    }
                }
                catch (Exception)
                {
                    return "";
                    throw;
                }
                return nepdatetoneplai;
            }
        }
        public static string GetKhataSanchalanDate(int id)
        {
            using (PLANNINGEntities con = new PLANNINGEntities())
            {
                var dateToday = DateTime.Now.ToString("yyyy-MM-dd");
                var nepdate = Utility.CommonUtility.getNepaliDate(dateToday);
                var nepdatetoneplai = Utility.NepaliEnglishNumber.English_Nepali(nepdate);
                try
                {
                    var dateData = con.PlanningEntryDates.Where(x => x.PlanningEntryId == id).FirstOrDefault();
                    if (dateData != null)
                    {
                        var date = Utility.NepaliEnglishNumber.English_Nepali(dateData.KhataSanchalan_Date);
                        return date;

                    }
                }
                catch (Exception)
                {
                    return "";
                    throw;
                }
                return nepdatetoneplai;
            }
        }
        public static string GetFarfarakhDate(int id)
        {
            using (PLANNINGEntities con = new PLANNINGEntities())
            {
                var dateToday = DateTime.Now.ToString("yyyy-MM-dd");
                var nepdate = Utility.CommonUtility.getNepaliDate(dateToday);
                var nepdatetoneplai = Utility.NepaliEnglishNumber.English_Nepali(nepdate);
                try
                {
                    var dateData = con.PlanningEntryDates.Where(x => x.PlanningEntryId == id).FirstOrDefault();
                    if (dateData != null)
                    {
                        var date = Utility.NepaliEnglishNumber.English_Nepali(dateData.FarFarkhDate);
                        return date;

                    }
                }
                catch (Exception)
                {
                    return "";
                    throw;
                }
                return nepdatetoneplai;
            }
        }
        public static string GetMadThaphDate(int id)
        {
            using (PLANNINGEntities con = new PLANNINGEntities())
            {
                var dateToday = DateTime.Now.ToString("yyyy-MM-dd");
                var nepdate = Utility.CommonUtility.getNepaliDate(dateToday);
                var nepdatetoneplai = Utility.NepaliEnglishNumber.English_Nepali(nepdate);
                try
                {
                    var dateData = con.PlanningEntryDates.Where(x => x.PlanningEntryId == id).FirstOrDefault();
                    if (dateData != null)
                    {
                        var date = Utility.NepaliEnglishNumber.English_Nepali(dateData.MayadDate);
                        return date;

                    }
                }
                catch (Exception)
                {
                    return "";
                    throw;
                }
                return nepdatetoneplai;
            }
        }

        public static string getWorkAreaWiseAmount(int budgetAlocationId, int workAreaId)
        {
            try
            {
                using (PLANNINGEntities con = new PLANNINGEntities())
                {
                    var data = con.WorkAreaWiseBudgetAllocations.Where(x => x.BudgerAllocationId == budgetAlocationId && x.WorkAreaId == workAreaId).FirstOrDefault();
                    if (data != null)
                    {
                        return data.AmountString;
                    }
                }
            }
            catch (Exception)
            {
                return "0";
                throw;
            }
            return "0";
        }

        public static string[] getTotalBudgets()

        {
            String[] data = new String[] { };
            using (PLANNINGEntities con = new PLANNINGEntities())
            {
                var amount = con.BudgetAllocations.Select(x => x.TotalAmount).Sum().ToString();
                var chaluamount = con.BudgetAllocations.Select(x => x.TotalAmountChalu).Sum().ToString();
                var punjuamount = con.BudgetAllocations.Select(x => x.TotalAmountPunji).Sum().ToString();

                String[] data1 = new String[] { amount, chaluamount, punjuamount };



                return data1;

            }
        }
        public static string getTotalWorkareaBudgets(int id)

        {
            String[] data = new String[] { };
            using (PLANNINGEntities con = new PLANNINGEntities())
            {
                var amount = con.WorkAreaWiseBudgetAllocations.Where(x => x.WorkAreaId == id).Select(x => x.Amount).Sum().ToString();

                return amount;

            }
        }
        public static SelectList GetProvinceList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                int stateId = Convert.ToInt32(ConfigurationManager.AppSettings["StateId"]);
                return new SelectList(ent.States.ToList(), "StateId", "StateNameNep", stateId);
            }
        }
        public static SelectList GetParimanList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Primen.Where(x => x.IsActive == true).ToList(), "PrimanId", "PrimanName");
            }
        }
        public static IEnumerable<SelectListItem> GetDistrict()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<SelectListItem> ddlList = new List<SelectListItem>();
                int distId = Convert.ToInt32(ConfigurationManager.AppSettings["DistrictId"]);

                ddlList.Add(new SelectListItem { Text = "छान्नुहोस्", Value = null });

                foreach (var item in ent.Districts.ToList())
                {
                    ddlList.Add(new SelectListItem { Text = item.DistrictName + "[" + item.DistrictNameNep + "]", Value = item.DistrictId.ToString() });
                }
                return new SelectList(ddlList, "Value", "Text", distId);
            }
        }
        public static IEnumerable<SelectListItem> GetVDC(int? id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                int palikaId = Convert.ToInt32(ConfigurationManager.AppSettings["PalikaId"]);
                List<SelectListItem> ddlList = new List<SelectListItem>();
                foreach (var item in ent.Palikas.Where(x => id == null || x.DistrictId == id).ToList())
                {
                    ddlList.Add(new SelectListItem { Text = item.PalikaName + "[" + item.PalikaNameNep + "]", Value = item.PalikaId.ToString() });
                }
                return new SelectList(ddlList, "Value", "Text", palikaId);
            }
        }
        public static IEnumerable<SelectListItem> GetShrotList()
        {
            return new SelectList(new[]
            {
                new {Id="1",Value="PIU"},
                new {Id="2",Value="नेपाल सरकार"},
                new {Id="3",Value="PM Office"},
            }, "Id", "Value");
        }
        public static IEnumerable<SelectListItem> GetBudgetUpasirshakList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<SelectListItem> ddlList = new List<SelectListItem>();

                var data = ent.BudgetUpasirshaks.Where(x => x.Status == true).ToList();
                foreach (var item in data)
                {
                    ddlList.Add(new SelectListItem { Text = item.UpaSirshakName + "[" + item.UpaSirshakCode + "]", Value = item.BudgetUpaSirshakId.ToString() });
                }
                return ddlList;
            }
        }
        public static IEnumerable<SelectListItem> GetOfficeList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<SelectListItem> ddlList = new List<SelectListItem>();

                //  ddlList.Add(new SelectListItem { Text = "छान्नुहोस्", Value = null });
                var data = ent.OfficeSetups.Where(x => x.Status == true).ToList();
                var officeId = GetCurrentUserOfficeId();
                if (officeId != null)
                {
                    data = data.Where(x => x.OfficeId == officeId).ToList();
                }
                //else
                //{
                //    ddlList.Add(new SelectListItem { Text = "छान्नुहोस्", Value = null });
                //}
                foreach (var item in data)
                {
                    ddlList.Add(new SelectListItem { Text = item.OfficeName + "[" + item.OfficeCode + "]", Value = item.OfficeId.ToString() });
                }
                return ddlList;
            }
        }
        public static IamgeView_Model GetUploadedImagePath(HttpPostedFileBase file, string folder)
        {
            if (file == null || file.ContentLength == 0)
            {
                return new IamgeView_Model();
            }
            IamgeView_Model model = new IamgeView_Model();
            string serverPath = HttpContext.Current.Server.MapPath("~/Documents/" + folder);
            if (!Directory.Exists(serverPath))
            {
                Directory.CreateDirectory(serverPath);
            }
            string fileExt = Path.GetExtension(file.FileName);
            string fileName = Guid.NewGuid() + fileExt;
            string path = Path.Combine(HttpContext.Current.Server.MapPath("~/Documents/" + folder), fileName);
            file.SaveAs(path);
            model.FullPath = path;
            model.RelativePath = $"/Documents/{folder}/{fileName}";
            model.ImgName = fileName;
            return model;
        }

        public class IamgeView_Model
        {
            public string FullPath { get; set; }
            public string RelativePath { get; set; }
            public string ImgName { get; set; }
        }

        public static SelectList GetAllRolesList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.AspNetRoles.Where(x => x.Name != "SuperAdmin").ToList(), "Name", "Name");
            }
        }
        public static SelectList GetAllWardList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Ward_Setup.ToList(), "Ward_Id", "Ward_Name_Nepali");
            }
        }
        public static SelectList GetAllPostList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Posts.ToList(), "Id", "Name");
            }
        }
        
        public static SelectList GetAllEmployeeList(int? postId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Employees.Where(x=> x.PostId == postId).ToList(), "Id", "Name");
            }
        }

        public static int? GetCurrentUserOfficeId()
        {
            // OfficeId = Ward_No
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var userID = HttpContext.Current.User.Identity.GetUserId();
                return ent.WardUsers.Where(x => x.User_Id == userID).Select(x => x.Ward_No).FirstOrDefault();
                //return (warduser == null) ? null : warduser;
            }
        }

        public static int GetEkaiId(string name)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var id = ent.Primen.Where(x => x.PrimanName.Trim() == name.Trim()).Select(x => x.PrimanId).FirstOrDefault();
                return id;
            }
        }

        public static int GetShrotId(string name)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var id = ent.Source_Setup.Where(x => x.Source_Name_Nepali.Trim() == name.Trim()).Select(x => x.Source_Id).FirstOrDefault();
                return id;
            }
        }
        public static int GetBudgetUpasirshakId(string name)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var id = ent.BudgetUpasirshaks.Where(x => x.UpaSirshakName.Trim() == name.Trim()).Select(x => x.BudgetUpaSirshakId).FirstOrDefault();
                return id;
            }
        }
        public static string GetBudgetUpasirshakName(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var name = ent.BudgetUpasirshaks.Where(x => x.BudgetUpaSirshakId == id).Select(x => x.UpaSirshakName).FirstOrDefault();
                return name;
            }
        }
        public static int GetOfficeId(string name)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var id = ent.OfficeSetups.Where(x => x.OfficeName.Trim() == name.Trim()).Select(x => x.OfficeId).FirstOrDefault();
                return id;
            }
        }
        public static string GetOfficeName(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var name = ent.OfficeSetups.Where(x => x.OfficeId == id).Select(x => x.OfficeName).FirstOrDefault();
                return name;
            }
        }
        public static int GetKaryanawanId(string name)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var id = ent.Karyanawans.Where(x => x.Name.Trim() == name.Trim()).Select(x => x.KaryanawanId).FirstOrDefault();
                return id;
            }
        }
        public static int GetSampannaHuneNahuney(string name)
        {
            if (name.Trim() == "सम्पन्न हुने" || name.Trim() == "हुने")
            {
                return 1;
            }
            else if (name.Trim() == "सम्पन्न नहुने" || name.Trim() == "नहुने")
            {
                return 2;
            }
            return 3;
        }

        public static string GetCurrentUserOfficeName()
        {
            // OfficeId = Ward_No
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var userID = HttpContext.Current.User.Identity.GetUserId();
                var wardNo = ent.WardUsers.Where(x => x.User_Id == userID).Select(x => x.Ward_No).FirstOrDefault();
                if (wardNo > 0)
                {
                    return ent.OfficeSetups.Where(x => x.OfficeId == wardNo).Select(x => x.OfficeName).FirstOrDefault();
                }
                else
                {
                    return "";
                }

            }
        }

        public static string GetCurrentUserRoleName()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var userID = HttpContext.Current.User.Identity.GetUserId();
                var roleName = ent.AspNetRoles.Where(x => x.Id == userID).Select(x => x.Name).FirstOrDefault();
                if (roleName != null)
                {
                    return roleName;
                }
                else
                {
                    return "";
                }

            }
        }

        public static int GetNotification()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var count = ent.PIU_PUDBC.Where(x => x.IsNotified == false).Count();
                return count;
            }
        }
        public static PIU_PUDBCViewModel GetListOfPiu_Pudbc()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                PIU_PUDBCViewModel m = new PIU_PUDBCViewModel();
                m.list = ent.PIU_PUDBC.Select(x => new PIU_PUDBCViewModel()
                {
                    Id = x.Id,
                    BudgetAmount = x.BudgetAmount,
                    FiscalYearRecordId = x.FiscalYearId,
                    YojanaName = x.YojanaName,
                    FilePath = x.FilePath,
                    Status = x.Status,
                    OfficeId = x.OfficeId,
                    BudgetUpasirshakId = x.BudgetUpasirshakId,
                    KaryaKaramMag_Naya = x.KaryaKaramMag_Naya ?? true,
                    KaryaKaramMag_Kramagat = x.KaryaKaramMag_Kramagat ?? true,
                    ChaluOrPunjigat = x.ChaluOrPunjigat,
                    BudgetUpaSirshakName = ent.BudgetUpasirshaks.Where(y => y.BudgetUpaSirshakId == x.BudgetUpasirshakId).Select(y => y.UpaSirshakName).FirstOrDefault(),
                    OfficeName = ent.OfficeSetups.Where(y => y.OfficeId == x.OfficeId).Select(y => y.OfficeName).FirstOrDefault(),
                    IsNotified = x.IsNotified,
                    karmgat = ent.PIU_PUDBC_Kramgat.Where(y => y.PIU_PUDC_Id == x.Id)
                    .Select(y => new PIU_PUDBC_KramgatViewModel()
                    {
                        Id = y.Id,
                        PIU_PUDC_Id = y.PIU_PUDC_Id,
                        SamjhautaRakam = y.SamjhautaRakam,
                        SamjhautaMiti = y.SamjhautaMiti,
                        SampannaMiti = y.SampannaMiti,
                        BahuBarsiya = y.BahuBarsiya ?? true,
                        BahuBarisya_Samjhauta_Rakam = y.BahuBarisya_Samjhauta_Rakam,
                        Bahubarsiya_Samjhauta_Miti = y.Bahubarsiya_Samjhauta_Miti,
                        BahuBarsiya_FilePath = y.BahuBarsiya_FilePath,
                        Shrot_Sunischit = y.Shrot_Sunischit ?? true,
                        Shrot_Sunischit_FilePath = y.Shrot_Sunischit_FilePath,
                        Shrot_Sunischit_Rakam = y.Shrot_Sunischit_Rakam,
                        Status = y.Status,
                        IsNotified = y.IsNotified,
                    }).FirstOrDefault(),

                    karyaKaram = ent.PIU_PUDBC_New_Karyakarm.Where(z => z.PIU_PUDBC_Id == x.Id)
                    .Select(z => new PIU_PUDBC_New_KaryakaramViewModel()
                    {
                        Id = z.Id,
                        FiscalYearId = z.FiscalYearId,
                        PIU_PUDBC_Id = z.PIU_PUDBC_Id,
                        BudgetUpaSirshakNo = z.BudgetUpaSirshakNo,
                        StateId = z.StateId,
                        DistrictId = z.DistrictId,
                        PalikaId = z.PalikaId,
                        WardNo = z.WardNo,
                        Nirwachan_Chhetra = z.Nirwachan_Chhetra,
                        YojanaName = z.YojanaName,
                        Karyakaram = z.Karyakaram,
                        Rakam = z.Rakam,
                        KarchaSirshak = z.KarchaSirshak,
                        Budget = z.Budget,
                        DRP_FilePath = z.DRP_FilePath,
                        DPR_FilePath = z.DPR_FilePath,
                        SourceId = z.SourceId,
                        Status = z.Status,
                        IsNotified = z.IsNotified,
                    }).FirstOrDefault(),
                }).Where(y => y.IsNotified == false).ToList();
                return m;
            }
        }

        public static SelectList GetConsultantList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Consultants.ToList(), "Id", "NameNep");
            }
        }
        public static SelectList GetConsultantListForBankGuarentee(int yojanaId, int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Consultants.ToList();
                if (yojanaId > 0 && id == 0)
                {
                    var banks = ent.BankGuarantees.Where(x=> x.YojanaId == yojanaId && x.MyadThapType == null).ToList();
                    foreach (var item in banks)
                    {
                        var removeData = data.Where(x => x.Id == item.ConsultantId).FirstOrDefault();
                        if (removeData != null)
                        {
                            data.Remove(removeData);
                        }
                    }
                }
                else
                {
                    data = ent.Consultants.Where(x=> x.Id == id).ToList();
                }
                
                return new SelectList(data, "Id", "NameNep");
            }
        }
        public static SelectList GetBGList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.BgTypes.ToList(), "Id", "BankGuaranteeType");
            }
        }
        public static SelectList GetYojanaList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.YojanaSetups.ToList();
                foreach (var item in data)
                {
                    item.YojanaNameNepali = item.YojanaNameNepali + " [ " + item.YojanaCode + " ]";
                }
                return new SelectList(data, "Yojana_Id", "YojanaNameNepali");
            }
        }

        public static SelectList GetYojanaListForReport()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.YojanaSetups.Where(x => ent.Contracts.Any(c => c.YojanaSetup.Yojana_Id == x.Yojana_Id)).ToList();
                //var data = ent.YojanaSetups.ToList();
                foreach (var item in data)
                {
                    item.YojanaNameNepali = item.YojanaNameNepali + " [ " + item.YojanaCode + " ]";
                }
                return new SelectList(data, "Yojana_Id", "YojanaNameNepali");
            }
        }

        //public static SelectList GetYojanaListForBankGuarentee(int id)
        //{
        //    using (PLANNINGEntities ent = new PLANNINGEntities())
        //    {
        //        var data = (from y in ent.YojanaSetups
        //                    join b in ent.BankGuarantees on y.Yojana_Id equals b.YojanaId into BankGuaranteesInto
        //                    from b in BankGuaranteesInto.DefaultIfEmpty()
        //                    where (id == 0 && b == null) || y.Yojana_Id == id
        //                    && (b != null && b.MyadThapType == null)
        //                    select new YojanaSetupViewModel()
        //                    {
        //                        Yojana_Id = y.Yojana_Id,
        //                        YojanaNameNepali = (y.YojanaNameNepali + " [ " + y.YojanaCode + " ]"),
        //                    }).ToList();
        //        //foreach (var item in data)
        //        //{
        //        //    item.YojanaNameNepali = item.YojanaNameNepali + " [ " + item.YojanaCode + " ]";
        //        //}
        //        return new SelectList(data, "Yojana_Id", "YojanaNameNepali");
        //    }
        //}

        public static SelectList GetYojanaNotContractList(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.YojanaSetups.Where(x=>
                (id == 0 && !ent.Contracts.Any(z=> z.ProjectId == x.Yojana_Id))
                || (id > 0 && x.Yojana_Id == id)
                ).ToList();
                foreach (var item in data)
                {
                    item.YojanaNameNepali = item.YojanaNameNepali + " [ " + item.YojanaCode + " ]";
                }
                return new SelectList(data, "Yojana_Id", "YojanaNameNepali");
            }
        }



        public static SelectList GetContractList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                ContractViewModel m = new ContractViewModel();
                m.ContractList = ent.Contracts.Select(x => new ContractViewModel()
                {
                    Id = x.Id,
                    ProjectId = x.ProjectId,
                    ProjectName = ent.YojanaSetups.Where(z => z.Yojana_Id == x.ProjectId).Select(z => z.YojanaNameNepali).FirstOrDefault(),
                }).ToList();
                return new SelectList(m.ContractList.ToList(), "Id", "YojanaNameNepali");


            }
        }
        public static string GetYojanaName(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                ContractViewModel m = new ContractViewModel();
                var YojanaName = (from y in ent.YojanaSetups
                                  join c in ent.Contracts on y.Yojana_Id equals c.ProjectId
                                  where c.Id == id
                                  select new ContractViewModel()
                                  {

                                      ProjectName = y.YojanaNameNepali

                                  }).Select(y => y.ProjectName).FirstOrDefault();

                return YojanaName;
            }
        }
        public static string GetBankGuaranteeNameById(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return ent.BankGuarantees.Where(x=> x.Id == id).Select(x=> x.Bank_guarantee_Name).FirstOrDefault();
            }
        }

        public static SelectList GetProjectTypes()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.ProjectTypes.ToList(), "Id", "TypeEnglish");
            }
        }
        public static SelectList GetDocumentType()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.DocumentTypes.Where(x => x.IsDeleted == false).ToList(), "Id", "DocumentTypeName");
            }
        }
        public static SelectList GetwardList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Ward_Setup.Where(x => x.Status == true).ToList(), "Id", "Ward_Name_Nepali");
            }
        }

        public static SelectList GetContractist()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Contracts.ToList(), "Id", "ProjectName");
            }
        }

        public static SelectList GetThekkaTypeist()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.ThekkaTypes.ToList(), "Id", "Name");
            }
        }
        public static bool SendEmail(string email, string subject, string body)
        {
            try
            {
                // Dynamic Setup for Mail
                SmtpClient smtpClient = new SmtpClient(); // Webconfig/syatem.net

                MailMessage msg = new MailMessage();
                msg.To.Add(new MailAddress(email)); // Destination
                msg.Subject = subject ?? "म्याद सकिएको सम्बन्धमा";
                msg.Body = body;
                msg.IsBodyHtml = false; //to make message body as html
                //msg.Priority = MailPriority.High; //Priority -- High or Low

                smtpClient.Send(msg);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public static string SendSms(string mobileNo, string msg)
        {
            try
            {
                using (var client = new WebClient())
                {
                    if (!String.IsNullOrWhiteSpace(mobileNo) && !String.IsNullOrWhiteSpace(msg))
                    {
                        var values = new NameValueCollection();
                        values["from"] = "InfoSMS";
                        values["token"] = ConfigurationManager.AppSettings["SparrowSmsToken"];
                        values["to"] = mobileNo;
                        values["text"] = msg;
                        var response = client.UploadValues("http://api.sparrowsms.com/v2/sms/", "Post", values);
                        var responseString = Encoding.Default.GetString(response);
                        return responseString;
                    }
                    else
                        return "Please Check Mobile No";
                }
            }
            catch (Exception e)
            {
                return "Something Error";
            }
        }

        public static IEnumerable<SelectListItem> GetBidPaymentType()
        {
            return new SelectList(new[]
            {
                new {Id="नगद",Value="नगद"},
                new {Id="बैंक",Value="बैंक"},
            }, "Id", "Value");
        }

        public static IEnumerable<SelectListItem> GetFukwaType()
        {
            return new SelectList(new[]
            {
                new {Id="EFT",Value="EFT"},
                new {Id="Cheque",Value="Cheque"},
                new {Id="Cash",Value="Cash"},
            }, "Id", "Value");
        }

        public static IEnumerable<SelectListItem> GetMyadThapType()
        {
            return new SelectList(new[]
            {
                new {Id="प्रथम"},
                new {Id="दोस्रो"},
                new {Id="तेस्रो"},
                new {Id="चौथो"},
                new {Id="पाँचौं"},
                new {Id="छैठौं"},
                new {Id="सातौ"},
                new {Id="आठौं"},
                new {Id="नवौं"},
                new {Id="दशौं"},
            }, "Id", "Id");
        }

    }
}