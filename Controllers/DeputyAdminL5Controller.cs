using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TSD.DAL;
using TSD.Models;

namespace TSD.Controllers
{
    public class DeputyAdminL5Controller : Controller
    {


        ClsResponse objRes;
        AdminDAL adminDAL;
        TSDDAL tsdDAL;

        public DeputyAdminL5Controller()
        {
            adminDAL = new AdminDAL();
            tsdDAL = new TSDDAL();
            objRes = new ClsResponse();
        }
        // GET: DeputyAdminL5
        public ActionResult Index()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            if (_UserInfo.DomainID != "34726" && _UserInfo.DomainID != "40849")
            {
                return RedirectToAction("Index", "Home");
            }

            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }

            ViewBag.GetAssignedDeputyList = adminDAL.GetDeputyHistory();
            return View();
        }


        public ActionResult AssignDeputy(long Id = 0, bool isUpdateClick = false)
        {
            //TSDDAL tSDDAL = new TSDDAL();
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            if (_UserInfo.DomainID != "34726" && _UserInfo.DomainID != "40849")
            {
                return RedirectToAction("Index", "Home");
            }


            ViewBag.isUpdateClick = isUpdateClick;

            DeputyAdmin requestDeputy = new DeputyAdmin();
            if (Id > 0)
            {
                requestDeputy = adminDAL.GetDeputyById(Id);
            }

            return View(requestDeputy);
        }

        public ActionResult GetReportingManagerDetails(string EmployeeName)
        {
            UserInfo usr = (UserInfo)HttpContext.Session["__userDetails"];
            SAPDAL sAPDAL = new SAPDAL();
            if (usr != null)
            {
                ClsResponse _Rsp = new ClsResponse();
                try
                {
                    var result = sAPDAL.GetReportingManagerDetails(EmployeeName);
                    string JSONString = string.Empty;
                    if (result != null)
                        JSONString = JsonConvert.SerializeObject(result);

                    _Rsp.sData = JSONString;
                    _Rsp.IsSuccess = true;
                    _Rsp.Msg = "success";

                    return Json(_Rsp, JsonRequestBehavior.AllowGet);
                }
                catch (Exception ex)
                {
                    _Rsp.sData = null;
                    _Rsp.IsSuccess = false;
                    _Rsp.Msg = ex.Message.ToString();

                    return Json(_Rsp, JsonRequestBehavior.AllowGet);
                }
            }
            else
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
        }

        public ActionResult SubmitDeputyRequest(DeputyAdmin requestDeputy)
        {

            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            if (_UserInfo.DomainID != "34726" && _UserInfo.DomainID != "40849")
            {
                return RedirectToAction("Index", "Home");
            }

            ClsResponse clsResponse = adminDAL.InsertDeputy(requestDeputy);

            TempData["ResultMessage"] = clsResponse;

            MailConfigAdmin mailConfig = new MailConfigAdmin();
            if (requestDeputy.Id <= 0)
            {
                mailConfig.SendMailDeputy(requestDeputy, requestDeputy.DeputyMail, _UserInfo);
            }

            return RedirectToAction("Index");
        }

        public ActionResult DeleteRequest(long Id)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            ClsResponse clsResponse = adminDAL.DeleteDeputy(Id);
            TempData["ResultMessage"] = clsResponse;

            return RedirectToAction("Index");
        }

    }
}