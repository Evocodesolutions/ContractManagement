using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.ContractManagementViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Providers.ContractManagementProvider
{
    public class InsuranceProvider
    {
        public List<InsuranceViewModel> GetInsuranceById(int contractId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<InsuranceViewModel> Insurance = ent.Insurances.Where(x => x.ContractId == contractId).Select(x => new InsuranceViewModel()
                {
                    Id = x.Id,
                    InsuranceName = x.InsuranceName,
                    InsuranceAmount = x.InsuranceAmount,
                    ValidFrom = x.ValidFrom,
                    ValidTo = x.ValidTo,
                    ContractId = x.ContractId,
                    Amount = x.Amount,
                    CompanyName = x.CompanyName,
                    IssueDate = x.IssueDate,
                    IssueDateEng = x.IssueDateEng,
                    ValidToEng = x.ValidToEng,
                    ValidFromEng = x.ValidFromEng,
                    Status = true,
                }).ToList() ?? new List<InsuranceViewModel>();
                return Insurance;
            }
        }

        public List<InsuranceViewModel> GetInsuranceList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<InsuranceViewModel> Insurance = ent.Insurances.Select(x => new InsuranceViewModel()
                {
                    Id = x.Id,
                    InsuranceName = x.InsuranceName,
                    InsuranceAmount = x.InsuranceAmount,
                    ValidFrom = x.ValidFrom,
                    ValidTo = x.ValidTo,
                    ContractId = x.ContractId,
                    Amount = x.Amount,
                    CompanyName = x.CompanyName,
                    IssueDate = x.IssueDate,
                    IssueDateEng = x.IssueDateEng,
                    ValidToEng = x.ValidToEng,
                    ValidFromEng = x.ValidFromEng,
                    Status = true,
                }).ToList() ?? new List<InsuranceViewModel>();
                return Insurance;
            }
        }
        public InsuranceViewModel GetInsuranceId(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                InsuranceViewModel data = ent.Insurances.Where(x => x.Id == id).Select(x => new InsuranceViewModel()
                {
                    Id = x.Id,
                    InsuranceName = x.InsuranceName,
                    InsuranceAmount = x.InsuranceAmount,
                    ValidFrom = x.ValidFrom,
                    ValidTo = x.ValidTo,
                    ContractId = x.ContractId,
                    Amount = x.Amount,
                    CompanyName = x.CompanyName,
                    IssueDate = x.IssueDate,
                    Status = true,
                    Remarks = x.Remarks,
                    InsuranceType = x.InsuranceType,
                    PolicyNo = x.PolicyNo,
                    IssueDateEng = x.IssueDateEng,
                    ValidToEng = x.ValidToEng,
                    ValidFromEng = x.ValidFromEng,
                    ContractName = ent.YojanaSetups.Where(z => z.Yojana_Id == x.Id).Select(z => z.YojanaNameNepali).FirstOrDefault(),
                }).FirstOrDefault();
                return data;
            }
        }
        public bool InsertUpdate(InsuranceViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var i = 0;
                if (model.Id > 0)
                {
                    var data = ent.Insurances.Where(x => x.Id == model.Id).FirstOrDefault();
                    if (data != null)
                    {
                        data.Id = model.Id;
                        data.InsuranceName = model.InsuranceName;
                        data.InsuranceAmount = model.InsuranceAmount;
                        data.ValidFrom = model.ValidFrom;
                        data.ValidTo = model.ValidTo;
                        data.ContractId = model.ContractId;
                        data.Amount = model.Amount;
                        data.CompanyName = model.CompanyName;
                        data.IssueDate = model.IssueDate;
                        data.Status = true;
                        data.Remarks = model.Remarks;
                        data.InsuranceType = model.InsuranceType;
                        data.PolicyNo = model.PolicyNo;
                        data.IssueDateEng = model.IssueDateEng;
                        data.ValidToEng = model.ValidToEng;
                        data.ValidFromEng = model.ValidFromEng;

                        ent.Entry(data).State = EntityState.Modified;
                        i = ent.SaveChanges();
                    }
                    else
                    {
                        i = 0;
                    }
                }
                else
                {
                    var data = new Insurance()
                    {
                        Id = model.Id,
                        InsuranceName = model.InsuranceName,
                        InsuranceAmount = model.InsuranceAmount,
                        ValidFrom = model.ValidFrom,
                        ValidTo = model.ValidTo,
                        ContractId = model.ContractId,
                        Amount = model.Amount,
                        CompanyName = model.CompanyName,
                        IssueDate = model.IssueDate,
                        Status = true,
                        Remarks = model.Remarks,
                        InsuranceType = model.InsuranceType,
                        PolicyNo = model.PolicyNo,
                        IssueDateEng = model.IssueDateEng,
                        ValidToEng = model.ValidToEng,
                        ValidFromEng = model.ValidFromEng,

                    };
                    ent.Insurances.Add(data);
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
        public bool Delete(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {

                var data = ent.Insurances.Where(x => x.Id == id).SingleOrDefault();
                var i = 0;
                if (data != null)
                {
                    data.Status = false;
                    ent.Entry(data).State = EntityState.Modified;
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



