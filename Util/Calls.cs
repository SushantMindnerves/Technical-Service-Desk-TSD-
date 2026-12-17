using Microsoft.AspNet.Identity;
using System;
using TSD.DAL;
using TSD.Models;

namespace TSD.Util
{
    public class Calls
    {
        public static ClsResponse callType_L1(RequestTicketModel _ticket, RequestTicketModel oldRecord, UserInfo _UserInfo, TSDDAL tSDDAL)
        {
            string logDesc = "";
            int selectedStatus = _ticket.Status;

            ClsResponse objRes = new ClsResponse();

            if (_ticket.Status == (int)EnumCls.RequestStatus.Re_categorize_Request)
            {
                _ticket.Status = (int)EnumCls.RequestStatus.Open;
                _ticket.WTGModel = _ticket.SingleWTGModel;
                _ticket.SubAssembly = _ticket.SingleSubAssembly;
            }

            if (_ticket.Status == (int)EnumCls.RequestStatus.Query_To_User)
            {
                _ticket.AssigneeQueryDomainId = _ticket.AssigneeDomainId;
                _ticket.AssigneeRemark1 = _ticket.AssigneeQuery;
            }

            if (_ticket.RequesterDomainId == _UserInfo.DomainID && _ticket.Status == (int)EnumCls.RequestStatus.Query_To_User)
            {
                _ticket.Status = (int)EnumCls.RequestStatus.InProgress;
                _ticket.AssigneeRemark1 = _ticket.AnswerQuery;
                logDesc = "Ticket Updated By  " + _UserInfo.Name + "(" + _UserInfo.DomainID + ")";
            }

            _ticket.ModifiedBy = _UserInfo.Name + '(' + _UserInfo.DomainID + ')';

            //Create Tick
            objRes = tSDDAL.SubmitTicketDetails(_ticket);



            if (objRes.Id > 0)
            {
                #region new stored in table 
                objRes.IsSuccess = true;
                if (_ticket.TiketId <= 0)
                {
                    _ticket.AssigneeRemark1 = _ticket.RequestDiscription;
                }
                #endregion
                _ticket.TiketId = objRes.Id;
                objRes.Msg = AddActivityLogAndSendMail(_ticket, oldRecord, _UserInfo, tSDDAL, objRes, logDesc, selectedStatus);
            }
            else
            {
                objRes.IsWarn = true;
                objRes.Msg = "Something went Wrong!! Ticket Not Raised.";
            }
            return objRes;
        }

        public static ClsResponse callType_L2(RequestTicketModel _ticket, RequestTicketModel oldRecord, UserInfo _UserInfo, TSDDAL tSDDAL)
        {
            ClsResponse objRes = new ClsResponse();
            string logDesc = "";
            int selectedStatus = _ticket.Status;

            if (_ticket.Status == (int)EnumCls.RequestStatus.Query_To_User)
            {
                _ticket.AssigneeQueryDomainId = _ticket.AssigneeDomainId;
                _ticket.AssigneeRemark1 = _ticket.AssigneeQuery;
            }

            if (_ticket.Status == (int)EnumCls.RequestStatus.Re_categorize_Request)
            {
                if (_ticket.TiketId > 0)
                {
                    _ticket.WTGModel = _ticket.SingleWTGModel;
                    _ticket.SubAssembly = _ticket.SingleSubAssembly;
                }

                _ticket.Status = (int)EnumCls.RequestStatus.Open;
                AssigneeModel assigneeModel = tSDDAL.GetAssigneByApproverLevel(1, _ticket.AssigneeId);
                _ticket.ApproverLevel = assigneeModel.SCMApproverLevel;
                _ticket.AssigneeDomainId = assigneeModel.SCMDomainId;
                _ticket.AssigneeEmail = assigneeModel.SCMEmail;
                _ticket.Assignee = assigneeModel.SCMQAName;
                _ticket.SLADays = assigneeModel.SCMSLA;
                _ticket.AssigneeRemark1 = "";
                _ticket.SMEDomainId = "";
                _ticket.SMEEmail = "";
                _ticket.SMEApproverLevel = 0;

            }
            else if (_ticket.Status == (int)EnumCls.RequestStatus.Approved && _ticket.Status != (int)EnumCls.RequestStatus.Query_To_User)
            {
                if (_ticket.ApproverLevel < 4)
                {
                    _ticket.ApproverLevel = _ticket.ApproverLevel + 1;
                    _ticket.Status = (int)EnumCls.RequestStatus.Approved;
                    AssigneeModel assigneeModel = tSDDAL.GetAssigneByApproverLevel(_ticket.ApproverLevel, _ticket.AssigneeId);
                    _ticket.ApproverLevel = assigneeModel.ApproverLevel;
                    _ticket.AssigneeDomainId = assigneeModel.SMEDomainId;
                    _ticket.AssigneeEmail = assigneeModel.AssigneeEmail;
                    _ticket.Assignee = assigneeModel.SMEName;
                    _ticket.SLADays = assigneeModel.SLADays;
                }
                else if (_ticket.ApproverLevel == 4)
                {
                    _ticket.Status = (int)EnumCls.RequestStatus.Approved;
                    AssigneeModel assigneeModel = tSDDAL.GetAssigneByApproverLevel(1, _ticket.AssigneeId);
                    _ticket.ApproverLevel = 5;
                    _ticket.AssigneeDomainId = assigneeModel.SMEDomainId;
                    _ticket.AssigneeEmail = assigneeModel.AssigneeEmail;
                    _ticket.Assignee = assigneeModel.SMEName;
                    _ticket.SLADays = assigneeModel.SLADays;
                }

            }
            else if (_ticket.RequesterDomainId == _UserInfo.DomainID && _ticket.Status == (int)EnumCls.RequestStatus.Query_To_User)
            {
                _ticket.Status = (int)EnumCls.RequestStatus.Approved;
                _ticket.AssigneeRemark1 = _ticket.AnswerQuery;
                logDesc = "Ticket Updated By " + _UserInfo.Name + "(" + _UserInfo.DomainID + ")";
            }

            //Create Ticket
            if (_ticket.Status == (int)EnumCls.RequestStatus.Resolved)
            {
                SAPUser sAPUser = tSDDAL.GetSAPUser(_ticket.AssigneeId);
                _ticket.AssigneeEmail = _ticket.AssigneeEmail + "," + sAPUser.SAPUserEmail;
                _ticket.ApproverLevel = _ticket.ApproverLevel + 1;
            }

            objRes = tSDDAL.SubmitTicketDetailsL2(_ticket);


            if (objRes.Id > 0)
            {
                #region new stored in table 

                objRes.IsSuccess = true;
                if (_ticket.TiketId <= 0)
                {
                    _ticket.AssigneeRemark1 = _ticket.RequestDiscription;
                }
                #endregion
                _ticket.TiketId = objRes.Id;

                objRes.Msg = AddActivityLogAndSendMail(_ticket, oldRecord, _UserInfo, tSDDAL, objRes, logDesc, selectedStatus);

            }
            else
            {
                objRes.IsWarn = true;
                objRes.Msg = "Something went Wrong!! Ticket Not Raised.";
            }

            return objRes;
        }

        public static ClsResponse callType_L3(RequestTicketModel _ticket, RequestTicketModel oldRecord, UserInfo _UserInfo, TSDDAL tSDDAL)
        {
            ClsResponse objRes = new ClsResponse();
            string logDesc = "";
            int selectedStatus = _ticket.Status;

            if (_ticket.Status == (int)EnumCls.RequestStatus.Query_To_User)
            {
                _ticket.AssigneeQueryDomainId = _ticket.AssigneeDomainId;
                _ticket.AssigneeRemark1 = _ticket.AssigneeQuery;
            }

            if (_ticket.Status == (int)EnumCls.RequestStatus.Re_categorize_Request)
            {
                if (_ticket.TiketId > 0)
                {
                    _ticket.WTGModel = _ticket.SingleWTGModel;
                    _ticket.SubAssembly = _ticket.SingleSubAssembly;
                }

                _ticket.Status = (int)EnumCls.RequestStatus.Open;
                AssigneeModel assigneeModel = tSDDAL.GetAssigneByApproverLevel(1, _ticket.AssigneeId);
                _ticket.ApproverLevel = assigneeModel.SCMApproverLevel;
                _ticket.AssigneeDomainId = assigneeModel.SCMDomainId;
                _ticket.AssigneeEmail = assigneeModel.SCMEmail;
                _ticket.Assignee = assigneeModel.SCMQAName;
                _ticket.SLADays = assigneeModel.SCMSLA;
                _ticket.AssigneeRemark1 = "";
                _ticket.SMEDomainId = "";
                _ticket.SMEEmail = "";
                _ticket.SMEApproverLevel = 0;

            }
            else if (_ticket.RequesterDomainId == _UserInfo.DomainID && _ticket.Status == (int)EnumCls.RequestStatus.Query_To_User)
            {
                _ticket.Status = (int)EnumCls.RequestStatus.InProgress;
                _ticket.AssigneeRemark1 = _ticket.AnswerQuery;
                logDesc = "Ticket Updated By  " + _UserInfo.Name + "(" + _UserInfo.DomainID + ")";
            }
            else if (_ticket.Status == (int)EnumCls.RequestStatus.Approved && _ticket.TiketId > 0 && _ticket.Status != (int)EnumCls.RequestStatus.Query_To_User)
            {
                if (_ticket.ApproverLevel == 5)
                {
                    _ticket.ApproverLevel = _ticket.ApproverLevel + 1;
                    _ticket.Status = (int)EnumCls.RequestStatus.Approved;

                }
                else if (_ticket.ApproverLevel < 6)
                {
                    _ticket.ApproverLevel = _ticket.ApproverLevel + 1;
                    _ticket.Status = (int)EnumCls.RequestStatus.Approved;
                }

                if (_ticket.ApproverLevel > 3)
                {
                    AssigneeModel assigneeModelSME = tSDDAL.GetAssigneByApproverLevel(7, _ticket.AssigneeId);
                    _ticket.SMEDomainId = assigneeModelSME.SMEDomainId;
                    _ticket.SMEEmail = assigneeModelSME.AssigneeEmail;
                    _ticket.SMEApproverLevel = assigneeModelSME.ApproverLevel + 1;
                }



                AssigneeModel assigneeModel = tSDDAL.GetAssigneByApproverLevel((_ticket.ApproverLevel + 1), _ticket.AssigneeId);
                _ticket.ApproverLevel = assigneeModel.ApproverLevel;
                _ticket.AssigneeDomainId = assigneeModel.SMEDomainId;
                _ticket.AssigneeEmail = assigneeModel.AssigneeEmail;
                _ticket.Assignee = assigneeModel.SMEName;
                _ticket.SLADays = assigneeModel.SLADays;
            }

            if (_ticket.Status == (int)EnumCls.RequestStatus.Resolved)
            {
                SAPUser sAPUser = tSDDAL.GetSAPUser(_ticket.AssigneeId);
                _ticket.AssigneeEmail = _ticket.AssigneeEmail + "," + sAPUser.SAPUserEmail;
                _ticket.ApproverLevel = _ticket.ApproverLevel + 1;
            }

            //Create Ticket
            objRes = tSDDAL.SubmitTicketDetailsL3(_ticket);


            if (objRes.Id > 0)
            {
                #region new stored in table 
                objRes.IsSuccess = true;
                #endregion
                if (_ticket.TiketId <= 0)
                {
                    _ticket.AssigneeRemark1 = _ticket.RequestDiscription;
                }
                _ticket.TiketId = objRes.Id;

                oldRecord.TiketId = _ticket.TiketId;
                objRes.Msg = AddActivityLogAndSendMail(_ticket, oldRecord, _UserInfo, tSDDAL, objRes, logDesc, selectedStatus);

            }
            else
            {
                objRes.IsWarn = true;
                objRes.Msg = "Something went Wrong!! Ticket Not Raised.";
            }
            return objRes;
        }

        public static ClsResponse callType_L4(RequestTicketModel _ticket, RequestTicketModel oldRecord, UserInfo _UserInfo, TSDDAL tSDDAL)
        {
            ClsResponse objRes = new ClsResponse();
            string logDesc = "";
            int selectedStatus = _ticket.Status;

            if (_ticket.Status == (int)EnumCls.RequestStatus.Query_To_User)
            {
                _ticket.AssigneeQueryDomainId = _ticket.AssigneeDomainId;
                _ticket.AssigneeRemark1 = _ticket.AssigneeQuery;
            }

            if (_ticket.Status == (int)EnumCls.RequestStatus.Re_categorize_Request || _ticket.Status == (int)EnumCls.RequestStatus.Re_open)
            {
                if (_ticket.TiketId > 0)
                {
                    _ticket.WTGModel = _ticket.SingleWTGModel;
                    _ticket.SubAssembly = _ticket.SingleSubAssembly;
                }

                _ticket.Status = (int)EnumCls.RequestStatus.Open;
                int approverlevel = 0;
                while (true)
                {
                    AssigneeModel assigneeModel = tSDDAL.GetAssigneByApproverLevelL4(approverlevel, _ticket.AssigneeId);
                    if (!string.IsNullOrEmpty(assigneeModel.SMEDomainId))
                    {
                        _ticket.ApproverLevel = assigneeModel.ApproverLevel;
                        _ticket.AssigneeDomainId = assigneeModel.SMEDomainId;
                        _ticket.AssigneeEmail = assigneeModel.AssigneeEmail;
                        _ticket.Assignee = assigneeModel.SMEName;
                        _ticket.SLADays = assigneeModel.SLADays;
                        //  _ticket.AssigneeRemark1 = "";
                        _ticket.SMEDomainId = "";
                        _ticket.SMEEmail = "";
                        _ticket.SMEApproverLevel = 0;
                        break;
                    }
                    else
                    {
                        if (approverlevel < 4)
                        {
                            approverlevel++;
                        }
                        else
                        {
                            break;
                        }
                    }
                }

            }
            else if (_ticket.RequesterDomainId == _UserInfo.DomainID && _ticket.Status == (int)EnumCls.RequestStatus.Query_To_User)
            {
                _ticket.Status = (int)EnumCls.RequestStatus.InProgress;
                _ticket.AssigneeRemark1 = _ticket.AnswerQuery;
                logDesc = "Ticket Updated By  " + _UserInfo.Name + "(" + _UserInfo.DomainID + ")";
            }
            else if (_ticket.Status == (int)EnumCls.RequestStatus.Approved && _ticket.TiketId > 0 && _ticket.Status != (int)EnumCls.RequestStatus.Query_To_User)
            {
                while (true)
                {
                    if (_ticket.ApproverLevel < 4)
                    {
                        _ticket.ApproverLevel = _ticket.ApproverLevel + 1;
                        AssigneeModel assigneeModel = tSDDAL.GetAssigneByApproverLevelL4((_ticket.ApproverLevel), _ticket.AssigneeId);
                        if (!string.IsNullOrEmpty(assigneeModel.SMEDomainId))
                        {
                            _ticket.ApproverLevel = assigneeModel.ApproverLevel;
                            _ticket.AssigneeDomainId = assigneeModel.SMEDomainId;
                            _ticket.AssigneeEmail = assigneeModel.AssigneeEmail;
                            _ticket.Assignee = assigneeModel.SMEName;
                            _ticket.SLADays = assigneeModel.SLADays;
                            break;
                        }

                    }
                    else
                    {
                        break;
                    }
                }
            }
            else if (_ticket.Status == (int)EnumCls.RequestStatus.Resolved)
            {
                _ticket.ApproverLevel = _ticket.ApproverLevel + 1;
            }


            //Create Ticket
            objRes = tSDDAL.SubmitTicketDetailsL4(_ticket);
            // _ticket.AssigneeRemark1 = oldRecord.AssigneeRemark1;

            if (objRes.Id > 0)
            {
                #region new stored in table 
                objRes.IsSuccess = true;
                #endregion
                if (_ticket.TiketId <= 0)
                {
                    _ticket.AssigneeRemark1 = _ticket.RequestDiscription;
                }
                _ticket.TiketId = objRes.Id;

                oldRecord.TiketId = _ticket.TiketId;
                objRes.Msg = AddActivityLogAndSendMail(_ticket, oldRecord, _UserInfo, tSDDAL, objRes, logDesc, selectedStatus);

            }
            else
            {
                objRes.IsWarn = true;
                objRes.Msg = "Something went Wrong!! Ticket Not Raised.";
            }
            return objRes;
        }

        //public static ClsResponse callType_L5(RequestTicketModel _ticket, RequestTicketModel oldRecord, UserInfo _UserInfo, TSDDAL tSDDAL)
        //{
        //    ClsResponse objRes = new ClsResponse();
        //    string logDesc = "";
        //    int selectedStatus = _ticket.Status;

        //    if (_ticket.Status == (int)EnumCls.RequestStatus.Query_To_User)
        //    {
        //        _ticket.AssigneeQueryDomainId = _ticket.AssigneeDomainId;
        //        _ticket.AssigneeRemark1 = _ticket.AssigneeQuery;
        //    }

        //    if (_ticket.Status == (int)EnumCls.RequestStatus.Re_categorize_Request || _ticket.Status == (int)EnumCls.RequestStatus.Re_open)
        //    {
        //        if (_ticket.TiketId > 0)
        //        {
        //            _ticket.LoadCondition = _ticket.WTGLifetime;
        //            _ticket.LoadCondition = _ticket.LoadCondition;
        //        }

        //        _ticket.Status = (int)EnumCls.RequestStatus.Open;
        //        int approvallevel = 0;
        //        while (true)
        //        {
        //            if (_ticket.ApproverLevel < 4)
        //            {
        //                //_ticket.Version++; // Increment the version count

        //                _ticket.ApproverLevel = _ticket.ApproverLevel + 1;
        //                AssigneeModel assigneeModel = tSDDAL.GetAssigneByApproverLevelL5(_ticket.ApproverLevel, _ticket.AssigneeId);

        //                if (!string.IsNullOrEmpty(assigneeModel.SMEDomainId))
        //                {
        //                    UpdateTicketWithAssigneeDetails(_ticket, assigneeModel);
        //                    break;
        //                }

        //                else if (assigneeModel != null && !string.IsNullOrEmpty(assigneeModel.SCMDomainId))
        //                {
        //                    // If SME domainId is null, get the SCQMA ID and update the ticket
        //                    _ticket.ApproverLevel = assigneeModel.ApproverLevel;  // Set the current approver level
        //                    _ticket.AssigneeDomainId = assigneeModel.SCMDomainId;
        //                    _ticket.AssigneeEmail = assigneeModel.SCMEmail;
        //                    _ticket.Assignee = assigneeModel.SCMQAName;
        //                    _ticket.SLADays = assigneeModel.SCMSLA;
        //                    // Optionally, you may want to perform additional updates or actions here

        //                    // Break the loop
        //                    break;
        //                }

        //            }
        //            else
        //            {
        //                break;
        //            }
        //        }
        //    }

        //    else if (_ticket.RequesterDomainId == _UserInfo.DomainID && _ticket.Status == (int)EnumCls.RequestStatus.Query_To_User)
        //    {
        //        _ticket.Status = (int)EnumCls.RequestStatus.InProgress;
        //        _ticket.Version++;
        //        _ticket.AssigneeRemark1 = _ticket.AnswerQuery;
        //        logDesc = "Ticket Updated By  " + _UserInfo.Name + "(" + _UserInfo.DomainID + ")";
        //    }
        //    else if (_ticket.Status == (int)EnumCls.RequestStatus.Approved && _ticket.TiketId > 0 && _ticket.Status != (int)EnumCls.RequestStatus.Query_To_User)
        //    {
        //        while (true)
        //        {
        //            if (_ticket.ApproverLevel < 4)
        //            {
        //                _ticket.ApproverLevel = _ticket.ApproverLevel + 1;


        //                AssigneeModel assigneeModel = tSDDAL.GetAssigneByApproverLevelL5((_ticket.ApproverLevel), _ticket.AssigneeId);
        //                if (!string.IsNullOrEmpty(assigneeModel.SMEDomainId))
        //                {
        //                    _ticket.ApproverLevel = assigneeModel.ApproverLevel;
        //                    _ticket.AssigneeDomainId = assigneeModel.SMEDomainId;
        //                    _ticket.AssigneeEmail = assigneeModel.AssigneeEmail;
        //                    _ticket.Assignee = assigneeModel.SMEName;
        //                    _ticket.SLADays = assigneeModel.SLADays;
        //                    break;
        //                }

        //            }
        //            else
        //            {
        //                break;
        //            }
        //        }
        //    }
        //    //else if (_ticket.Status == (int)EnumCls.RequestStatus.Resolved)
        //    //{
        //    //    _ticket.ApproverLevel = _ticket.ApproverLevel + 1;
        //    //}
        //    else if (_ticket.Status == (int)EnumCls.RequestStatus.ApprovedLIF)
        //    {
        //        _ticket.ApproverLevel = _ticket.ApproverLevel + 1;
        //       // _ticket.ApproverLevel++;
        //    }

        //    //Create Ticket
        //    objRes = tSDDAL.SubmitTicketDetailsL5(_ticket, _UserInfo);

        //    if (objRes.Id > 0)
        //    {
        //        #region new stored in table 
        //        objRes.IsSuccess = true;
        //        #endregion
        //        if (_ticket.TiketId <= 0)
        //        {
        //            _ticket.AssigneeRemark1 = _ticket.RequestDiscription;
        //        }
        //        _ticket.TiketId = objRes.Id;

        //        oldRecord.TiketId = _ticket.TiketId;
        //        objRes.Msg = AddActivityLogAndSendMail(_ticket, oldRecord, _UserInfo, tSDDAL, objRes, logDesc, selectedStatus);

        //    }
        //    //else if (_ticket.CallType == "L5" && objRes.Id == -1)
        //    //{
        //    //    objRes.IsWarn = true;
        //    //    objRes.Msg = $"For respective Customer Name : {_ticket.CustomerName}, Site Name: {_ticket.SiteName}, Site No: {_ticket.SiteNo} ticket is already available please check. ";
        //    //}
        //    else
        //    {
        //        objRes.IsWarn = true;
        //        objRes.Msg = "Something went Wrong!! Ticket Not Raised.";
        //    }

        //    return objRes;
        //}
        public static ClsResponse callType_L5(RequestTicketModel _ticket, RequestTicketModel oldRecord, UserInfo _UserInfo, TSDDAL tSDDAL)
        {
            ClsResponse objRes = new ClsResponse();
            string logDesc = "";
            int selectedStatus = _ticket.Status;

            if (_ticket.Status == (int)EnumCls.RequestStatus.Query_To_User)
            {
                _ticket.AssigneeQueryDomainId = _ticket.AssigneeDomainId;
                _ticket.AssigneeQueryName = _ticket.Assignee;
                _ticket.AssigneeQueryEmail = _ticket.AssigneeEmail;
                _ticket.AssigneeRemark1 = _ticket.AssigneeQuery;

                if (_ticket.ApproverLevel != 0)
                {
                    _ticket.ApproverLevel = _ticket.ApproverLevel - 1;  // Set to level 5
                    AssigneeModel assigneeModel = tSDDAL.GetAssigneByApproverLevelL5(_ticket.ApproverLevel, _ticket.AssigneeId);

                    if (assigneeModel != null)
                    {
                        if (_ticket.ApproverLevel == 1)
                        {
                            _ticket.AssigneeDomainId = assigneeModel.SCMDomainId;
                            _ticket.AssigneeEmail = assigneeModel.AssigneeEmail;
                            _ticket.Assignee = assigneeModel.SCMQAName;
                            _ticket.SLADays = assigneeModel.SCMSLA;

                        }
                        else
                        {
                            _ticket.AssigneeDomainId = assigneeModel.SMEDomainId;
                            _ticket.AssigneeEmail = assigneeModel.AssigneeEmail;
                            _ticket.Assignee = assigneeModel.SMEName;
                            _ticket.SLADays = assigneeModel.SLADays;
                        }
                    }
                }
                else
                {
                    _ticket.AssigneeDomainId = _ticket.RequesterDomainId;
                    _ticket.AssigneeEmail = _ticket.RequesterEmail;
                    _ticket.Assignee = _ticket.RequesterName;
                    _ticket.SLADays = 0;
                }

                logDesc = "Ticket Updated By  " + _UserInfo.Name + " (" + _UserInfo.DomainID + ")";
            }
            else if(_ticket.Status == (int)EnumCls.RequestStatus.RESPONSE_TO_QUERY)
            {
                _ticket.ApproverLevel = _ticket.ApproverLevel + 1 ;  // Set to level 5
                AssigneeModel assigneeModel = tSDDAL.GetAssigneByApproverLevelL5(_ticket.ApproverLevel, _ticket.AssigneeId);

                if (assigneeModel != null)
                {
                    if (_ticket.ApproverLevel == 1)
                    {
                        _ticket.AssigneeDomainId = assigneeModel.SCMDomainId;
                        _ticket.AssigneeEmail = assigneeModel.AssigneeEmail;
                        _ticket.Assignee = assigneeModel.SCMQAName;
                        _ticket.SLADays = assigneeModel.SCMSLA;

                    }
                    else
                    {
                        _ticket.AssigneeDomainId = assigneeModel.SMEDomainId;
                        _ticket.AssigneeEmail = assigneeModel.AssigneeEmail;
                        _ticket.Assignee = assigneeModel.SMEName;
                        _ticket.SLADays = assigneeModel.SLADays;
                    }
                }
                _ticket.AssigneeRemark1 = _ticket.AnswerQuery;
                logDesc = "Ticket Updated By  " + _UserInfo.Name + " (" + _UserInfo.DomainID + ")";
            }
            //else if (_ticket.Status == (int)EnumCls.RequestStatus.RESPONSE_TO_QUERY)
            //{
            //    _ticket.AssigneeDomainId = _ticket.AssigneeQueryDomainId;
            //    _ticket.Assignee = _ticket.AssigneeQueryName;
            //    _ticket.AssigneeEmail = _ticket.AssigneeQueryEmail;
            //    _ticket.AssigneeQuery = _ticket.AssigneeRemark1;
            //  //  _ticket.Status = (int)EnumCls.RequestStatus.InProgress;
            //    _ticket.AssigneeRemark1 = _ticket.AnswerQuery;
            //    //_ticket.AssigneeQueryDomainId = "";
            //   // _ticket.AssigneeQueryName = "";
            //   // _ticket.AssigneeQueryEmail = "";
            //}

            if (_ticket.Status == (int)EnumCls.RequestStatus.Re_categorize_Request || _ticket.Status == (int)EnumCls.RequestStatus.Re_open)
            {
                if (_ticket.TiketId > 0)
                {
                    _ticket.LoadCondition = _ticket.WTGLifetime;
                    _ticket.LoadCondition = _ticket.LoadCondition;
                }

                _ticket.Status = (int)EnumCls.RequestStatus.Open;
                int approvallevel = 0;
                while (true)
                {
                    if (_ticket.ApproverLevel < 4)
                    {
                        _ticket.ApproverLevel = _ticket.ApproverLevel + 1;
                        AssigneeModel assigneeModel = tSDDAL.GetAssigneByApproverLevelL5(_ticket.ApproverLevel, _ticket.AssigneeId);

                        if (!string.IsNullOrEmpty(assigneeModel.SMEDomainId))
                        {
                            UpdateTicketWithAssigneeDetails(_ticket, assigneeModel);
                            break;
                        }
                        else if (assigneeModel != null && !string.IsNullOrEmpty(assigneeModel.SCMDomainId))
                        {
                            _ticket.ApproverLevel = assigneeModel.ApproverLevel;
                            _ticket.AssigneeDomainId = assigneeModel.SCMDomainId;
                            _ticket.AssigneeEmail = assigneeModel.SCMEmail;
                            _ticket.Assignee = assigneeModel.SCMQAName;
                            _ticket.SLADays = assigneeModel.SCMSLA;
                            break;
                        }
                    }
                    else
                    {
                        break;
                    }
                }
            }
            else if (_ticket.RequesterDomainId == _UserInfo.DomainID && _ticket.Status == (int)EnumCls.RequestStatus.Query_To_User)
            {
                _ticket.Status = (int)EnumCls.RequestStatus.InProgress;
                _ticket.AssigneeRemark1 = _ticket.AnswerQuery;
                logDesc = "Ticket Updated By  " + _UserInfo.Name + " (" + _UserInfo.DomainID + ")";
            }
            else if (_ticket.Status == (int)EnumCls.RequestStatus.Approved && _ticket.TiketId > 0 && _ticket.Status != (int)EnumCls.RequestStatus.Query_To_User)
            {
                while (true)
                {
                    if (_ticket.ApproverLevel < 6)
                    {
                        _ticket.ApproverLevel = _ticket.ApproverLevel + 1;
                        AssigneeModel assigneeModel = tSDDAL.GetAssigneByApproverLevelL5(_ticket.ApproverLevel, _ticket.AssigneeId);

                        if (!string.IsNullOrEmpty(assigneeModel.SMEDomainId))
                        {
                            _ticket.ApproverLevel = assigneeModel.ApproverLevel;
                            _ticket.AssigneeDomainId = assigneeModel.SMEDomainId;
                            _ticket.AssigneeEmail = assigneeModel.AssigneeEmail;
                            _ticket.Assignee = assigneeModel.SMEName;
                            _ticket.SLADays = assigneeModel.SLADays;
                            break;
                        }
                    }
                    else
                    {
                        break;
                    }
                }
            }

            else if (_ticket.Status == (int)EnumCls.RequestStatus.ApprovedLIF)
            {
                _ticket.ApproverLevel = _ticket.ApproverLevel + 1;
                logDesc = "Request " + _ticket.TiketId + " is ApprovedLIF";
            }

            else if (_ticket.Status == (int)EnumCls.RequestStatus.Detail_Analysis_Required)
            {
                // Transition to next level approvers (level 5) when Detail Analysis is required
                _ticket.ApproverLevel = _ticket.ApproverLevel + 1;  // Set to level 5
                AssigneeModel assigneeModel = tSDDAL.GetAssigneByApproverLevelL5(_ticket.ApproverLevel, _ticket.AssigneeId);

                if (assigneeModel != null)
                {
                    _ticket.AssigneeDomainId = assigneeModel.SMEDomainId;
                    _ticket.AssigneeEmail = assigneeModel.AssigneeEmail;
                    _ticket.Assignee = assigneeModel.SMEName;
                    _ticket.SLADays = assigneeModel.SLADays;
                    logDesc = "Request " + _ticket.TiketId + " moved to Approver Level 5 for Detail Analysis.";
                }
            }
            else if (_ticket.Status == (int)EnumCls.RequestStatus.Resolved)
            {
                _ticket.ApproverLevel = _ticket.ApproverLevel + 1;
                // logDesc = "Request " + _ticket.TiketId + " is ApprovedLIF";
            }
            // Create Ticket
            objRes = tSDDAL.SubmitTicketDetailsL5(_ticket, _UserInfo);

            if (objRes.Id > 0)
            {
                objRes.IsSuccess = true;
                if (_ticket.TiketId <= 0)
                {
                    _ticket.AssigneeRemark1 = _ticket.RequestDiscription;
                }
                _ticket.TiketId = objRes.Id;

                oldRecord.TiketId = _ticket.TiketId;
                objRes.Msg = AddActivityLogAndSendMail(_ticket, oldRecord, _UserInfo, tSDDAL, objRes, logDesc, selectedStatus);
            }
            else
            {
                objRes.IsWarn = true;
                objRes.Msg = "Something went Wrong!! Ticket Not Raised.";
            }

            return objRes;
        }


        private static void ResetTicketForNewApprovalFlow(RequestTicketModel _ticket)
        {

            _ticket.Status = (int)EnumCls.RequestStatus.Open;
            _ticket.ApproverLevel = 0; // Start from the first approver
                                       // Other fields to reset if necessary
        }

        private static void UpdateTicketWithAssigneeDetails(RequestTicketModel _ticket, AssigneeModel assigneeModel)
        {
            // Update the ticket with details from the assignee model
            _ticket.ApproverLevel = assigneeModel.ApproverLevel;
            _ticket.AssigneeDomainId = assigneeModel.SMEDomainId;
            _ticket.AssigneeEmail = assigneeModel.AssigneeEmail;
            _ticket.Assignee = assigneeModel.SMEName;
            _ticket.SLADays = assigneeModel.SLADays;
            // Add more fields as needed
        }

        public static ClsResponse callType_L1Admin(RequestTicketModel _ticket, RequestTicketModel oldRecord, UserInfo _UserInfo, TSDDAL tSDDAL)
        {
            string logDesc = "";
            int selectedStatus = _ticket.Status;

            ClsResponse objRes = new ClsResponse();

            if (_ticket.Status == (int)EnumCls.RequestStatus.Re_categorize_Request)
            {
                _ticket.Status = (int)EnumCls.RequestStatus.Open;
                _ticket.WTGModel = _ticket.SingleWTGModel;
                _ticket.SubAssembly = _ticket.SingleSubAssembly;
            }

            if (_ticket.Status == (int)EnumCls.RequestStatus.Query_To_User)
            {
                _ticket.AssigneeQueryDomainId = _ticket.AssigneeDomainId;
                _ticket.AssigneeRemark1 = _ticket.AssigneeQuery;
            }

            if (_ticket.RequesterDomainId == _UserInfo.DomainID && _ticket.Status == (int)EnumCls.RequestStatus.Query_To_User)
            {
                _ticket.Status = (int)EnumCls.RequestStatus.InProgress;
                _ticket.AssigneeRemark1 = _ticket.AnswerQuery;
                logDesc = "Ticket Updated By  " + _UserInfo.Name + "(" + _UserInfo.DomainID + ")";
            }

            _ticket.ModifiedBy = _UserInfo.Name + '(' + _UserInfo.DomainID + ')';

            //Create Tick
            objRes = tSDDAL.SubmitTicketDetails(_ticket);



            if (objRes.Id > 0)
            {
                #region new stored in table 
                objRes.IsSuccess = true;
                if (_ticket.TiketId <= 0)
                {
                    _ticket.AssigneeRemark1 = _ticket.RequestDiscription;
                }
                #endregion
                _ticket.TiketId = objRes.Id;
                objRes.Msg = AddActivityLogAndSendMailAdmin(_ticket, oldRecord, _UserInfo, tSDDAL, objRes, logDesc, selectedStatus);
            }
            else
            {
                objRes.IsWarn = true;
                objRes.Msg = "Something went Wrong!! Ticket Not Raised.";
            }
            return objRes;
        }

        public static ClsResponse callType_L2Admin(RequestTicketModel _ticket, RequestTicketModel oldRecord, UserInfo _UserInfo, TSDDAL tSDDAL)
        {
            ClsResponse objRes = new ClsResponse();
            string logDesc = "";
            int selectedStatus = _ticket.Status;

            if (_ticket.Status == (int)EnumCls.RequestStatus.Query_To_User)
            {
                _ticket.AssigneeQueryDomainId = _ticket.AssigneeDomainId;
                _ticket.AssigneeRemark1 = _ticket.AssigneeQuery;
            }

            if (_ticket.Status == (int)EnumCls.RequestStatus.Re_categorize_Request)
            {
                if (_ticket.TiketId > 0)
                {
                    _ticket.WTGModel = _ticket.SingleWTGModel;
                    _ticket.SubAssembly = _ticket.SingleSubAssembly;
                }

                _ticket.Status = (int)EnumCls.RequestStatus.Open;
                AssigneeModel assigneeModel = tSDDAL.GetAssigneByApproverLevel(1, _ticket.AssigneeId);
                _ticket.ApproverLevel = assigneeModel.SCMApproverLevel;
                _ticket.AssigneeDomainId = assigneeModel.SCMDomainId;
                _ticket.AssigneeEmail = assigneeModel.SCMEmail;
                _ticket.Assignee = assigneeModel.SCMQAName;
                _ticket.SLADays = assigneeModel.SCMSLA;
                _ticket.AssigneeRemark1 = "";
                _ticket.SMEDomainId = "";
                _ticket.SMEEmail = "";
                _ticket.SMEApproverLevel = 0;

            }
            else if (_ticket.Status == (int)EnumCls.RequestStatus.Approved && _ticket.Status != (int)EnumCls.RequestStatus.Query_To_User)
            {
                if (_ticket.ApproverLevel < 4)
                {
                    _ticket.ApproverLevel = _ticket.ApproverLevel + 1;
                    _ticket.Status = (int)EnumCls.RequestStatus.Approved;
                    AssigneeModel assigneeModel = tSDDAL.GetAssigneByApproverLevel(_ticket.ApproverLevel, _ticket.AssigneeId);
                    _ticket.ApproverLevel = assigneeModel.ApproverLevel;
                    _ticket.AssigneeDomainId = assigneeModel.SMEDomainId;
                    _ticket.AssigneeEmail = assigneeModel.AssigneeEmail;
                    _ticket.Assignee = assigneeModel.SMEName;
                    _ticket.SLADays = assigneeModel.SLADays;
                }
                else if (_ticket.ApproverLevel == 4)
                {

                    _ticket.Status = (int)EnumCls.RequestStatus.Approved;
                    AssigneeModel assigneeModel = tSDDAL.GetAssigneByApproverLevel(1, _ticket.AssigneeId);
                    _ticket.ApproverLevel = 5;
                    _ticket.AssigneeDomainId = assigneeModel.SMEDomainId;
                    _ticket.AssigneeEmail = assigneeModel.AssigneeEmail;
                    _ticket.Assignee = assigneeModel.SMEName;
                    _ticket.SLADays = assigneeModel.SLADays;
                }

            }
            else if (_ticket.RequesterDomainId == _UserInfo.DomainID && _ticket.Status == (int)EnumCls.RequestStatus.Query_To_User)
            {
                _ticket.Status = (int)EnumCls.RequestStatus.InProgress;
                _ticket.AssigneeRemark1 = _ticket.AnswerQuery;
                logDesc = "Ticket Updated By  " + _UserInfo.Name + "(" + _UserInfo.DomainID + ")";
            }

            //if (_ticket.TiketId <= 0)
            //{
            //    _ticket.AssigneeRemark1 = _ticket.RequestDiscription;
            //}

            //Create Ticket

            if (_ticket.Status == (int)EnumCls.RequestStatus.Resolved)
            {
                SAPUser sAPUser = tSDDAL.GetSAPUser(_ticket.AssigneeId);
                _ticket.AssigneeEmail = _ticket.AssigneeEmail + "," + sAPUser.SAPUserEmail;
                _ticket.ApproverLevel = _ticket.ApproverLevel + 1;
            }

            objRes = tSDDAL.SubmitTicketDetailsL2(_ticket);


            if (objRes.Id > 0)
            {
                #region new stored in table 

                objRes.IsSuccess = true;
                if (_ticket.TiketId <= 0)
                {
                    _ticket.AssigneeRemark1 = _ticket.RequestDiscription;
                }
                #endregion
                _ticket.TiketId = objRes.Id;

                objRes.Msg = AddActivityLogAndSendMailAdmin(_ticket, oldRecord, _UserInfo, tSDDAL, objRes, logDesc, selectedStatus);

            }
            else
            {
                objRes.IsWarn = true;
                objRes.Msg = "Something went Wrong!! Ticket Not Raised.";
            }

            return objRes;
        }

        public static ClsResponse callType_L3Admin(RequestTicketModel _ticket, RequestTicketModel oldRecord, UserInfo _UserInfo, TSDDAL tSDDAL)
        {
            ClsResponse objRes = new ClsResponse();
            string logDesc = "";
            int selectedStatus = _ticket.Status;

            if (_ticket.Status == (int)EnumCls.RequestStatus.Query_To_User)
            {
                _ticket.AssigneeQueryDomainId = _ticket.AssigneeDomainId;
                _ticket.AssigneeRemark1 = _ticket.AssigneeQuery;
            }

            if (_ticket.Status == (int)EnumCls.RequestStatus.Re_categorize_Request)
            {
                if (_ticket.TiketId > 0)
                {
                    _ticket.WTGModel = _ticket.SingleWTGModel;
                    _ticket.SubAssembly = _ticket.SingleSubAssembly;
                }

                _ticket.Status = (int)EnumCls.RequestStatus.Open;
                AssigneeModel assigneeModel = tSDDAL.GetAssigneByApproverLevel(1, _ticket.AssigneeId);
                _ticket.ApproverLevel = assigneeModel.SCMApproverLevel;
                _ticket.AssigneeDomainId = assigneeModel.SCMDomainId;
                _ticket.AssigneeEmail = assigneeModel.SCMEmail;
                _ticket.Assignee = assigneeModel.SCMQAName;
                _ticket.SLADays = assigneeModel.SCMSLA;
                _ticket.AssigneeRemark1 = "";
                _ticket.SMEDomainId = "";
                _ticket.SMEEmail = "";
                _ticket.SMEApproverLevel = 0;

            }
            else if (_ticket.RequesterDomainId == _UserInfo.DomainID && _ticket.Status == (int)EnumCls.RequestStatus.Query_To_User)
            {
                _ticket.Status = (int)EnumCls.RequestStatus.InProgress;
                _ticket.AssigneeRemark1 = _ticket.AnswerQuery;
                logDesc = "Ticket Updated By  " + _UserInfo.Name + "(" + _UserInfo.DomainID + ")";
            }
            else if (_ticket.Status == (int)EnumCls.RequestStatus.Approved && _ticket.TiketId > 0 && _ticket.Status != (int)EnumCls.RequestStatus.Query_To_User)
            {
                if (_ticket.ApproverLevel == 5)
                {
                    _ticket.ApproverLevel = _ticket.ApproverLevel + 1;
                    _ticket.Status = (int)EnumCls.RequestStatus.Approved;

                }
                else if (_ticket.ApproverLevel < 6)
                {
                    _ticket.ApproverLevel = _ticket.ApproverLevel + 1;
                    _ticket.Status = (int)EnumCls.RequestStatus.Approved;
                }

                if (_ticket.ApproverLevel > 3)
                {
                    AssigneeModel assigneeModelSME = tSDDAL.GetAssigneByApproverLevel(7, _ticket.AssigneeId);
                    _ticket.SMEDomainId = assigneeModelSME.SMEDomainId;
                    _ticket.SMEEmail = assigneeModelSME.AssigneeEmail;
                    _ticket.SMEApproverLevel = assigneeModelSME.ApproverLevel + 1;
                }



                AssigneeModel assigneeModel = tSDDAL.GetAssigneByApproverLevel((_ticket.ApproverLevel + 1), _ticket.AssigneeId);
                _ticket.ApproverLevel = assigneeModel.ApproverLevel;
                _ticket.AssigneeDomainId = assigneeModel.SMEDomainId;
                _ticket.AssigneeEmail = assigneeModel.AssigneeEmail;
                _ticket.Assignee = assigneeModel.SMEName;
                _ticket.SLADays = assigneeModel.SLADays;
            }

            if (_ticket.Status == (int)EnumCls.RequestStatus.Resolved)
            {
                SAPUser sAPUser = tSDDAL.GetSAPUser(_ticket.AssigneeId);
                _ticket.AssigneeEmail = _ticket.AssigneeEmail + "," + sAPUser.SAPUserEmail;
                _ticket.ApproverLevel = _ticket.ApproverLevel + 1;
            }

            //Create Ticket
            objRes = tSDDAL.SubmitTicketDetailsL3(_ticket);


            if (objRes.Id > 0)
            {
                #region new stored in table 
                objRes.IsSuccess = true;
                #endregion
                if (_ticket.TiketId <= 0)
                {
                    _ticket.AssigneeRemark1 = _ticket.RequestDiscription;
                }
                _ticket.TiketId = objRes.Id;

                oldRecord.TiketId = _ticket.TiketId;
                objRes.Msg = AddActivityLogAndSendMailAdmin(_ticket, oldRecord, _UserInfo, tSDDAL, objRes, logDesc, selectedStatus);

            }
            else
            {
                objRes.IsWarn = true;
                objRes.Msg = "Something went Wrong!! Ticket Not Raised.";
            }
            return objRes;
        }

        public static ClsResponse callType_L4Admin(RequestTicketModel _ticket, RequestTicketModel oldRecord, UserInfo _UserInfo, TSDDAL tSDDAL)
        {
            ClsResponse objRes = new ClsResponse();
            string logDesc = "";
            int selectedStatus = _ticket.Status;
            int previousApprovarLevel = _ticket.ApproverLevel;

            if (_ticket.Status == (int)EnumCls.RequestStatus.Query_To_User)
            {
                _ticket.AssigneeQueryDomainId = _ticket.AssigneeDomainId;
                _ticket.AssigneeRemark1 = _ticket.AssigneeQuery;
            }

            if (_ticket.Status == (int)EnumCls.RequestStatus.Re_categorize_Request || _ticket.Status == (int)EnumCls.RequestStatus.Re_open)
            {
                if (_ticket.TiketId > 0)
                {
                    _ticket.WTGModel = _ticket.SingleWTGModel;
                    _ticket.SubAssembly = _ticket.SingleSubAssembly;
                }

                _ticket.Status = (int)EnumCls.RequestStatus.Open;
                int approverlevel = 0;
                while (true)
                {
                    AssigneeModel assigneeModel = tSDDAL.GetAssigneByApproverLevelL4(approverlevel, _ticket.AssigneeId);
                    if (!string.IsNullOrEmpty(assigneeModel.SMEDomainId))
                    {
                        _ticket.ApproverLevel = assigneeModel.ApproverLevel;
                        _ticket.AssigneeDomainId = assigneeModel.SMEDomainId;
                        _ticket.AssigneeEmail = assigneeModel.AssigneeEmail;
                        _ticket.Assignee = assigneeModel.SMEName;
                        _ticket.SLADays = assigneeModel.SLADays;
                        //_ticket.AssigneeRemark1 = "";
                        _ticket.SMEDomainId = "";
                        _ticket.SMEEmail = "";
                        _ticket.SMEApproverLevel = 0;
                        break;
                    }
                    else
                    {
                        if (approverlevel < 4)
                        {
                            approverlevel++;
                        }
                        else
                        {
                            break;
                        }
                    }
                }

            }
            else if (_ticket.RequesterDomainId == _UserInfo.DomainID && _ticket.Status == (int)EnumCls.RequestStatus.Query_To_User)
            {
                _ticket.Status = (int)EnumCls.RequestStatus.InProgress;
                _ticket.AssigneeRemark1 = _ticket.AnswerQuery;
                logDesc = "Ticket Updated By  " + _UserInfo.Name + "(" + _UserInfo.DomainID + ")";
            }
            else if (_ticket.Status == (int)EnumCls.RequestStatus.Approved && _ticket.TiketId > 0 && _ticket.Status != (int)EnumCls.RequestStatus.Query_To_User)
            {
                while (true)
                {
                    if (_ticket.ApproverLevel < 4)
                    {
                        _ticket.ApproverLevel = _ticket.ApproverLevel + 1;
                        AssigneeModel assigneeModel = tSDDAL.GetAssigneByApproverLevelL4((_ticket.ApproverLevel), _ticket.AssigneeId);
                        if (!string.IsNullOrEmpty(assigneeModel.SMEDomainId))
                        {
                            _ticket.ApproverLevel = assigneeModel.ApproverLevel;
                            _ticket.AssigneeDomainId = assigneeModel.SMEDomainId;
                            _ticket.AssigneeEmail = assigneeModel.AssigneeEmail;
                            _ticket.Assignee = assigneeModel.SMEName;
                            _ticket.SLADays = assigneeModel.SLADays;
                            break;
                        }

                    }
                    else
                    {
                        break;
                    }
                }
            }
            else if (_ticket.Status == (int)EnumCls.RequestStatus.Resolved)
            {
                _ticket.ApproverLevel = _ticket.ApproverLevel + 1;
            }


            //Create Ticket
            objRes = tSDDAL.SubmitTicketDetailsL4(_ticket);
            // _ticket.AssigneeRemark1 = oldRecord.AssigneeRemark1;

            if (objRes.Id > 0)
            {
                #region new stored in table 
                objRes.IsSuccess = true;
                #endregion
                if (_ticket.TiketId <= 0)
                {
                    _ticket.AssigneeRemark1 = _ticket.RequestDiscription;
                }
                _ticket.TiketId = objRes.Id;

                oldRecord.TiketId = _ticket.TiketId;
                objRes.Msg = AddActivityLogAndSendMailAdmin(_ticket, oldRecord, _UserInfo, tSDDAL, objRes, logDesc, selectedStatus);

            }
            else
            {
                objRes.IsWarn = true;
                objRes.Msg = "Something went Wrong!! Ticket Not Raised.";
            }
            return objRes;
        }

        public static ClsResponse callType_L5Admin(RequestTicketModel _ticket, RequestTicketModel oldRecord, UserInfo _UserInfo, TSDDAL tSDDAL)
        {
            ClsResponse objRes = new ClsResponse();
            string logDesc = "";
            int selectedStatus = _ticket.Status;
            int previousApprovarLevel = _ticket.ApproverLevel;

            if (_ticket.Status == (int)EnumCls.RequestStatus.Query_To_User)
            {
                _ticket.AssigneeQueryDomainId = _ticket.AssigneeDomainId;
                _ticket.AssigneeRemark1 = _ticket.AssigneeQuery;
            }

            if (_ticket.Status == (int)EnumCls.RequestStatus.Re_categorize_Request || _ticket.Status == (int)EnumCls.RequestStatus.Re_open)
            {
                if (_ticket.TiketId > 0)
                {
                    _ticket.LoadCondition = _ticket.WTGLifetime;
                }

                _ticket.Status = (int)EnumCls.RequestStatus.Open;
                int approvallevel = 0;
                while (true)
                {
                    if (_ticket.ApproverLevel < 4)
                    {
                        _ticket.ApproverLevel = _ticket.ApproverLevel + 1;
                        AssigneeModel assigneeModel = tSDDAL.GetAssigneByApproverLevelL5(_ticket.ApproverLevel, _ticket.AssigneeId);

                        if (!string.IsNullOrEmpty(assigneeModel.SMEDomainId))
                        {
                            UpdateTicketWithAssigneeDetails(_ticket, assigneeModel);
                            break;
                        }

                        else if (assigneeModel != null && !string.IsNullOrEmpty(assigneeModel.SCMDomainId))
                        {
                            // If SME domainId is null, get the SCQMA ID and update the ticket
                            _ticket.ApproverLevel = assigneeModel.ApproverLevel;  // Set the current approver level
                            _ticket.AssigneeDomainId = assigneeModel.SCMDomainId;
                            _ticket.AssigneeEmail = assigneeModel.SCMEmail;
                            _ticket.Assignee = assigneeModel.SCMQAName;
                            _ticket.SLADays = assigneeModel.SCMSLA;
                            // Optionally, you may want to perform additional updates or actions here

                            // Break the loop
                            break;
                        }

                    }
                    else
                    {
                        break;
                    }
                }
            }
            else if (_ticket.RequesterDomainId == _UserInfo.DomainID && _ticket.Status == (int)EnumCls.RequestStatus.Query_To_User)
            {
                _ticket.Status = (int)EnumCls.RequestStatus.InProgress;
                _ticket.AssigneeRemark1 = _ticket.AnswerQuery;
                logDesc = "Ticket Updated By  " + _UserInfo.Name + "(" + _UserInfo.DomainID + ")";
            }
            else if (_ticket.Status == (int)EnumCls.RequestStatus.Approved && _ticket.TiketId > 0 && _ticket.Status != (int)EnumCls.RequestStatus.Query_To_User)
            {
                while (true)
                {
                    if (_ticket.ApproverLevel < 4)
                    {
                        _ticket.ApproverLevel = _ticket.ApproverLevel + 1;
                        AssigneeModel assigneeModel = tSDDAL.GetAssigneByApproverLevelL5((_ticket.ApproverLevel), _ticket.AssigneeId);
                        if (!string.IsNullOrEmpty(assigneeModel.SMEDomainId))
                        {
                            _ticket.ApproverLevel = assigneeModel.ApproverLevel;
                            _ticket.AssigneeDomainId = assigneeModel.SMEDomainId;
                            _ticket.AssigneeEmail = assigneeModel.AssigneeEmail;
                            _ticket.Assignee = assigneeModel.SMEName;
                            _ticket.SLADays = assigneeModel.SLADays;
                            break;
                        }

                    }
                    else
                    {
                        break;
                    }
                }
            }
            else if (_ticket.Status == (int)EnumCls.RequestStatus.Resolved)
            {
                _ticket.ApproverLevel = _ticket.ApproverLevel + 1;
            }


            //Create Ticket
            objRes = tSDDAL.SubmitTicketDetailsL5(_ticket, _UserInfo);
            // _ticket.AssigneeRemark1 = oldRecord.AssigneeRemark1;

            if (objRes.Id > 0)
            {
                #region new stored in table 
                objRes.IsSuccess = true;
                #endregion
                if (_ticket.TiketId <= 0)
                {
                    _ticket.AssigneeRemark1 = _ticket.RequestDiscription;
                }
                _ticket.TiketId = objRes.Id;

                oldRecord.TiketId = _ticket.TiketId;
                objRes.Msg = AddActivityLogAndSendMailAdmin(_ticket, oldRecord, _UserInfo, tSDDAL, objRes, logDesc, selectedStatus);

            }
            else if (_ticket.CallType == "L5" && objRes.Id == -1)
            {
                objRes.IsWarn = true;
                objRes.Msg = "Record already exists!.";
            }
            else
            {
                objRes.IsWarn = true;
                objRes.Msg = "Something went Wrong!! Ticket Not Raised.";
            }
            return objRes;
        }


        public static string AddActivityLogAndSendMail(RequestTicketModel _ticket, RequestTicketModel oldDetails, UserInfo _UserInfo, TSDDAL tSDDAL, ClsResponse clsResponse, string logDesc, int selectedStatus)
        {
            string sSubject = string.Empty;

            if (_ticket.RequesterDomainId == _UserInfo.DomainID && selectedStatus == (int)EnumCls.RequestStatus.Query_To_User)
            {
                selectedStatus = (int)EnumCls.RequestStatus.InProgress;
            }

            MailConfig mailConfig = new MailConfig();
            if (!string.IsNullOrEmpty(_ticket.SingleWTGModel))
            {
                _ticket.WTGModel = _ticket.SingleWTGModel;
            }

            if (!string.IsNullOrEmpty(_ticket.SingleSubAssembly))
            {
                _ticket.SubAssembly = _ticket.SingleSubAssembly;
            }

            if (_ticket.CallType == "L5")
            {
                if (!string.IsNullOrEmpty(_ticket.WTGLifetime))
                {
                    _ticket.LoadCondition = _ticket.WTGLifetime;
                }
            }

            switch (selectedStatus)
            {
                case (int)EnumCls.RequestStatus.Open:
                    sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " is created";
                    logDesc = EnumCls.ActivityActionsString.Requester_Submit_Request;
                    mailConfig.SendMailTicketCreated(_ticket, _ticket.RequesterEmail);
                    mailConfig.SendMailTicketAssigned(_ticket, _ticket.AssigneeEmail);
                    break;

                case (int)EnumCls.RequestStatus.Approved:
                    sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " is approved";
                    logDesc = EnumCls.ActivityActionsString.Assignee_Approved_Request;
                    mailConfig.SendMailApproved(oldDetails, oldDetails.RequesterEmail, oldDetails.AssigneeEmail);
                    string assigneMail = _ticket.AssigneeEmail.TrimEnd(',').Substring(_ticket.AssigneeEmail.TrimEnd(',').LastIndexOf(",") + 1);
                    mailConfig.SendMailTicketAssigned(_ticket, assigneMail);
                    break;

                case (int)EnumCls.RequestStatus.Resolved:
                    sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " is Resolved";
                    logDesc = EnumCls.ActivityActionsString.Assignee_Closed_Request;

                    if (_ticket.CallType == EnumCls.CallType.L1 || _ticket.CallType == EnumCls.CallType.L4 || _ticket.CallType == EnumCls.CallType.L5)
                    {
                        mailConfig.SendMailResolved(_ticket, _ticket.RequesterEmail, _ticket.AssigneeEmail);
                    }
                    else
                    {
                        string sapmail = _ticket.AssigneeEmail.TrimEnd(',').Substring(_ticket.AssigneeEmail.TrimEnd(',').LastIndexOf(",") + 1);
                        _ticket.AssigneeEmail.Replace(sapmail, "");
                        mailConfig.SendMailResolved(_ticket, sapmail, _ticket.RequesterEmail + "," + _ticket.AssigneeEmail);
                    }
                    break;

                case (int)EnumCls.RequestStatus.ApprovedLIF:
                    sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " is ApprovedLIF";
                    logDesc = EnumCls.ActivityActionsString.Assignee_Closed_Request;

                    if (_ticket.CallType == EnumCls.CallType.L5)
                    {
                        mailConfig.SendMailApprovedLIF(_ticket, _ticket.RequesterEmail, _ticket.AssigneeEmail);
                    }
                    break;

                case (int)EnumCls.RequestStatus.Closed:
                    sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " is closed";
                    logDesc = EnumCls.ActivityActionsString.Requester_Closed_Request;
                    mailConfig.SendMailClosed(_ticket, _ticket.RequesterEmail, _ticket.AssigneeEmail);
                    break;

                case (int)EnumCls.RequestStatus.InProgress:
                    sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " is in progress";
                    if (_UserInfo.DomainID == _ticket.RequesterDomainId && oldDetails.Status == (int)EnumCls.RequestStatus.Query_To_User)
                    {
                        logDesc = EnumCls.ActivityActionsString.Requester_Change_Status_to_InProgress;
                        mailConfig.SendMailTemplateResponseToQuery(_ticket, _ticket.AssigneeEmail, _ticket.RequesterEmail);
                    }
                    else
                    {
                        logDesc = EnumCls.ActivityActionsString.Assignee_Change_Status_to_InProgress;
                        mailConfig.SendMailInProgress(_ticket, _ticket.RequesterEmail, _ticket.AssigneeEmail);
                    }
                    break;

                case (int)EnumCls.RequestStatus.Query_To_User:
                    logDesc = EnumCls.ActivityActionsString.Assignee_Change_Status_to_Query_To_User;
                    sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " updated as query to user";
                    mailConfig.SendMailTemplateQueryToUser(_ticket, _ticket.RequesterEmail, _ticket.AssigneeEmail);
                    break;

                case (int)EnumCls.RequestStatus.RESPONSE_TO_QUERY:
                    logDesc = EnumCls.ActivityActionsString.Assignee_Change_Status_to_Query_To_User;
                    sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " updated as reponse to query";
                    mailConfig.SendMailTemplateQueryToUser(_ticket, _ticket.RequesterEmail, _ticket.AssigneeEmail);
                    break;


                case (int)EnumCls.RequestStatus.Re_categorize_Request:
                    sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " is Re-categorize";
                    logDesc = EnumCls.ActivityActionsString.Assignee_Re_categorize_Request;
                    mailConfig.SendMailReCategoriesRequestor(oldDetails, _ticket.RequesterEmail, oldDetails.AssigneeEmail);
                    mailConfig.SendMailTicketAssigned(_ticket, _ticket.AssigneeEmail);
                    break;

                case (int)EnumCls.RequestStatus.Transfer_Call:
                    sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " is Transferred";
                    logDesc = EnumCls.ActivityActionsString.Assignee_Transfer_Request;
                    mailConfig.SendMailTransferRequestInitiator(oldDetails, _ticket.RequesterEmail, _ticket);
                    mailConfig.SendMailTicketAssigned(_ticket, _ticket.AssigneeEmail);
                    break;

                case (int)EnumCls.RequestStatus.Reject:
                    sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " is rejected";
                    logDesc = EnumCls.ActivityActionsString.Assignee_Reject_Request;
                    mailConfig.SendMailReject(_ticket, _ticket.RequesterEmail, _ticket.AssigneeEmail);
                    break;

                case (int)EnumCls.RequestStatus.Re_open:
                    sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " is Re-opened";
                    logDesc = EnumCls.ActivityActionsString.Requester_Re_open_Request;
                    mailConfig.SendMailReOpen(_ticket, _ticket.AssigneeEmail, _ticket.RequesterEmail);
                    break;

                case (int)EnumCls.RequestStatus.Detail_Analysis_Required:
                    sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " is Detail_Analysis_Required ";
                    logDesc = EnumCls.ActivityActionsString.Assignee_DetailAnalysis_Request;
                    mailConfig.SendMailApproved(oldDetails, oldDetails.RequesterEmail, oldDetails.AssigneeEmail);
                    string assigneMaildetails = _ticket.AssigneeEmail.TrimEnd(',').Substring(_ticket.AssigneeEmail.TrimEnd(',').LastIndexOf(",") + 1);
                    mailConfig.SendMailTicketAssigned(_ticket, assigneMaildetails);
                    break;

                default:
                    sSubject = "Invalid status selected by assignee";
                    logDesc = "Invalid status selected by assignee";
                    break;
            }

            ActivityLogModel activityLogModel = null;
            activityLogModel = new ActivityLogModel
            {
                TicketId = clsResponse.Id,
                EmpName = _UserInfo.Name,
                EmpCode = _UserInfo.DomainID,
                Email = _UserInfo.EmailId,
                ApproverLevel = _ticket.ApproverLevel,
                ActionTakenBy = _UserInfo.DomainID,
                Status = selectedStatus,
                LogDescription = logDesc,
                Remarks = _ticket.AssigneeRemark1,
                Link = _ticket.Link,
                Version = _ticket.Version
            };

            if (_ticket.CallType == EnumCls.CallType.L4)
            {
               
                activityLogModel.ApproverLevel = oldDetails.ApproverLevel + 1;
            }

            if (_ticket.CallType == EnumCls.CallType.L5)
            {
                if (_ticket.Version > 0 && oldDetails.ApproverLevel == 1)
                {
                    activityLogModel.ApproverLevel = oldDetails.ApproverLevel;
                }
                else
                {
                    activityLogModel.ApproverLevel = oldDetails.ApproverLevel + 1;
                }
            }

            if (_ticket.Status == (int)EnumCls.RequestStatus.Closed || _ticket.Status == (int)EnumCls.RequestStatus.Re_open)
            {
                activityLogModel.Remarks = _ticket.CloseReopenRemark;
            }

            //if (activityLogModel.ApproverLevel == 6 )
            //{
            //    _ticket.Version = _ticket.Version + 1;
            //}
            //else
            //{
            //    activityLogModel.Version = _ticket.Version;

            //}
            //activityLogModel.Version = _ticket.Version;


            tSDDAL.AddActivityLog(activityLogModel);
            return sSubject;
        }

        public static string AddActivityLogAndSendMailAdmin(RequestTicketModel _ticket, RequestTicketModel oldDetails, UserInfo _UserInfo, TSDDAL tSDDAL, ClsResponse clsResponse, string logDesc, int selectedStatus)
        {
            string sSubject = string.Empty;
            if (_ticket.RequesterDomainId == _UserInfo.DomainID && selectedStatus == (int)EnumCls.RequestStatus.Query_To_User)
            {
                selectedStatus = (int)EnumCls.RequestStatus.InProgress;
            }

            MailConfigAdmin mailConfig = new MailConfigAdmin();
            if (!string.IsNullOrEmpty(_ticket.SingleWTGModel))
            {
                _ticket.WTGModel = _ticket.SingleWTGModel;
            }

            if (!string.IsNullOrEmpty(_ticket.SingleSubAssembly))
            {
                _ticket.SubAssembly = _ticket.SingleSubAssembly;
            }
            if (_ticket.CallType == "L5")
            {
                if (!string.IsNullOrEmpty(_ticket.WTGLifetime))
                {
                    _ticket.LoadCondition = _ticket.WTGLifetime;
                }
            }



            switch (selectedStatus)
            {
                case (int)EnumCls.RequestStatus.Open:
                    sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " is created";
                    logDesc = EnumCls.ActivityActionsStringAdmin.Requester_Submit_Request;
                    mailConfig.SendMailTicketAssigned(_ticket, _ticket.AssigneeEmail);
                    break;

                case (int)EnumCls.RequestStatus.Approved:
                    sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " is approved";
                    logDesc = EnumCls.ActivityActionsStringAdmin.Assignee_Approved_Request;
                    mailConfig.SendMailApproved(oldDetails, oldDetails.RequesterEmail, oldDetails.AssigneeEmail);
                    string assigneMail = _ticket.AssigneeEmail.TrimEnd(',').Substring(_ticket.AssigneeEmail.TrimEnd(',').LastIndexOf(",") + 1);
                    mailConfig.SendMailTicketAssigned(_ticket, assigneMail);
                    break;

                case (int)EnumCls.RequestStatus.Resolved:
                    sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " is Resolved";
                    logDesc = EnumCls.ActivityActionsStringAdmin.Assignee_Closed_Request;

                    if (_ticket.CallType == EnumCls.CallType.L1)
                    {
                        mailConfig.SendMailResolved(_ticket, _ticket.RequesterEmail, _ticket.AssigneeEmail);
                    }
                    else
                    {
                        string sapmail = _ticket.AssigneeEmail.TrimEnd(',').Substring(_ticket.AssigneeEmail.TrimEnd(',').LastIndexOf(",") + 1);
                        _ticket.AssigneeEmail.Replace(sapmail, "");
                        mailConfig.SendMailResolved(_ticket, sapmail, _ticket.RequesterEmail + "," + _ticket.AssigneeEmail);
                    }
                    break;

                case (int)EnumCls.RequestStatus.Closed:
                    sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " is closed";
                    logDesc = EnumCls.ActivityActionsStringAdmin.Requester_Closed_Request;
                    mailConfig.SendMailClosed(_ticket, _ticket.RequesterEmail, _ticket.AssigneeEmail);
                    break;

                case (int)EnumCls.RequestStatus.InProgress:
                    sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " is in progress";
                    if (_UserInfo.DomainID == _ticket.RequesterDomainId && oldDetails.Status == (int)EnumCls.RequestStatus.Query_To_User)
                    {
                        logDesc = EnumCls.ActivityActionsStringAdmin.Requester_Change_Status_to_InProgress;
                        mailConfig.SendMailTemplateResponseToQuery(_ticket, _ticket.AssigneeEmail, _ticket.RequesterEmail);
                    }
                    else
                    {
                        logDesc = EnumCls.ActivityActionsStringAdmin.Assignee_Change_Status_to_InProgress;
                        mailConfig.SendMailInProgress(_ticket, _ticket.RequesterEmail, _ticket.AssigneeEmail);
                    }
                    break;

                case (int)EnumCls.RequestStatus.Query_To_User:
                    logDesc = EnumCls.ActivityActionsStringAdmin.Assignee_Change_Status_to_Query_To_User;
                    sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " updated as query to user";
                    mailConfig.SendMailTemplateQueryToUser(_ticket, _ticket.RequesterEmail, _ticket.AssigneeEmail);
                    break;

                case (int)EnumCls.RequestStatus.Re_categorize_Request:
                    sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " is Re-categorize";
                    logDesc = EnumCls.ActivityActionsStringAdmin.Assignee_Re_categorize_Request;
                    mailConfig.SendMailReCategoriesRequestor(oldDetails, _ticket.RequesterEmail, oldDetails.AssigneeEmail);
                    mailConfig.SendMailTicketAssigned(_ticket, _ticket.AssigneeEmail);
                    break;

                case (int)EnumCls.RequestStatus.Transfer_Call:
                    sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " is Transferred";
                    logDesc = EnumCls.ActivityActionsStringAdmin.Assignee_Transfer_Request;
                    mailConfig.SendMailTransferRequestInitiator(oldDetails, _ticket.RequesterEmail, _ticket);
                    mailConfig.SendMailTicketAssigned(_ticket, _ticket.AssigneeEmail);
                    break;

                case (int)EnumCls.RequestStatus.Reject:
                    sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " is rejected";
                    logDesc = EnumCls.ActivityActionsStringAdmin.Assignee_Reject_Request;
                    mailConfig.SendMailReject(_ticket, _ticket.RequesterEmail, _ticket.AssigneeEmail);
                    break;

                case (int)EnumCls.RequestStatus.Re_open:
                    sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " is Re-opened";
                    logDesc = EnumCls.ActivityActionsStringAdmin.Requester_Re_open_Request;
                    mailConfig.SendMailReOpen(_ticket, _ticket.AssigneeEmail, _ticket.RequesterEmail);
                    break;

                default:
                    sSubject = "Invalid status selected by assignee";
                    logDesc = "Invalid status selected by assignee";
                    break;
            }

            ActivityLogModel activityLogModel = new ActivityLogModel
            {
                TicketId = clsResponse.Id,
                EmpName = _UserInfo.Name,
                EmpCode = _UserInfo.DomainID,
                Email = _UserInfo.EmailId,
                ApproverLevel = _ticket.ApproverLevel,
                ActionTakenBy = _UserInfo.DomainID,
                Status = selectedStatus,
                LogDescription = logDesc,
                Remarks = _ticket.AssigneeRemark1
            };

            if (_ticket.Status == (int)EnumCls.RequestStatus.Closed || _ticket.Status == (int)EnumCls.RequestStatus.Re_open)
            {
                activityLogModel.Remarks = _ticket.CloseReopenRemark;
            }

            tSDDAL.AddActivityLog(activityLogModel);
            return sSubject;
        }

    }

}