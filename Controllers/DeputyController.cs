using Newtonsoft.Json;
using System;
using System.Web.Mvc;
using TSD.DAL;
using TSD.Models;

namespace TSD.Controllers
{
    public class DeputyController : Controller
    {
        ClsResponse objRes;
        TSDDAL tSDDAL;

        public DeputyController()
        {
            tSDDAL = new TSDDAL();
            objRes = new ClsResponse();
        }
        public ActionResult Index()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }

            ViewBag.GetAssignedDeputyList = tSDDAL.GetDeputyHistory(_UserInfo.DomainID);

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

            ViewBag.isUpdateClick = isUpdateClick;

            RequestDeputy requestDeputy = new RequestDeputy();
            if (Id > 0)
            {
                requestDeputy = tSDDAL.GetDeputyById(Id);
                requestDeputy.DeputyNameId = requestDeputy.DeputyName + "(" + requestDeputy.DeputyDomainId + ")";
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

        public ActionResult SubmitDeputyRequest(RequestDeputy requestDeputy)
        {

            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            requestDeputy.DomainId = _UserInfo.DomainID;
            ClsResponse clsResponse = tSDDAL.InsertDeputy(requestDeputy);

            TempData["ResultMessage"] = clsResponse;

            MailConfig mailConfig = new MailConfig();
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
            ClsResponse clsResponse = tSDDAL.DeleteDeputy(Id);
            TempData["ResultMessage"] = clsResponse;

            return RedirectToAction("Index");
        }

    }
}