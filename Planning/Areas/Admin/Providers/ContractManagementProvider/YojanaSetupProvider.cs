using Planning.Areas.Admin.Models.ContractManagementViewModel;
using Planning.Areas.Admin.Models.NewSetupViewModel;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Xml.Linq;

namespace Planning.Areas.Admin.Providers.NewSetupProvider
{
    public class YojanaSetupProvider
    {
        public List<YojanaSetupViewModel> GetYojanaList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                List<YojanaSetupViewModel> Obj_Yojana = ent.YojanaSetups/*.Where(x => x.IsActive == true)*/.Select(x => new YojanaSetupViewModel()
                {
                    Yojana_Id = x.Yojana_Id,
                    YojanaNameNepali = x.YojanaNameNepali,
                    YojanaNameEnglish = x.YojanaNameEnglish,
                    EstimatedAmt = x.EstimatedAmt,
                    YojanaCode = x.YojanaCode,
                    IsActive = x.IsActive,
                    Latitude = x.Latitude,
                    Longitude = x.Longitude,
                    Address = x.Address,
                }).ToList();
                return Obj_Yojana;
            }
        }
        public YojanaSetupViewModel GetYojanaById(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                YojanaSetupViewModel data = ent.YojanaSetups.Where(x => x.Yojana_Id == id).Select(x => new YojanaSetupViewModel()
                {
                    Yojana_Id = x.Yojana_Id,
                    YojanaNameNepali = x.YojanaNameNepali,
                    YojanaNameEnglish = x.YojanaNameEnglish,
                    EstimatedAmt= x.EstimatedAmt,
                    YojanaCode = x.YojanaCode,
                    IsActive = x.IsActive,
                    Latitude = x.Latitude,
                    Longitude = x.Longitude,
                    Address = x.Address,
                    ShrotList = ent.YojanaShrots.Where(z => z.YojanaId == x.Yojana_Id)
                    .Select(z => new YojanaShrotViewModel()
                    {
                        Id = z.Id,
                        YojanaId = z.YojanaId,
                        Name = z.Name,
                        Amount = z.Amount,
                    }).ToList()
                }).FirstOrDefault();
                return data;
            }
        }
        public bool InsertUpdate(YojanaSetupViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var i = 0;
                if (model.Yojana_Id > 0)
                {
                    var data = ent.YojanaSetups.Where(x => x.Yojana_Id == model.Yojana_Id).FirstOrDefault();
                    if (data != null)
                    {
                        data.YojanaNameNepali = model.YojanaNameNepali;
                        data.YojanaNameEnglish = model.YojanaNameEnglish;
                        data.EstimatedAmt = model.EstimatedAmt;
                        data.YojanaCode = model.YojanaCode;
                        data.Latitude = model.Latitude;
                        data.Longitude = model.Longitude;
                        data.Address = model.Address;
                        data.IsActive = true;

                        ent.Entry(data).State = EntityState.Modified;

                        if (model.ShrotList.Count > 0)
                        {
                            foreach (var item in model.ShrotList)
                            {
                                var shrot = ent.YojanaShrots.Where(x => x.Id == item.Id && x.YojanaId == data.Yojana_Id).FirstOrDefault();
                                if (shrot != null)
                                {
                                    shrot.Name = item.Name;
                                    shrot.Amount = item.Amount;

                                    ent.Entry(shrot).State = EntityState.Modified;
                                }
                                else
                                {
                                    shrot = new YojanaShrot()
                                    {
                                        YojanaId = data.Yojana_Id,
                                        Name = item.Name,
                                        Amount = item.Amount,
                                    };
                                    ent.YojanaShrots.Add(shrot);
                                }
                            }
                        }
                        i = ent.SaveChanges();
                    }
                    else
                    {
                        i = 0;
                    }
                }
                else
                {
                    var data = new YojanaSetup()
                    {
                        YojanaNameNepali = model.YojanaNameNepali,
                        YojanaNameEnglish = model.YojanaNameEnglish,
                        EstimatedAmt = model.EstimatedAmt,
                        YojanaCode = model.YojanaCode,
                        Latitude = model.Latitude,
                        Longitude = model.Longitude,
                        Address = model.Address,
                        IsActive = true,
                    };
                    ent.YojanaSetups.Add(data);

                    if (model.ShrotList.Count > 0)
                    {
                        foreach (var item in model.ShrotList)
                        {
                            var shrot = new YojanaShrot()
                            {
                                YojanaId = data.Yojana_Id,
                                Name = item.Name,
                                Amount = item.Amount,
                            };
                            ent.YojanaShrots.Add(shrot);
                        }
                    }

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
        public bool Delete(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.YojanaSetups.Where(x => x.Yojana_Id == id).SingleOrDefault();
                var i = 0;
                if (data != null)
                {
                    data.IsActive = false;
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

        public List<YojanaSetupViewModel> GetYojanListForGisMap()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.YojanaSetups.Where(x=> x.Latitude != null && x.Longitude != null)
                    .Select(x=> new YojanaSetupViewModel()
                    {
                        Yojana_Id = x.Yojana_Id,
                        YojanaNameNepali = x.YojanaNameNepali,
                        YojanaNameEnglish = x.YojanaNameEnglish,
                        EstimatedAmt = x.EstimatedAmt,
                        YojanaCode = x.YojanaCode,
                        IsActive = x.IsActive,
                        Latitude = x.Latitude,
                        Longitude = x.Longitude,
                        Address = x.Address,
                    }).ToList();
                return data;
            }
        }
    }
}
