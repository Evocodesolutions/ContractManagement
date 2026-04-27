using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Providers.PaymentTypeProvider
{
    public class PaymentTypeSetupProvider
    {
        public bool InsertPaymentTypeSetup(PaymentTypeSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var PaymentType_SetupEntity = new Payment_Type_Setup()
                {
                    Payment_Type_Code = model.Payment_Type_Code,
                    Payment_Type_Name_Nepali = model.Payment_Type_Name_Nepali,
                    Payment_Type_Name_English = model.Payment_Type_Name_English,
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                };
                ent.Payment_Type_Setup.Add(PaymentType_SetupEntity);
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

        public List<PaymentTypeSetupViewModel> PaymentTypeSetupViewModelList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<PaymentTypeSetupViewModel> PaymentTypeSetup = ent.Payment_Type_Setup.Select(x => new PaymentTypeSetupViewModel()
                {
                    Payment_Type_Id = x.Payment_Type_Id,
                    Payment_Type_Code = x.Payment_Type_Code,
                    Payment_Type_Name_English = x.Payment_Type_Name_English,
                    Payment_Type_Name_Nepali = x.Payment_Type_Name_Nepali,
                    Status = x.Status,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                }).Where(x => x.DeletedDate == null).ToList();
                return PaymentTypeSetup;
            }
        }

        public PaymentTypeSetupViewModel GetPaymentTypeSetup(int PaymentTypeId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                PaymentTypeSetupViewModel model = new PaymentTypeSetupViewModel();
                var data = ent.Payment_Type_Setup.Where(x => x.Payment_Type_Id == PaymentTypeId).Select(x => new PaymentTypeSetupViewModel()
                {
                    Payment_Type_Id = x.Payment_Type_Id,
                    Payment_Type_Code = x.Payment_Type_Code,
                    Payment_Type_Name_English = x.Payment_Type_Name_English,
                    Payment_Type_Name_Nepali = x.Payment_Type_Name_Nepali,
                    Status = x.Status,
                }).SingleOrDefault();
                return data;
            }
        }

        public bool UpdatePaymentTypeSetup(PaymentTypeSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Payment_Type_Setup.Where(x => x.Payment_Type_Id == model.Payment_Type_Id).SingleOrDefault();
                data.Payment_Type_Id = model.Payment_Type_Id;
                data.Payment_Type_Code = model.Payment_Type_Code;
                data.Payment_Type_Name_English = model.Payment_Type_Name_English;
                data.Payment_Type_Name_Nepali = model.Payment_Type_Name_Nepali;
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

        public bool DeletePaymentType(int PaymentTypeId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                PaymentTypeSetupViewModel model = new PaymentTypeSetupViewModel();
                var data = ent.Payment_Type_Setup.Where(x => x.Payment_Type_Id == PaymentTypeId).SingleOrDefault();
                data.DeletedBy = model.DeletedBy;
                data.DeletedDate = DateTime.Now;
                data.Status = model.Status;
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