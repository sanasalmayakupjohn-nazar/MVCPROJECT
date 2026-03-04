using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCPROJECT.Models;

namespace MVCPROJECT.Controllers
{
    public class CompRegController : Controller
    {
        MVCPROJECTEntities dbobj = new MVCPROJECTEntities();
        // GET: CompReg
        public ActionResult InsertCompPage_load(CompInsert clsobj)
        {
            return View();
        }
        public ActionResult InsertComp_Click(CompInsert clsobj)
        {
            if (ModelState.IsValid)
            {
                var getmaxid = dbobj.sp_getmaxid().FirstOrDefault();
                int mid = Convert.ToInt32(getmaxid);
                int regid = 0;
                if (mid == 0)
                {
                    regid = 1;
                }
                else
                {
                    regid = mid + 1;
                }
                //get
                dbobj.sp_compinsert(regid, clsobj.coname, clsobj.colocation, clsobj.cowebadd, clsobj.coemail, clsobj.cophone);
                dbobj.sp_logreg(regid, clsobj.uname, clsobj.pwd, "COMPANY");
                clsobj.comsg = "Successfully Inserted";
                return View("InsertCompPage_load", clsobj);
            }

            else
            {
                return View("InsertCompPage_load", clsobj);
            }

        }
    }
}
