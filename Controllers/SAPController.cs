using System;
using System.Collections.Generic;
using System.Web.Mvc;
using TSD.DAL;
using TSD.Models;
using TSD.Util;

namespace TSD.Controllers
{
    public class SAPController : Controller
    {
        TSDDAL tsdDAL;

        public SAPController()
        {
            tsdDAL = new TSDDAL();
        }

        public ActionResult Index()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            ViewBag.RequestList = tsdDAL.GetSAPRequest(_UserInfo.DomainID); 
            return View();
        }
        public ActionResult CloseRequest(long Id=0)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            RequestTicketModel requestTicketModel = tsdDAL.GetRequestDataByID(Id);
            
            MenuTreeModel menuTreeModel = new MenuTreeModel();
            menuTreeModel.MenuId = requestTicketModel.Status;
            menuTreeModel.MenuName = requestTicketModel.StatusName;
            List<MenuTreeModel> StatusList = new List<MenuTreeModel>();
            StatusList.Add(menuTreeModel);
            ViewBag.StatusList = StatusList;

            ViewBag.lstActivityLog = tsdDAL.GetActivityLog(Id);
            ViewBag.Attachments = tsdDAL.GetAttachment(Id);

            return View(requestTicketModel);
        }

        public ActionResult CloseRequestSPCall(RequestTicketModel requestTicketModel)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            requestTicketModel.Status = (int)EnumCls.RequestStatus.Closed;
            requestTicketModel.ApproverLevel = (requestTicketModel.ApproverLevel + 1);
            requestTicketModel.Assignee = _UserInfo.Name;
            requestTicketModel.AssigneeDepartment = _UserInfo.Department;
            requestTicketModel.AssigneeDomainId = _UserInfo.DomainID;
            requestTicketModel.AssigneeEmail = _UserInfo.EmailId;

            tsdDAL.CloseL2AndL3Ticket(requestTicketModel);

            ActivityLogModel activityLogModel = new ActivityLogModel
            {
                TicketId = requestTicketModel.TiketId,
                EmpName = _UserInfo.Name,
                EmpCode = _UserInfo.DomainID,
                Email = _UserInfo.EmailId,
                ApproverLevel = requestTicketModel.ApproverLevel,
                ActionTakenBy = _UserInfo.DomainID,
                Status = (int)EnumCls.RequestStatus.Closed,
                LogDescription = EnumCls.ActivityActionsString.SAP_Closed_Request,
                Remarks = requestTicketModel.CloseReopenRemark
            };

            tsdDAL.AddActivityLog(activityLogModel);          
            MailConfig mailConfig = new MailConfig();
          
            mailConfig.SendMailSAPClose(requestTicketModel,requestTicketModel.RequesterEmail,requestTicketModel.AssigneeEmail);

            return RedirectToAction("Index");
        }
    }
}