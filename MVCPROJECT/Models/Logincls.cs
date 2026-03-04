using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVCPROJECT.Models
{
    public class Logincls
    {
        [Required(ErrorMessage = "Enter valid UserName")]
        public string Username { set; get; }

        [Required(ErrorMessage = "Enter password")]
        public string Password { set; get; }
        public string Logtype { set; get; }
        public string lmsg { set; get; }
    }
}