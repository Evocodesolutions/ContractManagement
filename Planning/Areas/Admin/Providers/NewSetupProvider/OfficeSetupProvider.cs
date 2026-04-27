using Planning.Areas.Admin.Models.NewSetupViewModel;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace Planning.Areas.Admin.Providers.NewSetupProvider
{
    public class OfficeSetupProvider
    {
        public List<OfficeSetupViewModel> GetOfficeList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<OfficeSetupViewModel> Obj_company = ent.OfficeSetups.Where(x=>x.Status==true).Select(x => new OfficeSetupViewModel()
                {
                    OfficeId = x.OfficeId,
                    Address = x.Address,
                    DistrictId = x.DistrictId,
                    OfficeCode= x.OfficeCode,
                    OfficeName = x.OfficeName,
                    Palika = x.Palika,
                    StateId = x.StateId,
                    Status = x.Status,
                    OfficeAddressList = ent.OfficeAddresses.Where(z=>z.OfficeId==x.OfficeId).Select(z=> new OfficeAddressViewModel()
                    {
                        Id= z.Id,
                        Address = z.Address,
                        DistrictId= z.DistrictId,
                        OfficeId = z.OfficeId,
                        PalikaId= z.PalikaId,
                        StateId= z.StateId,
                    }).ToList(),

                }).ToList();
                return Obj_company;
            }
        }
        public OfficeSetupViewModel GetOfficeById(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                OfficeSetupViewModel Obj_company = ent.OfficeSetups.Where(x =>x.OfficeId==id).Select(x => new OfficeSetupViewModel()
                {
                    OfficeId = x.OfficeId,
                    Address = x.Address,
                    DistrictId = x.DistrictId,
                    OfficeCode = x.OfficeCode,
                    OfficeName = x.OfficeName,
                    Palika = x.Palika,
                    StateId = x.StateId,
                    Status = x.Status,
                    OfficeAddressList = ent.OfficeAddresses.Where(z => z.OfficeId == id).Select(z => new OfficeAddressViewModel()
                    {
                        Id = z.Id,
                        Address = z.Address,
                        DistrictId = z.DistrictId,
                        OfficeId = z.OfficeId,
                        PalikaId = z.PalikaId,
                        StateId = z.StateId,
                    }).ToList(),
                }).FirstOrDefault();
                return Obj_company;
            }
        }
        public bool InsertUpdate(OfficeSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var i = 0;
                if (model.OfficeId > 0)
                {
                    var data = ent.OfficeSetups.Where(x => x.OfficeId == model.OfficeId).FirstOrDefault();
                    if (data != null)
                    {
                   data. OfficeId = model.OfficeId;
                   data. Address = model.Address;
                   data. DistrictId = model.DistrictId;
                   data. OfficeCode = model.OfficeCode;
                   data. OfficeName = model.OfficeName;
                   data. Palika = model.Palika;
                   data. StateId = model.StateId;
                   data.Status = true;
                   ent.Entry(data).State = EntityState.Modified;
                   i = ent.SaveChanges();
                    }
                    else
                    {
                        i = 0;
                    }
                    if (model.OfficeAddressList.Count > 0)
                    {                    
                        foreach (var item in model.OfficeAddressList)
                        {
                            var data1 = ent.OfficeAddresses.Where(x => x.Id == item.Id).FirstOrDefault();
                            if (data1 != null)
                            {
                                data1.OfficeId = model.OfficeId;
                                data1.Address = item.Address;
                                data1.StateId = item.StateId;
                                data1.DistrictId = item.DistrictId;
                                data1.PalikaId = item.PalikaId;

                                ent.Entry(data).State = EntityState.Modified;
                                i = ent.SaveChanges();
                            }
                            
                        }
                    }
                }
                else
                {
                    var data = new OfficeSetup()
                    {
                        OfficeName = model.OfficeName,
                        Address = model.Address,
                        DistrictId = model.DistrictId,
                        OfficeCode = model.OfficeCode,
                        StateId = model.StateId,
                        Palika = model.Palika,
                        Status = true,
                    };
                    ent.OfficeSetups.Add(data);
                    i = ent.SaveChanges();

                    if (model.OfficeAddressList.Count > 0)
                    {
                        foreach (var item in model.OfficeAddressList)
                        {
                            var data1 = new OfficeAddress()
                            {
                                Address = item.Address,
                                OfficeId = data.OfficeId,
                                DistrictId = item.DistrictId,
                                PalikaId = item.PalikaId,
                                StateId = item.StateId,
                            };
                            ent.OfficeAddresses.Add(data1);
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
        public bool Delete(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {

                var data = ent.OfficeSetups.Where(x => x.OfficeId == id).SingleOrDefault();
                var i = 0;
                if (data != null)
                {
                    data.Status = false;
                    ent.Entry(data).State = EntityState.Modified;
                    i = ent.SaveChanges();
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

        public OfficeAddressViewModel GetDetailOfficeAddress(int id)
        {
           using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.OfficeAddresses.Where(x => x.Id == id).Select(x => new OfficeAddressViewModel()
                {
                    Id = x.Id,
                    Address = x.Address,
                    DistrictId = x.DistrictId,
                    OfficeId = x.OfficeId,
                    PalikaId = x.PalikaId,
                    StateId = x.StateId,
                }).FirstOrDefault();
                return data;
            }
        }
    }
}