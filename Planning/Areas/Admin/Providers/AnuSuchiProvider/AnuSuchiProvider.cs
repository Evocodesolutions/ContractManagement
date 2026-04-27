using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.AnuSuchiViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Providers.AnuSuchiProvider
{
    public class AnuSuchiProvider
    {

        //public List<AnuSuchiViewModel> AnusuchiList(int fiscalYearId)
        //{
        //    using (PLANNINGEntities ent = new PLANNINGEntities())
        //    {
        //        AnuSuchiViewModel model = new AnuSuchiViewModel();
        //        List<AnuSuchiViewModel> List = (from p in ent.Planning_Entry
        //                                        join pa in ent.Planning_Source_Approval on p.Planning_Entry_Id equals pa.Planning_Entry_Id into planningEntry
        //                                        from pa in planningEntry.DefaultIfEmpty()
        //                                        join b in ent.Budget_Entry on pa.Bausi_No equals b.BausiUpasirshikNo into budgetEntry
        //                                        from b in budgetEntry.DefaultIfEmpty()
        //                                        join be in ent.Budget_Entry_Source_Detail on b.Budget_Entry_Id equals be.Budget_Entry_Id into budgetEntrySource
        //                                        from be in budgetEntrySource.DefaultIfEmpty()
        //                                        where p.FiscalYearRecordId == b.Fiscal_Year_Record_Id
        //                                        join anu in ent.Anumanit_Aaye_Source on p.FiscalYearRecordId equals anu.Fiscal_Year_Record_Id into anumanit
        //                                        from anu in anumanit.DefaultIfEmpty()
        //                                        select new AnuSuchiViewModel()
        //                                        {
        //                                            Planning_Entry_Id = p.Planning_Entry_Id,
        //                                            FiscalYearRecordId = p.FiscalYearRecordId ?? 0,
        //                                            SourceId = be.Source_Id ?? 0,
        //                                            SourceTypeId = be.Source_Type_Id ?? 0,
        //                                            LoanGrantId = be.Loan_Grant_Id ?? 0,
        //                                            DemandNoDemandId = be.Demand_NoDemand_Id ?? 0,
        //                                            Amount=anu.Amount,
        //                                        }).Where(x => x.FiscalYearRecordId == fiscalYearId).ToList();
        //        return List;
        //    }
        //}



        public Planning_Entry GetAnuSuchi8(int fiscalYearId)
        {
            PLANNINGEntities ent = new PLANNINGEntities();
            Planning_Entry entity = ent.Planning_Entry.Where(x => x.FiscalYearRecordId == fiscalYearId).FirstOrDefault();
            return entity;
        }


        public List<AnuSuchiViewModel> GetAnusuchi1List(int fiscalYearId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                AnuSuchiViewModel model = new AnuSuchiViewModel();
                List<AnuSuchiViewModel> List = (from p in ent.Planning_Entry
                                                join ps in ent.Planning_Source_Approval on p.Planning_Entry_Id equals ps.Planning_Entry_Id into planningSource
                                                from ps in planningSource.DefaultIfEmpty()
                                                join pw in ent.Planning_Entry_Ward_Detail on p.Planning_Entry_Id equals pw.Planning_Entry_Id into planningWard
                                                from pw in planningWard.DefaultIfEmpty()
                                                join pk in ent.Planning_Entry_Kriyakalap_Detail on p.Planning_Entry_Id equals pk.Planning_Entry_Id into planningKriyakalap
                                                from pk in planningKriyakalap.DefaultIfEmpty()
                                                select new AnuSuchiViewModel()
                                                {
                                                    Planning_Entry_Id = p.Planning_Entry_Id,
                                                    Fiscal_Year_Record_Id = p.FiscalYearRecordId ?? 0,
                                                    Fiscal_Year = p.FiscalYearRecord.Title,
                                                //    WorkArea = p.Work_Area_setup.Work_Area_Name_Nepali,
                                                   // SubBudgetId = ps.Bausi_No,
                                                    Source_Id=ps.Source_Id??0,
                                                    Source_Sub_Type_Id=ps.Source_Type_Id??0,
                                                    //Source = Utility.CommonUtility.GetSourceNameById(ps.Source_Id ?? 0),
                                                    //Source_Sub_Type_Name=Utility.CommonUtility.GetSourceSubTypeNameById(ps.Source_Type_Id??0),
                                                    Biniyojit_Rakam =p.Planning_Estimated_Amount??0,
                                                    Karyakram_Aayojana=pk.Kriyakalap_Setup.Kriyakalap_Name_Nepali,
                                                    WardNo=pw.Ward_Setup.Ward_Name_Nepali,
                                                    Planning_Name=p.Planning_Setup.Planning_Name_Nepali,
                                                    Karyakram=p.Karyakram_Setup.Karyakram_Name_Nepali,
                                                    WardId=pw.Ward_Id??0,
                                                    PlanningEntryType=p.PlanningEntryType,
                                                    planning_Entry_Acceptance=p.Planing_Entry_Acceptance??false,
                                                }).Where(x => x.Fiscal_Year_Record_Id == fiscalYearId && x.planning_Entry_Acceptance==true).ToList();
                return List;
            }
        }

        public List<AnuSuchiViewModel> GetAnusuchi1WardList(int fiscalYearId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                AnuSuchiViewModel model = new AnuSuchiViewModel();
                List<AnuSuchiViewModel> List = (from p in ent.Planning_Entry
                                                join ps in ent.Planning_Source_Approval on p.Planning_Entry_Id equals ps.Planning_Entry_Id into planningSource
                                                from ps in planningSource.DefaultIfEmpty()
                                                join pw in ent.Planning_Entry_Ward_Detail on p.Planning_Entry_Id equals pw.Planning_Entry_Id into planningWard
                                                from pw in planningWard.DefaultIfEmpty()
                                                join pk in ent.Planning_Entry_Kriyakalap_Detail on p.Planning_Entry_Id equals pk.Planning_Entry_Id into planningKriyakalap
                                                from pk in planningKriyakalap.DefaultIfEmpty()
                                                select new AnuSuchiViewModel()
                                                {
                                                    Planning_Entry_Id = p.Planning_Entry_Id,
                                                    Fiscal_Year_Record_Id = p.FiscalYearRecordId ?? 0,
                                                    WardNo = pw.Ward_Setup.Ward_Name_Nepali,
                                                    WardId = pw.Ward_Id ?? 0,
                                                    PlanningEntryType = p.PlanningEntryType,
                                                    planning_Entry_Acceptance = p.Planing_Entry_Acceptance ?? false,
                                                }).Where(x => x.Fiscal_Year_Record_Id == fiscalYearId && x.planning_Entry_Acceptance == true).ToList();
                return List;
            }
        }

        public List<AnuSuchiViewModel> GetAnusuchi2List(int fiscalYearId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                AnuSuchiViewModel model = new AnuSuchiViewModel();
                List<AnuSuchiViewModel> List = (from p in ent.Planning_Entry
                                                join ps in ent.Planning_Source_Approval on p.Planning_Entry_Id equals ps.Planning_Entry_Id into planningSource
                                                from ps in planningSource.DefaultIfEmpty()
                                                //join pw in ent.Planning_Entry_Ward_Detail on p.Planning_Entry_Id equals pw.Planning_Entry_Id into planningWard
                                                //from pw in planningWard.DefaultIfEmpty()
                                                join pk in ent.Planning_Entry_Kriyakalap_Detail on p.Planning_Entry_Id equals pk.Planning_Entry_Id into planningKriyakalap
                                                from pk in planningKriyakalap.DefaultIfEmpty()
                                                //join pf in ent.Project_Contract_Financial on p.Planning_Entry_Id equals pf.Planning_Entry_Id into contractFinancial
                                                //from pf in contractFinancial.DefaultIfEmpty()

                                                join ptk in ent.Project_Technical_Karyakram on p.Planning_Entry_Id equals ptk.Planning_Entry_Id into projTechKaryakram
                                                from ptk in projTechKaryakram.DefaultIfEmpty()

                                                select new AnuSuchiViewModel()
                                                {
                                                    Planning_Entry_Id = p.Planning_Entry_Id,
                                                    Fiscal_Year_Record_Id = p.FiscalYearRecordId ?? 0,
                                                    Fiscal_Year = p.FiscalYearRecord.Title,
                                                //    WorkArea = p.Work_Area_setup.Work_Area_Name_Nepali,
                                                    Planning_Name=p.Planning_Setup.Planning_Name_Nepali,
                                                 //   SubBudgetId = ps.Bausi_No,
                                                    Source_Id = ps.Source_Id ?? 0,
                                                    Source_Sub_Type_Id = ps.Source_Type_Id ?? 0,
                                                    Chalu_Punji = p.Chalu_Punji??0,
                                                    //Chalu_Punji=ps.Chalu_Punji??0,
                                                    Biniyojit_Rakam = p.Planning_Estimated_Amount ?? 0,
                                                    //Karyakram_Aayojana = pk.Kriyakalap_Setup.Kriyakalap_Name_Nepali,
                                                    Karyakram=p.Karyakram_Setup.Karyakram_Name_Nepali,
                                                    Kriyakalap= pk.Kriyakalap_Setup.Kriyakalap_Name_Nepali,
                                                    //WardNo = pw.Ward_Setup.Ward_Name_Nepali,
                                                    //WardId = pw.Ward_Id ?? 0,
                                                    Quantity= ptk.Quantity,
                                                    Weightage=ptk.Weightage,
                                                    PlanningEntryType = p.PlanningEntryType,
                                                    planning_Entry_Acceptance = p.Planing_Entry_Acceptance ?? false,
                                                    UnitIkai=p.Unit_Ikai_Setup.Unit_Ikai_Name_Nepali,
                                                    //Kista_Kram=pf.Kista_Kram,
                                                    //Kista_Rakam=pf.Kista_Rakam,
                                                }).Where(x => x.Fiscal_Year_Record_Id == fiscalYearId && x.planning_Entry_Acceptance == true).ToList();
                return List;
            }
        }

        public List<AnuSuchiViewModel> GetAnusuchi2BudgetList(int fiscalYearId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                AnuSuchiViewModel model = new AnuSuchiViewModel();
                List<AnuSuchiViewModel> List = (from p in ent.Planning_Entry
                                                join pf in ent.Project_Contract_Financial on p.Planning_Entry_Id equals pf.Planning_Entry_Id /*into contractFinancial*/
                                                //from pf in contractFinancial.DefaultIfEmpty()

                                                select new AnuSuchiViewModel()
                                                {
                                                    Planning_Entry_Id = p.Planning_Entry_Id,
                                                    Fiscal_Year_Record_Id = p.FiscalYearRecordId ?? 0,
                                                    Fiscal_Year = p.FiscalYearRecord.Title,
                                               //     WorkArea = p.Work_Area_setup.Work_Area_Name_Nepali,
                                                    Planning_Name=p.Planning_Setup.Planning_Name_Nepali,
                                                    planning_Entry_Acceptance = p.Planing_Entry_Acceptance ?? false,
                                                    Kista_Kram = pf.Kista_Kram,
                                                    Kista_Rakam = pf.Kista_Rakam,
                                                    PlanningEntryType = p.PlanningEntryType,
                                                }).Where(x => x.Fiscal_Year_Record_Id == fiscalYearId && x.planning_Entry_Acceptance == true).ToList();
                return List;
                
            }
        }

        public List<AnuSuchiViewModel> GetOrganizationHeaderList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                AnuSuchiViewModel model = new AnuSuchiViewModel();
                List<AnuSuchiViewModel> List = (from p in ent.Organization_Header_Setup
                                                         select new AnuSuchiViewModel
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



        //Added 

        public List<AnuSuchiViewModel> GetAnusuchi2NewList(string planningEntrytype)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                AnuSuchiViewModel model = new AnuSuchiViewModel();
                model.SubbudgetList = ent.Kharcha_Entry.Join(ent.Sub_Budget_Setup, x => x.SubBudgetId, y => y.Budget_Sub_Id, (x, y)=> new AnuSuchiViewModel
                {
                    SubBudgetId = x.SubBudgetId??0,
                    DeletedDate = x.DeletedDate,
                    Fiscal_Year_Record_Id=x.Fiscal_Year_Record_Id??0,
                    budgetid=x.BudgetId??0,
                    PlanningEntryType=x.PlanningEntryType,
                    KhrachaId=x.Kharcha_Entry_Id
                    

                }).Where(x=>x.PlanningEntryType==planningEntrytype).ToList();

                model.SubbudgetList = model.SubbudgetList.GroupBy(x => x.SubBudgetId).Select(g => g.FirstOrDefault()).ToList();
                foreach (var item in model.SubbudgetList)
                {
                    item.ChaluList= ent.Kharcha_Entry.Where(x => x.SubBudgetId == item.SubBudgetId && x.Chalu_Punji==1 && x.PlanningEntryType== planningEntrytype).Select(x => new AnuSuchiViewModel
                    {
                        Fiscal_Year_Record_Id = x.Fiscal_Year_Record_Id ?? 0,
                        PlanningEntryType = x.PlanningEntryType,
                        //      WorkArea = x.WorkAreaId.ToString(),
                        planningid = x.Planning_Id ?? 0,
                        khrachaNumber = x.Kharcha_Code,
                        budgetid = x.BudgetId ?? 0,
                        SubBudgetId = x.SubBudgetId ?? 0,
                        KhrachaId = x.Kharcha_Entry_Id,
                        Chalu_Punji=x.Chalu_Punji??0,
                        WardId=x.ward??0,
                        KaryakramId=x.KaryekamId??0

                        
                    }).ToList();
                    decimal chaluTotalAmountKista = 00;
                    decimal chaluweightage = 00;
                    foreach (var item2 in item.ChaluList)
                    {
                        var khrachaSourceDetailList = ent.Kharcha_Entry_Source_Detail.Where(x => x.Kharcha_Entry_Id == item2.KhrachaId).ToList();

                        if (khrachaSourceDetailList.Count>0)
                        {
                            item2.KhrachaSourceViewModelList = ent.Kharcha_Entry_Source_Detail.Where(x => x.Kharcha_Entry_Id == item2.KhrachaId).Select(x => new AnuSuchiViewModel
                            {
                                KhrachaEntrySource_Id = x.Kharcha_Entry_Source_Detail_Id,
                                source_Id = x.Source_Id ?? 0,
                                Sub_source_Id = x.Source_Sub_Type_Id ?? 0,
                                SourcrType_Id = x.Source_Type_Id ?? 0,
                                KhrachaEntrydetailsAmount = x.Amount
                            }).ToList();
                        }
                        else
                        {
                            item2.KhrachaSourceViewModelList = new List<AnuSuchiViewModel>();
                        }
                        var planningentry = ent.Planning_Entry.Where(x => x.KhrachaEntry_Id == item2.KhrachaId).FirstOrDefault();
                        if (planningentry!=null)
                        {
                            item2.Planning_Entry_Id = planningentry.Planning_Entry_Id;
                            item2.WorkArea = planningentry.WorkAreaId??0;
                            item2.PlanningEntryType = planningentry.PlanningEntryType;


                            #region for technical
                            var objtechnicalfirst = ent.Project_Technical.Where(x => x.Planning_Entry_ID == item2.Planning_Entry_Id && x.type == 1).FirstOrDefault();
                            if (objtechnicalfirst != null)
                            {
                                item2.Weightage = objtechnicalfirst.Weightage;
                                item2.Quantity = objtechnicalfirst.Quantity;
                                item2.EndDate = objtechnicalfirst.EndDate;
                                var kista = ent.Project_Contract_Financial.Where(x => x.Planning_Entry_Id == item2.Planning_Entry_Id && x.Kista_Kram == "पहिलो").FirstOrDefault();
                                if (kista != null)
                                {
                                    item2.First_Kista = kista.Kista_Rakam;

                                }

                            }
                            var objtechnicalSecond = ent.Project_Technical.Where(x => x.Planning_Entry_ID == item2.Planning_Entry_Id && x.type == 2).FirstOrDefault();
                            if (objtechnicalSecond != null)
                            {
                                item2.Weightage2 = objtechnicalSecond.Weightage;
                                item2.Quantity2 = objtechnicalSecond.Quantity;
                                item2.EndDate2 = objtechnicalSecond.EndDate;
                                var kista = ent.Project_Contract_Financial.Where(x => x.Planning_Entry_Id == item2.Planning_Entry_Id && x.Kista_Kram == "दोश्राे").FirstOrDefault();
                                if (kista != null)
                                {
                                    item2.Second_Kista = kista.Kista_Rakam;

                                }
                            }
                            var objtechnicalThird = ent.Project_Technical.Where(x => x.Planning_Entry_ID == item2.Planning_Entry_Id && x.type == 3).FirstOrDefault();
                            if (objtechnicalThird != null)
                            {
                                item2.Weightage3 = objtechnicalThird.Weightage;
                                item2.Quantity3 = objtechnicalThird.Quantity;
                                item2.EndDate3 = objtechnicalThird.EndDate;
                                var kista = ent.Project_Contract_Financial.Where(x => x.Planning_Entry_Id == item2.Planning_Entry_Id && x.Kista_Kram == "तेश्रो").FirstOrDefault();
                                if (kista != null)
                                {
                                    item2.Third_Kista = kista.Kista_Rakam;

                                }
                            }
                            var technicalDetailList = ent.Project_Technical.Where(x => x.Planning_Entry_ID == item2.Planning_Entry_Id).ToList();
                            if (technicalDetailList.Count > 0)
                            {
                                item2.totalweightage = (Convert.ToDecimal(item2.Weightage) + Convert.ToDecimal(item2.Weightage2) + Convert.ToDecimal(item2.Weightage3)).ToString();
                                item2.totalBudget = ((Convert.ToDecimal(item2.First_Kista)) + (Convert.ToDecimal(item2.Second_Kista)) + (Convert.ToDecimal(item2.Third_Kista))).ToString();
                                chaluTotalAmountKista = (chaluTotalAmountKista + Convert.ToDecimal(item2.totalBudget));
                                chaluweightage = (chaluweightage + Convert.ToDecimal(item2.totalweightage));
                            }
                           
                            #endregion
                        }

                    }
                    item.totalChalukisthaRakam = chaluTotalAmountKista.ToString();
                    item.totalChaluWeight = chaluweightage;
                    #region for pungi
                    item.pungiList = ent.Kharcha_Entry.Where(x => x.SubBudgetId == item.SubBudgetId && x.Chalu_Punji == 2 && x.PlanningEntryType==planningEntrytype).Select(x => new AnuSuchiViewModel
                    {
                        Fiscal_Year_Record_Id = x.Fiscal_Year_Record_Id ?? 0,
                        PlanningEntryType = x.PlanningEntryType,
                        //      WorkArea = x.WorkAreaId.ToString(),
                        planningid = x.Planning_Id ?? 0,
                        khrachaNumber = x.Kharcha_Code,
                        budgetid = x.BudgetId ?? 0,
                        SubBudgetId = x.SubBudgetId ?? 0,
                        KhrachaId = x.Kharcha_Entry_Id,
                        Chalu_Punji = x.Chalu_Punji ?? 0,
                        WardId=x.ward??0,
                        KaryakramId = x.KaryekamId ?? 0


                    }).ToList();

                    decimal pungiTotalAmountKista = 00;
                    decimal pungiweightage = 00;
                    foreach (var item2 in item.pungiList)
                    {
                        var khrachaSourceDetailList = ent.Kharcha_Entry_Source_Detail.Where(x => x.Kharcha_Entry_Id == item2.KhrachaId).ToList();

                        if (khrachaSourceDetailList.Count > 0)
                        {
                            item2.KhrachaSourceViewModelList = ent.Kharcha_Entry_Source_Detail.Where(x => x.Kharcha_Entry_Id == item2.KhrachaId).Select(x => new AnuSuchiViewModel
                            {
                                KhrachaEntrySource_Id = x.Kharcha_Entry_Source_Detail_Id,
                                source_Id = x.Source_Id ?? 0,
                                Sub_source_Id = x.Source_Sub_Type_Id ?? 0,
                                SourcrType_Id = x.Source_Type_Id ?? 0,
                                KhrachaEntrydetailsAmount = x.Amount
                            }).ToList();
                        }
                        else
                        {
                            item2.KhrachaSourceViewModelList = new List<AnuSuchiViewModel>();
                        }
                        var planningentry = ent.Planning_Entry.Where(x => x.KhrachaEntry_Id == item2.KhrachaId).FirstOrDefault();
                        if (planningentry != null)
                        {
                            item2.Planning_Entry_Id = planningentry.Planning_Entry_Id;
                            item2.WorkArea = planningentry.WorkAreaId ?? 0;
                            item2.PlanningEntryType = planningentry.PlanningEntryType;


                            #region for technical
                            var objtechnicalfirst = ent.Project_Technical.Where(x => x.Planning_Entry_ID == item2.Planning_Entry_Id && x.type == 1).FirstOrDefault();
                            if (objtechnicalfirst != null)
                            {
                                item2.Weightage = objtechnicalfirst.Weightage;
                                item2.Quantity = objtechnicalfirst.Quantity;
                                item2.EndDate = objtechnicalfirst.EndDate;
                                var kista = ent.Project_Contract_Financial.Where(x => x.Planning_Entry_Id == item2.Planning_Entry_Id && x.Kista_Kram == "पहिलो").FirstOrDefault();
                                if (kista != null)
                                {
                                    item2.First_Kista = kista.Kista_Rakam;

                                }

                            }
                            var objtechnicalSecond = ent.Project_Technical.Where(x => x.Planning_Entry_ID == item2.Planning_Entry_Id && x.type == 2).FirstOrDefault();
                            if (objtechnicalSecond != null)
                            {
                                item2.Weightage2 = objtechnicalSecond.Weightage;
                                item2.Quantity2 = objtechnicalSecond.Quantity;
                                item2.EndDate2 = objtechnicalSecond.EndDate;
                                var kista = ent.Project_Contract_Financial.Where(x => x.Planning_Entry_Id == item2.Planning_Entry_Id && x.Kista_Kram == "दोश्राे").FirstOrDefault();
                                if (kista != null)
                                {
                                    item2.Second_Kista = kista.Kista_Rakam;

                                }
                            }
                            var objtechnicalThird = ent.Project_Technical.Where(x => x.Planning_Entry_ID == item2.Planning_Entry_Id && x.type == 3).FirstOrDefault();
                            if (objtechnicalThird != null)
                            {
                                item2.Weightage3 = objtechnicalThird.Weightage;
                                item2.Quantity3 = objtechnicalThird.Quantity;
                                item2.EndDate3 = objtechnicalThird.EndDate;
                                var kista = ent.Project_Contract_Financial.Where(x => x.Planning_Entry_Id == item2.Planning_Entry_Id && x.Kista_Kram == "तेश्रो").FirstOrDefault();
                                if (kista != null)
                                {
                                    item2.Third_Kista = kista.Kista_Rakam;

                                }
                            }

                            var technicalDetailList = ent.Project_Technical.Where(x => x.Planning_Entry_ID == item2.Planning_Entry_Id).ToList();
                            if (technicalDetailList.Count>0)
                            {
                                item2.totalweightage = (Convert.ToDecimal(item2.Weightage)+ Convert.ToDecimal(item2.Weightage2) + Convert.ToDecimal(item2.Weightage3)).ToString();
                                item2.totalBudget = (Convert.ToDecimal(item2.First_Kista) + Convert.ToDecimal(item2.Second_Kista) + Convert.ToDecimal(item2.Third_Kista)).ToString();

                                pungiTotalAmountKista = (pungiTotalAmountKista + Convert.ToDecimal(item2.totalBudget));
                                pungiweightage = (pungiweightage + Convert.ToDecimal(item2.totalweightage));
                            }
                         
                            #endregion
                        }

                    }
                    item.totalpungikisthaRakam = pungiTotalAmountKista.ToString();
                    item.totalpungiWeitage = pungiweightage;
                    #endregion

                }

                return model.SubbudgetList;
            }
            
        }

        //ended

        public List<AnuSuchiViewModel> GetListPlannig()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                AnuSuchiViewModel model = new AnuSuchiViewModel();
                List<AnuSuchiViewModel> Planning = ent.Planning_Entry.Select(x => new AnuSuchiViewModel()
                {
                    Planning_Entry_Id = x.Planning_Entry_Id,
                    Fiscal_Year_Record_Id = x.FiscalYearRecordId??0,
                    PlanningEntryType = x.PlanningEntryType,
                    Planning_Name = x.Planning_Setup.Planning_Name_Nepali,
                    KhrachaId =x.KhrachaEntry_Id??0,
                    WorkArea=x.WorkAreaId??0,
                    DeletedDate = x.DeletedDate,
                }).Where(x => x.DeletedDate == null).ToList();
                foreach (var item in Planning)
                {
                    var objkharcha = ent.Kharcha_Entry.Where(x => x.Kharcha_Entry_Id == item.KhrachaId).FirstOrDefault();
                    if (objkharcha!=null)
                    {
                        item.budgetid = objkharcha.BudgetId??0;
                        item.SubBudgetId = objkharcha.SubBudgetId??0;
                        item.khrachaNumber = objkharcha.Kharcha_Code;
                        item.Chalu_Punji = objkharcha.Chalu_Punji??0;
                        //var kista = ent.Project_Contract_Financial.Where(x => x.Planning_Entry_Id == item.Planning_Entry_Id && x.Kista_Kram == "पहिलो").FirstOrDefault();
                    }

                    #region for technical
                    var objtechnicalfirst = ent.Project_Technical.Where(x => x.Planning_Entry_ID == item.Planning_Entry_Id && x.type == 1).FirstOrDefault();
                    if (objtechnicalfirst!=null)
                    {
                        item.Weightage = objtechnicalfirst.Weightage;
                        item.Quantity = objtechnicalfirst.Quantity;
                        item.EndDate = objtechnicalfirst.EndDate;
                        var kista = ent.Project_Contract_Financial.Where(x => x.Planning_Entry_Id == item.Planning_Entry_Id && x.Kista_Kram == "पहिलो").FirstOrDefault();
                        if (kista!=null)
                        {
                            item.First_Kista = kista.Kista_Rakam;

                        }

                    }
                    var objtechnicalSecond = ent.Project_Technical.Where(x => x.Planning_Entry_ID == item.Planning_Entry_Id && x.type == 2).FirstOrDefault();
                    if (objtechnicalSecond != null)
                    {
                        item.Weightage2 = objtechnicalSecond.Weightage;
                        item.Quantity2 = objtechnicalSecond.Quantity;
                        item.EndDate2 = objtechnicalSecond.EndDate;
                        var kista = ent.Project_Contract_Financial.Where(x => x.Planning_Entry_Id == item.Planning_Entry_Id && x.Kista_Kram == "दोश्राे").FirstOrDefault();
                        if (kista != null)
                        {
                            item.Second_Kista = kista.Kista_Rakam;

                        }
                    }
                    var objtechnicalThird= ent.Project_Technical.Where(x => x.Planning_Entry_ID == item.Planning_Entry_Id && x.type == 3).FirstOrDefault();
                    if (objtechnicalThird != null)
                    {
                        item.Weightage3 = objtechnicalSecond.Weightage;
                        item.Quantity3 = objtechnicalSecond.Quantity;
                        item.EndDate3= objtechnicalSecond.EndDate;
                        var kista = ent.Project_Contract_Financial.Where(x => x.Planning_Entry_Id == item.Planning_Entry_Id && x.Kista_Kram == "तेश्रो").FirstOrDefault();
                        if (kista != null)
                        {
                            item.Third_Kista = kista.Kista_Rakam;

                        }
                    }
                    #endregion
                    var kharchalist = ent.Kharcha_Entry_Source_Detail.Where(x => x.Kharcha_Entry_Id == item.KhrachaId).ToList();
                    if (kharchalist.Count>0)
                    {
                        item.KhrachaSourceViewModelList = ent.Kharcha_Entry_Source_Detail.Where(x => x.Kharcha_Entry_Id == item.KhrachaId).Select(x => new AnuSuchiViewModel
                        {
                           KhrachaEntrySource_Id =x.Kharcha_Entry_Source_Detail_Id,
         source_Id =x.Source_Id??0,
       Sub_source_Id=x.Source_Sub_Type_Id??0,
         SourcrType_Id =x.Source_Type_Id??0,
        KhrachaEntrydetailsAmount =x.Amount

    }).ToList();
                        foreach (var item11 in item.KhrachaSourceViewModelList)
                        {
                            item11.KhrachaEntrydetailsAmount = (Convert.ToDecimal(item11.KhrachaEntrydetailsAmount)/1000).ToString();
                        }
                    }
                    else
                    {
                        item.KhrachaSourceViewModelList=new List<AnuSuchiViewModel>();
                    }
                    string totalkhracha = "00";
                    foreach (var item2 in kharchalist)
                    {
                        decimal amount = 00;
                        decimal engNumber = Convert.ToDecimal(Utility.NepaliEnglishNumber.Nepali_English(item2.Amount));
                        amount = Convert.ToDecimal(engNumber);
                        totalkhracha = (Convert.ToDecimal(totalkhracha) + amount).ToString();
                    }
                    totalkhracha = (Convert.ToDecimal(totalkhracha)/ 1000).ToString();
                    item.TotalSpendinKhracha = Utility.NepaliEnglishNumber.English_Nepali(totalkhracha);
                }
                return Planning;
            }
        }

        #region wardwisereport

        public List<AnuSuchiViewModel> getprojectlistbyward(int? fischalyearid, int? wardid)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                AnuSuchiViewModel model = new AnuSuchiViewModel();
                List<AnuSuchiViewModel> List = (from k in ent.Kharcha_Entry
                                                join p in ent.Planning_Entry on k.Kharcha_Entry_Id equals p.KhrachaEntry_Id
                                                select new AnuSuchiViewModel
                                                {
                                                    wardid=k.ward??0,
                                                    planningid=k.Planning_Id??0,
                                                    KaryakramId=k.KaryekamId??0,
                                                    KhrachaId=k.Kharcha_Entry_Id,
                                                    Fiscal_Year_Record_Id=k.Fiscal_Year_Record_Id??0,
                                                    iscontractedAwarded=p.IsContractAwarded??false,
                                                    PlanningEntryType=k.PlanningEntryType
                                                }).Where(x=>x.wardid==wardid && x.Fiscal_Year_Record_Id==fischalyearid && x.iscontractedAwarded==true && x.PlanningEntryType=="O" ).ToList();

                foreach (var item in List)
                {
                    var amount = Utility.CommonUtility.totalSourceAmountbyKhrachaEntryId(item.KhrachaId);
                    item.TotalSpendinKhracha = amount;
                }
                return List;
            }
        }
        #endregion
        #region nagarwise
        public List<AnuSuchiViewModel> getprojectlistForNagarwise(int? fischalyearid, int? workid)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                AnuSuchiViewModel model = new AnuSuchiViewModel();
                List<AnuSuchiViewModel> List = (from k in ent.Kharcha_Entry
                                                join p in ent.Planning_Entry on k.Kharcha_Entry_Id equals p.KhrachaEntry_Id
                                                select new AnuSuchiViewModel
                                                {
                                                    wardid = k.ward ?? 0,
                                                    WorkArea=k.WorkAreaId??0,
                                                    planningid = k.Planning_Id ?? 0,
                                                    KaryakramId = k.KaryekamId ?? 0,
                                                    KhrachaId = k.Kharcha_Entry_Id,
                                                    Fiscal_Year_Record_Id = k.Fiscal_Year_Record_Id ?? 0,
                                                    iscontractedAwarded = p.IsContractAwarded ?? false,
                                                    PlanningEntryType = k.PlanningEntryType,
                                                    Planning_Entry_Id=p.Planning_Entry_Id
                                                }).Where(x => x.WorkArea == workid && x.Fiscal_Year_Record_Id == fischalyearid  && x.PlanningEntryType == "N").ToList();

                foreach (var item in List)
                {
                    var amount = Utility.CommonUtility.totalSourceAmountbyKhrachaEntryId(item.KhrachaId);
                    item.TotalSpendinKhracha = amount;
                    List<AnuSuchiViewModel> wardslist = (from k in ent.Planning_Entry_Ward_Detail
                                                    select new AnuSuchiViewModel
                                                    {
                                                        Planning_Entry_Id = k.Planning_Entry_Id ?? 0,
                                                        wardid = k.Ward_Id ?? 0,
                                                       
                                                    }).Where(x => x.Planning_Entry_Id == item.Planning_Entry_Id).ToList();
                    item.PlanningwiseWardwiseList = wardslist;
                }
                return List;
            }
        }
        #endregion

        #region yearly progress report
        public List<AnuSuchiViewModel> getprojectlistForYearlyProgress(int? fischalyearid)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                AnuSuchiViewModel model = new AnuSuchiViewModel();
                List<AnuSuchiViewModel> List = (from k in ent.Kharcha_Entry
                                                join p in ent.Planning_Entry on k.Kharcha_Entry_Id equals p.KhrachaEntry_Id
                                                select new AnuSuchiViewModel
                                                {
                                                    wardid = k.ward ?? 0,
                                                    WorkArea = k.WorkAreaId ?? 0,
                                                    planningid = k.Planning_Id ?? 0,
                                                    KaryakramId = k.KaryekamId ?? 0,
                                                    KhrachaId = k.Kharcha_Entry_Id,
                                                    Fiscal_Year_Record_Id = k.Fiscal_Year_Record_Id ?? 0,
                                                    iscontractedAwarded = p.IsContractAwarded ?? false,
                                                    PlanningEntryType = k.PlanningEntryType,
                                                    Planning_Entry_Id = p.Planning_Entry_Id,
                                                    WardId = k.ward ?? 0,
                                                    EstimatedAmount=p.Planning_Estimated_Amount??0
                                                    

                                                }).Where(x =>x.Fiscal_Year_Record_Id == fischalyearid && x.iscontractedAwarded == true).ToList();

                foreach (var item in List)
                {
                    var amount = Utility.CommonUtility.totalSourceAmountbyKhrachaEntryId(item.KhrachaId);
                    item.TotalSpendinKhracha = amount;
                    var projectbasicibnfo = ent.Project_Contract_BasicInfo.Where(x => x.Planning_Entry_Id == item.Planning_Entry_Id).FirstOrDefault();
                    if (projectbasicibnfo!=null)
                    {
                        //var samitidetail = ent.Organization_Detail_SetUp.Where(x => x.Organization_Detail_Id == projectbasicibnfo.Organization_Detail_Id).FirstOrDefault();
                        if (projectbasicibnfo.Organization_Detail_Id!=null)
                        {
                            var adakchiya = ent.Organization_Upabhokta_Member_List.Where(x => x.Organization_Detail_Id == projectbasicibnfo.Organization_Detail_Id && x.Position == 1).FirstOrDefault();
                            if (adakchiya!=null)
                            {
                                item.Padadhikari_Name1 = adakchiya.Padadhikari_Name;
                            }
                            var sachive = ent.Organization_Upabhokta_Member_List.Where(x => x.Organization_Detail_Id == projectbasicibnfo.Organization_Detail_Id && x.Position == 3).FirstOrDefault();
                            if (sachive != null)
                            {
                                item.Padadhikari_Name3 = sachive.Padadhikari_Name;
                            }
                            var koshaadhya = ent.Organization_Upabhokta_Member_List.Where(x => x.Organization_Detail_Id == projectbasicibnfo.Organization_Detail_Id && x.Position == 4).FirstOrDefault();
                            if (koshaadhya != null)
                            {
                                item.Padadhikari_Name4 = koshaadhya.Padadhikari_Name;
                            }
                        }
                    }
                    List<AnuSuchiViewModel> wardslist = (from k in ent.Planning_Entry_Ward_Detail
                                                         select new AnuSuchiViewModel
                                                         {
                                                             Planning_Entry_Id = k.Planning_Entry_Id ?? 0,
                                                             wardid = k.Ward_Id ?? 0,

                                                         }).Where(x => x.Planning_Entry_Id == item.Planning_Entry_Id).ToList();
                    item.PlanningwiseWardwiseList = wardslist;
                    item.TotalKarkatiAmount = Utility.CommonUtility.GetTotalKarkatiAmount(item.Planning_Entry_Id);
                    item.TotalAdditionalSourceAmount= Utility.CommonUtility.GetAdditionalSourceAmount(item.Planning_Entry_Id);
                }
                return List;
            }
        }

        #endregion


        //for anusuchi 3
        public List<AnuSuchiViewModel> GetAnusuchi3NewList(string planningEntrytype)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                AnuSuchiViewModel model = new AnuSuchiViewModel();
                model.SubbudgetList = ent.Kharcha_Entry.Join(ent.Sub_Budget_Setup, x => x.SubBudgetId, y => y.Budget_Sub_Id, (x, y) => new AnuSuchiViewModel
                {
                    SubBudgetId = x.SubBudgetId ?? 0,
                    DeletedDate = x.DeletedDate,
                    Fiscal_Year_Record_Id = x.Fiscal_Year_Record_Id ?? 0,
                    budgetid = x.BudgetId ?? 0,
                    PlanningEntryType = x.PlanningEntryType,
                    KhrachaId = x.Kharcha_Entry_Id


                }).ToList();

                model.SubbudgetList = model.SubbudgetList.GroupBy(x => x.SubBudgetId).Select(g => g.FirstOrDefault()).ToList();
                foreach (var item in model.SubbudgetList)
                {
                    //item.ChaluList = ent.Kharcha_Entry.Where(x => x.SubBudgetId == item.SubBudgetId && x.Chalu_Punji == 1 && x.PlanningEntryType == planningEntrytype).Select(x => new AnuSuchiViewModel
                    item.ChaluList = ent.Kharcha_Entry.Join(ent.Planning_Entry, x => x.Kharcha_Entry_Id, y => y.KhrachaEntry_Id, (x, y) => new AnuSuchiViewModel
                    {
                        Fiscal_Year_Record_Id = x.Fiscal_Year_Record_Id ?? 0,
                        PlanningEntryType = x.PlanningEntryType,
                        //      WorkArea = x.WorkAreaId.ToString(),
                        planningid = x.Planning_Id ?? 0,
                        khrachaNumber = x.Kharcha_Code,
                        budgetid = x.BudgetId ?? 0,
                        SubBudgetId = x.SubBudgetId ?? 0,
                        KhrachaId = x.Kharcha_Entry_Id,
                        Chalu_Punji = x.Chalu_Punji ?? 0,
                        WardId = x.ward ?? 0,
                        KaryakramId = x.KaryekamId ?? 0,
                        iscontractedAwarded=y.IsContractAwarded??false

                    }).Where(x => x.SubBudgetId == item.SubBudgetId && x.Chalu_Punji == 1 && x.iscontractedAwarded==true ).ToList();
                    decimal chaluTotalAmountKista = 00;
                    decimal chaluweightage = 00;
                    foreach (var item2 in item.ChaluList)
                    {
                        var khrachaSourceDetailList = ent.Kharcha_Entry_Source_Detail.Where(x => x.Kharcha_Entry_Id == item2.KhrachaId).ToList();

                        if (khrachaSourceDetailList.Count > 0)
                        {
                            item2.KhrachaSourceViewModelList = ent.Kharcha_Entry_Source_Detail.Where(x => x.Kharcha_Entry_Id == item2.KhrachaId).Select(x => new AnuSuchiViewModel
                            {
                                KhrachaEntrySource_Id = x.Kharcha_Entry_Source_Detail_Id,
                                source_Id = x.Source_Id ?? 0,
                                Sub_source_Id = x.Source_Sub_Type_Id ?? 0,
                                SourcrType_Id = x.Source_Type_Id ?? 0,
                                KhrachaEntrydetailsAmount = x.Amount
                            }).ToList();
                        }
                        else
                        {
                            item2.KhrachaSourceViewModelList = new List<AnuSuchiViewModel>();
                        }
                        var planningentry = ent.Planning_Entry.Where(x => x.KhrachaEntry_Id == item2.KhrachaId ).FirstOrDefault();
                        if (planningentry != null)
                        {
                            item2.Planning_Entry_Id = planningentry.Planning_Entry_Id;
                            item2.WorkArea = planningentry.WorkAreaId ?? 0;
                            item2.PlanningEntryType = planningentry.PlanningEntryType;
                            item2.EstimatedAmount = planningentry.Planning_Estimated_Amount ?? 0;
                            item2.ProgressPercentage = planningentry.ProgressPercentage;
                            item2.bahutickLakxya = planningentry.BhautiickLakchya;
                            item2.AccepentanceHeading = planningentry.AccepentanceHeading;
                            item2.totalKhracha = Utility.CommonUtility.totalSourceAmountbyPlaningEntryid(item2.Planning_Entry_Id);
                            item2.KaryadeshGivenDate = planningentry.KaryadeshDate;
                            item2.isCompleted = planningentry.isCompleted??false;
                            decimal upabhoktaRakam = 00;
                            if (item2.KaryadeshGivenDate != null && item2.KaryadeshGivenDate !="")
                            {
                                item2.KaryadeshGivenDate = Utility.CommonUtility.getNepaliDate(planningentry.KaryadeshDate);
                                 item2.KaryadeshGivenDate = Utility.NepaliEnglishNumber.English_Nepali(item2.KaryadeshGivenDate);
                            }


                            #region for technical
                            var objtechnicalfirst = ent.Project_Technical.Where(x => x.Planning_Entry_ID == item2.Planning_Entry_Id && x.type == 1).FirstOrDefault();
                            if (objtechnicalfirst != null)
                            {
                                item2.Weightage = objtechnicalfirst.Weightage;
                                item2.Quantity = objtechnicalfirst.Quantity;
                                item2.EndDate = objtechnicalfirst.EndDate;
                                var kista = ent.Project_Contract_Financial.Where(x => x.Planning_Entry_Id == item2.Planning_Entry_Id && x.Kista_Kram == "पहिलो").FirstOrDefault();
                                if (kista != null)
                                {
                                    item2.First_Kista = kista.Kista_Rakam;

                                }

                            }
                            var objtechnicalSecond = ent.Project_Technical.Where(x => x.Planning_Entry_ID == item2.Planning_Entry_Id && x.type == 2).FirstOrDefault();
                            if (objtechnicalSecond != null)
                            {
                                item2.Weightage2 = objtechnicalSecond.Weightage;
                                item2.Quantity2 = objtechnicalSecond.Quantity;
                                item2.EndDate2 = objtechnicalSecond.EndDate;
                                var kista = ent.Project_Contract_Financial.Where(x => x.Planning_Entry_Id == item2.Planning_Entry_Id && x.Kista_Kram == "दोश्राे").FirstOrDefault();
                                if (kista != null)
                                {
                                    item2.Second_Kista = kista.Kista_Rakam;

                                }
                            }
                            var objtechnicalThird = ent.Project_Technical.Where(x => x.Planning_Entry_ID == item2.Planning_Entry_Id && x.type == 3).FirstOrDefault();
                            if (objtechnicalThird != null)
                            {
                                item2.Weightage3 = objtechnicalThird.Weightage;
                                item2.Quantity3 = objtechnicalThird.Quantity;
                                item2.EndDate3 = objtechnicalThird.EndDate;
                                var kista = ent.Project_Contract_Financial.Where(x => x.Planning_Entry_Id == item2.Planning_Entry_Id && x.Kista_Kram == "तेश्रो").FirstOrDefault();
                                if (kista != null)
                                {
                                    item2.Third_Kista = kista.Kista_Rakam;

                                }
                            }
                            var technicalDetailList = ent.Project_Technical.Where(x => x.Planning_Entry_ID == item2.Planning_Entry_Id).ToList();
                            if (technicalDetailList.Count > 0)
                            {
                                item2.totalweightage = (Convert.ToDecimal(item2.Weightage) + Convert.ToDecimal(item2.Weightage2) + Convert.ToDecimal(item2.Weightage3)).ToString();
                                item2.totalBudget = ((Convert.ToDecimal(item2.First_Kista)) + (Convert.ToDecimal(item2.Second_Kista)) + (Convert.ToDecimal(item2.Third_Kista))).ToString();
                                chaluTotalAmountKista = (chaluTotalAmountKista + Convert.ToDecimal(item2.totalBudget));
                                chaluweightage = (chaluweightage + Convert.ToDecimal(item2.totalweightage));
                            }

                            #endregion
                            #region for basicinfo
                            var organizationDetail = ent.Project_Contract_BasicInfo.Where(x => x.Planning_Entry_Id == item2.Planning_Entry_Id).FirstOrDefault();
                            if (organizationDetail != null)
                            {
                                item2.organizatio_detail_id = organizationDetail.Organization_Detail_Id ?? 0;
                                item2.ProjectEndData = organizationDetail.End_Date;
                                item2.ProjectEndData = Utility.NepaliEnglishNumber.English_Nepali(item2.ProjectEndData);
                                item2.ContactNumber = Utility.CommonUtility.getNumberFromOrganizationId(item2.organizatio_detail_id);
                                

                            }
                            #endregion
                            #region for benificiresase
                            var Obj_benificiaries = ent.Planning_Entry_Beneficiaries_Detail.Where(x => x.Planning_Entry_Id == item2.Planning_Entry_Id).FirstOrDefault();
                            if (Obj_benificiaries != null)
                            {
                               //item2.Male = Obj_benificiaries.TotalMale ?? 0;
                               // item2.Female = Obj_benificiaries.TotalFemale ?? 0;
                                item2.TotalPopulation = Obj_benificiaries.TotalPopulation ?? 0;
                            }
                            #endregion

                            #region for upabhokta details
                            var obj_upbhoktadetail = ent.Organization_Detail_SetUp.Where(x => x.Organization_Detail_Id == item2.organizatio_detail_id).FirstOrDefault();

                            if (obj_upbhoktadetail != null)
                            {
                                //item2.Male = Obj_benificiaries.TotalMale ?? 0;
                                // item2.Female = Obj_benificiaries.TotalFemale ?? 0;
                                item2.Male = obj_upbhoktadetail.male ?? 0;
                                item2.Female = obj_upbhoktadetail.Female ?? 0;
                            }
                            #endregion

                            #region for BhuKtani
                            var Obj_Bhuktani = ent.Bhuktanis.Where(x => x.PlanningEntry_Id == item2.Planning_Entry_Id).ToList();
                            if (Obj_Bhuktani.Any() )
                            {
                                decimal TotalBhuktaniRakam=00 ;
                                decimal RemainingBhuktaniRakam=00;
                                decimal number =00;
                                decimal KharchaNumber = 00;
                                foreach (var itemBhuktani in Obj_Bhuktani)
                                {
                                    var BhuktaniAmount = Decimal.TryParse(itemBhuktani.BhuktaniAmount,out number) ? number : 0;
                                    TotalBhuktaniRakam += BhuktaniAmount;
                                }
                                var dec_totalKhracha = Decimal.TryParse(item2.totalKhracha, out KharchaNumber) ? KharchaNumber : 0;
                                item2.HallSammaKoKhracha = TotalBhuktaniRakam.ToString();
                                RemainingBhuktaniRakam = dec_totalKhracha - TotalBhuktaniRakam;
                                RemainingBhuktaniRakam = RemainingBhuktaniRakam >= 0 ? RemainingBhuktaniRakam : 0;
                                item2.BhuktaniAmountLeft = RemainingBhuktaniRakam.ToString();
                            }
                            #endregion

                            #region for Additional_Source

                            var Obj_AdditionalSource = ent.Project_Additional_source.Where(x => x.PlaningEntry_id == item2.Planning_Entry_Id).ToList();
                            if (Obj_AdditionalSource.Any())
                            {

                                var upabhoktaSamitNagad = Obj_AdditionalSource.Where(x => x.additional_SourceId == 3).Sum(s => decimal.Parse(s.Amount));

                                var ShramdanRakam = Obj_AdditionalSource.Where(x => x.additional_SourceId == 1).Sum(s => decimal.Parse(s.Amount));

                                item2.upabhokataSamitiNagad = upabhoktaSamitNagad.ToString();
                                item2.ShramDanRakam = ShramdanRakam.ToString();
                                upabhoktaRakam = Convert.ToDecimal(item2.upabhokataSamitiNagad);
                            }
                            item2.JammaRakam = (upabhoktaRakam + Convert.ToDecimal(item2.totalKhracha)).ToString();
                            #endregion

                            #region For Progresss Percentage 
                            decimal percentageWorkDone = 00;
                            if (Convert.ToDecimal(item2.totalKhracha)>0 && Convert.ToDecimal(item2.EstimatedAmount) > 0)
                            {
                                percentageWorkDone=(Convert.ToDecimal(item2.totalKhracha)/ Convert.ToDecimal(item2.EstimatedAmount)*100);
                                item2.ProgressPercentage = percentageWorkDone.ToString("0.##");
                            }
                            #endregion
                        }

                    }
                    item.totalChalukisthaRakam = chaluTotalAmountKista.ToString("0.##");
                    item.totalChaluWeight = chaluweightage;
                    #region for pungi
                    //item.pungiList = ent.Kharcha_Entry.Where(x => x.SubBudgetId == item.SubBudgetId && x.Chalu_Punji == 2 ).Select(x => new AnuSuchiViewModel
                    //{
                    //    Fiscal_Year_Record_Id = x.Fiscal_Year_Record_Id ?? 0,
                    //    PlanningEntryType = x.PlanningEntryType,
                    //    //      WorkArea = x.WorkAreaId.ToString(),
                    //    planningid = x.Planning_Id ?? 0,
                    //    khrachaNumber = x.Kharcha_Code,
                    //    budgetid = x.BudgetId ?? 0,
                    //    SubBudgetId = x.SubBudgetId ?? 0,
                    //    KhrachaId = x.Kharcha_Entry_Id,
                    //    Chalu_Punji = x.Chalu_Punji ?? 0,
                    //    WardId = x.ward ?? 0,
                    //    KaryakramId = x.KaryekamId ?? 0


                    //}).ToList();
                    item.pungiList= ent.Kharcha_Entry.Join(ent.Planning_Entry, x => x.Kharcha_Entry_Id, y => y.KhrachaEntry_Id, (x, y) => new AnuSuchiViewModel
                    {
                        Fiscal_Year_Record_Id = x.Fiscal_Year_Record_Id ?? 0,
                        PlanningEntryType = x.PlanningEntryType,
                        //      WorkArea = x.WorkAreaId.ToString(),
                        planningid = x.Planning_Id ?? 0,
                        khrachaNumber = x.Kharcha_Code,
                        budgetid = x.BudgetId ?? 0,
                        SubBudgetId = x.SubBudgetId ?? 0,
                        KhrachaId = x.Kharcha_Entry_Id,
                        Chalu_Punji = x.Chalu_Punji ?? 0,
                        WardId = x.ward ?? 0,
                        KaryakramId = x.KaryekamId ?? 0,
                        iscontractedAwarded = y.IsContractAwarded ?? false

                    }).Where(x => x.SubBudgetId == item.SubBudgetId && x.Chalu_Punji == 2 && x.iscontractedAwarded == true).ToList();

                    decimal pungiTotalAmountKista = 00;
                    decimal pungiweightage = 00;
                    foreach (var item2 in item.pungiList)
                    {
                        var khrachaSourceDetailList = ent.Kharcha_Entry_Source_Detail.Where(x => x.Kharcha_Entry_Id == item2.KhrachaId ).ToList();

                        if (khrachaSourceDetailList.Count > 0)
                        {
                            item2.KhrachaSourceViewModelList = ent.Kharcha_Entry_Source_Detail.Where(x => x.Kharcha_Entry_Id == item2.KhrachaId).Select(x => new AnuSuchiViewModel
                            {
                                KhrachaEntrySource_Id = x.Kharcha_Entry_Source_Detail_Id,
                                source_Id = x.Source_Id ?? 0,
                                Sub_source_Id = x.Source_Sub_Type_Id ?? 0,
                                SourcrType_Id = x.Source_Type_Id ?? 0,
                                KhrachaEntrydetailsAmount = x.Amount
                            }).ToList();
                        }
                        else
                        {
                            item2.KhrachaSourceViewModelList = new List<AnuSuchiViewModel>();
                        }
                        var planningentry = ent.Planning_Entry.Where(x => x.KhrachaEntry_Id == item2.KhrachaId ).FirstOrDefault();
                        if (planningentry != null)
                        {
                            item2.Planning_Entry_Id = planningentry.Planning_Entry_Id;
                            item2.WorkArea = planningentry.WorkAreaId ?? 0;
                            item2.PlanningEntryType = planningentry.PlanningEntryType;
                            item2.EstimatedAmount = planningentry.Planning_Estimated_Amount??0;
                            item2.ProgressPercentage = planningentry.ProgressPercentage;
                            item2.bahutickLakxya = planningentry.BhautiickLakchya;
                            item2.AccepentanceHeading = planningentry.AccepentanceHeading;
                            item2.totalKhracha = Utility.CommonUtility.totalSourceAmountbyPlaningEntryid(item2.Planning_Entry_Id);
                            item2.KaryadeshGivenDate = planningentry.KaryadeshDate;
                            item2.isCompleted = planningentry.isCompleted ?? false;

                            if (item2.KaryadeshGivenDate != null && item2.KaryadeshGivenDate != "")
                            {
                                item2.KaryadeshGivenDate = Utility.CommonUtility.getNepaliDate(planningentry.KaryadeshDate);
                                  item2.KaryadeshGivenDate = Utility.NepaliEnglishNumber.English_Nepali(item2.KaryadeshGivenDate);
                            }
                            #region for technical
                            var objtechnicalfirst = ent.Project_Technical.Where(x => x.Planning_Entry_ID == item2.Planning_Entry_Id && x.type == 1).FirstOrDefault();
                            if (objtechnicalfirst != null)
                            {
                                item2.Weightage = objtechnicalfirst.Weightage;
                                item2.Quantity = objtechnicalfirst.Quantity;
                                item2.EndDate = objtechnicalfirst.EndDate;
                                var kista = ent.Project_Contract_Financial.Where(x => x.Planning_Entry_Id == item2.Planning_Entry_Id && x.Kista_Kram == "पहिलो").FirstOrDefault();
                                if (kista != null)
                                {
                                    item2.First_Kista = kista.Kista_Rakam;

                                }

                            }
                            var objtechnicalSecond = ent.Project_Technical.Where(x => x.Planning_Entry_ID == item2.Planning_Entry_Id && x.type == 2).FirstOrDefault();
                            if (objtechnicalSecond != null)
                            {
                                item2.Weightage2 = objtechnicalSecond.Weightage;
                                item2.Quantity2 = objtechnicalSecond.Quantity;
                                item2.EndDate2 = objtechnicalSecond.EndDate;
                                var kista = ent.Project_Contract_Financial.Where(x => x.Planning_Entry_Id == item2.Planning_Entry_Id && x.Kista_Kram == "दोश्राे").FirstOrDefault();
                                if (kista != null)
                                {
                                    item2.Second_Kista = kista.Kista_Rakam;

                                }
                            }
                            var objtechnicalThird = ent.Project_Technical.Where(x => x.Planning_Entry_ID == item2.Planning_Entry_Id && x.type == 3).FirstOrDefault();
                            if (objtechnicalThird != null)
                            {
                                item2.Weightage3 = objtechnicalThird.Weightage;
                                item2.Quantity3 = objtechnicalThird.Quantity;
                                item2.EndDate3 = objtechnicalThird.EndDate;
                                var kista = ent.Project_Contract_Financial.Where(x => x.Planning_Entry_Id == item2.Planning_Entry_Id && x.Kista_Kram == "तेश्रो").FirstOrDefault();
                                if (kista != null)
                                {
                                    item2.Third_Kista = kista.Kista_Rakam;

                                }
                            }

                            var technicalDetailList = ent.Project_Technical.Where(x => x.Planning_Entry_ID == item2.Planning_Entry_Id).ToList();
                            if (technicalDetailList.Count > 0)
                            {
                                item2.totalweightage = (Convert.ToDecimal(item2.Weightage) + Convert.ToDecimal(item2.Weightage2) + Convert.ToDecimal(item2.Weightage3)).ToString();
                                item2.totalBudget = (Convert.ToDecimal(item2.First_Kista) + Convert.ToDecimal(item2.Second_Kista) + Convert.ToDecimal(item2.Third_Kista)).ToString();

                                pungiTotalAmountKista = (pungiTotalAmountKista + Convert.ToDecimal(item2.totalBudget));
                                pungiweightage = (pungiweightage + Convert.ToDecimal(item2.totalweightage));
                            }

                            #endregion

                            #region for basicinfo
                            var organizationDetail = ent.Project_Contract_BasicInfo.Where(x => x.Planning_Entry_Id == item2.Planning_Entry_Id ).FirstOrDefault();
                            if (organizationDetail != null)
                            {
                                item2.organizatio_detail_id = organizationDetail.Organization_Detail_Id??0;
                                item2.ProjectEndData = organizationDetail.End_Date;
                                item2.ProjectEndData= Utility.NepaliEnglishNumber.English_Nepali(item2.ProjectEndData);
                                item2.ContactNumber = Utility.CommonUtility.getNumberFromOrganizationId(item2.organizatio_detail_id);

                            }
                            #endregion
                            #region for benificiresase
                            var Obj_benificiaries = ent.Planning_Entry_Beneficiaries_Detail.Where(x => x.Planning_Entry_Id == item2.Planning_Entry_Id).FirstOrDefault();
                            if (Obj_benificiaries != null)
                            {
                                //item2.Male = Obj_benificiaries.TotalMale ??0;
                                //item2.Female = Obj_benificiaries.TotalFemale ?? 0;
                                item2.TotalPopulation = Obj_benificiaries.TotalPopulation??0;

                            }
                            #endregion

                            #region for upabhokta details
                            var obj_upbhoktadetail = ent.Organization_Detail_SetUp.Where(x => x.Organization_Detail_Id == item2.organizatio_detail_id).FirstOrDefault();

                            if (obj_upbhoktadetail != null)
                            {
                                //item2.Male = Obj_benificiaries.TotalMale ?? 0;
                                // item2.Female = Obj_benificiaries.TotalFemale ?? 0;
                                item2.Male = obj_upbhoktadetail.male ?? 0;
                                item2.Female = obj_upbhoktadetail.Female ?? 0;
                            }
                            #endregion

                            #region for BhuKtani
                            var Obj_Bhuktani = ent.Bhuktanis.Where(x => x.PlanningEntry_Id == item2.Planning_Entry_Id).ToList();
                            if (Obj_Bhuktani.Any())
                            {
                                decimal TotalBhuktaniRakam = 00;
                                decimal RemainingBhuktaniRakam = 00;
                                decimal number = 00;
                                decimal KharchaNumber = 00;
                                foreach (var itemBhuktani in Obj_Bhuktani)
                                {
                                    var BhuktaniAmount = Decimal.TryParse(itemBhuktani.BhuktaniAmount, out number) ? number : 0;
                                    TotalBhuktaniRakam += BhuktaniAmount;
                                }
                                var dec_totalKhracha = Decimal.TryParse(item2.totalKhracha, out KharchaNumber) ? KharchaNumber : 0;
                                item2.HallSammaKoKhracha = TotalBhuktaniRakam.ToString("0.##");
                                RemainingBhuktaniRakam = dec_totalKhracha - TotalBhuktaniRakam;
                                RemainingBhuktaniRakam = RemainingBhuktaniRakam >= 0 ? RemainingBhuktaniRakam : 0;
                                item2.BhuktaniAmountLeft = RemainingBhuktaniRakam.ToString("0.##");
                            }
                            #endregion
                            #region for Additional_Source

                            var Obj_AdditionalSource = ent.Project_Additional_source.Where(x => x.PlaningEntry_id == item2.Planning_Entry_Id).ToList();
                            if (Obj_AdditionalSource.Any())
                            {

                                var upabhoktaSamitNagad = Obj_AdditionalSource.Where(x => x.additional_SourceId == 3).Sum(s => decimal.Parse(s.Amount));

                                var ShramdanRakam = Obj_AdditionalSource.Where(x => x.additional_SourceId == 1).Sum(s => decimal.Parse(s.Amount));

                                item2.upabhokataSamitiNagad = upabhoktaSamitNagad.ToString();
                                item2.ShramDanRakam = ShramdanRakam.ToString();
                            }
                            #endregion

                            #region For Progresss Percentage 
                            decimal percentageWorkDone = 00;
                            if (Convert.ToDecimal(item2.totalKhracha) > 0 && Convert.ToDecimal(item2.EstimatedAmount) > 0)
                            {
                                percentageWorkDone = (Convert.ToDecimal(item2.totalKhracha) / Convert.ToDecimal(item2.EstimatedAmount) * 100);
                                item2.ProgressPercentage = percentageWorkDone.ToString("0.##");
                            }
                            #endregion
                        }

                    }
                    item.totalpungikisthaRakam = pungiTotalAmountKista.ToString();
                    item.totalpungiWeitage = pungiweightage;
                    #endregion

                }

                return model.SubbudgetList;
            }

        }
        //enede


    }
}