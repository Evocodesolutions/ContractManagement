using Microsoft.Owin.BuilderProperties;
using Planning.Areas.Admin.Models;
using Planning.Areas.Admin.Models.ContractManagementViewModel;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Linq;

namespace Planning.Areas.Admin.Providers.ContractManagementProvider
{
    public class BidSecurityProvider
    {
        public List<BidSecurityViewModel> GetAllList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return ent.BidSecurities
                    .Select(x => new BidSecurityViewModel()
                    {
                        Id = x.Id,
                        YojanaId = x.YojanaId,
                        Name = x.Name,
                        Address = x.Address,
                        TotalAmt = x.TotalAmt,
                        TotalDate = x.TotalDate,
                        TotalBankId = x.TotalBankId,
                        TotalBankAccountNo = x.TotalBankAccountNo,
                        TotalBankGuarantyNo = x.TotalBankGuarantyNo,
                        TotalBankGuarantyAmt = x.TotalBankGuarantyAmt,
                        FromDate = x.FromDate,
                        FromDateEng = x.FromDateEng,
                        ToDate = x.ToDate,
                        ToDateEng = x.ToDateEng,
                        IssueDate = x.IssueDate,
                        IssueDateEng = x.IssueDateEng,
                        DecisionDate = x.DecisionDate,
                        DecisionOfficer = x.DecisionOfficer,
                        FukuwaAmt = x.FukuwaAmt,
                        FukuwaType = x.FukuwaType,
                        YojanaName = x.YojanaSetup.YojanaNameNepali,
                        TotalBankName = x.Bank_Setup.BankName,
                        TotalDateEng = x.TotalDateEng,
                        FukuwaDate = x.FukuwaDate,
                        FukuwaDateEng = x.FukuwaDateEng,
                        DecisionDateEng = x.DecisionDateEng,
                    }).ToList() ?? new List<BidSecurityViewModel>();
            }
        }

        public BidSecurityViewModel GetById(int? id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.BidSecurities.Where(x => x.Id == id)
                    .Select(x => new BidSecurityViewModel()
                    {
                        Id = x.Id,
                        YojanaId = x.YojanaId,
                        Name = x.Name,
                        Address = x.Address,
                        TotalAmt = x.TotalAmt,
                        TotalDate = x.TotalDate,
                        TotalBankId = x.TotalBankId,
                        TotalBankAccountNo = x.TotalBankAccountNo,
                        TotalBankGuarantyNo = x.TotalBankGuarantyNo,
                        TotalBankGuarantyAmt = x.TotalBankGuarantyAmt,
                        FromDate = x.FromDate,
                        FromDateEng = x.FromDateEng,
                        ToDate = x.ToDate,
                        ToDateEng = x.ToDateEng,
                        IssueDate = x.IssueDate,
                        IssueDateEng = x.IssueDateEng,
                        DecisionDate = x.DecisionDate,
                        DecisionOfficer = x.DecisionOfficer,
                        FukuwaAmt = x.FukuwaAmt,
                        FukuwaType = x.FukuwaType,
                        YojanaName = x.YojanaSetup.YojanaNameNepali,
                        TotalBankName = x.Bank_Setup.BankName,
                        TotalDateEng = x.TotalDateEng,
                        FukuwaDate = x.FukuwaDate,
                        FukuwaDateEng = x.FukuwaDateEng,
                        DecisionDateEng = x.DecisionDateEng,
                        PaymentType = x.PaymentType,
                        BSAmount = x.BSAmount,
                        ConsultantIds = ent.BidSecurityConsultants.Where(b => b.BidSecurityId == x.Id).Select(b => b.ConsultantId).ToList(),
                        FileUpload = x.FileUpload,
                    }).FirstOrDefault() ?? new BidSecurityViewModel();
                if (data.ConsultantIds.Count > 0)
                {
                    data.ConsultantList = (from b in ent.BidSecurityConsultants
                                           join c in ent.Consultants on b.ConsultantId equals c.Id
                                           where b.BidSecurityId == data.Id
                                           select new ConsultantViewModel()
                                           {
                                               Id = c.Id,
                                               Name = c.NameNep,
                                               NameEng = c.NameEng,
                                               ContactNumber = c.ContactNumber,
                                               Email = c.Email,
                                               MainPerson = c.MainPerson,
                                               MainPersonEmail = c.MainPersonEmail,
                                               MainPersonPhoneNumber = c.MainPersonPhoneNumber,
                                               Address = c.Address,
                                               Office_Pan_Number = c.Office_Pan_Number,
                                               Registration_Number = c.Registration_Number,
                                               Registration_Date = c.Registration_Date,
                                               Office_Phone = c.Office_Phone,
                                               EjajatNumber = c.EjajatNumber,
                                               EjajatType = c.EjajatType,
                                           }).ToList();
                }


                return data;
            }
        }

        public bool InsertUpdate(BidSecurityViewModel model)
        {
            try
            {
                using (PLANNINGEntities ent = new PLANNINGEntities())
                {
                    var data = ent.BidSecurities.FirstOrDefault(x => x.Id == model.Id);
                    if (data != null)
                    {
                        data.YojanaId = model.YojanaId;
                        data.Name = model.Name;
                        data.Address = model.Address;
                        data.TotalAmt = model.TotalAmt;
                        data.TotalDate = model.TotalDate;
                        data.TotalBankId = model.TotalBankId;
                        data.TotalBankAccountNo = model.TotalBankAccountNo;
                        data.TotalBankGuarantyNo = model.TotalBankGuarantyNo;
                        data.TotalBankGuarantyAmt = model.TotalBankGuarantyAmt;
                        data.FromDate = model.FromDate;
                        data.FromDateEng = model.FromDateEng;
                        data.ToDate = model.ToDate;
                        data.ToDateEng = model.ToDateEng;
                        data.IssueDate = model.IssueDate;
                        data.DecisionDate = model.DecisionDate;
                        data.DecisionOfficer = model.DecisionOfficer;
                        data.FukuwaAmt = model.FukuwaAmt;
                        data.FukuwaType = model.FukuwaType;
                        data.TotalDateEng = model.TotalDateEng;
                        data.IssueDateEng = model.IssueDateEng;
                        data.FukuwaDate = model.FukuwaDate;
                        data.FukuwaDateEng = model.FukuwaDateEng;
                        data.DecisionDateEng = model.DecisionDateEng;
                        data.PaymentType = model.PaymentType;
                        data.BSAmount = model.BSAmount;
                        data.FileUpload = model.BankFile == null ? data.FileUpload : Utility.CommonUtility.GetUploadedImagePath(model.BankFile, "BidSecurity").RelativePath;

                        ent.Entry(data).State = System.Data.Entity.EntityState.Modified;
                        ent.SaveChanges();


                        foreach (var item in ent.BidSecurityConsultants.Where(x=> x.BidSecurityId == data.Id).ToList())
                        {
                            if (model.ConsultantIds.Any(x=> x != item.ConsultantId))
                            {
                                ent.BidSecurityConsultants.Remove(item);
                                ent.SaveChanges();
                            }
                        }

                        foreach (var item in model.ConsultantIds)
                        {
                            if (!ent.BidSecurityConsultants.Any(x => x.ConsultantId == item && x.BidSecurityId == data.Id))
                            {
                                var cons = new BidSecurityConsultant()
                                {
                                    BidSecurityId = data.Id,
                                    ConsultantId = item,
                                };
                                ent.BidSecurityConsultants.Add(cons);
                                ent.SaveChanges();
                            }
                        }
                    }
                    else
                    {
                        data = new BidSecurity()
                        {
                            YojanaId = model.YojanaId,
                            Name = model.Name,
                            Address = model.Address,
                            TotalAmt = model.TotalAmt,
                            TotalDate = model.TotalDate,
                            TotalBankId = model.TotalBankId,
                            TotalBankAccountNo = model.TotalBankAccountNo,
                            TotalBankGuarantyNo = model.TotalBankGuarantyNo,
                            TotalBankGuarantyAmt = model.TotalBankGuarantyAmt,
                            FromDate = model.FromDate,
                            FromDateEng = model.FromDateEng,
                            ToDate = model.ToDate,
                            ToDateEng = model.ToDateEng,
                            IssueDate = model.IssueDate,
                            DecisionDate = model.DecisionDate,
                            DecisionOfficer = model.DecisionOfficer,
                            FukuwaAmt = model.FukuwaAmt,
                            FukuwaType = model.FukuwaType,
                            TotalDateEng = model.TotalDateEng,
                            IssueDateEng = model.IssueDateEng,
                            FukuwaDate = model.FukuwaDate,
                            FukuwaDateEng = model.FukuwaDateEng,
                            DecisionDateEng = model.DecisionDateEng,
                            PaymentType = model.PaymentType,
                            BSAmount = model.BSAmount,
                            FileUpload = Utility.CommonUtility.GetUploadedImagePath(model.BankFile, "BidSecurity").RelativePath
                        };
                        ent.BidSecurities.Add(data);

                        foreach (var item in model.ConsultantIds)
                        {
                            var cons = new BidSecurityConsultant()
                            {
                                BidSecurityId = data.Id,
                                ConsultantId = item,
                            };
                            ent.BidSecurityConsultants.Add(cons);
                            ent.SaveChanges();
                        }
                    }
                    ent.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }

        }
    }
}