using Planning.Areas.Admin.Models.BhuktaniViewModel;
using Planning.Areas.Admin.Models.PlaningEntryViewModel;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Providers.BhuktaniProvider
{
    public class BhuktaniProvider
    {
        public List<PlanningEntryViewModel> PlanningEntryList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<PlanningEntryViewModel> Planning = ent.Planning_Entry.Select(x => new PlanningEntryViewModel()
                {
                    Planning_Entry_Id = x.Planning_Entry_Id,
                    FiscalYearRecordId = x.FiscalYearRecordId,
                    PlanningEntryType = x.PlanningEntryType,
                    WorkAreaName = x.Work_Area_setup.Work_Area_Name_Nepali,
                    FiscalYearRecord = x.FiscalYearRecord.Title,
                    //Project = x.Project_Setup.Project_Name_Nepali,
                    KhrachaEntry_Id = x.KhrachaEntry_Id,
                    PlanningId=x.Planning_Id??0,
                    WorkAreaId=x.WorkAreaId??0,
                    PlanningName = x.Planning_Setup.Planning_Name_Nepali,
                    State = x.State_Setup.State_Name_Nepali,
                    District = x.District_Setup.District_Name_Nepali,
                    Municipality = x.Municipality_Setup.Municipality_Name_Nepali,
                    Planning_Estimated_Amount = x.Planning_Estimated_Amount,
                    Planing_Entry_Acceptance = x.Planing_Entry_Acceptance ?? false,
                    Planning_Entry_Type = x.PlanningEntryType,
                    Status = x.Status ?? false,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                }).Where(x => x.DeletedDate == null).ToList();
                foreach (var item in Planning)
                {
                    var kharchalist = ent.Kharcha_Entry_Source_Detail.Where(x => x.Kharcha_Entry_Id == item.KhrachaEntry_Id).ToList();
                    string totalkhracha = "00";
                    foreach (var item2 in kharchalist)
                    {
                        decimal amount = 00;
                        decimal engNumber = Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(item2.Amount));
                        amount = Convert.ToDecimal(engNumber);
                        totalkhracha = (Convert.ToDecimal(totalkhracha) + amount).ToString();

                    }
                    item.TotalSpendinKhracha = Utility.NepaliEnglishNumber.English_Nepali(totalkhracha);

                }


                return Planning;
            }
        }
        public List<BhuktaniViewModel> GetBhuktaniByPlanningEntryId(int id)
        {
            PLANNINGEntities ent = new PLANNINGEntities();
            BhuktaniViewModel model = new BhuktaniViewModel();

            model.BhuktaniViewModelList = (from b in ent.Bhuktanis
                                           //join bDetail in ent.BhuktaniDetails on b.Bhuktani_Id equals bDetail.Bhuktani_Id into Bhuktanidetail
                                           //from bDetail in Bhuktanidetail.DefaultIfEmpty()
                                           where b.PlanningEntry_Id == id
                                           select new BhuktaniViewModel
                                           {
                                               Bhuktani_Id = b.Bhuktani_Id,
                                               PlanningEntry_Id = b.PlanningEntry_Id ?? 0,
                                               BhuktaniPrakarId = b.BhuktaniPrakar_Id ?? 0,
                                               BhuktaniDate = b.BhuktaniDate,
                                               FiscalYearId = b.FiscalYear_Id ?? 0,
                                               Status = b.Status ?? false,
                                               CreatedBy = b.CreatedBy ?? 0,
                                               CreatedDate = b.CreatedDate ?? DateTime.MinValue,
                                               UpdatedBy = b.UpdatedBy ?? 0,
                                               UpdatedDate = b.UpdatedDate ?? DateTime.MinValue,
                                               BhuktaniAmount = b.BhuktaniAmount,
                                               TaxAmount=b.TaxAmount,
                                               ActualBhuktaniAmount = b.ActualBhuktaniAmount,
                                               AnyaRaya=b.AnyaRaya,
                                               KamKoMulanakan=b.KamKoMuleanKan,
                                               
                                               //BhuktaniDetails_Id = bDetail.BhuktaniDetail_Id,
                                               //Karkatti_Id = bDetail.Karkatti_Id ?? 0,
                                               //KarkattiAmount = bDetail.KarkattiAmount,
                                               //KarkattiPercent = bDetail.KarkattiPercent ?? 0
                                           }).ToList();

            return model.BhuktaniViewModelList;
        }
        public List<BhuktaniViewModel> GetBhuktaniByBhuktaniId(int id)
        {
            PLANNINGEntities ent = new PLANNINGEntities();
            BhuktaniViewModel model = new BhuktaniViewModel();

            model.BhuktaniViewModelList = (from b in ent.Bhuktanis
                                           //join bDetail in ent.BhuktaniDetails on b.Bhuktani_Id equals bDetail.Bhuktani_Id into Bhuktanidetail
                                           //from bDetail in Bhuktanidetail.DefaultIfEmpty()
                                           where b.Bhuktani_Id == id
                                           select new BhuktaniViewModel
                                           {
                                               Bhuktani_Id = b.Bhuktani_Id,
                                               PlanningEntry_Id = b.PlanningEntry_Id ?? 0,
                                               BhuktaniPrakarId = b.BhuktaniPrakar_Id ?? 0,
                                               BhuktaniDate = b.BhuktaniDate,
                                               FiscalYearId = b.FiscalYear_Id ?? 0,
                                               Status = b.Status ?? false,
                                               CreatedBy = b.CreatedBy ?? 0,
                                               CreatedDate = b.CreatedDate ?? DateTime.MinValue,
                                               UpdatedBy = b.UpdatedBy ?? 0,
                                               UpdatedDate = b.UpdatedDate ?? DateTime.MinValue,
                                               BhuktaniAmount = b.BhuktaniAmount,
                                               checkBank=b.BhuktaniType,
                                               TaxAmount = b.TaxAmount,
                                               ActualBhuktaniAmount = b.ActualBhuktaniAmount,
                                               TechnicalAssessmenet=b.TechnicalAssessment,
                                               AnyaRaya=b.AnyaRaya
                                               //BhuktaniDetails_Id = bDetail.BhuktaniDetail_Id,
                                               //Karkatti_Id = bDetail.Karkatti_Id ?? 0,
                                               //KarkattiAmount = bDetail.KarkattiAmount,
                                               //KarkattiPercent = bDetail.KarkattiPercent ?? 0
                                           }).ToList();

            return model.BhuktaniViewModelList;
        }
        public BhuktaniViewModel GetBhuktaniModelByBhuktaniId(int id)
        {
            PLANNINGEntities ent = new PLANNINGEntities();
            BhuktaniViewModel model = new BhuktaniViewModel();

            model= (from b in ent.Bhuktanis
                     join  bDetails in ent.BhuktaniBankDetails on b.Bhuktani_Id equals bDetails.BhuktaniId into Bhuk
                    from ed in Bhuk.DefaultIfEmpty()
                    where b.Bhuktani_Id == id
                                           select new BhuktaniViewModel
                                           {
                                               Bhuktani_Id = b.Bhuktani_Id,
                                               PlanningEntry_Id = b.PlanningEntry_Id ?? 0,
                                               BhuktaniPrakarId = b.BhuktaniPrakar_Id ?? 0,
                                               BhuktaniDate = b.BhuktaniDate,
                                               FiscalYearId = b.FiscalYear_Id ?? 0,
                                               Status = b.Status ?? false,
                                               CreatedBy = b.CreatedBy ?? 0,
                                               CreatedDate = b.CreatedDate ?? DateTime.MinValue,
                                               UpdatedBy = b.UpdatedBy ?? 0,
                                               UpdatedDate = b.UpdatedDate ?? DateTime.MinValue,
                                               BhuktaniAmount = b.BhuktaniAmount,
                                               checkBank=b.BhuktaniType,
                                               TaxAmount = b.TaxAmount,
                                               ActualBhuktaniAmount = b.ActualBhuktaniAmount,
                                               AnyaRaya = b.AnyaRaya ,
                                               KamKoMulanakan=b.KamKoMuleanKan,
                                               TechnicalAssessmenet=b.TechnicalAssessment, 
                                               ReceivedBy = ed == null ? "n/a" : ed.ReceivedBy,
                                               ContactReceiver = ed == null ? "n/a" : ed.ContactNumber,
                                              // ed.ContactNumber                                                                                
                                           }).FirstOrDefault();

            return model;
        }
        public List<PlanningBhuktaniKatti> GetBhuktaniDetailByBhuktaniId(int id)
        {
            PLANNINGEntities ent = new PLANNINGEntities();
            BhuktaniViewModel model = new BhuktaniViewModel();

                    var l=        (from b in ent.BhuktaniDetails
                                              where b.Bhuktani_Id==id
                                              select new PlanningBhuktaniKatti
                                              {
                                                  Karkatti_Id=b.Karkatti_Id??0,
                                                  KarkattiAmount=b.KarkattiAmount,
                                                  KarkattiPercent=b.KarkattiPercent

                                              }).ToList();
            model.PlanningBhuktaniKattiList = l;

            return model.PlanningBhuktaniKattiList;
        }
        public List<PlanningEntryKarkati> GetPlanningEntryKarkatiListbyPlanningEntryId(int id)
        {
            PLANNINGEntities ent = new PLANNINGEntities();
            BhuktaniViewModel model = new BhuktaniViewModel();

            model.PlanningEntryKarkatiList = (from b in ent.PlaningEntry_karkat
                                              where b.PlaningEntry_Id == id
                                              select new PlanningEntryKarkati
                                              {
                                                  PlanningEntryKarkati_Id = b.PlaningEntry_karkat_Id,
                                                  Karkati_Id = b.Karkati_id ?? 0,
                                                  TaxName = b.TaxName,
                                                  TaxPercentage = b.Tax_Percentage,
                                                  TaxableAmount = b.tax_ableAmount,
                                                  TaxAmount = b.tax_Amount,
                                                  status = b.status ?? false,
                                                  isActive = b.isActive ?? false,
                                                  PlanningEntry_Id = b.PlaningEntry_Id ?? 0
                                              }).ToList();

            return model.PlanningEntryKarkatiList;
        }
        public int InsertBhuktani(BhuktaniViewModel model)
        {
            int bhuktaniId = 0;
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var BhuktaniEntity = new Bhuktani()
                {
                    PlanningEntry_Id = model.PlanningEntry_Id,
                    BhuktaniPrakar_Id = model.BhuktaniPrakarId,
                    FiscalYear_Id = model.FiscalYearId,
                    BhuktaniDate = model.BhuktaniDate,
                    BhuktaniAmount = model.BhuktaniAmount,
                    TaxAmount = model.TaxAmount,
                    TechnicalAssessment = model.TechnicalAssessmenet,
                    ActualBhuktaniAmount = model.ActualBhuktaniAmount,
                    AnyaRaya = model.AnyaRaya,
                    KamKoMuleanKan=model.KamKoMulanakan,
                    Status = model.Status,
                    BhuktaniType = model.checkBank,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now
                };
                ent.Bhuktanis.Add(BhuktaniEntity);
                ent.SaveChanges();
                bhuktaniId = BhuktaniEntity.Bhuktani_Id;
                if (model.PlanningBhuktaniKattiList != null)
                {
                    foreach (var item in model.PlanningBhuktaniKattiList)
                    {
                        var BhuktaniDetailEntity = new BhuktaniDetail()
                        {
                            Bhuktani_Id = bhuktaniId,
                            Karkatti_Id = item.Karkatti_Id,
                            KarkattiPercent = Convert.ToDouble(item.KarkattiPercent),
                            KarkattiAmount = item.KarkattiAmount,
                            CreatedBy = model.CreatedBy,
                            CreatedDate = DateTime.Now
                        };
                        ent.BhuktaniDetails.Add(BhuktaniDetailEntity);
                    }
                }
                if (model.BhuktaniBankDetailList != null)
                {
                    foreach (var item in model.BhuktaniBankDetailList)
                    {
                        var BhuktaniBankDetailEntity = new BhuktaniBankDetail()
                        {
                            BhuktaniId = bhuktaniId,
                            BankId = Convert.ToInt32(item.BankName),
                            ChequeNumber = item.ChequeNumber,
                            ReceivedBy = model.ReceivedBy,
                            ContactNumber = model.ContactReceiver
                        };
                        ent.BhuktaniBankDetails.Add(BhuktaniBankDetailEntity);
                    }
                }
                else
                {
                    var BhuktaniBankDetailEntity = new BhuktaniBankDetail()
                    {
                        BhuktaniId = bhuktaniId,
                        BankId = null,
                        ChequeNumber = null,
                        ReceivedBy = model.ReceivedBy,
                        ContactNumber = model.ContactReceiver
                    };
                    ent.BhuktaniBankDetails.Add(BhuktaniBankDetailEntity);
                }
                //int i = ent.SaveChanges();
                //if (i > 0)
                //{
                //    return bhuktaniId;
                //}
                //else
                //{
                //    return 0;
                //}
                ent.SaveChanges();
                return bhuktaniId;
            }
        }
        public bool UpdateBhuktani(BhuktaniViewModel model)
        {          
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var objBhutaniEntry = ent.Bhuktanis.Where(x => x.Bhuktani_Id == model.Bhuktani_Id).FirstOrDefault();
                objBhutaniEntry.Bhuktani_Id = model.Bhuktani_Id;
                objBhutaniEntry.BhuktaniPrakar_Id = model.BhuktaniPrakarId;
                objBhutaniEntry.BhuktaniDate = model.BhuktaniDate;
                objBhutaniEntry.FiscalYear_Id = model.FiscalYearId;
                objBhutaniEntry.BhuktaniAmount = model.BhuktaniAmount;
                objBhutaniEntry.BhuktaniType = model.checkBank;
                objBhutaniEntry.TechnicalAssessment = model.TechnicalAssessmenet;
                objBhutaniEntry.KamKoMuleanKan = model.KamKoMulanakan;
                objBhutaniEntry.AnyaRaya = model.AnyaRaya;
                objBhutaniEntry.Status = model.Status;
                objBhutaniEntry.TaxAmount = model.TaxAmount;
                objBhutaniEntry.ActualBhuktaniAmount = model.ActualBhuktaniAmount;
                objBhutaniEntry.UpdatedBy = model.UpdatedBy;
                objBhutaniEntry.UpdatedDate = DateTime.Now;

                var objBhuktaniDetailEntry = ent.BhuktaniDetails.Where(x => x.Bhuktani_Id == model.Bhuktani_Id).ToList();
                foreach(var item in objBhuktaniDetailEntry)
                {
                    ent.BhuktaniDetails.Remove(item);
                    ent.SaveChanges();
                }
                if (model.PlanningBhuktaniKattiList != null)
                {
                    foreach (var item in model.PlanningBhuktaniKattiList)
                    {
                        var BhuktaniDetailEntity = new BhuktaniDetail()
                        {
                            Bhuktani_Id = model.Bhuktani_Id,
                            Karkatti_Id = item.Karkatti_Id,
                            KarkattiPercent = Convert.ToDouble(item.KarkattiPercent),
                            KarkattiAmount = item.KarkattiAmount,
                            UpdatedBy = model.UpdatedBy,
                            UpdatedDate = DateTime.Now
                        };
                        ent.BhuktaniDetails.Add(BhuktaniDetailEntity);
                    }
                }
                var objBhuktaniBankDetailEntry = ent.BhuktaniBankDetails.Where(x => x.BhuktaniId == model.Bhuktani_Id).ToList();
                foreach (var item in objBhuktaniBankDetailEntry)
                {
                    ent.BhuktaniBankDetails.Remove(item);
                    ent.SaveChanges();
                }
                if (model.BhuktaniBankDetailList != null)
                {
                    foreach (var item in model.BhuktaniBankDetailList)
                    {
                        var BhuktaniBankDetailEntity = new BhuktaniBankDetail()
                        {
                            BhuktaniId = model.Bhuktani_Id,
                            BankId=Convert.ToInt32(item.BankName),
                            ChequeNumber=item.ChequeNumber,
                            ReceivedBy=model.ReceivedBy,
                            ContactNumber=model.ContactReceiver
                        };
                        ent.BhuktaniBankDetails.Add(BhuktaniBankDetailEntity);
                    }
                }
                else
                {
                    var BhuktaniBankDetailEntity = new BhuktaniBankDetail()
                    {
                        BhuktaniId = model.Bhuktani_Id,
                        BankId = null,
                        ChequeNumber =null,
                        ReceivedBy = model.ReceivedBy,
                        ContactNumber = model.ContactReceiver
                    };
                    ent.BhuktaniBankDetails.Add(BhuktaniBankDetailEntity);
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
        }
        public List<BhuktaniViewModel> GetOrganizationDtailForBhuktaniList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                BhuktaniViewModel model = new BhuktaniViewModel();
                List<BhuktaniViewModel> List = (from p in ent.Organization_Header_Setup
                                                select new BhuktaniViewModel
                                                {
                                                    Organization_Setup_Id = p.Organization_Setup_Id,
                                                    Organization_Name = p.Organization_Name,
                                                    Organization_Type = p.Organization_Type,
                                                    District_Name = p.District_Name,
                                                    State_Country = p.State_Country,
                                                }).ToList();
                return List;
            }
        }
        public List<BhuktaniViewModel> GetAdditionalSourceByPlanningEntryId(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                BhuktaniViewModel model = new BhuktaniViewModel();
                List<BhuktaniViewModel> List = (from p in ent.Project_Additional_source
                                                join pa in ent.Additional_Source on p.additional_SourceId equals pa.Additional_source_Id
                                                where p.PlaningEntry_id==id
                                                select new BhuktaniViewModel
                                                {
                                                    AdditionalSourceId=pa.Additional_source_Id,
                                                    ProjectAdditionalSourceId=p.Project_additional_source_Id,
                                                    SourceAmount=p.Amount,
                                                    AdditionalSourceName=pa.AdditionalSourceName,                                                  
                                                }).ToList();
                return List;
            }
        }
        public int GetPlanningEntryIdByBhuktaniId(int BhuktaniId)
        {
            int i = 0;
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                i = ent.Bhuktanis.Where(x => x.Bhuktani_Id == BhuktaniId).Select(x => x.PlanningEntry_Id).FirstOrDefault()??0;
                return i;
            }
        }
        public string GetPlanningEstimateAmountbyPlanningEntryId(int id)
        {
            using(PLANNINGEntities ent= new PLANNINGEntities())
            {
                string amount = ent.Planning_Entry.Where(x => x.Planning_Entry_Id == id).Select(x => x.Planning_Estimated_Amount).FirstOrDefault().ToString();
                return amount;
            }
        }
        public BhuktaniViewModel GetBudgetDetailByPlanningEntryId(int id)
        {
            using(PLANNINGEntities ent=new PLANNINGEntities())
            {
                BhuktaniViewModel model = new BhuktaniViewModel();
                model = (from a in ent.Planning_Entry
                         join k in ent.Kharcha_Entry on a.KhrachaEntry_Id equals k.Kharcha_Entry_Id
                         join b in ent.Budget_Setup on k.BudgetId equals b.Budget_Id
                         join sb in ent.Sub_Budget_Setup on k.SubBudgetId equals sb.Budget_Sub_Id
                         where a.Planning_Entry_Id==id
                         select new BhuktaniViewModel {
                             BudgetName=b.Budget_Name_Nepali,
                             BudgetTitleNo=b.Budget_Code,
                             SubBudgetName=sb.Budget_Sub_Id_Name_Nepali,
                             SubBudgetTitleNo=sb.Budget_Sub_Code
                         }).FirstOrDefault();
                return model;
            }
        }
        public BhuktaniViewModel GetKharchaEntryDetailByPlanningEntryId(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                BhuktaniViewModel model = new BhuktaniViewModel();
                model = (from a in ent.Planning_Entry
                         join k in ent.Kharcha_Entry on a.KhrachaEntry_Id equals k.Kharcha_Entry_Id                         
                         where a.Planning_Entry_Id == id
                         select new BhuktaniViewModel
                         {
                             BudgetName = k.Kharcha_Name_Nepali,
                             BudgetTitleNo = k.Kharcha_Code,
                         }).FirstOrDefault();
                return model;
            }
        }
        public BhuktaniViewModel GetUpabhoktaSamitiByPlanningEntryId(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                BhuktaniViewModel model = new BhuktaniViewModel();
                model = (from a in ent.Planning_Entry
                         join k in ent.Project_Contract_BasicInfo on a.Planning_Entry_Id equals k.Planning_Entry_Id
                         join o in ent.Organization_Detail_SetUp on k.Organization_Detail_Id equals o.Organization_Detail_Id
                         where a.Planning_Entry_Id == id
                         select new BhuktaniViewModel
                         {
                             UpabhoktaSamitiId = o.Organization_Detail_Id,
                             UpabhoktaSamitiName = o.Organization_Name_Nepali,
                         }).FirstOrDefault();
                if (model!=null)
                {
                model.member = ent.Organization_Upabhokta_Member_List.Where(x => x.Organization_Detail_Id == model.UpabhoktaSamitiId).ToList().Count;
                }
                else
                {
                    model = new BhuktaniViewModel();
                }
                return model;
            }
        }
        public List<BhuktaniViewModel> GetBhuktaniAllReport()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                BhuktaniViewModel model = new BhuktaniViewModel();
                List<BhuktaniViewModel> List = (from b in ent.Bhuktanis 
                                                join f in ent.FiscalYearRecords on b.FiscalYear_Id equals f.FiscalYearRecordId
                                                where f.isActive==true                                  
                         select new BhuktaniViewModel
                         {
                              Bhuktani_Id=b.Bhuktani_Id,
                              PlanningEntry_Id=b.PlanningEntry_Id??0,
                         }).GroupBy(x=>x.PlanningEntry_Id).Select(g => g.FirstOrDefault()).ToList();
                return List;
            }
        }
        public List<BhuktaniViewModel> GetBhuktaniBankDetailList(int id)
        {
            PLANNINGEntities ent = new PLANNINGEntities();
            BhuktaniViewModel model = new BhuktaniViewModel();

            model.BhuktaniBankDetailList = (from b in ent.BhuktaniBankDetails                                            
                                           where b.BhuktaniId== id
                                           select new BhuktaniViewModel
                                           {
                                               Bhuktani_Id = b.BhuktaniId ?? 0,
                                               BankName=b.BankId.ToString(),
                                               ChequeNumber=b.ChequeNumber,
                                               ReceivedBy=b.ReceivedBy,
                                               ContactReceiver=b.ContactNumber
                                           }).ToList();

            return model.BhuktaniBankDetailList;
        }
        public List<BhuktaniViewModel> GetBhuktaniDocumentList(int id)
        {
            PLANNINGEntities ent = new PLANNINGEntities();
            BhuktaniViewModel model = new BhuktaniViewModel();

            model.BhuktaniDocumentList = (from b in ent.BhuktaniDocuments
                                            where b.BhuktaniId == id
                                            select new BhuktaniViewModel
                                            {
                                                BhuktaniDocumentId=b.BhuktaniDocumentId,
                                                Bhuktani_Id = b.BhuktaniId ?? 0,
                                                fileLocation=b.filePath,
                                                fileDetail=b.fileDetail,
                                                fileGuid=b.DocumentName
                                            }).ToList();

            return model.BhuktaniDocumentList;
        }
        public bool DeleteBhuktani(BhuktaniViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
               
                var objBhuktaniDetailEntry = ent.BhuktaniDetails.Where(x => x.Bhuktani_Id == model.Bhuktani_Id).ToList();
                foreach (var item in objBhuktaniDetailEntry)
                {
                    ent.BhuktaniDetails.Remove(item);
                    ent.SaveChanges();
                }               
                var objBhuktaniBankDetailEntry = ent.BhuktaniBankDetails.Where(x => x.BhuktaniId == model.Bhuktani_Id).ToList();
                foreach (var item in objBhuktaniBankDetailEntry)
                {
                    ent.BhuktaniBankDetails.Remove(item);
                    ent.SaveChanges();
                }
                var BhuktaniEntity = ent.Bhuktanis.Where(x => x.Bhuktani_Id == model.Bhuktani_Id).ToList();
                foreach (var item in BhuktaniEntity)
                {
                    ent.Bhuktanis.Remove(item);
                    ent.SaveChanges();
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
        }


    }
}