using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.PlaningEntryViewModel;
using Planning.Planning.Entities;
using Planning.Areas.Admin.Models.SetupViewModel;
using System.Data.Entity;
using System.Collections;
using System.Text.RegularExpressions;

namespace Planning.Areas.Admin.Providers.PlanningEntryProvider
{
    public class PlanningEntryProvider
    {
        public bool InsertPlanningEntry(PlanningEntryViewModel model)
        {
            int planningEntryId = 0;
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var Planning_EntryEntity = new Planning_Entry()
                {
                    FiscalYearRecordId = model.FiscalYearRecordId,
                    PlanningEntryType = model.PlanningEntryType,
                    WorkAreaId = model.WorkAreaId,
                    //Project_Id = model.Project_Id,
                    KhrachaEntry_Id = model.KhrachaEntry_Id,
                    Planning_Id = model.Planning_Id,
                    Karyakram_Id = model.Karyakram_Id,
                    State_Id = model.State_Id,
                    District_Id = model.District_Id,
                    Municipality_Id = model.Municipality_Id,
                    Executer_Id = model.Executer_Id,
                    Unit_Ikai_Id = model.Unit_Ikai_Id,
                    FilePath = model.FilePath,
                    OtherFile = model.OtherFile,
                    Planning_Estimated_Amount = model.Planning_Estimated_Amount,
                    Estimated_Days = model.Estimated_Days,
                    Quantity = model.Quantity,
                    Remarks = model.Remarks,
                    Chalu_Punji = model.Chalu_Punji,
                    //Planing_Entry_Acceptance=model.Planing_Entry_Acceptance,
                    //Status = model.Status,
                    Planing_Entry_Acceptance = true,
                    IsContractAwarded=false,
                    isVerified=false,
                    BhautiickLakchya=model.bahutickLakxya,
                    ProgressPercentage=model.ProgressPercentage,
                    AccepentanceHeading=model.AccepentanceHeading,
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                };
                ent.Planning_Entry.Add(Planning_EntryEntity);
                planningEntryId = Planning_EntryEntity.Planning_Entry_Id;

                foreach (var item in model.WardSetupViewModelList)
                {
                    var Planning_Entry_Ward_DetailEntity = new Planning_Entry_Ward_Detail()
                    {
                        Planning_Entry_Id = planningEntryId,
                        Ward_Id = item.Ward_Id,
                        Status = model.Status,
                        CreatedBy = model.CreatedBy,
                        CreatedDate = DateTime.Now,
                    };
                    ent.Planning_Entry_Ward_Detail.Add(Planning_Entry_Ward_DetailEntity);
                }

                foreach (var item in model.NirwachanChetraSetupViewModelList)
                {
                    var Planning_Entry_Nirwachan_Chetra_DetailEntity = new Planning_Entry_Nirwachan_Chetra_Detail()
                    {
                        Planning_Entry_Id = planningEntryId,
                        Nirwachan_Chetra_Id = item.Nirwachan_Chetra_Id,
                        Status = model.Status,
                        CreatedBy = model.CreatedBy,
                        CreatedDate = DateTime.Now,
                    };
                    ent.Planning_Entry_Nirwachan_Chetra_Detail.Add(Planning_Entry_Nirwachan_Chetra_DetailEntity);
                }

                foreach (var item in model.KriyakalapSetupViewModelList)
                {
                    var Planning_Entry_Kriyakalap_DetailEntity = new Planning_Entry_Kriyakalap_Detail()
                    {
                        Planning_Entry_Id = planningEntryId,
                        Kriyakalap_Id = item.Kriyakalap_Id,
                        Status = model.Status,
                        CreatedBy = model.CreatedBy,
                        CreatedDate = DateTime.Now,
                    };
                    ent.Planning_Entry_Kriyakalap_Detail.Add(Planning_Entry_Kriyakalap_DetailEntity);
                }
                foreach (var item in model.BudgetSetupViewModelList)
                {
                    var Planning_Entry_Budget_DetailEntity = new Planning_Entry_Budget_Detail()
                    {
                        Planning_Entry_Id = planningEntryId,
                        Budget_Id = item.Budget_Id,
                        Status = model.Status,
                        CreatedBy = model.CreatedBy,
                        CreatedDate = DateTime.Now,
                    };
                    ent.Planning_Entry_Budget_Detail.Add(Planning_Entry_Budget_DetailEntity);
                }

                var Planning_Entry_Budget_AcceptanceEntity = new Planning_Entry_Budget_Acceptance()
                {
                    Planning_Entry_Id = planningEntryId,
                    Planning_Estimated_Amount = model.Planning_Estimated_Amount,
                    Status = model.Status,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                };
                ent.Planning_Entry_Budget_Acceptance.Add(Planning_Entry_Budget_AcceptanceEntity);

                //if (model.BeneficiariesGroup != null)
                //{
                //    Planning_Entry_Beneficiaries_Detail bgd = new Planning_Entry_Beneficiaries_Detail();
                //    foreach (int bg in model.BeneficiariesGroup)
                //    {
                //        if (bg != 0)
                //        {
                //            bgd.Planning_Entry_Id = planningEntryId;
                //            bgd.Beneficiaries_Group_Id = bg;
                //            bgd.Status = model.Status;
                //            bgd.CreatedBy = model.CreatedBy;
                //            bgd.CreatedDate = DateTime.Now;
                //        }
                //        ent.Planning_Entry_Beneficiaries_Detail.Add(bgd);
                //    }
                //}
                if (model.BeneficiariesGroupList !=null)
                {
                    foreach (var item in model.BeneficiariesGroupList)
                    {
                        var Planning_Entry_Beneficiaries_DetailEntity = new Planning_Entry_Beneficiaries_Detail()
                        {
                            Planning_Entry_Id = planningEntryId,
                            Beneficiaries_Group_Id = item.BeneficiariesGroupId,
                            GharDhuri = item.GharDhuri,
                            TotalMale = item.TotalMale,
                            TotalFemale = item.TotalFemale,
                            TotalPopulation = item.TotalPopulation,
                            Status = true,
                            CreatedBy = model.CreatedBy,
                            CreatedDate = DateTime.Now,
                        };
                        ent.Planning_Entry_Beneficiaries_Detail.Add(Planning_Entry_Beneficiaries_DetailEntity);
                    }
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

        public bool UpdatePlanningEntry(PlanningEntryViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var objEditPlanningEntry = ent.Planning_Entry.Where(x => x.Planning_Entry_Id == model.Planning_Entry_Id).SingleOrDefault();
                objEditPlanningEntry.FiscalYearRecordId = model.FiscalYearRecordId;
                objEditPlanningEntry.PlanningEntryType = model.PlanningEntryType;
                objEditPlanningEntry.WorkAreaId = model.WorkAreaId;
                //objEditPlanningEntry.Project_Id = model.Project_Id;
                objEditPlanningEntry.Planning_Id = model.Planning_Id;
                objEditPlanningEntry.Karyakram_Id = model.Karyakram_Id;
                objEditPlanningEntry.Executer_Id = model.Executer_Id;
                objEditPlanningEntry.Unit_Ikai_Id = model.Unit_Ikai_Id;
                objEditPlanningEntry.State_Id = model.State_Id;
                objEditPlanningEntry.District_Id = model.District_Id;
                objEditPlanningEntry.Municipality_Id = model.Municipality_Id;
                objEditPlanningEntry.Planning_Estimated_Amount = model.Planning_Estimated_Amount;
                objEditPlanningEntry.Estimated_Days = model.Estimated_Days;
                objEditPlanningEntry.Quantity = model.Quantity;
                objEditPlanningEntry.Remarks = model.Remarks;
                //objEditPlanningEntry.Planing_Entry_Acceptance = model.Planing_Entry_Acceptance;
                //objEditPlanningEntry.Status = model.Status;
                objEditPlanningEntry.UpdatedBy = model.UpdatedBy;
                objEditPlanningEntry.BhautiickLakchya = model.bahutickLakxya;
                objEditPlanningEntry.AccepentanceHeading = model.AccepentanceHeading;
                objEditPlanningEntry.ProgressPercentage = model.ProgressPercentage;
                objEditPlanningEntry.UpdatedDate = DateTime.Now;

                if (model.FilePath != null)
                {
                    objEditPlanningEntry.FilePath = model.FilePath;
                }
                if (model.OtherFile != null)
                {
                    objEditPlanningEntry.OtherFile = model.OtherFile;
                }

                var objEditPlanningEntryWardDetail = ent.Planning_Entry_Ward_Detail.Where(x => x.Planning_Entry_Id == model.Planning_Entry_Id).ToList();
                foreach (var item in objEditPlanningEntryWardDetail)
                {
                    ent.Planning_Entry_Ward_Detail.Remove(item);
                    ent.SaveChanges();
                }

                foreach (var item in model.WardSetupViewModelList)
                {
                    var Planning_Entry_Ward_DetailEntity = new Planning_Entry_Ward_Detail()
                    {
                        Planning_Entry_Id = model.Planning_Entry_Id,
                        Ward_Id = item.Ward_Id,
                        Status = model.Status,
                        CreatedBy = model.CreatedBy,
                        CreatedDate = DateTime.Now,
                    };
                    ent.Planning_Entry_Ward_Detail.Add(Planning_Entry_Ward_DetailEntity);
                }

                var objEditPlanningEntryNirwachanChetraDetail = ent.Planning_Entry_Nirwachan_Chetra_Detail.Where(x => x.Planning_Entry_Id == model.Planning_Entry_Id).ToList();
                foreach (var item in objEditPlanningEntryNirwachanChetraDetail)
                {
                    ent.Planning_Entry_Nirwachan_Chetra_Detail.Remove(item);
                    ent.SaveChanges();
                }
                foreach (var item in model.NirwachanChetraSetupViewModelList)
                {
                    var Planning_Entry_Nirwachan_Chetra_DetailEntity = new Planning_Entry_Nirwachan_Chetra_Detail()
                    {
                        Planning_Entry_Id = model.Planning_Entry_Id,
                        Nirwachan_Chetra_Id = item.Nirwachan_Chetra_Id,
                        Status = model.Status,
                        CreatedBy = model.CreatedBy,
                        CreatedDate = DateTime.Now,
                    };
                    ent.Planning_Entry_Nirwachan_Chetra_Detail.Add(Planning_Entry_Nirwachan_Chetra_DetailEntity);
                }

                var objEditPlanningEntryKriyakalapDetail = ent.Planning_Entry_Kriyakalap_Detail.Where(x => x.Planning_Entry_Id == model.Planning_Entry_Id).ToList();
                foreach (var item in objEditPlanningEntryKriyakalapDetail)
                {
                    ent.Planning_Entry_Kriyakalap_Detail.Remove(item);
                    ent.SaveChanges();
                }
                foreach (var item in model.KriyakalapSetupViewModelList)
                {
                    var Planning_Entry_Kriyakalap_DetailEntity = new Planning_Entry_Kriyakalap_Detail()
                    {
                        Planning_Entry_Id = model.Planning_Entry_Id,
                        Kriyakalap_Id = item.Kriyakalap_Id,
                        Status = model.Status,
                        CreatedBy = model.CreatedBy,
                        CreatedDate = DateTime.Now,
                    };
                    ent.Planning_Entry_Kriyakalap_Detail.Add(Planning_Entry_Kriyakalap_DetailEntity);
                }

                var objEditPlanningEntryBudgetAcceptance = ent.Planning_Entry_Budget_Acceptance.Where(x => x.Planning_Entry_Id == model.Planning_Entry_Id).ToList();
                foreach (var item in objEditPlanningEntryBudgetAcceptance)
                {
                    ent.Planning_Entry_Budget_Acceptance.Remove(item);
                    ent.SaveChanges();
                }
                var Planning_Entry_Budget_AcceptanceEntity = new Planning_Entry_Budget_Acceptance()
                {
                    Planning_Entry_Id = model.Planning_Entry_Id,
                    Planning_Estimated_Amount = model.Planning_Estimated_Amount,
                    Status = model.Status,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                };
                ent.Planning_Entry_Budget_Acceptance.Add(Planning_Entry_Budget_AcceptanceEntity);

                
                     var objPlanning_Entry_Beneficiaries_Detail = ent.Planning_Entry_Beneficiaries_Detail.Where(x => x.Planning_Entry_Id == model.Planning_Entry_Id).ToList();
                foreach (var item in objPlanning_Entry_Beneficiaries_Detail)
                {
                    ent.Planning_Entry_Beneficiaries_Detail.Remove(item);
                    ent.SaveChanges();
                }
                if (model.BeneficiariesGroupList!=null && model.BeneficiariesGroupList.Count>0)
                {
                    foreach (var item in model.BeneficiariesGroupList)
                    {
                        var Planning_Entry_Beneficiaries_DetailEntity = new Planning_Entry_Beneficiaries_Detail()
                        {
                            Planning_Entry_Id = model.Planning_Entry_Id,
                            Beneficiaries_Group_Id = item.BeneficiariesGroupId,
                            GharDhuri = item.GharDhuri,
                            TotalMale = item.TotalMale,
                            TotalFemale = item.TotalFemale,
                            TotalPopulation = item.TotalPopulation,
                            Status = true,
                            CreatedBy = model.CreatedBy,
                            CreatedDate = DateTime.Now,
                        };
                        ent.Planning_Entry_Beneficiaries_Detail.Add(Planning_Entry_Beneficiaries_DetailEntity);
                    }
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

        public bool DeleteProjectEntry(int PlanningEntryId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                PlanningEntryViewModel model = new PlanningEntryViewModel();
                var data = ent.Planning_Entry.Where(x => x.Planning_Entry_Id == PlanningEntryId).SingleOrDefault();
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

        public bool aprovedProjectEntry(int PlanningEntryId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                PlanningEntryViewModel model = new PlanningEntryViewModel();
                var data = ent.Planning_Entry.Where(x => x.Planning_Entry_Id == PlanningEntryId).SingleOrDefault();
                //data.DeletedBy = model.DeletedBy;
                //data.DeletedDate = DateTime.Now;
                data.Planing_Entry_Acceptance = true;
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
        public List<PlanningEntryViewModel> GetPlanningEntry(int PlanningEntryId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                PlanningEntryViewModel model = new PlanningEntryViewModel();
                List<PlanningEntryViewModel> List = (from p in ent.Planning_Entry
                                                     where p.Planning_Entry_Id == PlanningEntryId
                                                     select new PlanningEntryViewModel()
                                                     {
                                                         Planning_Entry_Id = p.Planning_Entry_Id,
                                                         FiscalYearRecordId = p.FiscalYearRecordId,
                                                         PlanningEntryType=p.PlanningEntryType,
                                                         WorkAreaId=p.WorkAreaId,

                                                         //Project_Id = p.Project_Id,
                                                         PlanningId=p.Planning_Id??0,
                                                         Planning_Id=p.Planning_Id,
                                                         Karyakram_Id = p.Karyakram_Id,
                                                         State_Id = p.State_Id,
                                                         District_Id = p.District_Id,
                                                         Municipality_Id = p.Municipality_Id,
                                                         Executer_Id = p.Executer_Id,
                                                         Unit_Ikai_Id = p.Unit_Ikai_Id,
                                                         FilePath = p.FilePath,
                                                         OtherFile = p.OtherFile,
                                                         Planning_Estimated_Amount = p.Planning_Estimated_Amount,
                                                         Estimated_Days = p.Estimated_Days,
                                                         Quantity = p.Quantity,
                                                         Remarks = p.Remarks,
                                                         Planing_Entry_Acceptance = p.Planing_Entry_Acceptance ?? false,
                                                         Chalu_Punji=p.Chalu_Punji??0,
                                                         Status = p.Status ?? false,
                                                         bahutickLakxya=p.BhautiickLakchya,
                                                         AccepentanceHeading=p.AccepentanceHeading,
                                                         ProgressPercentage=p.ProgressPercentage
                                                     }).ToList();
                return List;
            }
        }
        public PlanningEntryViewModel GetWardListFromMunicipalityId(int id)
        {
            PLANNINGEntities ent = new PLANNINGEntities();
            PlanningEntryViewModel model = new PlanningEntryViewModel();

            model.WardSetupViewModelList = (from e in ent.Ward_Setup
                                            join o in ent.OfficeSetups on e.Ward_Id equals o.OfficeId
                                            where e.DeletedDate == null && e.Municipality_Id == id
                                            select new WardSetupViewModel
                                            {
                                                Ward_Id = e.Ward_Id,
                                                Ward_Name_Nepali = e.Ward_Name_Nepali,
                                                OfficeName = o.OfficeName,
                                            }).ToList();

            model.NirwachanChetraSetupViewModelList = (from e in ent.Nirwachan_Chetra_Setup
                                                       where e.DeletedDate == null && e.Municipality_Id == id
                                                       select new NirwachanChetraSetupViewModel
                                                       {
                                                           Nirwachan_Chetra_Id = e.Nirwachan_Chetra_Id,
                                                           Nirwachan_Chetra_Name_Nepali = e.Nirwachan_Chetra_Name_Nepali,
                                                       }).ToList();
            return model;
        }

        public PlanningEntryViewModel GetKriyakalapListFromKaryakaramId(int id)
        {
            PLANNINGEntities ent = new PLANNINGEntities();
            PlanningEntryViewModel model = new PlanningEntryViewModel();

            model.KriyakalapSetupViewModelList = (from k in ent.Kriyakalap_Setup
                                                  where k.DeletedDate == null && k.Karyakram_Id == id
                                                  select new KriyakalapSetupViewModel
                                                  {
                                                      Kriyakalap_Id = k.Kriyakalap_Id,
                                                      Kriyakalap_Name_Nepali = k.Kriyakalap_Name_Nepali,
                                                  }).ToList();
            return model;
        }

        public List<WardSetupViewModel> PopulateCheckedWard(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<WardSetupViewModel> List = ent.Planning_Entry_Ward_Detail.Where(x => x.Planning_Entry_Id == id).Select(x => new WardSetupViewModel()
                {
                    Ward_Id = x.Ward_Id ?? 0
                }).ToList();
                return List;
            }
        }

        public List<WardSetupViewModel> PopulateWard(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<WardSetupViewModel> List = ent.Ward_Setup.Where(x => x.Municipality_Id == id && x.Status==true).Select(x => new WardSetupViewModel()
                {
                    Ward_Id = x.Ward_Id,
                    Ward_Name_Nepali = x.Ward_Name_Nepali,
                }).ToList();
                return List;
            }
        }

        public List<NirwachanChetraSetupViewModel> PopulateCheckedNirwachanChetra(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<NirwachanChetraSetupViewModel> List = ent.Planning_Entry_Nirwachan_Chetra_Detail.Where(x => x.Planning_Entry_Id == id).Select(x => new NirwachanChetraSetupViewModel()
                {
                    Nirwachan_Chetra_Id = x.Nirwachan_Chetra_Id ?? 0
                }).ToList();
                return List;
            }
        }
        public List<NirwachanChetraSetupViewModel> PopulateNirwachanChetra(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<NirwachanChetraSetupViewModel> List = ent.Nirwachan_Chetra_Setup.Where(x => x.Municipality_Id == id).Select(x => new NirwachanChetraSetupViewModel()
                {
                    Nirwachan_Chetra_Id = x.Nirwachan_Chetra_Id,
                    Nirwachan_Chetra_Name_Nepali = x.Nirwachan_Chetra_Name_Nepali,
                }).ToList();
                return List;
            }
        }

        public List<KriyakalapSetupViewModel> PopulateCheckedKriyakalap(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<KriyakalapSetupViewModel> List = ent.Planning_Entry_Kriyakalap_Detail.Where(x => x.Planning_Entry_Id == id).Select(x => new KriyakalapSetupViewModel()
                {
                    Kriyakalap_Id = x.Kriyakalap_Id ?? 0
                }).ToList();
                return List;
            }
        }
        public List<KriyakalapSetupViewModel> PopulateKriyakalap(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<KriyakalapSetupViewModel> List = ent.Kriyakalap_Setup.Where(x => x.Karyakram_Id == id).Select(x => new KriyakalapSetupViewModel()
                {
                    Kriyakalap_Id = x.Kriyakalap_Id,
                    Kriyakalap_Name_Nepali = x.Kriyakalap_Name_Nepali,
                }).ToList();
                return List;
            }
        }


        public List<PlanningEntryViewModel> PlanningEntryList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<PlanningEntryViewModel> Planning = ent.Planning_Entry.Select(x => new PlanningEntryViewModel()
                {
                    Planning_Entry_Id = x.Planning_Entry_Id,
                    FiscalYearRecordId = x.FiscalYearRecordId,
                    PlanningEntryType=x.PlanningEntryType,
                    WorkAreaId=x.WorkAreaId,
                    WorkAreaName=x.Work_Area_setup.Work_Area_Name_Nepali,
                    FiscalYearRecord = x.FiscalYearRecord.Title,
                    KaryekamName=x.Karyakram_Setup.Karyakram_Name_Nepali,
                    PlanningId=x.Planning_Id??0,
                    //Project = x.Project_Setup.Project_Name_Nepali,
                    KhrachaEntry_Id=x.KhrachaEntry_Id,
                    PlanningName=x.Planning_Setup.Planning_Name_Nepali,
                    State = x.State_Setup.State_Name_Nepali,
                    District = x.District_Setup.District_Name_Nepali,
                    Municipality = x.Municipality_Setup.Municipality_Name_Nepali,
                    Planning_Estimated_Amount = x.Planning_Estimated_Amount,
                    Planing_Entry_Acceptance = x.Planing_Entry_Acceptance ?? false,
                    Planning_Entry_Type=x.PlanningEntryType,
                    isverified=x.isVerified,
                    iscontractAwarded=x.IsContractAwarded,
                    isCompleted=x.isCompleted,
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
        public bool UpdatePlanningEntryAcceptance(PlanningEntryViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var objEditPlanningEntry = ent.Planning_Entry.Where(x => x.Planning_Entry_Id == model.Planning_Entry_Id).SingleOrDefault();
                objEditPlanningEntry.Planning_Estimated_Amount = model.Planning_Estimated_Amount;
                objEditPlanningEntry.Planing_Entry_Acceptance = model.Planing_Entry_Acceptance;
                objEditPlanningEntry.Status = model.Status;
                objEditPlanningEntry.UpdatedBy = model.UpdatedBy;
                objEditPlanningEntry.UpdatedDate = DateTime.Now;

                foreach (var item in model.BausiNoList)
                {
                    var Planning_Source_ApprovalEntity = new Planning_Source_Approval()
                    {
                        Planning_Entry_Id = model.Planning_Entry_Id,
                        Source_Id=item.SourceId,
                        Source_Type_Id=item.SourceTypeId,
                        Sub_Budget_Id = item.subBudgetId,
                        Bausi_No = Utility.CommonUtility.GetBausiUpaSirskikNoById(item.subBudgetId),
                        //Chalu_Punji=item.Chalu_Punji,
                        Status = true,
                        CreatedBy = model.CreatedBy,
                        CreatedDate = DateTime.Now,
                    };
                    ent.Planning_Source_Approval.Add(Planning_Source_ApprovalEntity);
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

        public List<PlanningEntryViewModel> PlanningEntryReport(int? FiscalYearRecordId, string source, int? WorkArea, int? Planning, int? NirwachanChetra, int? BeneficiariesGroup)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                PlanningEntryViewModel model = new PlanningEntryViewModel();
                List<PlanningEntryViewModel> listResult = (from s in ent.Planning_Entry
                                                           join psa in ent.Planning_Source_Approval on s.Planning_Entry_Id equals psa.Planning_Entry_Id into sourcegroup
                                                           from psa in sourcegroup.DefaultIfEmpty()
                                                           join pebd in ent.Planning_Entry_Beneficiaries_Detail on s.Planning_Entry_Id equals pebd.Planning_Entry_Id into beneficiaries
                                                           from pebd in beneficiaries.DefaultIfEmpty()
                                                           join nc in ent.Planning_Entry_Nirwachan_Chetra_Detail on s.Planning_Entry_Id equals nc.Planning_Entry_Id into nirwachan
                                                           from nc in nirwachan.DefaultIfEmpty()
                                                           join ps in ent.Project_Setup on s.Project_Id equals ps.Project_ID into project
                                                           from ps in project.DefaultIfEmpty()
                                                           join plan in ent.Planning_Setup on ps.Project_ID equals plan.Project_ID into planning
                                                           from plan in planning.DefaultIfEmpty()
                                                           select new PlanningEntryViewModel()
                                                           {
                                                               Planning_Entry_Id = s.Planning_Entry_Id,
                                                               FiscalYearRecordId = s.FiscalYearRecordId,
                                                               FiscalYearRecord = s.FiscalYearRecord.Title,
                                                               Project = s.Project_Setup.Project_Name_Nepali,
                                                               KaryakramNepali = s.Karyakram_Setup.Karyakram_Name_Nepali,
                                                               Executer = s.Executer_Setup.Executer_Name_Nepali,
                                                               UnitIkai = s.Unit_Ikai_Setup.Unit_Ikai_Name_Nepali,
                                                               State = s.State_Setup.State_Name_Nepali,
                                                               District = s.District_Setup.District_Name_Nepali,
                                                               Municipality = s.Municipality_Setup.Municipality_Name_Nepali,
                                                               FilePath = s.FilePath,
                                                               OtherFile = s.OtherFile,
                                                               Planning_Estimated_Amount = s.Planning_Estimated_Amount,
                                                               Estimated_Days = s.Estimated_Days,
                                                               Quantity = s.Quantity,
                                                               Remarks = s.Remarks,
                                                               Planing_Entry_Acceptance = s.Planing_Entry_Acceptance ?? false,
                                                               NirwachanChetraName = nc.Nirwachan_Chetra_Setup.Nirwachan_Chetra_Name_Nepali,
                                                               WorkAreaName = ps.Work_Area_setup.Work_Area_Name_Nepali,
                                                               PlanningName = plan.Planning_Name_Nepali,
                                                               BeneficiariesGroupName = pebd.Beneficiaries_Group_Setup.Beneficiaries_Group_Name_Nepali,
                                                               SourceAmount = psa.Amount ?? 0,

                                                               DeletedDate = s.DeletedDate,

                                                               SourceTypeId = psa == null ? 0 : psa.Source_Type_Id,
                                                               LoanGrantId = psa == null ? 0 : psa.Loan_Grant ?? 0,
                                                               DemandNoDemandId = psa == null ? 0 : psa.Demand_NoDemand ?? 0,
                                                               BeneficiariesGroupId = pebd == null ? 0 : pebd.Beneficiaries_Group_Id ?? 0,
                                                               NirwachanChetraId = nc == null ? 0 : nc.Nirwachan_Chetra_Id ?? 0,
                                                               WorkAreaId = ps == null ? 0 : ps.Work_Area_ID,
                                                               PlanningId = plan == null ? 0 : plan.Plannning_ID, 

                                                               //SourceTypeId = psa.Source_Type_Id,
                                                               //LoanGrantId = psa.Loan_Grant??0,
                                                               //DemandNoDemandId = psa.Demand_NoDemand??0,
                                                               //BeneficiariesGroupId = pebd.Beneficiaries_Group_Id??0,
                                                               //NirwachanChetraId = nc.Nirwachan_Chetra_Id??0,
                                                               //WorkAreaId = ps.Work_Area_ID,
                                                               //PlanningId = plan.Plannning_ID,
                                                           }).Where(x => x.DeletedDate == null).ToList();

                if (!String.IsNullOrEmpty(FiscalYearRecordId.ToString()))
                {
                    listResult = listResult.Where(x => x.FiscalYearRecordId == FiscalYearRecordId).ToList();
                }
                if (!String.IsNullOrEmpty(source))
                {
                    listResult = listResult.Where(x => x.Project.Contains(source)).ToList();
                }
                if (!String.IsNullOrEmpty(WorkArea.ToString()))
                {
                    listResult = listResult.Where(x => x.WorkAreaId == WorkArea).ToList();
                }
                if (!String.IsNullOrEmpty(Planning.ToString()))
                {
                    listResult = listResult.Where(x => x.PlanningId == Planning).ToList();
                }
                if (!String.IsNullOrEmpty(NirwachanChetra.ToString()))
                {
                    listResult = listResult.Where(x => x.NirwachanChetraId == NirwachanChetra).ToList();
                }
                if (!String.IsNullOrEmpty(BeneficiariesGroup.ToString()))
                {
                    listResult = listResult.Where(x => x.BeneficiariesGroupId == BeneficiariesGroup).ToList();
                }

                return listResult;
            }
        }

        public List<PlanningEntryViewModel> GetPlanningEntryAcceptanceBausiList(int planningEntryId, int fiscalYearRecordId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                PlanningEntryViewModel model = new PlanningEntryViewModel();
                List<PlanningEntryViewModel> List = (from p in ent.Planning_Entry
                                                     join ps in ent.Planning_Source_Approval on p.Planning_Entry_Id equals ps.Planning_Entry_Id
                                                     where p.Planning_Entry_Id == planningEntryId && p.FiscalYearRecordId == fiscalYearRecordId
                                                     select new PlanningEntryViewModel()
                                                     {
                                                         Planning_Entry_Id = ps.Planning_Entry_Id ?? 0,
                                                         FiscalYearRecordId = p.FiscalYearRecordId,
                                                         subBudgetId = ps.Sub_Budget_Id ?? 0,
                                                         SourceBausiNo = ps.Bausi_No,
                                                         SourceId=ps.Source_Id??0,
                                                         SourceTypeId=ps.Source_Type_Id??0,
                                                         //Chalu_Punji=ps.Chalu_Punji??0,
                                                         PlanningEntryType=p.PlanningEntryType,
                                                     }).ToList();
                return List;
            }
        }

        public List<PlanningEntryViewModel> GetBeneficiariesGroupList(int PlanningEntryId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<PlanningEntryViewModel> List = ent.Planning_Entry_Beneficiaries_Detail.Where(x => x.Planning_Entry_Id == PlanningEntryId).Select(x => new PlanningEntryViewModel()
                {
                    ProjectEntryBeneficiariesDetailId = x.Project_Entry_Beneficiaries_Detail_Id,
                    Planning_Entry_Id = x.Planning_Entry_Id??0,
                    BeneficiariesGroupId=x.Beneficiaries_Group_Id??0,
                    BeneficiariesGroupName=x.Beneficiaries_Group_Setup.Beneficiaries_Group_Name_Nepali,
                    GharDhuri=x.GharDhuri??0,
                    TotalMale=x.TotalMale??0,
                    TotalFemale=x.TotalFemale??0,
                    TotalPopulation=x.TotalPopulation??0,
                }).ToList();
                return List;
            }
        }
        public List<PlanningEntryViewModel> GetBeneficiariesGroupList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<PlanningEntryViewModel> List = ent.Planning_Entry_Beneficiaries_Detail.Where(x => x.DeletedDate == null).Select(x => new PlanningEntryViewModel()
                {
                    ProjectEntryBeneficiariesDetailId = x.Project_Entry_Beneficiaries_Detail_Id,
                    Planning_Entry_Id = x.Planning_Entry_Id ?? 0,
                    BeneficiariesGroupId = x.Beneficiaries_Group_Id ?? 0,
                    BeneficiariesGroupName = x.Beneficiaries_Group_Setup.Beneficiaries_Group_Name_Nepali,
                    GharDhuri = x.GharDhuri ?? 0,
                    TotalMale = x.TotalMale ?? 0,
                    TotalFemale = x.TotalFemale ?? 0,
                    TotalPopulation = x.TotalPopulation ?? 0,
                }).ToList();
                return List;
            }
        }
        public bool ChangeProjectCmpletionStatus(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                //ProjectsSetupViewModel model = new ProjectsSetupViewModel();
                var data = ent.Planning_Entry.Where(x => x.Planning_Entry_Id == id).FirstOrDefault();
                if (data!=null)
                {
                    if (data.isCompleted==true)
                    {
                        data.isCompleted = false;
                    }
                    else
                    {
                        data.isCompleted = true;
                    }
               
               // data.KaryadeshDate = DateTime.UtcNow.ToString("yyyy-MM-dd");
                //  data.ContractAwardedDate = DateTime.UtcNow;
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
                else
                {
                    return false;
                }

            }
        }
        //added for extendedDate
        public bool insertUpdate(EndDtaeExtended model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                //if (model.EndDtaeExtendedList.Any())
                //{
                    try
                    {
                        var memberlist = ent.Planning_ExtendedDate.Where(x => x.Planning_Entry.Planning_Entry_Id == model.Planning_Entry_Id).ToList();
                        foreach (var item in memberlist)
                        {
                            ent.Planning_ExtendedDate.Remove(item);
                            ent.SaveChanges();
                        }
                        foreach (var item in model.EndDtaeExtendedList)
                        {
                            var isdates = Regex.IsMatch(item.Enddate, @"([12]\d{3}-(0[1-9]|1[0-2])-(0[1-9]|[12]\d|3[01]))");
                            if (isdates==true)
                            {
                                var obj = new Planning_ExtendedDate()
                                {
                                    PlanningId = model.Planning_Entry_Id,
                                    ExtendedDate = item.Enddate,

                                };
                                ent.Planning_ExtendedDate.Add(obj);
                            }
                         
                        }
                        ent.SaveChanges();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        return false;
                        throw;
                    }

                //}
                //else
                //{
                //    return false;
                //}

            }
            
        }

        //ended

        public List<EndDtaeExtended> getListForAdditionDate(int PlanningEntryId)
        {
            
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<EndDtaeExtended> List = ent.Planning_ExtendedDate.Where(x => x.PlanningId == PlanningEntryId).Select(x => new EndDtaeExtended()
                {
                   Enddate=x.ExtendedDate,
                   Planning_Entry_Id=x.PlanningId??0,
                   id=x.ExtendlDateId
                }).ToList();
                return List;
            }
        }


        #region For date 
        public bool InsertUpdatePlannigEntryDate(PlanningEntryViewModel models)
        {
            //PlanningEntryViewModel models = new PlanningEntryViewModel();
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.PlanningEntryDates.Where(x => x.PlanningEntryDateId == models.PlanningEntryDateId).FirstOrDefault();
                if (data!=null)
                {
                  //  var data = ent.PlanningEntryDates.Where(x => x.PlanningEntryId == models.Planning_Entry_Id).FirstOrDefault();
                    data.PlanningEntryId = models.Planning_Entry_Id;
                    data.BhuktaniDate = models.BhuktaniDate;
                    data.FarFarkhDate = models.FarFarkhDate;
                    //  data.Status = model.Status;
                    data.MayadDate = models.MayadDate;
                    data.KhataSanchalan_Date = models.KhataSanchalan_Date;
                    data.SamJhautaTipani_Date = models.SamJhautaTipani_Date;
                    data.Tipani_1_Date = models.Tipani_1_Date;

                    int i = ent.SaveChanges();
                    if (i > 0)
                        return true;
                    else
                        return false;
                }
                else
                {
                    var dataSave = new PlanningEntryDate()
                    {
                        PlanningEntryId = models.Planning_Entry_Id,
                        BhuktaniDate = models.BhuktaniDate,
                        //Status = true,
                        FarFarkhDate = models.FarFarkhDate,
                        MayadDate = models.MayadDate,
                        KhataSanchalan_Date = models.KhataSanchalan_Date,
                        SamJhautaTipani_Date = models.SamJhautaTipani_Date,
                        Tipani_1_Date = models.Tipani_1_Date

                    };
                    ent.PlanningEntryDates.Add(dataSave);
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



        public PlanningEntryViewModel getPlanningEntryDates(int id, int pid)
        {
            PlanningEntryViewModel models = new PlanningEntryViewModel();
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.PlanningEntryDates.Where(x => x.PlanningEntryId ==id).FirstOrDefault();
                if (data!=null)
                {
                    models = ent.PlanningEntryDates.Where(x => x.PlanningEntryId == id).Select(x => new PlanningEntryViewModel
                    {
                        Tipani_1_Date = x.Tipani_1_Date,
                        SamJhautaTipani_Date = x.SamJhautaTipani_Date,
                        BhuktaniDate = x.BhuktaniDate,
                        MayadDate = x.MayadDate,
                        FarFarkhDate = x.FarFarkhDate,
                        KhataSanchalan_Date = x.KhataSanchalan_Date,
                        PlanningId = pid,
                        Planning_Entry_Id = id,
                        PlanningEntryDateId=x.PlanningEntryDateId
                    }).FirstOrDefault();
                    return models;
                }
                else
                {
                    return models;
                }
        

               
            }
        }
        #endregion
    }
}