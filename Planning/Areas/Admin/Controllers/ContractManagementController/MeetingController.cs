using Planning.Areas.Admin.Models.ContractManagementViewModel;
using Planning.Areas.Admin.Models.NewSetupViewModel;
using Planning.Areas.Admin.Providers.ContractManagementProvider;
using Planning.Areas.Admin.Providers.NewSetupProvider;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Controllers.ContractManagementController
{
    public class MeetingController : Controller
    {
        PLANNINGEntities ent = new PLANNINGEntities();
        MeetingProvider pro = new MeetingProvider();

        public ActionResult MeetingIndex(int? Page)
        {

            MeetingViewModel model = new MeetingViewModel();
            model.MeetingList = pro.GetMeetingList();
            return View(model);
        }
        public ActionResult CreateMeeting(int? id)
        {
            MeetingViewModel model = new MeetingViewModel();
            if (id > 0)
            {
                model = pro.GetMeetingById(id ?? 0);
            }

            return View(model);
        }
        [HttpPost]
        public ActionResult CreateMeeting(MeetingViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            else
            {
                var i = pro.InsertUpdate(model);
                return RedirectToAction("MeetingIndex");
            }
        }

        public ActionResult Delete(int id)
        {
            var i = pro.Delete(id);
            if (i)
            {
                TempData["SuccessMsg"] = "Success";

            }
            else
            {
                TempData["SuccessMsg"] = "Delete Unsuccess";
            }
            return RedirectToAction("MeetingIndex");
        }

    }
}