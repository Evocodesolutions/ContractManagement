using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Planning.RoleBaseAuth
{
    public class DynamicRoleAuthorizeAttribute : AuthorizeAttribute
    {
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            base.OnAuthorization(filterContext);


            // Redirect to your "access denied" view here
            if (filterContext.Result is HttpUnauthorizedResult)
            {
                // System.Web.Security.FormsAuthentication.RedirectToLoginPage();
                filterContext.Result = new RedirectResult("~/Account/login");
            }
        }

        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            RoleProvider _rolesProvider = new RoleProvider();
            var controller = httpContext.Request.RequestContext
                .RouteData.GetRequiredString("controller");
            var action = httpContext.Request.RequestContext
                .RouteData.GetRequiredString("action");
            // feed the roles here
            Roles = string.Join(",", _rolesProvider.Get(controller, action));
            return base.AuthorizeCore(httpContext);
        }
    }

    public class RoleProvider
    {
        public string[] Get(string controller, string action)
        {
            // get your roles based on the controller and the action name 
            // wherever you want such as db
            // I hardcoded for the sake of simplicity 
            using (var con = new PLANNINGEntities())
            {
                var list = (from anr in con.AspNetRoles
                            join arr in con.Action_Roles_Records on anr.Id equals arr.Role_Id
                            join ar in con.Action_Records on arr.Action_Id equals ar.ActionId
                            join cr in con.Controller_Records on ar.ControllerId equals cr.ControllerId
                            where ar.ActionName == action && cr.ControllerName == controller
                            select anr.Name
                            ).ToArray();
                if (list.Count() > 0)
                {
                    return list;
                }
                else
                {
                    return new string[] { };
                }
            }
        }
    }
}