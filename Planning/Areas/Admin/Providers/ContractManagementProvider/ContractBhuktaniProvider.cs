using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Web;
using Microsoft.Ajax.Utilities;
using Planning.Areas.Admin.Models.ContractManagementViewModel;
using Planning.Planning.Entities;


namespace Planning.Areas.Admin.Providers.ContractManagementProvider
{
    public class ContractBhuktaniProvider
    {
        public List<ContractBhuktaniViewModel> GetBhuktaniListByContract(int contractId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.ContractBhuktanis.Where(x => x.ContractId == contractId)
                    .Select(x => new ContractBhuktaniViewModel()
                    {
                        Id = x.Id,
                        ContractId = x.ContractId,
                        FiscalYearId = x.FiscalYearId,
                        PaymentTypeId = x.PaymentTypeId,
                        ContractAmt = x.ContractAmt,
                        BhuktaniAmount = x.BhuktaniAmount,
                        BhuktaniDate = x.BhuktaniDate,
                        PrabidhikDetailsAmount = x.PrabidhikDetailsAmount,
                        RunningBill = x.RunningBill,
                        ContractName = x.Contract.YojanaSetup.YojanaNameNepali,
                        FiscalYearName = x.FiscalYearRecord.Title,
                        PaymentTypeName = x.Payment_Type_Setup.Payment_Type_Name_Nepali,
                        RunningBillPs = x.RunningBillPs,
                        PsAmount = x.PsAmount,
                        VAT = x.VAT,
                        PaskiAmount = x.PaskiAmount,
                        PrabidhikDetailsMiti = x.PrabidhikDetailsMiti,
                        PrabidhikDetailsMitiEng = x.PrabidhikDetailsMitiEng,
                        KaryDiyekoAmount = x.KaryDiyekoAmount,
                        YojanaMulykanDate = x.YojanaMulykanDate,
                        YojanaMulykanDateEng = x.YojanaMulykanDateEng,
                        DharutiAmount = x.DharutiAmount,
                        GoshwaraVoucherNo = x.GoshwaraVoucherNo,
                        BillNo = x.BillNo,
                        BhuktaniTaxList = ent.BhuktaniTaxDeductions.Where(z => z.ContractBhuktaniId == x.Id)
                        .Select(z => new BhuktaniTaxDeductionViewModel()
                        {
                            Id = z.Id,
                            ContractBhuktaniId = z.ContractBhuktaniId,
                            KarkatiId = z.KarkatiId,
                            Amount = z.Amount,
                            KarkatiName = z.Karkati.tax_name
                        }).ToList(),
                    }).ToList();

                return data;
            }
        }
        public List<ContractBhuktaniViewModel> GetBhuktaniList()
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.ContractBhuktanis
                    .Select(x => new ContractBhuktaniViewModel()
                    {
                        Id = x.Id,
                        ContractId = x.ContractId,
                        FiscalYearId = x.FiscalYearId,
                        PaymentTypeId = x.PaymentTypeId,
                        ContractAmt = x.ContractAmt,
                        BhuktaniAmount = x.BhuktaniAmount,
                        BhuktaniDate = x.BhuktaniDate,
                        PrabidhikDetailsAmount = x.PrabidhikDetailsAmount,
                        RunningBill = x.RunningBill,
                        ContractName = x.Contract.YojanaSetup.YojanaNameNepali,
                        FiscalYearName = x.FiscalYearRecord.Title,
                        PaymentTypeName = x.Payment_Type_Setup.Payment_Type_Name_Nepali,
                        KaryDiyekoAmount = x.KaryDiyekoAmount,
                        YojanaMulykanDate = x.YojanaMulykanDate,
                        YojanaMulykanDateEng = x.YojanaMulykanDateEng,
                        DharutiAmount = x.DharutiAmount,
                        GoshwaraVoucherNo = x.GoshwaraVoucherNo,
                        BillNo = x.BillNo,
                        BhuktaniTaxList = ent.BhuktaniTaxDeductions.Where(z => z.ContractBhuktaniId == x.Id)
                        .Select(z => new BhuktaniTaxDeductionViewModel()
                        {
                            Id = z.Id,
                            ContractBhuktaniId = z.ContractBhuktaniId,
                            KarkatiId = z.KarkatiId,
                            Amount = z.Amount,
                            KarkatiName = z.Karkati.tax_name
                        }).ToList(),
                    }).ToList();

                return data;
            }
        }
        public ContractBhuktaniViewModel GetBhuktaniId(int id, int contractId)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var data = ent.ContractBhuktanis.Where(x => x.Id == id)
                    .Select(x => new ContractBhuktaniViewModel()
                    {
                        Id = x.Id,
                        ContractId = x.ContractId,
                        FiscalYearId = x.FiscalYearId,
                        PaymentTypeId = x.PaymentTypeId,
                        ContractAmt = x.ContractAmt,
                        BhuktaniAmount = x.BhuktaniAmount,
                        BhuktaniDate = x.BhuktaniDate,
                        PrabidhikDetailsAmount = x.PrabidhikDetailsAmount,
                        RunningBill = x.RunningBill,
                        ContractName = x.Contract.YojanaSetup.YojanaNameNepali,
                        FiscalYearName = x.FiscalYearRecord.Title,
                        PaymentTypeName = x.Payment_Type_Setup.Payment_Type_Name_Nepali,
                        RunningBillPs = x.RunningBillPs,
                        PsAmount = x.PsAmount,
                        VAT = x.VAT,
                        PaskiAmount = x.PaskiAmount,
                        PrabidhikDetailsMiti = x.PrabidhikDetailsMiti,
                        PrabidhikDetailsMitiEng = x.PrabidhikDetailsMitiEng,
                        KaryDiyekoAmount = x.KaryDiyekoAmount,
                        YojanaMulykanDate = x.YojanaMulykanDate,
                        YojanaMulykanDateEng = x.YojanaMulykanDateEng,
                        DharutiAmount = x.DharutiAmount,
                        GoshwaraVoucherNo = x.GoshwaraVoucherNo,
                        BillNo = x.BillNo,
                        BhuktaniTaxList = ent.BhuktaniTaxDeductions.Where(z => z.ContractBhuktaniId == x.Id)
                        .Select(z => new BhuktaniTaxDeductionViewModel()
                        {
                            Id = z.Id,
                            ContractBhuktaniId = z.ContractBhuktaniId,
                            KarkatiId = z.KarkatiId,
                            Amount = z.Amount,
                            KarkatiName = z.Karkati.tax_name
                        }).ToList(),
                    }).FirstOrDefault();

                if (data == null)
                {
                    var contract = ent.Contracts.FirstOrDefault(x => x.Id == contractId);
                    data = new ContractBhuktaniViewModel() { ContractId = contractId, };
                    if (contract != null)
                    {
						data.PsAmount = contract.PsAmount;
						data.ContractVAT = contract.VAT;
						data.ContractAmt = Convert.ToDecimal(contract.ContractAmt);
						data.KaryDiyekoAmount = (Convert.ToDecimal(data.ContractAmt) + Convert.ToDecimal(data.ContractVAT) + Convert.ToDecimal(data.PsAmount)).ToString();
					}
				}

                return data;
            }
        }
        public bool InsertUpdate(ContractBhuktaniViewModel model)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var i = 0;
                var data = ent.ContractBhuktanis.FirstOrDefault(x => x.Id == model.Id);
                if (data != null)
                {
                    data.ContractId = model.ContractId;
                    data.FiscalYearId = model.FiscalYearId;
                    data.PaymentTypeId = model.PaymentTypeId;
                    data.ContractAmt = model.ContractAmt;
                    data.BhuktaniAmount = model.BhuktaniAmount;
                    data.BhuktaniDate = model.BhuktaniDate;
                    data.PrabidhikDetailsAmount = model.PrabidhikDetailsAmount;
                    data.RunningBill = model.RunningBill;
                    data.RunningBillPs = model.RunningBillPs;
                    data.PsAmount = model.PsAmount;
                    data.VAT = model.VAT;
                    data.PaskiAmount = model.PaskiAmount;
                    data.PrabidhikDetailsMiti = model.PrabidhikDetailsMiti;
                    data.PrabidhikDetailsMitiEng = model.PrabidhikDetailsMitiEng;
                    data.KaryDiyekoAmount = model.KaryDiyekoAmount;
                    data.YojanaMulykanDate = model.YojanaMulykanDate;
                    data.YojanaMulykanDateEng = model.YojanaMulykanDateEng;
                    data.DharutiAmount = model.DharutiAmount;
                    data.GoshwaraVoucherNo = model.GoshwaraVoucherNo;
                    data.BillNo = model.BillNo;

                    ent.Entry(data).State = EntityState.Modified;

                    if (model.BhuktaniTaxList.Count > 0)
                    {
                        foreach (var item in model.BhuktaniTaxList)
                        {
                            var tax = ent.BhuktaniTaxDeductions.FirstOrDefault(x => x.Id == item.Id && x.ContractBhuktaniId == data.Id);
                            if (tax != null)
                            {
                                tax.KarkatiId = item.KarkatiId;
                                tax.Amount = item.Amount;

                                ent.Entry(tax).State = EntityState.Modified;
                            }
                            else
                            {
                                tax = new BhuktaniTaxDeduction()
                                {
                                    ContractBhuktaniId = data.Id,
                                    KarkatiId = item.KarkatiId,
                                    Amount = item.Amount,
                                };
                                ent.BhuktaniTaxDeductions.Add(tax);
                            }
                        }
                    }
                }
                else
                {
                    data = new ContractBhuktani()
                    {
                        ContractId = model.ContractId,
                        FiscalYearId = model.FiscalYearId,
                        PaymentTypeId = model.PaymentTypeId,
                        ContractAmt = model.ContractAmt,
                        BhuktaniAmount = model.BhuktaniAmount,
                        BhuktaniDate = model.BhuktaniDate,
                        PrabidhikDetailsAmount = model.PrabidhikDetailsAmount,
                        RunningBill = model.RunningBill,
                        RunningBillPs = model.RunningBillPs,
                        PsAmount = model.PsAmount,
                        VAT = model.VAT,
                        PaskiAmount = model.PaskiAmount,
                        PrabidhikDetailsMiti = model.PrabidhikDetailsMiti,
                        PrabidhikDetailsMitiEng = model.PrabidhikDetailsMitiEng,
                        KaryDiyekoAmount = model.KaryDiyekoAmount,
                        YojanaMulykanDate = model.YojanaMulykanDate,
                        YojanaMulykanDateEng = model.YojanaMulykanDateEng,
                        DharutiAmount = model.DharutiAmount,
                        GoshwaraVoucherNo = model.GoshwaraVoucherNo,
                        BillNo = model.BillNo,
                    };
                    ent.ContractBhuktanis.Add(data);

                    if (model.BhuktaniTaxList.Count > 0)
                    {
                        foreach (var item in model.BhuktaniTaxList)
                        {
                            var tax = new BhuktaniTaxDeduction()
                            {
                                ContractBhuktaniId = data.Id,
                                KarkatiId = item.KarkatiId,
                                Amount = item.Amount,
                            };
                            ent.BhuktaniTaxDeductions.Add(tax);
                        }
                    }
                }
                i = ent.SaveChanges();

                return i > 0;
            }
        }


        public string GetKarkatiValueById(int id)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                return ent.Karkatis.Where(x => x.Karkati_tax_Id == id).Select(x => x.tax_percentage).FirstOrDefault();
            }
        }



        //public bool Delete(int id)
        //{
        //    using (PLANNINGEntities ent = new PLANNINGEntities())
        //    {

        //        var data = ent.ContractBhuktanis.Where(x => x.Contract_Bhuktani_Id == id).SingleOrDefault();
        //        var i = 0;
        //        if (data != null)
        //        {
        //            data.Status = false;
        //            ent.Entry(data).State = EntityState.Modified;
        //            i = ent.SaveChanges();
        //        }
        //        if (i > 0)
        //        {
        //            return true;
        //        }
        //        else
        //        {
        //            return false;
        //        }
        //    }
        //}
    }
}


