using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCPROJECT.Models;

namespace MVCPROJECT.Controllers
{
    public class JobInsertController : Controller
    {
        MVCPROJECTEntities dbobj = new MVCPROJECTEntities();
        // GET: JobInsert
        public ActionResult Job_Insert_Pageload()
        {
            return View();
        }
        public ActionResult Job_Insert_Click(JobInsert clsobj)
        {
            if (ModelState.IsValid)
            {
                int cid = Convert.ToInt32(Session["uid"]);

                dbobj.sp_jobinsert(cid, clsobj.JTitle, clsobj.JDesc, clsobj.JSkills, clsobj.JLocation, clsobj.JExperience, clsobj.JEnd_Date, clsobj.JStatus, clsobj.JSalary);

                clsobj.Jobmsg = "Job Added Successfully";
                return View("Job_Insert_Pageload", clsobj);
            }

            return View("Job_Insert_Pageload", clsobj);
        }
       
    }
    
}
    