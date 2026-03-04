using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCPROJECT.Models;

namespace MVCPROJECT.Controllers
{
    public class ApplicationController : Controller
    {
        MVCPROJECTEntities dbobj = new MVCPROJECTEntities();
        // GET: Application

        public ActionResult Apply_Pageload(int id)
        {
            int userId = Convert.ToInt32(Session["uid"]);

            var jobData = dbobj.sp_getjobbyid(id).FirstOrDefault();

            int appliedCount = dbobj.sp_checkappliedcount(id, userId).FirstOrDefault() ?? 0;

            var model = new Application
            {
                JbId = jobData.Job_Id,
                JobTitle = jobData.Job_Title,
                CompanyName = jobData.Co_Name,
                JobLocation = jobData.Job_Location,
                alreadyApplied = appliedCount > 0
            };

            return View(model);
        }

        [HttpPost]
        public ActionResult Apply_Click(Application clsobj, HttpPostedFileBase ResumeFile)
        {
            int userId = Convert.ToInt32(Session["uid"]);

            int appliedCount = dbobj.sp_checkappliedcount(clsobj.JbId, userId).FirstOrDefault() ?? 0;
            if (appliedCount > 0)
            {
                clsobj.appmsg = "You have already applied!";
                clsobj.alreadyApplied = true;
                return View("Apply_Pageload", clsobj);
            }

            // Save resume
            string resumePath = null;
            if (ResumeFile != null && ResumeFile.ContentLength > 0)
            {
                string resumesFolder = Server.MapPath("~/Resumes/");
                if (!System.IO.Directory.Exists(resumesFolder))
                    System.IO.Directory.CreateDirectory(resumesFolder);

                string fileName = $"{userId}_{ResumeFile.FileName}";
                string filePath = System.IO.Path.Combine(resumesFolder, fileName);
                ResumeFile.SaveAs(filePath);
                resumePath = "/Resumes/" + fileName;
            }

            dbobj.sp_insertapplication(clsobj.JbId, userId, resumePath, "Pending", DateTime.Now);

            clsobj.successmsg = "✅ Your application has been submitted successfully!";
            clsobj.alreadyApplied = true; // disable input/button
            return View("Apply_Pageload", clsobj);
        }
    }
}