using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCPROJECT.Models;

namespace MVCPROJECT.Controllers
{
    public class EmpRegController : Controller
    {
        MVCPROJECTEntities dbobj = new MVCPROJECTEntities();
        // GET: EmpReg
        public ActionResult EmpInsertPage_load()
        {
            return View();
        }
        public ActionResult EmpInsertPage_Click(EmpInsert clsobj, HttpPostedFileBase file)
        {
            if (ModelState.IsValid)
            {
                if (file.ContentLength > 0)
                {
                    string fname = Path.GetFileName(file.FileName);
                    var s = Server.MapPath("~/PHS");
                    string pa = Path.Combine(s, fname);
                    file.SaveAs(pa);
                    var fullpath = Path.Combine("~/PHS", fname);
                    clsobj.ephoto = fullpath;//set
                }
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
                dbobj.sp_empinsert(regid, clsobj.ename, clsobj.eaddress, clsobj.eemail, clsobj.ephone, clsobj.ephoto, clsobj.eskills, clsobj.egender, clsobj.exp, clsobj.eedudet);
                dbobj.sp_logreg(regid, clsobj.uname, clsobj.pwd, "EMPLOYEE");
                clsobj.emsg = "Successfully Inserted";
                return View("EmpInsertPage_load", clsobj);
            }
            else
            {
                return View("EmpInsertPage_load", clsobj);
            }

        }
    }

}