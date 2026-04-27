using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.ContractManagementViewModel;

namespace Planning.Areas.Admin.Models
{
    public class ForChartVM
    {
        public int ChartType { get; set; }
        public string FieldName { get; set; }
        public decimal FieldValue { get; set; }
        public List<ForChartVM> ChartEntries { get; set; }
        public List <MilestoneViewModel> MilestoneList{ get; set; } = new List<MilestoneViewModel>();
        public List <ContractBhuktaniViewModel> BhuktaniViewModels { get; set; } = new  List<ContractBhuktaniViewModel> { };
        public List <BankGuaranteeViewModel> BankGuaranteeList { get; set; } = new  List<BankGuaranteeViewModel> { };

    }
}