using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Planning.Areas.Admin.Models.SetupViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Providers.SetupProviders
{
    public class Organization_Detail_SetUpProvider
    {
        public bool InsertOrganization_Detail(Organization_Detail_SetUpViewModel model)
        {
            int organization_Detail_Id = 0;

            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var OrganigationDetailIdEntity = new Organization_Detail_SetUp()
                {
                    Organization_Type_Id = model.Organization_Type_Id,
                    Organization_Name_English = model.Organization_Name_English,
                    Organization_Name_Nepali = model.Organization_Name_Nepali,
                    Organization_District_Id = model.Organization_District_Id,
                    Organization_State_Id = model.Organization_State_Id,
                    Organization_Municipality_Id = model.Organization_Municipality_Id ?? 0,
                    Organization_Ward_Id = model.Organization_Ward_Id,
                    Organization_Approved_Agency = model.Organization_Approved_Agency,
                    Registration_Date = model.Registration_Date,
                    Registration_Number = model.Registration_Number,
                    Contact_Person_Number = model.Contact_Person_Number,
                    Contact_Person_Name = model.Contact_Person_Name,
                    Contact_Person_Phone = model.Contact_Person_Phone,
                    Office_Email = model.Office_Email,
                    Office_Fax = model.Office_Fax,
                    Office_Pan_Number = model.Office_Pan_Number,
                    Office_Phone = model.Office_Phone,
                    WebAddress = model.WebAddress,
                    Gathan_Process = model.Gathan_Process,
                    Adhachyata = model.Adhachyata,
                    PresentTotal = model.PresentTotal,
                    Ghatan_Date = model.Ghatan_Date,

                    //added
                    Orgination_Bank_Id = model.Orgination_Bank_Id,
                    male = model.Male,
                    Female=model.Female,
                    Present_beneficiaries=model.Present_beneficiaries,
                    Absent_beneficiaries=model.Absent_beneficiaries,
                    
                    Status = true,
                    CreatedBy = model.CreatedBy,
                    UpDatedBy = model.UpDatedBy,
                    UpDatedDate = model.UpDatedDate,
                    CreatedDate = DateTime.Now,
                };
                ent.Organization_Detail_SetUp.Add(OrganigationDetailIdEntity);
                organization_Detail_Id = OrganigationDetailIdEntity.Organization_Detail_Id;

                //if(model.Organization_Type_Id==2 || model.Organization_Type_Id==3)
                //{
                //    var OmdEntity = new Organization_Member_Detail()
                //    {
                //        Organization_Detail_Id = organization_Detail_Id,
                //        Organization_Member_Name_English = model.mOrganization_Member_Name_English,
                //        Organization_Member_Name_Nepali = model.mOrganization_Member_Name_Nepali,
                //        GrandFather_Name = model.mGrandFather_Name,
                //        Citizenship_No = model.mCitizenship_No,
                //        Father_Husband_Name = model.mFather_Husband_Name,
                //        Gender = model.mGender,
                //        Status = true,
                //        CreatedBy = model.mCreatedBy,
                //        DeletedBy = model.mDeletedBy,
                //        UpdatedBy = model.mUpdatedBy,
                //        UpdatedDate = model.mUpdatedDate,
                //        CreatedDate = DateTime.Now,
                //    };
                //    ent.Organization_Member_Detail.Add(OmdEntity);
                //}
                //else if(model.Organization_Type_Id == 1)
                //{
                    foreach (var item in model.SadashyaSamitiList)
                    {
                    var array = model.SadashyaSamitiList.Select(x => x.Citizenship_No).ToArray();
                    var duplicates = array
                    .GroupBy(p => p)
                    .Where(g => g.Count() > 1)
                     .Select(g => g.Key);

                    var s = duplicates.Count();
                    if (duplicates.Count() > 0)
                    {
                        return false;
                    }

                    if (item.Citizenship_No!=null)
                    {
                        var check = ent.Organization_Upabhokta_Member_List.Where(x => x.Citizenship_No == item.Citizenship_No).ToList();
                        if (check.Count==0)
                        {
                            var upabhoktaMemberEntity = new Organization_Upabhokta_Member_List()
                            {
                                Organization_Detail_Id = organization_Detail_Id,
                                Padadhikari_Name = item.Padadhikari_Name,
                                Gender = item.Gender,
                                Position = item.Position,
                                Father_Husband_Name = item.Father_Husband_Name,
                                Grand_Father_Name = item.Grand_Father_Name,
                                Mobile_No = item.Mobile_No,
                                Remarks = item.Remarks,
                                Status = true,
                                CreatedBy = model.CreatedBy,
                                CreatedDate = DateTime.Now,
                                Citizenship_No = item.Citizenship_No,
                                Address = item.Address,
                                JariMiti = item.JariMiti,
                                JariJilla = item.JariJilla,
                                khataStatus = item.khataStatus,

                            };
                            ent.Organization_Upabhokta_Member_List.Add(upabhoktaMemberEntity);
                        }
                        else
                        {
                            return false;
                        }
                    }
                   }
                //}


                int i = ent.SaveChanges();
                
                if (i > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }




                //var OrganigationDetailIdEntity = new Organization_Detail_SetUp()
                //{
                //    Organization_Type_Id = model.Organization_Type_Id,
                //    Status = true,
                //    Organization_Name_English = model.Organization_Name_English,
                //    Organization_Name_Nepali = model.Organization_Name_Nepali,
                //    Organization_District_Id = model.Organization_District_Id,
                //    Organization_State_Id = model.Organization_State_Id,
                //    Organization_Municipality_Id = model.Organization_Municipality_Id,
                //    Organization_Ward_Id = model.Organization_Ward_Id,
                //    Organization_Approved_Agency = model.Organization_Approved_Agency,
                //    Registration_Date = model.Registration_Date,
                //    Registration_Number = model.Registration_Number,
                //    Contact_Person_Number = model.Contact_Person_Number,
                //    Contact_Person_Name = model.Contact_Person_Name,
                //    Contact_Person_Phone = model.Contact_Person_Phone,
                //    Office_Email = model.Office_Email,
                //    Office_Fax = model.Office_Fax,
                //    Office_Pan_Number = model.Office_Pan_Number,
                //    Office_Phone = model.Office_Phone,
                //    WebAddress = model.WebAddress,
                //    Gathan_Process=model.Gathan_Process,
                //    Adhachyata=model.Adhachyata,
                //    PresentTotal=model.PresentTotal,
                //    CreatedBy = model.CreatedBy,
                //    UpDatedBy = model.UpDatedBy,
                //    UpDatedDate = model.UpDatedDate,
                //    CreatedDate = DateTime.Now,
                //};
                //ent.Organization_Detail_SetUp.Add(OrganigationDetailIdEntity);
                //int i = ent.SaveChanges();
                //#region omd
                //int? max = ent.Organization_Detail_SetUp.Max(x => (int?)x.Organization_Detail_Id);
                //var OmdEntity = new Organization_Member_Detail()
                //{
                //    Organization_Detail_Id = max,
                //    Organization_Member_Name_English = model.mOrganization_Member_Name_English,
                //    Organization_Member_Name_Nepali = model.mOrganization_Member_Name_Nepali,
                //    GrandFather_Name = model.mGrandFather_Name,
                //    Citizenship_No = model.mCitizenship_No,
                //    Father_Husband_Name = model.mFather_Husband_Name,
                //    Gender = model.mGender,
                //    Status = true,
                //    CreatedBy = model.mCreatedBy,
                //    DeletedBy = model.mDeletedBy,
                //    UpdatedBy = model.mUpdatedBy,
                //    UpdatedDate = model.mUpdatedDate,
                //    CreatedDate = DateTime.Now,
                //};
                //ent.Organization_Member_Detail.Add(OmdEntity);
                //int j = ent.SaveChanges();
                //#endregion
                //if (j > 0)
                //{
                //    return true;
                //}
                //else
                //{
                //    return false;
                //}


            }
        }

        public List<Organization_Detail_SetUpViewModel> OrganigationDetailList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<Organization_Detail_SetUpViewModel> OrganigationDetail = ent.Organization_Detail_SetUp.Select(x => new Organization_Detail_SetUpViewModel()
                {
                    Organization_Detail_Id = x.Organization_Detail_Id,
                    Organization_Type_Id = x.Organization_Type_Id,
                    Organizatin_Type_Name = x.Organiation_Type_Setup.Organiation_Type_Name_Nepali,
                    Status = true,
                    Organization_Name_English = x.Organization_Name_English,
                    Organization_Name_Nepali = x.Organization_Name_Nepali,
                    Organization_District_Id = x.Organization_District_Id,
                    Organization_State_Id = x.Organization_State_Id,
                    Organization_Municipality_Id = x.Organization_Municipality_Id,
                    Organization_Ward_Id = x.Organization_Ward_Id,
                    Organization_Approved_Agency = x.Organization_Approved_Agency,
                    Registration_Date = x.Registration_Date,
                    Registration_Number = x.Registration_Number,
                    Contact_Person_Number = x.Contact_Person_Number,
                    Contact_Person_Name = x.Contact_Person_Name,
                    Contact_Person_Phone = x.Contact_Person_Phone,
                    Office_Email = x.Office_Email,
                    Office_Fax = x.Office_Fax,
                    Office_Pan_Number = x.Office_Pan_Number,
                    Office_Phone = x.Office_Phone,
                    WebAddress = x.WebAddress,

                    //added
                    Male=x.male??0,
                    Female=x.Female??0,

                    Present_beneficiaries=x.Present_beneficiaries,
                    Absent_beneficiaries=x.Absent_beneficiaries,
                    CreatedBy = x.CreatedBy,
                    UpDatedBy = x.UpDatedBy,
                    UpDatedDate = x.UpDatedDate,
                    CreatedDate = DateTime.Now,
                    DeletedBy = x.DeletedBy,
                    DeletedDate = x.DeletedDate
                }).Where(x => x.Status == true && x.DeletedDate == null).ToList();
                return OrganigationDetail;
            }
        }

        public Organization_Detail_SetUpViewModel GetOrganizationById(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var organizationdetail = ent.Organization_Detail_SetUp.Where(x => x.Organization_Detail_Id == id).FirstOrDefault();
                var organizationtype = organizationdetail == null ? 0 : organizationdetail.Organization_Type_Id;
                Organization_Detail_SetUpViewModel model = new Organization_Detail_SetUpViewModel();
                if (organizationtype < 0)
                {
                    Organization_Detail_SetUpViewModel data = (from ods in ent.Organization_Detail_SetUp
                                                             //  join omd in ent.Organization_Member_Detail on ods.Organization_Detail_Id equals omd.Organization_Detail_Id
                                                             //  where ods.Organization_Detail_Id == omd.Organization_Detail_Id
                                                               select new Organization_Detail_SetUpViewModel()
                                                               {
                                                                   Organization_Detail_Id = ods.Organization_Detail_Id,
                                                                   Organization_Type_Id = ods.Organization_Type_Id,
                                                                   //Organizatin_Type_Name=ods.Organiation_Type_Setup.Organiation_Type_Name_Nepali,
                                                                   Status = true,
                                                                   Organization_Name_English = ods.Organization_Name_English,
                                                                   Organization_Name_Nepali = ods.Organization_Name_Nepali,
                                                                   Organization_District_Id = ods.Organization_District_Id,
                                                                   Organization_State_Id = ods.Organization_State_Id,
                                                                   Organization_Municipality_Id = ods.Organization_Municipality_Id,
                                                                   Organization_Ward_Id = ods.Organization_Ward_Id,
                                                                   Organization_Approved_Agency = ods.Organization_Approved_Agency,
                                                                   Registration_Date = ods.Registration_Date,
                                                                   Registration_Number = ods.Registration_Number,
                                                                   Contact_Person_Number = ods.Contact_Person_Number,
                                                                   Contact_Person_Name = ods.Contact_Person_Name,
                                                                   Contact_Person_Phone = ods.Contact_Person_Phone,
                                                                   Office_Email = ods.Office_Email,
                                                                   Office_Fax = ods.Office_Fax,
                                                                   Office_Pan_Number = ods.Office_Pan_Number,
                                                                   Office_Phone = ods.Office_Phone,
                                                                   WebAddress = ods.WebAddress,
                                                                   Gathan_Process = ods.Gathan_Process,
                                                                   Adhachyata = ods.Adhachyata,
                                                                   PresentTotal = ods.PresentTotal,
                                                                   UpDatedBy = ods.UpDatedBy,
                                                                   UpDatedDate = ods.UpDatedDate,
                                                                   Ghatan_Date = ods.Ghatan_Date,

                                                                   //added
                                                                   Orgination_Bank_Id = ods.Orgination_Bank_Id,
                                                                   Male=ods.male??0,
                                                                   Female=ods.Female??0,
                                                                   Present_beneficiaries=ods.Present_beneficiaries,
                                                                   Absent_beneficiaries=ods.Absent_beneficiaries,
                                                                   //mOrganization_Member_Detail_Id = omd.Organization_Member_Detail_Id,
                                                                   //mOrganization_Detail_Id = omd.Organization_Detail_Id,
                                                                   //mOrganization_Member_Name_English = omd.Organization_Member_Name_English,
                                                                   //mOrganization_Member_Name_Nepali = omd.Organization_Member_Name_Nepali,
                                                                   //mGrandFather_Name = omd.GrandFather_Name,
                                                                   //mCitizenship_No = omd.GrandFather_Name,
                                                                   //mFather_Husband_Name = omd.GrandFather_Name,
                                                                   //mGender = omd.Gender,
                                                                   //mStatus = omd.Status ?? false,
                                                                   //mDeletedBy = omd.DeletedBy,
                                                                   //mDeletedDate = omd.DeletedDate,
                                                                   //mUpdatedBy = omd.UpdatedBy,
                                                                   //mUpdatedDate = omd.UpdatedDate,
                                                                   //mCreatedBy = omd.CreatedBy,
                                                                   //mCreatedDate = omd.CreatedDate,
                                                               }).Where(x => x.Organization_Detail_Id == id).FirstOrDefault();

                    // data.SadashyaSamitiList = GetUpabhoktaSadashyaSamitiList(data.Organization_Detail_Id);
                    return data;
                }
                else
                {
                    Organization_Detail_SetUpViewModel data = (from ods in ent.Organization_Detail_SetUp
                                                              // join omd in ent.Organization_Upabhokta_Member_List on ods.Organization_Detail_Id equals omd.Organization_Detail_Id
                                                            //   where ods.Organization_Detail_Id == omd.Organization_Detail_Id
                                                               select new Organization_Detail_SetUpViewModel()
                                                               {
                                                                   Organization_Detail_Id = ods.Organization_Detail_Id,
                                                                   Organization_Type_Id = ods.Organization_Type_Id,
                                                                   //Organizatin_Type_Name=ods.Organiation_Type_Setup.Organiation_Type_Name_Nepali,
                                                                   Status = true,
                                                                   Organization_Name_English = ods.Organization_Name_English,
                                                                   Organization_Name_Nepali = ods.Organization_Name_Nepali,
                                                                   Organization_District_Id = ods.Organization_District_Id,
                                                                   Organization_State_Id = ods.Organization_State_Id,
                                                                   Organization_Municipality_Id = ods.Organization_Municipality_Id,
                                                                   Organization_Ward_Id = ods.Organization_Ward_Id,
                                                                   
                                                                   Organization_Approved_Agency = ods.Organization_Approved_Agency,
                                                                   Registration_Date = ods.Registration_Date,
                                                                   Registration_Number = ods.Registration_Number,
                                                                   Contact_Person_Number = ods.Contact_Person_Number,
                                                                   Contact_Person_Name = ods.Contact_Person_Name,
                                                                   Contact_Person_Phone = ods.Contact_Person_Phone,
                                                                   Office_Email = ods.Office_Email,
                                                                   Office_Fax = ods.Office_Fax,
                                                                   Office_Pan_Number = ods.Office_Pan_Number,
                                                                   Office_Phone = ods.Office_Phone,
                                                                   WebAddress = ods.WebAddress,
                                                                   Gathan_Process = ods.Gathan_Process,
                                                                   Adhachyata = ods.Adhachyata,
                                                                   PresentTotal = ods.PresentTotal,
                                                                   UpDatedBy = ods.UpDatedBy,
                                                                   UpDatedDate = ods.UpDatedDate,
                                                                   Ghatan_Date = ods.Ghatan_Date,

                                                                   Absent_beneficiaries =ods.Absent_beneficiaries,
                                                                   Present_beneficiaries=ods.Present_beneficiaries,


                                                                   //added
                                                                   Orgination_Bank_Id = ods.Orgination_Bank_Id,
                                                                   Male=ods.male??0,
                                                                   Female=ods.Female??0,

                                                                   //ended

                                                                   //Organization_Upabhokta_Member_List_Id = omd.Organization_Upabhokta_Member_List_Id,
                                                                   //mOrganization_Detail_Id = omd.Organization_Detail_Id,
                                                                   //Padadhikari_Name = omd.Padadhikari_Name,
                                                                   //Position = omd.Position,
                                                                  
                                                                   //Father_Husband_Name = omd.Father_Husband_Name,
                                                                   //Grand_Father_Name = omd.Grand_Father_Name,
                                                                   //mGender = omd.Gender,
                                                                   //mStatus = omd.Status ?? false,
                                                                   //mDeletedBy = omd.DeletedBy,
                                                                   //mDeletedDate = omd.DeletedDate,
                                                                   //mUpdatedBy = omd.UpdatedBy,
                                                                   //mUpdatedDate = omd.UpdatedDate,
                                                                   //mCreatedBy = omd.CreatedBy,
                                                                   //mCreatedDate = omd.CreatedDate,
                                                               }).Where(x => x.Organization_Detail_Id == id).FirstOrDefault();
                    
                    // data.SadashyaSamitiList = GetUpabhoktaSadashyaSamitiList(data.Organization_Detail_Id);
                    return data;

                }
                
               
            }
        }

        public bool UpdateOrganigationDetail(Organization_Detail_SetUpViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                try
                {
                    var data = ent.Organization_Detail_SetUp.Where(x => x.Organization_Detail_Id == model.Organization_Detail_Id).SingleOrDefault();
                    data.Organization_Detail_Id = model.Organization_Detail_Id;
                    data.Organization_Type_Id = model.Organization_Type_Id;
                    data.Status = true;
                    data.Organization_Name_English = model.Organization_Name_English;
                    data.Organization_Name_Nepali = model.Organization_Name_Nepali;
                    data.Organization_District_Id = model.Organization_District_Id;
                    data.Organization_State_Id = model.Organization_State_Id;
                    data.Organization_Municipality_Id = model.Organization_Municipality_Id ?? 0;
                    data.Organization_Ward_Id = model.Organization_Ward_Id;
                    data.Organization_Approved_Agency = model.Organization_Approved_Agency;
                    data.Registration_Date = model.Registration_Date;
                    data.Registration_Number = model.Registration_Number;
                    data.Contact_Person_Number = model.Contact_Person_Number;
                    data.Contact_Person_Name = model.Contact_Person_Name;
                    data.Contact_Person_Phone = model.Contact_Person_Phone;
                    data.Office_Email = model.Office_Email;
                    data.Office_Fax = model.Office_Fax;
                    data.Office_Pan_Number = model.Office_Pan_Number;
                    data.Office_Phone = model.Office_Phone;
                    data.WebAddress = model.WebAddress;
                    data.Gathan_Process = model.Gathan_Process;
                    data.Adhachyata = model.Adhachyata;
                    data.PresentTotal = model.PresentTotal;
                    data.UpDatedBy = model.UpDatedBy;
                    data.UpDatedDate = model.UpDatedDate;
                    data.Ghatan_Date = model.Ghatan_Date;

                    //added
                    data.Orgination_Bank_Id = model.Orgination_Bank_Id;
                    data.male = model.Male;
                    data.Female = model.Female;
                    data.Present_beneficiaries = model.Present_beneficiaries;
                    data.Absent_beneficiaries = model.Absent_beneficiaries;

                    ent.Entry(data).State = System.Data.Entity.EntityState.Modified;

                   // int i = ent.SaveChanges();
                    var memberlist = ent.Organization_Upabhokta_Member_List.Where(x => x.Organization_Detail_Id == model.Organization_Detail_Id).ToList();
                    foreach (var item in memberlist)
                    {
                        var array = model.SadashyaSamitiList.Select(x => x.Citizenship_No).ToArray();
                        var duplicates = array
                        .GroupBy(p => p)
                        .Where(g => g.Count() > 1)
                         .Select(g => g.Key);

                        var s = duplicates.Count();
                        if (duplicates.Count() > 0)
                        {
                            return false;
                        }
                        ent.Organization_Upabhokta_Member_List.Remove(item);
                        ent.SaveChanges();
                    }

                    if (model.SadashyaSamitiList != null)
                    {
                        foreach (var item in model.SadashyaSamitiList)
                        {
                            var array = model.SadashyaSamitiList.Select(x => x.Citizenship_No).ToArray();
                            var duplicates = array
                            .GroupBy(p => p)
                            .Where(g => g.Count() > 1)
                             .Select(g => g.Key);

                            var s = duplicates.Count();
                            if (duplicates.Count() > 0)
                            {
                                return false;
                            }
                            if (item.Citizenship_No != null)
                            {
                                var check = ent.Organization_Upabhokta_Member_List.Where(x => x.Citizenship_No == item.Citizenship_No).ToList();
                                if (check.Count == 0)
                                {
                                    var upabhoktaMemberEntity = new Organization_Upabhokta_Member_List()
                                    {
                                        Organization_Detail_Id = model.Organization_Detail_Id,
                                        Padadhikari_Name = item.Padadhikari_Name,
                                        Gender = item.Gender,
                                        Position = item.Position,
                                        Father_Husband_Name = item.Father_Husband_Name,
                                        Grand_Father_Name = item.Grand_Father_Name,
                                        Mobile_No = item.Mobile_No,
                                        Status = true,
                                        Remarks = item.Remarks,
                                        CreatedBy = model.CreatedBy,
                                        CreatedDate = DateTime.Now,
                                        Citizenship_No = item.Citizenship_No,
                                        Address = item.Address,
                                        JariMiti = item.JariMiti,
                                        JariJilla = item.JariJilla,
                                        khataStatus = item.khataStatus,
                                    };
                                    ent.Organization_Upabhokta_Member_List.Add(upabhoktaMemberEntity);
                                }
                                else
                                {
                                    return false;
                                }
                            }

                        }
                        ent.SaveChanges();
                    }

                    }
                catch (Exception e)
                {
                    return false;
                    throw;
                }
                return true;


                #region member table
                //var datamember = ent.Organization_Member_Detail.Where(x => x.Organization_Detail_Id == model.Organization_Detail_Id).SingleOrDefault();
                //datamember.Organization_Member_Name_English = model.mOrganization_Member_Name_English;
                //datamember.Organization_Member_Name_Nepali = model.mOrganization_Member_Name_Nepali;
                //datamember.GrandFather_Name = model.mGrandFather_Name;
                //datamember.Status = model.mStatus;
                //datamember.UpdatedBy = model.mUpdatedBy;
                //datamember.UpdatedDate = model.mUpdatedDate;
                //datamember.Father_Husband_Name = model.mFather_Husband_Name;
                //datamember.Gender = model.mGender;
                //datamember.Citizenship_No = model.mCitizenship_No;
                //int j = ent.SaveChanges();
                #endregion

            }
        }

        public bool DeleteOrganigationDetail(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                Organization_Detail_SetUpViewModel model = new Organization_Detail_SetUpViewModel();
                var data = ent.Organization_Detail_SetUp.Where(x => x.Organization_Detail_Id == id).SingleOrDefault();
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

        public List<Organization_Detail_SetUpViewModel> GetOrganizationTypes()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<Organization_Detail_SetUpViewModel> OrganigationTypes = ent.Organiation_Type_Setup.Select(x => new Organization_Detail_SetUpViewModel()
                {
                    Organization_Type_Id=x.Organiation_Type_Id,
                    Organiation_Type_Name_Nepali=x.Organiation_Type_Name_Nepali,
                    Organization_Type_Code=x.Organization_Type_Code,
                    DeletedDate = x.DeletedDate,
                    Status=x.Status??false,
                }).Where(x => x.Status == true && x.DeletedDate == null).ToList();
                return OrganigationTypes;
            }
        }

        public List<Organization_Detail_SetUpViewModel> GetUpabhoktaSadashyaSamitiList(int orgDetailId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<Organization_Detail_SetUpViewModel> List = ent.Organization_Upabhokta_Member_List.Where(x => x.Organization_Detail_Id == orgDetailId)
                    .Select(x => new Organization_Detail_SetUpViewModel()
                    {
                        Organization_Upabhokta_Member_List_Id = x.Organization_Upabhokta_Member_List_Id,
                        Organization_Detail_Id = x.Organization_Detail_Id ?? 0,
                        Padadhikari_Name = x.Padadhikari_Name,
                        Gender = x.Gender,
                        Position = x.Position,
                        Father_Husband_Name = x.Father_Husband_Name,
                        Grand_Father_Name = x.Grand_Father_Name,
                        Mobile_No = x.Mobile_No,
                        Organization_Municipality_Id = 1,
                        Organization_Type_Id = 1,
                        Citizenship_No = x.Citizenship_No,
                        Address = x.Address,
                        JariMiti = x.JariMiti,
                        JariJilla = x.JariJilla,
                        khataStatus = x.khataStatus,
                        //added
                        Status = x.Status ?? true,
                        Remarks = x.Remarks,


                    }).ToList();
                return List;
            }
        }


    }
}