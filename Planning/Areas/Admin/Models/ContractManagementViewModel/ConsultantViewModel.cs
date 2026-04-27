using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Xml.Linq;

namespace Planning.Areas.Admin.Models.ContractManagementViewModel
{
    public class ConsultantViewModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "बोलपत्र दाता")]
        public string Name { get; set; } 
        [Display(Name = "Consultant")]
        public string NameEng { get; set; }
        [RegularExpression("^\\d{10}$", ErrorMessage = "Phone Number Must be 10 Numbers")]
        [Display(Name = "सम्पर्क नम्बर")]
        public string ContactNumber { get; set; }
        [Display(Name = "ई-मेल")]
        public string Email { get; set; }
        [Display(Name = "मुख्य व्यक्तिको नाम")]
        public string MainPerson { get; set; }
        [Display(Name = "मुख्य व्यक्तिको सम्पर्क नम्बर")]
        public string MainPersonPhoneNumber { get; set; }
        [Display(Name = "मुख्य व्यक्तिको ई-मेल")]
        public string MainPersonEmail { get; set; }
        [Display(Name = "ठेगाना")]
        public string Address { get; set; }
        [Display(Name = "स्थायी लेखा नम्बर")]
        public string Office_Pan_Number { get; set; }
        [Display(Name = "कम्पनी दर्ता नम्बर")]
        public string Registration_Number { get; set; }
        [Display(Name = "कम्पनी दर्ता मिति")]
        public string Registration_Date { get; set; }
        [Display(Name = "कार्यालयको फोन नम्बर")]
        public string Office_Phone { get; set; }
        [Display(Name = "VAT समाप्त हुने मिति")]
        public string VatEndDate { get; set; }
        [Display(Name = "इजाजत नम्बर")]
        public string EjajatNumber { get; set; }
        [Display(Name = "इजाजत वर्ग")]
        public string EjajatType { get; set; }
        public int? StateId { get; set; }
        public int? DistrictId { get; set; }
        public int? PalikaId { get; set; }
        public List<ConsultantViewModel> ConsultantList { get; set; } = new List<ConsultantViewModel>();
        public List<JointVentureViewModel> JointVentureList { get; set; } = new List<JointVentureViewModel>();
    
        public PaginationViewModel Pager
        {
            get
            {
                if (this.pager != null)
                    return this.pager;
                else
                {
                    this.pager = new PaginationViewModel();
                    return this.pager;
                }
            }
        }
        private PaginationViewModel pager { get; set; }

    }


    public class JointVentureViewModel
    {
        public int Id { get; set; }
        public int? ConsultantId { get; set; }

        [Required]
        [Display(Name = "बोलपत्र दाता")]
        public string Name { get; set; }
        [Display(Name = "Consultant")]
        public string NameEng { get; set; }
        [Display(Name = "सम्पर्क नम्बर")]
        public string ContactNumber { get; set; }
        [Display(Name = "ई-मेल")]
        public string Email { get; set; }
        [Display(Name = "मुख्य व्यक्तिको नाम")]
        public string MainPerson { get; set; }
        [Display(Name = "मुख्य व्यक्तिको सम्पर्क नम्बर")]
        public string MainPersonPhoneNumber { get; set; }
        [Display(Name = "मुख्य व्यक्तिको ई-मेल")]
        public string MainPersonEmail { get; set; }
        [Display(Name = "ठेगाना")]
        public string Address { get; set; }
        [Display(Name = "स्थायी लेखा नम्बर")]
        public string Office_Pan_Number { get; set; }
        [Display(Name = "कम्पनी दर्ता नम्बर")]
        public string Registration_Number { get; set; }
        [Display(Name = "कम्पनी दर्ता मिति")]
        public string Registration_Date { get; set; }
        [Display(Name = "कार्यालयको फोन नम्बर")]
        public string Office_Phone { get; set; }
        [Display(Name = "VAT समाप्त हुने मिति")]
        public string VatEndDate { get; set; }
        [Display(Name = "इजाजत नम्बर")]
        public string EjajatNumber { get; set; }
        [Display(Name = "इजाजत वर्ग")]
        public string EjajatType { get; set; }
        public int? StateId { get; set; }
        public int? DistrictId { get; set; }
        public int? PalikaId { get; set; }
        public string  Bhar { get; set; }
        public List<JointVentureViewModel> JointVentureList { get; set; } = new List<JointVentureViewModel>();

    }

}