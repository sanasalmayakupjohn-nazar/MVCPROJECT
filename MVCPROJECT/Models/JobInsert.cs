using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVCPROJECT.Models
{
    public class JobInsert
    {
        [Required(ErrorMessage = "Enter Job Title")]
        public string JTitle { get; set; }
        [Required(ErrorMessage = "Enter Job Description")]
        public string JDesc { get; set; }
        [Required(ErrorMessage = "Enter Skills")]
        public string JSkills { get; set; }
        [Required(ErrorMessage = "Enter Job Location")]
        public string JLocation { get; set; }
        [Required(ErrorMessage = "Enter Experience if any in years")]
        public int JExperience { get; set; }
        [Required(ErrorMessage = "Enter Duration")]
        public DateTime JEnd_Date { get; set; }
        [Required(ErrorMessage = "Enter Status")]
        public string JStatus { get; set; }
        [Required(ErrorMessage = "Enter Salary")]
        public string JSalary { get; set; }
        public string Jobmsg { set; get; }
    }
}