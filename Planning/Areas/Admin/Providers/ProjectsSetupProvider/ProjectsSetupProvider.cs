using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Areas.Admin.Models.ProjectsSetupViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Providers.ProjectsSetupProvider
{
    public class ProjectsSetupProvider
    {
        public ProjectsSetupViewModel GetProjectContractBasicInfoByPlanningEntryId(int PlanningEntryId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                ProjectsSetupViewModel model = new ProjectsSetupViewModel();
                var data = ent.Project_Contract_BasicInfo.Where(x => x.Planning_Entry_Id == PlanningEntryId).Select(x => new ProjectsSetupViewModel()
                {
                    Project_Contract_BasicInfo_Id = x.Project_Contract_BasicInfo_Id,
                    Planning_Entry_Id = x.Planning_Entry_Id,
                    Organization_Detail_Id = x.Organization_Detail_Id,
                    Contract_Type_Id = x.Contract_Type_Id,
                    Start_Date = x.Start_Date,
                    End_Date = x.End_Date,
                    Contract_Name_Nepali = x.Contract_Name_Nepali,
                    Contract_Name_English = x.Contract_Name_English,
                    Contract_Number = x.Contract_Number,
                    Status = x.Status ?? false,
                }).SingleOrDefault();
                return data;
            }
        }

        public ProjectsSetupViewModel GetProjectContractFinancialByPlanningEntryId(int PlanningEntryId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                ProjectsSetupViewModel model = new ProjectsSetupViewModel();
                var data = ent.Project_Contract_Financial.Where(x => x.Planning_Entry_Id == PlanningEntryId).Select(x => new ProjectsSetupViewModel()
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
        public ProjectsSetupViewModel GetProjectTechnicalByPlanningEntryId(int PlanningEntryId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                ProjectsSetupViewModel model = new ProjectsSetupViewModel();
                var data = ent.Project_Technical.Where(x => x.Planning_Entry_ID == PlanningEntryId).Select(x => new ProjectsSetupViewModel()
                {
                    Project_Technical_ID = x.Project_Technical_ID,
                    End_Date = x.EndDate,
                    Weightage = x.Weightage,
                    Quantity = x.Quantity,
                    Status = x.Status ?? false,
                }).SingleOrDefault();
                return data;
            }
        }

        public ProjectsSetupViewModel GetAllDetailsForContract(int PlanningEntryId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                ProjectsSetupViewModel model = new ProjectsSetupViewModel();
                var projectFinancial = ent.Project_Contract_Financial.Where(x => x.Planning_Entry_Id == PlanningEntryId).ToList();
                //var projectFinancial = ent.Project_Contract_Financial.Where(x => x.Planning_Entry_Id == PlanningEntryId).SingleOrDefault();
                var projectTechnical = ent.Project_Technical.Where(x => x.Planning_Entry_ID == PlanningEntryId).FirstOrDefault();
                var projectBasicInfo = ent.Project_Contract_BasicInfo.Where(x => x.Planning_Entry_Id == PlanningEntryId).FirstOrDefault();

                if (projectBasicInfo != null)
                {
                    model.Project_Contract_BasicInfo_Id = projectBasicInfo.Project_Contract_BasicInfo_Id;
                    model.Planning_Entry_Id = projectBasicInfo.Planning_Entry_Id;
                    model.Organization_Detail_Id = projectBasicInfo.Organization_Detail_Id;
                    model.Contract_Type_Id = projectBasicInfo.Contract_Type_Id;
                    model.Start_Date = projectBasicInfo.Start_Date;
                    model.End_Date = projectBasicInfo.End_Date;
                    model.Contract_Name_Nepali = projectBasicInfo.Contract_Name_Nepali;
                    model.Contract_Name_English = projectBasicInfo.Contract_Name_English;
                    model.Contract_Number = projectBasicInfo.Contract_Number;
                    model.Organization_representative_Name = projectBasicInfo.Organization_representative_Name;
                    model.Organization_representative_address = projectBasicInfo.Organization_representative_address;
                    model.Organization_Repesentative_Post = projectBasicInfo.Organization_Repesentative_Post;
                    model.Organization_ProjectExperience = projectBasicInfo.Organization_ProjectExperience;
                    model.Status = projectBasicInfo.Status ?? false;
                }

                if (projectFinancial != null)
                {
                    foreach(var item in projectFinancial)
                    {
                        model.Kista_Kram = item.Kista_Kram;
                        model.Kista_Rakam = item.Kista_Rakam;
                        model.Payment_Date = item.Payment_Date;
                        model.Peski_Bhuktani = item.Peski_Bhuktani;
                        model.Sarta = item.Sarta;
                        model.Remarks = item.Remarks;
                        model.Status = item.Status??false;
                        model.Planning_Entry_Id = item.Planning_Entry_Id;
                    }
                }

                //if (projectFinancial != null)
                //{
                //    model.Project_Contract_Financial_ID = projectFinancial.Project_Contract_Financial_ID;
                //    model.Payment_Type_Id = projectFinancial.Payment_Type_Id;
                //    model.PlanningEntryName = projectFinancial.Planning_Entry.Planning_Entry_Id.ToString();
                //    model.PaymentTypeName = projectFinancial.Payment_Type_Setup.Payment_Type_Name_Nepali;
                //    model.Amount_In_Figure = projectFinancial.Amount_In_Figure;
                //    model.Contract_Amount = projectFinancial.Contract_Amount;
                //    model.FinancialStatus = projectFinancial.Status ?? false;
                //}
                if (projectTechnical != null)
                {
                    model.Project_Technical_ID = projectTechnical.Project_Technical_ID;
                    model.EndDate = projectTechnical.EndDate;
                    model.Weightage = projectTechnical.Weightage;
                    model.Quantity = projectTechnical.Quantity;
                    model.TechnicalStatus = projectTechnical.Status ?? false;
                }
                var project_shrathaMemberDetail = ent.ProjectEntry_SharthaMemberDeatail.Where(x => x.PlaningEntry_Id == PlanningEntryId).FirstOrDefault();
                if (project_shrathaMemberDetail!=null)
                {
                    model.SharthaMember_id = project_shrathaMemberDetail.SharthaMember_id;

                    model.Shratha_id = project_shrathaMemberDetail.Shratha_id;
                    model.MniciaplityMemberPost = project_shrathaMemberDetail.MniciaplityMemberPost;
                    model.MniciaplityMemberName = project_shrathaMemberDetail.MniciaplityMemberName;
                    model.MniciaplitySignatureDate = project_shrathaMemberDetail.MniciaplitySignatureDate;
                    model.OrganiztionMemberPrrsidientName = project_shrathaMemberDetail.OrganiztionMemberPrrsidientName;
                    model.OrganizationSecretaryName = project_shrathaMemberDetail.OrganizationSecretaryName;
                    model.OrganizationSignatureDate = project_shrathaMemberDetail.OrganizationSignatureDate;
                    model.Organizationrohar = project_shrathaMemberDetail.Organizationrohar;
                }
                return model;
            }
        }

        public List<ProjectsSetupViewModel> PlanningEntrySourceList(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<ProjectsSetupViewModel> PlanningSourceApproval = ent.Planning_Source_Approval.Select(x => new ProjectsSetupViewModel()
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

        public List<ProjectsSetupViewModel> GetPlanningSource(int id, int id1)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                ProjectsSetupViewModel model = new ProjectsSetupViewModel();
                List<ProjectsSetupViewModel> List = (from p in ent.Planning_Entry
                                                     join pa in ent.Planning_Source_Approval on p.Planning_Entry_Id equals pa.Planning_Entry_Id into planningEntry
                                                     from pa in planningEntry.DefaultIfEmpty()
                                                     join b in ent.Budget_Entry on pa.Bausi_No equals b.BausiUpasirshikNo into budgetEntry
                                                     from b in budgetEntry.DefaultIfEmpty()
                                                     join be in ent.Budget_Entry_Source_Detail on b.Budget_Entry_Id equals be.Budget_Entry_Id into budgetEntrySource
                                                     from be in budgetEntrySource.DefaultIfEmpty()
                                                     where p.FiscalYearRecordId == b.Fiscal_Year_Record_Id
                                                     select new ProjectsSetupViewModel()
                                                     {
                                                         PlanningEntryId = p.Planning_Entry_Id,
                                                         FiscalYearRecordId = p.FiscalYearRecordId ?? 0,
                                                         PlanningSourceApprovalId = pa.Planning_Source_Approval_Id,
                                                         Budget_Entry_Id = b.Budget_Entry_Id,
                                                         Budget_Entry_Source_Detail_Id = be.Budget_Entry_Source_Detail_Id,
                                                         SourceId = be.Source_Id ?? 0,
                                                         Source_Sub_Type_Id = be.Source_Sub_Type_Id ?? 0,
                                                         SourceTypeId = be.Source_Type_Id ?? 0,
                                                         LoanGrantId = be.Loan_Grant_Id ?? 0,
                                                         DemandNoDemandId = be.Demand_NoDemand_Id ?? 0,
                                                         BausiNumber = b.BausiUpasirshikNo,
                                                         Sub_Budget_Id = b.Sub_Budget_Id ?? 0,
                                                         SubBudgetName = b.Sub_Budget_Setup.Budget_Sub_Id_Name_Nepali,
                                                     }).Where(x => x.PlanningEntryId == id && x.FiscalYearRecordId == id1).ToList();
                return List;
            }
        }

        public bool InsertProjectContractFinancial(ProjectsSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var objProjectContractFinancialEntry = ent.Project_Contract_Financial.Where(x => x.Planning_Entry_Id == model.Planning_Entry_Id).ToList();
                foreach (var item in objProjectContractFinancialEntry)
                {
                    ent.Project_Contract_Financial.Remove(item);
                    ent.SaveChanges();
                }

                foreach (var item in model.ProjectContractFinancialViewModelList1)
                {
                    var Project_Contract_FinancialEntity = new Project_Contract_Financial()
                    {
                        Planning_Entry_Id = model.Planning_Entry_Id,
                        Kista_Kram = item.Kista_Kram,
                        Kista_Rakam = item.Kista_Rakam,
                        Payment_Date = item.Payment_Date,
                        Peski_Bhuktani = item.Peski_Bhuktani,
                        Sarta = item.Sarta,
                        Remarks = item.Remarks,
                        Status = true,
                        CreatedBy = model.CreatedBy,
                        CreatedDate = DateTime.Now,
                    };
                    ent.Project_Contract_Financial.Add(Project_Contract_FinancialEntity);
                }
                foreach (var item in model.ProjectContractFinancialViewModelList2)
                {
                    var Project_Contract_FinancialEntity = new Project_Contract_Financial()
                    {
                        Planning_Entry_Id = model.Planning_Entry_Id,
                        Kista_Kram = item.Kista_Kram,
                        Kista_Rakam = item.Kista_Rakam,
                        Payment_Date = item.Payment_Date,
                        Peski_Bhuktani = item.Peski_Bhuktani,
                        Sarta = item.Sarta,
                        Remarks = item.Remarks,
                        Status = true,
                        CreatedBy = model.CreatedBy,
                        CreatedDate = DateTime.Now,
                    };
                    ent.Project_Contract_Financial.Add(Project_Contract_FinancialEntity);
                }
                foreach (var item in model.ProjectContractFinancialViewModelList3)
                {
                    var Project_Contract_FinancialEntity = new Project_Contract_Financial()
                    {
                        Planning_Entry_Id = model.Planning_Entry_Id,
                        Kista_Kram = item.Kista_Kram,
                        Kista_Rakam = item.Kista_Rakam,
                        Payment_Date = item.Payment_Date,
                        Peski_Bhuktani = item.Peski_Bhuktani,
                        Sarta = item.Sarta,
                        Remarks = item.Remarks,
                        Status = true,
                        CreatedBy = model.CreatedBy,
                        CreatedDate = DateTime.Now,
                    };
                    ent.Project_Contract_Financial.Add(Project_Contract_FinancialEntity);
                }
                //foreach (var item in model.ProjectContractFinancialViewModelList4)
                //{
                //    var Project_Contract_FinancialEntity = new Project_Contract_Financial()
                //    {
                //        Planning_Entry_Id = model.Planning_Entry_Id,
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
                //    ent.Project_Contract_Financial.Add(Project_Contract_FinancialEntity);
                //}



                //var objProjectContractFinancialEntry = ent.Project_Contract_Financial.Where(x => x.Planning_Entry_Id == model.Planning_Entry_Id).SingleOrDefault();

                //if (objProjectContractFinancialEntry != null)
                //{
                //    objProjectContractFinancialEntry.UpdatedBy = model.UpdatedBy;
                //    objProjectContractFinancialEntry.UpdatedDate = DateTime.Now;
                //    ent.Entry(objProjectContractFinancialEntry).State = System.Data.Entity.EntityState.Modified;
                //}

                //else
                //{
                //    //var Project_Contract_FinancialEntity = new Project_Contract_Financial()
                //    //{
                //    //    Planning_Entry_Id = model.Planning_Entry_Id,
                //    //    Payment_Type_Id = model.Payment_Type_Id,
                //    //    Amount_In_Figure = model.Amount_In_Figure,
                //    //    Contract_Amount = model.Contract_Amount,
                //    //    Status = true,
                //    //    CreatedBy = model.CreatedBy,
                //    //    CreatedDate = DateTime.Now,
                //    //};

                //    //working updated 2018-10-29
                //    //ent.Project_Contract_Financial.Add(Project_Contract_FinancialEntity);
                //    //foreach (var item in model.ProjectContractFinancialViewModelList)
                //    //{
                //    //    var Project_Contract_FinancialEntity = new Project_Contract_Financial()
                //    //    {
                //    //        Planning_Entry_Id = model.Planning_Entry_Id,
                //    //        Kista_Kram=item.Kista_Kram,
                //    //        Kista_Rakam= item.Kista_Rakam,
                //    //        Payment_Date= item.Payment_Date,
                //    //        Peski_Bhuktani= item.Peski_Bhuktani,
                //    //        Sarta= item.Sarta,
                //    //        Remarks= item.Remarks,
                //    //        Status = true,
                //    //        CreatedBy = model.CreatedBy,
                //    //        CreatedDate = DateTime.Now,
                //    //    };
                //    //    ent.Project_Contract_Financial.Add(Project_Contract_FinancialEntity);
                //    //}

                //    foreach (var item in model.ProjectContractFinancialViewModelList1)
                //    {
                //        var Project_Contract_FinancialEntity = new Project_Contract_Financial()
                //        {
                //            Planning_Entry_Id = model.Planning_Entry_Id,
                //            Kista_Kram = item.Kista_Kram,
                //            Kista_Rakam = item.Kista_Rakam,
                //            Payment_Date = item.Payment_Date,
                //            Peski_Bhuktani = item.Peski_Bhuktani,
                //            Sarta = item.Sarta,
                //            Remarks = item.Remarks,
                //            Status = true,
                //            CreatedBy = model.CreatedBy,
                //            CreatedDate = DateTime.Now,
                //        };
                //        ent.Project_Contract_Financial.Add(Project_Contract_FinancialEntity);
                //    }
                //    foreach (var item in model.ProjectContractFinancialViewModelList2)
                //    {
                //        var Project_Contract_FinancialEntity = new Project_Contract_Financial()
                //        {
                //            Planning_Entry_Id = model.Planning_Entry_Id,
                //            Kista_Kram = item.Kista_Kram,
                //            Kista_Rakam = item.Kista_Rakam,
                //            Payment_Date = item.Payment_Date,
                //            Peski_Bhuktani = item.Peski_Bhuktani,
                //            Sarta = item.Sarta,
                //            Remarks = item.Remarks,
                //            Status = true,
                //            CreatedBy = model.CreatedBy,
                //            CreatedDate = DateTime.Now,
                //        };
                //        ent.Project_Contract_Financial.Add(Project_Contract_FinancialEntity);
                //    }
                //    foreach (var item in model.ProjectContractFinancialViewModelList3)
                //    {
                //        var Project_Contract_FinancialEntity = new Project_Contract_Financial()
                //        {
                //            Planning_Entry_Id = model.Planning_Entry_Id,
                //            Kista_Kram = item.Kista_Kram,
                //            Kista_Rakam = item.Kista_Rakam,
                //            Payment_Date = item.Payment_Date,
                //            Peski_Bhuktani = item.Peski_Bhuktani,
                //            Sarta = item.Sarta,
                //            Remarks = item.Remarks,
                //            Status = true,
                //            CreatedBy = model.CreatedBy,
                //            CreatedDate = DateTime.Now,
                //        };
                //        ent.Project_Contract_Financial.Add(Project_Contract_FinancialEntity);
                //    }
                //    foreach (var item in model.ProjectContractFinancialViewModelList4)
                //    {
                //        var Project_Contract_FinancialEntity = new Project_Contract_Financial()
                //        {
                //            Planning_Entry_Id = model.Planning_Entry_Id,
                //            Kista_Kram = item.Kista_Kram,
                //            Kista_Rakam = item.Kista_Rakam,
                //            Payment_Date = item.Payment_Date,
                //            Peski_Bhuktani = item.Peski_Bhuktani,
                //            Sarta = item.Sarta,
                //            Remarks = item.Remarks,
                //            Status = true,
                //            CreatedBy = model.CreatedBy,
                //            CreatedDate = DateTime.Now,
                //        };
                //        ent.Project_Contract_Financial.Add(Project_Contract_FinancialEntity);
                //    }

                //}

                //var objPlanningSourceApprovalEntry = ent.Planning_Source_Approval.Where(x => x.Planning_Entry_Id == model.Planning_Entry_Id).ToList();

                //foreach (var source in objPlanningSourceApprovalEntry)
                //{
                //    foreach (var item in model.AllSourceList)
                //    {
                //        var objPlanningEntryContractFinancialSource = ent.Planning_Entry_Contract_Financial_Source_Detail.Where(x => x.Planning_Entry_Id == model.Planning_Entry_Id).ToList();
                //        if (objPlanningEntryContractFinancialSource != null)
                //        {
                //            foreach (var itemSource in objPlanningEntryContractFinancialSource)
                //            {
                //                ent.Planning_Entry_Contract_Financial_Source_Detail.Remove(itemSource);
                //                ent.SaveChanges();
                //            }
                //        }


                //        if (item.PlanningSourceApprovalId == source.Planning_Source_Approval_Id)
                //        {
                //            var PlanningEntryContractFinancialSourceDetailEntity = ent.Planning_Entry_Contract_Financial_Source_Detail.Where(x => x.Planning_Source_Approval_Id == item.PlanningSourceApprovalId).SingleOrDefault();
                //            if (PlanningEntryContractFinancialSourceDetailEntity != null)
                //            {
                //                PlanningEntryContractFinancialSourceDetailEntity.Planning_Entry_Id = item.Planning_Entry_Id;
                //                PlanningEntryContractFinancialSourceDetailEntity.Planning_Source_Approval_Id = item.PlanningSourceApprovalId;
                //                PlanningEntryContractFinancialSourceDetailEntity.Source_Type_Id = item.SourceTypeId;
                //                PlanningEntryContractFinancialSourceDetailEntity.Loan_Grant_Id = item.LoanGrantId;
                //                PlanningEntryContractFinancialSourceDetailEntity.Demand_NoDemand_Id = item.DemandNoDemandId;
                //                PlanningEntryContractFinancialSourceDetailEntity.Amount = item.Amount;
                //                PlanningEntryContractFinancialSourceDetailEntity.Status = true;
                //                PlanningEntryContractFinancialSourceDetailEntity.UpdatedBy = model.UpdatedBy;
                //                PlanningEntryContractFinancialSourceDetailEntity.UpdatedDate = DateTime.Now;
                //                ent.Entry(PlanningEntryContractFinancialSourceDetailEntity).State = System.Data.Entity.EntityState.Modified;
                //            }
                //            else
                //            {
                //                var PlanningEntryContractFinancialSourceEntity = new Planning_Entry_Contract_Financial_Source_Detail()
                //                {
                //                    Planning_Entry_Id = source.Planning_Entry_Id,
                //                    Planning_Source_Approval_Id = item.PlanningSourceApprovalId,
                //                    Source_Type_Id = item.SourceTypeId,
                //                    Loan_Grant_Id = item.LoanGrantId,
                //                    Demand_NoDemand_Id = item.DemandNoDemandId,
                //                    Budget_Sub_Id = item.Sub_Budget_Id,
                //                    Amount = item.Amount,
                //                    Status = true,
                //                    CreatedBy = model.CreatedBy,
                //                    CreatedDate = DateTime.Now,
                //                };
                //                ent.Planning_Entry_Contract_Financial_Source_Detail.Add(PlanningEntryContractFinancialSourceEntity);
                //            }
                //        }
                //    }
                //}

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


        public bool InsertPlaningEntryKarkati(ProjectsSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var objPlaningEntryKarkati = ent.PlaningEntry_karkat.Where(x => x.PlaningEntry_Id == model.Planning_Entry_Id).ToList();
                foreach (var item in objPlaningEntryKarkati)
                {
                    ent.PlaningEntry_karkat.Remove(item);
                    ent.SaveChanges();
                }

                foreach (var item in model.karkatiViewModelList)
                {
                    var Project_Contract_FinancialEntity = new PlaningEntry_karkat()
                    {
                        PlaningEntry_Id = model.Planning_Entry_Id,
                        PlaningEntry_karkat_Id=model.PlaningKarkati_id,
                        isActive = item.taxStatus,
                        status = item.taxStatus,
                        Karkati_id=item.Karkati_Id,
                        Remaining_Id=item.TaxRemainingAount,
                        TaxName=item.karkatiname,
                        tax_ableAmount=item.taxableamount,
                        tax_Amount=item.taxamount,
                        Tax_Percentage=item.Karkatipercntage
                        
                     
                    };
                    ent.PlaningEntry_karkat.Add(Project_Contract_FinancialEntity);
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


        public bool newInsertProjecttechnical(ProjectsSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var objProjectProjecttechnical = ent.Project_Technical.Where(x => x.Planning_Entry_ID == model.Planning_Entry_Id).ToList();
                foreach (var item in objProjectProjecttechnical)
                {
                    ent.Project_Technical.Remove(item);
                    ent.SaveChanges();
                }

                foreach (var item in model.NewProjectTechnicalKaryakramList)
                {
                    var objProject_Technical = new Project_Technical()
                    {
                        Planning_Entry_ID = model.Planning_Entry_Id??0,
                        Karyakram = item.KaryakramId,
                        type = item.Type,
                        EndDate =  item.EndDate,
                        
                        Quantity = item.Quantity,
                        Weightage=item.Weightage,
                       // Sarta = item.Sarta,
                        //re = item.Remarks,
                        Status = true,
                        CreatedBy = model.CreatedBy,
                        CreatedDate = DateTime.Now,
                    };
                    ent.Project_Technical.Add(objProject_Technical);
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

        public bool InsertProjectTechnical(ProjectsSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var objProjectContractTechnicalEntry = ent.Project_Technical.Where(x => x.Planning_Entry_ID == model.Planning_Entry_Id).SingleOrDefault();

                if (objProjectContractTechnicalEntry != null)
                {
                    objProjectContractTechnicalEntry.UpdatedBy = model.UpdatedBy;
                    objProjectContractTechnicalEntry.UpdatedDate = DateTime.Now;
                    ent.Entry(objProjectContractTechnicalEntry).State = System.Data.Entity.EntityState.Modified;
                }
                else
                {
                    var Project_TechnicalEntity = new Project_Technical()
                    {
                        Planning_Entry_ID = model.Planning_Entry_Id ?? 0,
                        Status = model.Status,
                        CreatedBy = model.CreatedBy,
                        CreatedDate = DateTime.Now
                    };
                    ent.Project_Technical.Add(Project_TechnicalEntity);
                }

                var objProjectTechnicalKaryakramEntry = ent.Project_Technical_Karyakram.Where(x => x.Planning_Entry_Id == model.Planning_Entry_Id).ToList();

                if (objProjectTechnicalKaryakramEntry.Count() > 0)
                {
                    foreach (var karyakram in objProjectTechnicalKaryakramEntry)
                    {
                        if (model.KaryakramList != null)
                        {
                            foreach (var item in model.KaryakramList)
                            {
                                if (item.KaryakramId == karyakram.Project_Technical_Karyakram_Id)
                                {
                                    var ProjectTechnicalKaryakramEntry = ent.Project_Technical_Karyakram.Where(x => x.Project_Technical_Karyakram_Id == item.KaryakramId).SingleOrDefault();
                                    ProjectTechnicalKaryakramEntry.Planning_Entry_Id = karyakram.Planning_Entry_Id;
                                    ProjectTechnicalKaryakramEntry.Karyakram = item.KaryakramId;
                                    ProjectTechnicalKaryakramEntry.Weightage = item.Weightage;
                                    ProjectTechnicalKaryakramEntry.Quantity = item.Quantity;
                                  //  ProjectTechnicalKaryakramEntry.EndDate = item.EndDate;
                                    ProjectTechnicalKaryakramEntry.Status = true;
                                    ProjectTechnicalKaryakramEntry.UpdatedBy = model.UpdatedBy;
                                    ProjectTechnicalKaryakramEntry.UpdatedDate = DateTime.Now;
                                    ent.Entry(ProjectTechnicalKaryakramEntry).State = System.Data.Entity.EntityState.Modified;
                                }
                            }
                        }
                        else
                        {
                            foreach (var item in model.ProjectTechnicalKaryakramList)
                            {
                                if (item.KaryakramId == karyakram.Project_Technical_Karyakram_Id)
                                {
                                    var ProjectTechnicalKaryakramEntry = ent.Project_Technical_Karyakram.Where(x => x.Project_Technical_Karyakram_Id == item.KaryakramId).SingleOrDefault();
                                    ProjectTechnicalKaryakramEntry.Planning_Entry_Id = karyakram.Planning_Entry_Id;
                                    ProjectTechnicalKaryakramEntry.Karyakram = item.KaryakramId;
                                    ProjectTechnicalKaryakramEntry.Weightage = item.Weightage;
                                    ProjectTechnicalKaryakramEntry.Quantity = item.Quantity;
                                  //  ProjectTechnicalKaryakramEntry.EndDate = item.EndDate;
                                    ProjectTechnicalKaryakramEntry.Status = true;
                                    ProjectTechnicalKaryakramEntry.UpdatedBy = model.UpdatedBy;
                                    ProjectTechnicalKaryakramEntry.UpdatedDate = DateTime.Now;
                                    ent.Entry(ProjectTechnicalKaryakramEntry).State = System.Data.Entity.EntityState.Modified;
                                }
                            }
                        }
                    }
                }
                else
                {
                    foreach (var item in model.KaryakramList)
                    {
                        var Project_Technical_KaryakramEntity = new Project_Technical_Karyakram()
                        {
                            Planning_Entry_Id = model.Planning_Entry_Id ?? 0,
                            Karyakram = item.KaryakramId,
                            Weightage = item.Weightage,
                            Quantity = item.Quantity,
                          ///  EndDate = item.EndDate,
                            Status = model.Status,
                            CreatedBy = model.CreatedBy,
                            CreatedDate = DateTime.Now
                        };
                        ent.Project_Technical_Karyakram.Add(Project_Technical_KaryakramEntity);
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

        ////Commented on 2018-11-12
        //public List<ProjectsSetupViewModel> KaryakramList()
        //{
        //    using (PLANNINGEntities ent = new PLANNINGEntities())
        //    {
        //        List<ProjectsSetupViewModel> Karyakram = ent.Karyakram_Setup.Select(x => new ProjectsSetupViewModel()
        //        {
        //            KaryakramId = x.Karyakram_Id,
        //            KaryakramName = x.Karyakram_Name_Nepali,
        //            DeletedDate = x.DeletedDate,
        //        }).Where(x => x.DeletedDate == null).ToList();
        //        return Karyakram;
        //    }
        //}

        //updated on 2018-11-12
        public List<ProjectsSetupViewModel> KaryakramList(int id, int id1)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<ProjectsSetupViewModel> Karyakram = ent.Planning_Entry.Select(x => new ProjectsSetupViewModel()
                {
                    PlanningEntryId=x.Planning_Entry_Id,
                    FiscalYearRecordId=x.FiscalYearRecordId??0,
                    KaryakramId = x.Karyakram_Id??0,
                    KaryakramName = x.Karyakram_Setup.Karyakram_Name_Nepali,
                    DeletedDate = x.DeletedDate,
                }).Where(x => x.DeletedDate == null && x.PlanningEntryId == id && x.FiscalYearRecordId == id1).ToList();
                return Karyakram;
            }
        }

        //addede projecttechnicalList

        public List<ProjectsSetupViewModel> projecttechnicalList(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<ProjectsSetupViewModel> list = ent.Project_Technical.Select(x => new ProjectsSetupViewModel()
                {
                    PlanningEntryId = x.Planning_Entry_ID,
                 //   FiscalYearRecordId = x.FiscalYearRecordId ?? 0,
                    KaryakramId = x.Karyakram ?? 0,
                    Weightage=x.Weightage,
                    Quantity=x.Quantity,
                    End_Date=x.EndDate,
                    Status=x.Status??true,
                  //  KaryakramName = x.Karyakram.Karyakram_Name_Nepali,
                    DeletedDate = x.DeletedDate,
                    Type=x.type,
                }).Where(x => x.DeletedDate == null && x.PlanningEntryId == id ).ToList();
                return list;
            }
        }

        ////Commented on 2018-11-12
        //public List<ProjectsSetupViewModel> ProjectTechnicalKaryakramList()
        //{
        //    using (PLANNINGEntities ent = new PLANNINGEntities())
        //    {
        //        List<ProjectsSetupViewModel> Karyakram = ent.Project_Technical_Karyakram.Select(x => new ProjectsSetupViewModel()
        //        {
        //            PlanningEntryId = x.Planning_Entry_Id ?? 0,
        //            KaryakramId = x.Karyakram ?? 0,
        //            DeletedDate = x.DeletedDate,
        //            Weightage = x.Weightage,
        //            Quantity = x.Quantity,
        //            EndDate = x.EndDate,
        //        }).Where(x => x.DeletedDate == null).ToList();
        //        return Karyakram;
        //    }
        //}

        //updated on 2018-11-12
        public List<ProjectsSetupViewModel> ProjectTechnicalKaryakramList(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<ProjectsSetupViewModel> Karyakram = ent.Project_Technical_Karyakram.Select(x => new ProjectsSetupViewModel()
                {
                    PlanningEntryId = x.Planning_Entry_Id ?? 0,
                    KaryakramId = x.Karyakram ?? 0,
                    DeletedDate = x.DeletedDate,
                    Weightage = x.Weightage,
                    Quantity = x.Quantity,
                   // EndDate = x.EndDate,
                    KaryakramName = (from a in ent.Karyakram_Setup where a.Karyakram_Id==x.Karyakram select a.Karyakram_Name_Nepali).FirstOrDefault(),
                }).Where(x => x.DeletedDate == null && x.PlanningEntryId == id).ToList();
                return Karyakram;
            }
        }
        //added
        public List<ProjectsSetupViewModel> newProjectTechnicalKaryakramList(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<ProjectsSetupViewModel> list = ent.Project_Technical.Select(x => new ProjectsSetupViewModel()
                {
                    PlanningEntryId = x.Planning_Entry_ID ,
                    KaryakramId = x.Karyakram ?? 0,
                    DeletedDate = x.DeletedDate,
                    Weightage = x.Weightage,
                    Quantity = x.Quantity,
                    EndDate = x.EndDate,
                    Type=x.type,
                    Status=x.Status??true,
                   // KaryakramName = (from a in ent.Karyakram_Setup where a.Karyakram_Id == x.Karyakram select a.Karyakram_Name_Nepali).FirstOrDefault(),
                }).Where(x => x.DeletedDate == null && x.PlanningEntryId == id).ToList();
                return list;
            }
        }

        public List<ProjectsSetupViewModel> karkatiList(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<ProjectsSetupViewModel> list = ent.Karkatis.Select(x => new ProjectsSetupViewModel()
                {
                    Karkati_Id=x.Karkati_tax_Id,
                    karkatiname = x.tax_name,
                    Karkatipercntage = x.tax_percentage,
                    taxableamount =x.tax_Amount ,
                  taxamount =x.tax_Amount,
                    
                  taxIsactive =x.isActive??false,
                  taxStatus=x.status??false,
                  DeletedDate=x.deleteddate

                    // KaryakramName = (from a in ent.Karyakram_Setup where a.Karyakram_Id == x.Karyakram select a.Karyakram_Name_Nepali).FirstOrDefault(),
                }).Where(x => x.DeletedDate == null ).ToList();
                foreach (var item in list)
                {
                    if (item.taxableamount == null)
                    {
                        item.taxableamount = "00";
                    }
                    if (item.Karkatipercntage == null)
                    {
                        item.Karkatipercntage = "00";
                    }
                    if (item.taxamount==null)
                    {
                        item.taxamount = "00";
                    }
                    var Engtaxableamount= Utility.CommonUtility.totalSourceAmountbyPlaningEntryid(id);

                    item.taxableamount = Utility.NepaliEnglishNumber.English_Nepali(Engtaxableamount);

                    var taxableamount = Convert.ToDecimal(Engtaxableamount);

                    var taxpercentage= Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(item.Karkatipercntage));
                    var engtax = Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(item.taxamount));
                    var nepkarkatipercentage = Utility.NepaliEnglishNumber.English_Nepali(item.Karkatipercntage);
                    item.kaarkatipercentagenepali = nepkarkatipercentage;
                    var taxamount = (taxpercentage / 100) * taxableamount;
                    item.taxamount = taxamount.ToString();
                    item.taxamountnepali = Utility.NepaliEnglishNumber.English_Nepali(item.taxamount);
                    item.taxableamounteng = Engtaxableamount;


                }
                
                return list;
            }
        }

        public List<ProjectsSetupViewModel> karkatiListByPlaningId(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<ProjectsSetupViewModel> list = ent.PlaningEntry_karkat.Select(x => new ProjectsSetupViewModel()
                {

                    karkatiname = x.TaxName,
                    Karkatipercntage = x.Tax_Percentage,
                    taxableamount = x.tax_ableAmount,
                    taxamount = x.tax_Amount,
                    taxIsactive = x.isActive ?? false,
                    taxStatus = x.status ?? false,
                    Planning_Entry_Id=x.PlaningEntry_Id,
                    Karkati_Id=x.Karkati_id??0
                    
                  //  DeletedDate = x.deleteddate

                    // KaryakramName = (from a in ent.Karyakram_Setup where a.Karyakram_Id == x.Karyakram select a.Karyakram_Name_Nepali).FirstOrDefault(),
                }).Where(x=>x.Planning_Entry_Id==id).ToList();


                foreach (var item in list)
                {
                    if (item.taxableamount == null)
                    {
                        item.taxableamount = "00";
                    }
                    if (item.Karkatipercntage == null)
                    {
                        item.Karkatipercntage = "00";
                    }
                    if (item.taxamount == null)
                    {
                        item.taxamount = "00";
                    }
                    var Engtaxableamount = Utility.CommonUtility.totalSourceAmountbyPlaningEntryid(item.Planning_Entry_Id??0);

                    item.taxableamount = Utility.NepaliEnglishNumber.English_Nepali(Engtaxableamount);

                    var taxableamount = Convert.ToDecimal(Engtaxableamount);

                    var taxpercentage = Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(item.Karkatipercntage));
                    var engtax = Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(item.taxamount));
                    var nepkarkatipercentage = Utility.NepaliEnglishNumber.English_Nepali(item.Karkatipercntage);
                    item.kaarkatipercentagenepali = nepkarkatipercentage;
                    var taxamount = (taxpercentage / 100) * taxableamount;
                    item.taxamount = taxamount.ToString();
                    item.taxamountnepali = Utility.NepaliEnglishNumber.English_Nepali(item.taxamount);
                    item.taxableamounteng = Engtaxableamount;


                }
                return list;
            }
        }

        //for additional source
        public List<ProjectsSetupViewModel> additionSsourceListByPlaningId(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<ProjectsSetupViewModel> list = ent.Project_Additional_source.Select(x => new ProjectsSetupViewModel()
                {
                    additional_SourceId = x.additional_SourceId,
                 AdditionalAmount=x.Amount,
                 AdditionnalTotaoAmount=x.TotaoAmount,
                 Planning_Entry_Id = x.PlaningEntry_id,
                   // Status = x.Status,
                }).Where(x => x.Planning_Entry_Id == id).ToList();
                return list;
            }
        }

        public Organization_Detail_SetUpViewModel GetOrganizationDetailsById(int id)
        {
            PLANNINGEntities ent = new PLANNINGEntities();
            Organization_Detail_SetUpViewModel model = new Organization_Detail_SetUpViewModel();
            model.Organization_Detail_SetUpViewModelList = (from x in ent.Organization_Detail_SetUp
                                                            where x.DeletedDate == null && x.Organization_Detail_Id == id
                                                            select new Organization_Detail_SetUpViewModel
                                                            {
                                                                Organization_Detail_Id = x.Organization_Detail_Id,
                                                                Organization_Type_Id = x.Organization_Type_Id,
                                                                Organizatin_Type_Name = x.Organiation_Type_Setup.Organiation_Type_Name_Nepali,
                                                                Status = true,
                                                                Organization_Name_English = x.Organization_Name_English,
                                                                Organization_Name_Nepali = x.Organization_Name_Nepali,
                                                                Organization_District_Id = x.Organization_District_Id,
                                                                Organization_State_Id = x.Organization_State_Id,
                                                                Organization_Municipality_Id = x.Organization_Municipality_Id,
                                                                Organization_Ward_Id = x.Organization_Type_Id,
                                                                Organization_Approved_Agency = x.Organization_Approved_Agency,
                                                                Registration_Date = x.Registration_Date,
                                                                Registration_Number = x.Registration_Number,
                                                                Contact_Person_Number = x.Contact_Person_Number,
                                                                Contact_Person_Name = x.Contact_Person_Name,
                                                                Contact_Person_Phone = x.Contact_Person_Phone,
                                                                Office_Email = x.Office_Email,
                                                                Office_Fax = x.Office_Fax,
                                                                Office_Pan_Number = x.Office_Pan_Number,
                                                                Office_Phone = x.Office_Phone,
                                                                WebAddress = x.WebAddress,
                                                                CreatedBy = x.CreatedBy,
                                                                UpDatedBy = x.UpDatedBy,
                                                                UpDatedDate = x.UpDatedDate,
                                                                CreatedDate = DateTime.Now,
                                                                DeletedBy = x.DeletedBy,
                                                                DeletedDate = x.DeletedDate
                                                            }).Where(x => x.DeletedDate == null).ToList();
            return model;
        }

        public List<ProjectsSetupViewModel> GetDataForBudgetSource(int fiscalYearRecordId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                ProjectsSetupViewModel model = new ProjectsSetupViewModel();
                List<ProjectsSetupViewModel> Result = (from a in ent.Budget_Entry
                                                       join b in ent.Budget_Entry_Source_Detail on a.Budget_Entry_Id equals b.Budget_Entry_Id
                                                       where a.Fiscal_Year_Record_Id == fiscalYearRecordId
                                                       select new ProjectsSetupViewModel
                                                       {
                                                           Budget_Entry_Id = a.Budget_Entry_Id,
                                                           FiscalYearRecordId = a.Fiscal_Year_Record_Id ?? 0,
                                                           Sub_Budget_Id = a.Sub_Budget_Id ?? 0,
                                                           SourceId = b.Source_Id ?? 0,
                                                           Source_Sub_Type_Id = b.Source_Sub_Type_Id ?? 0,
                                                           SourceTypeId = b.Source_Type_Id ?? 0,
                                                           LoanGrantId = b.Loan_Grant_Id ?? 0,
                                                           DemandNoDemandId = b.Demand_NoDemand_Id ?? 0,
                                                           Amount = b.Amount ?? 0
                                                       }).ToList();
                return Result;
            }
        }

        public List<ProjectsSetupViewModel> GetProjectContractFinancialSourceAmountList(int planningEntryId, int fiscalYearRecordId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                ProjectsSetupViewModel model = new ProjectsSetupViewModel();
                List<ProjectsSetupViewModel> Result = (from a in ent.Project_Contract_Financial
                                                       join b in ent.Planning_Source_Approval on a.Planning_Entry_Id equals b.Planning_Entry_Id
                                                       join c in ent.Planning_Entry on a.Planning_Entry_Id equals c.Planning_Entry_Id
                                                       join d in ent.Planning_Entry_Contract_Financial_Source_Detail on b.Planning_Source_Approval_Id equals d.Planning_Source_Approval_Id
                                                       select new ProjectsSetupViewModel
                                                       {
                                                           Planning_Entry_Id = c.Planning_Entry_Id,
                                                           FiscalYearRecordId = c.FiscalYearRecordId ?? 0,
                                                           Payment_Type_Id = a.Payment_Type_Id,
                                                           SourceTypeId = d.Source_Type_Id ?? 0,
                                                           LoanGrantId = d.Loan_Grant_Id ?? 0,
                                                           DemandNoDemandId = d.Demand_NoDemand_Id ?? 0,
                                                           Amount = d.Amount ?? 0,
                                                           Sub_Budget_Id = d.Budget_Sub_Id ?? 0,
                                                           PlanningSourceApprovalId = d.Planning_Source_Approval_Id ?? 0
                                                       }).Where(x => x.FiscalYearRecordId == fiscalYearRecordId && x.Planning_Entry_Id == planningEntryId).ToList();
                return Result;
            }
        }

        public List<ProjectsSetupViewModel> GetProjectContractFinancialListByPlanningEntryId(int planningEntryId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<ProjectsSetupViewModel> List = ent.Project_Contract_Financial.Where(x => x.Planning_Entry_Id == planningEntryId).Select(x => new ProjectsSetupViewModel()
                {
                    Project_Contract_Financial_ID=x.Project_Contract_Financial_ID,
                    Planning_Entry_Id = x.Planning_Entry_Id,
                    Kista_Kram=x.Kista_Kram,
                    Kista_Rakam=x.Kista_Rakam,
                    Payment_Date=x.Payment_Date,
                    Peski_Bhuktani=x.Peski_Bhuktani,
                    Sarta=x.Sarta,
                    Remarks=x.Remarks,
                    Status=x.Status??false,
                }).ToList();
                return List;
            }
        }

        public List<ProjectsSetupViewModel> GetOrganizationHeaderList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                ProjectsSetupViewModel model = new ProjectsSetupViewModel();
                List<ProjectsSetupViewModel> List = (from p in ent.Organization_Header_Setup
                                                         select new ProjectsSetupViewModel
                                                         {
                                                             Organization_Setup_Id = p.Organization_Setup_Id,
                                                             Organization_Name = p.Organization_Name,
                                                             Organization_Type = p.Organization_Type,
                                                             District_Name = p.District_Name,
                                                             State_Country = p.State_Country,
                                                         }).ToList();
                return List;
            }
        }
        //for shratha
        public bool InsertShrathaMemberDetail(ProjectsSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {

                var shrathaMember_SetupEntity = new ProjectEntry_SharthaMemberDeatail()
                {
                    SharthaMember_id = model.SharthaMember_id,
                   Shratha_id=model.Shratha_id,
                   PlaningEntry_Id=model.Planning_Entry_Id,
                   MniciaplityMemberName=model.MniciaplityMemberName,
                   MniciaplityMemberPost=model.MniciaplityMemberPost,
                   MniciaplitySignatureDate=model.MniciaplitySignatureDate,
                   OrganiztionMemberPrrsidientName=model.OrganiztionMemberPrrsidientName,
                   OrganizationSignatureDate=model.OrganizationSignatureDate,
                   OrganizationSecretaryName=model.OrganizationSecretaryName,
                   Organizationrohar=model.Organizationrohar
                };
                if (model.SharthaMember_id>0)
                {
                    ent.Entry(shrathaMember_SetupEntity).State = System.Data.Entity.EntityState.Modified;
                    ent.SaveChanges();
                    return true;
                }
                else
                {
                    ent.ProjectEntry_SharthaMemberDeatail.Add(shrathaMember_SetupEntity);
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
        public bool InsertAdditionalSource(ProjectsSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var objaddiitionalourceDetail = ent.Project_Additional_source.Where(x => x.PlaningEntry_id == model.Planning_Entry_Id).ToList();
                foreach (var item in objaddiitionalourceDetail)
                {
                    ent.Project_Additional_source.Remove(item);
                    ent.SaveChanges();
                }
                foreach (var item in model.ProjectEntry_Additional_SourceViewModelList)
                {
                    var additionasource = new Project_Additional_source()
                    {
                        additional_SourceId = item.additional_SourceId,
                      Amount=item.AdditionalAmount,
                        PlaningEntry_id =model.Planning_Entry_Id,
                      TotaoAmount=item.AdditionnalTotaoAmount
                    };
                    ent.Project_Additional_source.Add(additionasource);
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

        public bool VerifiedPlanning(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                ProjectsSetupViewModel model = new ProjectsSetupViewModel();
                var data = ent.Planning_Entry.Where(x => x.Planning_Entry_Id == id).FirstOrDefault();
                data.IsContractAwarded = true;
                data.ContractAwardedDate = DateTime.UtcNow;
                //data.KaryadeshDate = DateTime.UtcNow.ToShortDateString();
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
        //forkaryedesh approval
        public bool VerifiedKaryadehsOdPlanning(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                ProjectsSetupViewModel model = new ProjectsSetupViewModel();
                var data = ent.Planning_Entry.Where(x => x.Planning_Entry_Id == id).FirstOrDefault();
                data.isVerified = true;
                data.KaryadeshDate= DateTime.UtcNow.ToString("yyyy-MM-dd");
                //  data.ContractAwardedDate = DateTime.UtcNow;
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



        public ProjectsSetupViewModel GetReportByPlainingId(int PlanningEntryId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                ProjectsSetupViewModel model = new ProjectsSetupViewModel();
                //organizatioheader
                var organizationHeader = ent.Organization_Header_Setup.FirstOrDefault();
                if (organizationHeader!=null)
                {
                    model.Organization_Name = organizationHeader.Organization_Name;
                    model.Organization_Type = organizationHeader.Organization_Type;
                    model.District_Name = organizationHeader.District_Name;
                    model.State_Country = organizationHeader.State_Country;
                } 

                //ended
                var khracha = ent.Planning_Entry.Where(x => x.Planning_Entry_Id == PlanningEntryId).FirstOrDefault();
                if (khracha!=null)
                {
                    model.KhrachaId = khracha.KhrachaEntry_Id??0;
                    var khrachadetail = ent.Kharcha_Entry.Where(x => x.Kharcha_Entry_Id == model.KhrachaId).FirstOrDefault();
                    if (khrachadetail!=null)
                    {
                        model.PlaningEntTypess = khrachadetail.PlanningEntryType;
                        model.WardID = khrachadetail.ward??0;
                        model.WorkArea = khrachadetail.WorkAreaId??0;
                        model.palnning = khrachadetail.Planning_Id??0;
                        model.KaryakramId = khrachadetail.KaryekamId ??0;
                        model.KhrachaBudgectID = khrachadetail.BudgetId ?? 0;
                        model.KhrachaSubBudgectID = khrachadetail.SubBudgetId ?? 0;
                        model.Chalupungi = khrachadetail.Chalu_Punji??0;
                        model.PlaningEntTypess = khrachadetail.PlanningEntryType;
                        model.budgetId = khrachadetail.BudgetId ?? 0;
                        model.SubBudgetId = khrachadetail.SubBudgetId ?? 0;
                        if (model.PlaningEntTypess != "O")
                        {
                            var ward = ent.Planning_Entry_Ward_Detail.Where(x => x.Planning_Entry_Id == PlanningEntryId).FirstOrDefault();
                            if (ward != null)
                            {
                                model.ProjectEntry_WardlList = ent.Planning_Entry_Ward_Detail.Where(x => x.Planning_Entry_Id == PlanningEntryId).Select(x => new ProjectsSetupViewModel()
                                {
                                    WardID = x.Ward_Id ?? 0,
                                }).ToList();

                            }
                            else
                            {
                                model.ProjectEntry_WardlList = new List<ProjectsSetupViewModel>();
                            }
                        }
                        var khrachaSource = ent.Kharcha_Entry_Source_Detail.Where(x => x.Kharcha_Entry_Id == model.KhrachaId);
                        if (khrachaSource!=null)
                        {
                            model.KhrachaSourceList = ent.Kharcha_Entry_Source_Detail.Select(x => new ProjectsSetupViewModel()
                            {
                                KhrachaSourceID = x.Source_Id??0,
                                KhrachaSubSourceID = x.Source_Sub_Type_Id??0,
                                KhrachaSourcetype = x.Source_Type_Id??0,
                                KhrachaAmout = x.Amount,
                                KhrachaId=x.Kharcha_Entry_Id??0
                            }).Where(x => x.KhrachaId == model.KhrachaId).ToList();
                            if (model.KhrachaSourceList.Count<1)
                            {
                                model.KhrachaSourceList = new List<ProjectsSetupViewModel>();
                            }
                        }
                        var additionalsource = ent.Project_Additional_source.Where(x => x.PlaningEntry_id == PlanningEntryId).ToList();
                        model.ProjectEntry_Additional_SourceViewModelList = new List<ProjectsSetupViewModel>();
                        if (additionalsource.Count>0)
                        {
                            model.ProjectEntry_Additional_SourceViewModelList = ent.Project_Additional_source.Select(x => new ProjectsSetupViewModel()
                            {
                                additional_SourceId = x.additional_SourceId ?? 0,
                                Project_additional_source_Id = x.Project_additional_source_Id ,
                                AdditionalAmount = x.Amount ,
                                AdditionnalTotaoAmount = x.TotaoAmount,
                                AdditionalSourceStatus = x.Status ?? 0,
                                Planning_Entry_Id=x.PlaningEntry_id??0,
                                
                            }).Where(x => x.Planning_Entry_Id == PlanningEntryId).ToList();
                        }
                        else
                        {
                            model.ProjectEntry_Additional_SourceViewModelList = new List<ProjectsSetupViewModel>();
                        }


                    }
                    var planningEntryDetail = ent.Planning_Entry.Where(x => x.Planning_Entry_Id == PlanningEntryId).FirstOrDefault();
                    if (planningEntryDetail!=null)
                    {
                        model.PlanningEntryAnumanitAmount = planningEntryDetail.Planning_Estimated_Amount.ToString();
                        model.tipanni = planningEntryDetail.Remarks;
                        model.stateid = planningEntryDetail.State_Id??0;
                        model.districtid = planningEntryDetail.District_Id ?? 0;
                        model.miuncipality = planningEntryDetail.Municipality_Id??0;
                        model.Planning_Entry_Id = planningEntryDetail.Planning_Entry_Id;
                        model.isverified = planningEntryDetail.isVerified;
                        var group = ent.Planning_Entry_Beneficiaries_Detail.Where(x => x.Planning_Entry_Id == PlanningEntryId).ToList();
                        if (group.Count>0)
                        {
                            model.benificireslist= ent.Planning_Entry_Beneficiaries_Detail.Select(x => new ProjectsSetupViewModel()
                            {
                                GharDhuri = x.GharDhuri ?? 0,
                                TotalMale = x.TotalMale ?? 0,
                                TotalFemale = x.TotalFemale??0,
                                TotalPopulation = x.TotalPopulation ?? 0,
                                Planning_Entry_Id=x.Planning_Entry_Id,
                               Beneficiaries_Group_Id =x.Beneficiaries_Group_Id??0
                               
                                
                            }).Where(x => x.Planning_Entry_Id == PlanningEntryId).ToList();
                        }
                        else
                        {
                            model.benificireslist = new List<ProjectsSetupViewModel>();
                        }
                    }

                }
                var karkatiKolist = ent.PlaningEntry_karkat.Where(x => x.PlaningEntry_Id == PlanningEntryId).ToList();
                if (karkatiKolist.Count > 0)
                {

                    model.karkatiViewModelList = ent.PlaningEntry_karkat.Select(x => new ProjectsSetupViewModel()
                    {
                        Karkati_Id = x.Karkati_id ?? 0,
                        PlaningKarkati_id = x.PlaningEntry_karkat_Id ,
                        taxIsactive = x.isActive??false ,
                        taxStatus = x.status??false,
                        Planning_Entry_Id = x.PlaningEntry_Id,
                        taxamount = x.tax_Amount ,
                        taxableamount=x.tax_ableAmount,
                        Karkatipercntage=x.Tax_Percentage



                    }).Where(x => x.Planning_Entry_Id == PlanningEntryId  && x.taxStatus == true).ToList();
                }
                else
                {
                    model.karkatiViewModelList = new List<ProjectsSetupViewModel>();
                }

              
                var projectFinancial = ent.Project_Contract_Financial.Where(x => x.Planning_Entry_Id == PlanningEntryId).ToList();
                if (projectFinancial.Count>0)
                {
                    model.ProjectContractFinancialSourceAmountList =ent.Project_Contract_Financial.Select(x => new ProjectsSetupViewModel()
                    {
                        Kista_Kram = x.Kista_Kram,
                  Kista_Rakam = x.Kista_Rakam,
                    Payment_Date = x.Payment_Date,
                    Peski_Bhuktani = x.Peski_Bhuktani,
                    Sarta = x.Sarta,
                    
                    Remarks = x.Remarks,
                    Status = x.Status ?? false,
                    Planning_Entry_Id = x.Planning_Entry_Id,


                }).Where(x => x.Planning_Entry_Id == PlanningEntryId).ToList();
                }
                else
                {
                    model.ProjectContractFinancialSourceAmountList = new List<ProjectsSetupViewModel>();
                }

                //var projectFinancial = ent.Project_Contract_Financial.Where(x => x.Planning_Entry_Id == PlanningEntryId).SingleOrDefault();
                var projectTechnical = ent.Project_Technical.Where(x => x.Planning_Entry_ID == PlanningEntryId).FirstOrDefault();
                var projectBasicInfo = ent.Project_Contract_BasicInfo.Where(x => x.Planning_Entry_Id == PlanningEntryId).FirstOrDefault();
                if (projectBasicInfo != null)
                {
                    model.Project_Contract_BasicInfo_Id = projectBasicInfo.Project_Contract_BasicInfo_Id;
                    model.Planning_Entry_Id = projectBasicInfo.Planning_Entry_Id;
                    model.Organization_Detail_Id = projectBasicInfo.Organization_Detail_Id;
                    model.Contract_Type_Id = projectBasicInfo.Contract_Type_Id;
                    model.Start_Date = projectBasicInfo.Start_Date;
                    model.End_Date = projectBasicInfo.End_Date;
                    model.Contract_Name_Nepali = projectBasicInfo.Contract_Name_Nepali;
                    model.Contract_Name_English = projectBasicInfo.Contract_Name_English;
                    model.Contract_Number = projectBasicInfo.Contract_Number;
                    model.Organization_representative_Name = projectBasicInfo.Organization_representative_Name;
                    model.Organization_representative_address = projectBasicInfo.Organization_representative_address;
                    model.Organization_Repesentative_Post = projectBasicInfo.Organization_Repesentative_Post;
                    model.Organization_ProjectExperience = projectBasicInfo.Organization_ProjectExperience;
                    model.Status = projectBasicInfo.Status ?? false;


                    var organizationDetail = ent.Organization_Detail_SetUp.Where(x => x.Organization_Detail_Id == model.Organization_Detail_Id).FirstOrDefault();
                    if (organizationDetail != null)
                    {
                        model.objOrganization_Detail_SetUpViewModel = ent.Organization_Detail_SetUp.Where(x => x.Organization_Detail_Id == model.Organization_Detail_Id).Select(x => new Organization_Detail_SetUpViewModel2()
                        {
                            Organization_Detail_Id = x.Organization_Detail_Id,
                            Organization_Name_Nepali=x.Organization_Name_Nepali,
                            Organization_Type_Id=x.Organization_Type_Id,
                            Registration_Date=x.Registration_Date,
                            Absent_beneficiaries=x.Absent_beneficiaries,
                            Present_beneficiaries=x.PresentTotal.ToString(),
                            Organization_District_Id=x.Organization_District_Id,
                            Organization_State_Id=x.Organization_State_Id,
                            Organization_Ward_Id=x.Organization_Ward_Id,
                            
                            
                        }).FirstOrDefault();
                        model.objOrganization_Detail_SetUpViewModel.SadashyaSamitiList= ent.Organization_Upabhokta_Member_List.Where(x => x.Organization_Detail_Id == model.Organization_Detail_Id).Select(x => new Organization_Detail_SetUpViewModel2()
                        {
                           Organization_Upabhokta_Member_List_Id=x.Organization_Upabhokta_Member_List_Id,
                           Padadhikari_Name=x.Padadhikari_Name,
                           Gender=x.Gender,
                           Position=x.Position,
                           Father_Husband_Name=x.Father_Husband_Name,
                           Grand_Father_Name=x.Grand_Father_Name,
                           Mobile_No=x.Mobile_No,
                           Remarks=x.Remarks,
                            Organization_Detail_Id =x.Organization_Detail_Id??0,
                            Citizenship_No=x.Citizenship_No,
                            JariJilla=x.JariJilla,
                            JariMiti=x.JariMiti,
                            khataStatus=x.khataStatus
                            
                            
                        }).ToList();
                    }
                    else
                    {
                        model.objOrganization_Detail_SetUpViewModel.SadashyaSamitiList = new List<Organization_Detail_SetUpViewModel2>();

                    }

                }
                else
                {
                    model.objOrganization_Detail_SetUpViewModel.SadashyaSamitiList = new List<Organization_Detail_SetUpViewModel2>();

                }
                if (projectFinancial != null)
                {
                    foreach (var item in projectFinancial)
                    {
                        model.Kista_Kram = item.Kista_Kram;
                        model.Kista_Rakam = item.Kista_Rakam;
                        model.Payment_Date = item.Payment_Date;
                        model.Peski_Bhuktani = item.Peski_Bhuktani;
                        model.Sarta = item.Sarta;
                        model.Remarks = item.Remarks;
                        model.Status = item.Status ?? false;
                        model.Planning_Entry_Id = item.Planning_Entry_Id;
                    }
                }

                if (projectTechnical != null)
                {
                    model.Project_Technical_ID = projectTechnical.Project_Technical_ID;
                    model.EndDate = projectTechnical.EndDate;
                    model.Weightage = projectTechnical.Weightage;
                    model.Quantity = projectTechnical.Quantity;
                    model.TechnicalStatus = projectTechnical.Status ?? false;
                }
                var project_shrathaMemberDetail = ent.ProjectEntry_SharthaMemberDeatail.Where(x => x.PlaningEntry_Id == PlanningEntryId).FirstOrDefault();
                if (project_shrathaMemberDetail != null)
                {
                    model.SharthaMember_id = project_shrathaMemberDetail.SharthaMember_id;

                    model.Shratha_id = project_shrathaMemberDetail.Shratha_id;
                    model.MniciaplityMemberPost = project_shrathaMemberDetail.MniciaplityMemberPost;
                    model.MniciaplityMemberName = project_shrathaMemberDetail.MniciaplityMemberName;
                    model.MniciaplitySignatureDate = project_shrathaMemberDetail.MniciaplitySignatureDate;
                    model.OrganiztionMemberPrrsidientName = project_shrathaMemberDetail.OrganiztionMemberPrrsidientName;
                    model.OrganizationSecretaryName = project_shrathaMemberDetail.OrganizationSecretaryName;
                    model.OrganizationSignatureDate = project_shrathaMemberDetail.OrganizationSignatureDate;
                    model.Organizationrohar = project_shrathaMemberDetail.Organizationrohar;
                }

                var WastugartAnudanList = ent.Planning_Entry_WastugatAnudanDetails.Where(x => x.Planning_Entry_ID == PlanningEntryId).ToList();
                if (WastugartAnudanList != null)
                {
                    model.WastugatAnudanDetailsList = WastugartAnudanList.Select(x => new Planning_Entry_WastugatAnudanDetailsViewModel()
                    {
                        Id = x.Id,
                        WastugatDetails = x.WastugatDetails,
                        WastuName = x.WastuName,
                        Unit = x.Unit,
                        Planning_Entry_ID = x.Planning_Entry_ID,
                    }).ToList();
                }
                return model;
            }
        }

        public bool newInsertWastugatAnudanDetails(ProjectsSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                //var objProjectwastu = ent.Planning_Entry_WastugatAnudanDetails.Where(x => x.Planning_Entry_ID == model.Planning_Entry_Id).ToList();
                //foreach (var item in objProjectwastu)
                //{
                //    ent.Planning_Entry_WastugatAnudanDetails.Remove(item);
                //    ent.SaveChanges();
                //}

                foreach (var item in model.WastugatAnudanDetailsList)
                {
                    var data = ent.Planning_Entry_WastugatAnudanDetails.Where(x => x.Id == item.Id).FirstOrDefault();
                    if (data != null)
                    {
                        //data.Planning_Entry_ID = model.Planning_Entry_Id ?? 0;
                        data.WastugatDetails = item.WastugatDetails;
                        data.WastuName = item.WastuName;
                        data.Unit = item.Unit;

                        ent.Entry(data).State = System.Data.Entity.EntityState.Modified;
                    }
                    else
                    {
                        var obj = new Planning_Entry_WastugatAnudanDetails()
                        {
                            Planning_Entry_ID = model.Planning_Entry_Id ?? 0,
                            WastugatDetails = item.WastugatDetails,
                            WastuName = item.WastuName,
                            Unit = item.Unit,
                        };
                        ent.Planning_Entry_WastugatAnudanDetails.Add(obj);
                    }
                }
                int i = ent.SaveChanges();
                if (i > 0)
                    return true;
                else
                    return false;
            }
        }

        public List<Planning_Entry_WastugatAnudanDetailsViewModel> WastugatAnudanDetailsListByPlanningEntryId(int id)
        {
            using (PLANNINGEntities con = new PLANNINGEntities())
            {
                var data = con.Planning_Entry_WastugatAnudanDetails.Where(x => x.Planning_Entry_ID == id)
                    .Select(x => new Planning_Entry_WastugatAnudanDetailsViewModel()
                    {
                        Id = x.Id,
                        Planning_Entry_ID = x.Planning_Entry_ID,
                        WastugatDetails = x.WastugatDetails,
                        WastuName = x.WastuName,
                        Unit = x.Unit,
                    }).ToList();
                return data;
            }
        }




    }
}