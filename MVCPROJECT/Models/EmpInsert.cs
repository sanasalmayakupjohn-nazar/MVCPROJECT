using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVCPROJECT.Models
{
    public class EmpInsert
    {

        [Required(ErrorMessage = "Enter the name")]
        public string ename { set; get; }

        [Required(ErrorMessage = "Enter the address")]
        public string eaddress { set; get; }

        [RegularExpression(@"^(\d{10})$", ErrorMessage = "Enter valid Number")]
        public string ephone { set; get; }

        [Required(ErrorMessage = "Select Gender")]
        public string egender { get; set; }

        [Required(ErrorMessage = "Enter Skills ")]
        public string eskills { set; get; }

        [Required(ErrorMessage = "Enter Education Details ")]
        public string eedudet { set; get; }

        [Range(0, 35, ErrorMessage = "Enter Experience in Years ")]
        public int exp { set; get; }

        [Required(ErrorMessage = "Enter the valid emailid")]
        public string eemail { set; get; }
        public string ephoto { set; get; }
        public string uname { set; get; }
        public string pwd { set; get; }

        [Compare("pwd", ErrorMessage = "Password Mismatch")]
        public string cpwd { set; get; }
        public string emsg { set; get; }

    }
}