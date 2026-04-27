using Microsoft.AspNet.Identity;
using Planning.Areas.Admin.Models;
using Planning.Planning.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Common.CommandTrees;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Web;

namespace Planning.Areas.Admin.Providers
{
    public class PIU_PUDBCProvider
    {
        public List<PIU_PUDBCViewModel> PIUList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.PIU_PUDBC.Select(x => new PIU_PUDBCViewModel()
                {
                    Id = x.Id,
                    BudgetAmount = x.BudgetAmount,
                    FiscalYearRecordId = x.FiscalYearId,
                    YojanaName = x.YojanaName,
                    FilePath = x.FilePath,
                    Status = x.Status,
                    OfficeId = x.OfficeId,
                    BudgetUpasirshakId= x.BudgetUpasirshakId,
                    KaryaKaramMag_Naya = x.KaryaKaramMag_Naya??true,
                    KaryaKaramMag_Kramagat = x.KaryaKaramMag_Kramagat??true,
                    ChaluOrPunjigat = x.ChaluOrPunjigat,
                    BudgetUpaSirshakName= ent.BudgetUpasirshaks.Where(y=>y.BudgetUpaSirshakId==x.BudgetUpasirshakId).Select(y=>y.UpaSirshakName).FirstOrDefault(),
                    OfficeName = ent.OfficeSetups.Where(y=>y.OfficeId==x.OfficeId).Select(y=>y.OfficeName).FirstOrDefault(),
                    IsNotified= x.IsNotified,
                    karmgat = ent.PIU_PUDBC_Kramgat.Where(y => y.PIU_PUDC_Id == x.Id)
                    .Select(y => new PIU_PUDBC_KramgatViewModel()
                    {
                        Id = y.Id,
                        PIU_PUDC_Id = y.PIU_PUDC_Id,
                        SamjhautaRakam = y.SamjhautaRakam,
                        SamjhautaMiti = y.SamjhautaMiti,
                        SampannaMiti = y.SampannaMiti,
                        BahuBarsiya = y.BahuBarsiya??true,
                        BahuBarisya_Samjhauta_Rakam = y.BahuBarisya_Samjhauta_Rakam,
                        Bahubarsiya_Samjhauta_Miti = y.Bahubarsiya_Samjhauta_Miti,
                        BahuBarsiya_FilePath = y.BahuBarsiya_FilePath,
                        Shrot_Sunischit = y.Shrot_Sunischit??true,
                        Shrot_Sunischit_FilePath = y.Shrot_Sunischit_FilePath,
                        Shrot_Sunischit_Rakam = y.Shrot_Sunischit_Rakam,
                        Status = y.Status,
                        IsNotified= y.IsNotified,
                    }).FirstOrDefault(),

                    karyaKaram = ent.PIU_PUDBC_New_Karyakarm.Where(z => z.PIU_PUDBC_Id == x.Id)
                    .Select(z => new PIU_PUDBC_New_KaryakaramViewModel()
                    {
                        Id = z.Id,
                        FiscalYearId = z.FiscalYearId,
                        PIU_PUDBC_Id = z.PIU_PUDBC_Id,
                        BudgetUpaSirshakNo = z.BudgetUpaSirshakNo,
                        StateId = z.StateId,
                        DistrictId = z.DistrictId,
                        PalikaId = z.PalikaId,
                        WardNo = z.WardNo,
                        Nirwachan_Chhetra = z.Nirwachan_Chhetra,
                        YojanaName = z.YojanaName,
                        Karyakaram = z.Karyakaram,
                        Rakam = z.Rakam,
                        KarchaSirshak = z.KarchaSirshak,
                        Budget = z.Budget,
                        DRP_FilePath = z.DRP_FilePath,
                        DPR_FilePath = z.DPR_FilePath,
                        SourceId = z.SourceId,
                        Status = z.Status,
                        IsNotified= z.IsNotified,   
                    }).FirstOrDefault(),
                }).ToList();
                return data;
            }

        }
        public PIU_PUDBCViewModel GetPIUById(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {

                var data = ent.PIU_PUDBC.Where(x => x.Id == id).Select(x => new PIU_PUDBCViewModel()
                {
                    Id = x.Id,
                    BudgetAmount = x.BudgetAmount,
                    FiscalYearRecordId = x.FiscalYearId,
                    YojanaName = x.YojanaName,
                    ChaluOrPunjigat= x.ChaluOrPunjigat,
                    FilePath = x.FilePath,
                    Status = x.Status,
                    KaryaKaramMag_Naya = x.KaryaKaramMag_Naya??false,
                    KaryaKaramMag_Kramagat = x.KaryaKaramMag_Kramagat??false,
                    NayaOrKramgat1 = x.NayaOrKramgat,
                    OfficeId = x.OfficeId,
                    BudgetUpasirshakId = x.BudgetUpasirshakId,
                    IsNotified= x.IsNotified, 
                    OfficeName = ent.OfficeSetups.Where(y=>y.OfficeId==x.OfficeId).Select(y=>y.OfficeName).FirstOrDefault(),
                    karmgatlist = ent.PIU_PUDBC_Kramgat.Where(y => y.PIU_PUDC_Id == x.Id)
                        .Select(y => new PIU_PUDBC_KramgatViewModel()
                        {
                            Id = y.Id,
                            PIU_PUDC_Id = y.PIU_PUDC_Id,
                            SamjhautaRakam = y.SamjhautaRakam,
                            KaryaKaram = y.KaryaKaram,
                            Budget= y.Budget,
                           // Budget = Convert.ToString((y.Budget), new CultureInfo("hi-IN")),
                            StateId = y.StateId,
                            DistrictId= y.DistrictId,
                            PalikaId= y.PalikaId,
                            KarchaAmount = y.KharchaAmount,
                            KarchaSirshark = y.KarchaSirshark,
                            SamjhautaMiti = y.SamjhautaMiti,
                            SampannaMiti = y.SampannaMiti,
                            BahuBarsiya = y.BahuBarsiya??true,
                            BahuBarisya_Samjhauta_Rakam = y.BahuBarisya_Samjhauta_Rakam,
                            Bahubarsiya_Samjhauta_Miti = y.Bahubarsiya_Samjhauta_Miti,
                            BahuBarsiya_FilePath = y.BahuBarsiya_FilePath,
                            Shrot_Sunischit = y.Shrot_Sunischit??true,
                            Shrot_Sunischit_FilePath = y.Shrot_Sunischit_FilePath,
                            Shrot_Sunischit_Rakam = y.Shrot_Sunischit_Rakam,
                            Status = y.Status,
                            IsApprove = y.IsApprove,
                            PrathamTrimasik = y.PrathamTrimasik,
                            PrathamTrimasikAmt = y.PrathamTrimasikAmt,
                            DosroTrimasik = y.DosroTrimasik,
                            DosroTrimasikAmt = y.DosroTrimasikAmt,
                            TesroTrimasik = y.TesroTrimasik,
                            TesroTrimasikAmt = y.TesroTrimasikAmt,
                            ChauthoTrimasik = y.ChauthoTrimasik,
                            ChauthoTrimasikAmt = y.ChauthoTrimasikAmt,
                            ParimanDetail = y.ParimanDetail,
                            ParimanId= y.ParimanId,
                            LMBISCode= y.LMBISCode,
                            SamjhautaDehkiAsarMasantaKharcha = y.SamjhautaDehkiAsarMasantaKharcha,
                            FYBudget = y.FYBudget,
                            RunningFYEstKharcha = y.RunningFYEstKharcha,
                            RunningFYComplition = y.RunningFYComplition,
                            SirgitDayityo= y.SirgitDayityo,
                            NextFYEstBudget= y.NextFYEstBudget,
                            BhaubarsiyaShrotSunischitKramgat = y.BhaubarsiyaShrotSunischitKramgat,
                            Kaifiyat = y.Kaifiyat,
                            IsNotified = y.IsNotified,
                            DPRFileList = ent.DPRFiles.Where(z => z.PIU_PUDBC_KramgatId == y.Id).Select(v => new DPRFileViewModel()
                            {
                                DPRFileId = v.DPRFileId,
                                PiuPudbcId = v.PiuPudbcId,
                                DPRFilePath = v.DPRFilePath,
                                NayaOrKramgat = v.NayaOrKramgat,
                                PIU_PUDBC_KramgatId = v.PIU_PUDBC_KramgatId,
                                PIU_PUDBC_NayaKaryakarmId = v.PIU_PUDBC_NayaKaryakarmId,
                            }).ToList()
                        }).ToList(),

                    karyaKaramlist = ent.PIU_PUDBC_New_Karyakarm.Where(z => z.PIU_PUDBC_Id == x.Id)
                        .Select(z => new PIU_PUDBC_New_KaryakaramViewModel()
                        {
                            Id = z.Id,
                            FiscalYearId = z.FiscalYearId,
                            PIU_PUDBC_Id = z.PIU_PUDBC_Id,
                            BudgetUpaSirshakNo = z.BudgetUpaSirshakNo,
                            StateId = z.StateId,
                            DistrictId = z.DistrictId,
                            PalikaId = z.PalikaId,
                            WardNo = z.WardNo,
                            Nirwachan_Chhetra = z.Nirwachan_Chhetra,
                            YojanaName = z.YojanaName,
                            Karyakaram = z.Karyakaram,
                            Rakam = z.Rakam,
                            KarchaSirshak = z.KarchaSirshak,
                            Budget = z.Budget,
                            DRP_FilePath = z.DRP_FilePath,
                            DPR_FilePath = z.DPR_FilePath,
                            SourceId = z.SourceId,
                            Status = z.Status,
                            IsApprove = z.IsApprove,
                            Nibedak_FilePath= z.Nibedak_FilePath,
                            PrathamTrimasik = z.PrathamTrimasik,
                            PrathamTrimasikAmt = z.PrathamTrimasikAmt,
                            DosroTrimasik = z.DosroTrimasik,
                            DosroTrimasikAmt = z.DosroTrimasikAmt,
                            TesroTrimasik = z.TesroTrimasik,
                            TesroTrimasikAmt = z.TesroTrimasikAmt,
                            ChauthoTrimasik = z.ChauthoTrimasik,
                            ChauthoTrimasikAmt = z.ChauthoTrimasikAmt,
                            ParimanDetail = z.ParimanDetail,
                            ParimanId= z.ParimanId,
                            IsNotified= z.IsNotified,
                            DPRFileList = ent.DPRFiles.Where(y => y.PIU_PUDBC_NayaKaryakarmId == z.Id).Select(v => new DPRFileViewModel()
                            {
                                DPRFileId = v.DPRFileId,
                                PiuPudbcId = v.PiuPudbcId,
                                DPRFilePath = v.DPRFilePath,
                                NayaOrKramgat = v.NayaOrKramgat,
                                PIU_PUDBC_KramgatId = v.PIU_PUDBC_KramgatId,
                                PIU_PUDBC_NayaKaryakarmId = v.PIU_PUDBC_NayaKaryakarmId,
                            }).ToList()
                        }).ToList(),
                }).FirstOrDefault();
                if(data.FilePath!= null)
                {
                  data.FilePath = Path.GetFileName(data.FilePath);
                }
                return data??new PIU_PUDBCViewModel();

            }
        }

        public int RemoveFromNotification(int id)
        {
            var i = 0;
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                using (var transaction = ent.Database.BeginTransaction())
                {
                    try
                    {
                        var data = ent.PIU_PUDBC.Find(id);
                        if (data != null)
                        {
                            data.IsNotified = true;
                            ent.Entry(data).State = EntityState.Modified;
                            i = ent.SaveChanges();

                            var resultSet = ent.PIU_PUDBC_Kramgat.Where(x => x.PIU_PUDC_Id == id).ToList();
                            if (resultSet.Count > 0)
                            {
                                foreach (var item in resultSet)
                                {
                                    var dataSet = ent.PIU_PUDBC_Kramgat.Where(x => x.PIU_PUDC_Id == data.Id && x.Id == item.Id).FirstOrDefault();
                                    if (dataSet != null)
                                    {
                                        dataSet.IsNotified = true;
                                        ent.Entry(dataSet).State = EntityState.Modified;
                                        i = ent.SaveChanges();
                                    }
                                }
                            }
                            var resultSet1 = ent.PIU_PUDBC_New_Karyakarm.Where(x => x.PIU_PUDBC_Id == id).ToList();
                            if (resultSet1.Count > 0)
                            {
                                foreach (var item in resultSet1)
                                {
                                    var dataSet1 = ent.PIU_PUDBC_New_Karyakarm.Where(x => x.PIU_PUDBC_Id == data.Id && x.Id == item.Id).FirstOrDefault();
                                    if (dataSet1 != null)
                                    {
                                        dataSet1.IsNotified = true;
                                        ent.Entry(dataSet1).State = EntityState.Modified;
                                        i = ent.SaveChanges();
                                    }
                                }
                            }
                        }
                        transaction.Commit();
                        return i;
                    }
                    catch
                    {
                        transaction.Rollback();
                        return i;
                    }
                }
            }
        }
        public int InsertUpdatePIU_PUDBC(PIU_PUDBCViewModel model)
        {
            var i = 0; var id = 0;
            var user = HttpContext.Current.User.Identity.GetUserId();
            var userRole = Utility.CommonUtility.GetCurrentUserRoleName();
            bool isNotified = true; if (HttpContext.Current.User.IsInRole("User")) { isNotified = false; }
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                if (model.Id > 0)
                {
                    var data = ent.PIU_PUDBC.Where(x => x.Id == model.Id).FirstOrDefault();
                    if (data != null)
                    {
                        data.Id = model.Id;
                        data.BudgetAmount = model.BudgetAmount;
                        data.FiscalYearId = model.FiscalYearRecordId;
                        data.YojanaName = model.YojanaName;
                        data.FilePath = model.FilePath;
                        data.Status = model.Status;
                        data.KaryaKaramMag_Naya = model.KaryaKaramMag_Naya;
                        data.KaryaKaramMag_Kramagat = model.KaryaKaramMag_Kramagat;
                        data.OfficeId = model.OfficeId;
                        data.BudgetUpasirshakId = model.BudgetUpasirshakId;
                        if (data.ChaluOrPunjigat == 1)
                        {
                            data.ChaluOrPunjigat = 1;
                        }
                        else
                        {
                            data.ChaluOrPunjigat = 2;
                        }
                        data.ModifiedBy = user;
                        data.ModifiedDate = DateTime.Now;
                        data.IsNotified = isNotified;
                        ent.Entry(data).State = EntityState.Modified;
                        i = ent.SaveChanges();
                        id = model.Id;
                        if (model.karmgatlist != null)
                        {
                            foreach(var item in model.karmgatlist)
                            {
                                var karamgat = ent.PIU_PUDBC_Kramgat.Where(x => x.Id == item.Id).FirstOrDefault();
                                if (karamgat != null)
                                {
                                    karamgat.PIU_PUDC_Id = data.Id;
                                    karamgat.KaryaKaram = item.KaryaKaram;
                                    karamgat.Budget = item.Budget;
                                    karamgat.KharchaAmount = item.KarchaAmount;
                                    karamgat.StateId = item.StateId;
                                    karamgat.DistrictId= item.DistrictId;
                                    karamgat.PalikaId= item.PalikaId;
                                    karamgat.KarchaSirshark = item.KarchaSirshark;
                                    karamgat.SamjhautaRakam = item.SamjhautaRakam;
                                    karamgat.SamjhautaMiti = item.SamjhautaMiti;
                                    karamgat.SampannaMiti = item.SampannaMiti;
                                    karamgat.BahuBarsiya = item.BahuBarsiya;
                                    karamgat.BahuBarisya_Samjhauta_Rakam = item.BahuBarisya_Samjhauta_Rakam;
                                    karamgat.Bahubarsiya_Samjhauta_Miti = item.Bahubarsiya_Samjhauta_Miti;
                                    karamgat.BahuBarsiya_FilePath = item.BahuBarsiya_FilePath;
                                    karamgat.Shrot_Sunischit = item.Shrot_Sunischit;
                                    karamgat.Shrot_Sunischit_FilePath = item.Shrot_Sunischit_FilePath;
                                    karamgat.Shrot_Sunischit_Rakam = item.Shrot_Sunischit_Rakam;
                                    karamgat.Status = true;
                                    karamgat.IsApprove= item.IsApprove;
                                    karamgat.ParimanId= item.ParimanId;
                                    karamgat.PrathamTrimasik = item.PrathamTrimasik;
                                    karamgat.PrathamTrimasikAmt = item.PrathamTrimasikAmt;
                                    karamgat.DosroTrimasik= item.DosroTrimasik;
                                    karamgat.DosroTrimasikAmt= item.DosroTrimasikAmt;
                                    karamgat.TesroTrimasik = item.TesroTrimasik;
                                    karamgat.TesroTrimasikAmt = item.TesroTrimasikAmt;
                                    karamgat.ChauthoTrimasik = item.ChauthoTrimasik;
                                    karamgat.ChauthoTrimasikAmt = item.ChauthoTrimasikAmt;
                                    karamgat.ParimanDetail= item.ParimanDetail;
                                    karamgat.SourceId= item.SourceId;

                                    karamgat.NibedakFilePath= item.NibedakFilePath; 
                                    karamgat.LMBISCode = item.LMBISCode;
                                    karamgat.SamjhautaDehkiAsarMasantaKharcha = item.SamjhautaDehkiAsarMasantaKharcha;
                                    karamgat.FYBudget = item.FYBudget;
                                    karamgat.RunningFYEstKharcha = item.RunningFYEstKharcha;
                                    karamgat.RunningFYComplition = item.RunningFYComplition;
                                    karamgat.SirgitDayityo = item.SirgitDayityo;
                                    karamgat.NextFYEstBudget = item.NextFYEstBudget;
                                    karamgat.BhaubarsiyaShrotSunischitKramgat = item.BhaubarsiyaShrotSunischitKramgat;
                                    karamgat.Kaifiyat = item.Kaifiyat;
                                    karamgat.ModifiedBy = user;
                                    karamgat.ModifiedDate = DateTime.Now;
                                    karamgat.IsNotified = isNotified;
                                    ent.Entry(data).State = EntityState.Modified;
                                    i = ent.SaveChanges();


                                    if (item.DPRFileList.Count > 0)
                                    {
                                        foreach(var item1 in item.DPRFileList)
                                        {
                                            var data1 = ent.DPRFiles.Where(z=>z.DPRFileId== item1.DPRFileId).FirstOrDefault();
                                            if (data1 != null)
                                            {
                                                data1.DPRFilePath = item1.DPRFilePath;
                                                data1.PiuPudbcId = model.Id;
                                                data1.PIU_PUDBC_KramgatId = item1.PIU_PUDBC_KramgatId;
                                                data1.Status = true;
                                                ent.Entry(data).State = EntityState.Modified;
                                                i = ent.SaveChanges();
                                            }
                                            else
                                            {
                                               
                                                if(item1.DPRFilePath!="" &&item1.DPRFilePath!=null)
                                                { 
                                                    var data2 = new DPRFile()
                                                    {
                                                        DPRFilePath = item1.DPRFilePath,
                                                        PiuPudbcId = model.Id,
                                                        PIU_PUDBC_KramgatId = karamgat.Id,
                                                        NayaOrKramgat = false,
                                                        Status=true
                                                        //   PiuPudbcId = 
                                                    };
                                                    ent.DPRFiles.Add(data2);
                                                    i = ent.SaveChanges();
                                                }
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    foreach (var item1 in model.karmgatlist)
                                    {
                                        var data1 = new PIU_PUDBC_Kramgat()
                                        {
                                            PIU_PUDC_Id = data.Id,
                                            SamjhautaRakam = item1.SamjhautaRakam,
                                            KarchaSirshark = item1.KarchaSirshark,
                                            KharchaAmount = item1.KarchaAmount,
                                            KaryaKaram = item1.KaryaKaram,
                                            SamjhautaMiti = item1.SamjhautaMiti,
                                            Budget= item1.Budget,
                                            SampannaMiti = item1.SampannaMiti,
                                            BahuBarsiya = item1.BahuBarsiya,
                                            BahuBarisya_Samjhauta_Rakam = item1.BahuBarisya_Samjhauta_Rakam,
                                            Bahubarsiya_Samjhauta_Miti = item1.Bahubarsiya_Samjhauta_Miti,
                                            BahuBarsiya_FilePath = item1.BahuBarsiya_FilePath,
                                            Shrot_Sunischit = item1.Shrot_Sunischit,
                                            Shrot_Sunischit_FilePath = item1.Shrot_Sunischit_FilePath,
                                            Shrot_Sunischit_Rakam = item1.Shrot_Sunischit_Rakam,
                                            Status = true,
                                            IsApprove = false,
                                            ParimanId = item.ParimanId,
                                            PrathamTrimasik = item.PrathamTrimasik,
                                            PrathamTrimasikAmt = item.PrathamTrimasikAmt,
                                            DosroTrimasik = item.DosroTrimasik,
                                            DosroTrimasikAmt = item.DosroTrimasikAmt,
                                            TesroTrimasik = item.TesroTrimasik,
                                            TesroTrimasikAmt = item.TesroTrimasikAmt,
                                            ChauthoTrimasik = item.ChauthoTrimasik,
                                            ChauthoTrimasikAmt = item.ChauthoTrimasikAmt,
                                            ParimanDetail = item.ParimanDetail,
                                            SourceId= item.SourceId,
                                            NibedakFilePath = item.NibedakFilePath,
                                            LMBISCode = item.LMBISCode,
                                            SamjhautaDehkiAsarMasantaKharcha = item.SamjhautaDehkiAsarMasantaKharcha,
                                            FYBudget = item.FYBudget,
                                            RunningFYEstKharcha = item.RunningFYEstKharcha,
                                            RunningFYComplition = item.RunningFYComplition,
                                            SirgitDayityo = item.SirgitDayityo,
                                            NextFYEstBudget = item.NextFYEstBudget,
                                            BhaubarsiyaShrotSunischitKramgat = item.BhaubarsiyaShrotSunischitKramgat,
                                            Kaifiyat = item.Kaifiyat,
                                            CreatedBy = user,
                                            CreatedDate = DateTime.Now,
                                            IsNotified = isNotified,
                                        };
                                        ent.PIU_PUDBC_Kramgat.Add(data1);
                                        i = ent.SaveChanges();

                                        if (item1.DPRFileList.Count > 0)
                                        {
                                            foreach(var item2 in item1.DPRFileList)
                                            {
                                                if (item2.DPRFilePath != "" && item2.DPRFilePath != null)
                                                {
                                                    var data2 = new DPRFile()
                                                    {
                                                        DPRFilePath = item2.DPRFilePath,
                                                        PiuPudbcId = model.Id,
                                                        PIU_PUDBC_KramgatId = data1.Id,
                                                        NayaOrKramgat = false,
                                                        Status=true,
                                                        //   PiuPudbcId = 
                                                    };
                                                    ent.DPRFiles.Add(data2);
                                                    i = ent.SaveChanges();
                                                }
                                            }
                                           
                                        }
                                    }
                                }
                            }                        
                        }
                        if (model.karyaKaramlist != null)
                        {
                            foreach (var item in model.karyaKaramlist)
                            {
                                var karyaKaram = ent.PIU_PUDBC_New_Karyakarm.Where(x => x.Id == item.Id).FirstOrDefault();
                                if (karyaKaram != null)
                                {
                                    karyaKaram.Id = item.Id;
                                    karyaKaram.FiscalYearId = item.FiscalYearId;
                                    karyaKaram.PIU_PUDBC_Id = data.Id;
                                    karyaKaram.BudgetUpaSirshakNo = item.BudgetUpaSirshakNo;
                                    karyaKaram.StateId = item.StateId;
                                    karyaKaram.DistrictId = item.DistrictId;
                                    karyaKaram.PalikaId = item.PalikaId;
                                    karyaKaram.WardNo = item.WardNo;
                                    karyaKaram.Nirwachan_Chhetra = item.Nirwachan_Chhetra;
                                    karyaKaram.YojanaName = item.YojanaName;
                                    karyaKaram.Karyakaram = item.Karyakaram;
                                    karyaKaram.Rakam = item.Rakam;
                                    karyaKaram.KarchaSirshak = item.KarchaSirshak;
                                    karyaKaram.Budget = item.Budget;
                                    karyaKaram.DRP_FilePath = item.DRP_FilePath;
                                    karyaKaram.DPR_FilePath = item.DPR_FilePath;
                                    karyaKaram.Nibedak_FilePath = item.Nibedak_FilePath;
                                    karyaKaram.SourceId = item.SourceId;
                                    karyaKaram.LagatAmount = item.LagatAmount;
                                    karyaKaram.Status = item.Status;
                                    karyaKaram.IsApprove = item.IsApprove;
                                    karyaKaram.ParimanId = item.PrimanId;
                                    karyaKaram.ParimanDetail = item.ParimanDetail;
                                    karyaKaram.PrathamTrimasik = item.PrathamTrimasik;
                                    karyaKaram.PrathamTrimasikAmt = item.PrathamTrimasikAmt;
                                    karyaKaram.DosroTrimasik = item.DosroTrimasik;
                                    karyaKaram.DosroTrimasikAmt = item.DosroTrimasikAmt;
                                    karyaKaram.TesroTrimasik = item.TesroTrimasik;
                                    karyaKaram.TesroTrimasikAmt = item.TesroTrimasikAmt;
                                    karyaKaram.ChauthoTrimasik = item.ChauthoTrimasik;
                                    karyaKaram.ChauthoTrimasikAmt = item.ChauthoTrimasikAmt;
                                    karyaKaram.ParimanDetail = item.ParimanDetail;
                                    karyaKaram.ModifiedDate= DateTime.Now;
                                    karyaKaram.ModifiedBy = user;
                                    karyaKaram.IsNotified = isNotified;
                                    ent.Entry(data).State = EntityState.Modified;
                                    i = ent.SaveChanges();
                                    if (item.DPRFileList.Count > 0)
                                    {
                                        foreach (var item1 in item.DPRFileList)
                                        {
                                            var data1 = ent.DPRFiles.Where(z => z.DPRFileId == item1.DPRFileId).FirstOrDefault();
                                            if (data1 != null)
                                            {
                                                data1.DPRFilePath = item1.DPRFilePath;
                                                data1.PiuPudbcId = model.Id;
                                                data1.PIU_PUDBC_NayaKaryakarmId = karyaKaram.Id;
                                                data1.PIU_PUDBC_NayaKaryakarmId = item1.PIU_PUDBC_NayaKaryakarmId;
                                                data1.Status = true;
                                                ent.Entry(data).State = EntityState.Modified;
                                                i = ent.SaveChanges();
                                            }
                                            else
                                            {
                                               
                                                if (item1.DPRFilePath != "" && item1.DPRFilePath != null)
                                                {
                                                    var data2 = new DPRFile()
                                                    {
                                                        DPRFilePath = item1.DPRFilePath,
                                                        PiuPudbcId = model.Id,
                                                        PIU_PUDBC_NayaKaryakarmId = karyaKaram.Id,
                                                        NayaOrKramgat = false,
                                                        Status=true,
                                                    };
                                                    ent.DPRFiles.Add(data2);
                                                    i = ent.SaveChanges();
                                                }
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    foreach (var item2 in model.karyaKaramlist)
                                    {
                                        var data2 = new PIU_PUDBC_New_Karyakarm()
                                        {
                                            Id = item2.Id,
                                            FiscalYearId = item2.FiscalYearId,
                                            PIU_PUDBC_Id = data.Id,
                                            BudgetUpaSirshakNo = item2.BudgetUpaSirshakNo,
                                            StateId = item2.StateId,
                                            DistrictId = item2.DistrictId,
                                            PalikaId = item2.PalikaId,
                                            WardNo = item2.WardNo,
                                            Nirwachan_Chhetra = item2.Nirwachan_Chhetra,
                                            YojanaName = item2.YojanaName,
                                            Karyakaram = item2.Karyakaram,
                                            Rakam = item2.Rakam,
                                            KarchaSirshak = item2.KarchaSirshak,
                                            Budget = item2.Budget,
                                            DRP_FilePath = item2.DRP_FilePath,
                                            DPR_FilePath = item2.DPR_FilePath,
                                            Nibedak_FilePath = item2.Nibedak_FilePath,
                                            SourceId = item2.SourceId,
                                            Status = true,
                                            IsApprove = false,
                                            ParimanId = item.PrimanId,
                                            PrathamTrimasik = item.PrathamTrimasik,
                                            PrathamTrimasikAmt = item.PrathamTrimasikAmt,
                                            DosroTrimasik = item.DosroTrimasik,
                                            DosroTrimasikAmt = item.DosroTrimasikAmt,
                                            TesroTrimasik = item.TesroTrimasik,
                                            TesroTrimasikAmt = item.TesroTrimasikAmt,
                                            ChauthoTrimasik = item.ChauthoTrimasik,
                                            ChauthoTrimasikAmt = item.ChauthoTrimasikAmt,
                                            ParimanDetail = item.ParimanDetail,
                                            LagatAmount = item.LagatAmount,
                                            MultiYear = item.MultiYear,
                                            CreatedBy= user,
                                            CreatedDate = DateTime.Now,
                                            IsNotified = isNotified,
                                        };
                                        ent.PIU_PUDBC_New_Karyakarm.Add(data2);
                                        i = ent.SaveChanges();

                                        if (item2.DPRFileList.Count > 0)
                                        {
                                            foreach (var item3 in item2.DPRFileList)
                                            {
                                                if (item3.DPRFilePath != "" && item3.DPRFilePath != null)
                                                {
                                                    var data3 = new DPRFile()
                                                    {
                                                        DPRFilePath = item3.DPRFilePath,
                                                        PiuPudbcId = model.Id,
                                                        PIU_PUDBC_NayaKaryakarmId = data2.Id,
                                                        NayaOrKramgat = true,
                                                        Status=true,
                                                    };
                                                    ent.DPRFiles.Add(data3);
                                                    i = ent.SaveChanges();
                                                }
                                            }

                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                else
                {
                    var data = new PIU_PUDBC()
                    {
                        Id = model.Id,
                        BudgetAmount = model.BudgetAmount,
                        FiscalYearId = model.FiscalYearRecordId,
                        YojanaName = model.YojanaName,
                        FilePath = model.FilePath,
                        Status = true,
                        KaryaKaramMag_Naya = model.KaryaKaramMag_Naya,
                        KaryaKaramMag_Kramagat = model.KaryaKaramMag_Kramagat,
                        OfficeId = model.OfficeId,
                        BudgetUpasirshakId = model.BudgetUpasirshakId,
                        ChaluOrPunjigat = (model.ChaluOrPunjigat == 1) ? 1 : 2,
                        CreatedBy= user,
                        CreatedDate = DateTime.Now,
                        IsNotified = isNotified,
                    };
                    ent.PIU_PUDBC.Add(data);
                   i =  ent.SaveChanges();
                   id= data.Id;

                    if (model.karmgatlist.Count>0)
                    {
                        foreach(var item in model.karmgatlist)
                        {
                            var data1 = new PIU_PUDBC_Kramgat()
                            {
                                PIU_PUDC_Id = data.Id,
                                SamjhautaRakam =item.SamjhautaRakam,
                                KarchaSirshark=item.KarchaSirshark,
                                KaryaKaram = item.KaryaKaram,
                                KharchaAmount = item.KarchaAmount,
                                Budget = item.Budget,
                                SamjhautaMiti =item.SamjhautaMiti,
                                SampannaMiti =item.SampannaMiti,
                                BahuBarsiya =item.BahuBarsiya,
                                BahuBarisya_Samjhauta_Rakam =item.BahuBarisya_Samjhauta_Rakam,
                                Bahubarsiya_Samjhauta_Miti =item.Bahubarsiya_Samjhauta_Miti,
                                BahuBarsiya_FilePath =item.BahuBarsiya_FilePath,
                                Shrot_Sunischit =item.Shrot_Sunischit,
                                Shrot_Sunischit_FilePath =item.Shrot_Sunischit_FilePath,
                                Shrot_Sunischit_Rakam =item.Shrot_Sunischit_Rakam,
                                SourceId=item.SourceId,
                                Status = true,
                                IsApprove = false,
                                ParimanId = item.ParimanId,
                                PrathamTrimasik = item.PrathamTrimasik,
                                PrathamTrimasikAmt = item.PrathamTrimasikAmt,
                                DosroTrimasik = item.DosroTrimasik,
                                DosroTrimasikAmt = item.DosroTrimasikAmt,
                                TesroTrimasik = item.TesroTrimasik,
                                TesroTrimasikAmt = item.TesroTrimasikAmt,
                                ChauthoTrimasik = item.ChauthoTrimasik,
                                ChauthoTrimasikAmt = item.ChauthoTrimasikAmt,
                                ParimanDetail= item.ParimanDetail,

                                LMBISCode = item.LMBISCode,
                                SamjhautaDehkiAsarMasantaKharcha = item.SamjhautaDehkiAsarMasantaKharcha,
                                FYBudget = item.FYBudget,
                                RunningFYEstKharcha = item.RunningFYEstKharcha,
                                RunningFYComplition = item.RunningFYComplition,
                                SirgitDayityo = item.SirgitDayityo,
                                NextFYEstBudget = item.NextFYEstBudget,
                                BhaubarsiyaShrotSunischitKramgat = item.BhaubarsiyaShrotSunischitKramgat,
                                Kaifiyat = item.Kaifiyat,
                                CreatedBy = user,
                                CreatedDate = DateTime.Now,
                                IsNotified = isNotified,
                            };
                            ent.PIU_PUDBC_Kramgat.Add(data1);
                            i = ent.SaveChanges();

                            if (item.DPRFileList.Count > 0)
                            {
                                foreach (var item3 in item.DPRFileList)
                                {
                                    if (item3.DPRFilePath != "" && item3.DPRFilePath != null)
                                    {
                                        var data3 = new DPRFile()
                                        {
                                            DPRFilePath = item3.DPRFilePath,
                                            PiuPudbcId = model.Id,
                                            PIU_PUDBC_KramgatId = data1.Id,
                                            NayaOrKramgat = false,
                                            Status=true,
                                        };
                                        ent.DPRFiles.Add(data3);
                                        i = ent.SaveChanges();
                                    }
                                }

                            }
                        }
                       

                    }
                    if (model.karyaKaramlist.Count>0)
                    {
                        foreach(var item in model.karyaKaramlist)
                        {
                            var data2 = new PIU_PUDBC_New_Karyakarm()
                            {
                                Id = item.Id,
                                FiscalYearId = item.FiscalYearId,
                                PIU_PUDBC_Id = data.Id,
                                BudgetUpaSirshakNo = item.BudgetUpaSirshakNo,
                                StateId = item.StateId,
                                DistrictId = item.DistrictId,
                                PalikaId = item.PalikaId,
                                WardNo = item.WardNo,
                                Nirwachan_Chhetra = item.Nirwachan_Chhetra,
                                YojanaName = item.YojanaName,
                                Karyakaram = item.Karyakaram,
                                Rakam = item.Rakam,
                                KarchaSirshak = item.KarchaSirshak,
                                Budget = item.Budget,
                                DRP_FilePath = item.DRP_FilePath,
                                DPR_FilePath = item.DPR_FilePath,
                                Nibedak_FilePath= item.Nibedak_FilePath,
                                SourceId = item.SourceId,
                                Status = true,
                                IsApprove = false,
                                ParimanId = item.PrimanId,
                                PrathamTrimasik = item.PrathamTrimasik,
                                PrathamTrimasikAmt = item.PrathamTrimasikAmt,
                                DosroTrimasik = item.DosroTrimasik,
                                DosroTrimasikAmt = item.DosroTrimasikAmt,
                                TesroTrimasik = item.TesroTrimasik,
                                TesroTrimasikAmt = item.TesroTrimasikAmt,
                                ChauthoTrimasik = item.ChauthoTrimasik,
                                ChauthoTrimasikAmt = item.ChauthoTrimasikAmt,
                                ParimanDetail = item.ParimanDetail,
                                LagatAmount = item.LagatAmount,
                                MultiYear= item.MultiYear,
                                CreatedBy = user,
                                CreatedDate = DateTime.Now,
                                IsNotified = isNotified,
                            };
                            ent.PIU_PUDBC_New_Karyakarm.Add(data2);
                            i = ent.SaveChanges();

                            if (item.DPRFileList.Count > 0)
                            {
                                foreach (var item3 in item.DPRFileList)
                                {
                                    if (item3.DPRFilePath != "" && item3.DPRFilePath != null)
                                    {
                                        var data3 = new DPRFile()
                                        {
                                            DPRFilePath = item3.DPRFilePath,
                                            PiuPudbcId = model.Id,
                                            PIU_PUDBC_NayaKaryakarmId = data2.Id,
                                            NayaOrKramgat = true,
                                            Status=true,
                                        };
                                        ent.DPRFiles.Add(data3);
                                        i = ent.SaveChanges();
                                    }
                                }

                            }
                        }                       
                    }
                }

                if (i > 0)
                {
                    return id;
                }
                else { return 0; }
            }
        }

        public PIU_PUDBC_New_KaryakaramViewModel GetDetailOfNewKaryaKaram(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var karyaKaramlist = ent.PIU_PUDBC_New_Karyakarm.Where(z => z.Id == id)
                        .Select(z => new PIU_PUDBC_New_KaryakaramViewModel()
                        {
                            Id = z.Id,
                            FiscalYearId = z.FiscalYearId,
                            PIU_PUDBC_Id = z.PIU_PUDBC_Id,
                            BudgetUpaSirshakNo = z.BudgetUpaSirshakNo,
                            StateId = z.StateId,
                            DistrictId = z.DistrictId,
                            PalikaId = z.PalikaId,
                            WardNo = z.WardNo,
                            Nirwachan_Chhetra = z.Nirwachan_Chhetra,
                            YojanaName = z.YojanaName,
                            Karyakaram = z.Karyakaram,
                            Rakam = z.Rakam,
                            KarchaSirshak = z.KarchaSirshak,
                            Budget = z.Budget,
                            DRP_FilePath = z.DRP_FilePath,
                            DPR_FilePath = z.DPR_FilePath,
                            SourceId = z.SourceId,
                            Status = z.Status,
                            Nibedak_FilePath = z.Nibedak_FilePath,

                            IsApprove = z.IsApprove,
                            ParimanId = z.ParimanId,
                            ChauthoTrimasik = z.ChauthoTrimasik,
                            ChauthoTrimasikAmt = z.ChauthoTrimasikAmt,
                            DosroTrimasik = z.DosroTrimasik,
                            DosroTrimasikAmt = z.DosroTrimasikAmt,
                            PrathamTrimasik = z.PrathamTrimasik,
                            PrathamTrimasikAmt = z.PrathamTrimasikAmt,
                            TesroTrimasik = z.TesroTrimasik,
                            TesroTrimasikAmt = z.TesroTrimasikAmt,
                            ParimanDetail = z.ParimanDetail,
                            IsNotified= z.IsNotified,
                            DPRFileList = ent.DPRFiles.Where(y => y.PIU_PUDBC_NayaKaryakarmId == z.Id).Select(v=> new DPRFileViewModel()
                            {
                                DPRFileId = v.DPRFileId,
                                PiuPudbcId= v.PiuPudbcId,
                                DPRFilePath= v.DPRFilePath,
                                NayaOrKramgat = v.NayaOrKramgat,
                               
                                PIU_PUDBC_KramgatId = v.PIU_PUDBC_KramgatId ,
                                PIU_PUDBC_NayaKaryakarmId = v.PIU_PUDBC_NayaKaryakarmId ,
                            }).ToList()
                        }).FirstOrDefault();
                 
                return karyaKaramlist;
            }
        }

        public PIU_PUDBC_KramgatViewModel GetDetailOfKramgat(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var karyaKaramlist = ent.PIU_PUDBC_Kramgat.Where(y => y.Id == id)
                        .Select(y => new PIU_PUDBC_KramgatViewModel()
                        {
                            Id = y.Id,
                            PIU_PUDC_Id = y.PIU_PUDC_Id,
                            SamjhautaRakam = y.SamjhautaRakam,
                            KaryaKaram = y.KaryaKaram,
                            KarchaSirshark = y.KarchaSirshark,
                            KarchaAmount = y.KharchaAmount,
                            SamjhautaMiti = y.SamjhautaMiti,
                            SampannaMiti = y.SampannaMiti,
                            BahuBarsiya = y.BahuBarsiya ?? true,
                            BahuBarisya_Samjhauta_Rakam = y.BahuBarisya_Samjhauta_Rakam,
                            Bahubarsiya_Samjhauta_Miti = y.Bahubarsiya_Samjhauta_Miti,
                            BahuBarsiya_FilePath = y.BahuBarsiya_FilePath,
                            Shrot_Sunischit = y.Shrot_Sunischit ?? true,
                            Shrot_Sunischit_FilePath = y.Shrot_Sunischit_FilePath,
                            Shrot_Sunischit_Rakam = y.Shrot_Sunischit_Rakam,
                            Status = y.Status,
                            IsApprove = y.IsApprove,
                            ParimanId = y.ParimanId,
                            ChauthoTrimasik = y.ChauthoTrimasik,
                            ChauthoTrimasikAmt = y.ChauthoTrimasikAmt,
                            TesroTrimasik = y.TesroTrimasik,
                            TesroTrimasikAmt = y.DosroTrimasikAmt,
                            DosroTrimasik = y.DosroTrimasik,
                            DosroTrimasikAmt = y.DosroTrimasikAmt,
                            PrathamTrimasik = y.PrathamTrimasik,
                            PrathamTrimasikAmt = y.PrathamTrimasikAmt,
                            ParimanDetail = y.ParimanDetail,
                            SourceId = y.SourceId,  
                            NibedakFilePath= y.NibedakFilePath,
                            LMBISCode = y.LMBISCode,
                            SamjhautaDehkiAsarMasantaKharcha = y.SamjhautaDehkiAsarMasantaKharcha,
                            FYBudget = y.FYBudget,
                            RunningFYEstKharcha = y.RunningFYEstKharcha,
                            RunningFYComplition = y.RunningFYComplition,
                            SirgitDayityo = y.SirgitDayityo,
                            NextFYEstBudget = y.NextFYEstBudget,
                            BhaubarsiyaShrotSunischitKramgat = y.BhaubarsiyaShrotSunischitKramgat,
                            Kaifiyat = y.Kaifiyat,
                            Budget= y.Budget,
                            StateId= y.StateId,
                            DistrictId= y.DistrictId,
                            PalikaId= y.PalikaId,
                            IsNotified= y.IsNotified,
                            DPRFileList = ent.DPRFiles.Where(x => x.PIU_PUDBC_KramgatId == y.Id).Select(v => new DPRFileViewModel()
                            {
                                DPRFileId = v.DPRFileId,
                                PiuPudbcId = v.PiuPudbcId,
                                DPRFilePath = v.DPRFilePath,
                                NayaOrKramgat = v.NayaOrKramgat,
                                PIU_PUDBC_KramgatId = v.PIU_PUDBC_KramgatId,
                                PIU_PUDBC_NayaKaryakarmId = v.PIU_PUDBC_NayaKaryakarmId,
                            }).ToList()

                        }).FirstOrDefault();
                return karyaKaramlist;
            }
        }

        public string ApproveDisapprove(int id , string data , int chaluPunjigat,bool work)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                if (data == "Naya")
                {
                    var naya = ent.PIU_PUDBC_New_Karyakarm.Where(x => x.Id == id).FirstOrDefault();
                    if (naya != null && work == false)
                    {
                        naya.IsApprove = true;
                        naya.IsNotified = true;
                        ent.Entry(naya).State = EntityState.Modified;
                        var i = ent.SaveChanges();
                        if (i > 0)
                        {
                            return "Approved!!";
                        }
                        else { return "DisApproved!!"; }
                    }
                    else if(naya != null && work == true)
                    {
                        naya.IsApprove = false;
                        naya.IsNotified = true;
                        ent.Entry(naya).State = EntityState.Modified;
                        var i = ent.SaveChanges();
                        if (i > 0)
                        {
                            return "DisApproved!!";
                        }
                        else { return "Approved!!"; }
                    }
                    return "";
                }
                else if (data == "Kramgat")
                {

                    var karamgat = ent.PIU_PUDBC_Kramgat.Where(x => x.Id == id).FirstOrDefault();
                    if (karamgat != null && work == false)
                    {
                        karamgat.IsApprove = true;
                        karamgat.IsNotified = true;
                        ent.Entry(karamgat).State = EntityState.Modified;
                        var i = ent.SaveChanges();
                        if (i > 0)
                        {
                            return "Approved";
                        }
                        else { return "Disapproved"; }
                    }
                    else if (karamgat != null && work == true)
                    {
                        karamgat.IsApprove = false;
                        karamgat.IsNotified = true;
                        ent.Entry(karamgat).State = EntityState.Modified;
                        var i = ent.SaveChanges();
                        if (i > 0)
                        {
                            return "DisApproved";
                        }
                        else { return "Approved"; }
                    }
                    return "";
                }
                else { return ""; }
            }
        }

        public List<PIU_PUDBCViewModel> Report(int?FiscalYearId , int?OfficeId , int? BudgetUpasirshakId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.PIU_PUDBC.Select(x => new PIU_PUDBCViewModel()
                {
                    Id = x.Id,
                    BudgetAmount = x.BudgetAmount,
                    FiscalYearRecordId = x.FiscalYearId,
                    YojanaName = x.YojanaName,
                    FilePath = x.FilePath,
                    Status = x.Status,
                    OfficeId = x.OfficeId,
                    ChaluOrPunjigat= x.ChaluOrPunjigat,
                    BudgetUpasirshakId = x.BudgetUpasirshakId,
                    KaryaKaramMag_Naya = x.KaryaKaramMag_Naya ?? true,
                    KaryaKaramMag_Kramagat = x.KaryaKaramMag_Kramagat ?? true,
                    FiscalYear = ent.FiscalYearRecords.Where(z=>z.FiscalYearRecordId==x.FiscalYearId).Select(z=>z.Title).FirstOrDefault(),
                    
                    BudgetUpaSirshakName = ent.BudgetUpasirshaks.Where(y => y.BudgetUpaSirshakId == x.BudgetUpasirshakId).Select(y => y.UpaSirshakName).FirstOrDefault(),
                    OfficeName = ent.OfficeSetups.Where(y => y.OfficeId == x.OfficeId).Select(y => y.OfficeName).FirstOrDefault(),

                    karmgatlist = ent.PIU_PUDBC_Kramgat.Where(y => y.PIU_PUDC_Id == x.Id)
                    .Select(y => new PIU_PUDBC_KramgatViewModel()
                    {

                        Id = y.Id,
                        PIU_PUDC_Id = y.PIU_PUDC_Id,
                        SamjhautaRakam = y.SamjhautaRakam,
                        KaryaKaram = y.KaryaKaram,
                        KarchaSirshark = y.KarchaSirshark,
                        SamjhautaMiti = y.SamjhautaMiti,
                        SampannaMiti = y.SampannaMiti,
                        BahuBarsiya = y.BahuBarsiya ?? true,
                        BahuBarisya_Samjhauta_Rakam = y.BahuBarisya_Samjhauta_Rakam,
                        Bahubarsiya_Samjhauta_Miti = y.Bahubarsiya_Samjhauta_Miti,
                        BahuBarsiya_FilePath = y.BahuBarsiya_FilePath,
                        Shrot_Sunischit = y.Shrot_Sunischit ?? true,
                        Shrot_Sunischit_FilePath = y.Shrot_Sunischit_FilePath,
                        Shrot_Sunischit_Rakam = y.Shrot_Sunischit_Rakam,
                        Status = y.Status,

                        IsApprove = y.IsApprove,
                        ParimanId = y.ParimanId,
                        ChauthoTrimasik = y.ChauthoTrimasik,
                        ChauthoTrimasikAmt = y.ChauthoTrimasikAmt,
                        DosroTrimasik = y.DosroTrimasik,
                        DosroTrimasikAmt = y.DosroTrimasikAmt,
                        PrathamTrimasik = y.PrathamTrimasik,
                        PrathamTrimasikAmt = y.PrathamTrimasikAmt,
                        ParimanDetail= y.ParimanDetail,
                        SourceId= y.SourceId,

                        LMBISCode = y.LMBISCode,
                        SamjhautaDehkiAsarMasantaKharcha = y.SamjhautaDehkiAsarMasantaKharcha,
                        FYBudget = y.FYBudget,
                        RunningFYEstKharcha = y.RunningFYEstKharcha,
                        RunningFYComplition = y.RunningFYComplition,
                        SirgitDayityo = y.SirgitDayityo,
                        NextFYEstBudget = y.NextFYEstBudget,
                        BhaubarsiyaShrotSunischitKramgat = y.BhaubarsiyaShrotSunischitKramgat,
                        Kaifiyat = y.Kaifiyat,

                        EkaiName = ent.Primen.Where(e=>e.PrimanId==y.ParimanId).Select(e=>e.PrimanName).FirstOrDefault()
                    }).ToList(),

                    karyaKaramlist = ent.PIU_PUDBC_New_Karyakarm.Where(z => z.PIU_PUDBC_Id == x.Id)
                    .Select(z => new PIU_PUDBC_New_KaryakaramViewModel()
                    {

                        Id = z.Id,
                        FiscalYearId = z.FiscalYearId,
                        PIU_PUDBC_Id = z.PIU_PUDBC_Id,
                        BudgetUpaSirshakNo = z.BudgetUpaSirshakNo,
                        StateId = z.StateId,
                        DistrictId = z.DistrictId,
                        PalikaId = z.PalikaId,
                        WardNo = z.WardNo,
                        Nirwachan_Chhetra = z.Nirwachan_Chhetra,
                        YojanaName = z.YojanaName,
                        Karyakaram = z.Karyakaram,
                        Rakam = z.Rakam,
                        KarchaSirshak = z.KarchaSirshak,
                        Budget = z.Budget,
                        DRP_FilePath = z.DRP_FilePath,
                        DPR_FilePath = z.DPR_FilePath,
                        SourceId = z.SourceId,
                        Status = z.Status,
                        Nibedak_FilePath = z.Nibedak_FilePath,
                        IsApprove = z.IsApprove,
                        ParimanId = z.ParimanId,
                        ChauthoTrimasik = z.ChauthoTrimasik,
                        ChauthoTrimasikAmt = z.ChauthoTrimasikAmt,
                        DosroTrimasik = z.DosroTrimasik,
                        DosroTrimasikAmt = z.DosroTrimasikAmt,
                        PrathamTrimasik = z.PrathamTrimasik,
                        PrathamTrimasikAmt = z.PrathamTrimasikAmt,
                        ParimanDetail = z.ParimanDetail,
                        EkaiName = ent.Primen.Where(e => e.PrimanId == z.ParimanId).Select(e => e.PrimanName).FirstOrDefault()
                    }).ToList(),
                }).ToList();
                if (FiscalYearId > 0)
                {
                    data = data.Where(x => x.FiscalYearRecordId == FiscalYearId).ToList();
                }
                if (OfficeId > 0)
                {
                    data = data.Where(x => x.OfficeId == OfficeId).ToList();
                }
                if (BudgetUpasirshakId > 0)
                {
                    data = data.Where(x => x.BudgetUpasirshakId == BudgetUpasirshakId).ToList();
                }
                return data;
            }
        }
        public int InsertUpdateExcelPIU_PUDBC(List<PIU_PUDBCViewModel> model)
        {
            var i = 0; var id = 0;
            var insertedDataCount = 0;
            var user = HttpContext.Current.User.Identity.GetUserId();
            var userRole = Utility.CommonUtility.GetCurrentUserRoleName();
            bool isNotified = true; if (HttpContext.Current.User.IsInRole("User")) { isNotified = false; }         
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                using (var transaction = ent.Database.BeginTransaction())
                {
                    try
                    {
                        if (model.Count > 0)
                        {
                            foreach (var item in model)
                            {
                               
                                var data = new PIU_PUDBC()
                                {
                                    Id = item.Id,
                                    BudgetAmount = item.BudgetAmount,
                                    FiscalYearId = item.FiscalYearRecordId,
                                    YojanaName = item.YojanaName,
                                    FilePath = item.FilePath,
                                    Status = true,
                                    KaryaKaramMag_Naya = item.KaryaKaramMag_Naya,
                                    KaryaKaramMag_Kramagat = item.KaryaKaramMag_Kramagat,
                                    NayaOrKramgat = item.NayaOrKramgat1,
                                    OfficeId = item.OfficeId,
                                    BudgetUpasirshakId = item.BudgetUpasirshakId,
                                    ChaluOrPunjigat = (item.ChaluOrPunjigat == 1) ? 1 : 2,
                                    CreatedBy = user,
                                    CreatedDate = DateTime.Now,
                                    IsNotified= isNotified,
                                };
                                ent.PIU_PUDBC.Add(data);
                                i = ent.SaveChanges();
                                id = data.Id;

                                if (item.karmgatlist.Count > 0)
                                {
                                    foreach (var item2 in item.karmgatlist)
                                    {
                                        var data1 = new PIU_PUDBC_Kramgat()
                                        {
                                            PIU_PUDC_Id = data.Id,
                                            SamjhautaRakam = item2.SamjhautaRakam,
                                            KarchaSirshark = item2.KarchaSirshark,
                                            KaryaKaram = item2.KaryaKaram,
                                            KharchaAmount = item2.KarchaAmount,
                                            Budget = item2.Budget,
                                            SamjhautaMiti = item2.SamjhautaMiti,
                                            SampannaMiti = item2.SampannaMiti,
                                            BahuBarsiya = item2.BahuBarsiya,
                                            BahuBarisya_Samjhauta_Rakam = item2.BahuBarisya_Samjhauta_Rakam,
                                            Bahubarsiya_Samjhauta_Miti = item2.Bahubarsiya_Samjhauta_Miti,
                                            BahuBarsiya_FilePath = item2.BahuBarsiya_FilePath,
                                            Shrot_Sunischit = item2.Shrot_Sunischit,
                                            Shrot_Sunischit_FilePath = item2.Shrot_Sunischit_FilePath,
                                            Shrot_Sunischit_Rakam = item2.Shrot_Sunischit_Rakam,
                                            SourceId = item2.SourceId,
                                            Status = true,
                                            IsApprove = false,
                                            ParimanId = item2.ParimanId,
                                            PrathamTrimasik = item2.PrathamTrimasik,
                                            PrathamTrimasikAmt = item2.PrathamTrimasikAmt,
                                            DosroTrimasik = item2.DosroTrimasik,
                                            DosroTrimasikAmt = item2.DosroTrimasikAmt,
                                            TesroTrimasik = item2.TesroTrimasik,
                                            TesroTrimasikAmt = item2.TesroTrimasikAmt,
                                            ChauthoTrimasik = item2.ChauthoTrimasik,
                                            ChauthoTrimasikAmt = item2.ChauthoTrimasikAmt,
                                            ParimanDetail = item2.ParimanDetail,

                                            LMBISCode = item2.LMBISCode,
                                            SamjhautaDehkiAsarMasantaKharcha = item2.SamjhautaDehkiAsarMasantaKharcha,
                                            FYBudget = item2.FYBudget,
                                            RunningFYEstKharcha = item2.RunningFYEstKharcha,
                                            RunningFYComplition = item2.RunningFYComplition,
                                            SirgitDayityo = item2.SirgitDayityo,
                                            NextFYEstBudget = item2.NextFYEstBudget,
                                            BhaubarsiyaShrotSunischitKramgat = item2.BhaubarsiyaShrotSunischitKramgat,
                                            Kaifiyat = item2.Kaifiyat,
                                            CreatedBy = user,
                                            CreatedDate = DateTime.Now,
                                            IsNotified = isNotified,
                                        };
                                        ent.PIU_PUDBC_Kramgat.Add(data1);
                                        i = ent.SaveChanges();
                                        if (i > 0)
                                        {
                                            insertedDataCount++;
                                        }
                                    }


                                }
                                if (item.karyaKaramlist.Count > 0)
                                {
                                    foreach (var item3 in item.karyaKaramlist)
                                    {
                                        var data2 = new PIU_PUDBC_New_Karyakarm()
                                        {
                                            Id = item3.Id,
                                            FiscalYearId = item3.FiscalYearId,
                                            PIU_PUDBC_Id = data.Id,
                                            BudgetUpaSirshakNo = item3.BudgetUpaSirshakNo,
                                            StateId = item3.StateId,
                                            DistrictId = item3.DistrictId,
                                            PalikaId = item3.PalikaId,
                                            WardNo = item3.WardNo,
                                            Nirwachan_Chhetra = item3.Nirwachan_Chhetra,
                                            YojanaName = item3.YojanaName,
                                            Karyakaram = item3.Karyakaram,
                                            Rakam = item3.Rakam,
                                            KarchaSirshak = item3.KarchaSirshak,
                                            Budget = item3.Budget,
                                            DRP_FilePath = item3.DRP_FilePath,
                                            DPR_FilePath = item3.DPR_FilePath,
                                            Nibedak_FilePath = item3.Nibedak_FilePath,
                                            SourceId = item3.SourceId,
                                            Status = true,
                                            IsApprove = false,
                                            ParimanId = item3.PrimanId,
                                            PrathamTrimasik = item3.PrathamTrimasik,
                                            PrathamTrimasikAmt = item3.PrathamTrimasikAmt,
                                            DosroTrimasik = item3.DosroTrimasik,
                                            DosroTrimasikAmt = item3.DosroTrimasikAmt,
                                            TesroTrimasik = item3.TesroTrimasik,
                                            TesroTrimasikAmt = item3.TesroTrimasikAmt,
                                            ChauthoTrimasik = item3.ChauthoTrimasik,
                                            ChauthoTrimasikAmt = item3.ChauthoTrimasikAmt,
                                            ParimanDetail = item3.ParimanDetail,
                                            LagatAmount = item3.LagatAmount,
                                            MultiYear = item3.MultiYear,
                                            CreatedBy = user,
                                            CreatedDate = DateTime.Now,
                                            IsNotified= isNotified,
                                        };
                                        ent.PIU_PUDBC_New_Karyakarm.Add(data2);
                                        i = ent.SaveChanges();
                                        if (i > 0)
                                        {
                                            insertedDataCount++;
                                        }
                                    }
                                }
                              
                            }
                            transaction.Commit();
                        }
                        if (i > 0)
                        {
                            return insertedDataCount;
                        }
                        else { return 0; }
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        return 0;
                    }
                }
               
            }
        }

        public int InsertUpdateExcelPIU_PUDBCNew(List<PIU_PUDBCViewModel> model)
        {
            var i = 0; var id = 0;
            var insertedDataCount = 0;
            var user = HttpContext.Current.User.Identity.GetUserId();
            var userRole = Utility.CommonUtility.GetCurrentUserRoleName();
            bool isNotified = true;
            if (HttpContext.Current.User.IsInRole("User")) { isNotified = false; }
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                using (var transaction = ent.Database.BeginTransaction())
                {
                    try
                    {
                        if (model.Count > 0)
                        {
                            foreach (var item in model)
                            {
                                var existingValue = ent.PIU_PUDBC.Where(x => x.BudgetUpasirshakId == item.BudgetUpasirshakId && x.OfficeId == item.OfficeId).FirstOrDefault();
                                if (existingValue != null)
                                {
                                    existingValue.BudgetAmount = item.BudgetAmount;
                                    existingValue.FiscalYearId = item.FiscalYearRecordId;
                                    existingValue.YojanaName = item.YojanaName;
                                    existingValue.FilePath = item.FilePath;
                                    existingValue.Status = true;
                                    existingValue.KaryaKaramMag_Naya = item.KaryaKaramMag_Naya;
                                    existingValue.KaryaKaramMag_Kramagat = item.KaryaKaramMag_Kramagat;
                                    existingValue.NayaOrKramgat = item.NayaOrKramgat1;
                                    existingValue.OfficeId = item.OfficeId;
                                    existingValue.BudgetUpasirshakId = item.BudgetUpasirshakId;
                                    existingValue.ChaluOrPunjigat = (item.ChaluOrPunjigat == 1) ? 1 : 2;
                                    existingValue.CreatedBy = user;
                                    existingValue.CreatedDate = DateTime.Now;
                                    existingValue.IsNotified = isNotified;
                                    ent.Entry(existingValue).State = EntityState.Modified;
                                    i = ent.SaveChanges();

                                    if (item.karmgatlist.Count > 0)
                                    {
                                        foreach (var item2 in item.karmgatlist)
                                        {
                                           var existingData = ent.PIU_PUDBC_Kramgat.Where(x=>x.PIU_PUDC_Id == existingValue.Id &&x.KaryaKaram.Trim()==item2.KaryaKaram.Trim() && x.LMBISCode.Trim()==item2.LMBISCode).FirstOrDefault();
                                            if(existingData!=null)
                                            {
                                               existingData.PIU_PUDC_Id = existingValue.Id;
                                               existingData.SamjhautaRakam = item2.SamjhautaRakam;
                                               existingData.KarchaSirshark = item2.KarchaSirshark;
                                               existingData.KaryaKaram = item2.KaryaKaram;
                                               existingData.KharchaAmount = item2.KarchaAmount;
                                               existingData.Budget = item2.Budget;
                                               existingData.SamjhautaMiti = item2.SamjhautaMiti;
                                               existingData.SampannaMiti = item2.SampannaMiti;
                                               existingData.BahuBarsiya = item2.BahuBarsiya;
                                               existingData.BahuBarisya_Samjhauta_Rakam = item2.BahuBarisya_Samjhauta_Rakam;
                                               existingData.Bahubarsiya_Samjhauta_Miti = item2.Bahubarsiya_Samjhauta_Miti;
                                               existingData.BahuBarsiya_FilePath = item2.BahuBarsiya_FilePath;
                                               existingData.Shrot_Sunischit = item2.Shrot_Sunischit;
                                               existingData.Shrot_Sunischit_FilePath = item2.Shrot_Sunischit_FilePath;
                                               existingData.Shrot_Sunischit_Rakam = item2.Shrot_Sunischit_Rakam;
                                               existingData.SourceId = item2.SourceId;
                                               existingData.Status = true;
                                               existingData.IsApprove = false;
                                               existingData.ParimanId = item2.ParimanId;
                                               existingData.PrathamTrimasik = item2.PrathamTrimasik;
                                               existingData.PrathamTrimasikAmt = item2.PrathamTrimasikAmt;
                                               existingData.DosroTrimasik = item2.DosroTrimasik;
                                               existingData.DosroTrimasikAmt = item2.DosroTrimasikAmt;
                                               existingData.TesroTrimasik = item2.TesroTrimasik;
                                               existingData.TesroTrimasikAmt = item2.TesroTrimasikAmt;
                                               existingData.ChauthoTrimasik = item2.ChauthoTrimasik;
                                               existingData.ChauthoTrimasikAmt = item2.ChauthoTrimasikAmt;
                                               existingData.ParimanDetail = item2.ParimanDetail;
                                      
                                               existingData.LMBISCode = item2.LMBISCode;
                                               existingData.SamjhautaDehkiAsarMasantaKharcha = item2.SamjhautaDehkiAsarMasantaKharcha;
                                               existingData.FYBudget = item2.FYBudget;
                                               existingData.RunningFYEstKharcha = item2.RunningFYEstKharcha;
                                               existingData.RunningFYComplition = item2.RunningFYComplition;
                                               existingData.SirgitDayityo = item2.SirgitDayityo;
                                               existingData.NextFYEstBudget = item2.NextFYEstBudget;
                                               existingData.BhaubarsiyaShrotSunischitKramgat = item2.BhaubarsiyaShrotSunischitKramgat;
                                               existingData.Kaifiyat = item2.Kaifiyat;
                                               existingData.CreatedBy = user;
                                               existingData.CreatedDate = DateTime.Now;
                                               existingData.IsNotified = isNotified;

                                                ent.Entry(existingData).State = EntityState.Modified;
                                                i = ent.SaveChanges();
                                                if (i > 0)
                                                {
                                                    insertedDataCount++;
                                                }
                                            }
                                            else
                                            {
                                                var data1 = new PIU_PUDBC_Kramgat()
                                                {
                                                    PIU_PUDC_Id = existingValue.Id,
                                                    SamjhautaRakam = item2.SamjhautaRakam,
                                                    KarchaSirshark = item2.KarchaSirshark,
                                                    KaryaKaram = item2.KaryaKaram,
                                                    KharchaAmount = item2.KarchaAmount,
                                                    Budget = item2.Budget,
                                                    SamjhautaMiti = item2.SamjhautaMiti,
                                                    SampannaMiti = item2.SampannaMiti,
                                                    BahuBarsiya = item2.BahuBarsiya,
                                                    BahuBarisya_Samjhauta_Rakam = item2.BahuBarisya_Samjhauta_Rakam,
                                                    Bahubarsiya_Samjhauta_Miti = item2.Bahubarsiya_Samjhauta_Miti,
                                                    BahuBarsiya_FilePath = item2.BahuBarsiya_FilePath,
                                                    Shrot_Sunischit = item2.Shrot_Sunischit,
                                                    Shrot_Sunischit_FilePath = item2.Shrot_Sunischit_FilePath,
                                                    Shrot_Sunischit_Rakam = item2.Shrot_Sunischit_Rakam,
                                                    SourceId = item2.SourceId,
                                                    Status = true,
                                                    IsApprove = false,
                                                    ParimanId = item2.ParimanId,
                                                    PrathamTrimasik = item2.PrathamTrimasik,
                                                    PrathamTrimasikAmt = item2.PrathamTrimasikAmt,
                                                    DosroTrimasik = item2.DosroTrimasik,
                                                    DosroTrimasikAmt = item2.DosroTrimasikAmt,
                                                    TesroTrimasik = item2.TesroTrimasik,
                                                    TesroTrimasikAmt = item2.TesroTrimasikAmt,
                                                    ChauthoTrimasik = item2.ChauthoTrimasik,
                                                    ChauthoTrimasikAmt = item2.ChauthoTrimasikAmt,
                                                    ParimanDetail = item2.ParimanDetail,

                                                    LMBISCode = item2.LMBISCode,
                                                    SamjhautaDehkiAsarMasantaKharcha = item2.SamjhautaDehkiAsarMasantaKharcha,
                                                    FYBudget = item2.FYBudget,
                                                    RunningFYEstKharcha = item2.RunningFYEstKharcha,
                                                    RunningFYComplition = item2.RunningFYComplition,
                                                    SirgitDayityo = item2.SirgitDayityo,
                                                    NextFYEstBudget = item2.NextFYEstBudget,
                                                    BhaubarsiyaShrotSunischitKramgat = item2.BhaubarsiyaShrotSunischitKramgat,
                                                    Kaifiyat = item2.Kaifiyat,
                                                    CreatedBy = user,
                                                    CreatedDate = DateTime.Now,
                                                    IsNotified = isNotified,
                                                };
                                                ent.PIU_PUDBC_Kramgat.Add(data1);
                                                i = ent.SaveChanges();
                                                if (i > 0)
                                                {
                                                    insertedDataCount++;
                                                }
                                            }
                                        }
                                    }
                                    if (item.karyaKaramlist.Count > 0)
                                    {
                                        foreach (var item3 in item.karyaKaramlist)
                                        {
                                            var existingData = ent.PIU_PUDBC_New_Karyakarm.Where(x => x.PIU_PUDBC_Id == existingValue.Id && x.Karyakaram.Trim() == item3.Karyakaram.Trim()).FirstOrDefault();
                                            if (existingData != null)
                                            {
                                               existingData.Id = item3.Id;
                                               existingData.FiscalYearId = item3.FiscalYearId;
                                               existingData.PIU_PUDBC_Id = existingValue.Id;
                                               existingData.BudgetUpaSirshakNo = item3.BudgetUpaSirshakNo;
                                               existingData.StateId = item3.StateId;
                                               existingData.DistrictId = item3.DistrictId;
                                               existingData.PalikaId = item3.PalikaId;
                                               existingData.WardNo = item3.WardNo;
                                               existingData.Nirwachan_Chhetra = item3.Nirwachan_Chhetra;
                                               existingData.YojanaName = item3.YojanaName;
                                               existingData.Karyakaram = item3.Karyakaram;
                                               existingData.Rakam = item3.Rakam;
                                               existingData.KarchaSirshak = item3.KarchaSirshak;
                                               existingData.Budget = item3.Budget;
                                               existingData.DRP_FilePath = item3.DRP_FilePath;
                                               existingData.DPR_FilePath = item3.DPR_FilePath;
                                               existingData.Nibedak_FilePath = item3.Nibedak_FilePath;
                                               existingData.SourceId = item3.SourceId;
                                               existingData.Status = true;
                                               existingData.IsApprove = false;
                                               existingData.ParimanId = item3.PrimanId;
                                               existingData.PrathamTrimasik = item3.PrathamTrimasik;
                                               existingData.PrathamTrimasikAmt = item3.PrathamTrimasikAmt;
                                               existingData.DosroTrimasik = item3.DosroTrimasik;
                                               existingData.DosroTrimasikAmt = item3.DosroTrimasikAmt;
                                               existingData.TesroTrimasik = item3.TesroTrimasik;
                                               existingData.TesroTrimasikAmt = item3.TesroTrimasikAmt;
                                               existingData.ChauthoTrimasik = item3.ChauthoTrimasik;
                                               existingData.ChauthoTrimasikAmt = item3.ChauthoTrimasikAmt;
                                               existingData.ParimanDetail = item3.ParimanDetail;
                                               existingData.LagatAmount = item3.LagatAmount;
                                               existingData.MultiYear = item3.MultiYear;
                                               existingData.CreatedBy = user;
                                               existingData.CreatedDate = DateTime.Now;
                                               existingData.IsNotified = isNotified;

                                                ent.Entry(existingData).State = EntityState.Modified;
                                                i = ent.SaveChanges();
                                                if (i > 0)
                                                {
                                                    insertedDataCount++;
                                                }
                                            }
                                            else
                                            {
                                                var data2 = new PIU_PUDBC_New_Karyakarm()
                                                {
                                                    Id = item3.Id,
                                                    FiscalYearId = item3.FiscalYearId,
                                                    PIU_PUDBC_Id = existingValue.Id,
                                                    BudgetUpaSirshakNo = item3.BudgetUpaSirshakNo,
                                                    StateId = item3.StateId,
                                                    DistrictId = item3.DistrictId,
                                                    PalikaId = item3.PalikaId,
                                                    WardNo = item3.WardNo,
                                                    Nirwachan_Chhetra = item3.Nirwachan_Chhetra,
                                                    YojanaName = item3.YojanaName,
                                                    Karyakaram = item3.Karyakaram,
                                                    Rakam = item3.Rakam,
                                                    KarchaSirshak = item3.KarchaSirshak,
                                                    Budget = item3.Budget,
                                                    DRP_FilePath = item3.DRP_FilePath,
                                                    DPR_FilePath = item3.DPR_FilePath,
                                                    Nibedak_FilePath = item3.Nibedak_FilePath,
                                                    SourceId = item3.SourceId,
                                                    Status = true,
                                                    IsApprove = false,
                                                    ParimanId = item3.PrimanId,
                                                    PrathamTrimasik = item3.PrathamTrimasik,
                                                    PrathamTrimasikAmt = item3.PrathamTrimasikAmt,
                                                    DosroTrimasik = item3.DosroTrimasik,
                                                    DosroTrimasikAmt = item3.DosroTrimasikAmt,
                                                    TesroTrimasik = item3.TesroTrimasik,
                                                    TesroTrimasikAmt = item3.TesroTrimasikAmt,
                                                    ChauthoTrimasik = item3.ChauthoTrimasik,
                                                    ChauthoTrimasikAmt = item3.ChauthoTrimasikAmt,
                                                    ParimanDetail = item3.ParimanDetail,
                                                    LagatAmount = item3.LagatAmount,
                                                    MultiYear = item3.MultiYear,
                                                    CreatedBy = user,
                                                    CreatedDate = DateTime.Now,
                                                    IsNotified = isNotified,
                                                };
                                                ent.PIU_PUDBC_New_Karyakarm.Add(data2);
                                                i = ent.SaveChanges();
                                                if (i > 0)
                                                {
                                                    insertedDataCount++;
                                                }
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    var data = new PIU_PUDBC()
                                    {
                                        Id = item.Id,
                                        BudgetAmount = item.BudgetAmount,
                                        FiscalYearId = item.FiscalYearRecordId,
                                        YojanaName = item.YojanaName,
                                        FilePath = item.FilePath,
                                        Status = true,
                                        KaryaKaramMag_Naya = item.KaryaKaramMag_Naya,
                                        KaryaKaramMag_Kramagat = item.KaryaKaramMag_Kramagat,
                                        NayaOrKramgat = item.NayaOrKramgat1,
                                        OfficeId = item.OfficeId,
                                        BudgetUpasirshakId = item.BudgetUpasirshakId,
                                        ChaluOrPunjigat = (item.ChaluOrPunjigat == 1) ? 1 : 2,
                                        CreatedBy = user,
                                        CreatedDate = DateTime.Now,
                                        IsNotified = isNotified,
                                    };
                                    ent.PIU_PUDBC.Add(data);
                                    i = ent.SaveChanges();
                                    id = data.Id;

                                    if (item.karmgatlist.Count > 0)
                                    {
                                        foreach (var item2 in item.karmgatlist)
                                        {
                                            var data1 = new PIU_PUDBC_Kramgat()
                                            {
                                                PIU_PUDC_Id = data.Id,
                                                SamjhautaRakam = item2.SamjhautaRakam,
                                                KarchaSirshark = item2.KarchaSirshark,
                                                KaryaKaram = item2.KaryaKaram,
                                                KharchaAmount = item2.KarchaAmount,
                                                Budget = item2.Budget,
                                                SamjhautaMiti = item2.SamjhautaMiti,
                                                SampannaMiti = item2.SampannaMiti,
                                                BahuBarsiya = item2.BahuBarsiya,
                                                BahuBarisya_Samjhauta_Rakam = item2.BahuBarisya_Samjhauta_Rakam,
                                                Bahubarsiya_Samjhauta_Miti = item2.Bahubarsiya_Samjhauta_Miti,
                                                BahuBarsiya_FilePath = item2.BahuBarsiya_FilePath,
                                                Shrot_Sunischit = item2.Shrot_Sunischit,
                                                Shrot_Sunischit_FilePath = item2.Shrot_Sunischit_FilePath,
                                                Shrot_Sunischit_Rakam = item2.Shrot_Sunischit_Rakam,
                                                SourceId = item2.SourceId,
                                                Status = true,
                                                IsApprove = false,
                                                ParimanId = item2.ParimanId,
                                                PrathamTrimasik = item2.PrathamTrimasik,
                                                PrathamTrimasikAmt = item2.PrathamTrimasikAmt,
                                                DosroTrimasik = item2.DosroTrimasik,
                                                DosroTrimasikAmt = item2.DosroTrimasikAmt,
                                                TesroTrimasik = item2.TesroTrimasik,
                                                TesroTrimasikAmt = item2.TesroTrimasikAmt,
                                                ChauthoTrimasik = item2.ChauthoTrimasik,
                                                ChauthoTrimasikAmt = item2.ChauthoTrimasikAmt,
                                                ParimanDetail = item2.ParimanDetail,

                                                LMBISCode = item2.LMBISCode,
                                                SamjhautaDehkiAsarMasantaKharcha = item2.SamjhautaDehkiAsarMasantaKharcha,
                                                FYBudget = item2.FYBudget,
                                                RunningFYEstKharcha = item2.RunningFYEstKharcha,
                                                RunningFYComplition = item2.RunningFYComplition,
                                                SirgitDayityo = item2.SirgitDayityo,
                                                NextFYEstBudget = item2.NextFYEstBudget,
                                                BhaubarsiyaShrotSunischitKramgat = item2.BhaubarsiyaShrotSunischitKramgat,
                                                Kaifiyat = item2.Kaifiyat,
                                                CreatedBy = user,
                                                CreatedDate = DateTime.Now,
                                                IsNotified = isNotified,
                                            };
                                            ent.PIU_PUDBC_Kramgat.Add(data1);
                                            i = ent.SaveChanges();
                                            if (i > 0)
                                            {
                                                insertedDataCount++;
                                            }
                                        }


                                    }
                                    if (item.karyaKaramlist.Count > 0)
                                    {
                                        foreach (var item3 in item.karyaKaramlist)
                                        {
                                            var data2 = new PIU_PUDBC_New_Karyakarm()
                                            {
                                                Id = item3.Id,
                                                FiscalYearId = item3.FiscalYearId,
                                                PIU_PUDBC_Id = data.Id,
                                                BudgetUpaSirshakNo = item3.BudgetUpaSirshakNo,
                                                StateId = item3.StateId,
                                                DistrictId = item3.DistrictId,
                                                PalikaId = item3.PalikaId,
                                                WardNo = item3.WardNo,
                                                Nirwachan_Chhetra = item3.Nirwachan_Chhetra,
                                                YojanaName = item3.YojanaName,
                                                Karyakaram = item3.Karyakaram,
                                                Rakam = item3.Rakam,
                                                KarchaSirshak = item3.KarchaSirshak,
                                                Budget = item3.Budget,
                                                DRP_FilePath = item3.DRP_FilePath,
                                                DPR_FilePath = item3.DPR_FilePath,
                                                Nibedak_FilePath = item3.Nibedak_FilePath,
                                                SourceId = item3.SourceId,
                                                Status = true,
                                                IsApprove = false,
                                                ParimanId = item3.PrimanId,
                                                PrathamTrimasik = item3.PrathamTrimasik,
                                                PrathamTrimasikAmt = item3.PrathamTrimasikAmt,
                                                DosroTrimasik = item3.DosroTrimasik,
                                                DosroTrimasikAmt = item3.DosroTrimasikAmt,
                                                TesroTrimasik = item3.TesroTrimasik,
                                                TesroTrimasikAmt = item3.TesroTrimasikAmt,
                                                ChauthoTrimasik = item3.ChauthoTrimasik,
                                                ChauthoTrimasikAmt = item3.ChauthoTrimasikAmt,
                                                ParimanDetail = item3.ParimanDetail,
                                                LagatAmount = item3.LagatAmount,
                                                MultiYear = item3.MultiYear,
                                                CreatedBy = user,
                                                CreatedDate = DateTime.Now,
                                                IsNotified = isNotified,
                                            };
                                            ent.PIU_PUDBC_New_Karyakarm.Add(data2);
                                            i = ent.SaveChanges();
                                            if (i > 0)
                                            {
                                                insertedDataCount++;
                                            }
                                        }
                                    }
                                }
                            }
                            transaction.Commit();
                        }
                        if (i > 0)
                        {
                            return insertedDataCount;
                        }
                        else { return 0; }
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        return 0;
                    }
                }

            }
        }
        public PIU_PUDBCViewModel AllKaryakaramList(PIU_PUDBCViewModel m)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data1 = new PIU_PUDBCViewModel();
                var data = ent.PIU_PUDBC.Select(x => new PIU_PUDBCViewModel()
                {
                    Id = x.Id,
                    BudgetAmount = x.BudgetAmount,
                    FiscalYearRecordId = x.FiscalYearId,
                    YojanaName = x.YojanaName,
                    FilePath = x.FilePath,
                    Status = x.Status,
                    OfficeId = x.OfficeId,
                    BudgetUpasirshakId = x.BudgetUpasirshakId,
                    KaryaKaramMag_Naya = x.KaryaKaramMag_Naya ?? true,
                    KaryaKaramMag_Kramagat = x.KaryaKaramMag_Kramagat ?? true,
                    ChaluOrPunjigat = x.ChaluOrPunjigat,
                    IsNotified = x.IsNotified,
                    BudgetUpaSirshakName = ent.BudgetUpasirshaks.Where(y => y.BudgetUpaSirshakId == x.BudgetUpasirshakId).Select(y => y.UpaSirshakName).FirstOrDefault(),
                    OfficeName = ent.OfficeSetups.Where(y => y.OfficeId == x.OfficeId).Select(y => y.OfficeName).FirstOrDefault(),


                }).ToList();
                return data1;
            }

        }

        //old 
        public PIU_PUDBCViewModel AllKaryakaramList_Old(PIU_PUDBCViewModel m)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data1 = new PIU_PUDBCViewModel();
                var data = ent.PIU_PUDBC.Select(x => new PIU_PUDBCViewModel()
                {
                    Id = x.Id,
                    BudgetAmount = x.BudgetAmount,
                    FiscalYearRecordId = x.FiscalYearId,
                    YojanaName = x.YojanaName,
                    FilePath = x.FilePath,
                    Status = x.Status,
                    OfficeId = x.OfficeId,
                    BudgetUpasirshakId = x.BudgetUpasirshakId,
                    KaryaKaramMag_Naya = x.KaryaKaramMag_Naya ?? true,
                    KaryaKaramMag_Kramagat = x.KaryaKaramMag_Kramagat ?? true,
                    ChaluOrPunjigat = x.ChaluOrPunjigat,
                    IsNotified= x.IsNotified,
                    BudgetUpaSirshakName = ent.BudgetUpasirshaks.Where(y => y.BudgetUpaSirshakId == x.BudgetUpasirshakId).Select(y => y.UpaSirshakName).FirstOrDefault(),
                    OfficeName = ent.OfficeSetups.Where(y => y.OfficeId == x.OfficeId).Select(y => y.OfficeName).FirstOrDefault(),

                    
                }).ToList();

                if (m.BUId > 0 &&  m.OId>0 && m.CorP>0)
                {
                    data1 = data.Where(x=>x.BudgetUpasirshakId== m.BUId && x.OfficeId==m.OId && x.ChaluOrPunjigat==m.CorP).FirstOrDefault();
                }
               
                if (m.NOrK > 0)
                {
                    if (m.NOrK == 1 && data1!=null)
                    {
                        data1.karyaKaramlist = ent.PIU_PUDBC_New_Karyakarm.Where(z => z.PIU_PUDBC_Id == data1.Id)
                    .Select(z => new PIU_PUDBC_New_KaryakaramViewModel()
                    {
                        Id = z.Id,
                        FiscalYearId = z.FiscalYearId,
                        PIU_PUDBC_Id = z.PIU_PUDBC_Id,
                        BudgetUpaSirshakNo = z.BudgetUpaSirshakNo,
                        StateId = z.StateId,
                        DistrictId = z.DistrictId,
                        PalikaId = z.PalikaId,
                        WardNo = z.WardNo,
                        Nirwachan_Chhetra = z.Nirwachan_Chhetra,
                        YojanaName = z.YojanaName,
                        Karyakaram = z.Karyakaram,
                        Rakam = z.Rakam,
                        KarchaSirshak = z.KarchaSirshak,
                        Budget = z.Budget,
                        DRP_FilePath = z.DRP_FilePath,
                        DPR_FilePath = z.DPR_FilePath,
                        SourceId = z.SourceId,
                        Status = z.Status,
                        Nibedak_FilePath = z.Nibedak_FilePath,

                        IsApprove = z.IsApprove,
                        ParimanId = z.ParimanId,
                        ChauthoTrimasik = z.ChauthoTrimasik,
                        ChauthoTrimasikAmt = z.ChauthoTrimasikAmt,
                        DosroTrimasik = z.DosroTrimasik,
                        DosroTrimasikAmt = z.DosroTrimasikAmt,
                        PrathamTrimasik = z.PrathamTrimasik,
                        PrathamTrimasikAmt = z.PrathamTrimasikAmt,
                        TesroTrimasik = z.TesroTrimasik,
                        TesroTrimasikAmt = z.TesroTrimasikAmt,
                        ParimanDetail = z.ParimanDetail,
                        IsNotified= z.IsNotified,
                    }).ToList();
                    }
                    if(m.NOrK == 2 && data1 != null)
                    {
                        data1.karmgatlist = ent.PIU_PUDBC_Kramgat.Where(y => y.PIU_PUDC_Id == data1.Id)
                    .Select(y => new PIU_PUDBC_KramgatViewModel()
                    {
                        Id = y.Id,
                        PIU_PUDC_Id = y.PIU_PUDC_Id,
                        SamjhautaRakam = y.SamjhautaRakam,
                        KaryaKaram = y.KaryaKaram,
                        KarchaSirshark = y.KarchaSirshark,
                        SamjhautaMiti = y.SamjhautaMiti,
                        SampannaMiti = y.SampannaMiti,
                        BahuBarsiya = y.BahuBarsiya ?? true,
                        BahuBarisya_Samjhauta_Rakam = y.BahuBarisya_Samjhauta_Rakam,
                        Bahubarsiya_Samjhauta_Miti = y.Bahubarsiya_Samjhauta_Miti,
                        BahuBarsiya_FilePath = y.BahuBarsiya_FilePath,
                        Shrot_Sunischit = y.Shrot_Sunischit ?? true,
                        Shrot_Sunischit_FilePath = y.Shrot_Sunischit_FilePath,
                        Shrot_Sunischit_Rakam = y.Shrot_Sunischit_Rakam,
                        Status = y.Status,
                        IsApprove = y.IsApprove,
                        ParimanId = y.ParimanId,
                        ChauthoTrimasik = y.ChauthoTrimasik,
                        ChauthoTrimasikAmt = y.ChauthoTrimasikAmt,
                        TesroTrimasik = y.TesroTrimasik,
                        TesroTrimasikAmt = y.DosroTrimasikAmt,
                        DosroTrimasik = y.DosroTrimasik,
                        DosroTrimasikAmt = y.DosroTrimasikAmt,
                        PrathamTrimasik = y.PrathamTrimasik,
                        PrathamTrimasikAmt = y.PrathamTrimasikAmt,
                        ParimanDetail = y.ParimanDetail,
                        SourceId = y.SourceId,
                        NibedakFilePath = y.NibedakFilePath,
                        LMBISCode = y.LMBISCode,
                        SamjhautaDehkiAsarMasantaKharcha = y.SamjhautaDehkiAsarMasantaKharcha,
                        FYBudget = y.FYBudget,
                        RunningFYEstKharcha = y.RunningFYEstKharcha,
                        RunningFYComplition = y.RunningFYComplition,
                        SirgitDayityo = y.SirgitDayityo,
                        NextFYEstBudget = y.NextFYEstBudget,
                        BhaubarsiyaShrotSunischitKramgat = y.BhaubarsiyaShrotSunischitKramgat,
                        Kaifiyat = y.Kaifiyat,
                        Budget = y.Budget,
                        IsNotified= y.IsNotified,
                    }).ToList();
                    }
                }
                return data1;
            }

        }

        public PIU_PUDBCReportByBUIDViewModel GetAllKaryakaramByBUID(PIU_PUDBCViewModel m)
        {
            PIU_PUDBCReportByBUIDViewModel m1 = new PIU_PUDBCReportByBUIDViewModel();
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = (from p in ent.PIU_PUDBC
                            join n in ent.PIU_PUDBC_New_Karyakarm on p.Id equals n.PIU_PUDBC_Id into nw
                            from naya in nw.DefaultIfEmpty()
                            join k in ent.PIU_PUDBC_Kramgat on p.Id equals k.PIU_PUDC_Id into kram
                            from kramgat in kram.DefaultIfEmpty()
                            select new PIU_PUDBCReportByBUIDViewModel()
                            {
                                Id = p.Id,
                                BudgetUpasirshakId = p.BudgetUpasirshakId,
                                BudgetUpaSirshakName = ent.BudgetUpasirshaks.Where(x => x.BudgetUpaSirshakId == p.BudgetUpasirshakId).Select(x => x.UpaSirshakName).FirstOrDefault(),
                                FiscalYearRecordId = p.FiscalYearId,
                                FiscalYear = ent.FiscalYearRecords.Where(x => x.FiscalYearRecordId == p.FiscalYearId).Select(x => x.Title).FirstOrDefault(),
                                OfficeId = p.OfficeId,
                                OfficeName = ent.OfficeSetups.Where(x => x.OfficeId == p.OfficeId).Select(x => x.OfficeName).FirstOrDefault(),
                                ChaluOrPunjigat = p.ChaluOrPunjigat,
                                KaryaKaram = naya.Karyakaram,
                                Budget = naya.Budget,
                                KarchaSirshark = naya.KarchaSirshak,

                                KaryaKaram1 = kramgat.KaryaKaram,
                                Budget1 = kramgat.Budget,
                                KarchaSirshark1 = kramgat.KarchaSirshark,
                                LMBISCode1 = kramgat.LMBISCode,
                            }).Where(y => y.BudgetUpasirshakId == m.BUId).ToList();
                if (m.BUId > 0)
                {
                    m1.list = data.Where(x => x.BudgetUpasirshakId == m.BUId).ToList();
                }
                if (m.OId > 0)
                {
                    m1.list = m1.list.Where(x => x.OfficeId == m.BUId).ToList();
                }
                return m1;
            }              
        }
    }
}