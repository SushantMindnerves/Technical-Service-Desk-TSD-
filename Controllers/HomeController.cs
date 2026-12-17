using Microsoft.Ajax.Utilities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.DirectoryServices;
using System.EnterpriseServices.CompensatingResourceManager;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using TSD.DAL;
using TSD.Models;
using TSD.Util;
using static TSD.Util.EnumCls;

namespace TSD.Controllers
{
    public class HomeController : Controller
    {
        ClsResponse objRes;
        TSDDAL tSDDAL;

        public HomeController()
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

            ViewBag.lstMyInstance = tSDDAL.GetMyInstance(_UserInfo.DomainID, 0);
            ViewBag.lstMyTask = tSDDAL.GetMyTask(_UserInfo.DomainID, 0);

            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }

            PartialTaskListClass listClass = new PartialTaskListClass();

            List<RequestTicketModel> requestTicketModelsMyTask = new List<RequestTicketModel>();

            List<RequestTicketModel> originalList = tSDDAL.GetMyTask(_UserInfo.DomainID, 0);
            requestTicketModelsMyTask.AddRange(originalList);

            List<RequestTicketModel> approverRequest = tSDDAL.GetApprovedRequests(_UserInfo.DomainID);
            if (approverRequest.Count > 0)
            {
                approverRequest = Utility.removeRepeatedRequestTicketModel(originalList, approverRequest);
                requestTicketModelsMyTask.AddRange(approverRequest);
            }

            listClass.Mytask = requestTicketModelsMyTask;
            listClass.MyInstance = tSDDAL.GetMyInstance(_UserInfo.DomainID, 0);

            ViewBag.MyTaskCount = tSDDAL.GetMyTaskCount(_UserInfo.DomainID);
            ViewBag.MyInstanceCount = tSDDAL.GetMyInstanceCount(_UserInfo.DomainID);

            return View(listClass);
        }

        public ActionResult GetMyInstance(string DomainId, int Status = 0)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            ViewBag.lstMyInstance = tSDDAL.GetMyInstance(DomainId, Status);
            return PartialView("PartialMyInstanceTable", ViewBag.lstMyInstance);
        }

        public ActionResult GetMyTask(string DomainId, int Status = 0)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            List<RequestTicketModel> requestTicketModelsMyTask = new List<RequestTicketModel>();
            requestTicketModelsMyTask.Clear();
            List<RequestTicketModel> originalList = tSDDAL.GetMyTask(_UserInfo.DomainID, Status);
            if (Status != (int)EnumCls.RequestStatus.Approved)
            {
                requestTicketModelsMyTask.AddRange(originalList);
            }

            if (Status == (int)EnumCls.RequestStatus.Create || Status == (int)EnumCls.RequestStatus.Approved)
            {
                List<RequestTicketModel> approverRequest = tSDDAL.GetApprovedRequests(_UserInfo.DomainID);

                if (approverRequest.Count > 0 && Status != (int)EnumCls.RequestStatus.Approved)
                {
                    approverRequest = Utility.removeRepeatedRequestTicketModel(originalList, approverRequest);
                    requestTicketModelsMyTask.AddRange(approverRequest);
                }

                if (Status == (int)EnumCls.RequestStatus.Approved)
                {
                    requestTicketModelsMyTask.AddRange(approverRequest);
                    originalList = Utility.removeRepeatedRequestTicketModel(approverRequest, originalList);
                    requestTicketModelsMyTask.AddRange(originalList);
                }
            }

            ViewBag.lstMyTask = requestTicketModelsMyTask;
            return PartialView("PartialTaskTable", ViewBag.lstMyTask);
        }

        public ActionResult CreateForm(long TicketId = 0, bool showButtons = false, bool isUpdateClick = false, bool isFromMyTask = false, string DomainId = null)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            ViewBag.showButtons = showButtons;
            ViewBag.isUpdateClick = isUpdateClick;

            if (isFromMyTask)
            {
                _UserInfo = AutoLogin(DomainId);
                if (string.IsNullOrEmpty(_UserInfo.EmailId))
                {
                    return RedirectToAction("Index", "Login", new { isDiffUser = true });
                }
            }

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            RequestTicketModel reqModel = new RequestTicketModel();
            reqModel.GroupMaster = new GroupMasterModel();

            // Retrieve the status list for the ticket
            List<MenuTreeModel> statusList = tSDDAL.GetStatusList(TicketId, reqModel.Status);

            if (TicketId > 0)
            {
                reqModel = tSDDAL.GetRequestDataByID(TicketId);

                if (!string.IsNullOrEmpty(reqModel.AddTemplate)  && reqModel.AddTemplate == "Yes")
                {
                    reqModel.GroupMaster = tSDDAL.GetGroupMasterDataByID(TicketId);
                    ViewBag.lstExcelTempateData = tSDDAL.GetExcelTemplateData(TicketId);
                    ViewBag.lstExcelVersionList = tSDDAL.GetExcelTemplateDataversionWise(TicketId, reqModel.Version);
                    ViewBag.lstVersionList = tSDDAL.GetVersionList(TicketId);
                }

                ViewBag.Attachments = tSDDAL.GetAttachment(TicketId);
                ViewBag.lstActivityLog = tSDDAL.GetActivityLog(TicketId);

                // Handle approvers based on CallType
                if (reqModel.CallType == EnumCls.CallType.L2)
                {
                    ViewBag.Approvers = tSDDAL.GetApproversL2(reqModel.TiketId);
                }
                else if (reqModel.CallType == EnumCls.CallType.L3)
                {
                    ViewBag.Approvers = tSDDAL.GetApproversL3(reqModel.TiketId);
                }
                else if (reqModel.CallType == EnumCls.CallType.L4)
                {
                    ViewBag.Approvers = tSDDAL.GetApproversL4(reqModel.TiketId);
                }
                else if (reqModel.CallType == EnumCls.CallType.L5)
                {
                    ViewBag.Approvers = tSDDAL.GetApproversL5(reqModel.TiketId,reqModel.IsApproval1,reqModel.Version);

                    // Adjust status list based on ApproverLevel for L5
                    if (reqModel.ApproverLevel == 4 || reqModel.IsApproval1)
                    {
                        // Only for Approver Level 4 in L5
                        statusList.RemoveAll(s => s.MenuId == (int)EnumCls.RequestStatus.ApprovedLIF || s.MenuId == (int)EnumCls.RequestStatus.Detail_Analysis_Required);
                        if (!statusList.Any(s => s.MenuId == (int)EnumCls.RequestStatus.ApprovedLIF))
                        {
                            statusList.RemoveAll(s => s.MenuId == (int)EnumCls.RequestStatus.Approved);
                            statusList.RemoveAll(s => s.MenuId == (int)EnumCls.RequestStatus.Resolved);
                            statusList.Insert(0, new MenuTreeModel
                            {
                                MenuId = (int)EnumCls.RequestStatus.ApprovedLIF,
                               MenuName = EnumCls.RequestSatusName.ApprovedLIF,
                            });
                        }

                        if (!statusList.Any(s => s.MenuId == (int)EnumCls.RequestStatus.Detail_Analysis_Required))
                        {
                            statusList.Add(new MenuTreeModel
                            {
                                MenuId = (int)EnumCls.RequestStatus.Detail_Analysis_Required,
                                MenuName = EnumCls.RequestSatusName.Detail_Analysis_Required,

                            });
                        }
                    }
                    else
                    {
                        // Remove ApprovedLIF and Detail_Analysis_Required for other levels in L5
                        statusList.RemoveAll(s => s.MenuId == (int)EnumCls.RequestStatus.ApprovedLIF || s.MenuId == (int)EnumCls.RequestStatus.Detail_Analysis_Required);
                    }

                    if (reqModel.IsApproval1 && reqModel.ApproverLevel == 0)
                    {
                        if(reqModel.Status != (int)EnumCls.RequestStatus.Query_To_User)
                        {
                            statusList.RemoveAll(s => s.MenuId == (int)EnumCls.RequestStatus.RESPONSE_TO_QUERY);
                        }
                        statusList.RemoveAll(s => s.MenuId == (int)EnumCls.RequestStatus.Approved || s.MenuId == (int)EnumCls.RequestStatus.Detail_Analysis_Required);
                    }
                }
                else
                {
                    // Remove ApprovedLIF and Detail_Analysis_Required for other levels in L5
                    statusList.RemoveAll(s => s.MenuId == (int)EnumCls.RequestStatus.ApprovedLIF || s.MenuId == (int)EnumCls.RequestStatus.Detail_Analysis_Required);
                }
                // General status removal logic applicable to all CallTypes
                statusList.RemoveAll(s => s.MenuId == (int)EnumCls.RequestStatus.Transfer_Call || s.MenuId == (int)EnumCls.RequestStatus.RESPONSE_TO_QUERY ||
                                          (s.MenuId == (int)EnumCls.RequestStatus.Closed && reqModel.Status != (int)EnumCls.RequestStatus.Closed) || 
                                          (s.MenuId == (int)EnumCls.RequestStatus.Open && isUpdateClick) ||
                                          (s.MenuId == (int)EnumCls.RequestStatus.Query_To_User && reqModel.RequesterDomainId.Equals(reqModel.AssigneeDomainId, StringComparison.OrdinalIgnoreCase)));

                // Handle the removal of 'Approved' status based on CallType and ApproverLevel
                if (reqModel.CallType == EnumCls.CallType.L1)
                {
                    int resolvedMenuId = (int)EnumCls.RequestStatus.Resolved;
                    int index = statusList.FindIndex(s => s.MenuId == resolvedMenuId);
                    if (index != -1)
                    {
                        MenuTreeModel resolvedMenu = statusList[index];
                        statusList.RemoveAt(index);
                        statusList.Insert(0, resolvedMenu);
                    }
                    statusList.RemoveAll(s => s.MenuId == (int)EnumCls.RequestStatus.Approved);
                    statusList.RemoveAll(s => s.MenuId == (int)EnumCls.RequestStatus.ApprovedLIF);
                    statusList.RemoveAll(s => s.MenuId == (int)EnumCls.RequestStatus.Detail_Analysis_Required);
                }
                else if ((reqModel.CallType == EnumCls.CallType.L2 && reqModel.ApproverLevel > 4) ||
                         (reqModel.CallType == EnumCls.CallType.L3 && reqModel.ApproverLevel > 5) ||
                         (reqModel.CallType == EnumCls.CallType.L4 && reqModel.ApproverLevel >= 4))


                {
                    int resolvedMenuId = (int)EnumCls.RequestStatus.Resolved;
                    int index = statusList.FindIndex(s => s.MenuId == resolvedMenuId);
                    if (index != -1)
                    {
                        MenuTreeModel resolvedMenu = statusList[index];
                        statusList.RemoveAt(index);
                        statusList.Insert(0, resolvedMenu);
                    }
                    statusList.RemoveAll(s => s.MenuId == (int)EnumCls.RequestStatus.Approved);
                    statusList.RemoveAll(s => s.MenuId == (int)EnumCls.RequestStatus.ApprovedLIF);
                    statusList.RemoveAll(s => s.MenuId == (int)EnumCls.RequestStatus.Detail_Analysis_Required);
                }

                  
                else if (reqModel.CallType == EnumCls.CallType.L5 && reqModel.ApproverLevel >= 6)
                {
                    statusList.RemoveAll(s => s.MenuId == (int)EnumCls.RequestStatus.Approved);

                }
                else if ((reqModel.CallType == EnumCls.CallType.L2 && reqModel.ApproverLevel <= 4) ||
                         (reqModel.CallType == EnumCls.CallType.L3 && reqModel.ApproverLevel <= 5) ||
                         (reqModel.CallType == EnumCls.CallType.L4 && reqModel.ApproverLevel < 4))
                {
                    statusList.RemoveAll(s => s.MenuId == (int)EnumCls.RequestStatus.Resolved && reqModel.Status != (int)EnumCls.RequestStatus.Resolved);
                    statusList.RemoveAll(s => s.MenuId == (int)EnumCls.RequestStatus.ApprovedLIF && reqModel.Status != (int)EnumCls.RequestStatus.ApprovedLIF);
                    statusList.RemoveAll(s => s.MenuId == (int)EnumCls.RequestStatus.Detail_Analysis_Required && reqModel.Status != (int)EnumCls.RequestStatus.Detail_Analysis_Required);
                }
                else if (reqModel.CallType == EnumCls.CallType.L5 && reqModel.ApproverLevel <= 6)
                {
                    statusList.RemoveAll(s => s.MenuId == (int)EnumCls.RequestStatus.Resolved && reqModel.Status != (int)EnumCls.RequestStatus.Resolved);
                    
                }

                // Handle status display based on isUpdateClick
                if (isUpdateClick)
                {
                    ViewBag.RequestTypelist = tSDDAL.GetRequestType();
                }
                else
                {
                    statusList.Add(new MenuTreeModel
                    {
                        MenuId = reqModel.Status,
                        MenuName = reqModel.StatusName
                    });
                }

              

                // Check if we need to move "Resolved" to the top
                if (reqModel.CallType == EnumCls.CallType.L5 && reqModel.ApproverLevel == 6)
                {
                    int resolvedMenuId = (int)EnumCls.RequestStatus.Resolved;
                    int index = statusList.FindIndex(s => s.MenuId == resolvedMenuId);
                    if (index != -1)
                    {
                        MenuTreeModel resolvedMenu = statusList[index];
                        statusList.RemoveAt(index);
                        statusList.Insert(0, resolvedMenu);
                    }
                }

                if (reqModel.Status == (int)EnumCls.RequestStatus.Query_To_User && reqModel.CallType == EnumCls.CallType.L5)
                {
                    
                    statusList.RemoveAll(s => s.MenuId == (int)EnumCls.RequestStatus.Approved);
                    statusList.RemoveAll(s => s.MenuId == (int)EnumCls.RequestStatus.Query_To_User);
                    statusList.RemoveAll(s => s.MenuId == (int)EnumCls.RequestStatus.InProgress);
                   
                     

                }
                if(reqModel.StatusName == "Closed")
                {
                    ViewBag.Componentlist = tSDDAL.GetComponentType();
                }


            }
            else
            {
                reqModel.TiketId = 0;
                reqModel.RequesterDomainId = _UserInfo.DomainID;
                reqModel.RequesterName = $"{_UserInfo.Name} ({_UserInfo.DomainID})";
                reqModel.RequesterEmail = _UserInfo.EmailId;
                reqModel.RequesterContact = _UserInfo.Telephone;
                reqModel.IsErrorCorrection = 0;

                ViewBag.RequestTypelist = tSDDAL.GetRequestType();
                ViewBag.Componentlist = tSDDAL.GetComponentType();
            }

            if (reqModel.CallType == "L5" && reqModel.AddTemplate == "Yes")
            {
                reqModel.gropmasterId = reqModel.GroupMaster.Id;
            }

            ViewBag.StatusList = statusList;
            ViewBag.TemplateList = EnumCls.GetTemplateList();
            return View(reqModel);
        }


        //public ActionResult CreateForm(long TicketId = 0, bool showButtons = false, bool isUpdateClick = false, bool isFromMyTask = false, string DomainId = null)
        //{
        //    UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
        //    ViewBag.showButtons = showButtons;
        //    ViewBag.isUpdateClick = isUpdateClick;

        //    if (isFromMyTask)
        //    {
        //        _UserInfo = AutoLogin(DomainId);
        //        if (string.IsNullOrEmpty(_UserInfo.EmailId))
        //        {
        //            return RedirectToAction("Index", "Login", new { isDiffUser = true });
        //        }
        //    }

        //    if (_UserInfo == null)
        //    {
        //        return RedirectToAction("Index", "Login", new { isDiffUser = true });
        //    }

        //    RequestTicketModel reqModel = new RequestTicketModel();
        //    reqModel.GroupMaster = new GroupMasterModel();

        //    // Retrieve the status list for the ticket
        //    List<MenuTreeModel> statusList = tSDDAL.GetStatusList(TicketId, reqModel.Status);

        //    if (TicketId > 0)
        //    {
        //        reqModel = tSDDAL.GetRequestDataByID(TicketId);

        //        if (reqModel.AddTemplate == "Yes")
        //        {
        //            reqModel.GroupMaster = tSDDAL.GetGroupMasterDataByID(TicketId);
        //            ViewBag.lstExcelTempateData = tSDDAL.GetExcelTemplateData(TicketId);
        //            ViewBag.lstExcelVersionList = tSDDAL.GetExcelTemplateDataversionWise(TicketId, reqModel.Version);
        //            ViewBag.lstVersionList = tSDDAL.GetVersionList(TicketId);
        //        }

        //        ViewBag.Attachments = tSDDAL.GetAttachment(TicketId);
        //        ViewBag.lstActivityLog = tSDDAL.GetActivityLog(TicketId);

        //        // Handle approvers based on CallType
        //        if (reqModel.CallType == EnumCls.CallType.L2)
        //        {
        //            ViewBag.Approvers = tSDDAL.GetApproversL2(reqModel.TiketId);
        //        }
        //        else if (reqModel.CallType == EnumCls.CallType.L3)
        //        {
        //            ViewBag.Approvers = tSDDAL.GetApproversL3(reqModel.TiketId);
        //        }
        //        else if (reqModel.CallType == EnumCls.CallType.L4)
        //        {
        //            ViewBag.Approvers = tSDDAL.GetApproversL4(reqModel.TiketId);
        //        }
        //        else if (reqModel.CallType == EnumCls.CallType.L5)
        //        {
        //            ViewBag.Approvers = tSDDAL.GetApproversL5(reqModel.TiketId);

        //            // Adjust status list based on ApproverLevel for L5
        //            if (reqModel.ApproverLevel == 4)
        //            {
        //                // Only for Approver Level 4 in L5
        //                statusList.RemoveAll(s => s.MenuName == "ApprovedLIF" || s.MenuName == "Detail_Analysis_Required");
        //                //statusList.Insert(0, new MenuTreeModel
        //                //{
        //                //    MenuId = 11,
        //                //    MenuName = "ApprovedLIF"
        //                //});

        //                if (!statusList.Any(s => s.MenuName == "Detail_Analysis_Required"))
        //                {
        //                    statusList.Add(new MenuTreeModel
        //                    {
        //                        MenuId = 12,
        //                        MenuName = "Detail_Analysis_Required"
        //                    });
        //                }
        //            }
        //            else
        //            {
        //                // Remove ApprovedLIF and Detail_Analysis_Required for other levels in L5
        //                statusList.RemoveAll(s => s.MenuName == "ApprovedLIF" || s.MenuName == "Detail_Analysis_Required");
        //            }
        //        }

        //       else if (reqModel.CallType == EnumCls.CallType.L5 && reqModel.IsApproval1 == true && reqModel.ApproverLevel == 1)
        //        {
        //            statusList.RemoveAll(s => s.MenuId == (int)EnumCls.RequestStatus.Approved && reqModel.Status != (int)EnumCls.RequestStatus.RESPONSE_TO_QUERY);

        //            int resolvedMenuId = (int)EnumCls.RequestStatus.Resolved;
        //            int index = statusList.FindIndex(s => s.MenuId == resolvedMenuId);
        //            if (index != -1)
        //            {
        //                MenuTreeModel resolvedMenu = statusList[index];
        //                statusList.RemoveAt(index);
        //                statusList.Insert(0, resolvedMenu);
        //            }
        //        }

        //        // General status removal logic applicable to all CallTypes
        //        statusList.RemoveAll(s => s.MenuId == (int)EnumCls.RequestStatus.Transfer_Call ||
        //                                  (s.MenuId == (int)EnumCls.RequestStatus.Closed && reqModel.Status != (int)EnumCls.RequestStatus.Closed) ||
        //                                  (s.MenuId == (int)EnumCls.RequestStatus.Open && isUpdateClick) ||
        //                                  (s.MenuId == (int)EnumCls.RequestStatus.Query_To_User && reqModel.RequesterDomainId.Equals(reqModel.AssigneeDomainId, StringComparison.OrdinalIgnoreCase)));

        //        // Handle the removal of 'Approved' status based on CallType and ApproverLevel
        //        if (reqModel.CallType == EnumCls.CallType.L1)
        //        {
        //            statusList.RemoveAll(s => s.MenuId == (int)EnumCls.RequestStatus.Approved);
        //        }
        //        else if ((reqModel.CallType == EnumCls.CallType.L2 && reqModel.ApproverLevel > 4) ||
        //                 (reqModel.CallType == EnumCls.CallType.L3 && reqModel.ApproverLevel > 5) ||
        //                 (reqModel.CallType == EnumCls.CallType.L4 && reqModel.ApproverLevel >= 4) ||
        //                 (reqModel.CallType == EnumCls.CallType.L5 && reqModel.ApproverLevel >= 6 && reqModel.IsApproval1 == false))
        //        {
        //            statusList.RemoveAll(s => s.MenuId == (int)EnumCls.RequestStatus.Approved);

        //        }
        //        else if ((reqModel.CallType == EnumCls.CallType.L2 && reqModel.ApproverLevel <= 4) ||
        //                 (reqModel.CallType == EnumCls.CallType.L3 && reqModel.ApproverLevel <= 5) ||
        //                 (reqModel.CallType == EnumCls.CallType.L4 && reqModel.ApproverLevel < 4) ||
        //                 (reqModel.CallType == EnumCls.CallType.L5 && reqModel.ApproverLevel <= 6 && reqModel.IsApproval1 == false))
        //        {
        //            statusList.RemoveAll(s => s.MenuId == (int)EnumCls.RequestStatus.Resolved && reqModel.Status != (int)EnumCls.RequestStatus.Resolved);
        //        }


        //        // Handle status display based on isUpdateClick
        //        if (isUpdateClick)
        //        {
        //            ViewBag.RequestTypelist = tSDDAL.GetRequestType();
        //        }
        //        else
        //        {
        //            statusList.Add(new MenuTreeModel
        //            {
        //                MenuId = reqModel.Status,
        //                MenuName = reqModel.StatusName
        //            });
        //        }

        //        // Ensure Resolved status handling for L5
        //        if (reqModel.CallType == EnumCls.CallType.L5 && reqModel.ApproverLevel == 4)
        //        {
        //            statusList.RemoveAll(s => s.MenuId == (int)EnumCls.RequestStatus.Approved);

        //            statusList.RemoveAll(s => s.MenuId == (int)EnumCls.RequestStatus.Resolved);
        //            statusList.Insert(0, new MenuTreeModel
        //            {
        //                MenuId = 11,
        //                MenuName = "ApprovedLIF"
        //            });
        //        }
        //        // Check if we need to move "Resolved" to the top
        //        if (reqModel.CallType == EnumCls.CallType.L5 && reqModel.ApproverLevel == 6)
        //        {
        //            // Define the ID for the "Resolved" status
        //            int resolvedMenuId = (int)EnumCls.RequestStatus.Resolved;

        //            // Find the index of the "Resolved" status in the statusList
        //            int index = statusList.FindIndex(s => s.MenuId == resolvedMenuId);

        //            // Check if the status was found
        //            if (index != -1)
        //            {
        //                // Remove the status from its current position
        //                MenuTreeModel resolvedMenu = statusList[index];
        //                statusList.RemoveAt(index);

        //                // Insert the status at the top of the statusList
        //                statusList.Insert(0, resolvedMenu);
        //            }
        //        }
        //        if (reqModel.Status == 5 && reqModel.CallType == EnumCls.CallType.L5)
        //        {
        //            // Remove specific statuses from the statusList
        //            statusList.RemoveAll(s => s.MenuId == (int)EnumCls.RequestStatus.Approved);
        //            statusList.RemoveAll(s => s.MenuId == (int)EnumCls.RequestStatus.Query_To_User);
        //            statusList.RemoveAll(s => s.MenuId == (int)EnumCls.RequestStatus.InProgress);

        //            // Find the "Response to Query" status from the menu list
        //            var responseToQueryStatus = statusList.FirstOrDefault(s => s.MenuId == (int)EnumCls.RequestStatus.RESPONSE_TO_QUERY);

        //            if (responseToQueryStatus != null)
        //            {
        //                // Add the "Response to Query" status from the menu list to the top of the statusList
        //                statusList.Insert(0, responseToQueryStatus);
        //            }
        //        }

        //                   }
        //    else
        //    {
        //        // Initialize default request model for new tickets
        //        reqModel.TiketId = 0;
        //        reqModel.RequesterDomainId = _UserInfo.DomainID;
        //        reqModel.RequesterName = $"{_UserInfo.Name} ({_UserInfo.DomainID})";
        //        reqModel.RequesterEmail = _UserInfo.EmailId;
        //        reqModel.RequesterContact = _UserInfo.Telephone;
        //        reqModel.IsErrorCorrection = 0;

        //        ViewBag.RequestTypelist = tSDDAL.GetRequestType();
        //        ViewBag.Componentlist = tSDDAL.GetComponentType();
        //    }

        //    if (reqModel.CallType == "L5" && reqModel.AddTemplate == "Yes")
        //    {
        //        reqModel.gropmasterId = reqModel.GroupMaster.Id;
        //    }

        //    ViewBag.StatusList = statusList;
        //    return View(reqModel);
        //}


        //public ActionResult CreateForm(long TicketId = 0, bool showButtons = false, bool isUpdateClick = false, bool isFromMyTask = false, string DomainId = null)
        //{
        //    UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
        //    ViewBag.showButtons = showButtons;
        //    ViewBag.isUpdateClick = isUpdateClick;

        //    RequestTicketModel reqModel = new RequestTicketModel();
        //    reqModel.GroupMaster = new GroupMasterModel();
        //    //reqModel.GroupMaster = model;
        //    if (isFromMyTask)
        //    {
        //        _UserInfo = null;

        //        _UserInfo = AutoLogin(DomainId);

        //        if (string.IsNullOrEmpty(_UserInfo.EmailId))
        //        {
        //            return RedirectToAction("Index", "Login", new { isDiffUser = true });
        //        }
        //    }

        //    if (_UserInfo == null)
        //    {
        //        return RedirectToAction("Index", "Login", new { isDiffUser = true });
        //    }
        //    else
        //    {
        //        //RequestTicketModel reqModel = new RequestTicketModel();
        //        int Status = reqModel.Status;
        //        List<MenuTreeModel> statusList = tSDDAL.GetStatusList(TicketId, Status);

        //        if (TicketId > 0)
        //        {
        //            reqModel = tSDDAL.GetRequestDataByID(TicketId);
        //            if (reqModel.AddTemplate == "Yes")
        //            {
        //                reqModel.GroupMaster = tSDDAL.GetGroupMasterDataByID(TicketId);
        //                //reqModel.GroupMaster = groupMaster;
        //                ViewBag.lstExcelTempateData = tSDDAL.GetExcelTemplateData(TicketId);
        //                int version = reqModel.Version;
        //                ViewBag.lstExcelVersionList = tSDDAL.GetExcelTemplateDataversionWise(TicketId, version);
        //               // ViewBag.lstGroupDataVersionList = tSDDAL.GetGroupMasterDataversionWise(TicketId, version);
        //               // ViewBag.Componentlist = tSDDAL.GetComponentType();
        //                ViewBag.lstVersionList = tSDDAL.GetVersionList(TicketId);
        //            }
        //            ViewBag.Attachments = tSDDAL.GetAttachment(TicketId);
        //            ViewBag.lstActivityLog = tSDDAL.GetActivityLog(TicketId);

        //            if (reqModel.CallType == EnumCls.CallType.L2)
        //            {
        //                ViewBag.Approvers = tSDDAL.GetApproversL2(reqModel.TiketId);
        //            }
        //            else if (reqModel.CallType == EnumCls.CallType.L3)
        //            {
        //                ViewBag.Approvers = tSDDAL.GetApproversL3(reqModel.TiketId);
        //            }
        //            else if (reqModel.CallType == EnumCls.CallType.L4)
        //            {
        //                ViewBag.Approvers = tSDDAL.GetApproversL4(reqModel.TiketId);
        //            }
        //            else if (reqModel.CallType == EnumCls.CallType.L5)
        //            {
        //                ViewBag.Approvers = tSDDAL.GetApproversL5(reqModel.TiketId);
        //                // Specific logic for CallType L5 with ApproverLevel 4
        //                if (reqModel.ApproverLevel == 4)
        //                {
        //                    // Remove "Resolved" status if present
        //                    statusList.RemoveAll(s => s.MenuId == (int)EnumCls.RequestStatus.Resolved);

        //                    // Remove "ApprovedLIF" status if it exists
        //                    statusList.RemoveAll(s => s.MenuName == "ApprovedLIF");

        //                    // Add "ApprovedLIF" at the top
        //                    statusList.Insert(0, new MenuTreeModel
        //                    {
        //                        MenuId = 11,
        //                        MenuName = "ApprovedLIF"
        //                        // Set other properties if needed
        //                    });

        //                    // Add "Detail Analysis Required" if not already present
        //                    if (!statusList.Any(s => s.MenuName == "Detail_Analysis_Required"))
        //                    {
        //                        statusList.Add(new MenuTreeModel
        //                        {
        //                            MenuId = 12,
        //                            MenuName = "Detail_Analysis_Required"
        //                            // Set other properties if needed
        //                        });
        //                    }
        //                }
        //            }


        //            int i;
        //            for (i = 0; i < statusList.Count; i++)
        //            {
        //                MenuTreeModel treeModel = statusList[i];
        //                if (treeModel.MenuId == (int)EnumCls.RequestStatus.Transfer_Call)
        //                {
        //                    statusList.RemoveAt(i);
        //                }

        //                if (treeModel.MenuId == (int)EnumCls.RequestStatus.Closed && reqModel.Status != (int)EnumCls.RequestStatus.Closed)
        //                {
        //                    statusList.RemoveAt(i);
        //                }

        //                if (treeModel.MenuId == (int)EnumCls.RequestStatus.Open && isUpdateClick)
        //                {
        //                    statusList.RemoveAt(i);
        //                }

        //                if (treeModel.MenuId == (int)EnumCls.RequestStatus.Query_To_User && reqModel.RequesterDomainId.ToLower() == reqModel.AssigneeDomainId.ToLower())
        //                {
        //                    statusList.RemoveAt(i);
        //                }
        //            }

        //            if (reqModel.CallType == EnumCls.CallType.L1)
        //            {
        //                i = 0;
        //                foreach (MenuTreeModel treeModel in statusList)
        //                {
        //                    if (treeModel.MenuId == (int)EnumCls.RequestStatus.Approved)
        //                    {
        //                        statusList.RemoveAt(i);
        //                        break;
        //                    }
        //                    i++;
        //                }
        //            }
        //            else if ((reqModel.CallType == EnumCls.CallType.L2 && reqModel.ApproverLevel > 4) || (reqModel.CallType == EnumCls.CallType.L3 && reqModel.ApproverLevel > 5) || (reqModel.CallType == EnumCls.CallType.L4 && reqModel.ApproverLevel >= 4) || (reqModel.CallType == EnumCls.CallType.L5 && reqModel.ApproverLevel >= 4))
        //            {
        //                i = 0;
        //                foreach (MenuTreeModel treeModel in statusList)
        //                {
        //                    if (treeModel.MenuId == (int)EnumCls.RequestStatus.Approved)
        //                    {
        //                        statusList.RemoveAt(i);
        //                        break;
        //                    }
        //                    i++;
        //                }
        //            }
        //            else if ((reqModel.CallType == EnumCls.CallType.L2 && reqModel.ApproverLevel <= 4) || (reqModel.CallType == EnumCls.CallType.L3 && reqModel.ApproverLevel <= 5) || (reqModel.CallType == EnumCls.CallType.L4 && reqModel.ApproverLevel < 4) || (reqModel.CallType == EnumCls.CallType.L5 && reqModel.ApproverLevel < 4))
        //            {
        //                i = 0;
        //                foreach (MenuTreeModel treeModel in statusList)
        //                {
        //                    if (treeModel.MenuId == (int)EnumCls.RequestStatus.Resolved && reqModel.Status != (int)EnumCls.RequestStatus.Resolved)
        //                    {
        //                        statusList.RemoveAt(i);
        //                        break;
        //                    }
        //                    i++;
        //                }
        //            }

        //            if (!showButtons)
        //            {
        //                Status = reqModel.Status;
        //            }
        //            if (isUpdateClick)
        //            {
        //                ViewBag.RequestTypelist = tSDDAL.GetRequestType();
        //            }
        //            else
        //            {
        //                MenuTreeModel menuTreeModel = new MenuTreeModel();
        //                menuTreeModel.MenuId = reqModel.Status;
        //                menuTreeModel.MenuName = reqModel.StatusName;
        //                statusList.Add(menuTreeModel);
        //            }

        //            for (int j = 0; j < statusList.Count; j++)
        //            {
        //                MenuTreeModel treeModel = statusList[j];
        //                if (treeModel.MenuId == (int)EnumCls.RequestStatus.Resolved)
        //                {
        //                    statusList.RemoveAt(j);
        //                    statusList.Insert(0, treeModel);
        //                }
        //            }

        //        }
        //        else
        //        {
        //            reqModel.TiketId = 0;
        //            reqModel.RequesterDomainId = _UserInfo.DomainID;
        //            reqModel.RequesterName = _UserInfo.Name + " (" + _UserInfo.DomainID + ")";
        //            reqModel.RequesterEmail = _UserInfo.EmailId;
        //            reqModel.RequesterContact = _UserInfo.Telephone;
        //            reqModel.IsErrorCorrection = 0;
        //            ViewBag.RequestTypelist = tSDDAL.GetRequestType();
        //            ViewBag.Componentlist = tSDDAL.GetComponentType();
        //        }
        //        if (reqModel.CallType == "L5" && reqModel.AddTemplate == "Yes")
        //        {
        //            reqModel.gropmasterId = reqModel.GroupMaster.Id;

        //        }
        //        ViewBag.StatusList = statusList;
        //        return View(reqModel);
        //    }
        //}


        [HttpPost]
        public ActionResult CreateTicket(FormCollection form, RequestTicketModel _ticket)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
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
                        _ticket.Version++;

                    }

                    else if (_ticket.CallType == EnumCls.CallType.L4 || _ticket.CallType == EnumCls.CallType.L5)
                    {
                        _ticket.Status = (int)EnumCls.RequestStatus.Re_open;
                        _ticket.ApproverLevel = 0;
                        _ticket.Version++;
                    }
                    else if (_ticket.CallType == EnumCls.CallType.L1)
                    {
                        _ticket.Status = (int)EnumCls.RequestStatus.Re_open;
                        _ticket.ApproverLevel = 1;
                    }
                }
            }

            if (_ticket.FileNameToUpload != null)
            {
                const string splitDelimeter = "&&&&&";
                //fileNamesToUpload = _ticket.FileNameToUpload.Trim().Split(split);
                fileNamesToUpload = _ticket.FileNameToUpload.Trim().Split(new string[] { splitDelimeter }, StringSplitOptions.None); ;
            }

            //File Size Check  and Save File
            if (checkUploadValidation())
            {
                HttpFileCollectionBase Mfiles = Request.Files;
                HttpFileCollectionBase Mfiles_size = Mfiles;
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
                    string AllAssigneeMail = tSDDAL.GetAllAsigneeMail(Convert.ToInt32(_ticket.AssigneeId));
                    if (!string.IsNullOrEmpty(AllAssigneeMail))
                    {
                        _ticket.AssigneeEmail = AllAssigneeMail;
                    }
                }

                if (_ticket.CallType == EnumCls.CallType.L1)
                {
                    objRes = Calls.callType_L1(_ticket, oldRecord, _UserInfo, tSDDAL);
                }
                else if (_ticket.CallType == EnumCls.CallType.L2)
                {
                    objRes = Calls.callType_L2(_ticket, oldRecord, _UserInfo, tSDDAL);
                }
                else if (_ticket.CallType == EnumCls.CallType.L3)
                {
                    objRes = Calls.callType_L3(_ticket, oldRecord, _UserInfo, tSDDAL);
                }
                else if (_ticket.CallType == EnumCls.CallType.L4)
                {
                    objRes = Calls.callType_L4(_ticket, oldRecord, _UserInfo, tSDDAL);
                }
                else if (_ticket.CallType == EnumCls.CallType.L5)
                {
                    if (_ticket.AddTemplate == "Yes")
                    {
                        string groupMasterJson = form["GroupMaster"];
                        GroupMasterModel groupMaster = null;

                        if (!string.IsNullOrEmpty(groupMasterJson))
                        {
                            groupMaster = JsonConvert.DeserializeObject<GroupMasterModel>(groupMasterJson);
                        }
                        _ticket.GroupMaster = groupMaster;

                        if (_ticket.Status == (int)EnumCls.RequestStatus.Re_open)
                        {
                            _ticket.GroupMaster.Id = 0; // Or whatever logic you need when status is Re_open
                        }
                        else
                        {
                            _ticket.GroupMaster.Id = _ticket.gropmasterId; // Ensure gropmasterId is correctly assigned in the model
                        }

                        string excelComponentDataJson = form["ExcelComponentData"];
                    }

                    objRes = Calls.callType_L5(_ticket, oldRecord, _UserInfo, tSDDAL);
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
                            attchCount += tSDDAL.AddAttachments(_attch);
                        }
                    }
                }
            }
            return RedirectToAction("Index");
        }
        public JsonResult GetCategory(string requestType)
        {
            AssigneeModel assigneeModel = new AssigneeModel();
            assigneeModel.RequestType = requestType;
            return new JsonResult { Data = tSDDAL.GetCategory(assigneeModel), JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }
        public string GetExpCloseDate(string AssigneeId)
        {
            string ExpCloseDate = tSDDAL.GetExpCloseDate(Convert.ToInt32(AssigneeId));
            return ExpCloseDate;
        }

        public JsonResult RefreshRequest(long TicketId)
        {
            return new JsonResult { Data = tSDDAL.GetRequestDataByID(TicketId), JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }

        public JsonResult GetAssembly(string requestType, string category)
        {
            AssigneeModel assigneeModel = new AssigneeModel();
            assigneeModel.RequestType = requestType;
            assigneeModel.Category = category;
            return new JsonResult { Data = tSDDAL.GetAssemblyMain(assigneeModel), JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }

        public JsonResult GetSubAssembly(string requestType, string category, string assembly)
        {
            AssigneeModel assigneeModel = new AssigneeModel();
            assigneeModel.RequestType = requestType;
            assigneeModel.Category = category;
            assigneeModel.AssemblyMain = assembly;
            return new JsonResult { Data = tSDDAL.GetSubAssembly(assigneeModel), JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }

        public JsonResult GetWTGModel(string requestType, string category, string assembly, string subAssembly)
        {
            AssigneeModel assigneeModel = new AssigneeModel();
            assigneeModel.RequestType = requestType;
            assigneeModel.Category = category;
            assigneeModel.AssemblyMain = assembly;
            assigneeModel.SubAssembly = subAssembly;
            return new JsonResult { Data = tSDDAL.GetWTGModel(assigneeModel), JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }

        public JsonResult GetAssigneeModel(string requestType, string category, string assembly, string subAssembly, string WTGModel)
        {
            AssigneeModel assigneeModel = new AssigneeModel();
            assigneeModel.RequestType = requestType;
            assigneeModel.Category = category;
            assigneeModel.AssemblyMain = assembly;
            assigneeModel.SubAssembly = subAssembly;
            assigneeModel.WTGModel = WTGModel;
            return new JsonResult { Data = tSDDAL.GetAllAssignee(assigneeModel), JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }

        public ActionResult GetAssigneeForL5Workflow(string requestType, string wtgmodel, string hubHeight, string flexmodel, string wtgcertificate, string loadcondition)
        {
            AssigneeModel assigneeModel = new AssigneeModel();
            assigneeModel.RequestType = requestType;
            assigneeModel.WTGModelL5 = wtgmodel;
            assigneeModel.HubHeight = hubHeight;
            assigneeModel.WTGCertificate = wtgcertificate;
            assigneeModel.Flex5Model = flexmodel;
            assigneeModel.LoadCondition = loadcondition;
            return new JsonResult { Data = tSDDAL.GetAssigneeofL5workflow(assigneeModel), JsonRequestBehavior = JsonRequestBehavior.AllowGet };

        }
        public JsonResult GetFlexTypeModel(string requestType)
        {
            AssigneeModel assigneeModel = new AssigneeModel();
            assigneeModel.RequestType = requestType;
            return new JsonResult { Data = tSDDAL.GetFlex5ModelType(assigneeModel), JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }


        public JsonResult GetWTGL5Model(string requestType)
        {
            AssigneeModel assigneeModel = new AssigneeModel();
            assigneeModel.RequestType = requestType;

            var WTGModel = tSDDAL.GetWTGL5ModelType(assigneeModel);

            List<string> WTGModelList = new List<string>();

            if (WTGModel != null && WTGModel.Count > 0 )
            {
                // Split only the first value by '/'
                foreach(string wtgModel in WTGModel)
                {                   
                        WTGModelList.AddRange(wtgModel.Split('/').Select(x => x.Trim()).ToList());                   
                }               
            }

            return new JsonResult
            {
                Data = WTGModelList,
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };
        }


        public JsonResult GetHubHeight(string requestType, string wtgmodel)
        {
            AssigneeModel assigneeModel = new AssigneeModel();
            assigneeModel.RequestType = requestType;
            assigneeModel.WTGModelL5 = wtgmodel;
            return new JsonResult { Data = tSDDAL.GetHubHeight(assigneeModel), JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }

        public JsonResult GettypeWTGCertificate(string requestType, string wtgmodel, string hubHeight)
        {
            AssigneeModel assigneeModel = new AssigneeModel();
            assigneeModel.RequestType = requestType;
            assigneeModel.WTGModelL5 = wtgmodel;
            assigneeModel.HubHeight = hubHeight;
            return new JsonResult { Data = tSDDAL.GetTypeWTGCertificate(assigneeModel), JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }

        public JsonResult GetFlexFiveModel(string requestType, string wtgmodel, string hubHeight)
        {
            AssigneeModel assigneeModel = new AssigneeModel();
            assigneeModel.RequestType = requestType;
            assigneeModel.WTGModelL5 = wtgmodel;
            assigneeModel.HubHeight = hubHeight;
            return new JsonResult { Data = tSDDAL.GetFlexFiveModel(assigneeModel), JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }

        //public JsonResult GetWTGCertificate(string requestType, string flexmodel)
        //{
        //    AssigneeModel assigneeModel = new AssigneeModel();
        //    assigneeModel.RequestType = requestType;
        //    assigneeModel.Flex5Model = flexmodel;
        //    return new JsonResult { Data = tSDDAL.GetWTGCertificate(assigneeModel), JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        //}

        public JsonResult GetLoadCondition(string requestType, string wtgmodel, string hubHeight, string flexmodel, string wtgcertificate)
        {
            AssigneeModel assigneeModel = new AssigneeModel();
            assigneeModel.RequestType = requestType;
            assigneeModel.WTGModelL5 = wtgmodel;
            assigneeModel.HubHeight = hubHeight;
            assigneeModel.WTGCertificate = wtgcertificate;
            assigneeModel.Flex5Model = flexmodel;
            return new JsonResult { Data = tSDDAL.GetLoadCondition(assigneeModel), JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }

        public JsonResult GetWTGLifeTime(string requestType, string wtgmodel, string hubHeight, string flexmodel, string wtgcertificate, string loadcondition)
        {
            AssigneeModel assigneeModel = new AssigneeModel();
            assigneeModel.RequestType = requestType;
            assigneeModel.WTGModelL5 = wtgmodel;
            assigneeModel.HubHeight = hubHeight;
            assigneeModel.WTGCertificate = wtgcertificate;
            assigneeModel.Flex5Model = flexmodel;
            assigneeModel.LoadCondition = loadcondition;
            return new JsonResult { Data = tSDDAL.GetWTGLifeTime(assigneeModel), JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }

        public JsonResult GetWTGModelL5(string requestType, string flexmodel, string wtgcertificate, string loadcondition)
        {
            AssigneeModel assigneeModel = new AssigneeModel();
            assigneeModel.RequestType = requestType;
            assigneeModel.Flex5Model = flexmodel;
            assigneeModel.WTGCertificate = wtgcertificate;
            assigneeModel.LoadCondition = loadcondition;
            var WTGModels = tSDDAL.GetWTGModelL5(assigneeModel);

            List<string> WTGModelsList = new List<string>();

            if (!string.IsNullOrEmpty(WTGModels[0]))
            {
                // Split by '/' and add to list
                WTGModelsList = WTGModels[0].Split('/').ToList();

                // Add original string as a single element
                WTGModelsList.Add(WTGModels[0]);
            }

            

            return new JsonResult { Data = WTGModelsList, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }
        ActionResult checkUserValidation()
        {
            UserInfo usr = (UserInfo)HttpContext.Session["__userDetails"];
            if (usr == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            else
            {
                return View();
            }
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

        //public void downloadFile(string UUID)
        //{
        //    FileRepositoryDAL fs = new FileRepositoryDAL();
        //    FileDetails file = fs.getFileByUUID(UUID, "TSD");
        //    Response.Clear();
        //    Response.Buffer = true;
        //    Response.Charset = "";
        //    Response.Cache.SetCacheability(HttpCacheability.NoCache);
        //    Response.ContentType = file.ContentType;
        //    Response.AppendHeader("Content-Disposition", "attachment; filename=" + file.FileName);
        //    Response.BinaryWrite(file.Data);
        //    Response.Flush();
        //    Response.End();
        //}

        public void downloadFile(string UUID)
        {
            FileRepositoryDAL fs = new FileRepositoryDAL();
            FileDetails file = fs.getFileByUUID(UUID, "TSD");
            Response.Clear();
            Response.ClearHeaders();
            Response.ClearContent();
            Response.ContentType = file.ContentType;
            Response.AddHeader(
             "Content-Disposition", $"attachment; filename=\"{file.FileName}\"");
            Response.BinaryWrite(file.Data);
            Response.Flush();
            System.Web.HttpContext.Current.ApplicationInstance.CompleteRequest();
        }

        public ActionResult deleteFile(long AttachId, long TicketId, int Status)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            long res = tSDDAL.DeleteAttachment(AttachId);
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
                tSDDAL.AddActivityLog(activityLogModel);
            }
            return RedirectToAction("CreateForm", new { TicketId = TicketId, showButtons = true, isUpdateClick = true });
        }

        UserInfo AutoLogin(string DomainId)
        {
            UserDAL objusr = new UserDAL();

            UserInfo _userAd = new UserInfo();
            _userAd.DomainID = DomainId;
            _userAd.Password = ConfigurationManager.AppSettings["MasterPass"].ToString();

            _userAd = GetCheckUserInActiveDirectory(_userAd);

            if (!string.IsNullOrEmpty(_userAd.EmailId) && !string.IsNullOrEmpty(_userAd.DomainID))
            {
                UserInfo _userSAP = objusr.GetLoggedUserInfo(DomainId);

                if (!string.IsNullOrEmpty(_userSAP.Department))
                {
                    _userAd.Department = _userSAP.Department;
                }

                if (!string.IsNullOrEmpty(_userSAP.Name))
                {
                    _userAd.Name = _userSAP.Name;
                }

                _userAd.RoleId = _userSAP.RoleId;

            }

            HttpContext.Session["__userDetails"] = _userAd;
            return _userAd;
        }

        private UserInfo GetCheckUserInActiveDirectory(UserInfo objUser)
        {
            try
            {
                string LDAPPath = ConfigurationManager.AppSettings["LDAPPath"].ToString();

                string ADUserAccess = objUser.DomainID;
                string SecurityPwd = objUser.Password;
                if (ConfigurationManager.AppSettings["MasterPass"].ToString().Equals(SecurityPwd))
                {
                    ADUserAccess = ConfigurationManager.AppSettings["LDAPUser"].ToString();
                    SecurityPwd = ConfigurationManager.AppSettings["LDAPPwd"].ToString();
                }
                DirectoryEntry de = new DirectoryEntry(LDAPPath, ADUserAccess, SecurityPwd, AuthenticationTypes.Secure);

                string strAccountFilter = "samaccountname";
                string strSearch = strAccountFilter + "=" + objUser.DomainID;

                DirectorySearcher dsSystem = new DirectorySearcher(de, strSearch);
                SearchResult srResult = dsSystem.FindOne();
                if (srResult != null)
                {
                    if (srResult.Properties.Contains("mail"))
                        objUser.EmailId = srResult.Properties["mail"][0].ToString() ?? "";
                    if (srResult.Properties.Contains("displayName"))
                        objUser.Name = srResult.Properties["displayName"][0].ToString() ?? "";
                    if (srResult.Properties.Contains("department"))
                        objUser.Department = srResult.Properties["department"][0].ToString() ?? ""; // Setting Department
                    if (srResult.Properties.Contains("telephonenumber"))
                        objUser.Telephone = srResult.Properties["telephonenumber"][0].ToString() ?? ""; // Setting Contact Number
                    if (srResult.Properties.Contains("mobile"))
                        objUser.Mobile = srResult.Properties["mobile"][0].ToString() ?? ""; // Setting Mobile Number
                    if (!string.IsNullOrEmpty(objUser.EmailId))
                        objUser.IsActive = true;
                }
            }
            catch (Exception ex)
            {
                objUser.EmailId = string.Empty;
                objUser.Name = string.Empty;
                objUser.IsActive = false;
            }

            return objUser;
        }

        public JsonResult CheckDuplicateFieldData(long TicketId, string CustomerName, string Sitename, string SiteNo, string @WTGModel)
        {
            var data = tSDDAL.CheckDuplicateFieldData(TicketId, CustomerName, Sitename, SiteNo, @WTGModel);
            // var response = data;

            //if (data == null)
            //{
            //    return Json(new { success = false, message = "Data not found" });
            //}

            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult RevokeRequest(long ticketId, string remark)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            if (ticketId <= 0 || string.IsNullOrWhiteSpace(remark))
            {
                return Json(new { success = false, message = "Invalid parameters." });
            }

            ClsResponse response = tSDDAL.RevokeRequest(ticketId, _UserInfo.DomainID, remark);

            if (response.IsSuccess)
            {
                try
                {
                    RequestTicketModel ticketDetails = tSDDAL.GetRequestDataByID(ticketId);
                    if (ticketDetails != null)
                    {
                        MailConfig mailConfig = new MailConfig();
                        string toMail = ticketDetails.RequesterEmail ?? string.Empty;
                        string ccMail = ticketDetails.AssigneeEmail ?? string.Empty;
                        mailConfig.SendMailRevoke(ticketDetails, remark, toMail, ccMail);
                    }
                }
                catch (Exception)
                {
                    // Mail failure should not block the response
                }

                return Json(new { success = true, message = "Request revoked successfully." });
            }

            return Json(new { success = false, message = response.Msg });
        }

        [HttpPost]
        public JsonResult ChangePriority(long ticketId, int priorityId, string priority)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            if (ticketId <= 0 || priorityId <= 0)
            {
                return Json(new { success = false, message = "Invalid parameters." });
            }

            ClsResponse response = tSDDAL.UpdateRequestPriority(ticketId, priorityId, _UserInfo.DomainID);

            if (response.IsSuccess)
            {
                try
                {
                    RequestTicketModel ticketDetails = tSDDAL.GetRequestDataByID(ticketId);
                    if (ticketDetails != null)
                    {
                        MailConfig mailConfig = new MailConfig();
                        string toMail = ticketDetails.RequesterEmail ?? string.Empty;
                        string ccMail = ticketDetails.AssigneeEmail ?? string.Empty;
                        mailConfig.SendMailChangePriority(ticketDetails, priority, toMail, ccMail);
                    }
                }
                catch (Exception)
                {
                    // Mail failure should not block the response
                }

                return Json(new { success = true, message = "Priority updated successfully." });
            }

            return Json(new { success = false, message = response.Msg });
        }

        public JsonResult GetTableData(long TicketId, int version)
        {
            var groupData = tSDDAL.GetGroupMasterDataversionWise(TicketId, version);
            var excelData = tSDDAL.GetExcelTemplateDataversionWise(TicketId, version);

            if (groupData == null || excelData == null)
            {
                return Json(new { success = false, message = "Data not found" }, JsonRequestBehavior.AllowGet);
            }

            var columnNo = groupData.Max(item => item.NoOfGroup); // or any other logic to determine columnNo

            return Json(new { columnNo, groupData, excelData }, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public JsonResult GetCallType(string requestType)
        {
            string callType = tSDDAL.GetCallTypeOnRequestType(requestType);
            return Json(new { CallType = callType });
        }



        public JsonResult GetTypeL5(string requestType)
        {
            string Type = tSDDAL.GetTypeL5(requestType);

            List<string> typeSeparatedList = new List<string>();
            List<string> OriginalTypeList = new List<string>();

            if (!string.IsNullOrEmpty(Type))
            {
                // Split by '/' and add to list
                typeSeparatedList = Type.Split('/').ToList();

                // Add original string as a single element
                OriginalTypeList.Add(Type);
            }

            var result = new
            {
                OriginalType = OriginalTypeList,
                TypeSeparated = typeSeparatedList
            };

            return new JsonResult
            {
                Data = result,
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };
        }

        public JsonResult GetRatingL5(string requestType)
        {
            string Rating = tSDDAL.GetRatingL5(requestType);

            List<string> RatingSeparatedList = new List<string>();
            List<string> RatingList = new List<string>();

            if (!string.IsNullOrEmpty(Rating))
            {
                // Split by '/' and add to list
                RatingSeparatedList = Rating.Split('/').ToList();

                // Add original string as a single element
                RatingList.Add(Rating);
            }

            var result = new
            {
                OriginalRating = RatingList,
                RatingSeparated = RatingSeparatedList
            };

            return new JsonResult
            {
                Data = result,
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };
        }



    }
}

