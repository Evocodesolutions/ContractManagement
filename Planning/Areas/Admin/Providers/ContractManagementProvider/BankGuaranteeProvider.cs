using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using Microsoft.Owin.BuilderProperties;
using Planning.Areas.Admin.Models.NewSetupViewModel;
using Planning.Areas.Admin.Models.ContractManagementViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Providers.ContractManagementProvider
{
    public class BankGuaranteeProvider
    {
        public List<BankGuaranteeViewModel> Bank_guarantee_List()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var Obj_BankGuarantee = ent.BankGuarantees.Where(x => x.MyadThapType == null)
                    .Select(x => new BankGuaranteeViewModel()
                    {
                        Id = x.Id,
                        Bank_Id = x.Bank_Id,
                        Bank_guarantee_Name = x.Bank_guarantee_Name,
                        Amount = x.Amount,
                        FromDate = x.FromDate,
                        ToDate = x.ToDate,
                        BGType = x.BGType,
                        BGNumber = x.BGNumber,
                        FileUpload = x.FileUpload,
                        BankName = x.Bank_Setup.BankName,
                        YojanaName = x.YojanaSetup.YojanaNameNepali,
                        ConsultantName = x.Consultant.NameNep,
                        BGTypeName = ent.BgTypes.Where(b=> b.Id == x.BGType).Select(b=> b.BankGuaranteeType).FirstOrDefault(),
                        ToDateOfLastMyadThap = ent.BankGuarantees.Where(b=> b.YojanaId == x.YojanaId && b.ConsultantId == x.ConsultantId && b.MyadThapType != null)
                        .OrderBy(b=> b.MyadThapType).Select(b=> b.ToDate).FirstOrDefault() ?? x.ToDate,
                    }).ToList();
                return Obj_BankGuarantee ?? new List<BankGuaranteeViewModel>();
            }
        }
        public BankGuaranteeViewModel GetBankGuaranteeById(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                BankGuaranteeViewModel data = ent.BankGuarantees.Where(x => x.Id == id)
                    .Select(x => new BankGuaranteeViewModel()
                    {
                        Id = x.Id,
                        Bank_Id = x.Bank_Id,
                        YojanaId = x.YojanaId,
                        BGType = x.BGType,
                        Bank_guarantee_Name = x.Bank_guarantee_Name,
                        Amount = x.Amount,
                        FromDate = x.FromDate,
                        ToDate = x.ToDate,
                        BGNumber = x.BGNumber,
                        Currency = x.Currency,
                        FukwaDate = x.FukwaDate,
                        FukwaAmount = x.FukwaAmount,
                        FukwaDateEng = x.FukwaDateEng,
                        Remarks = x.Remarks,
                        PaymentType = x.PaymentType,
                        BankAccount = x.BankAccount,
                        JammaDate = x.JammaDate,
                        JammaDateEng = x.JammaDateEng,
                        FukuwaType = x.FukuwaType,
                        NirnayDate = x.NirnayDate,
                        NirnayDateEng = x.NirnayDateEng,
                        NirnayAdikari = x.NirnayAdikari,
                        PaskiDate = x.PaskiDate,
                        PaskiDateEng = x.PaskiDateEng,
                        PaskiAmount = x.PaskiAmount,
                        PaskiRemaining = x.PaskiRemaining,
                        YojanaName = x.YojanaSetup.YojanaNameNepali,
                        BankName = x.Bank_Setup.BankName,
                        BGTypeName = x.BgType1.BankGuaranteeType,
                        FileUpload = x.FileUpload,
                        ConsultantId = x.ConsultantId,
                        JariMiti = x.JariMiti,
                        JariMitiEng = x.JariMitiEng,
                        ToDateEng = x.ToDateEng,
                        MyadThapType = x.MyadThapType,
                        MyadThapStartDate = x.MyadThapStartDate,
                        MyadThapStartDateEng = x.MyadThapStartDateEng,
                        MyadThapEndDate = x.MyadThapEndDate,
                        MyadThapEndDateEng = x.MyadThapEndDateEng,
                        ConsultantName = x.Consultant.NameNep,
                    }).FirstOrDefault() ?? new BankGuaranteeViewModel();
                data.BankGuaranteeList = ent.BankGuarantees
                        .Where(b => b.YojanaId == data.YojanaId && b.ConsultantId == data.ConsultantId && b.MyadThapType != null)
                        .Select(b => new BankGuaranteeViewModel()
                        {
                            Id = b.Id,
                            Bank_Id = b.Bank_Id,
                            YojanaId = b.YojanaId,
                            BGType = b.BGType,
                            Bank_guarantee_Name = b.Bank_guarantee_Name,
                            Amount = b.Amount,
                            FromDate = b.FromDate,
                            ToDate = b.ToDate,
                            BGNumber = b.BGNumber,
                            Currency = b.Currency,
                            FukwaDate = b.FukwaDate,
                            FukwaAmount = b.FukwaAmount,
                            FukwaDateEng = b.FukwaDateEng,
                            Remarks = b.Remarks,
                            PaymentType = b.PaymentType,
                            BankAccount = b.BankAccount,
                            JammaDate = b.JammaDate,
                            JammaDateEng = b.JammaDateEng,
                            FukuwaType = b.FukuwaType,
                            NirnayDate = b.NirnayDate,
                            NirnayDateEng = b.NirnayDateEng,
                            NirnayAdikari = b.NirnayAdikari,
                            PaskiDate = b.PaskiDate,
                            PaskiDateEng = b.PaskiDateEng,
                            PaskiAmount = b.PaskiAmount,
                            PaskiRemaining = b.PaskiRemaining,
                            YojanaName = b.YojanaSetup.YojanaNameNepali,
                            BankName = b.Bank_Setup.BankName,
                            BGTypeName = b.BgType1.BankGuaranteeType,
                            FileUpload = b.FileUpload,
                            ConsultantId = b.ConsultantId,
                            JariMiti = b.JariMiti,
                            JariMitiEng = b.JariMitiEng,
                            ToDateEng = b.ToDateEng,
                            MyadThapType = b.MyadThapType,
                            MyadThapStartDate = b.MyadThapStartDate,
                            MyadThapStartDateEng = b.MyadThapStartDateEng,
                            MyadThapEndDate = b.MyadThapEndDate,
                            MyadThapEndDateEng = b.MyadThapEndDateEng,
                            ConsultantName = b.Consultant.NameNep,
                        }).ToList();
                return data;
            }
        }

        public bool InsertUpdate(BankGuaranteeViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var i = 0;
                if (model.Id > 0)
                {
                    var data = ent.BankGuarantees.Where(x => x.Id == model.Id).FirstOrDefault();
                    if (data != null)
                    {
                        data.YojanaId = model.YojanaId;
                        data.ConsultantId = model.ConsultantId;
                        data.Bank_Id = model.Bank_Id;
                        data.BGType = model.BGType;
                        data.Bank_guarantee_Name = model.Bank_guarantee_Name;
                        data.Amount = model.Amount;
                        data.FromDate = model.FromDate;
                        data.ToDate = model.ToDate;
                        data.BGNumber = model.BGNumber;
                        data.Currency = model.Currency;
                        data.FukwaAmount = model.FukwaAmount;
                        data.Remarks = model.Remarks;
                        data.FukwaDate = model.FukwaDate;
                        data.FukwaDateEng = model.FukwaDateEng;
                        data.ToDateEng = model.ToDateEng;
                        data.PaymentType = model.PaymentType;
                        data.BankAccount = model.BankAccount;
                        data.JammaDate = model.JammaDate;
                        data.JammaDateEng = model.JammaDateEng;
                        data.FukuwaType = model.FukuwaType;
                        data.NirnayDate = model.NirnayDate;
                        data.NirnayDateEng = model.NirnayDateEng;
                        data.NirnayAdikari = model.NirnayAdikari;
                        data.PaskiDate = model.PaskiDate;
                        data.PaskiDateEng = model.PaskiDateEng;
                        data.PaskiAmount = model.PaskiAmount;
                        data.PaskiRemaining = model.PaskiRemaining;
                        data.JariMiti = model.JariMiti;
                        data.JariMitiEng = model.JariMitiEng;
                        data.FileUpload = model.BankFile == null ? data.FileUpload : Utility.CommonUtility.GetUploadedImagePath(model.BankFile, "ContractBank").RelativePath;
                        
                        ent.Entry(data).State = EntityState.Modified;

                        foreach (var item in model.BankGuaranteeList)
                        {
                            var partial = ent.BankGuarantees.Where(x => x.Id == item.Id).FirstOrDefault();
                            if (partial != null)
                            {
                                partial.YojanaId = model.YojanaId;
                                partial.ConsultantId = model.ConsultantId;
                                partial.Bank_Id =item.Bank_Id;
                                partial.BGType =item.BGType;
                                partial.Bank_guarantee_Name =item.Bank_guarantee_Name;
                                partial.Amount =item.Amount;
                                partial.FromDate =item.FromDate;
                                partial.ToDate =item.ToDate;
                                partial.BGNumber =item.BGNumber;
                                partial.Currency =item.Currency;
                                partial.FukwaAmount =item.FukwaAmount;
                                partial.Remarks =item.Remarks;
                                partial.FukwaDate =item.FukwaDate;
                                partial.FukwaDateEng =item.FukwaDateEng;
                                partial.ToDateEng =item.ToDateEng;
                                partial.PaymentType =item.PaymentType;
                                partial.BankAccount =item.BankAccount;
                                partial.JammaDate =item.JammaDate;
                                partial.JammaDateEng =item.JammaDateEng;
                                partial.FukuwaType =item.FukuwaType;
                                partial.NirnayDate =item.NirnayDate;
                                partial.NirnayDateEng =item.NirnayDateEng;
                                partial.NirnayAdikari =item.NirnayAdikari;
                                partial.PaskiDate =item.PaskiDate;
                                partial.PaskiDateEng =item.PaskiDateEng;
                                partial.PaskiAmount =item.PaskiAmount;
                                partial.PaskiRemaining =item.PaskiRemaining;
                                partial.JariMiti =item.JariMiti;
                                partial.JariMitiEng =item.JariMitiEng;
                                partial.MyadThapType = item.MyadThapType;
                                partial.MyadThapStartDate = item.MyadThapStartDate;
                                partial.MyadThapStartDateEng = item.MyadThapStartDateEng;
                                partial.MyadThapEndDate = item.MyadThapEndDate;
                                partial.MyadThapEndDateEng = item.MyadThapEndDateEng;
                                partial.FileUpload =item.BankFile == null ? partial.FileUpload : Utility.CommonUtility.GetUploadedImagePath(model.BankFile, "ContractBank").RelativePath;

                                ent.Entry(partial).State = EntityState.Modified;
                            }
                            else
                            {
                                partial = new BankGuarantee()
                                {
                                    YojanaId = model.YojanaId,
                                    ConsultantId = model.ConsultantId,
                                    Bank_Id = item.Bank_Id,
                                    BGType = item.BGType,
                                    Bank_guarantee_Name = item.Bank_guarantee_Name,
                                    Amount = item.Amount,
                                    FromDate = item.FromDate,
                                    ToDate = item.ToDate,
                                    BGNumber = item.BGNumber,
                                    Currency = item.Currency,
                                    FukwaAmount = item.FukwaAmount,
                                    Remarks = item.Remarks,
                                    FukwaDate = item.FukwaDate,
                                    FukwaDateEng = item.FukwaDateEng,
                                    ToDateEng = item.ToDateEng,
                                    PaymentType = item.PaymentType,
                                    BankAccount = item.BankAccount,
                                    JammaDate = item.JammaDate,
                                    JammaDateEng = item.JammaDateEng,
                                    FukuwaType = item.FukuwaType,
                                    NirnayDate = item.NirnayDate,
                                    NirnayDateEng = item.NirnayDateEng,
                                    NirnayAdikari = item.NirnayAdikari,
                                    PaskiDate = item.PaskiDate,
                                    PaskiDateEng = item.PaskiDateEng,
                                    PaskiAmount = item.PaskiAmount,
                                    PaskiRemaining = item.PaskiRemaining,
                                    JariMiti = item.JariMiti,
                                    JariMitiEng = item.JariMitiEng,
                                    MyadThapType = item.MyadThapType,
                                    MyadThapStartDate = item.MyadThapStartDate,
                                    MyadThapStartDateEng = item.MyadThapStartDateEng,
                                    MyadThapEndDate = item.MyadThapEndDate,
                                    MyadThapEndDateEng = item.MyadThapEndDateEng,
                                    FileUpload = Utility.CommonUtility.GetUploadedImagePath(item.BankFile, "ContractBank").RelativePath,
                                };
                                ent.BankGuarantees.Add(partial);
                            }
                        }

                        i = ent.SaveChanges();
                    }
                    else
                    {
                        i = 0;
                    }
                }
                else
                {
                    var data = new BankGuarantee()
                    {
                        YojanaId = model.YojanaId,
                        ConsultantId = model.ConsultantId,
                        Bank_Id = model.Bank_Id,
                        BGType = model.BGType,
                        Bank_guarantee_Name = model.Bank_guarantee_Name,
                        Amount = model.Amount,
                        FromDate = model.FromDate,
                        ToDate = model.ToDate,
                        BGNumber = model.BGNumber,
                        Currency = model.Currency,
                        FukwaAmount = model.FukwaAmount,
                        Remarks = model.Remarks,
                        FukwaDate = model.FukwaDate,
                        FukwaDateEng = model.FukwaDateEng,
                        ToDateEng = model.ToDateEng,
                        PaymentType = model.PaymentType,
                        BankAccount = model.BankAccount,
                        JammaDate = model.JammaDate,
                        JammaDateEng = model.JammaDateEng,
                        FukuwaType = model.FukuwaType,
                        NirnayDate = model.NirnayDate,
                        NirnayDateEng = model.NirnayDateEng,
                        NirnayAdikari = model.NirnayAdikari,
                        PaskiDate = model.PaskiDate,
                        PaskiDateEng = model.PaskiDateEng,
                        PaskiAmount = model.PaskiAmount,
                        PaskiRemaining = model.PaskiRemaining,
                        JariMiti = model.JariMiti,
                        JariMitiEng = model.JariMitiEng,
                        FileUpload = Utility.CommonUtility.GetUploadedImagePath(model.BankFile, "ContractBank").RelativePath,
                    };
                    ent.BankGuarantees.Add(data);
                    foreach (var item in model.BankGuaranteeList)
                    {
                        var partial = new BankGuarantee()
                        {
                            YojanaId = model.YojanaId,
                            ConsultantId = model.ConsultantId,
                            Bank_Id = item.Bank_Id,
                            BGType = item.BGType,
                            Bank_guarantee_Name = item.Bank_guarantee_Name,
                            Amount = item.Amount,
                            FromDate = item.FromDate,
                            ToDate = item.ToDate,
                            BGNumber = item.BGNumber,
                            Currency = item.Currency,
                            FukwaAmount = item.FukwaAmount,
                            Remarks = item.Remarks,
                            FukwaDate = item.FukwaDate,
                            FukwaDateEng = item.FukwaDateEng,
                            ToDateEng = item.ToDateEng,
                            PaymentType = item.PaymentType,
                            BankAccount = item.BankAccount,
                            JammaDate = item.JammaDate,
                            JammaDateEng = item.JammaDateEng,
                            FukuwaType = item.FukuwaType,
                            NirnayDate = item.NirnayDate,
                            NirnayDateEng = item.NirnayDateEng,
                            NirnayAdikari = item.NirnayAdikari,
                            PaskiDate = item.PaskiDate,
                            PaskiDateEng = item.PaskiDateEng,
                            PaskiAmount = item.PaskiAmount,
                            PaskiRemaining = item.PaskiRemaining,
                            JariMiti = item.JariMiti,
                            JariMitiEng = item.JariMitiEng,
                            MyadThapType = item.MyadThapType,
                            MyadThapStartDate = item.MyadThapStartDate,
                            MyadThapStartDateEng = item.MyadThapStartDateEng,
                            MyadThapEndDate = item.MyadThapEndDate,
                            MyadThapEndDateEng = item.MyadThapEndDateEng,
                            FileUpload = Utility.CommonUtility.GetUploadedImagePath(item.BankFile, "ContractBank").RelativePath,
                        };
                        ent.BankGuarantees.Add(partial);
                    }

                    i = ent.SaveChanges();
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

    }
}