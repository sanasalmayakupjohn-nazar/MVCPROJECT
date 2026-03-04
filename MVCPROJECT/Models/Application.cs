using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVCPROJECT.Models
{
    public class Application
    {
        public int Applcn_Id { get; set; }

        public int UserId { get; set; }

        public int JbId { get; set; }

        [Required(ErrorMessage = "Please upload your resume")]
        public string Resume { get; set; }

        public string Applcn_Status { get; set; }

        public DateTime Date { get; set; }

        public string CompanyName { get; set; }

        public string JobTitle { get; set; }

        public string JobDesc { get; set; }

        public string JobLocation { get; set; }

        public string appmsg { get; set; }
        public string successmsg { get; set; }   
        public bool alreadyApplied { get; set; }
    }
}