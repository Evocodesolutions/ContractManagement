using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using System.Xml.Linq;
using Microsoft.Owin.BuilderProperties;
using Planning.Areas.Admin.Models.NewSetupViewModel;
using Planning.Areas.Admin.Models.ContractManagementViewModel;
using Planning.Planning.Entities;

namespace Planning.Areas.Admin.Providers.ContractManagementProvider
{
    public class ConsultantProvider
    {
        public List<ConsultantViewModel> GetConsultantList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<ConsultantViewModel> Obj_Consultant = ent.Consultants.Select(x => new ConsultantViewModel()
                {
                    Id = x.Id,
                    Name = x.NameNep,
                    NameEng = x.NameEng,
                    ContactNumber = x.ContactNumber,
                    Email = x.Email,
                    MainPerson = x.MainPerson,
                    MainPersonPhoneNumber = x.MainPersonPhoneNumber,
                    MainPersonEmail = x.MainPersonEmail,
                    Address = x.Address,
                    Office_Pan_Number = x.Office_Pan_Number,
                    Registration_Number = x.Registration_Number,
                    Registration_Date = x.Registration_Date,
                    Office_Phone = x.Office_Phone,
                    VatEndDate = x.VatEndDate,
                    EjajatNumber = x.EjajatNumber,
                    EjajatType = x.EjajatType,
                    StateId = x.StateId,
                    DistrictId = x.DistrictId,
                    PalikaId = x.PalikaId,
                    JointVentureList=ent.JointVentures.Where(y=>y.ConsultantId==x.Id).
                    Select(y => new JointVentureViewModel()
                    {
                        Id = y.Id,
                        ConsultantId=y.ConsultantId,
                        Name = y.NameNep,
                        NameEng = y.NameEng,
                        ContactNumber = y.ContactNumber,
                        Email = y.Email,
                        MainPerson = y.MainPerson,
                        MainPersonPhoneNumber = y.MainPersonPhoneNumber,
                        MainPersonEmail = y.MainPersonEmail,
                        Address = y.Address,
                        Office_Pan_Number = y.Office_Pan_Number,
                        Registration_Number = y.Registration_Number,
                        Registration_Date = y.Registration_Date,
                        Office_Phone = y.Office_Phone,
                        VatEndDate = y.VatEndDate,
                        EjajatNumber = y.EjajatNumber,
                        EjajatType = y.EjajatType,
                        StateId = y.StateId,
                        DistrictId = y.DistrictId,
                        PalikaId = y.PalikaId
                    }).ToList(),
                    }).ToList();
                return Obj_Consultant?? new List<ConsultantViewModel>();
            }
        }
        public ConsultantViewModel GetConsultantById(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                ConsultantViewModel data = ent.Consultants.Where(x => x.Id == id).Select(x => new ConsultantViewModel()
                {
                    Id = x.Id,
                    Name = x.NameNep,
                    NameEng = x.NameEng,
                    ContactNumber = x.ContactNumber,
                    Email = x.Email,
                    MainPerson = x.MainPerson,
                    MainPersonPhoneNumber = x.MainPersonPhoneNumber,
                    MainPersonEmail = x.MainPersonEmail,
                    Address = x.Address,
                    Office_Pan_Number = x.Office_Pan_Number,
                    Registration_Number = x.Registration_Number,
                    Registration_Date = x.Registration_Date,
                    Office_Phone = x.Office_Phone,
                    VatEndDate = x.VatEndDate,
                    EjajatNumber = x.EjajatNumber,
                    EjajatType = x.EjajatType,
                    StateId = x.StateId,
                    DistrictId = x.DistrictId,
                    PalikaId = x.PalikaId,
                    JointVentureList = ent.JointVentures.Where(y => y.ConsultantId == x.Id).
                    Select(y => new JointVentureViewModel()
                    {
                        Id = y.Id,
                        ConsultantId = y.ConsultantId,
                        Name = y.NameNep,
                        NameEng = y.NameEng,
                        ContactNumber = y.ContactNumber,
                        Email = y.Email,
                        MainPerson = y.MainPerson,
                        MainPersonPhoneNumber = y.MainPersonPhoneNumber,
                        MainPersonEmail = y.MainPersonEmail,
                        Address = y.Address,
                        Office_Pan_Number = y.Office_Pan_Number,
                        Registration_Number = y.Registration_Number,
                        Registration_Date = y.Registration_Date,
                        Office_Phone = y.Office_Phone,
                        VatEndDate = y.VatEndDate,
                        EjajatNumber = y.EjajatNumber,
                        EjajatType = y.EjajatType,
                        StateId = y.StateId,
                        DistrictId = y.DistrictId,
                        PalikaId = y.PalikaId
                    }).ToList(),
                }).FirstOrDefault();
                return data;
            }
        }
       
        public bool InsertUpdate(ConsultantViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var i = 0;
                if (model.Id > 0)
                {
                    var data = ent.Consultants.Where(x => x.Id == model.Id).FirstOrDefault();
                    if (data != null)
                    {
                        data.Id = model.Id;
                        data.NameNep = model.Name;
                        data.NameEng = model.NameEng;
                        data.ContactNumber = model.ContactNumber;
                        data.Email = model.Email;
                        data.MainPerson = model.MainPerson;
                        data.MainPersonPhoneNumber = model.MainPersonPhoneNumber;
                        data.MainPersonEmail = model.MainPersonEmail;
                        data.Address = model.Address;
                        data.Office_Pan_Number = model.Office_Pan_Number;
                        data.Registration_Number = model.Registration_Number;
                        data.Registration_Date = model.Registration_Date;
                        data.Office_Phone = model.Office_Phone;
                        data.VatEndDate = model.VatEndDate;
                        data.EjajatNumber = model.EjajatNumber;
                        data.EjajatType = model.EjajatType;
                        data.StateId = model.StateId;
                        data.DistrictId = model.DistrictId;
                        data.PalikaId = model.PalikaId;
                        ent.Entry(data).State = EntityState.Modified;
                        i = ent.SaveChanges();

                        if (model.JointVentureList.Count > 0)
                        {
                            var jointData=ent.JointVentures.Where(x=>x.ConsultantId==model.Id).ToList();
                            if (jointData.Count > 0)
                            {
                                foreach(var joint in jointData)
                                {
                                    ent.JointVentures.Remove(joint);
                                    ent.SaveChanges();
                                }
                            }
                            foreach (var item in model.JointVentureList)
                            {
                                var joint = new JointVenture()
                                {
                                    ConsultantId = model.Id,
                                    NameNep = item.Name,
                                    NameEng = item.NameEng,
                                    ContactNumber = item.ContactNumber,
                                    Email = item.Email,
                                    MainPerson = item.MainPerson,
                                    MainPersonPhoneNumber = item.MainPersonPhoneNumber,
                                    MainPersonEmail = item.MainPersonEmail,
                                    Address = item.Address,
                                    Office_Pan_Number = item.Office_Pan_Number,
                                    Registration_Number = item.Registration_Number,
                                    Registration_Date = item.Registration_Date,
                                    Office_Phone = item.Office_Phone,
                                    VatEndDate = item.VatEndDate,
                                    EjajatNumber = item.EjajatNumber,
                                    EjajatType = item.EjajatType,
                                    StateId = item.StateId,
                                    DistrictId = item.DistrictId,
                                    PalikaId = item.PalikaId,
                                };
                                ent.JointVentures.Add(joint);
                                i = ent.SaveChanges();


                            }
                        }
                    
                }
                    else
                    {
                        i = 0;
                    }
                }
                else
                {
                    var data = new Consultant()
                    {
                        NameNep = model.Name,
                        NameEng = model.NameEng,
                        ContactNumber = model.ContactNumber,
                        Email = model.Email,
                        MainPerson = model.MainPerson,
                        MainPersonPhoneNumber = model.MainPersonPhoneNumber,
                        MainPersonEmail = model.MainPersonEmail,
                        Address = model.Address,
                        Office_Pan_Number = model.Office_Pan_Number,
                        Registration_Number = model.Registration_Number,
                        Registration_Date = model.Registration_Date,
                        Office_Phone = model.Office_Phone,
                        VatEndDate = model.VatEndDate,
                        EjajatNumber = model.EjajatNumber,
                        EjajatType = model.EjajatType,
                        StateId = model.StateId,
                        DistrictId = model.DistrictId,
                        PalikaId = model.PalikaId,
                    };
                    ent.Consultants.Add(data);
                    i = ent.SaveChanges();

                    if (model.ConsultantList.Count > 0) 
                    {
                        foreach (var item in model.ConsultantList)
                        {
                            var joint = new JointVenture()
                            {
                                ConsultantId = data.Id,
                                NameNep = item.Name,
                                NameEng = item.NameEng,
                                ContactNumber = item.ContactNumber,
                                Email = item.Email,
                                MainPerson = item.MainPerson,
                                MainPersonPhoneNumber = item.MainPersonPhoneNumber,
                                MainPersonEmail = item.MainPersonEmail,
                                Address = item.Address,
                                Office_Pan_Number = item.Office_Pan_Number,
                                Registration_Number = item.Registration_Number,
                                Registration_Date = item.Registration_Date,
                                Office_Phone = item.Office_Phone,
                                VatEndDate = item.VatEndDate,
                                EjajatNumber = item.EjajatNumber,
                                EjajatType = item.EjajatType,
                                StateId = item.StateId,
                                DistrictId = item.DistrictId,
                                PalikaId = item.PalikaId,
                            };
                            ent.JointVentures.Add(joint);
                            i = ent.SaveChanges();


                        }
                    }
                }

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