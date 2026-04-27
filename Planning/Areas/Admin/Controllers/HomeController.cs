using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Planning.Areas.Admin.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;

using System.Threading.Tasks;
using Planning.Models;
using Microsoft.AspNet.Identity.Owin;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Areas.Admin.Providers.SetupProviders;
using System.Web.Helpers;
using Planning.Areas.Admin.Providers.PlanningEntryProvider;
using Planning.Planning.Entities;
using Planning.Areas.Admin.Models.PlaningEntryViewModel;
using Planning.Areas.Admin.Providers.AnuSuchiProvider;
using Planning.Areas.Admin.Models.AnuSuchiViewModel;
using Planning.RoleBaseAuth;
//using System.Web.Helpers;

namespace Planning.Areas.Admin.Controllers
{
    //[Authorize]
    //[DynamicRoleAuthorize]
    public class HomeController : Controller
    {
        private ApplicationSignInManager _signInManager;
        private ApplicationUserManager _userManager;
        AnumanitAayeSourceProvider pro = new AnumanitAayeSourceProvider();
        // GET: Admin/Home
        public ActionResult Index()
        {
            List<ForChartVM> model = new List<ForChartVM>();

            AnumanitAayeSourceViewModel Datalist = new AnumanitAayeSourceViewModel();
            Datalist.AnumanitAayeSourceViewModelList = pro.AnumanitAayeSourceList();
            foreach (var item in Datalist.AnumanitAayeSourceViewModelList)
            {
                ForChartVM add = new ForChartVM();
                add.ChartType = 1;
                add.FieldName = item.Source + " " + item.SourceSubType + " " + item.SourceType;
                add.FieldValue = item.Amount.HasValue ? item.Amount.Value : 0;
                model.Add(add);
            }
            return View(model);
        }
        public ActionResult Map()
        {

            return View();
        }
        public ActionResult Anusuchi1()
        {
            return View();
        }
        public ActionResult Anusuchi8()
        {
            return View();
        }


        public ActionResult TriyogaNagarpalika()
        {
            return View();
        }

        public ActionResult TriyogaSamjhauta()
        {
            return View();
        }

        public ActionResult Karyadesh()
        {
            TriyougaNagarpalikaViewModel model = new TriyougaNagarpalikaViewModel();

            return View(model);
        }

        [AllowAnonymous]
        public ActionResult ResetUserPassword(string userId, string UserName)
        {
            PasswordChangeViewModel model = new PasswordChangeViewModel();

            model.UserId = User.Identity.GetUserId().ToString();
            model.Email = User.Identity.GetUserName().ToString();
            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult ResetUserPassword(PasswordChangeViewModel model)
        {
            if (ModelState.IsValid)
            {
                UserManager<IdentityUser> userManager = new UserManager<IdentityUser>(new UserStore<IdentityUser>());
                if (userManager.HasPassword(model.UserId))
                {
                    userManager.RemovePassword(model.UserId);
                    userManager.AddPassword(model.UserId, model.confirmPassword);
                }
                TempData["PasswordResetMsg"] = "पासवर्ड सफलतापूर्वक रिसेट भएको छ । तपाईको पासवर्ड:" + model.confirmPassword‌‌;
                TempData["MessageValue"] = "1";

                return RedirectToAction("Index");
            }

            TempData["PasswordResetMsg"] = "प्रयोगकर्ताको विवरणहरू मिलेन। कृपया केहि मिनेटमा पुनः प्रयास गर्नुहोस् ।";
            TempData["MessageValue"] = "0";
            return RedirectToAction("Index");
        }

        [AllowAnonymous]
        public ActionResult CreateNewUser()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateNewUser(UsersCreatedByAdmin model)
        {
            if (ModelState.IsValid)
            {
                //var user = new ApplicationUser { UserName = model.Email, Email = model.Email, UserType = 2 };
                var user = new ApplicationUser { UserName = model.Email, Email = model.Email };
                var result = await UserManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    await SignInManager.SignInAsync(user, isPersistent: false, rememberBrowser: false);
                    return RedirectToAction("Index");
                }
                AddErrors(result);
            }
            return View(model);
        }
        public ApplicationUserManager UserManager
        {
            get
            {
                return _userManager ?? HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
            }
            private set
            {
                _userManager = value;
            }
        }
        public ApplicationSignInManager SignInManager
        {
            get
            {
                return _signInManager ?? HttpContext.GetOwinContext().Get<ApplicationSignInManager>();
            }
            private set
            {
                _signInManager = value;
            }
        }
        private void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error);
            }
        }


        #region chartstest
        public ActionResult bardigranforward()
        {
            List<ForChartVM> model = new List<ForChartVM>();

            PlanningEntryViewModel Datalist = new PlanningEntryViewModel();
            PlanningEntryProvider pro2 = new PlanningEntryProvider();
            PLANNINGEntities ent = new PLANNINGEntities();
            var activemun = ent.Municipality_Setup.Where(x => x.isActive == true).FirstOrDefault();
            var currentfiscalyearid = ent.FiscalYearRecords.Where(x => x.isActive == true).FirstOrDefault();
            if (currentfiscalyearid == null)
            {
                return null;
                // currentfiscalyearid.FiscalYearRecordId = 0;
            }
            if (activemun == null)
            {
                return null;
            }
            Datalist.WardSetupViewModelList = pro2.GetWardListFromMunicipalityId(activemun.Municipality_ID).WardSetupViewModelList;
            foreach (var item in Datalist.WardSetupViewModelList)
            {
                ForChartVM add = new ForChartVM();
                add.ChartType = 1;
                add.FieldName = item.Ward_Name_Nepali;
                AnuSuchiProvider pro3 = new AnuSuchiProvider();
                AnuSuchiViewModel mod = new AnuSuchiViewModel();
                List<AnuSuchiViewModel> List = (from k in ent.Kharcha_Entry
                                                join p in ent.Planning_Entry on k.Kharcha_Entry_Id equals p.KhrachaEntry_Id
                                                select new AnuSuchiViewModel
                                                {
                                                    wardid = k.ward ?? 0,
                                                    planningid = k.Planning_Id ?? 0,
                                                    KaryakramId = k.KaryekamId ?? 0,
                                                    KhrachaId = k.Kharcha_Entry_Id,
                                                    Fiscal_Year_Record_Id = k.Fiscal_Year_Record_Id ?? 0,
                                                    iscontractedAwarded = p.IsContractAwarded ?? false,
                                                    PlanningEntryType = k.PlanningEntryType
                                                }).Where(x => x.wardid == item.Ward_Id && x.iscontractedAwarded == true && x.PlanningEntryType == "O" && x.Fiscal_Year_Record_Id == currentfiscalyearid.FiscalYearRecordId).ToList();

                add.FieldValue = List.Count;
                model.Add(add);
            }
            return PartialView("_bardigranforward", model);
        }

        #endregion



        #region For new Navigations Setup 
        public ActionResult MasterSetupMenu()
        {
            List<ForChartVM> model = new List<ForChartVM>();

            AnumanitAayeSourceViewModel Datalist = new AnumanitAayeSourceViewModel();
            Datalist.AnumanitAayeSourceViewModelList = pro.AnumanitAayeSourceList();
            foreach (var item in Datalist.AnumanitAayeSourceViewModelList)
            {
                ForChartVM add = new ForChartVM();
                add.ChartType = 1;
                add.FieldName = item.Source + " " + item.SourceSubType + " " + item.SourceType;
                add.FieldValue = item.Amount.HasValue ? item.Amount.Value : 0;
                model.Add(add);
            }

            return View(model);

        }
        #endregion


        [AllowAnonymous]
        //public ActionResult ChangeUserRole(string userId)
        public async Task<ActionResult> ChangeUserRole(string id)
        {
            LoginViewModel model = new LoginViewModel();

            var user = await UserManager.FindByIdAsync(id);
            // var logins = user.Logins;
            var rolesForUser = await UserManager.GetRolesAsync(id);
            model.Userid = user.Id;
            model.Email = user.Email;
            model.Password = user.PasswordHash;
            model.RoleId = rolesForUser.FirstOrDefault();

            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        /// public ActionResult ChangeUserRole(LoginViewModel model)
        public async Task<ActionResult> ChangeUserRole(LoginViewModel model)
        {

            if (ModelState.IsValid)
            {
                UserManager<IdentityUser> userManager = new UserManager<IdentityUser>(new UserStore<IdentityUser>());
                var user = await UserManager.FindByIdAsync(model.Userid);
                if (user != null)
                {
                    var rolesForUser = await UserManager.GetRolesAsync(model.Userid);
                    UserManager.RemoveFromRoles(user.Id, rolesForUser.ToArray());
                    UserManager.AddToRole(user.Id, model.RoleId);
                    return RedirectToAction("UserLists", "Account", new { area = "" });
                }
            }


            return RedirectToAction("UserLists", "Account", new { area = "" });
        }

        public ActionResult PlanningInfo()
        {

            return PartialView("_PlannigInfo");
        }
        //added by Sandesh
        public ActionResult Users()
        {
            //NewUserRegisterViewModel model = new NewUserRegisterViewModel();
            //var result = pro.GetUserList();
            return View();
        }
        public ActionResult PartialUsers()
        {
            var result = pro.GetUserList();
            return PartialView("_Users", result);
        }
        public ActionResult PartialAdmins()
        {
            var result = pro.GetAdminList();
            return PartialView("_Admins", result);
        }

        [AllowAnonymous]
        public ActionResult NewUserRegister()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> NewUserRegister(NewUserRegisterViewModel model)
        {
            var errors = ModelState.Where(x => x.Value.Errors.Count > 0).Select(x => new { x.Key, x.Value.Errors }).ToArray();
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser { UserName = model.Email, Email = model.Email };

                var result = await UserManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    using (PLANNINGEntities ent = new PLANNINGEntities())
                    {
                        if (model.Role == "User")
                        {
                            var ward = new WardUser { User_Id = user.Id, Ward_No = model.Ward };
                            ent.WardUsers.Add(ward);
                            ent.SaveChanges();
                            await this.UserManager.AddToRoleAsync(user.Id, model.Role);
                        }
                        else
                        {
                            await this.UserManager.AddToRoleAsync(user.Id, model.Role);
                        }
                        if (ent.UserExtraInfoes.Any(x => x.PostId == model.PostId && x.IsActive == true))
                        {
                            foreach (var item in ent.UserExtraInfoes.Where(x => x.PostId == model.PostId && x.IsActive == true).ToList())
                            {
                                item.IsActive = false;
                                ent.Entry(item).State = System.Data.Entity.EntityState.Modified;
                                ent.SaveChanges();
                            }
                        }
                        var info = new UserExtraInfo()
                        {
                            Name = model.FullName,
                            Email = model.Email,
                            Code = model.Code,
                            PostId = model.PostId,
                            Address = model.Address,
                            NiyuktiMiti = model.NiyuktiMiti,
                            NiyuktiMitiEng = model.NiyuktiMitiEng,
                            PhoneNo = model.PhoneNo,
                            IsActive = true,
                        };
                        ent.UserExtraInfoes.Add(info);
                        ent.SaveChanges();
                    }

                    //await SignInManager.SignInAsync(user, isPersistent: false, rememberBrowser: false);
                    //await this.UserManager.AddToRoleAsync(user.Id, model.Role);
                    TempData["NewUser"] = "नयाँ प्रयोगकर्ता सफलतापूर्वक दर्ता भएको छ । ";
                    return RedirectToAction("Users");
                }
                else
                {
                    AddErrors(result);
                    TempData["NewUser"] = "केहि समस्या देखियो । कृपया केहि मिनेटमा पुनः प्रयास गर्नुहोस ।";
                    return View(model);
                }
            }
            else
            {
                TempData["NewUser"] = "केहि समस्या देखियो । कृपया केहो मिनेटमा पुनः प्रयास गर्नुहोस ।";
                return View(model);
            }
        }


        public ActionResult UpdateUser(string email)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var info = ent.UserExtraInfoes.Where(x => x.Email == email && x.IsActive)
                    .Select(x => new UpdateUserViewModel()
                    {
                        FullName = x.Name,
                        Email = x.Email,
                        Code = x.Code,
                        NiyuktiMiti = x.NiyuktiMiti,
                        PhoneNo = x.PhoneNo,
                        Address = x.Address,
                        NiyuktiMitiEng = x.NiyuktiMitiEng,
                        PostId = x.PostId,
                    }).FirstOrDefault();
                if (info != null)
                    return View(info);
            }
            return RedirectToAction("Users");
        }

        [HttpPost]
        public ActionResult UpdateUser(UpdateUserViewModel model)
        {
            if (ModelState.IsValid)
            {
                using (PLANNINGEntities ent = new PLANNINGEntities())
                {
                    var info = ent.UserExtraInfoes.FirstOrDefault(x => x.Email == model.Email);
                    if (info != null)
                    {
                        info.Name = model.FullName;
                        info.Email = model.Email;
                        info.Code = model.Code;
                        info.NiyuktiMiti = model.NiyuktiMiti;
                        info.PhoneNo = model.PhoneNo;
                        info.Address = model.Address;
                        info.NiyuktiMitiEng = model.NiyuktiMitiEng;
                        info.PostId = model.PostId;

                        ent.Entry(info).State = System.Data.Entity.EntityState.Modified;
                        ent.SaveChanges();

                        return RedirectToAction("Users");
                    }
                }
            }
            return View(model);
        }

    }
}