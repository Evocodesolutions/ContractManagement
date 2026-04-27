using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Controllers.ContractManagementController
{
    public class ThekkaTypeController : Controller
    {
        // GET: Admin/ThekkaType
        public ActionResult Index()
        {
            using (var con = new PLANNINGEntities())
            {
                return View(con.ThekkaTypes.ToList());
            }
        }

        public ActionResult Create(int? id)
        {
            using (var con = new PLANNINGEntities())
            {
                return View(con.ThekkaTypes.FirstOrDefault(x => x.Id == id) ?? new ThekkaType());
            }
        }

        [HttpPost]
        public ActionResult Create(ThekkaType model)
        {
            try
            {
                using (var con = new PLANNINGEntities())
                {
                    var data = con.ThekkaTypes.FirstOrDefault(x => x.Id == model.Id);
                    if (data != null)
                    {
                        data.Name = model.Name;
                        data.NameEng = model.NameEng;

                        con.Entry(data).State = System.Data.Entity.EntityState.Modified;
                    }
                    else
                    {
                        con.ThekkaTypes.Add(model);
                    }
                    con.SaveChanges();
                }
                return RedirectToAction("Index");
            }
            catch (Exception){}
            return View(model);
        }
    }
}