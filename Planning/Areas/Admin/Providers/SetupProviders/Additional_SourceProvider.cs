using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class Additional_SourceProvider
    {
        public bool InsertAdditionalSource(Additional_SourceViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
             
                var AdditionalSource = new Additional_Source()
                {
                    AdditionalSourceName = model.AdditionalSourceName,
                    AdditionSourceType = model.AdditionSourceType,
                    Status = true,
                    createdBy = model.createdBy,
                    createddate = DateTime.Now,
                };
                ent.Additional_Source.Add(AdditionalSource);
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
        public List<Additional_SourceViewModel> AdditionalSourceList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<Additional_SourceViewModel> AdditionalSource = ent.Additional_Source.Select(x => new Additional_SourceViewModel()
                {
                  Additional_source_Id=x.Additional_source_Id,
                  AdditionSourceType=x.AdditionSourceType,
                  AdditionalSourceName=x.AdditionalSourceName,
                  Status=x.Status,
                  deletedBy=x.deletedBy,
                  DeletedDate=x.DeletedDate,
                  createdBy=x.createdBy,
                  updateDate=x.updateDate,
                  createddate=x.createddate,
                  updateBy=x.updateBy,
                }).Where(x => x.DeletedDate == null).ToList();
                return AdditionalSource;
            }
        }
        public Additional_SourceViewModel GetAdditionalSourceById(int Additional_source_Id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                Additional_SourceViewModel model = new Additional_SourceViewModel();
                var data = ent.Additional_Source.Where(x => x.Additional_source_Id == Additional_source_Id).Select(x => new Additional_SourceViewModel()
                {
                    Additional_source_Id=x.Additional_source_Id,
                    AdditionalSourceName=x.AdditionalSourceName,
                    AdditionSourceType=x.AdditionSourceType,
                    createdBy=x.createdBy,
                    createddate=x.createddate,
                    updateDate=x.updateDate,
                    updateBy=x.updateBy,
                    deletedBy=x.deletedBy,
                    DeletedDate=x.DeletedDate,
                    
                    Status = x.Status ?? false,
                }).FirstOrDefault();
                return data;
            }
        }
        public bool UpdateAdditionalSource(Additional_SourceViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Additional_Source.Where(x => x.Additional_source_Id == model.Additional_source_Id).FirstOrDefault();
                data.Additional_source_Id = model.Additional_source_Id;
                data.AdditionalSourceName = model.AdditionalSourceName;
                data.AdditionSourceType = model.AdditionSourceType;
              //  data.Status = model.Status;
              
                data.updateBy = model.updateBy;
                data.updateDate = DateTime.Now;
                int i = ent.SaveChanges();
                if (i > 0)
                    return true;
                else
                    return false;
            }
        }
        public bool DeleteAdditionalSource(int Additional_source_Id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                Additional_SourceViewModel model = new Additional_SourceViewModel();
                var data = ent.Additional_Source.Where(x => x.Additional_source_Id == Additional_source_Id).FirstOrDefault();
                data.deletedBy = model.deletedBy;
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