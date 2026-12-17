using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TSD.DAL;
using TSD.Models;
using TSD.Util;

namespace TSD.Controllers
{
    public class TransferAdminL5Controller : Controller
    {

        TransferDAL transferDAL;
        TSDDAL tSDDAL;

        public TransferAdminL5Controller()
        {
            transferDAL = new TransferDAL();
            tSDDAL = new TSDDAL();
        }
        // GET: TransferAdminL5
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

            ViewBag.RequestList = transferDAL.GetTransferAdmin();
            return View();
        }

        public ActionResult TransferRequest(long Id = 0)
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


            RequestTicketModel requestTicketModel = tSDDAL.GetRequestDataByID(Id);
            return View(requestTicketModel);
        }

        public ActionResult TransferRequestDetails(RequestTicketModel requestTicketModel)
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

            RequestTicketModel oldDetails = tSDDAL.GetRequestDataByID(requestTicketModel.TiketId);
            ClsResponse clsResponse = transferDAL.TranseferRequest(requestTicketModel);

            TempData["ResultMessage"] = clsResponse;


            MailConfig mailConfig = new MailConfig();
            if (oldDetails != null)
            {
                mailConfig.SendMailTransferRequestInitiator(oldDetails, requestTicketModel.RequesterEmail, requestTicketModel);
            }
            else
            {
                mailConfig.SendMailTransferRequestInitiator(requestTicketModel, requestTicketModel.RequesterEmail, requestTicketModel);
            }
            mailConfig.SendMailTicketAssigned(requestTicketModel, requestTicketModel.AssigneeEmail);

            ActivityLogModel activityLogModel = new ActivityLogModel
            {
                TicketId = requestTicketModel.TiketId,
                EmpName = _UserInfo.Name,
                EmpCode = _UserInfo.DomainID,
                Email = _UserInfo.EmailId,
                ApproverLevel = requestTicketModel.ApproverLevel,
                ActionTakenBy = _UserInfo.DomainID,
                Status = (int)EnumCls.RequestStatus.Transfer_Call,
                LogDescription = EnumCls.ActivityActionsString.Assignee_Transfer_Request,
                Remarks = "Request Transfered"
            };
            tSDDAL.AddActivityLog(activityLogModel);

            return RedirectToAction("Index");
        }

        public JsonResult GetRequestDetails(long TicketId)
        {
            return new JsonResult { Data = tSDDAL.GetRequestDataByID(TicketId), JsonRequestBehavior = JsonRequestBehavior.AllowGet };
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
                    {
                        JSONString = JsonConvert.SerializeObject(result);
                    }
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
    }
}