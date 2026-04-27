using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class BeneficiariesGroupSetupProvider
    {
        public bool InsertBeneficiariesGroupSetup(BeneficiariesGroupSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var Beneficiaries_Group_SetupEntity = new Beneficiaries_Group_Setup()
                {
                    Beneficiaries_Group_Name_English = model.Beneficiaries_Group_Name_English,
                    Beneficiaries_Group_Name_Nepali = model.Beneficiaries_Group_Name_Nepali,
                    Beneficiaries_Group_code = model.Beneficiaries_Group_code,
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                };
                ent.Beneficiaries_Group_Setup.Add(Beneficiaries_Group_SetupEntity);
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
        public List<BeneficiariesGroupSetupViewModel> BeneficiariesGroupList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<BeneficiariesGroupSetupViewModel> BeneficiariesGroup = ent.Beneficiaries_Group_Setup.Select(x => new BeneficiariesGroupSetupViewModel()
                {
                    Beneficiaries_Group_ID = x.Beneficiaries_Group_ID,
                    Beneficiaries_Group_Name_English = x.Beneficiaries_Group_Name_English,
                    Beneficiaries_Group_Name_Nepali = x.Beneficiaries_Group_Name_Nepali,
                    Beneficiaries_Group_code = x.Beneficiaries_Group_code,
                    Status = x.Status ?? false,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                }).Where(x => x.Status == true).ToList();
                return BeneficiariesGroup;
            }
        }
        public BeneficiariesGroupSetupViewModel GetBeneficiariesGroup(int BeneficiariesGroupId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                BeneficiariesGroupSetupViewModel model = new BeneficiariesGroupSetupViewModel();
                var data = ent.Beneficiaries_Group_Setup.Where(x => x.Beneficiaries_Group_ID == BeneficiariesGroupId).Select(x => new BeneficiariesGroupSetupViewModel()
                {
                    Beneficiaries_Group_ID = x.Beneficiaries_Group_ID,
                    Beneficiaries_Group_Name_English = x.Beneficiaries_Group_Name_English,
                    Beneficiaries_Group_Name_Nepali = x.Beneficiaries_Group_Name_Nepali,
                    Beneficiaries_Group_code = x.Beneficiaries_Group_code,
                    Status = x.Status ?? false,
                }).SingleOrDefault();
                return data;
            }
        }
        public bool UpdateBeneficiariesGroup(BeneficiariesGroupSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Beneficiaries_Group_Setup.Where(x => x.Beneficiaries_Group_ID == model.Beneficiaries_Group_ID).SingleOrDefault();
                data.Beneficiaries_Group_ID = model.Beneficiaries_Group_ID;
                data.Beneficiaries_Group_Name_English = model.Beneficiaries_Group_Name_English;
                data.Beneficiaries_Group_Name_Nepali = model.Beneficiaries_Group_Name_Nepali;
                data.Beneficiaries_Group_code = model.Beneficiaries_Group_code;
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
        public bool DeleteBeneficiariesGroup(int BeneficiariesGroupId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                BeneficiariesGroupSetupViewModel model = new BeneficiariesGroupSetupViewModel();
                var data = ent.Beneficiaries_Group_Setup.Where(x => x.Beneficiaries_Group_ID == BeneficiariesGroupId).SingleOrDefault();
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

    }
}