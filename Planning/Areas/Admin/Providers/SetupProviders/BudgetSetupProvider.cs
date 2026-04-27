using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class BudgetSetupProvider
    {
        public bool InsertSourceSetup(SourceSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var SourceSetupEntity = new Source_Setup()
                {
                    Source_Name_English = model.Source_Name_English,
                    Source_Name_Nepali = model.Source_Name_Nepali,
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    DeletedBy = model.DeletedBy,
                    UpdatedBy = model.UpdatedBy,
                    UpdatedDate = model.UpdatedDate,
                    CreatedDate = DateTime.Now,
                };
                ent.Source_Setup.Add(SourceSetupEntity);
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

        public List<SourceSetupViewModel> SourceList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<SourceSetupViewModel> Source = ent.Source_Setup.Select(x => new SourceSetupViewModel()
                {
                    Source_Id = x.Source_Id,
                    Source_Name_English = x.Source_Name_English,
                    Source_Name_Nepali = x.Source_Name_Nepali,
                    Status = x.Status ?? false,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                    UpdatedBy = x.UpdatedBy,
                    UpdatedDate = x.UpdatedDate,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                }).Where(x => x.Status == true && x.DeletedDate == null).ToList();
                return Source;
            }
        }

        public SourceSetupViewModel GetSourceById(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                SourceSetupViewModel model = new SourceSetupViewModel();
                var data = ent.Source_Setup.Where(x => x.Source_Id == id).Select(x => new SourceSetupViewModel()
                {
                    Source_Id = x.Source_Id,
                    Source_Name_English = x.Source_Name_English,
                    Source_Name_Nepali = x.Source_Name_Nepali,
                    Status = x.Status ?? false,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                    UpdatedBy = x.UpdatedBy,
                    UpdatedDate = x.UpdatedDate,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,

                }).SingleOrDefault();
                return data;
            }
        }

        public bool UpdateSource(SourceSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Source_Setup.Where(x => x.Source_Id == model.Source_Id).SingleOrDefault();
                data.Source_Id = model.Source_Id;
                data.Source_Name_English = model.Source_Name_English;
                data.Source_Name_Nepali = model.Source_Name_Nepali;
                data.UpdatedDate = DateTime.Now;
                data.Status = model.Status;
                data.UpdatedBy = model.UpdatedBy;
                int i = ent.SaveChanges();
                if (i > 0)
                    return true;
                else
                    return false;
            }
        }

        public bool DeleteSource(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                SourceSetupViewModel model = new SourceSetupViewModel();
                var data = ent.Source_Setup.Where(x => x.Source_Id == id).SingleOrDefault();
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



        #region sourcetype setup
        public bool InsertSourceTypeSetup(SourceTypeSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var SourceTypeSetupEntity = new Source_Type_Setup()
                {
                    Source_Id = model.Source_Id,
                    Source_Sub_Type_Id = model.Source_Sub_Type_Id,
                    Source_Type_Name_English = model.Source_Type_Name_English,
                    Source_Type_Name_Nepali = model.Source_Type_Name_Nepali,
                    //Loan_Grant_Id = model.Loan_Grant_Id,
                    //Demand_NoDemand_Id = model.Demand_NoDemand_Id,
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    DeletedBy = model.DeletedBy,
                    UpdatedBy = model.UpdatedBy,
                    UpdatedDate = model.UpdatedDate,

                    CreatedDate = DateTime.Now,
                };
                ent.Source_Type_Setup.Add(SourceTypeSetupEntity);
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

        public List<SourceTypeSetupViewModel> SourceTypeList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<SourceTypeSetupViewModel> Source = ent.Source_Type_Setup.Select(x => new SourceTypeSetupViewModel()
                {
                    Source_Id = x.Source_Id,
                    Source_Type_Id = x.Source_Type_Id,
                    SourceSubType = x.Source_Sub_Type.Source_Sub_Type_Name_Nepali,
                    Source_Type_Name_English = x.Source_Type_Name_English,
                    Source_Type_Name_Nepali = x.Source_Type_Name_Nepali,
                    LoanGrant = x.Loan_Grant.Name_Nepali,
                    DemandNoDemand = x.Demand_NoDemand.Name_Nepali,
                    Status = x.Status ?? false,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                    UpdatedBy = x.UpdatedBy,
                    UpdatedDate = x.UpdatedDate,


                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                }).Where(x => x.Status == true && x.DeletedDate == null).ToList();
                foreach (var item in Source)
                {
                    if (ent.Source_Setup.Where(x => x.Source_Id == item.Source_Id).Count() > 0)
                    {
                        var a = ent.Source_Setup.Where(x => x.Source_Id == item.Source_Id).FirstOrDefault().Source_Name_Nepali;
                        item.SourceName = a;


                    }

                }
                return Source;
            }
        }

        public SourceTypeSetupViewModel GetSourceTypeById(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                SourceTypeSetupViewModel model = new SourceTypeSetupViewModel();
                var data = ent.Source_Type_Setup.Where(x => x.Source_Type_Id == id).Select(x => new SourceTypeSetupViewModel()
                {
                    Source_Id = x.Source_Id,
                    Source_Type_Id = x.Source_Type_Id,
                    Source_Sub_Type_Id = x.Source_Sub_Type_Id,
                    Source_Type_Name_English = x.Source_Type_Name_English,
                    Source_Type_Name_Nepali = x.Source_Type_Name_Nepali,
                    Loan_Grant_Id = x.Loan_Grant_Id,
                    Demand_NoDemand_Id = x.Demand_NoDemand_Id,
                    Status = x.Status ?? false,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                    UpdatedBy = x.UpdatedBy,
                    UpdatedDate = x.UpdatedDate,


                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,

                }).SingleOrDefault();


                return data;
            }
        }

        public bool UpdateSourceType(SourceTypeSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Source_Type_Setup.Where(x => x.Source_Type_Id == model.Source_Type_Id).SingleOrDefault();
                data.Source_Id = model.Source_Id;
                data.Source_Type_Id = model.Source_Type_Id;
                data.Source_Sub_Type_Id = model.Source_Sub_Type_Id;
                data.Source_Type_Name_English = model.Source_Type_Name_English;
                data.Source_Type_Name_Nepali = model.Source_Type_Name_Nepali;
                //data.Loan_Grant_Id = model.Loan_Grant_Id;
                //data.Demand_NoDemand_Id = model.Demand_NoDemand_Id;
                //data.Etnic_code = model.Etnic_code;
                //  data.DeletedBy = model.DeletedBy;
                // data.DeletedeDate = model.DeletedeDate;
                //   data.UpdatedBy = model.UpdatedBy;
                data.UpdatedDate = DateTime.Now;
                data.Status = model.Status;
                data.UpdatedBy = model.UpdatedBy;

                //data.CreatedBy = model.CreatedBy;
                // data.CreatedDate = model.CreatedDate;
                int i = ent.SaveChanges();
                if (i > 0)
                    return true;
                else
                    return false;
            }
        }

        public bool DeleteSourceType(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                SourceTypeSetupViewModel model = new SourceTypeSetupViewModel();
                var data = ent.Source_Type_Setup.Where(x => x.Source_Type_Id == id).SingleOrDefault();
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

        #endregion 
        #region budgets
        public bool InsertBudgetSetup(BudgetSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                //var BudgetSetupEntity = new Budget_Setup()
                //{
                //    Budget_Name_English = model.Budget_Name_English,
                //    Budget_Name_Nepali = model.Budget_Name_Nepali,
                //    Budget_Code = model.Budget_Code,
                //    Status = true,
                //    CreatedBy = model.CreatedBy,
                //    DeletedBy = model.DeletedBy,
                //    UpdatedBy = model.UpdatedBy,
                //    UpdatedDate = model.UpdatedDate,
                //    CreatedDate = DateTime.Now,
                //};
                //ent.Budget_Setup.Add(BudgetSetupEntity);

                foreach (var item in model.BudgetNameList)
                {
                    var BudgetSetupEntity = new Budget_Setup()
                    {
                        Budget_Name_English = item.Budget_Name_English,
                        Budget_Name_Nepali = item.Budget_Name_Nepali,
                        Budget_Code = item.Budget_Code,
                        Status = true,
                        CreatedBy = model.CreatedBy,
                        CreatedDate = DateTime.Now,
                    };
                    ent.Budget_Setup.Add(BudgetSetupEntity);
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


        public List<BudgetSetupViewModel> BudgetList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<BudgetSetupViewModel> budget = ent.Budget_Setup.Select(x => new BudgetSetupViewModel()
                {
                    Budget_Name_English = x.Budget_Name_English,
                    Budget_Name_Nepali = x.Budget_Name_Nepali,
                    Budget_Id = x.Budget_Id,
                    Budget_Code = x.Budget_Code,
                    Status = x.Status ?? false,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                    UpdatedBy = x.UpdatedBy,
                    UpdatedDate = x.UpdatedDate,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                }).Where(x => x.Status == true && x.DeletedDate == null).ToList();
                return budget;
            }
        }

        public BudgetSetupViewModel GetBudgetById(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                BudgetSetupViewModel model = new BudgetSetupViewModel();
                var data = ent.Budget_Setup.Where(x => x.Budget_Id == id).Select(x => new BudgetSetupViewModel()
                {
                    Budget_Id = x.Budget_Id,
                    Budget_Name_English = x.Budget_Name_English,
                    Budget_Name_Nepali = x.Budget_Name_Nepali,
                    Budget_Code = x.Budget_Code,
                    Status = x.Status ?? false,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                    UpdatedBy = x.UpdatedBy,
                    UpdatedDate = x.UpdatedDate,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,

                }).SingleOrDefault();
                return data;
            }
        }

        public bool UpdateBudjet(BudgetSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Budget_Setup.Where(x => x.Budget_Id == model.Budget_Id).SingleOrDefault();
                data.Budget_Name_English = model.Budget_Name_English;
                data.Budget_Name_Nepali = model.Budget_Name_Nepali;
                data.Budget_Id = model.Budget_Id;
                data.Budget_Code = model.Budget_Code;
                data.UpdatedDate = DateTime.Now;
                data.Status = model.Status;
                data.UpdatedBy = model.UpdatedBy;
                int i = ent.SaveChanges();
                if (i > 0)
                    return true;
                else
                    return false;
            }
        }

        public bool Deletebudget(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                BudgetSetupViewModel model = new BudgetSetupViewModel();
                var data = ent.Budget_Setup.Where(x => x.Budget_Id == id).SingleOrDefault();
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
        #endregion

        #region SubBudget
        public bool InsertSubBudgetSetup(Sub_Budget_SetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                //var SubBudgetSetupEntity = new Sub_Budget_Setup()
                //{
                //    Budget_Id = model.Budget_Id,
                //    Budget_Sub_Id_Name_English = model.Budget_Sub_Id_Name_English,
                //    Budget_Sub_Id_Name_Nepali = model.Budget_Sub_Id_Name_Nepali,
                //    Budget_Sub_Code = model.Budget_Sub_Code,
                //    Status = true,
                //    CreatedBy = model.CreatedBy,
                //    DeletedBy = model.DeletedBy,
                //    UpDatedBy = model.UpDatedBy,
                //    UpdatedDate = model.UpdatedDate,
                //    CreatedDate = DateTime.Now,
                //};
                //ent.Sub_Budget_Setup.Add(SubBudgetSetupEntity);


                foreach (var item in model.SubBudgetNameList)
                {
                    var SubBudgetSetupEntity = new Sub_Budget_Setup()
                    {
                        Budget_Id = item.Budget_Id,
                        Budget_Sub_Id_Name_English = item.Budget_Sub_Id_Name_English,
                        Budget_Sub_Id_Name_Nepali = item.Budget_Sub_Id_Name_Nepali,
                        Budget_Sub_Code = item.Budget_Sub_Code,
                        Status = true,
                        CreatedBy = model.CreatedBy,
                        CreatedDate = DateTime.Now,
                    };
                    ent.Sub_Budget_Setup.Add(SubBudgetSetupEntity);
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

        public List<Sub_Budget_SetupViewModel> SubBudgetList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<Sub_Budget_SetupViewModel> subbudget = ent.Sub_Budget_Setup.Select(x => new Sub_Budget_SetupViewModel()
                {
                    Budget_Id = x.Budget_Id,
                    Budget_Sub_Id = x.Budget_Sub_Id,
                    BudgetName = x.Budget_Setup.Budget_Name_Nepali,
                    Budget_Sub_Id_Name_Nepali = x.Budget_Sub_Id_Name_Nepali,
                    Budget_Sub_Id_Name_English = x.Budget_Sub_Id_Name_English,
                    Budget_Sub_Code = x.Budget_Sub_Code,
                    Status = x.Status ?? false,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                    UpDatedBy = x.UpDatedBy,
                    UpdatedDate = x.UpdatedDate,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                }).Where(x => x.Status == true && x.DeletedDate == null).ToList();
                return subbudget;
            }
        }

        public Sub_Budget_SetupViewModel GetSubBudgetById(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                Sub_Budget_SetupViewModel model = new Sub_Budget_SetupViewModel();
                var data = ent.Sub_Budget_Setup.Where(x => x.Budget_Sub_Id == id).Select(x => new Sub_Budget_SetupViewModel()
                {
                    Budget_Id = x.Budget_Id,
                    Budget_Sub_Id = x.Budget_Sub_Id,
                    Budget_Sub_Id_Name_Nepali = x.Budget_Sub_Id_Name_Nepali,
                    Budget_Sub_Id_Name_English = x.Budget_Sub_Id_Name_English,
                    Budget_Sub_Code = x.Budget_Sub_Code,
                    Status = x.Status ?? false,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate,
                    UpDatedBy = x.UpDatedBy,
                    UpdatedDate = x.UpdatedDate,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,

                }).SingleOrDefault();
                return data;
            }
        }

        public bool UpdateSubBudjet(Sub_Budget_SetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.Sub_Budget_Setup.Where(x => x.Budget_Sub_Id == model.Budget_Sub_Id).SingleOrDefault();
                data.Budget_Sub_Id = model.Budget_Sub_Id;
                data.Budget_Id = model.Budget_Id;
                data.Budget_Sub_Id_Name_English = model.Budget_Sub_Id_Name_English;
                data.Budget_Sub_Id_Name_Nepali = model.Budget_Sub_Id_Name_Nepali;
                data.Budget_Sub_Code = model.Budget_Sub_Code;
                data.UpdatedDate = DateTime.Now;
                data.Status = model.Status;
                data.UpDatedBy = model.UpDatedBy;
                int i = ent.SaveChanges();
                if (i > 0)
                    return true;
                else
                    return false;
            }
        }

        public bool DeleteSubBudget(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                Sub_Budget_SetupViewModel model = new Sub_Budget_SetupViewModel();
                var data = ent.Sub_Budget_Setup.Where(x => x.Budget_Sub_Id == id).SingleOrDefault();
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

        #endregion
    }
}