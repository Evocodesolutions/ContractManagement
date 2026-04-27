using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Planning.Areas.Admin.Models.ContractManagementViewModel;
using Planning.Planning.Entities;
using Planning.Utility;

namespace Planning.Areas.Admin.Controllers
{
    public class CommonAjaxController : Controller
    {
        // GET: Admin/CommonAjax
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult GetStateDistrictByStateId(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<SelectListItem> DistrictList = new List<SelectListItem>();
                var collection = ent.District_Setup.Where(x => x.State_ID == id);
                foreach (var item in collection)
                {
                    DistrictList.Add(new SelectListItem { Text = item.District_Name_Nepali, Value = item.District_ID.ToString() });
                }
                var ddlSelectOptionList = DistrictList;
                return Json(ddlSelectOptionList, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult GetDistrictMunicipalityByDistrictId(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<SelectListItem> MunicipalityList = new List<SelectListItem>();
                var collection = ent.Municipality_Setup.Where(x => x.District_ID == id);
                foreach (var item in collection)
                {
                    MunicipalityList.Add(new SelectListItem { Text = item.Municipality_Name_Nepali, Value = item.Municipality_ID.ToString() });
                }
                var ddlSelectOptionList = MunicipalityList;
                return Json(ddlSelectOptionList, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult GetMunicipalityWardByMunicipalityId(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<SelectListItem> WardList = new List<SelectListItem>();
                var collection = ent.Ward_Setup.Where(x => x.Municipality_Id == id);
                foreach (var item in collection)
                {
                    WardList.Add(new SelectListItem { Text = item.Ward_Name_Nepali, Value = item.Ward_Id.ToString() });
                }
                var ddlSelectOptionList = WardList;
                return Json(ddlSelectOptionList, JsonRequestBehavior.AllowGet);
            }
        }

        public static SelectList GetWardListFromMunicipalityId(int Id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Ward_Setup.Where(x => x.Ward_Id == Id).ToList(), "Ward_Id", "Ward_Name_Nepali");
            }
        }
        public static SelectList GetNirwachanChetraListFromMunicipalityId(int Id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return new SelectList(ent.Nirwachan_Chetra_Setup.Where(x => x.Nirwachan_Chetra_Id == Id).ToList(), "Nirwachan_Chetra_Id", "NIrwachan_Chetra_Name_Nepali");
            }
        }

        public ActionResult GetSourceSubTypeBySourceId(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<SelectListItem> SourceSubTypeList = new List<SelectListItem>();
                var collection = ent.Source_Type_Setup.Where(x => x.Source_Id == id);
                foreach (var item in collection)
                {
                    SourceSubTypeList.Add(new SelectListItem { Text = item.Source_Type_Name_Nepali, Value = item.Source_Type_Id.ToString() });
                }
                var ddlSelectOptionList = SourceSubTypeList;
                return Json(ddlSelectOptionList, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult GetSubBudgetById(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<SelectListItem> SubBudgetList = new List<SelectListItem>();
                var collection = ent.Sub_Budget_Setup.Where(x => x.Budget_Id == id);
                foreach (var item in collection)
                {
                    SubBudgetList.Add(new SelectListItem { Text = item.Budget_Sub_Id_Name_Nepali + "(" + item.Budget_Sub_Code + ")", Value = item.Budget_Sub_Id.ToString() });
                }
                var ddlSelectOptionList = SubBudgetList;
                return Json(ddlSelectOptionList, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult GetSourceDetailBySubBudgetId(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<SelectListItem> SourceList = new List<SelectListItem>();
                var collection = ent.Budget_Entry_Source_Detail.Where(x => x.Sub_Budget_Id == id).GroupBy(x => x.Source_Id).Select(g => g.FirstOrDefault());
                foreach (var item in collection)
                {
                    SourceList.Add(new SelectListItem { Text = Utility.CommonUtility.GetSourceNameById(item.Source_Id ?? 0), Value = item.Source_Id.ToString() });
                }
                var ddlSelectOptionList = SourceList;
                return Json(ddlSelectOptionList, JsonRequestBehavior.AllowGet);
            }
        }


        public ActionResult GetPlanningNameByWorkAreaId(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<SelectListItem> PlanningList = new List<SelectListItem>();
                var collection = ent.Planning_Setup.Where(x => x.Work_Area_ID == id);
                foreach (var item in collection)
                {
                    PlanningList.Add(new SelectListItem { Text = item.Planning_Name_Nepali, Value = item.Plannning_ID.ToString() });
                }
                var ddlSelectOptionList = PlanningList;
                return Json(ddlSelectOptionList, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult GetKaryakramNameByPlanningId(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<SelectListItem> KaryakramList = new List<SelectListItem>();
                var collection = ent.Karyakram_Setup.Where(x => x.Planning_Id == id);
                foreach (var item in collection)
                {
                    KaryakramList.Add(new SelectListItem { Text = item.Karyakram_Name_Nepali, Value = item.Karyakram_Id.ToString() });
                }
                var ddlSelectOptionList = KaryakramList;
                return Json(ddlSelectOptionList, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult GetSourceSubTypeListBySourceId(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<SelectListItem> SourceSubTypeList = new List<SelectListItem>();
                var collection = ent.Source_Sub_Type.Where(x => x.Source_Id == id && x.Status == true && x.DeletedDate == null);
                foreach (var item in collection)
                {
                    SourceSubTypeList.Add(new SelectListItem { Text = item.Source_Sub_Type_Name_Nepali, Value = item.Source_Sub_Type_Id.ToString() });
                }
                var ddlSelectOptionList = SourceSubTypeList;
                return Json(ddlSelectOptionList, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult GetSourceTypeBySourceSubId(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<SelectListItem> SourceTypeList = new List<SelectListItem>();
                var collection = ent.Source_Type_Setup.Where(x => x.Source_Sub_Type_Id == id);
                foreach (var item in collection)
                {
                    SourceTypeList.Add(new SelectListItem { Text = item.Source_Type_Name_Nepali, Value = item.Source_Type_Id.ToString() });
                }
                var ddlSelectOptionList = SourceTypeList;
                return Json(ddlSelectOptionList, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult GetSourceTypeBySourceandSourceSubId(int id, int id1)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<SelectListItem> SourceTypeList = new List<SelectListItem>();
                var collection = ent.Source_Type_Setup.Where(x => x.Source_Sub_Type_Id == id && x.Source_Id == id1 && x.DeletedDate == null);
                foreach (var item in collection)
                {
                    SourceTypeList.Add(new SelectListItem { Text = item.Source_Type_Name_Nepali, Value = item.Source_Type_Id.ToString() });
                }
                var ddlSelectOptionList = SourceTypeList;
                return Json(ddlSelectOptionList, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult GetDistrictTypeListNepali(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                if (id > 0)
                {
                    List<SelectListItem> DistrictTypeList = new List<SelectListItem>();
                    var collection = ent.District_Setup.Where(x => x.Status == true && x.DeletedDate == null && x.State_ID == id).ToList();
                    foreach (var item in collection)
                    {
                        DistrictTypeList.Add(new SelectListItem { Text = item.District_Name_Nepali, Value = item.District_ID.ToString() });
                    }
                    var ddlSelectOptionList = DistrictTypeList;
                    return Json(ddlSelectOptionList, JsonRequestBehavior.AllowGet);
                }
                return Json(new List<SelectListItem>(), JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult GetActionRecordsByControllerId(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                if (id > 0)
                {
                    List<SelectListItem> list = new List<SelectListItem>();
                    var collection = ent.Action_Records.Where(x => x.ControllerId == id && x.IsDeleted == null).ToList();
                    foreach (var item in collection)
                    {
                        list.Add(new SelectListItem { Text = item.ActionName.ToString(), Value = item.ActionId.ToString() });
                    }
                    var ddlSelectOptionList = list;
                    return Json(ddlSelectOptionList, JsonRequestBehavior.AllowGet);
                }
                return Json(new List<SelectListItem>(), JsonRequestBehavior.AllowGet);
            }
        }


        #region forkaryaedesh

        public ActionResult GetPlanningNamenepliByWorkAreaId(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<SelectListItem> PlanningList = new List<SelectListItem>();
                //   var collection = ent.Planning_Setup.Where(x => x.Work_Area_ID == id);

                var collection = ent.Planning_Setup.Where(x => x.Work_Area_ID == id).Join(ent.Planning_Entry, (x => x.Plannning_ID), (y => y.Planning_Id), ((x, y) => new
                {
                    Plannning_ID = y.Planning_Id,
                    Planning_Name_Nepali = x.Planning_Name_Nepali,
                    Planning_Entry_Id = y.Planning_Entry_Id,
                    IsContractAwarded = y.IsContractAwarded

                })).Where(y => y.IsContractAwarded == true);
                foreach (var item in collection)
                {
                    PlanningList.Add(new SelectListItem { Text = item.Planning_Name_Nepali, Value = item.Planning_Entry_Id.ToString() });
                }
                var ddlSelectOptionList = PlanningList;
                return Json(ddlSelectOptionList, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult GetWorkAreaByFischalYear(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<SelectListItem> PlanningList = new List<SelectListItem>();
                //   var collection = ent.Planning_Setup.Where(x => x.Work_Area_ID == id);

                var collection = ent.Planning_Entry.Where(x => x.FiscalYearRecordId == id).Join(ent.Work_Area_setup, (x => x.WorkAreaId), (y => y.Work_Area_ID), ((x, y) => new
                {
                    WorkAreaId = x.WorkAreaId,
                    Work_Area_Name_Nepali = y.Work_Area_Name_Nepali,
                    Planning_Entry_Id = x.Planning_Entry_Id,
                    deletedDate = y.DeletedDate
                })).Where(x => x.deletedDate == null).GroupBy(x => x.WorkAreaId, (key, group) => group.FirstOrDefault()).ToList();
                foreach (var item in collection)
                {
                    PlanningList.Add(new SelectListItem { Text = item.Work_Area_Name_Nepali, Value = item.WorkAreaId.ToString() });
                }
                var ddlSelectOptionList = PlanningList;
                return Json(ddlSelectOptionList, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult GetWorkAreaByFischalYearforKhracha(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<SelectListItem> PlanningList = new List<SelectListItem>();
                //   var collection = ent.Planning_Setup.Where(x => x.Work_Area_ID == id);

                var collection = ent.Kharcha_Entry.Where(x => x.Fiscal_Year_Record_Id == id).Join(ent.Work_Area_setup, (x => x.WorkAreaId), (y => y.Work_Area_ID), ((x, y) => new
                {
                    WorkAreaId = x.WorkAreaId,
                    Work_Area_Name_Nepali = y.Work_Area_Name_Nepali,
                    deletedDate = y.DeletedDate
                    //  Planning_Entry_Id = x.Planning_Entry_Id
                })).Where(x => x.deletedDate == null).GroupBy(x => x.WorkAreaId, (key, group) => group.FirstOrDefault()).ToList();
                foreach (var item in collection)
                {
                    PlanningList.Add(new SelectListItem { Text = item.Work_Area_Name_Nepali, Value = item.WorkAreaId.ToString() });
                }
                var ddlSelectOptionList = PlanningList;
                return Json(ddlSelectOptionList, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion

        public ActionResult GetVDCbyDistrict(int? id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<SelectListItem> ddlList = new List<SelectListItem>();
                var collection = ent.Palikas.Where(x => x.DistrictId == id).ToList();
                ddlList.Add(new SelectListItem { Text = "---------छान्नुहोस्------------", Value = "0" });
                foreach (var item in collection)
                {
                    ddlList.Add(new SelectListItem { Text = item.PalikaNameNep + "[" + item.PalikaName + "]", Value = item.PalikaId.ToString() });
                }
                var ddlSelectOptionList = ddlList;
                return Json(ddlSelectOptionList, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult GetDistrictByProvinceId(int? id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<SelectListItem> ddlList = new List<SelectListItem>();
                ddlList.Add(new SelectListItem { Text = "---------छान्नुहोस्------------", Value = "0" });
                var collection = ent.Districts.Where(x => x.StateId == id);
                foreach (var item in collection)
                {
                    ddlList.Add(new SelectListItem { Text = item.DistrictName + "[" + item.DistrictNameNep + "]", Value = item.DistrictId.ToString() });
                }
                var ddlSelectOptionList = ddlList;
                return Json(ddlSelectOptionList, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult GetBudgetRakamAccToChaluOrPunjigat(int value, int id, int officeId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                if (value == 1)
                {
                    var amount = ent.BudgetUpasirshakDetails.Where(x => x.BudgetUpasirsakId == id && x.OfficeId == officeId).Select(x => x.TotalChaluAmount).FirstOrDefault();
                    amount = (amount != null) ? amount : "";
                    return Json(amount, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var amount = ent.BudgetUpasirshakDetails.Where(x => x.BudgetUpasirsakId == id && x.OfficeId == officeId).Select(x => x.TotalPunjigatAmount).FirstOrDefault();
                    amount = (amount != null) ? amount : "";
                    return Json(amount, JsonRequestBehavior.AllowGet);
                }

            }
        }

        public ActionResult GetTotalAmount(int id, int PiuId, string amount, bool work, string compareAmount, string type)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                decimal totalAmount = 0;
                decimal calAmount = 0;
                string getAmount = "";
                if (type == "Naya")
                {
                    getAmount = ent.PIU_PUDBC_New_Karyakarm.Where(x => x.Id == id).Select(x => x.Rakam).FirstOrDefault();
                }
                if (type == "Kramgat")
                {
                    getAmount = ent.PIU_PUDBC_Kramgat.Where(x => x.Id == id).Select(x => x.Budget).FirstOrDefault();
                }

                amount = (amount == "") ? "0" : amount;

                calAmount = Convert.ToDecimal(getAmount) + Convert.ToDecimal(amount);
                var condition = (Convert.ToDecimal(compareAmount) >= Convert.ToDecimal(calAmount)) ? true : false;

                if (work == true && condition == true)
                {
                    if (Convert.ToDecimal(compareAmount) >= Convert.ToDecimal(calAmount))
                    {
                        totalAmount = Convert.ToDecimal(amount) - Convert.ToDecimal(getAmount);
                    }
                    else
                    {
                        return Json(false, JsonRequestBehavior.AllowGet);
                    }
                }
                else if (work == false && condition == true)
                {
                    if (Convert.ToDecimal(compareAmount) >= Convert.ToDecimal(calAmount))
                    {
                        totalAmount = Convert.ToDecimal(getAmount) + Convert.ToDecimal(amount);
                    }
                    else
                    {
                        return Json(false, JsonRequestBehavior.AllowGet);
                    }
                }
                else if (work == false && condition == false)
                {
                    //totalAmount = Convert.ToDecimal(amount) - Convert.ToDecimal(getAmount);
                    //var getData1 = ent.PIU_PUDBC.Where(x => x.Id == PiuId).FirstOrDefault();
                    //if (getData1 != null)
                    //{
                    //    getData1.BudgetAmount = totalAmount.ToString();
                    //    ent.Entry(getData1).State = EntityState.Modified;
                    //    ent.SaveChanges();
                    //}
                    return Json(false, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    totalAmount = Convert.ToDecimal(amount) - Convert.ToDecimal(getAmount);
                }

                var getData = ent.PIU_PUDBC.Where(x => x.Id == PiuId).FirstOrDefault();
                if (getData != null)
                {
                    getData.BudgetAmount = totalAmount.ToString();
                    ent.Entry(getData).State = EntityState.Modified;
                    ent.SaveChanges();
                }
                return Json(true, JsonRequestBehavior.AllowGet);
            }
        }

        //public int CallDateDays(string start, string end)
        //{
        //    var days = ((DateTime)CommonUtility.GetRomanDate(end) - (DateTime)Utility.CommonUtility.GetRomanDate(start)).Days;
        //    //if (days == 0)
        //    //{
        //    days += 1;
        //    //}
        //    return days;
        //}


        public ActionResult GetYojanaAmt(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var yojana = ent.YojanaSetups.Where(x=> x.Yojana_Id == id)
                    .Select(x=> new YojanaSetupViewModel()
                    {
                        Yojana_Id = x.Yojana_Id,
                        YojanaCode = x.YojanaCode,
                        Address = x.Address,
                        EstimatedAmt= x.EstimatedAmt,
                    }).FirstOrDefault();
               // yojana.EstimatedAmt = ent.YojanaShrots.Where(x => x.YojanaId == id).Select(x => x.Amount).DefaultIfEmpty().Sum(); Removed as per requirements

                return Json(yojana, JsonRequestBehavior.AllowGet);
            }
        }
    }
}