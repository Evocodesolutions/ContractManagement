using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Planning.Areas.Admin.Models.OrganizationHeaderViewModel;

namespace Planning.Areas.Admin.Controllers
{
    [Authorize]
    public class OrganizationHeaderController : Controller
    {
        private readonly PLANNINGEntities ent = new PLANNINGEntities();

        public ActionResult Index()
        {
            OrganizationHeaderViewModel model = new OrganizationHeaderViewModel
            {
                OrganizationHeaderViewModelList = (from i in ent.Organization_Header_Setup
                                                   select new OrganizationHeaderViewModel
                                                   {
                                                       Organization_Setup_Id = i.Organization_Setup_Id,
                                                       Organization_Name = i.Organization_Name,
                                                       Organization_Type = i.Organization_Type,
                                                       District_Name = i.District_Name,
                                                       State_Country = i.State_Country,
                                                   }).ToList()
            };
            return View(model);
        }

        public ActionResult Create()
        {
            OrganizationHeaderViewModel model = new OrganizationHeaderViewModel();
            return View(model);
        }

        [HttpPost]
        public ActionResult Create(OrganizationHeaderViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if(ent.Organization_Header_Setup.Count()>0)
                    {
                        TempData["NagarpalikaAddEditMsg"] = "कार्य सफल भएन";
                        return RedirectToAction("Index");
                        throw new Exception();
                    }
                    var Organization_Header_SetupEntity = new Organization_Header_Setup()
                    {
                        Organization_Name = model.Organization_Name,
                        Organization_Type = model.Organization_Type,
                        District_Name = model.District_Name,
                        State_Country = model.State_Country,
                        CreatedBy = model.CreatedBy,
                        CreatedDate = DateTime.Now,
                    };
                    ent.Organization_Header_Setup.Add(Organization_Header_SetupEntity);
                    ent.SaveChanges();
                    TempData["NagarpalikaAddEditMsg"]="कार्य सफल भयो";
                }
                catch (Exception)
                {
                    TempData["NagarpalikaAddEditMsg"]="कार्य सफल भएन";
                }
            }
            return RedirectToAction("Index");
        }


        public JsonResult ajaxCreate()
        {
            OrganizationHeaderViewModel model = new OrganizationHeaderViewModel();
            return Json("");
        }

        [HttpPost]
        public JsonResult  ajaxCreate(OrganizationHeaderViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var Organization_Header_SetupEntity = new Organization_Header_Setup()
                    {
                        Organization_Name = model.Organization_Name,
                        Organization_Type = model.Organization_Type,
                        District_Name = model.District_Name,
                        State_Country = model.State_Country,
                        CreatedBy = model.CreatedBy,
                        CreatedDate = DateTime.Now,
                    };
                    ent.Organization_Header_Setup.Add(Organization_Header_SetupEntity);
                    ent.SaveChanges();
                }
                catch (Exception e)
                {
                    return Json("error", JsonRequestBehavior.AllowGet);
                }
            }
            return Json("1", JsonRequestBehavior.AllowGet);
        }

        public ActionResult Edit(int id)
        {
            OrganizationHeaderViewModel model = new OrganizationHeaderViewModel();
            var data = ent.Organization_Header_Setup.Where(x => x.Organization_Setup_Id == id).SingleOrDefault();
            model.Organization_Setup_Id = data.Organization_Setup_Id;
            model.Organization_Name = data.Organization_Name;
            model.Organization_Type = data.Organization_Type;
            model.District_Name = data.District_Name;
            model.State_Country = data.State_Country;
            return View(model);
        }

        [HttpPost]
        public ActionResult Edit(OrganizationHeaderViewModel model)
        {
            var data = ent.Organization_Header_Setup.Where(x => x.Organization_Setup_Id == model.Organization_Setup_Id).SingleOrDefault();
            data.Organization_Setup_Id = model.Organization_Setup_Id;
            data.Organization_Name = model.Organization_Name;
            data.Organization_Type = model.Organization_Type;
            data.District_Name = model.District_Name;
            data.State_Country = model.State_Country;
            ent.SaveChanges();
            TempData["NagarpalikaAddEditMsg"] = "कार्य सफल भयो";
            return RedirectToAction("Index");
        }
    }
}