using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Models.RoleAuthViewModel
{
    public class ControllerRecordsViewModel
    {
        public int ControllerId { get; set; }
        [Editable(false), Required]
        public string ControllerName { get; set; }
        public string ControllerNameNepali { get; set; }
        public string Description { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public string DeletedBy { get; set; }
    }

    public class ActionRecordsViewModel
    {
        public int ActionId { get; set; }
        [Editable(false), Required]
        public string ActionName { get; set; }
        public string ActionNameNepali { get; set; }
        public string Description { get; set; }
        public int ControllerId { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public string DeletedBy { get; set; }

        public ControllerRecordsViewModel ControllerRecords { get; set; }
    }

    public class ActionRoleRecordsViewModel
    {
        public ActionRoleRecordsViewModel()
        {
            ActionRoleBaseStatusList = new List<ActionRoleRecordsViewModel>();
        }

        public int Id { get; set; }
        [Required]
        public int Controller_Id { get; set; }
        public int Action_Id { get; set; }
        public string Role_Id { get; set; }
        public string Description { get; set; }
        public bool Status { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public string DeletedBy { get; set; }
        public int[] Action_MultiPle { get; set; }

        public List<ActionRoleRecordsViewModel> ActionRoleBaseStatusList { get; set; }

    }

}