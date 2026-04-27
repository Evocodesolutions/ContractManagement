using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Controllers.ContractManagementController
{
    public class PostController : Controller
    {
        // GET: Admin/Post
        public ActionResult Index()
        {
            using (var con = new PLANNINGEntities())
            {
                return View(con.Posts.ToList());
            }
        }

        public ActionResult Create(int id = 0)
        {
            using (var con = new PLANNINGEntities())
            {
                return View(con.Posts.FirstOrDefault(x => x.Id == id) ?? new Post());
            }
        }

        [HttpPost]
        public ActionResult Create(Post model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            using (var con = new PLANNINGEntities())
            {
                try
                {
                    var data = con.Posts.FirstOrDefault(x => x.Id == model.Id);
                    if (data != null)
                    {
                        data.Name = model.Name;
                        data.NameEng = model.NameEng;

                        con.Entry(data).State = System.Data.Entity.EntityState.Modified;
                    }
                    else
                    {
                        data = new Post()
                        {
                            Name = model.Name,
                            NameEng = model.NameEng,
                        };
                        con.Posts.Add(data);
                    }
                    con.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (Exception) { }
                return View(model);
            }
        }
    }
}