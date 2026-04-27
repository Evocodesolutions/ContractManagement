using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class ProjectContractFinancialProvider
    {
        public bool InsertProjectContractFinancial(ProjectContractFinancialViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var Project_Contract_FinancialEntity = new Project_Contract_Financial()
                {
                    Planning_Entry_Id = model.Planning_Entry_Id,
                    Payment_Type_Id = model.Payment_Type_Id,
                    Amount_In_Figure = model.Amount_In_Figure,
                    Contract_Amount = model.Contract_Amount,
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                };
                ent.Project_Contract_Financial.Add(Project_Contract_FinancialEntity);


                if (model.AllSourceList != null)
                {
                    foreach (var item in model.AllSourceList)
                    {
                        var Planning_Source_ApprovalEntity = new Planning_Source_Approval()
                        {
                            Planning_Entry_Id = model.Planning_Entry_Id,
                            Source_Type_Id = item.SourceId,
                            Loan_Grant = item.LoanGrantId,
                            Demand_NoDemand = item.DemandNoDemandId,
                            Amount = item.Amount,
                            Status = true,
                            CreatedBy = model.CreatedBy,
                            CreatedDate = DateTime.Now,
                        };
                        ent.Planning_Source_Approval.Add(Planning_Source_ApprovalEntity);
                    }
                }

                int i = ent.SaveChanges();
                if (i > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        public List<ProjectContractFinancialViewModel> ProjectContractFinancialList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<ProjectContractFinancialViewModel> ProjectContractFinancial = ent.Project_Contract_Financial.Select(x => new ProjectContractFinancialViewModel()
                {
                    Project_Contract_Financial_ID = x.Project_Contract_Financial_ID,
                    Planning_Entry_Id = x.Planning_Entry_Id,
                    Payment_Type_Id = x.Payment_Type_Id,
                    PlanningEntryName = x.Planning_Entry.Planning_Entry_Id.ToString(),
                    PaymentTypeName = x.Payment_Type_Setup.Payment_Type_Name_Nepali,
                    Amount_In_Figure = x.Amount_In_Figure,
                    Contract_Amount = x.Contract_Amount,
                    Status = x.Status ?? false,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                }).Where(x => x.Status == true).ToList();
                return ProjectContractFinancial;
            }
        }

        public ProjectContractFinancialViewModel GetProjectContractFinancial(int ProjectContractFinancialId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                ProjectContractFinancialViewModel model = new ProjectContractFinancialViewModel();
                var data = ent.Project_Contract_Financial.Where(x => x.Project_Contract_Financial_ID == ProjectContractFinancialId).Select(x => new ProjectContractFinancialViewModel()
                {
                    Project_Contract_Financial_ID = x.Project_Contract_Financial_ID,
                    Planning_Entry_Id = x.Planning_Entry_Id,
                    Payment_Type_Id = x.Payment_Type_Id,
                    PlanningEntryName = x.Planning_Entry.Planning_Entry_Id.ToString(),
                    PaymentTypeName = x.Payment_Type_Setup.Payment_Type_Name_Nepali,
                    Amount_In_Figure = x.Amount_In_Figure,
                    Contract_Amount = x.Contract_Amount,
                    Status = x.Status ?? false,
                }).SingleOrDefault();
                return data;
            }
        }

        public bool UpdateProjectContractFinancial(ProjectContractFinancialViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Project_Contract_Financial.Where(x => x.Project_Contract_Financial_ID == model.Project_Contract_Financial_ID).SingleOrDefault();
                data.Project_Contract_Financial_ID = model.Project_Contract_Financial_ID;
                data.Planning_Entry_Id = model.Planning_Entry_Id;
                data.Payment_Type_Id = model.Payment_Type_Id;
                data.Amount_In_Figure = model.Amount_In_Figure;
                data.Contract_Amount = model.Contract_Amount;
                data.Status = model.Status;
                data.UpdatedBy = model.UpdatedBy;
                data.UpdatedDate = DateTime.Now;

                int i = ent.SaveChanges();
                if (i > 0)
                    return true;
                else
                    return false;
            }
        }

        public bool DeleteProjectContractFinancial(int ProjectContractFinancialId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                ProjectContractFinancialViewModel model = new ProjectContractFinancialViewModel();
                var data = ent.Project_Contract_Financial.Where(x => x.Project_Contract_Financial_ID == ProjectContractFinancialId).SingleOrDefault();
                data.Status = false;
                data.DeletedBy = model.DeletedBy;
                data.DeletedDate = DateTime.Now;
                int i = ent.SaveChanges();
                if (i > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        public List<ProjectContractFinancialViewModel> PlanningEntrySourceList(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<ProjectContractFinancialViewModel> PlanningSourceApproval = ent.Planning_Source_Approval.Select(x => new ProjectContractFinancialViewModel()
                {
                    PlanningSourceApprovalId = x.Planning_Source_Approval_Id,
                    PlanningEntryId = x.Planning_Entry_Id ?? 0,
                    SourceTypeId = x.Source_Type_Id ?? 0,
                    LoanGrantId = x.Loan_Grant ?? 0,
                    DemandNoDemandId = x.Demand_NoDemand ?? 0,
                    Amount = x.Amount ?? 0,
                }).Where(x => x.PlanningEntryId == id).ToList();
                return PlanningSourceApproval;
            }
        }

    }
}