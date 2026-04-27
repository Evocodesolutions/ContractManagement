using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class FiscalYearRecordsProvider
    {
        public List<FiscalYearRecordsSetupViewModel> FiscalYearList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<FiscalYearRecordsSetupViewModel> List = ent.FiscalYearRecords.Select(x => new FiscalYearRecordsSetupViewModel()
                {
                    FiscalYearRecordId = x.FiscalYearRecordId,
                    Title = x.Title,
                    StartFrom = x.StartFrom,
                    EndOn = x.EndOn,
                    PreviousFiscalYearRecordId = x.PreviousFiscalYearRecordId,
                    isActive = x.isActive
                }).ToList();
                return List;
            }
        }
        public bool InsertFiscalYear(FiscalYearRecordsSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var objInsertFiscalYear = new FiscalYearRecord()
                {
                    Title = model.Title,
                    StartFrom = model.StartFrom,
                    EndOn = model.EndOn,
                    PreviousFiscalYearRecordId = model.PreviousFiscalYearRecordId,
                    isActive = model.isActive,
                    UNQRow = Guid.NewGuid(),
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                };
                ent.FiscalYearRecords.Add(objInsertFiscalYear);
                int i = ent.SaveChanges();
                if (i > 0)
                    return true;
                else
                    return false;
            }
        }
        public bool EditFiscalYear(int FyId, FiscalYearRecordsSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var objEditFiscalYear = ent.FiscalYearRecords.Where(x => x.FiscalYearRecordId == FyId).SingleOrDefault();
                objEditFiscalYear.Title = model.Title;
                objEditFiscalYear.StartFrom = model.StartFrom;
                objEditFiscalYear.EndOn = model.EndOn;
                objEditFiscalYear.PreviousFiscalYearRecordId = model.PreviousFiscalYearRecordId;
                objEditFiscalYear.isActive = model.isActive;
                objEditFiscalYear.UpdatedBy = model.UpdatedBy;
                objEditFiscalYear.updatedDate = DateTime.Now;
                int i = ent.SaveChanges();
                if (i > 0)
                    return true;
                else
                    return false;
            }
        }

        public bool DeleteFiscalYearRecord(int FyId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                DistrictSetupViewModel model = new DistrictSetupViewModel();
                var data = ent.FiscalYearRecords.Where(x => x.FiscalYearRecordId == FyId).SingleOrDefault();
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

        public bool activateFiscalyear(int FyId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                try
                {
                    DistrictSetupViewModel model = new DistrictSetupViewModel();
                    var data = ent.FiscalYearRecords.Where(x => x.FiscalYearRecordId == FyId).SingleOrDefault();
                    data.isActive = true;
                    var disactivate = ent.FiscalYearRecords.Where(x => x.FiscalYearRecordId != FyId).ToList();
                    foreach (var item in disactivate)
                    {
                        item.isActive = false;
                    }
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
                catch (Exception)
                {

                    return false;
                }
          
            }
        }
    }
}