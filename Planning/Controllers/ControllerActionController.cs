using Planning.Areas.Admin.Providers.RoleAuthProvider;
using Planning.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;

namespace Planning.Controllers
{
    public class ControllerActionController : Controller
    {
        readonly ControllerProviders cPro = new ControllerProviders();
        readonly ActionRecordsProvider aPro = new ActionRecordsProvider();
        // GET: ControllerAction
        public ActionResult Index()
        {
            Assembly assembly = Assembly.GetAssembly(typeof(MvcApplication));

            var controlleractionlist = assembly.GetTypes()
                    .Where(type => typeof(System.Web.Mvc.Controller).IsAssignableFrom(type))
                    .SelectMany(type => type.GetMethods(BindingFlags.Instance | BindingFlags.DeclaredOnly | BindingFlags.Public))
                    .Where(m => !m.GetCustomAttributes(typeof(System.Runtime.CompilerServices.CompilerGeneratedAttribute), true).Any())
                    .Select(x => new
                    {
                        Controller = x.DeclaringType.Name,
                        Action = x.Name,
                        ReturnType = x.ReturnType.Name,
                        Attributes = String.Join(",", x.GetCustomAttributes().Select(a => a.GetType().Name.Replace("Attribute", "")))
                    })
                    .OrderBy(x => x.Controller).ThenBy(x => x.Action).ToList();

            //--Save Controller or Action -----------------------------------
            var controllerlist = controlleractionlist.GroupBy(x => x.Controller).Select(x => x.ToList()).ToList();
            foreach (var controllerData in controllerlist)
            {
                var cId = 0;
                var controllerName = (controllerData.FirstOrDefault().Controller).Replace("Controller", "");
                if (!cPro.CheckControllerAlreadyPresent(controllerName))
                {
                    cId = cPro.AutoInsertControllerRecords(controllerName);
                }
                else
                {
                    cId = cPro.GetControllerIdByName(controllerName);
                }
                foreach (var item in controllerData)
                {
                    if (controllerName == item.Controller.Replace("Controller", ""))
                    {
                        var actionName = item.Action;
                        if (!aPro.CheckActionAlreadyPresent(cId, actionName))
                        {
                            var ststus = aPro.AutoInsertActionRecords(cId, actionName);
                        }
                    }
                }
                //--End Action
            }
            //--End Controller-------------------------------------------

            //--Generate View Records Data------------------------------------
            var list = new List<ControllerActionName>();
            foreach (var item in controlleractionlist)
            {
                list.Add(new ControllerActionName()
                {
                    Controller = item.Controller,
                    Action = item.Action,
                    Attributes = item.Attributes,
                    ReturnType = item.ReturnType
                });
            }
            return View(list);
        }

    }

}