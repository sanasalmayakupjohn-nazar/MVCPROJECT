using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCPROJECT.Models;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace MVCPROJECT.Controllers
{
    public class LoginController : Controller
    {
        MVCPROJECTEntities dbobj = new MVCPROJECTEntities();
        // GET: Login
        public ActionResult Login_Pageload()
        {
            return View();
        }
        public ActionResult Emp_Home(string JobTitle, string Skills, string Location, int? Experience)
        {
            var joblist = dbobj.sp_jobsearchlike(JobTitle, Skills, Location, Experience).ToList();

            List<Jobviewcls> jobs = new List<Jobviewcls>();

            foreach (var item in joblist)
            {
                Jobviewcls obj = new Jobviewcls();

                obj.JobId = item.Job_Id;
                obj.CompanyId = item.C_Id;
                obj.JobTitle = item.Job_Title;
                obj.JobDesc = item.Job_Desc;
                obj.JobSkills = item.Job_Skills;
                obj.JobLocation = item.Job_Location;
                obj.JobExperience = item.Job_Expe;
                obj.EndDate = item.End_Date.Date;
                obj.Status = item.Job_Status;

                jobs.Add(obj);
            }

            return View(jobs);
        }
        public ActionResult Comp_Home()
        {
            return View();
        }
        public ActionResult Login_Click(Logincls clsobj)
        {
            if (ModelState.IsValid)
            {
                var val = dbobj.sp_logcountid(clsobj.Username, clsobj.Password).First();
                if (val == 1)
                {
                    var uid = dbobj.sp_loginid(clsobj.Username, clsobj.Password).FirstOrDefault();
                    Session["uid"] = uid;

                    var lt = dbobj.sp_logintype(clsobj.Username, clsobj.Password).FirstOrDefault();
                    if (lt == "EMPLOYEE")
                    {
                        return RedirectToAction("Emp_Home");

                    }
                    else if (lt == "COMPANY")
                    {
                        return RedirectToAction("Comp_Home");
                    }
                }

                else
                {
                    ModelState.Clear();
                    clsobj.lmsg = "Invalid UserName and Password";
                    return View("Login_Pageload", clsobj);
                }
            }
            else
            {
                ModelState.Clear();
                clsobj.lmsg = "Invalid Login";
                return View("Login_Pageload", clsobj);
            }
            return View("Login_Pageload", clsobj);
        }
    }
}
