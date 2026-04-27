using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class NirwachanChetraSetupProvider
    {
        public bool InsertNirwachanChetra(NirwachanChetraSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var Nirwachan_Chetra_SetupEntity = new Nirwachan_Chetra_Setup
                {
                    Nirwachan_Chetra_Name_Nepali = model.Nirwachan_Chetra_Name_Nepali,
                    Nirwachan_Chetra_Name_English = model.Nirwachan_Chetra_Name_English,
                    Municipality_Id = model.Municipality_Id,
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                };
                ent.Nirwachan_Chetra_Setup.Add(Nirwachan_Chetra_SetupEntity);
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
        public List<NirwachanChetraSetupViewModel> NirwachanChetraList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<NirwachanChetraSetupViewModel> NirwachanChetra = ent.Nirwachan_Chetra_Setup.Select(x => new NirwachanChetraSetupViewModel()
                {
                    Nirwachan_Chetra_Id = x.Nirwachan_Chetra_Id,
                    Municipality_Id = x.Municipality_Id ?? 0,
                    MunicipalityName = x.Municipality_Setup.Municipality_Name_Nepali,
                    Nirwachan_Chetra_Name_English = x.Nirwachan_Chetra_Name_English,
                    Nirwachan_Chetra_Name_Nepali = x.Nirwachan_Chetra_Name_Nepali,
                    Status = x.Status ?? false,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                }).Where(x => x.DeletedDate == null).ToList();
                return NirwachanChetra;
            }
        }
        public NirwachanChetraSetupViewModel GetNirwachanChetra(int NirwachanChetraId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                NirwachanChetraSetupViewModel model = new NirwachanChetraSetupViewModel();
                var data = ent.Nirwachan_Chetra_Setup.Where(x => x.Nirwachan_Chetra_Id == NirwachanChetraId).Select(x => new NirwachanChetraSetupViewModel()
                {
                    Nirwachan_Chetra_Id = x.Nirwachan_Chetra_Id,
                    Municipality_Id = x.Municipality_Id ?? 0,
                    MunicipalityName = x.Municipality_Setup.Municipality_Name_Nepali,
                    Nirwachan_Chetra_Name_English = x.Nirwachan_Chetra_Name_English,
                    Nirwachan_Chetra_Name_Nepali = x.Nirwachan_Chetra_Name_Nepali,
                    Status = x.Status ?? false,
                }).SingleOrDefault();
                return data;
            }
        }
        public bool UpdateNirwachanChetra(NirwachanChetraSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Nirwachan_Chetra_Setup.Where(x => x.Nirwachan_Chetra_Id == model.Nirwachan_Chetra_Id).SingleOrDefault();
                data.Nirwachan_Chetra_Id = model.Nirwachan_Chetra_Id;
                data.Municipality_Id = model.Municipality_Id;
                data.Nirwachan_Chetra_Name_English = model.Nirwachan_Chetra_Name_English;
                data.Nirwachan_Chetra_Name_Nepali = model.Nirwachan_Chetra_Name_Nepali;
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
        public bool DeleteNirwachanChetra(int NirwachanChetraId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                DepartmentSetupViewModel model = new DepartmentSetupViewModel();
                var data = ent.Nirwachan_Chetra_Setup.Where(x => x.Nirwachan_Chetra_Id == NirwachanChetraId).SingleOrDefault();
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