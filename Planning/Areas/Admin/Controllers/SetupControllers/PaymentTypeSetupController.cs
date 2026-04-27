using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Planning.Areas.Admin.Providers.PaymentTypeProvider;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Controllers.PaymentTypeController
{
    [Authorize]
    public class PaymentTypeSetupController : Controller
    {
        // GET: Admin/PaymentTypeSetup
        PLANNINGEntities ent = new PLANNINGEntities();
        PaymentTypeSetupProvider pro = new PaymentTypeSetupProvider();

        public ActionResult Index()
        {
            PaymentTypeSetupViewModel model = new PaymentTypeSetupViewModel();
            model.PaymentTypeSetupViewModelList = pro.PaymentTypeSetupViewModelList();
            return View(model);
        }

        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(PaymentTypeSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Payment_Type_Setup.Where(x => x.Payment_Type_Name_Nepali==model.Payment_Type_Name_Nepali && x.Payment_Type_Name_English==model.Payment_Type_Name_English && x.DeletedDate == null).ToList();
                if (data.Count() > 0)
                {
                    TempData["Msg"] = "यो भुक्तानी पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.InsertPaymentTypeSetup(model))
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
            PaymentTypeSetupViewModel model = new PaymentTypeSetupViewModel();
            model = pro.GetPaymentTypeSetup(id);
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(PaymentTypeSetupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var data = ent.Payment_Type_Setup.Where(x => x.Payment_Type_Name_Nepali == model.Payment_Type_Name_Nepali && x.Payment_Type_Name_English == model.Payment_Type_Name_English && x.DeletedDate == null).ToList();
                if (data.Count() < 0)
                {
                    TempData["Msg"] = "यो भुक्तानी पहिलेनेे पेस भेेसकेकोछ ।";
                }
                else
                {
                    try
                    {
                        if (pro.UpdatePaymentTypeSetup(model))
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
            if (pro.DeletePaymentType(id))
            {
                TempData["SuccessMsg"] = "सफल भयो";
            }
            else
            {
                TempData["Msg"] = "असफल भयो ";
            }
            return RedirectToAction("Index");
        }
    }
}