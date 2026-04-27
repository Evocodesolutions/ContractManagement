using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class AnumanitAayeSourceProvider
    {
        public bool InsertAnumanitAayeSource(AnumanitAayeSourceViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                if (model.LoanGrant != null && model.LoanGrant != "")
                {
                    model.Loan_Grant_Id = Utility.CommonUtility.InsertLoanGrant(model.LoanGrant);
                }

                var Anumanit_Aaye_SourceEntity = new Anumanit_Aaye_Source()
                {
                    Fiscal_Year_Record_Id = model.Fiscal_Year_Record_Id,
                    Source_Id = model.Source_Id,
                    Source_Sub_Type_Id = model.Source_Sub_Type_Id,
                    Source_Type_Id = model.Source_Type_Id,
                    Loan_Grant_Id = model.Loan_Grant_Id,
                    Demand_NoDemand_Id = model.Demand_NoDemand_Id,
                    Amount = model.Amount,
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                };
                ent.Anumanit_Aaye_Source.Add(Anumanit_Aaye_SourceEntity);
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
        public List<AnumanitAayeSourceViewModel> AnumanitAayeSourceList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<AnumanitAayeSourceViewModel> AnumanitAayeSource = ent.Anumanit_Aaye_Source.Select(x => new AnumanitAayeSourceViewModel()
                {
                    Anumanit_Aaye_Source_Id = x.Anumanit_Aaye_Source_Id,
                    Fiscal_Year_Record_Id = x.Fiscal_Year_Record_Id,
                    FiscalYearRecord = x.FiscalYearRecord.Title,
                    Source_Id = x.Source_Id,
                    Source = x.Source_Setup.Source_Name_Nepali,
                    Source_Sub_Type_Id = x.Source_Sub_Type_Id,
                    SourceSubType = x.Source_Sub_Type.Source_Sub_Type_Name_Nepali,
                    Source_Type_Id = x.Source_Type_Id,
                    SourceType = x.Source_Type_Setup.Source_Type_Name_Nepali,
                    Loan_Grant_Id = x.Loan_Grant_Id,
                    LoanGrant = x.Loan_Grant.Name_Nepali,
                    Demand_NoDemand_Id = x.Demand_NoDemand_Id,
                    DemandNoDdemand = x.Demand_NoDemand.Name_Nepali,
                    Amount = x.Amount,
                    Status = x.Status ?? false,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                    DemandLoan = x.Demand_NoDemand.Name_Nepali + " " + x.Loan_Grant.Name_Nepali,
                }).Where(x => x.DeletedDate == null).ToList();
                return AnumanitAayeSource;
            }
        }
        public List<AnumanitAayeSourceViewModel> AnumanitAayeSourceListByFiscal(int? FiscalYearRecordId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<AnumanitAayeSourceViewModel> AnumanitAayeSource = ent.Anumanit_Aaye_Source.Where(x=>x.Fiscal_Year_Record_Id==FiscalYearRecordId).Select(x => new AnumanitAayeSourceViewModel()
                {
                    Anumanit_Aaye_Source_Id = x.Anumanit_Aaye_Source_Id,
                    Fiscal_Year_Record_Id = x.Fiscal_Year_Record_Id,
                    FiscalYearRecord = x.FiscalYearRecord.Title,
                    Source_Id = x.Source_Id,
                    Source = x.Source_Setup.Source_Name_Nepali,
                    Source_Sub_Type_Id = x.Source_Sub_Type_Id,
                    SourceSubType = x.Source_Sub_Type.Source_Sub_Type_Name_Nepali,
                    Source_Type_Id = x.Source_Type_Id,
                    SourceType = x.Source_Type_Setup.Source_Type_Name_Nepali,
                    Loan_Grant_Id = x.Loan_Grant_Id,
                    LoanGrant = x.Loan_Grant.Name_Nepali,
                    Demand_NoDemand_Id = x.Demand_NoDemand_Id,
                    DemandNoDdemand = x.Demand_NoDemand.Name_Nepali,
                    Amount = x.Amount,
                    Status = x.Status ?? false,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                    DemandLoan = x.Demand_NoDemand.Name_Nepali + " " + x.Loan_Grant.Name_Nepali,
                }).Where(x => x.DeletedDate == null).ToList();
                return AnumanitAayeSource;
            }
        }
        public AnumanitAayeSourceViewModel GetAnumanitAayeSource(int AnumanitAayeSourceId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                AnumanitAayeSourceViewModel model = new AnumanitAayeSourceViewModel();
                var data = ent.Anumanit_Aaye_Source.Where(x => x.Anumanit_Aaye_Source_Id == AnumanitAayeSourceId).Select(x => new AnumanitAayeSourceViewModel()
                {
                    Anumanit_Aaye_Source_Id = x.Anumanit_Aaye_Source_Id,
                    Fiscal_Year_Record_Id = x.Fiscal_Year_Record_Id,
                    Source_Id = x.Source_Id,
                    Source_Sub_Type_Id = x.Source_Sub_Type_Id,
                    Source_Type_Id = x.Source_Type_Id,
                    Loan_Grant_Id = x.Loan_Grant_Id,
                    Demand_NoDemand_Id = x.Demand_NoDemand_Id,
                    Amount = x.Amount,
                    Status = x.Status ?? false,
                }).SingleOrDefault();
                return data;
            }
        }
        public bool UpdateAnumanitAayeSource(AnumanitAayeSourceViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Anumanit_Aaye_Source.Where(x => x.Anumanit_Aaye_Source_Id == model.Anumanit_Aaye_Source_Id).SingleOrDefault();
                data.Anumanit_Aaye_Source_Id = model.Anumanit_Aaye_Source_Id;
                data.Fiscal_Year_Record_Id = model.Fiscal_Year_Record_Id;
                data.Source_Id = model.Source_Id;
                data.Source_Sub_Type_Id = model.Source_Sub_Type_Id;
                data.Source_Type_Id = model.Source_Type_Id;
                data.Loan_Grant_Id = model.Loan_Grant_Id;
                data.Demand_NoDemand_Id = model.Demand_NoDemand_Id;
                data.Amount = model.Amount;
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
        public bool DeleteAnumanitAayeSource(int AnumanitAayeSourceId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                AnumanitAayeSourceViewModel model = new AnumanitAayeSourceViewModel();
                var data = ent.Anumanit_Aaye_Source.Where(x => x.Anumanit_Aaye_Source_Id == AnumanitAayeSourceId).SingleOrDefault();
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

        public List<NewUserRegisterViewModel> GetUserList()
        {
            List<NewUserRegisterViewModel> list = new List<NewUserRegisterViewModel>();
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                list = (from wu in ent.WardUsers
                        join u in ent.AspNetUsers on wu.User_Id equals u.Id
                        join w in ent.OfficeSetups on wu.Ward_No equals w.OfficeId
                        select new NewUserRegisterViewModel()
                        {
                            Email = u.Email,
                          //  wardName = w.Ward_Name_Nepali,
                          OfficeName = w.OfficeName
                        }).ToList();
                return list;
            }
        }
        public List<NewUserRegisterViewModel> GetAdminList()
        {
            List<NewUserRegisterViewModel> list = new List<NewUserRegisterViewModel>();
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var adminEmails = ent.sp_GetAllAdmins().Select(x=> x).ToList();
                foreach (var adminEmail in adminEmails)
                {
                    var info = ent.UserExtraInfoes.Where(x=> x.Email == adminEmail).FirstOrDefault();
                    //var model = new NewUserRegisterViewModel() { Email = adminEmail};
                    if (info != null)
                    {
                        var model = new NewUserRegisterViewModel()
                        {
                            FullName = info.Name,
                            PhoneNo = info.PhoneNo,
                            Address = info.Address,
                            Code = info.Code,
                            NiyuktiMiti = info.NiyuktiMiti,
                            NiyuktiMitiEng = info.NiyuktiMitiEng,
                            PostId = info.PostId,
                            PostName = info.Post.Name,
                            Status = info.IsActive ? "Active" : "InActive",
                            Email = adminEmail
                        };
                        list.Add(model);
                    }
                }
                list = list.OrderBy(x=> x.PostId).ToList();
                return list;
            }
        }
    }
}