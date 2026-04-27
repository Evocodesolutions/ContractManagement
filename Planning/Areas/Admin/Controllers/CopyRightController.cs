//using Planning.Areas.Admin.Models;
//using Planning.Planning.Entities;
//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Web;
//using System.Web.Mvc;

//namespace Planning.Areas.Admin.Controllers
//{
//    public class CopyRightController : Controller
//    {
//        // GET: Admin/CopyRight
//        [AllowAnonymous]
//        public ActionResult Index()
//        {
//            PLANNINGEntities ent = new PLANNINGEntities();
//            CopyRightViewModelscs model = new CopyRightViewModelscs();
//            model = (from i in ent.CopyRights
//                                                    select new CopyRightViewModelscs
//                                                    {
//                                                        id=i.id,
//                                                        Name = i.Name,
//                                                        Address = i.Address,
//                                                        Email = i.Email,
//                                                        phone = i.phone,
//                                                        AboutUs = i.AboutUs,
//                                                        FilePath = i.FilePath,
//                                                    }).FirstOrDefault();
//            return View(model);
           
//        }
//        [Authorize(Roles = "Support")]
//        public ActionResult Detail()
//        {
//            PLANNINGEntities ent = new PLANNINGEntities();
//            CopyRightViewModelscs model = new CopyRightViewModelscs();
//            model.CopyRightViewModelscsList = (from i in ent.CopyRights
//                     select new CopyRightViewModelscs
//                     {
//                         id = i.id,
//                         Name = i.Name,
//                         Address = i.Address,
//                         Email = i.Email,
//                         phone = i.phone,
//                         AboutUs = i.AboutUs,
//                         FilePath = i.FilePath,
//                     }).ToList();
//            return View(model);

//        }
//        [Authorize(Roles = "Support")]
//        public ActionResult Create()
//        {
//            CopyRightViewModelscs model = new CopyRightViewModelscs();
//            return View(model);
//        }

//        [Authorize(Roles = "Support")]
//        [HttpPost]
//        public ActionResult Create(CopyRightViewModelscs model, HttpPostedFileBase file)
//        {
//            if (ModelState.IsValid)
//            {
//                PLANNINGEntities ent = new PLANNINGEntities();
//                var imagePath = "/Documents/";
//                if (file != null)
//                {
//                    var fileName = Path.GetFileName(file.FileName);
//                    var path = Path.Combine(Server.MapPath(imagePath), fileName);
//                    file.SaveAs(path);
//                    model.FilePath = imagePath + file.FileName;
//                }
//                try
//                {
//                    var data = new CopyRight()
//                    {
//                        Name = model.Name,
//                        Address = model.Address,
//                        Email = model.Email,
//                        phone = model.phone,
//                        AboutUs = model.AboutUs,
//                        FilePath = model.FilePath,
//                        FileName=model.FileName
//                      //  CreatedBy = model.CreatedBy,
//                       // CreatedDate = DateTime.Now,
//                    };
//                    ent.CopyRights.Add(data);
//                    ent.SaveChanges();
//                }
//                catch (Exception e)
//                {
//                }
//            }
//            return RedirectToAction("Index");
//        }


//        [Authorize(Roles = "Support")]
//        public ActionResult Edit(int id)
//        {
//            PLANNINGEntities ent = new PLANNINGEntities();

//            CopyRightViewModelscs model = new CopyRightViewModelscs();
//            var data = ent.CopyRights.Where(x => x.id == id).SingleOrDefault();

//            model.id = data.id;
//            model.Name = data.Name;
//                      model.Address = data.Address;
//                      model.Email = data.Email;
//                      model.phone = data.phone;
//                      model.AboutUs = data.AboutUs;
//                      model.FilePath = data.FilePath;
//            model.FileName = model.FileName;
//            return View(model);
//        }
//        [Authorize(Roles = "Support")]
//        [HttpPost]
//        public ActionResult Edit(CopyRightViewModelscs model, HttpPostedFileBase file)
//        {
//            PLANNINGEntities ent = new PLANNINGEntities();
//            var imagePath = "/Documents/";
//            if (file != null)
//            {
//                var fileName = Path.GetFileName(file.FileName);
//                var path = Path.Combine(Server.MapPath(imagePath), fileName);
//                file.SaveAs(path);
//                model.FilePath = imagePath + file.FileName;
//            }

//            var data = ent.CopyRights.Where(x => x.id == model.id).SingleOrDefault();
//            data.Name = model.Name;
//            data.Address = model.Address;
//            data.Email = model.Email;
//            data.phone = model.phone;
//            data.AboutUs = model.AboutUs;
//          //  data.FilePath = model.FilePath;
//            if (model.FilePath == null)
//            {
//                data.FilePath = data.FilePath;
//            }
//            else
//            {
//                data.FilePath = model.FilePath;
//            }
//            ent.SaveChanges();
//            return RedirectToAction("Index");
//        }
//    }
//}