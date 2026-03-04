using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MVCPROJECT.Models
{
    public class Jobviewcls
    {
        public int JobId { get; set; }
        public int CompanyId { get; set; }
        public string JobTitle { get; set; }
        public string JobDesc { get; set; }
        public string JobSkills { get; set; }
        public string JobLocation { get; set; }
        public int JobExperience { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
        public string Salary { get; set; }
    }
}