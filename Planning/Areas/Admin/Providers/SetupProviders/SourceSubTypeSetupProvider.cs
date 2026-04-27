using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class SourceSubTypeSetupProvider
    {
        public bool InsertSourceSubType(SourceSubTypeSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var Source_Sub_TypeEntity = new Source_Sub_Type()
                {
                    Source_Id = model.Source_Id,
                    Source_Sub_Type_Name_English = model.Source_Sub_Type_Name_English,
                    Source_Sub_Type_Name_Nepali = model.Source_Sub_Type_Name_Nepali,
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                };
                ent.Source_Sub_Type.Add(Source_Sub_TypeEntity);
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

        public List<SourceSubTypeSetupViewModel> SourceSubTypeList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<SourceSubTypeSetupViewModel> SourceSubType = ent.Source_Sub_Type.Select(x => new SourceSubTypeSetupViewModel()
                {
                    Source_Sub_Type_Id = x.Source_Sub_Type_Id,
                    Source_Id = x.Source_Id,
                    SourceName = x.Source_Setup.Source_Name_Nepali,
                    Source_Sub_Type_Name_English = x.Source_Sub_Type_Name_English,
                    Source_Sub_Type_Name_Nepali = x.Source_Sub_Type_Name_Nepali,
                    Status = x.Status ?? false,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                }).Where(x => x.DeletedDate == null).ToList();
                return SourceSubType;
            }
        }
        public SourceSubTypeSetupViewModel GetSourceSubType(int SourceSubTypeId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                SourceSubTypeSetupViewModel model = new SourceSubTypeSetupViewModel();
                var data = ent.Source_Sub_Type.Where(x => x.Source_Sub_Type_Id == SourceSubTypeId).Select(x => new SourceSubTypeSetupViewModel()
                {
                    Source_Sub_Type_Id = x.Source_Sub_Type_Id,
                    Source_Id = x.Source_Id,
                    Source_Sub_Type_Name_English = x.Source_Sub_Type_Name_English,
                    Source_Sub_Type_Name_Nepali = x.Source_Sub_Type_Name_Nepali,
                    Status = x.Status ?? false,
                }).SingleOrDefault();
                return data;
            }
        }
        public bool UpdateSourceSubType(SourceSubTypeSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Source_Sub_Type.Where(x => x.Source_Sub_Type_Id == model.Source_Sub_Type_Id).SingleOrDefault();
                data.Source_Sub_Type_Id = model.Source_Sub_Type_Id;
                data.Source_Id = model.Source_Id;
                data.Source_Sub_Type_Name_English = model.Source_Sub_Type_Name_English;
                data.Source_Sub_Type_Name_Nepali = model.Source_Sub_Type_Name_Nepali;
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

        public bool DeleteSourceSubType(int SourceSubTypeId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                SourceSubTypeSetupViewModel model = new SourceSubTypeSetupViewModel();
                var data = ent.Source_Sub_Type.Where(x => x.Source_Sub_Type_Id == SourceSubTypeId).SingleOrDefault();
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