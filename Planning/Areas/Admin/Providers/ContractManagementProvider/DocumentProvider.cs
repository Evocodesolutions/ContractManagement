using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Xml.Linq;
using Planning.Areas.Admin.Models.ContractManagementViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Providers.ContractManagementProvider
{
    public class DocumentProvider
    {
        public List<DocumentTypeViewModel> GetAllDocumentTypes()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.DocumentTypes.Where(x => x.IsDeleted == false)
                    .Select(x => new DocumentTypeViewModel()
                    {
                        Id = x.Id,
                        DocumentTypeName = x.DocumentTypeName,
                        IsDeleted = x.IsDeleted,
                        CreatedBy = x.CreatedBy,
                        CreatedDate = x.CreatedDate,
                        ModifiedBy = x.ModifiedBy,
                        ModifiedDate = x.ModifiedDate
                    }).ToList();
                return data;
            }
        }
        public DocumentTypeViewModel GetDocumentTypeById(int? id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.DocumentTypes.Where(x => x.Id == id).Select(x => new DocumentTypeViewModel()
                {
                    Id = x.Id,
                    DocumentTypeName = x.DocumentTypeName,
                    IsDeleted = x.IsDeleted,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                    ModifiedBy = x.ModifiedBy,
                    ModifiedDate = x.ModifiedDate
                }).FirstOrDefault();
                return data;
            }
        }
        public int InsertUpdateDocumentType(DocumentTypeViewModel model)// 1 = true, 0 = false, 2 = Already Present Data
        {
            try
            {
                using (PLANNINGEntities ent = new PLANNINGEntities())
                {
                    if (model.Id > 0)
                    {
                        var name = ent.DocumentTypes.Where(x => x.DocumentTypeName == model.DocumentTypeName && x.Id != model.Id).Select(x => x.DocumentTypeName).FirstOrDefault();
                        var bt = ent.DocumentTypes.Where(x => x.Id == model.Id).FirstOrDefault();
                        if (bt != null && name != model.DocumentTypeName)
                        {
                            bt.DocumentTypeName = model.DocumentTypeName;
                            bt.ModifiedDate = DateTime.Now;

                            ent.Entry(bt).State = System.Data.Entity.EntityState.Modified;
                        }
                        else
                        {
                            return 2;
                        }
                    }
                    else
                    {
                        var name = ent.DocumentTypes.Any(x => x.DocumentTypeName == model.DocumentTypeName);
                        if (!name)
                        {
                            DocumentType bt = new DocumentType()
                            {
                                DocumentTypeName = model.DocumentTypeName,
                                CreatedDate = DateTime.Now,
                                IsDeleted = false,
                            };
                            ent.DocumentTypes.Add(bt);
                        }
                        else
                        {
                            return 2;
                        }
                    }
                    ent.SaveChanges();
                }
                return 1;
            }
            catch (Exception)
            {
                return 0;
            }
        }
        public bool IsDeletedDocumentType(int id)
        {
            try
            {
                using (var con = new PLANNINGEntities())
                {
                    var data = con.DocumentTypes.FirstOrDefault(x => x.Id == id);
                    if (data != null)
                    {
                        data.IsDeleted = true;

                        con.Entry(data).State = EntityState.Modified;
                        con.SaveChanges();
                        return true;
                    }

                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
        public List<DocumentViewModel> GetAllDocumentBySamjhautaId(int ProjectGendetailId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Documents.Where(x => x.IsDeleted == false && x.ProjectGendetailId == ProjectGendetailId)
                    .Select(x => new DocumentViewModel()
                    {
                        Id = x.Id,
                        DoucmentTypeId = x.DocumentTypeId,
                        ProjectGendetailId = x.ProjectGendetailId,
                        ImagePath = x.ImagePath,
                        IsDeleted = x.IsDeleted,
                        CreatedBy = x.CreatedBy,
                        CreatedDate = x.CreatedDate,
                        ModifiedBy = x.ModifiedBy,
                        ModifiedDate = x.ModifiedDate,
                    }).ToList();
                return data;
            }
        }
        public int UploadPlanningDocuments(DocumentViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Documents.Where(x => x.ProjectGendetailId == model.ProjectGendetailId && x.Id == model.Id).FirstOrDefault();
                if (data != null)
                {
                    ent.Documents.Remove(data);
                    ent.SaveChanges();
                }
                var Document = new Document()
                {
                    DocumentTypeId = model.DoucmentTypeId,
                    ProjectGendetailId = model.ProjectGendetailId,
                    IsDeleted = false,
                    ImagePath = model.ImagePath,
                    CreatedDate = DateTime.Now,
                };
                ent.Documents.Add(Document);
                int i = ent.SaveChanges();
                if (i > 0)
                    return 1;
                else
                    return 0;
            }
        }
        public int RemoveDocuments(int ProjectGendetailId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var i = 0;
                var data = ent.Documents.Where(x => x.ProjectGendetailId == ProjectGendetailId).ToList();
                if (data != null)
                {
                    foreach (var item in data)
                    {
                        ent.Documents.Remove(item);
                        i = ent.SaveChanges();
                    }
                }
                return i;
            }
        }
        public DocumentViewModel GetDocsId(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                DocumentViewModel data = ent.Documents.Where(x => x.Id == id).Select(x => new DocumentViewModel()
                {
                   ImagePath = x.ImagePath,
                   ProjectGendetailId=x.ProjectGendetailId,
                  
                }).FirstOrDefault();
                return data;
            }
        }
    }
}