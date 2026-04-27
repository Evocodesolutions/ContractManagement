using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class RinAnudanSetupProvider
    {
        public bool InsertRinAnudan(RinAnudanSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var Loan_GrantEntity = new Loan_Grant()
                {
                    Name_English = model.Name_English,
                    Name_Nepali = model.Name_Nepali,
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                };
                ent.Loan_Grant.Add(Loan_GrantEntity);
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

        public List<RinAnudanSetupViewModel> RinAnudanList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<RinAnudanSetupViewModel> RinAnudan = ent.Loan_Grant.Select(x => new RinAnudanSetupViewModel()
                {
                    Loan_Grant_Id = x.Loan_Grant_Id,
                    Name_English = x.Name_English,
                    Name_Nepali = x.Name_Nepali,
                    Status = x.Status ?? false,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                }).Where(x => x.DeletedDate == null).ToList();
                return RinAnudan;
            }
        }
        public RinAnudanSetupViewModel GetRinAnudan(int RinAnudanId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                RinAnudanSetupViewModel model = new RinAnudanSetupViewModel();
                var data = ent.Loan_Grant.Where(x => x.Loan_Grant_Id == RinAnudanId).Select(x => new RinAnudanSetupViewModel()
                {
                    Loan_Grant_Id = x.Loan_Grant_Id,
                    Name_English = x.Name_English,
                    Name_Nepali = x.Name_Nepali,
                    Status = x.Status ?? false,
                }).SingleOrDefault();
                return data;
            }
        }

        public bool UpdateRinAnudan(RinAnudanSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Loan_Grant.Where(x => x.Loan_Grant_Id == model.Loan_Grant_Id).SingleOrDefault();
                data.Loan_Grant_Id = model.Loan_Grant_Id;
                data.Name_English = model.Name_English;
                data.Name_Nepali = model.Name_Nepali;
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
        public bool DeleteRinAnudan(int RinAnudanId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                RinAnudanSetupViewModel model = new RinAnudanSetupViewModel();
                var data = ent.Loan_Grant.Where(x => x.Loan_Grant_Id == RinAnudanId).SingleOrDefault();
                data.Status = model.Status;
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

    }
}