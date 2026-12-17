using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Web.Mvc;
using TSD.Models;

namespace TSD.Util
{
    public class EnumCls
    {
        public struct ActivityActionsString
        {
            public const string Requester_Submit_Request = "Your request submitted successfully!";
            public const string Assignee_Change_Status_to_Query_To_User = "Your request status updated as query to requestor";
            public const string Requester_ReSubmitted_Request = "Requester re-submitted request";
            public const string Assignee_Change_Status_to_InProgress = "Request status updated as work in-progress";
            public const string Requester_Response_to_Query = "Requester responded back to query";
            public const string Requester_Change_Status_to_InProgress = "Requester responded back to query";
            public const string Requester_Closed_Request = "Request has been closed by requester";
            public const string Assignee_Closed_Request = "The request has been resolved by assignee. Please close your request in TSD portal. In case of no feedback request will be getting auto closed after 7 days.";
            public const string Assignee_Closed_RequestL2 = "The request has been resolved by assignee. Kindly release document in SAP DMS and close the request in TSD portal.";
            public const string Assignee_Approved_Request = "Your request has been approved by approver";
            public const string Assignee_Reject_Request = "Your request has been rejected";
            public const string Assignee_Transfer_Request = "Your request has been transferred to ";
            public const string Assignee_Re_categorize_Request = "Your request has been re-categorize";
            public const string Requester_Re_open_Request = "Request has been re-opened by requester";
            public const string SAP_Closed_Request = "Document released in SAP DMS and request has been closed";
            public const string SAP_Assignee = "The request has been resolved by assignee. Kindly release document in SAP DMS and close the request in TSD portal.";
            public const string Request_Assigned_To_You = "Request is assigned to you. Kindly act on the same.";
            public const string Deputy_message = "You have appointed as a deputy for ";
            public const string Assignee_Resolve_ForL5 = "The request has been resolved by assignee. Kindly check the site assesement report.";
            public const string Assignee_DetailAnalysis_Request = "Your request has been goes to next appproval level for detail analysis";
    public const string Requester_Revoke_Request = "Your request has been revoked by the requester.";



        }

        public struct ActivityActionsStringAdmin
        {
            public const string Requester_Submit_Request = "Your request submitted successfully!";
            public const string Assignee_Change_Status_to_Query_To_User = "Your request status updated as query to requestor by Admin";
            public const string Requester_ReSubmitted_Request = "Admin re-submitted request";
            public const string Assignee_Change_Status_to_InProgress = "Request status updated as work in-progress by Admin";
            public const string Requester_Response_to_Query = "Admin responded back to query";
            public const string Requester_Change_Status_to_InProgress = "Admin responded back to query";
            public const string Requester_Closed_Request = "Request has been closed by Admin";
            public const string Assignee_Closed_Request = "The request has been resolved by Admin. Please close your request in TSD portal. In case of no feedback request will be getting auto closed after 7 days.";
            public const string Assignee_Closed_RequestL2 = "The request has been resolved by Admin. Kindly release document in SAP DMS and close the request in TSD portal.";
            public const string Assignee_Approved_Request = "Your request has been approved by Admin";
            public const string Assignee_Reject_Request = "Your request has been rejected by Admin";
            public const string Assignee_Transfer_Request = "Your request has been transferred to ";
            public const string Assignee_Re_categorize_Request = "Your request has been re-categorize by Admin";
            public const string Requester_Re_open_Request = "Request has been re-opened by Admin";
            public const string SAP_Closed_Request = "Document released in SAP DMS and request has been closed";
            public const string SAP_Assignee = "The request has been resolved by Admin. Kindly release document in SAP DMS and close the request in TSD portal.";
            public const string Request_Assigned_To_You = "Request is assigned to you. Kindly act on the same.";
            public const string Deputy_message = "You have appointed as a deputy for ";
        }

        public enum RequestStatus
        {
            Create = 0,
            Open = 1,
            Resolved = 2,
            Closed = 3,
            InProgress = 4,
            Query_To_User = 5,
            Re_categorize_Request = 6,
            Reject = 7,
            Re_open = 8,
            Approved = 9,
            Transfer_Call=10,
            ApprovedLIF =11,
            Detail_Analysis_Required =12,
            RESPONSE_TO_QUERY =13,
            Revoked=14
        }
        public struct RequestSatusName
        {
            public const string ApprovedLIF = "Approved LIF";
            public const string Detail_Analysis_Required = "Detail Analysis Required";
            public const string RESPONSE_TO_QUERY = "Response To Query";
        }
        public struct CallType
        {
            public const string L1 = "L1";
            public const string L2 = "L2";
            public const string L3 = "L3";
            public const string L4 = "L4";
            public const string L5 = "L5";
        }

        public static List<SelectListItem> GetTemplateList()
        {
            List<SelectListItem> selectListItems = new List<SelectListItem>();

          
                SelectListItem Status1 = new SelectListItem();
                Status1.Text = "Yes";
                Status1.Value = "Yes";
                selectListItems.Add(Status1);
           
                SelectListItem Status2 = new SelectListItem();
                Status2.Text = "No";
                Status2.Value = "No";
                selectListItems.Add(Status2);
           
            return selectListItems;
        }
    }
}