using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVCPROJECT.Models
{
    public class CompInsert
    {
        [Required(ErrorMessage = "Enter the Company's name")]
        public string coname { set; get; }

        [Required(ErrorMessage = "Enter the Company Location")]
        public string colocation { set; get; }

        [Required(ErrorMessage = "Enter the Phone Number")]
        [RegularExpression(@"^(\d{10})$", ErrorMessage = "Enter valid Number")]
        public string cophone { set; get; }

        [Required(ErrorMessage = "Enter valid emailid")]
        public string coemail { set; get; }
        [Required(ErrorMessage = "Enter Company's webaddress")]
        public string cowebadd { set; get; }
        public string uname { set; get; }
        public string pwd { set; get; }

        [Compare("pwd", ErrorMessage = "Password Mismatch")]
        public string cpwd { set; get; }
        public string comsg { set; get; }

    }
}
