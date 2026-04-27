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
    public class SourceSubTypeSetupController : Controller
    {
        // GET: Admin/SourceSubTypeSetup
        PLANNINGEntities ent = new PLANNINGEntities();
        SourceSubTypeSetupProvider pro = new SourceSubTypeSetupProvider();
        public ActionResult Index()
        {
            SourceSubTypeSetupViewModel model = new SourceSubTypeSetupViewModel();
            model.SourceSubTypeSetupViewModelList = pro.SourceSubTypeList();
            return View(model);
        }
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(SourceSubTypeSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                if(model.Source_Sub_Type_Name_Nepali==null || model.Source_Sub_Type_Name_Nepali=="")
                {
                    model.Source_Sub_Type_Name_Nepali = ent.Source_Setup.Where(x => x.Source_Id == model.Source_Id).FirstOrDefault().Source_Name_Nepali;
                }
                var data = ent.Source_Sub_Type.Where(x => (x.Source_Sub_Type_Name_English.ToLower() == model.Source_Sub_Type_Name_English.ToLower() && x.Source_Sub_Type_Name_Nepali == model.Source_Sub_Type_Name_Nepali) &&x.Source_Id==model.Source_Id && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो स्रोत उपप्रकार पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {                        
                        if (pro.InsertSourceSubType(model))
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
            SourceSubTypeSetupViewModel model = new SourceSubTypeSetupViewModel();
            model = pro.GetSourceSubType(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(SourceSubTypeSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                if(model.Source_Sub_Type_Name_Nepali==null || model.Source_Sub_Type_Name_Nepali=="")
                {
                    model.Source_Sub_Type_Name_Nepali = ent.Source_Setup.Where(x => x.Source_Id == model.Source_Id).FirstOrDefault().Source_Name_Nepali;
                }
                var data = ent.Source_Sub_Type.Where(x => (x.Source_Sub_Type_Name_English.ToLower() == model.Source_Sub_Type_Name_English.ToLower() && x.Source_Sub_Type_Name_Nepali == model.Source_Sub_Type_Name_Nepali) && x.Source_Id == model.Source_Id && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो स्रोत उपप्रकार पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.UpdateSourceSubType(model))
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
            if (pro.DeleteSourceSubType(id))
            {
                TempData["SuccessMsg"] = "सफल भयो";
            }
            else
            {
                TempData["Msg"] = "असफल भयो ";
            }
            return RedirectToAction("Index");
        }


        public ActionResult GetNewSourceName(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<SelectListItem> SourceList = new List<SelectListItem>();
                var collection = ent.Source_Setup.Where(x => x.Source_Id == id);
                foreach (var item in collection)
                {
                    SourceList.Add(new SelectListItem { Text = item.Source_Name_Nepali, Value = item.Source_Id.ToString() });
                }
                var ddlSelectOptionList = SourceList;
                return Json(ddlSelectOptionList, JsonRequestBehavior.AllowGet);
            }
        }

       public ActionResult AddSubsource(int sourceid)
        {
            SourceSubTypeSetupViewModel model = new SourceSubTypeSetupViewModel();
            model.Source_Id = sourceid;

            // var lstsampleDropdown = Utility.CommonUtility.GetDropDownList<Loan_Grant>("Name_Nepali", "Loan_Grant_Id", ent.Loan_Grant.ToList() , "Sample5");
            // ViewBag.SampleDropdown = lstsampleDropdown;
            var lstsampleDropdown1 = Utility.CommonUtility.GetDropDownList<Source_Setup>("Source_Name_Nepali", "Source_Id", ent.Source_Setup.Where(x=>x.Status==true && x.DeletedDate==null).ToList(), "3");
           
            ViewBag.SampleDropdown2 = lstsampleDropdown1;
            return PartialView("AddSubSource",model);
        }
    }
}