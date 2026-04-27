using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Planning.Entities;
using Planning.Areas.Admin.Models.PaymentRecordViewModel;

namespace Planning.Areas.Admin.Providers.PaymentRecordProvider
{
    public class PaymentRecordProvider
    {

        public List<PaymentRecordViewModel> PaymentRecordList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<PaymentRecordViewModel> Payment = (from p in ent.Payment_Record
                                                        select new PaymentRecordViewModel
                                                        {
                                                            Payment_Record_Id = p.Payment_Record_Id,
                                                            Fiscal_Year_Record_Id = p.Fiscal_Year_Record_Id,
                                                            FiscalYear = p.FiscalYearRecord.Title,
                                                            Planning_Entry_Id = p.Planning_Entry_Id,
                                                            Organization_Detail_Id = p.Organization_Detail_Id,
                                                            OrganizationName = p.Organization_Detail_SetUp.Organization_Name_Nepali,
                                                            Payment_Type_Id = p.Payment_Type_Id,
                                                            PaymentType = p.Payment_Type_Setup.Payment_Type_Name_Nepali,
                                                            Budget_Sub_Id = p.Budget_Sub_Id,
                                                            SubBudget = p.Sub_Budget_Setup.Budget_Sub_Id_Name_Nepali,
                                                            Status = p.Status,
                                                            DeletedDate = p.DeletedDate,
                                                        }).ToList();
                return Payment;
            }
        }


        public List<PaymentRecordViewModel> GetSourceListFromSubBudgetType(int fiscalYearId, int subBudgetId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                PaymentRecordViewModel model = new PaymentRecordViewModel();
                List<PaymentRecordViewModel> List = (from p in ent.Planning_Entry
                                                     join pa in ent.Planning_Source_Approval on p.Planning_Entry_Id equals pa.Planning_Entry_Id into planningEntry
                                                     from pa in planningEntry.DefaultIfEmpty()
                                                     join b in ent.Budget_Entry on pa.Bausi_No equals b.BausiUpasirshikNo into budgetEntry
                                                     from b in budgetEntry.DefaultIfEmpty()
                                                     join be in ent.Budget_Entry_Source_Detail on b.Budget_Entry_Id equals be.Budget_Entry_Id into budgetEntrySource
                                                     from be in budgetEntrySource.DefaultIfEmpty()
                                                     where p.FiscalYearRecordId == b.Fiscal_Year_Record_Id
                                                     select new PaymentRecordViewModel()
                                                     {
                                                         Planning_Entry_Id = p.Planning_Entry_Id,
                                                         Fiscal_Year_Record_Id = p.FiscalYearRecordId ?? 0,
                                                         Source_Id = be.Source_Id ?? 0,
                                                         Budget_Sub_Id = b.Sub_Budget_Id,
                                                         Source_Sub_Type_Id = be.Source_Sub_Type_Id ?? 0,
                                                         Source_Type_Id = be.Source_Type_Id ?? 0,
                                                         Loan_Grant_Id = be.Loan_Grant_Id ?? 0,
                                                         Demand_NoDemand_Id = be.Demand_NoDemand_Id ?? 0,
                                                     }).Where(x => x.Budget_Sub_Id == subBudgetId && x.Fiscal_Year_Record_Id == fiscalYearId).ToList();
                return List;
            }
        }


        public bool InsertPaymentRecord(PaymentRecordViewModel model)
        {
            int paymentRecordId = 0;
            
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var objPayment_Record_Source_DetaillEntry = ent.Payment_Record_Source_Detail.ToList();
                foreach (var item in objPayment_Record_Source_DetaillEntry)
                {
                    ent.Payment_Record_Source_Detail.Remove(item);
                    ent.SaveChanges();
                }

                var objPayment_RecordEntry = ent.Payment_Record.ToList();
                foreach (var item in objPayment_RecordEntry)
                {
                    ent.Payment_Record.Remove(item);
                    ent.SaveChanges();
                }


                var Payment_RecordEntity = new Payment_Record()
                {
                    Fiscal_Year_Record_Id = model.Fiscal_Year_Record_Id,
                    Planning_Entry_Id = model.Planning_Entry_Id,
                    Organization_Detail_Id = model.Organization_Detail_Id,
                    Payment_Type_Id = model.Payment_Type_Id,
                    Budget_Sub_Id = model.Budget_Sub_Id,
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                };
                ent.Payment_Record.Add(Payment_RecordEntity);
                paymentRecordId = Payment_RecordEntity.Payment_Record_Id;

                //foreach (var item in model.PaymentSourceList)
                //{
                //    var Payment_Record_Source_DetailEntity = new Payment_Record_Source_Detail()
                //    {
                //        Payment_Record_Id = paymentRecordId,
                //        Kista_Kram = item.Kista_Kram,
                //        Kista_Rakam = item.Kista_Rakam,
                //        Payment_Date = item.Payment_Date,
                //        Peski_Bhuktani = item.Peski_Bhuktani,
                //        Sarta = item.Sarta,
                //        Remarks = item.Remarks,
                //        Status = true,
                //        CreatedBy = model.CreatedBy,
                //        CreatedDate = DateTime.Now,
                //    };
                //    ent.Payment_Record_Source_Detail.Add(Payment_Record_Source_DetailEntity);
                //}

                foreach (var item in model.PaymentSourceList)
                {
                    foreach (var a in item.ProjectContractFinancialViewModelList1)
                    {
                        var Payment_Record_Source_DetailEntity = new Payment_Record_Source_Detail()
                        {
                            Payment_Record_Id = paymentRecordId,
                            Kista_Kram = a.Kista_Kram,
                            Kista_Rakam = a.Kista_Rakam,
                            Payment_Date = a.Payment_Date,
                            Peski_Bhuktani = a.Peski_Bhuktani,
                            Sarta = a.Sarta,
                            Remarks = a.Remarks,
                            Status = true,
                            CreatedBy = model.CreatedBy,
                            CreatedDate = DateTime.Now,
                        };
                        ent.Payment_Record_Source_Detail.Add(Payment_Record_Source_DetailEntity);
                    }
                    foreach (var b in item.ProjectContractFinancialViewModelList2)
                    {
                        var Payment_Record_Source_DetailEntity = new Payment_Record_Source_Detail()
                        {
                            Payment_Record_Id = paymentRecordId,
                            Kista_Kram = b.Kista_Kram,
                            Kista_Rakam = b.Kista_Rakam,
                            Payment_Date = b.Payment_Date,
                            Peski_Bhuktani = b.Peski_Bhuktani,
                            Sarta = b.Sarta,
                            Remarks = b.Remarks,
                            Status = true,
                            CreatedBy = model.CreatedBy,
                            CreatedDate = DateTime.Now,
                        };
                        ent.Payment_Record_Source_Detail.Add(Payment_Record_Source_DetailEntity);
                    }
                    foreach (var c in item.ProjectContractFinancialViewModelList3)
                    {
                        var Payment_Record_Source_DetailEntity = new Payment_Record_Source_Detail()
                        {
                            Payment_Record_Id = paymentRecordId,
                            Kista_Kram = c.Kista_Kram,
                            Kista_Rakam = c.Kista_Rakam,
                            Payment_Date = c.Payment_Date,
                            Peski_Bhuktani = c.Peski_Bhuktani,
                            Sarta = c.Sarta,
                            Remarks = c.Remarks,
                            Status = true,
                            CreatedBy = model.CreatedBy,
                            CreatedDate = DateTime.Now,
                        };
                        ent.Payment_Record_Source_Detail.Add(Payment_Record_Source_DetailEntity);
                    }
                    foreach (var d in item.ProjectContractFinancialViewModelList4)
                    {
                        var Payment_Record_Source_DetailEntity = new Payment_Record_Source_Detail()
                        {
                            Payment_Record_Id = paymentRecordId,
                            Kista_Kram = d.Kista_Kram,
                            Kista_Rakam = d.Kista_Rakam,
                            Payment_Date = d.Payment_Date,
                            Peski_Bhuktani = d.Peski_Bhuktani,
                            Sarta = d.Sarta,
                            Remarks = d.Remarks,
                            Status = true,
                            CreatedBy = model.CreatedBy,
                            CreatedDate = DateTime.Now,
                        };
                        ent.Payment_Record_Source_Detail.Add(Payment_Record_Source_DetailEntity);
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

        public List<PaymentRecordViewModel> FinancialPaymentSource(int? fiscalYearRecordId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                PaymentRecordViewModel model = new PaymentRecordViewModel();
                List<PaymentRecordViewModel> Result = (from a in ent.Planning_Entry
                                                       join b in ent.Planning_Source_Approval on a.Planning_Entry_Id equals b.Planning_Entry_Id
                                                       join c in ent.Planning_Entry_Contract_Financial_Source_Detail on a.Planning_Entry_Id equals c.Planning_Entry_Id
                                                       where b.Sub_Budget_Id == c.Budget_Sub_Id
                                                       select new PaymentRecordViewModel
                                                       {
                                                           Planning_Entry_Id = a.Planning_Entry_Id,
                                                           Fiscal_Year_Record_Id = a.FiscalYearRecordId,
                                                           Budget_Sub_Id = b.Sub_Budget_Id,
                                                           Planning_Source_Approval_Id = c.Planning_Source_Approval_Id ?? 0,
                                                           Source_Type_Id = c.Source_Type_Id,
                                                           Loan_Grant_Id = c.Loan_Grant_Id,
                                                           Demand_NoDemand_Id = c.Demand_NoDemand_Id,
                                                           Payment_Amount = c.Amount
                                                       }).Where(x => x.Fiscal_Year_Record_Id == fiscalYearRecordId).ToList();
                return Result;

            }
        }

        public List<PaymentRecordViewModel> GetPaymentRecord(int PaymentRecordId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                PaymentRecordViewModel model = new PaymentRecordViewModel();
                List<PaymentRecordViewModel> List = (from p in ent.Payment_Record
                                                     where p.Payment_Record_Id == PaymentRecordId && p.DeletedDate == null
                                                     select new PaymentRecordViewModel()
                                                     {
                                                         Payment_Record_Id = p.Payment_Record_Id,
                                                         Fiscal_Year_Record_Id = p.Fiscal_Year_Record_Id,
                                                         Planning_Entry_Id = p.Planning_Entry_Id,
                                                         Organization_Detail_Id = p.Organization_Detail_Id,
                                                         Payment_Type_Id = p.Payment_Type_Id,
                                                         Budget_Sub_Id = p.Budget_Sub_Id,
                                                         Status = p.Status,
                                                     }).ToList();
                return List;
            }
        }

        public List<PaymentRecordViewModel> GetPaymentRecordSourceDetail(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<PaymentRecordViewModel> PaymentRecordSource = ent.Payment_Record_Source_Detail.Select(x => new PaymentRecordViewModel()
                {
                    Payment_Record_Source_Detail_Id = x.Payment_Record_Source_Detail_Id,
                    Payment_Record_Id = x.Payment_Record_Id ?? 0,
                    Source_Id = x.Source_Id,
                    Source_Sub_Type_Id = x.Source_Sub_Type_Id,
                    Source_Type_Id = x.Source_Type_Id,
                    Loan_Grant_Id = x.Loan_Grant_Id,
                    Demand_NoDemand_Id = x.Demand_NoDemand_Id,
                    Payment_Amount = x.Payment_Amount,
                    Status = x.Status,
                    DeletedDate = x.DeletedDate,
                }).Where(x => x.DeletedDate == null && x.Payment_Record_Id == id).ToList();
                return PaymentRecordSource;
            }
        }

        public List<PaymentRecordViewModel> GetProjectContractFinancialListByPlanningEntryId(int fiscalYearId, int subBudgetId,string PlanningEntryType, int orgId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                PaymentRecordViewModel model = new PaymentRecordViewModel();
                List<PaymentRecordViewModel> List = (from p in ent.Planning_Entry
                                                     join pa in ent.Planning_Source_Approval on p.Planning_Entry_Id equals pa.Planning_Entry_Id into planningEntry
                                                     from pa in planningEntry.DefaultIfEmpty()
                                                     join pb in ent.Project_Contract_BasicInfo on p.Planning_Entry_Id equals pb.Planning_Entry_Id into basicInfo
                                                     from pb in basicInfo.DefaultIfEmpty()
                                                     join pf in ent.Project_Contract_Financial on p.Planning_Entry_Id equals pf .Planning_Entry_Id into financialContract
                                                     from pf in financialContract.DefaultIfEmpty()
                                                     where p.FiscalYearRecordId == p.FiscalYearRecordId
                                                     select new PaymentRecordViewModel()
                                                     {
                                                         Planning_Entry_Id = p.Planning_Entry_Id,
                                                         Fiscal_Year_Record_Id = p.FiscalYearRecordId ?? 0,
                                                         Budget_Sub_Id=pa.Sub_Budget_Id,
                                                         Kista_Kram = pf.Kista_Kram,
                                                         Kista_Rakam = pf.Kista_Rakam,
                                                         Payment_Date = pf.Payment_Date,
                                                         Peski_Bhuktani = pf.Peski_Bhuktani,
                                                         Sarta = pf.Sarta,
                                                         Remarks = pf.Remarks,
                                                         Organization_Detail_Id = pb.Organization_Detail_Id,
                                                         Status = p.Status ?? false,
                                                         PlanningEntryType=p.PlanningEntryType,
                                                     }).Where(x => x.Budget_Sub_Id == subBudgetId && x.Fiscal_Year_Record_Id == fiscalYearId && x.PlanningEntryType== PlanningEntryType && x.Organization_Detail_Id == orgId).ToList();
                return List;
            }
        }

        




    }
}