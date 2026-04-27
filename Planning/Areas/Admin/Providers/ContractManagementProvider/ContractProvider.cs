using System;
using System.Activities.Debugger;
using System.Collections.Generic;
using System.Data.Entity;
using System.Diagnostics.Contracts;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Security.Cryptography.X509Certificates;
using System.Web;
using System.Web.UI.WebControls;
using System.Windows;
using System.Windows.Shapes;
using System.Xml.Linq;
using Microsoft.AspNet.Identity;
using Planning.Areas.Admin.Models;
using Planning.Areas.Admin.Models.ContractManagementViewModel;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;
using Contract = Planning.Planning.Entities.Contract;

namespace Planning.Areas.Admin.Providers.ContractManagementProvider
{
    public class ContractProvider
    {
        public List<ContractViewModel> GetContractList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<ContractViewModel> obj_Contract = ent.Contracts
                    .OrderByDescending(x => x.Id)
                    .Select(x => new ContractViewModel()
                    {
                        Id = x.Id,
                        ProjectId = x.ProjectId,
                        BolpatraDate = x.BolpatraDate,
                        ContractAmt = x.ContractAmt,
                        ContractDate = x.ContractDate,
                        EstimatedAmount = x.EstimatedAmount,
                        PsAmount = x.PsAmount,
                        VAT = x.VAT,
                        WardId = x.WardId,
                        StateId = x.StateId,
                        DistrictId = x.DistrictId,
                        PalikaId = x.PalikaId,
                        Rahobar = x.Rahobar,
                        FiscalYearId = x.FiscalYearId,
                        ContractPerson = x.ContractPerson,
                        ThekkaNumber = x.ThekkaNumber,
                        ProjectName = ent.YojanaSetups.Where(y => y.Yojana_Id == x.ProjectId).Select(y => y.YojanaNameNepali).FirstOrDefault(),
                        ConIds = ent.ContractConsultants.Where(y => y.ContractId == x.Id).Select(y => y.ConsultantId).ToList(),
                        WardName = ent.Ward_Setup.Where(w => w.Ward_Id == x.WardId).Select(w => w.Ward_Name_Nepali).FirstOrDefault(),
                        StateName = ent.States.Where(z => z.StateId == x.StateId).Select(z => z.StateNameNep).FirstOrDefault(),
                        DistrictName = ent.Districts.Where(z => z.DistrictId == x.DistrictId).Select(z => z.DistrictNameNep).FirstOrDefault(),
                        PalikaName = ent.Palikas.Where(z => z.PalikaId == x.PalikaId).Select(z => z.PalikaNameNep).FirstOrDefault(),
                        IsCompleted = ent.ContractThapDates.Any(z => z.ContractId == x.Id && z.IsCompleted == true),
                        //ConsultantName = ent.ContractConsultants.Where(z => z.ConsultantId == x.Id)
                        //.Select(z => z.NameNep).ToList(), 
                        
                        //ConList = ent.Consultants.Where(z => z.Id == x.ContractConsultants.Select(a => a.ConsultantId).FirstOrDefault()).Select(z => new ConsultantViewModel()
                        //{
                        //    Name=z.NameNep,
                        //}).ToList(),
                        ConList = ent.ContractConsultants.Where(z => z.ContractId == x.Id).Select(z => new ConsultantViewModel()
                        {
                            Name=z.Consultant.NameNep,
                        }).ToList(),



                    //Bank_guarantee_List = ent.BankGuarantees.Where(y => y.Contract_Id == x.Id).Select(z => new BankGuaranteeViewModel()
                    //{
                    //    Id = z.Id,
                    //    Amount = z.Amount,
                    //    Bank_guarantee_Name = z.Bank_guarantee_Name,
                    //    Bank_Id = z.Bank_Id,
                    //    BGNumber = z.BGNumber,
                    //    BGType = z.BGType,
                    //    FromDate = z.FromDate,
                    //    ToDate = z.FromDate,
                    //    IssueDate = z.IssueDate,
                    //    FileUpload = z.FileUpload,
                    //    BankName = ent.Bank_Setup.Where(b => b.BankId == x.Id).Select(bn => bn.BankName).FirstOrDefault(),
                    //    BGTypeName = ent.BgTypes.Where(t => t.Id == x.Id).Select(bt => bt.BankGuaranteeType).FirstOrDefault(),
                    //}).ToList(),
                    MilestoneList = ent.Milestones.Where(m => m.id == x.Id).Select(m => new MilestoneViewModel()
                        {
                            Id = m.id,
                            Name = m.Name,
                            Discription = m.Discription,
                            DeliveryDate = m.DeliveryDate,
                            Remarks = m.Remarks,
                            FilePath = m.FilePath
                        }).ToList(),
                     
                    }).ToList();
                
                return obj_Contract ?? new List<ContractViewModel>();
            }
        }
        public ReportViewModel GetContractReportById(int? id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Contracts
                      .Where(xx => xx.Id == id)
                       .Select(c => new ReportViewModel()
                       {
                           ContractId = c.Id,
                           ProjectId = c.ProjectId,
                           BolpatraDate = c.BolpatraDate,
                           ContractAmt = c.ContractAmt,
                           ContractDate = c.ContractDate,
                           EstimatedAmount = c.EstimatedAmount,
                           WardId = c.WardId,
                           StateId = c.StateId,
                           DistrictId = c.DistrictId,
                           PalikaId = c.PalikaId,
                           Rahobar = c.Rahobar,
                           FiscalYearId = c.FiscalYearId,
                           ContractPerson = c.ContractPerson,
                           ThekkaNumber = c.ThekkaNumber,
                       }).FirstOrDefault() ?? new ReportViewModel();
                ////Consultant
                //data.ConsultantList = ent.Consultants.Where(ct => ct.Id == data.ConsultantId).Select(consult => new ConsultantViewModel()
                //{
                //    Id = consult.Id,
                //    Name = consult.NameNep,
                //    NameEng = consult.NameEng,
                //    ContactNumber = consult.ContactNumber,
                //    Email = consult.Email,
                //    MainPerson = consult.MainPerson,
                //    MainPersonPhoneNumber = consult.MainPersonPhoneNumber,
                //    MainPersonEmail = consult.MainPersonEmail,
                //    Address = consult.Address,
                //    Office_Pan_Number = consult.Office_Pan_Number,
                //    Registration_Number = consult.Registration_Number,
                //    Registration_Date = consult.Registration_Date,
                //    Office_Phone = consult.Office_Phone,
                //    VatEndDate = consult.VatEndDate,
                //    EjajatNumber = consult.EjajatNumber,
                //    EjajatType = consult.EjajatType,
                //    StateId = consult.StateId,
                //    DistrictId = consult.DistrictId,
                //    PalikaId = consult.PalikaId,
                //}).ToList() ?? new List<ConsultantViewModel>();
                //Milestone
                data.MilestoneList = ent.Milestones.Where(y => y.ContractId == id).Select(zi => new MilestoneViewModel()
                {
                    Id = zi.id,
                    Name = zi.Name,
                    Discription = zi.Discription,
                    DeliveryDate = zi.DeliveryDate,
                    Remarks = zi.Remarks,
                }).ToList() ?? new List<MilestoneViewModel>();
                //Insurance
                data.InsuranceList = ent.Insurances.Where(x => x.ContractId == id).Select(xi => new InsuranceViewModel()
                {
                    Id = xi.Id,
                    InsuranceName = xi.InsuranceName,
                    InsuranceAmount = xi.InsuranceAmount,
                    ValidFrom = xi.ValidFrom,
                    ValidTo = xi.ValidTo,
                    ContractId = xi.ContractId,
                    Amount = xi.Amount,
                    CompanyName = xi.CompanyName,
                    IssueDate = xi.IssueDate,
                    Status = true,
                }).ToList() ?? new List<InsuranceViewModel>();
                //Bhuktani
                data.ContractBhuktaniList = ent.ContractBhuktanis.Where(cb => cb.ContractId == id).Select(x => new ContractBhuktaniViewModel()
                {
                    //Contract_Bhuktani_Id = x.Contract_Bhuktani_Id,
                    //FiscalYearId = x.FiscalYearId,
                    //ContractId = x.ContractId,
                    //Bhuktani_Type = x.Bhuktani_Type,
                    //KulLagat = x.KulLagat,
                    //PalikaBiniyojit = x.PalikaBiniyojit,
                    //OtherSource = x.OtherSource,
                    //Contingency = x.Contingency,
                    //AgrimSulka = x.AgrimSulka,
                    //BahalKar = x.BahalKar,
                    //MarmatShmar = x.MarmatShmar,
                    //Katti_Rakam = x.Katti_Rakam,
                    //Dhuwani = x.Dhuwani,
                    //Royality = x.Royality,
                    //Peski = x.Peski,
                    //Parishramik = x.Parishramik,
                    //RemainingAmt = x.RemainingAmt,
                    //IsBhuktaniApproval = x.IsBhuktaniApproval,
                    //VAT = x.VAT,
                    //Status = true,
                    //Bhuktani_TypeName = ent.Payment_Type_Setup.Where(y => y.Payment_Type_Id == y.Payment_Type_Id).Select(y => y.Payment_Type_Name_Nepali).FirstOrDefault()
                }).ToList() ?? new List<ContractBhuktaniViewModel>();
                //Bank Gaurantee
                //data.BankGauranteeList = ent.BankGuarantees.Where(y => y.Contract_Id == id).Select(z => new BankGuaranteeViewModel()
                //{
                //    Id = z.Id,
                //    Amount = z.Amount,
                //    Bank_guarantee_Name = z.Bank_guarantee_Name,
                //    Bank_Id = z.Bank_Id,
                //    BGNumber = z.BGNumber,
                //    BGType = z.BGType,
                //    FromDate = z.FromDate,
                //    ToDate = z.FromDate,
                //    IssueDate = z.IssueDate,
                //    FileUpload = z.FileUpload,
                //    BankName = ent.Bank_Setup.Where(b => b.BankId == z.Bank_Id).Select(bn => bn.BankName).FirstOrDefault(),
                //    BGTypeName = ent.BgTypes.Where(t => t.Id == z.BGType).Select(bt => bt.BankGuaranteeType).FirstOrDefault(),
                //}).ToList() ?? new List<BankGuaranteeViewModel>();
                //Variaton
                //data.VariationList = ent.VariationDetails.Where(v => v.Id == id).Select(vs => new VariationViewModel()
                //{
                //    Id = vs.Id,
                //    FiscalYearId = vs.FiscalYearId,
                //    ContractId = vs.ContractId,
                //    VariationPercent = vs.VariationPercent,
                //    Amount = vs.Amount,
                //    VariationDate = vs.Date,
                //}).ToList() ?? new List<VariationViewModel>();
                return data;
            }
        }

        public ContractTab1ViewModel GetContractById(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Contracts.Where(x => x.Id == id)
                    .Select(x => new ContractTab1ViewModel()
                    {
                        Id = x.Id,
                        FiscalYearId = x.FiscalYearId,
                        ProjectId = x.ProjectId,
                        EstimatedAmount = x.EstimatedAmount,
                        ThekkaNumber = x.ThekkaNumber,
                        BolpatraDate = x.BolpatraDate,
                        ContractDate = x.ContractDate,
                        ContractAmt = x.ContractAmt,
                        ContractDataEng = x.ContractDataEng,
                        ContractPerson = x.ContractPerson,
                        Rahobar = x.Rahobar,
                        WardId = x.WardId,
                        StateId = x.StateId,
                        DistrictId = x.DistrictId,
                        PalikaId = x.PalikaId,
                        ProjectAddress = x.ProjectAddress,
                        SamjhautaNo = x.SamjhautaNo,
                        ProjectStartDate = x.ProjectStartDate,
                        ProjectStartDateEng = x.ProjectStartDateEng,
                        ProjectEndDate = x.ProjectEndDate,
                        ProjectEndDateEng = x.ProjectEndDateEng,
                        PsAmount = x.PsAmount,
                        VAT = x.VAT,
                        Employeer = x.Employeer,
                        Contractor = x.Contractor,
                        ThekkaTypeId = x.ThekkaTypeId,
                        ThekkaTypeName = x.ThekkaType.Name,
                        ConIds = ent.ContractConsultants.Where(z => z.ContractId == x.Id).Select(z => z.ConsultantId).ToList(),
                    }).FirstOrDefault();
                if (data != null)
                {
                    data.ContractEmployees = ent.ContractEmployees.Where(e => e.ContractId == data.Id)
                        .Select(e => new ContractEmployeeViewModel()
                        {
                            ContractId = e.ContractId,
                            TayargarneEmployeeId = e.TayargarneEmployeeId,
                            TayargarnePostId = e.TayargarnePostId,
                            JanchGarnePostId = e.JanchGarnePostId,
                            JanchGarneEmployeeId = e.JanchGarneEmployeeId,
                            PeshGarnePostId = e.PeshGarnePostId,
                            PeshGarneEmployeeId = e.PeshGarneEmployeeId,
                            SifarishGarneEmployeeId = e.SifarishGarneEmployeeId,
                            SifarishGarnePostId = e.SifarishGarnePostId,
                            SwikritGarneEmployeeId = e.SwikritGarneEmployeeId,
                            SwikritGarnePostId = e.SwikritGarnePostId,
                        }).FirstOrDefault() ?? new ContractEmployeeViewModel();
                }
                return data;
            }
        }

        public int InsertUpdateContract(ContractTab1ViewModel model)
        {
            int resId = 0;
            try
            {
                using (PLANNINGEntities ent = new PLANNINGEntities())
                {
                    model.ContractDataEng = /*string.IsNullOrWhiteSpace(model.ContractDate) ? null :*/ Utility.CommonUtility.GetEnglishDateFromNepali(model.ContractDate);
                    model.ProjectStartDateEng = /*string.IsNullOrWhiteSpace(model.ProjectStartDate) ? null :*/ Utility.CommonUtility.GetEnglishDateFromNepali(model.ProjectStartDate);
                    model.ProjectEndDateEng = /*string.IsNullOrWhiteSpace(model.ProjectEndDate) ? null :*/ Utility.CommonUtility.GetEnglishDateFromNepali(model.ProjectEndDate);
                    var data = ent.Contracts.FirstOrDefault(x => x.Id == model.Id);
                    if (data != null)
                    {
                        data.FiscalYearId = model.FiscalYearId;
                        data.ProjectId = model.ProjectId;
                        data.EstimatedAmount = model.EstimatedAmount;
                        data.ThekkaNumber = model.ThekkaNumber;
                        data.BolpatraDate = model.BolpatraDate;
                        data.ContractDate = model.ContractDate;
                        data.ContractAmt = model.ContractAmt;
                        data.ContractDataEng = model.ContractDataEng;
                        data.ContractPerson = model.ContractPerson;
                        data.Rahobar = model.Rahobar;
                        data.IsDeleted = false;
                        data.WardId = model.WardId;
                        data.StateId = model.StateId;
                        data.DistrictId = model.DistrictId;
                        data.PalikaId = model.PalikaId;
                        data.ProjectAddress = model.ProjectAddress;
                        data.SamjhautaNo = model.SamjhautaNo;
                        data.ProjectStartDate = model.ProjectStartDate;
                        data.ProjectStartDateEng = model.ProjectStartDateEng;
                        data.ProjectEndDate = model.ProjectEndDate;
                        data.ProjectEndDateEng = model.ProjectEndDateEng;
                        data.PsAmount = model.PsAmount;
                        data.VAT = model.VAT;
                        data.Employeer = model.Employeer;
                        data.Contractor = model.Contractor;
                        data.ThekkaTypeId = model.ThekkaTypeId;

                        ent.Entry(data).State = EntityState.Modified;
                        ent.SaveChanges();

                        if (model.ConIds.Count() > 0)
                        {
                            var eachData = ent.ContractConsultants.Where(x => x.ContractId == data.Id).ToList();
                            if (eachData != null)
                            {
                                foreach (var item in eachData)
                                {
                                    ent.ContractConsultants.Remove(item);
                                }
                            }
                            foreach (var item in model.ConIds)
                            {
                                var obj = new ContractConsultant()
                                {
                                    ContractId = data.Id,
                                    ConsultantId = item,
                                };
                                ent.ContractConsultants.Add(obj);
                                ent.SaveChanges();
                            }
                        }

                        if (model.ContractEmployees != null)
                        {
                            var emp = ent.ContractEmployees.FirstOrDefault(x => x.ContractId == data.Id);
                            if (emp != null)
                            {
                                emp.JanchGarneEmployeeId = model.ContractEmployees.JanchGarneEmployeeId;
                                emp.JanchGarnePostId = model.ContractEmployees.JanchGarnePostId;
                                emp.TayargarnePostId = model.ContractEmployees.TayargarnePostId;
                                emp.TayargarneEmployeeId = model.ContractEmployees.TayargarneEmployeeId;
                                emp.PeshGarnePostId = model.ContractEmployees.PeshGarnePostId;
                                emp.PeshGarneEmployeeId = model.ContractEmployees.PeshGarneEmployeeId;
                                emp.SifarishGarnePostId = model.ContractEmployees.SifarishGarnePostId;
                                emp.SifarishGarneEmployeeId = model.ContractEmployees.SifarishGarneEmployeeId;
                                emp.SwikritGarnePostId = model.ContractEmployees.SwikritGarnePostId;
                                emp.SwikritGarneEmployeeId = model.ContractEmployees.SwikritGarneEmployeeId;

                                ent.Entry(emp).State = EntityState.Modified;
                            }
                            else
                            {
                                emp = new ContractEmployee()
                                {
                                    ContractId = data.Id,
                                    JanchGarneEmployeeId = model.ContractEmployees.JanchGarneEmployeeId,
                                    JanchGarnePostId = model.ContractEmployees.JanchGarnePostId,
                                    TayargarnePostId = model.ContractEmployees.TayargarnePostId,
                                    TayargarneEmployeeId = model.ContractEmployees.TayargarneEmployeeId,
                                    PeshGarnePostId = model.ContractEmployees.PeshGarnePostId,
                                    PeshGarneEmployeeId = model.ContractEmployees.PeshGarneEmployeeId,
                                    SifarishGarnePostId = model.ContractEmployees.SifarishGarnePostId,
                                    SifarishGarneEmployeeId = model.ContractEmployees.SifarishGarneEmployeeId,
                                    SwikritGarnePostId = model.ContractEmployees.SwikritGarnePostId,
                                    SwikritGarneEmployeeId = model.ContractEmployees.SwikritGarneEmployeeId,
                                };
                                ent.ContractEmployees.Add(emp);
                            }
                            ent.SaveChanges();
                        }
                        return data.Id;
                    }
                    else
                    {
                        data = new Contract()
                        {
                            FiscalYearId = model.FiscalYearId,
                            ProjectId = model.ProjectId,
                            EstimatedAmount = model.EstimatedAmount,
                            ThekkaNumber = model.ThekkaNumber,
                            BolpatraDate = model.BolpatraDate,
                            ContractDate = model.ContractDate,
                            ContractAmt = model.ContractAmt,
                            ContractDataEng = model.ContractDataEng,
                            ContractPerson = model.ContractPerson,
                            Rahobar = model.Rahobar,
                            IsDeleted = false,
                            WardId = model.WardId,
                            StateId = model.StateId,
                            DistrictId = model.DistrictId,
                            PalikaId = model.PalikaId,
                            ProjectAddress = model.ProjectAddress,
                            SamjhautaNo = model.SamjhautaNo,
                            ProjectStartDate = model.ProjectStartDate,
                            ProjectStartDateEng = model.ProjectStartDateEng,
                            ProjectEndDate = model.ProjectEndDate,
                            ProjectEndDateEng = model.ProjectEndDateEng,
                            PsAmount = model.PsAmount,
                            VAT = model.VAT,
                            Employeer = model.Employeer,
                            Contractor = model.Employeer,
                            ThekkaTypeId = model.ThekkaTypeId,
                        };
                        ent.Contracts.Add(data);
                        ent.SaveChanges();
                        resId = data.Id;
                        if (model.ConIds.Count() > 0)
                        {
                            foreach (var item in model.ConIds)
                            {
                                var obj = new ContractConsultant()
                                {
                                    ContractId = data.Id,
                                    ConsultantId = item,
                                };
                                ent.ContractConsultants.Add(obj);
                                ent.SaveChanges();
                            }
                        }
                        if (model.ContractEmployees != null)
                        {
                            var emp = new ContractEmployee()
                            {
                                ContractId = data.Id,
                                JanchGarneEmployeeId = model.ContractEmployees.JanchGarneEmployeeId,
                                JanchGarnePostId = model.ContractEmployees.JanchGarnePostId,
                                TayargarnePostId = model.ContractEmployees.TayargarnePostId,
                                TayargarneEmployeeId = model.ContractEmployees.TayargarneEmployeeId,
                                PeshGarnePostId = model.ContractEmployees.PeshGarnePostId,
                                PeshGarneEmployeeId = model.ContractEmployees.PeshGarneEmployeeId,
                                SifarishGarnePostId = model.ContractEmployees.SifarishGarnePostId,
                                SifarishGarneEmployeeId = model.ContractEmployees.SifarishGarneEmployeeId,
                                SwikritGarnePostId = model.ContractEmployees.SwikritGarnePostId,
                                SwikritGarneEmployeeId = model.ContractEmployees.SwikritGarneEmployeeId,
                            };
                            ent.ContractEmployees.Add(emp);
                            ent.SaveChanges();
                        }
                    }
                    return resId;
                }
            }
            catch (Exception ex)
            {
                var aa = 0;
            }
            return resId;
        }

        public ContractBankViewModel GetContractBankUpdateData(int contractid)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = new ContractBankViewModel();
                //data.Bank_guarantee_List = ent.BankGuarantees.Where(x => x.Contract_Id == contractid)
                //    .Select(x => new BankGuaranteeViewModel()
                //    {
                //        Id = x.Id,
                //        Bank_Id = x.Bank_Id,
                //        Contract_Id = x.Contract_Id,
                //        BGType = x.BGType,
                //        Bank_guarantee_Name = x.Bank_guarantee_Name,
                //        Amount = x.Amount,
                //        FromDate = x.FromDate,
                //        ToDate = x.ToDate,
                //        IssueDate = x.IssueDate,
                //        BGNumber = x.BGNumber,
                //        Currency = x.Currency,
                //        FukwaDate = x.FukwaDate,
                //        FukwaAmount = x.FukwaAmount,
                //        FukwaDateEng = x.FukwaDateEng,
                //        Remarks = x.Remarks,
                //        MyadThapStartDate = x.MyadThapStartDate,
                //        MyadThapEndDate = x.MyadThapEndDate,
                //    }).ToList();
                return data;
            }
        }
        public bool InsertUpdateContractBank(ContractBankViewModel model)
        {
            //using (PLANNINGEntities ent = new PLANNINGEntities())
            //{
            //    try
            //    {
            //        foreach (var item in model.Bank_guarantee_List)
            //        {
            //            var data = ent.BankGuarantees.FirstOrDefault(x => x.Id == item.Id && x.Contract_Id == item.Contract_Id);
            //            if (data != null)
            //            {
            //                data.Bank_Id = item.Bank_Id;
            //                data.Contract_Id = item.Contract_Id;
            //                data.BGType = item.BGType;
            //                data.Bank_guarantee_Name = item.Bank_guarantee_Name;
            //                data.Amount = item.Amount;
            //                data.FromDate = item.FromDate;
            //                data.ToDate = item.ToDate;
            //                data.IssueDate = item.IssueDate;
            //                data.BGNumber = item.BGNumber;
            //                data.Currency = item.Currency;
            //                data.FukwaAmount = item.FukwaAmount;
            //                data.Remarks = item.Remarks;
            //                data.FukwaDate = item.FukwaDate;
            //                data.MyadThapStartDate = item.MyadThapStartDate;
            //                data.MyadThapEndDate = item.MyadThapEndDate;
            //                data.FileUpload = item.BankFile == null ? data.FileUpload : Utility.CommonUtility.GetUploadedImagePath(item.BankFile, "ContractBank").RelativePath;
            //                if (!string.IsNullOrWhiteSpace(item.FukwaDate))
            //                {
            //                    data.FukwaDateEng = Utility.CommonUtility.GetEnglishDateFromNepali(item.FukwaDate);
            //                }

            //                ent.Entry(data).State = EntityState.Modified;
            //            }
            //            else
            //            {
            //                data = new BankGuarantee()
            //                {
            //                    Bank_Id = item.Bank_Id,
            //                    Contract_Id = item.Contract_Id,
            //                    BGType = item.BGType,
            //                    Bank_guarantee_Name = item.Bank_guarantee_Name,
            //                    Amount = item.Amount,
            //                    FromDate = item.FromDate,
            //                    ToDate = item.ToDate,
            //                    IssueDate = item.IssueDate,
            //                    BGNumber = item.BGNumber,
            //                    Currency = item.Currency,
            //                    FukwaAmount = item.FukwaAmount,
            //                    Remarks = item.Remarks,
            //                    FukwaDate = item.FukwaDate,
            //                    MyadThapStartDate = item.MyadThapStartDate,
            //                    MyadThapEndDate = item.MyadThapEndDate,
            //                    FileUpload = Utility.CommonUtility.GetUploadedImagePath(item.BankFile, "ContractBank").RelativePath,
            //                };
            //                if (!string.IsNullOrWhiteSpace(item.FukwaDate))
            //                {
            //                    data.FukwaDateEng = Utility.CommonUtility.GetEnglishDateFromNepali(item.FukwaDate);
            //                }
            //                ent.BankGuarantees.Add(data);
            //            }
            //            ent.SaveChanges();
            //        }
            //        return true;
            //    }
            //    catch (Exception)
            //    {
            //        return false;
            //    }
            //}
            return false;
        }

        public ContractMilestoneViewModel GetContractMilestoneUpdateData(int contractId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = new ContractMilestoneViewModel();
                data.MilestoneList = ent.Milestones.Where(x => x.ContractId == contractId)
                    .Select(x => new MilestoneViewModel()
                    {
                        Id = x.id,
                        ContractId = x.ContractId,
                        Name = x.Name,
                        Discription = x.Discription,
                        DeliveryDate = x.DeliveryDate,
                        Remarks = x.Remarks,
                        FilePath = x.FilePath,
                    }).ToList();
                return data;
            }
        }
        public bool InsertUpdateContractMilestone(ContractMilestoneViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                try
                {
                    foreach (var item in model.MilestoneList)
                    {
                        var data = ent.Milestones.FirstOrDefault(x => x.id == item.Id && x.ContractId == item.ContractId);
                        if (data != null)
                        {
                            data.ContractId = item.ContractId;
                            data.Name = item.Name;
                            data.Remarks = item.Remarks;
                            data.DeliveryDate = item.DeliveryDate;
                            data.Discription = item.Discription;
                            data.FilePath = item.MileStoneFile == null ? data.FilePath : Utility.CommonUtility.GetUploadedImagePath(item.MileStoneFile, "ContractMileStone").RelativePath;

                            ent.Entry(data).State = EntityState.Modified;
                        }
                        else
                        {
                            data = new Milestone()
                            {
                                ContractId = item.ContractId,
                                Name = item.Name,
                                Remarks = item.Remarks,
                                DeliveryDate = item.DeliveryDate,
                                Discription = item.Discription,
                                FilePath = Utility.CommonUtility.GetUploadedImagePath(item.MileStoneFile, "ContractMileStone").RelativePath,
                            };
                            ent.Milestones.Add(data);
                        }
                        ent.SaveChanges();
                    }
                    return true;
                }
                catch (Exception)
                {
                    return false;
                }
            }
        }

        public bool InsertUpdate(ContractViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var i = 0;
                if (model.Id > 0)
                {
                    var data = ent.Contracts.Where(x => x.Id == model.Id).FirstOrDefault();
                    if (data != null)
                    {
                        data.Id = model.Id;
                        data.FiscalYearId = model.FiscalYearId;
                        data.ProjectId = model.ProjectId;
                        data.BolpatraDate = model.BolpatraDate;
                        data.ContractAmt = model.ContractAmt;
                        data.ContractDate = model.ContractDate;
                        data.EstimatedAmount = model.EstimatedAmount;
                        data.ContractPerson = model.ContractPerson;
                        data.Rahobar = model.Rahobar;
                        data.ThekkaNumber = model.ThekkaNumber;
                        data.StateId = model.StateId;
                        data.DistrictId = model.DistrictId;
                        data.PalikaId = model.PalikaId;
                        data.WardId = model.WardId;
                        ent.Entry(data).State = EntityState.Modified;
                        i = ent.SaveChanges();

                        if (model.ConIds.Count() > 0)
                        {

                            var eachData = ent.ContractConsultants.Where(x => x.ContractId == model.Id).ToList();
                            if (eachData != null)
                            {
                                foreach (var item in eachData)
                                {
                                    ent.ContractConsultants.Remove(item);
                                }
                            }
                            foreach (var item in model.ConIds)
                            {
                                var obj = new ContractConsultant()
                                {
                                    ContractId = model.Id,
                                    ConsultantId = item,
                                };
                                ent.ContractConsultants.Add(obj);
                                ent.SaveChanges();
                            }

                        }
                        //if (model.Bank_guarantee_List.Count > 0)
                        //{
                        //    if (model.Id > 0)
                        //    {
                        //        var oldData = ent.BankGuarantees.Where(x => x.Id == model.Id).ToList();
                        //        foreach (var item in oldData)
                        //        {
                        //            ent.BankGuarantees.Remove(item);

                        //        }
                        //    }
                        //    foreach (var item in model.Bank_guarantee_List)
                        //    {
                        //        var Bankdata = ent.BankGuarantees.Where(x => x.Contract_Id == item.Contract_Id).FirstOrDefault();
                        //        if (Bankdata != null)
                        //        {
                        //            Bankdata.Id = model.Id;
                        //            Bankdata.Contract_Id = item.Contract_Id;
                        //            Bankdata.Bank_guarantee_Name = item.Bank_guarantee_Name;
                        //            Bankdata.Bank_guarantee_Number = item.Bank_guarantee_Name;
                        //            Bankdata.BGType = item.BGType;
                        //            Bankdata.Bank_Id = item.Bank_Id;
                        //            Bankdata.IssueDate = item.IssueDate;
                        //            Bankdata.Amount = item.Amount;
                        //            Bankdata.ToDate = item.ToDate;
                        //            Bankdata.BGNumber = item.BGNumber;

                        //            ent.Entry(Bankdata).State = EntityState.Modified;
                        //            ent.SaveChanges();
                        //        }
                        //        else
                        //        {
                        //            var items = new BankGuarantee()
                        //            {
                        //                Id = model.Id,
                        //                Contract_Id = item.Id,
                        //                Bank_guarantee_Name = item.Bank_guarantee_Name,
                        //                Bank_guarantee_Number = item.Bank_guarantee_Name,
                        //                BGType = item.BGType,
                        //                Bank_Id = item.Bank_Id,
                        //                IssueDate = item.IssueDate,
                        //                Amount = item.Amount,
                        //                ToDate = item.ToDate,
                        //                BGNumber = item.BGNumber,

                        //            };
                        //            ent.BankGuarantees.Add(items);
                        //            ent.SaveChanges();

                        //        }
                        //    }
                        //}
                        if (model.MilestoneList.Count > 0)
                        {
                            if (model.Id > 0)
                            {
                                var oldData = ent.Milestones.Where(x => x.id == model.Id).ToList();
                                foreach (var item in oldData)
                                {
                                    ent.Milestones.Remove(item);

                                }
                            }


                            foreach (var item in model.MilestoneList)
                            {
                                var Milestonedata = ent.Milestones.Where(x => x.id == item.Id).FirstOrDefault();
                                if (Milestonedata != null)
                                {
                                    Milestonedata.id = model.Id;
                                    Milestonedata.ContractId = item.ContractId;
                                    Milestonedata.Name = item.Name;
                                    Milestonedata.Discription = item.Discription;
                                    Milestonedata.DeliveryDate = item.DeliveryDate;
                                    Milestonedata.Remarks = item.Remarks;
                                    Milestonedata.FilePath = item.FilePath;
                                    ent.Entry(Milestonedata).State = EntityState.Modified;
                                    ent.SaveChanges();
                                }
                                else
                                {
                                    var items = new Milestone()
                                    {
                                        id = model.Id,
                                        ContractId = item.Id,
                                        Name = item.Name,
                                        Discription = item.Discription,
                                        DeliveryDate = item.DeliveryDate,
                                        Remarks = item.Remarks,


                                    };

                                    ent.Milestones.Add(items);
                                    ent.SaveChanges();

                                }
                            }
                        }

                        if (model.LegalComplaintList.Count > 0)
                        {
                            if (model.Id > 0)
                            {
                                var oldData = ent.LegalComplaints.Where(x => x.Id == model.Id).ToList();
                                foreach (var item in oldData)
                                {
                                    ent.LegalComplaints.Remove(item);

                                }
                            }


                            foreach (var item in model.MilestoneList)
                            {
                                var legaldata = ent.LegalComplaints.Where(x => x.Id == item.Id).FirstOrDefault();
                                if (legaldata != null)
                                {
                                    legaldata.Id = model.Id;
                                    legaldata.ContractId = item.ContractId ?? 0;

                                    legaldata.Discription = item.Discription;

                                    ent.Entry(legaldata).State = EntityState.Modified;
                                    ent.SaveChanges();
                                }
                                else
                                {
                                    var items = new LegalComplaint()
                                    {
                                        Id = model.Id,
                                        ContractId = item.Id,
                                        Discription = item.Discription,


                                    };
                                    ent.LegalComplaints.Add(items);
                                    ent.SaveChanges();
                                }
                            }
                        }
                    }
                    else
                    {
                        return false;
                    }

                }

                else
                {
                    var dataa = new Planning.Entities.Contract()
                    {
                        FiscalYearId = model.FiscalYearId,
                        ProjectId = model.ProjectId,
                        BolpatraDate = model.BolpatraDate,
                        ContractAmt = model.ContractAmt,
                        ContractDate = model.ContractDate,
                        EstimatedAmount = model.EstimatedAmount,
                        WardId = model.WardId,
                        ContractPerson = model.ContractPerson,
                        Rahobar = model.Rahobar,
                        ThekkaNumber = model.ThekkaNumber,
                        StateId = model.StateId,
                        DistrictId = model.DistrictId,
                        PalikaId = model.PalikaId,

                    };
                    ent.Contracts.Add(dataa);
                    i = ent.SaveChanges();

                    if (model.ConIds.Count() > 0)
                    {
                        foreach (var item in model.ConIds)
                        {
                            var obj = new ContractConsultant()
                            {
                                ContractId = dataa.Id,
                                ConsultantId = item,
                            };
                            ent.ContractConsultants.Add(obj);
                            ent.SaveChanges();
                        }
                    }


                    //if (model.Bank_guarantee_List.Count > 0)
                    //{
                    //    foreach (var item in model.Bank_guarantee_List)
                    //    {
                    //        var bankguarantees = new BankGuarantee()
                    //        {
                    //            Id = item.Id,
                    //            Contract_Id = dataa.Id,
                    //            Amount = item.Amount,
                    //            Bank_guarantee_Name = item.Bank_guarantee_Name,
                    //            Bank_Id = item.Bank_Id,
                    //            BGNumber = item.BGNumber,
                    //            BGType = item.BGType,
                    //            FromDate = item.FromDate,
                    //            ToDate = item.FromDate,
                    //            IssueDate = item.IssueDate,
                    //            FileUpload = item.FileUpload,
                    //        };
                    //        ent.BankGuarantees.Add(bankguarantees);
                    //        i = ent.SaveChanges();
                    //    }
                    //}

                    if (model.MilestoneList.Count > 0)
                    {

                        foreach (var item in model.MilestoneList)
                        {
                            var milestonesdata = new Milestone()
                            {
                                id = item.Id,
                                ContractId = dataa.Id,
                                Name = item.Name,
                                Discription = item.Discription,
                                DeliveryDate = item.DeliveryDate,
                                FilePath = item.FilePath,
                                Remarks = item.Remarks,
                            };
                            ent.Milestones.Add(milestonesdata);
                            i = ent.SaveChanges();
                        }
                    }
                    //if (model.LegalComplaintList.Count > 0)
                    //{

                    //    foreach (var item in model.LegalComplaintList)
                    //    {
                    //        var Legaldata = new LegalComplaint()
                    //        {
                    //            Id = item.Id,
                    //            ContractId = dataa.Id,                              
                    //            Discription = item.Discription,

                    //        };
                    //        ent.LegalComplaints.Add(Legaldata);
                    //        i = ent.SaveChanges();
                    //    }
                    //}
                }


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

        public ContractViewModel ContractDetailsById(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Contracts.Where(x => x.ProjectId == id)
                    .Select(x => new ContractViewModel()
                    {
                        Id = x.Id,
                        FiscalYearId = x.FiscalYearId,
                        ProjectId = x.ProjectId,
                        EstimatedAmount = x.EstimatedAmount,
                        ContractAmt = x.ContractAmt,
                        ThekkaNumber = x.ThekkaNumber,
                        BolpatraDate = x.BolpatraDate,
                        ContractDate = x.ContractDate,
                        ContractPerson = x.ContractPerson,
                        ProjectAddress = x.ProjectAddress,
                        ProjectStartDate = x.ProjectStartDate,
                        ProjectEndDate = x.ProjectEndDate,
                        SamjhautaNo = x.SamjhautaNo,
                        Employeer = x.Employeer,
                        Contractor = x.Contractor,
                        PsAmount = x.PsAmount,
                        VAT = x.VAT,
                        Rahobar = x.Rahobar,
                        ThekkaTypeId = x.ThekkaTypeId,
                        ThekkaTypeName = x.ThekkaType.Name,
                        ProjectStartDateEng = x.ProjectStartDateEng,
                        ProjectEndDateEng = x.ProjectEndDateEng,
                        ProjectName = x.YojanaSetup.YojanaNameNepali,
                        FiscalYearName = x.FiscalYearRecord.Title,
                        StateName = ent.States.Where(z => z.StateId == x.StateId).Select(z => z.StateNameNep).FirstOrDefault(),
                        DistrictName = ent.Districts.Where(z => z.DistrictId == x.DistrictId).Select(z => z.DistrictNameNep).FirstOrDefault(),
                        PalikaName = ent.Palikas.Where(z => z.PalikaId == x.PalikaId).Select(z => z.PalikaNameNep).FirstOrDefault(),
                        WardName = ent.Ward_Setup.Where(z => z.Ward_Id == x.WardId).Select(z => z.Ward_Name_Nepali).FirstOrDefault(),
                    }).FirstOrDefault() ?? new ContractViewModel();
                if (data != null)
                {
                    data.FiscalYearRecord = ent.FiscalYearRecords.FirstOrDefault(x => x.FiscalYearRecordId == data.FiscalYearId);
                    data.ConsultantList = ent.ContractConsultants.Where(z => z.ContractId == data.Id)
                        .Select(z => z.Consultant).ToList() ?? new List<Consultant>();

                    data.YojanDetails = ent.YojanaSetups.Where(z => z.Yojana_Id == data.ProjectId)
                        .Select(z => new YojanaSetupViewModel()
                        {
                            YojanaCode = z.YojanaCode,
                            YojanaNameEnglish = z.YojanaNameEnglish,
                            YojanaNameNepali = z.YojanaNameNepali,
                            EstimatedAmt = z.EstimatedAmt,
                            ShrotList = ent.YojanaShrots.Where(x => x.YojanaId == data.ProjectId)
                            .Select(x => new YojanaShrotViewModel()
                            {
                                Name = x.Name,
                                Amount = x.Amount,
                            }).ToList(),
                        }).FirstOrDefault() ?? new YojanaSetupViewModel();

                    data.BidSecurities = ent.BidSecurities.Where(x => x.YojanaId == data.ProjectId)
                        .Select(x => new BidSecurityViewModel()
                        {
                            Id = x.Id,
                            YojanaName = x.YojanaSetup.YojanaNameNepali,
                            Name = x.Name,
                            Address = x.Address,
                            TotalAmt = x.TotalAmt,
                            TotalDate = x.TotalDate,
                            TotalBankName = x.Bank_Setup.BankName,
                            TotalBankAccountNo = x.TotalBankAccountNo,
                            TotalBankGuarantyNo = x.TotalBankGuarantyNo,
                            TotalBankGuarantyAmt = x.TotalBankGuarantyAmt,
                            IssueDate = x.IssueDate,
                            DecisionDate = x.DecisionDate,
                            DecisionOfficer = x.DecisionOfficer,
                            FukuwaAmt = x.FukuwaAmt,
                            FukuwaType = x.FukuwaType,
                            BSAmount = x.BSAmount,
                            PaymentType = x.PaymentType,
                            IssueDateEng = x.IssueDateEng,
                            FromDate = x.FromDate,
                            FromDateEng = x.FromDateEng,
                            ToDate = x.ToDate,
                            ToDateEng = x.ToDateEng,
                            FukuwaDate = x.FukuwaDate,
                            DecisionDateEng = x.DecisionDateEng,
                            FukuwaDateEng = x.FukuwaDateEng,
                            TotalDateEng = x.TotalDateEng,
                        }).FirstOrDefault();
                    if (data.BidSecurities != null)
                    {
                        data.BidSecurities.ConsultantList = (from c in ent.Consultants
                                                             join bc in ent.BidSecurityConsultants on c.Id equals bc.ConsultantId
                                                             where bc.BidSecurityId == data.BidSecurities.Id
                                                             select new ConsultantViewModel()
                                                             {
                                                                 Id = c.Id,
                                                                 Name = c.NameNep,
                                                                 Address = c.Address,
                                                                 ContactNumber = c.ContactNumber,
                                                                 MainPerson = c.MainPerson,
                                                             }).ToList();
                    }

                    data.Bank_guarantee_List = ent.BankGuarantees.Where(z => z.YojanaId == data.ProjectId)
                     .Select(z => new BankGuaranteeViewModel()
                     {
                         YojanaName = z.YojanaSetup.YojanaNameNepali,
                         BankName = z.Bank_Setup.BankName,
                         BGType = z.BGType,
                         BGTypeName = z.BgType1.BankGuaranteeType,
                         Bank_guarantee_Name = z.Bank_guarantee_Name,
                         BGNumber = z.BGNumber,
                         Currency = z.Currency,
                         Amount = z.Amount,
                         FromDate = z.FromDate,
                         ToDate = z.ToDate,
                         FukwaDate = z.FukwaDate,
                         FukwaDateEng = z.FukwaDateEng,
                         FukwaAmount = z.FukwaAmount,
                         Remarks = z.Remarks,
                         JariMiti = z.JariMiti,
                         BankAccount = z.BankAccount,
                         ConsultantName = z.Consultant.NameNep,
                         FukuwaType = z.FukuwaType,
                         JammaDate = z.JammaDate,
                         MyadThapEndDate = z.MyadThapEndDate,
                         MyadThapStartDate = z.MyadThapStartDate,
                         MyadThapType = z.MyadThapType,
                         NirnayAdikari = z.NirnayAdikari,
                         NirnayDate = z.NirnayDate,
                         PaskiAmount = z.PaskiAmount,
                         PaskiDate = z.PaskiDate,
                         PaskiRemaining = z.PaskiRemaining,
                         PaymentType = z.PaymentType,
                     }).ToList();

                    data.ThapDateList = ent.ContractThapDates.Where(z => z.ContractId == data.Id)
                        .OrderByDescending(z => z.ThapDateEng)
                        .Select(x => new ContractThapDateViewModel()
                        {
                            ThapDate = x.ThapDate,
                            ThapDateEng = x.ThapDateEng,
                            Remarks = x.Remarks,
                            ContractId = x.ContractId,
                            NirnayAdikari = x.NirnayAdikari,
                            NirnayDate = x.NirnayDate,
                            NirnayDateEng = x.NirnayDateEng,
                            IsCompleted = x.IsCompleted,
                        }).ToList() ?? new List<ContractThapDateViewModel>();

                    data.ThapDates = ent.ContractThapDates.Where(z => z.ContractId == data.Id)
                        .OrderByDescending(z => z.ThapDateEng)
                        .Select(x => new ContractThapDateViewModel()
                        {
                            ThapDate = x.ThapDate,
                            ThapDateEng = x.ThapDateEng,
                            Remarks = x.Remarks,
                            ContractId = x.ContractId,
                            NirnayAdikari = x.NirnayAdikari,
                            NirnayDate = x.NirnayDate,
                            NirnayDateEng = x.NirnayDateEng,
                        }).FirstOrDefault() ?? new ContractThapDateViewModel();

                    data.insuranceList = ent.Insurances.Where(x => x.ContractId == data.Id)
                        .Select(x => new InsuranceViewModel()
                        {
                            Id = x.Id,
                            InsuranceName = x.InsuranceName,
                            InsuranceType = x.InsuranceType,
                            InsuranceAmount = x.InsuranceAmount,
                            PolicyNo = x.PolicyNo,
                            CompanyName = x.CompanyName,
                            IssueDate = x.IssueDate,
                            Remarks = x.Remarks,
                            ValidFrom = x.ValidFrom,
                            ValidTo = x.ValidTo,
                            Amount = x.Amount,
                            IssueDateEng = x.IssueDateEng,
                            ValidFromEng = x.ValidFromEng,
                            ValidToEng = x.ValidToEng,
                        }).ToList();

                    data.VariationList = ent.VariationDetails.Where(x => x.ContractId == data.Id)
                        .Select(x => new VariationDetailViewModel()
                        {
                            Id = x.Id,
                            Amount = x.Amount,
                            ContractAmt = x.ContractAmt,
                            Remarks = x.Remarks,
                            SamjhautaEndDate = x.SamjhautaEndDate,
                            SamjhautaEndDateEng = x.SamjhautaEndDateEng,
                            VariationNumber = x.VariationNumber,
                            VoDate = x.VoDate,
                            VoDateEng = x.VoDateEng,
                            ContractId = x.ContractId,
                        }).ToList();
                    data.ContractBhuktaniList = ent.ContractBhuktanis.Where(x => x.ContractId == data.Id)
                        .Select(x => new ContractBhuktaniViewModel()
                        {
                            Id = x.Id,
                            PaymentTypeId = x.PaymentTypeId,
                            BhuktaniAmount = x.BhuktaniAmount,
                            BhuktaniDate = x.BhuktaniDate,
                            ContractAmt = x.ContractAmt,
                            PsAmount = x.PsAmount,
                            PrabidhikDetailsAmount = x.PrabidhikDetailsAmount,
                            RunningBill = x.RunningBill,
                            RunningBillPs = x.RunningBillPs,
                            VAT = x.VAT,
                            PaskiAmount = x.PaskiAmount,
                            KaryDiyekoAmount = x.KaryDiyekoAmount,
                            YojanaMulykanDate = x.YojanaMulykanDate,
                            DharutiAmount = x.DharutiAmount,
                            GoshwaraVoucherNo = x.GoshwaraVoucherNo,
                            BillNo = x.BillNo,
                            FiscalYearName = ent.FiscalYearRecords.Where(z => z.FiscalYearRecordId == x.FiscalYearId).Select(z => z.Title).FirstOrDefault(),
                            PaymentTypeName = ent.Payment_Type_Setup.Where(z => z.Payment_Type_Id == x.PaymentTypeId).Select(z => z.Payment_Type_Name_Nepali).FirstOrDefault(),
                            BhuktaniTaxList = ent.BhuktaniTaxDeductions.Where(z => z.ContractBhuktaniId == x.Id)
                            .Select(z => new BhuktaniTaxDeductionViewModel()
                            {
                                KarkatiName = z.Karkati.tax_name,
                                Amount = z.Amount,
                                KarkatiId = z.KarkatiId,
                            }).ToList(),
                        }).ToList();

                    data.ContractDocList = ent.ContractDocs.Where(x=> x.ContractId == data.Id)
                        .Select(x=> new ContractDocViewModel()
                        {
                            Id = x.Id,
                            Docs = x.Docs,
                            DocTypeId = x.DocTypeId,
                            ContractId = x.ContractId,
                            DocsTypeName = x.DocumentType.DocumentTypeName,
                        }).ToList();

                    data.Tayargarne = ent.ContractEmployees.Where(x => x.ContractId == data.Id)
                        .Select(x => new EmployeeViewModel()
                        {
                            Name = ent.Employees.Where(e=> e.Id == x.TayargarneEmployeeId).Select(e=> e.Name).FirstOrDefault(),
                            Post = ent.Posts.Where(p=> p.Id == x.TayargarnePostId).Select(p=> p.Name).FirstOrDefault(),
                        }).FirstOrDefault() ?? new EmployeeViewModel();
                    data.JanchGarne = ent.ContractEmployees.Where(x => x.ContractId == data.Id)
                        .Select(x => new EmployeeViewModel()
                         {
                             Name = ent.Employees.Where(e => e.Id == x.JanchGarneEmployeeId).Select(e => e.Name).FirstOrDefault(),
                             Post = ent.Posts.Where(p => p.Id == x.JanchGarnePostId).Select(p => p.Name).FirstOrDefault(),
                         }).FirstOrDefault() ?? new EmployeeViewModel();
                    data.PeshGarne = ent.ContractEmployees.Where(x => x.ContractId == data.Id)
                        .Select(x => new EmployeeViewModel()
                        {
                            Name = ent.Employees.Where(e => e.Id == x.PeshGarneEmployeeId).Select(e => e.Name).FirstOrDefault(),
                            Post = ent.Posts.Where(p => p.Id == x.PeshGarnePostId).Select(p => p.Name).FirstOrDefault(),
                        }).FirstOrDefault() ?? new EmployeeViewModel();
                    data.SifarishGarne = ent.ContractEmployees.Where(x => x.ContractId == data.Id)
                        .Select(x => new EmployeeViewModel()
                        {
                            Name = ent.Employees.Where(e => e.Id == x.SifarishGarneEmployeeId).Select(e => e.Name).FirstOrDefault(),
                            Post = ent.Posts.Where(p => p.Id == x.SifarishGarnePostId).Select(p => p.Name).FirstOrDefault(),
                        }).FirstOrDefault() ?? new EmployeeViewModel();
                    data.SwikritGarne = ent.ContractEmployees.Where(x => x.ContractId == data.Id)
                        .Select(x => new EmployeeViewModel()
                        {
                            Name = ent.Employees.Where(e => e.Id == x.SwikritGarneEmployeeId).Select(e => e.Name).FirstOrDefault(),
                            Post = ent.Posts.Where(p => p.Id == x.SwikritGarnePostId).Select(p => p.Name).FirstOrDefault(),
                        }).FirstOrDefault() ?? new EmployeeViewModel();

                    data.Karkatis = ent.Karkatis.Where(x => x.status == true).OrderBy(x => x.Karkati_tax_Id).ToList();

                }
                return data;
            }
        }

        public List<ContractThapDateViewModel> GetThapDateListByContractId(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.ContractThapDates.Where(x => x.ContractId == id)
                    .Select(x => new ContractThapDateViewModel()
                    {
                        Id = x.Id,
                        ContractId = x.ContractId,
                        ThapDate = x.ThapDate,
                        ThapDateEng = x.ThapDateEng,
                        Remarks = x.Remarks,
                        IsCompleted = x.IsCompleted,
                        NirnayDate = x.NirnayDate,
                        NirnayDateEng = x.NirnayDateEng,
                        NirnayAdikari = x.NirnayAdikari,
                        ContractName = ent.YojanaSetups.Where(z => z.Yojana_Id == x.Contract.ProjectId).Select(z => z.YojanaNameNepali).FirstOrDefault(),
                    }).ToList();
                return data;
            }
        }

        public ContractThapDateViewModel GetThapDateById(int id, int contractId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.ContractThapDates.Where(x => x.Id == id && x.ContractId == contractId)
                    .Select(x => new ContractThapDateViewModel()
                    {
                        Id = x.Id,
                        ContractId = x.ContractId,
                        ThapDate = x.ThapDate,
                        ThapDateEng = x.ThapDateEng,
                        Remarks = x.Remarks,
                        NirnayDate = x.NirnayDate,
                        NirnayDateEng = x.NirnayDateEng,
                        NirnayAdikari = x.NirnayAdikari,
                        ContractName = ent.YojanaSetups.Where(z => z.Yojana_Id == x.Contract.ProjectId).Select(z => z.YojanaNameNepali).FirstOrDefault(),
                    }).FirstOrDefault() ?? new ContractThapDateViewModel() { ContractId = contractId };
                return data;
            }
        }
        public bool InsertUpdateThapDate(ContractThapDateViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                try
                {
                    var data = ent.ContractThapDates.FirstOrDefault(x => x.Id == model.Id);
                    if (data != null)
                    {
                        data.ContractId = model.ContractId;
                        data.ThapDate = model.ThapDate;
                        data.ThapDateEng = model.ThapDateEng;
                        data.Remarks = model.Remarks;
                        data.NirnayDate = model.NirnayDate;
                        data.NirnayDateEng = model.NirnayDateEng;
                        data.NirnayAdikari = model.NirnayAdikari;

                        ent.Entry(data).State = EntityState.Modified;
                    }
                    else
                    {
                        data = new ContractThapDate()
                        {
                            ContractId = model.ContractId,
                            ThapDate = model.ThapDate,
                            ThapDateEng = model.ThapDateEng,
                            Remarks = model.Remarks,
                            IsCompleted = model.IsCompleted,
                            NirnayDate = model.NirnayDate,
                            NirnayDateEng = model.NirnayDateEng,
                            NirnayAdikari = model.NirnayAdikari,
                        };
                        ent.ContractThapDates.Add(data);
                    }
                    ent.SaveChanges();
                    return true;
                }
                catch (Exception)
                {
                    return false;
                }
            }
        }

        public List<VariationDetailViewModel> GetAllVariationListByContractId(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.VariationDetails.Where(x => x.ContractId == id)
                    .Select(x => new VariationDetailViewModel()
                    {
                        Id = x.Id,
                        ContractId = x.ContractId,
                        Amount = x.Amount,
                        ContractAmt = x.ContractAmt,
                        SamjhautaEndDate = x.SamjhautaEndDate,
                        SamjhautaEndDateEng = x.SamjhautaEndDateEng,
                        VariationNumber = x.VariationNumber,
                        VoDate = x.VoDate,
                        VoDateEng = x.VoDateEng,
                        Remarks = x.Remarks,
                        ContractName = ent.YojanaSetups.Where(z => z.Yojana_Id == x.Contract.ProjectId).Select(z => z.YojanaNameNepali).FirstOrDefault(),
                    }).ToList();
                return data;
            }
        }
        public VariationDetailViewModel GetVariationById(int id, int contractId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.VariationDetails.Where(x => x.Id == id && x.ContractId == contractId)
                    .Select(x => new VariationDetailViewModel()
                    {
                        Id = x.Id,
                        ContractId = x.ContractId,
                        Amount = x.Amount,
                        ContractAmt = x.ContractAmt,
                        SamjhautaEndDate = x.SamjhautaEndDate,
                        SamjhautaEndDateEng = x.SamjhautaEndDateEng,
                        VariationNumber = x.VariationNumber,
                        VoDate = x.VoDate,
                        VoDateEng = x.VoDateEng,
                        Remarks = x.Remarks,
                        ContractName = ent.YojanaSetups.Where(z => z.Yojana_Id == x.Contract.ProjectId).Select(z => z.YojanaNameNepali).FirstOrDefault(),
                    }).FirstOrDefault() ?? new VariationDetailViewModel() { ContractId = contractId };
                return data;
            }
        }
        public bool InsertUpdateVariation(VariationDetailViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                try
                {
                    var data = ent.VariationDetails.FirstOrDefault(x => x.Id == model.Id);
                    if (data != null)
                    {
                        data.ContractId = model.ContractId;
                        data.Amount = model.Amount;
                        data.ContractAmt = model.ContractAmt;
                        data.SamjhautaEndDate = model.SamjhautaEndDate;
                        data.SamjhautaEndDateEng = model.SamjhautaEndDateEng;
                        data.VariationNumber = model.VariationNumber;
                        data.VoDate = model.VoDate;
                        data.VoDateEng = model.VoDateEng;
                        data.Remarks = model.Remarks;

                        ent.Entry(data).State = EntityState.Modified;
                    }
                    else
                    {
                        data = new VariationDetail()
                        {
                            ContractId = model.ContractId,
                            Amount = model.Amount,
                            ContractAmt = model.ContractAmt,
                            SamjhautaEndDate = model.SamjhautaEndDate,
                            SamjhautaEndDateEng = model.SamjhautaEndDateEng,
                            VariationNumber = model.VariationNumber,
                            VoDate = model.VoDate,
                            VoDateEng = model.VoDateEng,
                            Remarks = model.Remarks,
                        };
                        ent.VariationDetails.Add(data);
                    }
                    ent.SaveChanges();
                    return true;
                }
                catch (Exception)
                {
                    return false;
                }
            }
        }

        public BodharthForReportListViewModel GetBodharthByYojanOrReportName(int id, string reportName)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var model = new BodharthForReportListViewModel() { YojanId = id, ReportId = reportName };
                model.BodharthForReportList = ent.BodharthForReports
                    .Where(x => x.YojanaId == id && x.ReportId == reportName)
                    .Select(x => new BodharthForReportViewModel()
                    {
                        Id = x.Id,
                        Name = x.Name,
                    }).ToList() ?? new List<BodharthForReportViewModel>();
                return model;
            }
        }

        public BodharthForReportListViewModel InsertUpdateBodharthByYojanOrReportName(BodharthForReportListViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                foreach (var item in model.BodharthForReportList)
                {
                    var bodharth = ent.BodharthForReports.Where(x => x.Id == item.Id).FirstOrDefault();
                    if (bodharth != null)
                    {
                        bodharth.Name = item.Name;

                        ent.Entry(bodharth).State = EntityState.Modified;
                    }
                    else
                    {
                        bodharth = new BodharthForReport()
                        {
                            Name = item.Name,
                            ReportId = model.ReportId,
                            YojanaId = model.YojanId,
                        };
                        ent.BodharthForReports.Add(bodharth);
                    }
                    ent.SaveChanges();
                }
                return model;
            }
        }

        public bool RemoveBodharth(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var bodharth = ent.BodharthForReports.Where(x => x.Id == id).FirstOrDefault();
                if (bodharth != null)
                {
                    ent.BodharthForReports.Remove(bodharth);
                    ent.SaveChanges();
                    return true;
                }
                return false;
            }
        }

        public List<ContractDocViewModel> GetAllDocsByContractId(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return ent.ContractDocs.Where(x => x.ContractId == id)
                    .Select(x => new ContractDocViewModel()
                    {
                        Id = x.Id,
                        ContractId = x.ContractId,
                        DocTypeId = x.DocTypeId,
                        Docs = x.Docs,
                        DocsTypeName = x.DocumentType.DocumentTypeName,
                        ContractName = x.Contract.YojanaSetup.YojanaNameNepali,
                    }).ToList();
            }
        }

        public ContractDocViewModel GetDocsById(int id, int contractId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return ent.ContractDocs.Where(x => x.Id == id)
                    .Select(x => new ContractDocViewModel()
                    {
                        Id = x.Id,
                        ContractId = x.ContractId,
                        DocTypeId = x.DocTypeId,
                        Docs = x.Docs,
                        DocsTypeName = x.DocumentType.DocumentTypeName,
                        ContractName = x.Contract.YojanaSetup.YojanaNameNepali,
                    }).FirstOrDefault() ?? new ContractDocViewModel() { ContractId = contractId};
            }
        }

        public bool InsertUpdateDocs(ContractDocViewModel model)
        {
            try
            {
                using (PLANNINGEntities ent = new PLANNINGEntities())
                {
                    var data = ent.ContractDocs.Where(x => x.Id == model.Id && x.ContractId == model.ContractId).FirstOrDefault();
                    if (data != null)
                    {
                        data.DocTypeId = model.DocTypeId;
                        data.Docs = model.DocsFile == null ? data.Docs : Utility.CommonUtility.GetUploadedImagePath(model.DocsFile, "ContractDocs").RelativePath;

                        ent.Entry(data).State = EntityState.Modified;
                    }
                    else
                    {
                        data = new ContractDoc()
                        {
                            DocTypeId = model.DocTypeId,
                            ContractId = model.ContractId,
                            Docs = Utility.CommonUtility.GetUploadedImagePath(model.DocsFile, "ContractDocs").RelativePath,
                        };
                        ent.ContractDocs.Add(data);
                    }
                    ent.SaveChanges();
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
