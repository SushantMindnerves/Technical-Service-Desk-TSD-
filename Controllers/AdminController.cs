using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using System.Web.Mvc;
using TSD.DAL;
using TSD.Models;
using TSD.Util;

namespace TSD.Controllers
{
    public class AdminController : Controller
    {
        ClsResponse objRes;
        AdminDAL adminDAL;
        TSDDAL tsdDAL;

        public AdminController()
        {
            adminDAL = new AdminDAL();
            tsdDAL = new TSDDAL();
            objRes = new ClsResponse();
        }

        // GET: Admin
        public ActionResult Index()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            if (_UserInfo.RoleId <= 2)
            {
                return RedirectToAction("Index", "Home");
            }


            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }

            PartialTaskListClass listClass = new PartialTaskListClass();

            listClass.Mytask = adminDAL.GetAdminRequests(0);
            ViewBag.MyTaskCount = adminDAL.GetAdminCount();

            return View(listClass);
        }

        public ActionResult HOD_HOS_Index()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            if (_UserInfo.RoleId <= 2)
            {
                return RedirectToAction("Index", "Home");
            }

            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }

            List<HOD_HOSMaster> hOD_HOSMasters = adminDAL.GetAllHOD_HOS();

            return View(hOD_HOSMasters);
        }

        public ActionResult Create_HOD_HOS(string DomainId = "")
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            if (_UserInfo.RoleId <= 2)
            {
                return RedirectToAction("Index", "Home");
            }

            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }

            HOD_HOSMaster hOD_HOSMaster = adminDAL.GetHOD_HOS_ID(DomainId);
            return View(hOD_HOSMaster);
        }

        public ActionResult DeleteHOD_HOS(long id = 0)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            if (_UserInfo.RoleId <= 2)
            {
                return RedirectToAction("Index", "Home");
            }

            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }

            TempData["ResultMessage"] = adminDAL.DeleteHOD_HOS(id);
            return RedirectToAction("HOD_HOS_Index", "Admin");
        }

        [HttpPost]
        public ActionResult POSTHOD_HOS(HOD_HOSMaster hOD_HOSMaster)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            if (_UserInfo.RoleId <= 2)
            {
                return RedirectToAction("Index", "Home");
            }

            TempData["ResultMessage"] = adminDAL.HOD_HOS_Update(hOD_HOSMaster);

            return RedirectToAction("HOD_HOS_Index", "Admin");
        }

        public ActionResult deleteMasterNode(long AssigneeId)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            if (_UserInfo.RoleId <= 2)
            {
                return RedirectToAction("Index", "Home");
            }


            ClsResponse clsResponse = adminDAL.DeleteMaster(AssigneeId);
            TempData["ResultMessage"] = clsResponse;

            return RedirectToAction("UpdateNode");
        }

        public ActionResult CreateForm(long TicketId = 0, bool showButtons = false, bool isUpdateClick = false)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            ViewBag.showButtons = showButtons;
            ViewBag.isUpdateClick = isUpdateClick;

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            else
            {
                if (_UserInfo.RoleId <= 2)
                {
                    return RedirectToAction("Index", "Home");
                }

                RequestTicketModel reqModel = new RequestTicketModel();
                int Status = reqModel.Status;
                List<MenuTreeModel> statusList = tsdDAL.GetStatusList(TicketId, Status);

                if (TicketId > 0)
                {
                    reqModel = tsdDAL.GetRequestDataByID(TicketId);
                    ViewBag.Attachments = tsdDAL.GetAttachment(TicketId);
                    ViewBag.lstActivityLog = tsdDAL.GetActivityLog(TicketId);

                    if (reqModel.CallType == EnumCls.CallType.L2)
                    {
                        ViewBag.Approvers = tsdDAL.GetApproversL2(reqModel.TiketId);
                    }
                    else if (reqModel.CallType == EnumCls.CallType.L3)
                    {
                        ViewBag.Approvers = tsdDAL.GetApproversL3(reqModel.TiketId);
                    }
                    else if (reqModel.CallType == EnumCls.CallType.L4)
                    {
                        ViewBag.Approvers = tsdDAL.GetApproversL4(reqModel.TiketId);
                    }
                    else if (reqModel.CallType == EnumCls.CallType.L5)
                    {
                        ViewBag.Approvers = tsdDAL.GetApproversL5(reqModel.TiketId,reqModel.IsApproval1,reqModel.Version);
                        ViewBag.lstExcelTempateData = tsdDAL.GetExcelTemplateData(TicketId);
                        ViewBag.lstExcelVersionList = tsdDAL.GetExcelTemplateDataversionWise(TicketId, reqModel.Version);
                        ViewBag.lstVersionList = tsdDAL.GetVersionList(TicketId);

                    }

                    int i = 0;
                    for (i = 0; i < statusList.Count; i++)
                    {
                        MenuTreeModel treeModel = statusList[i];
                        if (treeModel.MenuId == (int)EnumCls.RequestStatus.Transfer_Call)
                        {
                            statusList.RemoveAt(i);
                        }

                        if (treeModel.MenuId == (int)EnumCls.RequestStatus.Closed && reqModel.Status != (int)EnumCls.RequestStatus.Closed)
                        {
                            statusList.RemoveAt(i);
                        }

                        if (treeModel.MenuId == (int)EnumCls.RequestStatus.Open && isUpdateClick)
                        {
                            statusList.RemoveAt(i);
                        }

                        if (treeModel.MenuId == (int)EnumCls.RequestStatus.Query_To_User && reqModel.RequesterDomainId.ToLower() == reqModel.AssigneeDomainId.ToLower())
                        {
                            statusList.RemoveAt(i);
                        }
                    }

                    if (reqModel.CallType == EnumCls.CallType.L1)
                    {
                        i = 0;
                        foreach (MenuTreeModel treeModel in statusList)
                        {
                            if (treeModel.MenuId == (int)EnumCls.RequestStatus.Approved)
                            {
                                statusList.RemoveAt(i);
                                break;
                            }
                            i++;
                        }
                    }
                    else if ((reqModel.CallType == EnumCls.CallType.L2 && reqModel.ApproverLevel > 4) || (reqModel.CallType == EnumCls.CallType.L3 && reqModel.ApproverLevel > 5) || (reqModel.CallType == EnumCls.CallType.L4 && reqModel.ApproverLevel >= 4) || (reqModel.CallType == EnumCls.CallType.L5 && reqModel.ApproverLevel > 4))
                    {
                        i = 0;
                        foreach (MenuTreeModel treeModel in statusList)
                        {
                            if (treeModel.MenuId == (int)EnumCls.RequestStatus.Approved)
                            {
                                statusList.RemoveAt(i);
                                break;
                            }
                            i++;
                        }
                    }
                    else if ((reqModel.CallType == EnumCls.CallType.L2 && reqModel.ApproverLevel <= 4) || (reqModel.CallType == EnumCls.CallType.L3 && reqModel.ApproverLevel <= 5) || (reqModel.CallType == EnumCls.CallType.L4 && reqModel.ApproverLevel < 4) || (reqModel.CallType == EnumCls.CallType.L5 && reqModel.ApproverLevel < 4))
                    {
                        i = 0;
                        foreach (MenuTreeModel treeModel in statusList)
                        {
                            if (treeModel.MenuId == (int)EnumCls.RequestStatus.Resolved && reqModel.Status != (int)EnumCls.RequestStatus.Resolved)
                            {
                                statusList.RemoveAt(i);
                                break;
                            }
                            i++;
                        }
                    }

                    if (!showButtons)
                    {
                        Status = reqModel.Status;
                    }
                    if (isUpdateClick)
                    {
                        ViewBag.RequestTypelist = tsdDAL.GetRequestType();
                    }
                    else
                    {
                        MenuTreeModel menuTreeModel = new MenuTreeModel();
                        menuTreeModel.MenuId = reqModel.Status;
                        menuTreeModel.MenuName = reqModel.StatusName;
                        statusList.Add(menuTreeModel);
                    }
                }
                else
                {
                    reqModel.TiketId = 0;
                    reqModel.RequesterDomainId = _UserInfo.DomainID;
                    reqModel.RequesterName = _UserInfo.Name + " (" + _UserInfo.DomainID + ")";
                    reqModel.RequesterEmail = _UserInfo.EmailId;
                    reqModel.RequesterContact = _UserInfo.Telephone;
                    ViewBag.RequestTypelist = tsdDAL.GetRequestType();
                }
                ViewBag.TemplateList = EnumCls.GetTemplateList();

                ViewBag.StatusList = statusList;
                return View(reqModel);
            }
        }

        [HttpPost]
        public ActionResult CreateTicket(FormCollection form, RequestTicketModel _ticket)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            if (_UserInfo.RoleId <= 2)
            {
                return RedirectToAction("Index", "Home");
            }


            RequestTicketModel oldRecord = new RequestTicketModel();
            oldRecord = (RequestTicketModel)_ticket.Clone();

            long attchCount = 0;
            long TotalFileSize = 0;
            string[] fileNamesToUpload = { };
            string filename = string.Empty;
            _ticket.ActionBy = _UserInfo.DomainID;

            if (_ticket.CallType == EnumCls.CallType.L1 || _ticket.CallType == EnumCls.CallType.L4 || _ticket.CallType == EnumCls.CallType.L5)
            {
                if (Request.Form["close"] != null)
                {
                    _ticket.Status = (int)EnumCls.RequestStatus.Closed;
                    if (_ticket.CallType == EnumCls.CallType.L4)
                    {
                        _ticket.ApproverLevel++;
                        oldRecord.ApproverLevel++;
                    }
                    if (_ticket.CallType == EnumCls.CallType.L5)
                    {
                        _ticket.ApproverLevel++;
                        oldRecord.ApproverLevel++;
                    }
                }
                else if (Request.Form["reopen"] != null)
                {
                    if (_ticket.Status == (int)EnumCls.RequestStatus.Closed && _ticket.CallType == EnumCls.CallType.L5)
                    {
                        _ticket.Status = (int)EnumCls.RequestStatus.Re_open;
                        _ticket.ApproverLevel = 0;
                    }

                    else if (_ticket.CallType == EnumCls.CallType.L4 || _ticket.CallType == EnumCls.CallType.L5)
                    {
                        _ticket.Status = (int)EnumCls.RequestStatus.Re_open;
                        _ticket.ApproverLevel = 0;

                    }
                }


                if ((_ticket.Status == (int)EnumCls.RequestStatus.Closed || _ticket.Status == (int)EnumCls.RequestStatus.Re_open) && string.IsNullOrEmpty(_ticket.CloseReopenRemark))
                {
                    return Content("<script language='javascript' type='text/javascript'>toastr.warning('Please enter your Close/Re-open Remark','Technical Service Desk');</script>");
                }
            }


            if (_ticket.FileNameToUpload != null)
            {
                // fileNamesToUpload = _ticket.FileNameToUpload.Trim().Split(',');
                const string splitDelimeter = "&&&&&";
                fileNamesToUpload = _ticket.FileNameToUpload.Trim().Split(new string[] { splitDelimeter }, StringSplitOptions.None); ;

            }

            //File Size Check  and Save File
            if (checkUploadValidation())
            {
                HttpFileCollectionBase Mfiles_size = Request.Files;
                for (int i = 0; i < Mfiles_size.Count; i++)
                {
                    if (fileNamesToUpload != null && Array.Exists(fileNamesToUpload, element => element == Mfiles_size[i].FileName))
                    {
                        HttpPostedFileBase file1 = Mfiles_size[i];
                        TotalFileSize = TotalFileSize + file1.ContentLength;
                    }
                }
            }

            //check 100MB size 10,48,57,600 check in Byte
            if (TotalFileSize < 104857600)
            {
                if (_ticket.Status == (int)EnumCls.RequestStatus.Reject && _ticket.CallType != EnumCls.CallType.L1)
                {
                    string AllAssigneeMail = tsdDAL.GetAllAsigneeMail(Convert.ToInt32(_ticket.AssigneeId));
                    if (!string.IsNullOrEmpty(AllAssigneeMail))
                    {
                        _ticket.AssigneeEmail = AllAssigneeMail;
                    }
                }

                if (_ticket.CallType == EnumCls.CallType.L1)
                {
                    objRes = Calls.callType_L1Admin(_ticket, oldRecord, _UserInfo, tsdDAL);
                }
                else if (_ticket.CallType == EnumCls.CallType.L2)
                {
                    objRes = Calls.callType_L2Admin(_ticket, oldRecord, _UserInfo, tsdDAL);
                }
                else if (_ticket.CallType == EnumCls.CallType.L3)
                {
                    objRes = Calls.callType_L3Admin(_ticket, oldRecord, _UserInfo, tsdDAL);
                }
                else if (_ticket.CallType == EnumCls.CallType.L4)
                {
                    objRes = Calls.callType_L4Admin(_ticket, oldRecord, _UserInfo, tsdDAL);
                }
                else if (_ticket.CallType == EnumCls.CallType.L5)
                {
                    objRes = Calls.callType_L5Admin(_ticket, oldRecord, _UserInfo, tsdDAL);
                }

            }
            else
            {
                return Content("<script language='javascript' type='text/javascript'>toastr.error('File Size Is Greater Than 100 Mb','Technical Service Desk');</script>");
            }

            TempData["ResultMessage"] = objRes;

            if (objRes.IsSuccess)
            {
                if (checkUploadValidation())
                {
                    HttpFileCollectionBase Mfiles = Request.Files;
                    for (int i = 0; i < Mfiles.Count; i++)
                    {
                        if (fileNamesToUpload != null && Array.Exists(fileNamesToUpload, element => element == Mfiles[i].FileName))
                        {
                            AttachmentModel _attch = new AttachmentModel();
                            HttpPostedFileBase file = Mfiles[i];
                            filename = Path.GetFileNameWithoutExtension(file.FileName);
                            if (filename.Length > 110)
                            {
                                filename = filename.Substring(0, 110);
                            }
                            filename = filename + Path.GetExtension(file.FileName);
                            FileRepositoryDAL fs = new FileRepositoryDAL();
                            _attch.UUID = fs.SaveFileToDB_By_Path_FileBase(file, "TSD");

                            //Save File DB
                            _attch.TicketId = objRes.Id;
                            _attch.FileName = filename;
                            _attch.DomainID = _UserInfo.DomainID;
                            _attch.AttachBy = _ticket.RequesterDomainId;
                            attchCount += tsdDAL.AddAttachments(_attch);
                        }
                    }
                }
            }
            return RedirectToAction("Index");
        }

        public ActionResult AddNode()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            if (_UserInfo.RoleId <= 2)
            {
                return RedirectToAction("Index", "Home");
            }


            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }

            AssigneeMaster assigneeMaster = new AssigneeMaster();
            return View(assigneeMaster);
        }

        public ActionResult UpdateNode()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            if (_UserInfo.RoleId <= 2)
            {
                return RedirectToAction("Index", "Home");
            }


            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }

            UpdateNode assigneeMaster = new UpdateNode();
            ViewBag.RequestTypelist = tsdDAL.GetRequestType();
            return View(assigneeMaster);
        }

        bool checkUploadValidation()
        {
            if (Request.Files.Count > 0)
            {
                HttpFileCollectionBase Mfiles_size = Request.Files;
                if (Mfiles_size.Count == 1)
                {
                    var fileName = Path.GetFileNameWithoutExtension(Mfiles_size[0].FileName);
                    if (fileName == "______attachment" || fileName == "")
                    {
                        return false;
                    }
                }
                return true;
            }
            else
            {
                return false;
            }
        }

        public ActionResult GetAdminRequests(int Status = 0)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            if (_UserInfo.RoleId <= 2)
            {
                return RedirectToAction("Index", "Home");
            }


            ViewBag.lstMyTask = adminDAL.GetAdminRequests(Status);
            return PartialView("PartialTaskTable", ViewBag.lstMyTask);
        }

        public void downloadFile(string UUID)
        {
            FileRepositoryDAL fs = new FileRepositoryDAL();
            FileDetails file = fs.getFileByUUID(UUID, "TSD");
            Response.Clear();
            Response.Buffer = true;
            Response.Charset = "";
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.ContentType = file.ContentType;
            Response.AppendHeader("Content-Disposition", "attachment; filename=" + file.FileName);
            Response.BinaryWrite(file.Data);
            Response.Flush();
            Response.End();
        }

        public ActionResult deleteFile(long AttachId, long TicketId, int Status)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            long res = tsdDAL.DeleteAttachment(AttachId);
            string logDesc = "File deleted by (" + _UserInfo.Name + ")";
            if (res > 0)
            {
                ActivityLogModel activityLogModel = new ActivityLogModel
                {
                    TicketId = TicketId,
                    EmpName = _UserInfo.Name,
                    EmpCode = _UserInfo.DomainID,
                    Email = _UserInfo.EmailId,
                    ActionTakenBy = _UserInfo.DomainID,
                    Status = Status,
                    LogDescription = logDesc,
                    Remarks = "File deleted"
                };
                tsdDAL.AddActivityLog(activityLogModel);
            }
            return RedirectToAction("CreateForm", new { TicketId = TicketId, showButtons = true, isUpdateClick = true });
        }

        public ActionResult GetAssigneeMaster(string requestType, string category, string assembly, string subAssembly, string WTGModel)
        {
            AssigneeModel assigneeModel = new AssigneeModel();
            assigneeModel.RequestType = requestType;
            assigneeModel.Category = category;
            assigneeModel.AssemblyMain = assembly;
            assigneeModel.SubAssembly = subAssembly;
            assigneeModel.WTGModel = WTGModel;

            AssigneeMaster assigneeMaster = adminDAL.GetAssigneeMaster(assigneeModel);

            if (!string.IsNullOrEmpty(assigneeMaster.CallType) && assigneeMaster.CallType == EnumCls.CallType.L3)
            {
                return PartialView("PartialL3Form", assigneeMaster);
            }
            else if (!string.IsNullOrEmpty(assigneeMaster.CallType) && assigneeMaster.CallType == EnumCls.CallType.L2)
            {
                return PartialView("PartialL2Form", assigneeMaster);
            }
            else if (!string.IsNullOrEmpty(assigneeMaster.CallType) && assigneeMaster.CallType == EnumCls.CallType.L4)
            {
                return PartialView("PartialL4Form", assigneeMaster);
            }
            else
            {
                return PartialView("PartialL1Form", assigneeMaster);
            }

            // return new JsonResult { Data = adminDAL.GetAssigneeMaster(assigneeModel), JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }

        [HttpPost]
        public ActionResult SubmitCallL1Master(AssigneeMaster _assigneeMaster)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            if (_UserInfo.RoleId <= 2)
            {
                return RedirectToAction("Index", "Home");
            }

            _assigneeMaster.SLADaysSME1 = _assigneeMaster.ProposedSLA;
            _assigneeMaster.CallType = EnumCls.CallType.L1;

            TempData["ResultMessage"] = adminDAL.SubmitCallL1Master(_assigneeMaster);

            return RedirectToAction("UpdateNode");
        }

        [HttpPost]
        public ActionResult SubmitCallL2Master(AssigneeMaster _assigneeMaster)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            if (_UserInfo.RoleId <= 2)
            {
                return RedirectToAction("Index", "Home");
            }

            _assigneeMaster.CallType = EnumCls.CallType.L2;
            TempData["ResultMessage"] = adminDAL.SubmitCallL2Master(_assigneeMaster);

            return RedirectToAction("UpdateNode");
        }

        [HttpPost]
        public ActionResult SubmitCallL3Master(AssigneeMaster _assigneeMaster)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            if (_UserInfo.RoleId <= 2)
            {
                return RedirectToAction("Index", "Home");
            }

            _assigneeMaster.CallType = EnumCls.CallType.L3;
            TempData["ResultMessage"] = adminDAL.SubmitCallL3Master(_assigneeMaster);

            return RedirectToAction("UpdateNode");
        }

        [HttpPost]
        public ActionResult SubmitCallL4Master(AssigneeMaster _assigneeMaster)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            if (_UserInfo.RoleId <= 2)
            {
                return RedirectToAction("Index", "Home");
            }
            _assigneeMaster.CallType = EnumCls.CallType.L4;
            TempData["ResultMessage"] = adminDAL.SubmitCallL4Master(_assigneeMaster);
            return RedirectToAction("UpdateNode");
        }


        public ActionResult SubmitCallL5Master(AssigneeMaster _assigneeMaster)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            if (_UserInfo.RoleId <= 2)
            {
                return RedirectToAction("Index", "Home");
            }
            _assigneeMaster.CallType = EnumCls.CallType.L5;
            TempData["ResultMessage"] = adminDAL.SubmitCallL5Master(_assigneeMaster);
            return RedirectToAction("UpdateNode");
        }


        public ActionResult LoadL1Partial()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            AssigneeMaster assigneeMaster = new AssigneeMaster();
            return PartialView("PartialL1Form", assigneeMaster);
        }

        public ActionResult LoadL2Partial()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            AssigneeMaster assigneeMaster = new AssigneeMaster();
            return PartialView("PartialL2Form", assigneeMaster);
        }

        public ActionResult LoadL3Partial()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            AssigneeMaster assigneeMaster = new AssigneeMaster();
            return PartialView("PartialL3Form", assigneeMaster);
        }

        public ActionResult LoadL4Partial()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            AssigneeMaster assigneeMaster = new AssigneeMaster();
            return PartialView("PartialL4Form", assigneeMaster);
        }


        public ActionResult LoadL5Partial()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            AssigneeMaster assigneeMaster = new AssigneeMaster();
            return PartialView("PartialL5Form", assigneeMaster);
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

    }
}