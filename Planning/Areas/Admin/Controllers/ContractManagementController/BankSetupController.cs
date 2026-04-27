using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Controllers.ContractManagementController
{
    public class BankSetupController : Controller
    {
        // GET: Admin/BankSetup
        public ActionResult Index()
        {
            using (var con = new PLANNINGEntities())
            {
                return View(con.Bank_Setup.ToList());
            }
        }

        public ActionResult Create(int id = 0)
        {
            using (var con = new PLANNINGEntities())
            {
                return View(con.Bank_Setup.FirstOrDefault(x => x.BankId == id) ?? new Bank_Setup());
            }
        }

        [HttpPost]
        public ActionResult Create(Bank_Setup model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            using (var con = new PLANNINGEntities())
            {
                try
                {
                    var data = con.Bank_Setup.FirstOrDefault(x => x.BankId == model.BankId);
                    if (data != null)
                    {
                        data.BankName = model.BankName;
                        data.BankLavel = model.BankLavel;
                        data.Status = true;

                        con.Entry(data).State = System.Data.Entity.EntityState.Modified;
                    }
                    else
                    {
                        data = new Bank_Setup()
                        {
                            BankName = model.BankName,
                            BankLavel = model.BankLavel,
                            Status = true,
                        };
                        con.Bank_Setup.Add(data);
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