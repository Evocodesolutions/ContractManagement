using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using Planning.Areas.Admin.Models.ContractManagementViewModel;
using Planning.Planning.Entities;
using Planning.Utility;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Diagnostics.Contracts;
using System.Drawing.Printing;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI.WebControls;

namespace Planning.Areas.Admin.Providers.ContractManagementProvider
{
    public class SmsEmailProvider
    {
        ContractProvider pro = new ContractProvider();
        private string mailSubject = "YRM-Contract Alert";

        public void SmsEmail()
        {
            SendMailAndSms();
        }

        // New pattern
        private void SendMailAndSms()
        {
            try
            {
                var listOfSendMail = new List<CheckSendSmsAndMailModel>()
                {
                    new CheckSendSmsAndMailModel() { BeforeDays = 30, BeforeDaysInNepali = "३०"},
                    new CheckSendSmsAndMailModel() { BeforeDays = 15, BeforeDaysInNepali = "१५" },
                    new CheckSendSmsAndMailModel() { BeforeDays = 7, BeforeDaysInNepali = "७" },
                };
                foreach (var mail in listOfSendMail)
                {
                    ContractCheckAndSend(mail);
                }
            }
            catch (Exception) { }
        }

        private void ContractCheckAndSend(CheckSendSmsAndMailModel model)
        {
            try
            {
                var checkBeforeDate = DateTime.Today.AddDays(-model.BeforeDays);
                var contractIds = new List<int>();
                using (PLANNINGEntities ent = new PLANNINGEntities())
                {
                    #region Contract or Yojana
                    contractIds = ent.ContractThapDates.Where(x => x.ThapDateEng == checkBeforeDate && x.MailDays != model.BeforeDays).Select(x => x.ContractId).ToList() ?? new List<int>();
                    var extra = ent.Contracts.Where(x => !ent.ContractThapDates.Any(c => c.ContractId == x.Id) && x.ProjectEndDateEng == checkBeforeDate && x.MailDays != model.BeforeDays).Select(x => x.Id).ToList();
                    if (extra.Any())
                        contractIds.AddRange(extra);
                    if (contractIds.Any())
                    {
                        foreach (var contractId in contractIds)
                        {
                            var contract = ent.Contracts.Where(x => x.Id == contractId).FirstOrDefault();
                            var yojanaName = ent.YojanaSetups.Where(x => x.Yojana_Id == contract.ProjectId).Select(x => x.YojanaNameNepali).FirstOrDefault();
                            var msg = $"ठेक्का न. {contract.ThekkaNumber} को {yojanaName} को सम्झौता, को म्याद समाप्त हुन {model.BeforeDaysInNepali} दिन बाँकी रहेकोले नियम अनुसार पत्र चार गर्नुहोला । धन्यवाद!";
                            foreach (var item in ent.ContractConsultants.Where(x => x.ContractId == contractId).Select(x => x.Consultant).ToList())
                            {
                                var res = CommonUtility.SendEmail(item.MainPersonEmail, mailSubject, msg);
                                var phone = Sms.SendSMS(item.MainPersonPhoneNumber, msg);
                            }
                            SentAllAdminMailAndMsg(msg);
                        }
                        //---------- Update MailDays
                        foreach (var item in ent.ContractThapDates.Where(x => x.ThapDateEng == checkBeforeDate.Date && x.MailDays != model.BeforeDays).ToList())
                        {
                            item.MailDays = model.BeforeDays;

                            ent.Entry(item).State = EntityState.Modified;
                            ent.SaveChanges();
                        }
                        foreach (var item in ent.Contracts.Where(x => !ent.ContractThapDates.Any(c => c.ContractId == x.Id) && x.ProjectEndDateEng == checkBeforeDate && x.MailDays != model.BeforeDays).ToList())
                        {
                            item.MailDays = model.BeforeDays;

                            ent.Entry(item).State = EntityState.Modified;
                            ent.SaveChanges();
                        }
                    }
                    #endregion

                    #region बैंक ग्यारेन्टी 
                    if (!ent.BankGuarantees.Any(x => x.EmailDays != model.BeforeDays && x.ToDateEng == checkBeforeDate))
                        return;

                    foreach (var item in ent.BankGuarantees.Where(x => x.EmailDays != model.BeforeDays && x.ToDateEng == checkBeforeDate).ToList())
                    {
                        var contract = ent.Contracts.Where(x => x.ProjectId == item.YojanaId).FirstOrDefault();
                        var yojanaName = ent.YojanaSetups.Where(x => x.Yojana_Id == contract.ProjectId).Select(x => x.YojanaNameNepali).FirstOrDefault();
                        string bgTypeName = ent.BgTypes.Where(x=> x.Id == item.BGType).Select(x=> x.BankGuaranteeType).FirstOrDefault();
                        var msg = $"ठेक्का न. {contract.ThekkaNumber} को {yojanaName} को {bgTypeName}, को म्याद समाप्त हुन {model.BeforeDaysInNepali} दिन बाँकी रहेकोले नियम अनुसार पत्र चार गर्नुहोला । धन्यवाद!";
                        foreach (var consultant in ent.ContractConsultants.Where(x => x.ContractId == contract.Id).Select(x => x.Consultant).ToList())
                        {
                            var res = CommonUtility.SendEmail(consultant.MainPersonEmail, mailSubject, msg);
                            var phone = Sms.SendSMS(consultant.MainPersonPhoneNumber, msg);
                        }
                        SentAllAdminMailAndMsg(msg);

                        //---------- Update EmailDays
                        item.EmailDays = model.BeforeDays;
                        ent.Entry(item).State = EntityState.Modified;
                        ent.SaveChanges();
                    }
                    #endregion
                }
            }
            catch (Exception ex) { }
        }

        private void SentAllAdminMailAndMsg(string msg)
        {
            using (PLANNINGEntities ent = new PLANNINGEntities())
            {
                var allAdmins = ent.sp_GetAllAdmins().Select(x=> x).ToList();
                foreach (var admin in allAdmins)
                {
                    var info = ent.UserExtraInfoes.Where(x=> x.Email == admin).FirstOrDefault();
                    if (info != null)
                    {
                        var res = CommonUtility.SendEmail(admin, mailSubject, msg);
                        var phone = Sms.SendSMS(info.PhoneNo, msg);
                    }
                }
            }
        }

        public class CheckSendSmsAndMailModel
        {
            public int BeforeDays { get; set; }
            public string BeforeDaysInNepali { get; set; }
        }
    }
}