using System;
using System.Configuration;
using System.Net;
using System.Net.Mail;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using TSD.Util;

namespace TSD.Models
{
    public class MailConfig
    {
        public void SendMailTemplate(RequestTicketModel _ticket, string statusName, string logDesc, string sSubject, string toMail, string ccMail, string remarkTitle)
        {
            StringBuilder BodyHtml = new StringBuilder();
            BodyHtml.Append("<div>");
            BodyHtml.Append("<h2 style='color:#003b72;'>Technical Service Desk Request</h2>");
            BodyHtml.Append("<table><tbody>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px;padding:8px 20px;margin-right:2px;' colspan='1'>Ticket No</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Requestor Name</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Assignee/Approver Name</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='1'>Status</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='1'>" + Convert.ToString(_ticket.TiketId) + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + _ticket.RequesterName + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + _ticket.Assignee + "(" + _ticket.AssigneeDomainId + ")" + "</td>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='1'>" + statusName + "</td>" +
                            "</tr>");

            BodyHtml.Append(" <tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Request Type</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='3'>WTG Model</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + _ticket.RequestType + "</td>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='3'>" + _ticket.WTGModel + "</td>" +
                            "</tr>");

            //BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
            //                "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='3'>Assembly</td>" +
            //                "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Sub Assembly</td>" +                           
            //                "</tr>");
            //BodyHtml.Append("<tr>" +
            //                "<td style='padding: 8px 20px; margin-right: 2px;' colspan='3'>" + _ticket.AssemblyMain + "</td>" +
            //                "<td style='padding: 8px 20px; margin-right: 2px;' colspan='4'>" + _ticket.SubAssembly + "</td>" +                            
            //                "</tr>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Description</td>" +
                            //"<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Reason For Requirement</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + _ticket.RequestDiscription + "</td>" +
                            //"<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + _ticket.ReasonForRequirement + "</td>" +
                            "</tr>");

            if (!String.IsNullOrEmpty(_ticket.AssigneeRemark1))
            {
                BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>" + remarkTitle + "</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Message</td>" +
                            "</tr>");
                BodyHtml.Append("<tr>" +
                                "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + _ticket.AssigneeRemark1 + "</td>" +
                                "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + logDesc + "</td>" +
                                "</tr>");
            }
            else
            {
                BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='10'>Message</td>" +
                            "</tr>");
                BodyHtml.Append("<tr>" +
                                "<td style='padding: 8px 20px; margin-right: 2px;' colspan='10'>" + logDesc + "</td>" +
                                "</tr>");
            }

            BodyHtml.Append("</tbody></table>");

            BodyHtml.Append("<p style='margin-top:15px;'>Link to the TSD Portal is : <a href='https://ses.suzlon.com/TSD' target='_blank'>https://ses.suzlon.com/TSD</a> </p>");

            BodyHtml.Append("<p style='margin-top:20px;font-style:italic'>This is an system generated E-mail, do not reply</p>");
            BodyHtml.Append("<p style='margin-top: 20px; color: #003b72; font-weight: 600; font-size: 16px;'>Thanks and Regard's</p>" +
                            "<p style='margin-top:-10px;color:#003b72;'>Technical Service Desk</p>");

            BodyHtml.Append("</div>");
            SendMail(sSubject, BodyHtml.ToString(), toMail, ccMail, _ticket.CallType);
        }

        public void SendMailTicketCreated(RequestTicketModel _ticket, string toMail)
        {
            string sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " is raised";

            StringBuilder BodyHtml = new StringBuilder();
            BodyHtml.Append("<div>");
            BodyHtml.Append("<h2 style='color:#003b72;'>Technical Service Desk Request</h2>");
            BodyHtml.Append("<table><tbody>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px;padding:8px 20px;margin-right:2px;' colspan='1'>Ticket No</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Requestor Name</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Assignee/Approver Name</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='1'>Status</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='1'>" + Convert.ToString(_ticket.TiketId) + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + Utility.UppercaseFirstEach(_ticket.RequesterName) + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + Utility.UppercaseFirstEach(_ticket.Assignee) + "(" + _ticket.AssigneeDomainId + ")" + "</td>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='1'> Open </td>" +
                            "</tr>");

            BodyHtml.Append(" <tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='7'>Request Type</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='3'>WTG Model</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                 "<td style='padding: 8px 20px; margin-right: 2px;' colspan='7'>" + _ticket.RequestType + "</td>");

            if (_ticket.CallType == "L5")
            {
                BodyHtml.Append("<td style='padding: 8px 20px; margin-right: 2px;' colspan='3'>" + _ticket.WTGModelL5 + "</td>");
            }
            else
            {
                BodyHtml.Append("<td style='padding: 8px 20px; margin-right: 2px;' colspan='3'>" + _ticket.WTGModel + "</td>");
            }
            BodyHtml.Append("</tr>");


            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='10'>Description</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='10'>" + _ticket.RequestDiscription + "</td>" +
                            "</tr>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                        "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='10'>Message</td>" +
                        "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='10'>" + EnumCls.ActivityActionsString.Requester_Submit_Request + "</td>" +
                            "</tr>");

            BodyHtml.Append("</tbody></table>");

            BodyHtml.Append("<p style='margin-top:15px;'>Link to the TSD Portal is : <a href='https://ses.suzlon.com/TSD' target='_blank'>https://ses.suzlon.com/TSD</a> </p>");

            BodyHtml.Append("<p style='margin-top:20px;font-style:italic'>This is an system generated E-mail, do not reply</p>");
            BodyHtml.Append("<p style='margin-top: 20px; color: #003b72; font-weight: 600; font-size: 16px;'>Thanks and Regard's</p>" +
                            "<p style='margin-top:-10px;color:#003b72;'>Technical Service Desk</p>");

            BodyHtml.Append("</div>");
            SendMail(sSubject, BodyHtml.ToString(), toMail, "", _ticket.CallType);
        }

        public void SendMailTicketAssigned(RequestTicketModel _ticket, string toMail)
        {
            string sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " is assigned to you";

            StringBuilder BodyHtml = new StringBuilder();
            BodyHtml.Append("<div>");
            BodyHtml.Append("<h2 style='color:#003b72;'>Technical Service Desk Request</h2>");
            BodyHtml.Append("<table><tbody>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px;padding:8px 20px;margin-right:2px;' colspan='1'>Ticket No</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Requestor Name</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Assignee/Approver Name</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='1'>Status</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='1'>" + Convert.ToString(_ticket.TiketId) + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + Utility.UppercaseFirstEach(_ticket.RequesterName) + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + Utility.UppercaseFirstEach(_ticket.Assignee) + "(" + _ticket.AssigneeDomainId + ")" + "</td>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='1'> Open </td>" +
                            "</tr>");

            BodyHtml.Append(" <tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='7'>Request Type</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='3'>WTG Model</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                  "<td style='padding: 8px 20px; margin-right: 2px;' colspan='7'>" + _ticket.RequestType + "</td>");

            if (_ticket.CallType == "L5")
            {
                BodyHtml.Append("<td style='padding: 8px 20px; margin-right: 2px;' colspan='3'>" + _ticket.WTGModelL5 + "</td>");
            }
            else
            {
                BodyHtml.Append("<td style='padding: 8px 20px; margin-right: 2px;' colspan='3'>" + _ticket.WTGModel + "</td>");
            }
            BodyHtml.Append("</tr>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='10'>Description</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='10'>" + _ticket.RequestDiscription + "</td>" +
                            "</tr>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                        "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='10'>Message</td>" +
                        "</tr>");
            if (_ticket.CallType == "L5" && _ticket.ApproverLevel == 4)
            {
                BodyHtml.Append("<tr>" +
             "<td style='padding: 8px 20px; margin-right: 2px;' colspan='10'>" + EnumCls.ActivityActionsString.Assignee_Resolve_ForL5 + "</td>" +
             "</tr>");
            }
            else
            {
                BodyHtml.Append("<tr>" +
             "<td style='padding: 8px 20px; margin-right: 2px;' colspan='10'>" + EnumCls.ActivityActionsString.Request_Assigned_To_You + "</td>" +
             "</tr>");
            }
            BodyHtml.Append("</tbody></table>");

            BodyHtml.Append("<p style='margin-top:15px;'>Link to the TSD Portal is : <a href='https://ses.suzlon.com/TSD' target='_blank'>https://ses.suzlon.com/TSD</a> </p>");

            BodyHtml.Append("<p style='margin-top:20px;font-style:italic'>This is an system generated E-mail, do not reply</p>");
            BodyHtml.Append("<p style='margin-top: 20px; color: #003b72; font-weight: 600; font-size: 16px;'>Thanks and Regard's</p>" +
                            "<p style='margin-top:-10px;color:#003b72;'>Technical Service Desk</p>");

            BodyHtml.Append("</div>");
            SendMail(sSubject, BodyHtml.ToString(), toMail, "", _ticket.CallType);
        }

        public void SendMailTemplateQueryToUser(RequestTicketModel _ticket, string toMail, string ccMail)
        {
            string sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " updated as query to user";
            StringBuilder BodyHtml = new StringBuilder();
            BodyHtml.Append("<div>");
            BodyHtml.Append("<h2 style='color:#003b72;'>Technical Service Desk Request</h2>");
            BodyHtml.Append("<table><tbody>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px;padding:8px 20px;margin-right:2px;' colspan='1'>Ticket No</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Requestor Name</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Assignee/Approver Name</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='1'>Status</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='1'>" + Convert.ToString(_ticket.TiketId) + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + Utility.UppercaseFirstEach(_ticket.RequesterName) + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + Utility.UppercaseFirstEach(_ticket.Assignee) + "(" + _ticket.AssigneeDomainId + ")" + "</td>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='1'>Query To Requestor</td>" +
                            "</tr>");

            BodyHtml.Append(" <tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='7'>Request Type</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='3'>WTG Model</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                           "<td style='padding: 8px 20px; margin-right: 2px;' colspan='7'>" + _ticket.RequestType + "</td>");

            if (_ticket.CallType == "L5")
            {
                BodyHtml.Append("<td style='padding: 8px 20px; margin-right: 2px;' colspan='3'>" + _ticket.WTGModelL5 + "</td>");
            }
            else
            {
                BodyHtml.Append("<td style='padding: 8px 20px; margin-right: 2px;' colspan='3'>" + _ticket.WTGModel + "</td>");
            }
            BodyHtml.Append("</tr>");


            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Description</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Query to Requestor</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + _ticket.RequestDiscription + "</td>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + _ticket.AssigneeQuery + "</td>" +
                            "</tr>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='10'>Message</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                                 "<td style='padding: 8px 20px; margin-right: 2px;' colspan='10'>" + EnumCls.ActivityActionsString.Assignee_Change_Status_to_Query_To_User + "</td>" +
                                 "</tr>");

            BodyHtml.Append("</tbody></table>");

            BodyHtml.Append("<p style='margin-top:15px;'>Link to the TSD Portal is : <a href='https://ses.suzlon.com/TSD' target='_blank'>https://ses.suzlon.com/TSD</a> </p>");

            BodyHtml.Append("<p style='margin-top:20px;font-style:italic'>This is an system generated E-mail, do not reply</p>");
            BodyHtml.Append("<p style='margin-top: 20px; color: #003b72; font-weight: 600; font-size: 16px;'>Thanks and Regard's</p>" +
                            "<p style='margin-top:-10px;color:#003b72;'>Technical Service Desk</p>");

            BodyHtml.Append("</div>");

            SendMail(sSubject, BodyHtml.ToString(), toMail, ccMail, _ticket.CallType);
        }

        public void SendMailTemplateResponseToQuery(RequestTicketModel _ticket, string toMail, string ccMail)
        {
            string sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " updated as in-progress";

            StringBuilder BodyHtml = new StringBuilder();
            BodyHtml.Append("<div>");
            BodyHtml.Append("<h2 style='color:#003b72;'>Technical Service Desk Request</h2>");
            BodyHtml.Append("<table><tbody>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px;padding:8px 20px;margin-right:2px;' colspan='1'>Ticket No</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Requestor Name</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Assignee/Approver Name</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='1'>Status</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='1'>" + Convert.ToString(_ticket.TiketId) + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + Utility.UppercaseFirstEach(_ticket.RequesterName) + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + Utility.UppercaseFirstEach(_ticket.Assignee) + "(" + _ticket.AssigneeDomainId + ")" + "</td>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='1'> In-progress </td>" +
                            "</tr>");

            BodyHtml.Append(" <tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='7'>Request Type</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='3'>WTG Model</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='7'>" + _ticket.RequestType + "</td>");

                             if (_ticket.CallType == "L5")
                               {
                                     BodyHtml.Append("<td style='padding: 8px 20px; margin-right: 2px;' colspan='3'>" + _ticket.WTGModelL5 + "</td>");
                               }
                             else
                              {
                                 BodyHtml.Append("<td style='padding: 8px 20px; margin-right: 2px;' colspan='3'>" + _ticket.WTGModel + "</td>");
                              }
            BodyHtml.Append("</tr>");


            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Description</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Query to Requestor</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + _ticket.RequestDiscription + "</td>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + _ticket.AssigneeQuery + "</td>" +
                            "</tr>");

            if (!String.IsNullOrEmpty(_ticket.AnswerQuery))
            {
                BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Response to query</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Message</td>" +
                            "</tr>");
                BodyHtml.Append("<tr>" +
                                "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + _ticket.AnswerQuery + "</td>" +
                                "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + EnumCls.ActivityActionsString.Requester_Response_to_Query + "</td>" +
                                "</tr>");
            }
            else
            {
                BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='10'>Message</td>" +
                            "</tr>");
                BodyHtml.Append("<tr>" +
                                "<td style='padding: 8px 20px; margin-right: 2px;' colspan='10'>" + EnumCls.ActivityActionsString.Requester_Response_to_Query + "</td>" +
                                "</tr>");
            }

            BodyHtml.Append("</tbody></table>");

            BodyHtml.Append("<p style='margin-top:15px;'>Link to the TSD Portal is : <a href='https://ses.suzlon.com/TSD' target='_blank'>https://ses.suzlon.com/TSD</a> </p>");

            BodyHtml.Append("<p style='margin-top:20px;font-style:italic'>This is an system generated E-mail, do not reply</p>");
            BodyHtml.Append("<p style='margin-top: 20px; color: #003b72; font-weight: 600; font-size: 16px;'>Thanks and Regard's</p>" +
                            "<p style='margin-top:-10px;color:#003b72;'>Technical Service Desk</p>");

            BodyHtml.Append("</div>");
            SendMail(sSubject, BodyHtml.ToString(), toMail, ccMail, _ticket.CallType);
        }

        public void SendMailTransferRequestInitiator(RequestTicketModel _ticket, string toMail, RequestTicketModel _Newticket)
        {
            string sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " is transferred";

            StringBuilder BodyHtml = new StringBuilder();
            BodyHtml.Append("<div>");
            BodyHtml.Append("<h2 style='color:#003b72;'>Technical Service Desk Request</h2>");
            BodyHtml.Append("<table><tbody>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px;padding:8px 20px;margin-right:2px;' colspan='1'>Ticket No</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Requestor Name</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Assignee/Approver Name</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='1'>Status</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='1'>" + Convert.ToString(_ticket.TiketId) + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + Utility.UppercaseFirstEach(_ticket.RequesterName) + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + Utility.UppercaseFirstEach(_ticket.Assignee) + "(" + _ticket.AssigneeDomainId + ")" + "</td>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='1'> Open </td>" +
                            "</tr>");

            BodyHtml.Append(" <tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='7'>Request Type</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='3'>WTG Model</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                             "<td style='padding: 8px 20px; margin-right: 2px;' colspan='7'>" + _ticket.RequestType + "</td>");

            if (_ticket.CallType == "L5")
            {
                BodyHtml.Append("<td style='padding: 8px 20px; margin-right: 2px;' colspan='3'>" + _ticket.WTGModelL5 + "</td>");
            }
            else
            {
                BodyHtml.Append("<td style='padding: 8px 20px; margin-right: 2px;' colspan='3'>" + _ticket.WTGModel + "</td>");
            }
            BodyHtml.Append("</tr>");
            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='10'>Description</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='10'>" + _ticket.RequestDiscription + "</td>" +
                            "</tr>");


            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                        "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='10'>Message</td>" +
                        "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='10'>" + EnumCls.ActivityActionsString.Assignee_Transfer_Request + Utility.UppercaseFirstEach(_Newticket.Assignee) + "(" + _Newticket.AssigneeDomainId + ")" + "</td>" +
                            "</tr>");


            BodyHtml.Append("</tbody></table>");

            BodyHtml.Append("<p style='margin-top:15px;'>Link to the TSD Portal is : <a href='https://ses.suzlon.com/TSD' target='_blank'>https://ses.suzlon.com/TSD</a> </p>");

            BodyHtml.Append("<p style='margin-top:20px;font-style:italic'>This is an system generated E-mail, do not reply</p>");
            BodyHtml.Append("<p style='margin-top: 20px; color: #003b72; font-weight: 600; font-size: 16px;'>Thanks and Regard's</p>" +
                            "<p style='margin-top:-10px;color:#003b72;'>Technical Service Desk</p>");

            BodyHtml.Append("</div>");
            SendMail(sSubject, BodyHtml.ToString(), toMail, "", _ticket.CallType);
        }

        public void SendMailReCategoriesRequestor(RequestTicketModel _ticket, string toMail, string ccMail)
        {
            string sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " is Re-categorize Request";
            StringBuilder BodyHtml = new StringBuilder();
            BodyHtml.Append("<div>");
            BodyHtml.Append("<h2 style='color:#003b72;'>Technical Service Desk Request</h2>");
            BodyHtml.Append("<table><tbody>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px;padding:8px 20px;margin-right:2px;' colspan='1'>Ticket No</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Requestor Name</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Assignee/Approver Name</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='1'>Status</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='1'>" + Convert.ToString(_ticket.TiketId) + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + Utility.UppercaseFirstEach(_ticket.RequesterName) + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + Utility.UppercaseFirstEach(_ticket.Assignee) + "(" + _ticket.AssigneeDomainId + ")" + "</td>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='1'>Re-categorize</td>" +
                            "</tr>");

            BodyHtml.Append(" <tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='7'>Request Type</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='3'>WTG Model</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                             "<td style='padding: 8px 20px; margin-right: 2px;' colspan='7'>" + _ticket.RequestType + "</td>");

            if (_ticket.CallType == "L5")
            {
                BodyHtml.Append("<td style='padding: 8px 20px; margin-right: 2px;' colspan='3'>" + _ticket.WTGModelL5 + "</td>");
            }
            else
            {
                BodyHtml.Append("<td style='padding: 8px 20px; margin-right: 2px;' colspan='3'>" + _ticket.WTGModel + "</td>");
            }
            BodyHtml.Append("</tr>");


            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Description</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Re-categorize Comment</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + _ticket.RequestDiscription + "</td>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + _ticket.AssigneeRemark1 + "</td>" +
                            "</tr>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='10'>Message</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                                 "<td style='padding: 8px 20px; margin-right: 2px;' colspan='10'>" + EnumCls.ActivityActionsString.Assignee_Re_categorize_Request + " And transferred to " + Utility.UppercaseFirstEach(_ticket.Assignee) + "(" + _ticket.AssigneeDomainId + ")</td>" +
                                 "</tr>");

            BodyHtml.Append("</tbody></table>");

            BodyHtml.Append("<p style='margin-top:15px;'>Link to the TSD Portal is : <a href='https://ses.suzlon.com/TSD' target='_blank'>https://ses.suzlon.com/TSD</a> </p>");

            BodyHtml.Append("<p style='margin-top:20px;font-style:italic'>This is an system generated E-mail, do not reply</p>");
            BodyHtml.Append("<p style='margin-top: 20px; color: #003b72; font-weight: 600; font-size: 16px;'>Thanks and Regard's</p>" +
                            "<p style='margin-top:-10px;color:#003b72;'>Technical Service Desk</p>");

            BodyHtml.Append("</div>");

            SendMail(sSubject, BodyHtml.ToString(), toMail, ccMail, _ticket.CallType);
        }

        public void SendMailResolved(RequestTicketModel _ticket, string toMail, string ccMail)
        {
            string sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " is Resolved";
            StringBuilder BodyHtml = new StringBuilder();
            BodyHtml.Append("<div>");
            BodyHtml.Append("<h2 style='color:#003b72;'>Technical Service Desk Request</h2>");
            BodyHtml.Append("<table><tbody>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px;padding:8px 20px;margin-right:2px;' colspan='1'>Ticket No</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Requestor Name</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Assignee Name</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='1'>Status</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='1'>" + Convert.ToString(_ticket.TiketId) + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + Utility.UppercaseFirstEach(_ticket.RequesterName) + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + Utility.UppercaseFirstEach(_ticket.Assignee) + "(" + _ticket.AssigneeDomainId + ")" + "</td>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='1'>Resolved</td>" +
                            "</tr>");

            BodyHtml.Append(" <tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='7'>Request Type</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='3'>WTG Model</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                  "<td style='padding: 8px 20px; margin-right: 2px;' colspan='7'>" + _ticket.RequestType + "</td>");

            if (_ticket.CallType == "L5")
            {
                BodyHtml.Append("<td style='padding: 8px 20px; margin-right: 2px;' colspan='3'>" + _ticket.WTGModelL5 + "</td>");
            }
            else
            {
                BodyHtml.Append("<td style='padding: 8px 20px; margin-right: 2px;' colspan='3'>" + _ticket.WTGModel + "</td>");
            }
            BodyHtml.Append("</tr>");




            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Description</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Assignee/Approver Remark</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + _ticket.RequestDiscription + "</td>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + _ticket.AssigneeRemark1 + "</td>" +
                            "</tr>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='10'>Message</td>" +
                            "</tr>");
            if (_ticket.CallType == EnumCls.CallType.L1)
            {
                BodyHtml.Append("<tr>" +
                                 "<td style='padding: 8px 20px; margin-right: 2px;' colspan='10'>" + EnumCls.ActivityActionsString.Assignee_Closed_Request +
                                 "</tr>");
            }
            else if (_ticket.CallType == EnumCls.CallType.L5)
            {
                BodyHtml.Append("<tr>" +
                                 "<td style='padding: 8px 20px; margin-right: 2px;' colspan='10'>" + EnumCls.ActivityActionsString.Assignee_Resolve_ForL5 +
                                 "</tr>");
            }
            else
            {
                BodyHtml.Append("<tr>" +
                               "<td style='padding: 8px 20px; margin-right: 2px;' colspan='10'>" + EnumCls.ActivityActionsString.SAP_Assignee +
                               "</tr>");
            }


            BodyHtml.Append("</tbody></table>");

            BodyHtml.Append("<p style='margin-top:15px;'>Link to the TSD Portal is : <a href='https://ses.suzlon.com/TSD' target='_blank'>https://ses.suzlon.com/TSD</a> </p>");

            BodyHtml.Append("<p style='margin-top:20px;font-style:italic'>This is an system generated E-mail, do not reply</p>");
            BodyHtml.Append("<p style='margin-top: 20px; color: #003b72; font-weight: 600; font-size: 16px;'>Thanks and Regard's</p>" +
                            "<p style='margin-top:-10px;color:#003b72;'>Technical Service Desk</p>");

            BodyHtml.Append("</div>");

            SendMail(sSubject, BodyHtml.ToString(), toMail, ccMail, _ticket.CallType);
        }

        public void SendMailApprovedLIF(RequestTicketModel _ticket, string toMail, string ccMail)
        {
            string sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " is ApprovedLIF";
            StringBuilder BodyHtml = new StringBuilder();
            BodyHtml.Append("<div>");
            BodyHtml.Append("<h2 style='color:#003b72;'>Technical Service Desk Request</h2>");
            BodyHtml.Append("<table><tbody>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px;padding:8px 20px;margin-right:2px;' colspan='1'>Ticket No</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Requestor Name</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Assignee Name</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='1'>Status</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='1'>" + Convert.ToString(_ticket.TiketId) + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + Utility.UppercaseFirstEach(_ticket.RequesterName) + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + Utility.UppercaseFirstEach(_ticket.Assignee) + "(" + _ticket.AssigneeDomainId + ")" + "</td>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='1'>ApprovedLIF</td>" +
                            "</tr>");

            BodyHtml.Append(" <tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='7'>Request Type</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='3'>WTG Model</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                  "<td style='padding: 8px 20px; margin-right: 2px;' colspan='7'>" + _ticket.RequestType + "</td>");

            if (_ticket.CallType == "L5")
            {
                BodyHtml.Append("<td style='padding: 8px 20px; margin-right: 2px;' colspan='3'>" + _ticket.WTGModelL5 + "</td>");
            }
            else
            {
                BodyHtml.Append("<td style='padding: 8px 20px; margin-right: 2px;' colspan='3'>" + _ticket.WTGModel + "</td>");
            }
            BodyHtml.Append("</tr>");




            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Description</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Assignee/Approver Remark</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + _ticket.RequestDiscription + "</td>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + _ticket.AssigneeRemark1 + "</td>" +
                            "</tr>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='10'>Message</td>" +
                            "</tr>");
            if (_ticket.CallType == EnumCls.CallType.L1)
            {
                BodyHtml.Append("<tr>" +
                                 "<td style='padding: 8px 20px; margin-right: 2px;' colspan='10'>" + EnumCls.ActivityActionsString.Assignee_Closed_Request +
                                 "</tr>");
            }
            else if (_ticket.CallType == EnumCls.CallType.L5)
            {
                BodyHtml.Append("<tr>" +
                                 "<td style='padding: 8px 20px; margin-right: 2px;' colspan='10'>" + EnumCls.ActivityActionsString.Assignee_Resolve_ForL5 +
                                 "</tr>");
            }
            else
            {
                BodyHtml.Append("<tr>" +
                               "<td style='padding: 8px 20px; margin-right: 2px;' colspan='10'>" + EnumCls.ActivityActionsString.SAP_Assignee +
                               "</tr>");
            }


            BodyHtml.Append("</tbody></table>");

            BodyHtml.Append("<p style='margin-top:15px;'>Link to the TSD Portal is : <a href='https://ses.suzlon.com/TSD' target='_blank'>https://ses.suzlon.com/TSD</a> </p>");

            BodyHtml.Append("<p style='margin-top:20px;font-style:italic'>This is an system generated E-mail, do not reply</p>");
            BodyHtml.Append("<p style='margin-top: 20px; color: #003b72; font-weight: 600; font-size: 16px;'>Thanks and Regard's</p>" +
                            "<p style='margin-top:-10px;color:#003b72;'>Technical Service Desk</p>");

            BodyHtml.Append("</div>");

            SendMail(sSubject, BodyHtml.ToString(), toMail, ccMail, _ticket.CallType);
        }

        public void SendMailApproved(RequestTicketModel _ticket, string toMail, string ccMail)
        {
            string sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " is Approved";
            StringBuilder BodyHtml = new StringBuilder();
            BodyHtml.Append("<div>");
            BodyHtml.Append("<h2 style='color:#003b72;'>Technical Service Desk Request</h2>");
            BodyHtml.Append("<table><tbody>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px;padding:8px 20px;margin-right:2px;' colspan='1'>Ticket No</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Requestor Name</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Approver Name</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='1'>Status</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='1'>" + Convert.ToString(_ticket.TiketId) + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + Utility.UppercaseFirstEach(_ticket.RequesterName) + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + Utility.UppercaseFirstEach(_ticket.Assignee) + "(" + _ticket.AssigneeDomainId + ")" + "</td>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='1'>Approved</td>" +
                            "</tr>");

            BodyHtml.Append(" <tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='7'>Request Type</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='3'>WTG Model</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                   "<td style='padding: 8px 20px; margin-right: 2px;' colspan='7'>" + _ticket.RequestType + "</td>");

            if (_ticket.CallType == "L5")
            {
                BodyHtml.Append("<td style='padding: 8px 20px; margin-right: 2px;' colspan='3'>" + _ticket.WTGModelL5 + "</td>");
            }
            else
            {
                BodyHtml.Append("<td style='padding: 8px 20px; margin-right: 2px;' colspan='3'>" + _ticket.WTGModel + "</td>");
            }
            BodyHtml.Append("</tr>");



            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Description</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Approval Remark</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + _ticket.RequestDiscription + "</td>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + _ticket.AssigneeRemark1 + "</td>" +
                            "</tr>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='10'>Message</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                                 "<td style='padding: 8px 20px; margin-right: 2px;' colspan='10'>" + EnumCls.ActivityActionsString.Assignee_Approved_Request + ". </td>" +
                                 "</tr>");

            BodyHtml.Append("</tbody></table>");

            BodyHtml.Append("<p style='margin-top:15px;'>Link to the TSD Portal is : <a href='https://ses.suzlon.com/TSD' target='_blank'>https://ses.suzlon.com/TSD</a> </p>");

            BodyHtml.Append("<p style='margin-top:20px;font-style:italic'>This is an system generated E-mail, do not reply</p>");
            BodyHtml.Append("<p style='margin-top: 20px; color: #003b72; font-weight: 600; font-size: 16px;'>Thanks and Regard's</p>" +
                            "<p style='margin-top:-10px;color:#003b72;'>Technical Service Desk</p>");

            BodyHtml.Append("</div>");

            SendMail(sSubject, BodyHtml.ToString(), toMail, ccMail, _ticket.CallType);
        }

        public void SendMailClosed(RequestTicketModel _ticket, string toMail, string ccMail)
        {
            string sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " is Closed";
            StringBuilder BodyHtml = new StringBuilder();
            BodyHtml.Append("<div>");
            BodyHtml.Append("<h2 style='color:#003b72;'>Technical Service Desk Request</h2>");
            BodyHtml.Append("<table><tbody>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px;padding:8px 20px;margin-right:2px;' colspan='1'>Ticket No</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Requestor Name</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Assignee/Approver Name</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='1'>Status</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='1'>" + Convert.ToString(_ticket.TiketId) + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + Utility.UppercaseFirstEach(_ticket.RequesterName) + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + Utility.UppercaseFirstEach(_ticket.Assignee) + "(" + _ticket.AssigneeDomainId + ")" + "</td>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='1'>Close</td>" +
                            "</tr>");

            BodyHtml.Append(" <tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='7'>Request Type</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='3'>WTG Model</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                   "<td style='padding: 8px 20px; margin-right: 2px;' colspan='7'>" + _ticket.RequestType + "</td>");

            if (_ticket.CallType == "L5")
            {
                BodyHtml.Append("<td style='padding: 8px 20px; margin-right: 2px;' colspan='3'>" + _ticket.WTGModelL5 + "</td>");
            }
            else
            {
                BodyHtml.Append("<td style='padding: 8px 20px; margin-right: 2px;' colspan='3'>" + _ticket.WTGModel + "</td>");
            }
            BodyHtml.Append("</tr>");



            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Description</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Assignee/Approver Remark</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + _ticket.RequestDiscription + "</td>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + _ticket.AssigneeRemark1 + "</td>" +
                            "</tr>");

            if (!string.IsNullOrEmpty(_ticket.CloseReopenRemark))
            {
                BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Close Remark</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Message</td>" +
                            "</tr>");
                BodyHtml.Append("<tr>" +
                                "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + _ticket.CloseReopenRemark + "</td>" +
                                "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + EnumCls.ActivityActionsString.Requester_Closed_Request + "</td>" +
                                "</tr>");
            }
            else
            {
                BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='10'>Message</td>" +
                            "</tr>");
                BodyHtml.Append("<tr>" +
                                "<td style='padding: 8px 20px; margin-right: 2px;' colspan='10'>" + EnumCls.ActivityActionsString.Requester_Closed_Request + "</td>" +
                                "</tr>");
            }

            BodyHtml.Append("</tbody></table>");

            BodyHtml.Append("<p style='margin-top:15px;'>Link to the TSD Portal is : <a href='https://ses.suzlon.com/TSD' target='_blank'>https://ses.suzlon.com/TSD</a> </p>");

            BodyHtml.Append("<p style='margin-top:20px;font-style:italic'>This is an system generated E-mail, do not reply</p>");
            BodyHtml.Append("<p style='margin-top: 20px; color: #003b72; font-weight: 600; font-size: 16px;'>Thanks and Regard's</p>" +
                            "<p style='margin-top:-10px;color:#003b72;'>Technical Service Desk</p>");

            BodyHtml.Append("</div>");

            SendMail(sSubject, BodyHtml.ToString(), toMail, ccMail, _ticket.CallType);
        }

        public void SendMailReOpen(RequestTicketModel _ticket, string toMail, string ccMail)
        {
            string sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " is Re-opened";
            StringBuilder BodyHtml = new StringBuilder();
            BodyHtml.Append("<div>");
            BodyHtml.Append("<h2 style='color:#003b72;'>Technical Service Desk Request</h2>");
            BodyHtml.Append("<table><tbody>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px;padding:8px 20px;margin-right:2px;' colspan='1'>Ticket No</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Requestor Name</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Assignee/Approver Name</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='1'>Status</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='1'>" + Convert.ToString(_ticket.TiketId) + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + Utility.UppercaseFirstEach(_ticket.RequesterName) + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + Utility.UppercaseFirstEach(_ticket.Assignee) + "(" + _ticket.AssigneeDomainId + ")" + "</td>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='1'>Re-open</td>" +
                            "</tr>");

            BodyHtml.Append(" <tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='7'>Request Type</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='3'>WTG Model</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                           "<td style='padding: 8px 20px; margin-right: 2px;' colspan='7'>" + _ticket.RequestType + "</td>");

            if (_ticket.CallType == "L5")
            {
                BodyHtml.Append("<td style='padding: 8px 20px; margin-right: 2px;' colspan='3'>" + _ticket.WTGModelL5 + "</td>");
            }
            else
            {
                BodyHtml.Append("<td style='padding: 8px 20px; margin-right: 2px;' colspan='3'>" + _ticket.WTGModel + "</td>");
            }
            BodyHtml.Append("</tr>");



            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Description</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Assignee/Approver Remark</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + _ticket.RequestDiscription + "</td>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + _ticket.AssigneeRemark1 + "</td>" +
                            "</tr>");

            if (!String.IsNullOrEmpty(_ticket.AnswerQuery))
            {
                BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Re-open Remark</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Message</td>" +
                            "</tr>");
                BodyHtml.Append("<tr>" +
                                "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + _ticket.CloseReopenRemark + "</td>" +
                                "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + EnumCls.ActivityActionsString.Requester_Re_open_Request + "</td>" +
                                "</tr>");
            }
            else
            {
                BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='10'>Message</td>" +
                            "</tr>");
                BodyHtml.Append("<tr>" +
                                "<td style='padding: 8px 20px; margin-right: 2px;' colspan='10'>" + EnumCls.ActivityActionsString.Requester_Re_open_Request + "</td>" +
                                "</tr>");
            }

            BodyHtml.Append("</tbody></table>");

            BodyHtml.Append("<p style='margin-top:15px;'>Link to the TSD Portal is : <a href='https://ses.suzlon.com/TSD' target='_blank'>https://ses.suzlon.com/TSD</a> </p>");

            BodyHtml.Append("<p style='margin-top:20px;font-style:italic'>This is an system generated E-mail, do not reply</p>");
            BodyHtml.Append("<p style='margin-top: 20px; color: #003b72; font-weight: 600; font-size: 16px;'>Thanks and Regard's</p>" +
                            "<p style='margin-top:-10px;color:#003b72;'>Technical Service Desk</p>");

            BodyHtml.Append("</div>");

            SendMail(sSubject, BodyHtml.ToString(), toMail, ccMail, _ticket.CallType);
        }

        public void SendMailReject(RequestTicketModel _ticket, string toMail, string ccMail)
        {
            string sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " is Rejected";
            StringBuilder BodyHtml = new StringBuilder();
            BodyHtml.Append("<div>");
            BodyHtml.Append("<h2 style='color:#003b72;'>Technical Service Desk Request</h2>");
            BodyHtml.Append("<table><tbody>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px;padding:8px 20px;margin-right:2px;' colspan='1'>Ticket No</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Requestor Name</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Assignee/Approver Name</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='1'>Status</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='1'>" + Convert.ToString(_ticket.TiketId) + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + Utility.UppercaseFirstEach(_ticket.RequesterName) + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + Utility.UppercaseFirstEach(_ticket.Assignee) + "(" + _ticket.AssigneeDomainId + ")" + "</td>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='1'>Rejected</td>" +
                            "</tr>");

            BodyHtml.Append(" <tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='7'>Request Type</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='3'>WTG Model</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='7'>" + _ticket.RequestType + "</td>");

            if (_ticket.CallType == "L5")
            {
                BodyHtml.Append("<td style='padding: 8px 20px; margin-right: 2px;' colspan='3'>" + _ticket.WTGModelL5 + "</td>");
            }
            else
            {
                BodyHtml.Append("<td style='padding: 8px 20px; margin-right: 2px;' colspan='3'>" + _ticket.WTGModel + "</td>");
            }
            BodyHtml.Append("</tr>");



            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Description</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Reason for Reject</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + _ticket.RequestDiscription + "</td>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + _ticket.AssigneeRemark1 + "</td>" +
                            "</tr>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='10'>Message</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                                 "<td style='padding: 8px 20px; margin-right: 2px;' colspan='10'>" + EnumCls.ActivityActionsString.Assignee_Reject_Request + ". </td>" +
                                 "</tr>");

            BodyHtml.Append("</tbody></table>");

            BodyHtml.Append("<p style='margin-top:15px;'>Link to the TSD Portal is : <a href='https://ses.suzlon.com/TSD' target='_blank'>https://ses.suzlon.com/TSD</a> </p>");

            BodyHtml.Append("<p style='margin-top:20px;font-style:italic'>This is an system generated E-mail, do not reply</p>");
            BodyHtml.Append("<p style='margin-top: 20px; color: #003b72; font-weight: 600; font-size: 16px;'>Thanks and Regard's</p>" +
                            "<p style='margin-top:-10px;color:#003b72;'>Technical Service Desk</p>");

            BodyHtml.Append("</div>");

            SendMail(sSubject, BodyHtml.ToString(), toMail, ccMail, _ticket.CallType);
        }

        public void SendMailDeputy(RequestDeputy requestDeputy, string toMail, UserInfo userInfo)
        {
            string sSubject = "Appointed as a deputy";

            StringBuilder BodyHtml = new StringBuilder();
            BodyHtml.Append("<div>");
            BodyHtml.Append("<h2 style='color:#003b72;'>Technical Service Desk Request</h2>");
            BodyHtml.Append("<table><tbody>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>User name</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Deputy Name</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + Utility.UppercaseFirstEach(userInfo.Name) + "(" + userInfo.DomainID + ")</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + Utility.UppercaseFirstEach(requestDeputy.DeputyName) + "</td>" +
                            "</tr>");


            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                        "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='10'>Message</td>" +
                        "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='10'>" + EnumCls.ActivityActionsString.Deputy_message + userInfo.Name + "(" + userInfo.DomainID + ")</td>" +
                            "</tr>");

            BodyHtml.Append("</tbody></table>");

            BodyHtml.Append("<p style='margin-top:15px;'>Link to the TSD Portal is : <a href='https://ses.suzlon.com/TSD' target='_blank'>https://ses.suzlon.com/TSD</a> </p>");

            BodyHtml.Append("<p style='margin-top:20px;font-style:italic'>This is an system generated E-mail, do not reply</p>");
            BodyHtml.Append("<p style='margin-top: 20px; color: #003b72; font-weight: 600; font-size: 16px;'>Thanks and Regard's</p>" +
                            "<p style='margin-top:-10px;color:#003b72;'>Technical Service Desk</p>");

            BodyHtml.Append("</div>");
            SendMail(sSubject, BodyHtml.ToString(), toMail, userInfo.EmailId, "");
        }

        public void SendMailInProgress(RequestTicketModel _ticket, string toMail, string ccMail)
        {
            string sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " is In-Progress";
            StringBuilder BodyHtml = new StringBuilder();
            BodyHtml.Append("<div>");
            BodyHtml.Append("<h2 style='color:#003b72;'>Technical Service Desk Request</h2>");
            BodyHtml.Append("<table><tbody>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px;padding:8px 20px;margin-right:2px;' colspan='1'>Ticket No</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Requestor Name</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Assignee/Approver Name</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='1'>Status</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='1'>" + Convert.ToString(_ticket.TiketId) + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + Utility.UppercaseFirstEach(_ticket.RequesterName) + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + Utility.UppercaseFirstEach(_ticket.Assignee) + "(" + _ticket.AssigneeDomainId + ")" + "</td>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='1'>In-Progress</td>" +
                            "</tr>");

            BodyHtml.Append(" <tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='7'>Request Type</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='3'>WTG Model</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                           "<td style='padding: 8px 20px; margin-right: 2px;' colspan='7'>" + _ticket.RequestType + "</td>");

            if (_ticket.CallType == "L5")
            {
                BodyHtml.Append("<td style='padding: 8px 20px; margin-right: 2px;' colspan='3'>" + _ticket.WTGModelL5 + "</td>");
            }
            else
            {
                BodyHtml.Append("<td style='padding: 8px 20px; margin-right: 2px;' colspan='3'>" + _ticket.WTGModel + "</td>");
            }
            BodyHtml.Append("</tr>");



            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Description</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Assignee/Approver Remark</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + _ticket.RequestDiscription + "</td>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + _ticket.AssigneeRemark1 + "</td>" +
                            "</tr>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='10'>Message</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                                 "<td style='padding: 8px 20px; margin-right: 2px;' colspan='10'>" + EnumCls.ActivityActionsString.Assignee_Change_Status_to_InProgress +
                                 "</tr>");

            BodyHtml.Append("</tbody></table>");

            BodyHtml.Append("<p style='margin-top:15px;'>Link to the TSD Portal is : <a href='https://ses.suzlon.com/TSD' target='_blank'>https://ses.suzlon.com/TSD</a> </p>");

            BodyHtml.Append("<p style='margin-top:20px;font-style:italic'>This is an system generated E-mail, do not reply</p>");
            BodyHtml.Append("<p style='margin-top: 20px; color: #003b72; font-weight: 600; font-size: 16px;'>Thanks and Regard's</p>" +
                            "<p style='margin-top:-10px;color:#003b72;'>Technical Service Desk</p>");

            BodyHtml.Append("</div>");

            SendMail(sSubject, BodyHtml.ToString(), toMail, ccMail, _ticket.CallType);
        }

        public void SendMailSAPClose(RequestTicketModel _ticket, string toMail, string ccMail)
        {
            string sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " is Closed";
            StringBuilder BodyHtml = new StringBuilder();
            BodyHtml.Append("<div>");
            BodyHtml.Append("<h2 style='color:#003b72;'>Technical Service Desk Request</h2>");
            BodyHtml.Append("<table><tbody>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px;padding:8px 20px;margin-right:2px;' colspan='1'>Ticket No</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Requestor Name</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>SAP DMS Closure</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='1'>Status</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='1'>" + Convert.ToString(_ticket.TiketId) + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + Utility.UppercaseFirstEach(_ticket.RequesterName) + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + Utility.UppercaseFirstEach(_ticket.Assignee) + "(" + _ticket.AssigneeDomainId + ")" + "</td>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='1'>Closed</td>" +
                            "</tr>");

            BodyHtml.Append(" <tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='7'>Request Type</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='3'>WTG Model</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='7'>" + _ticket.RequestType + "</td>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='3'>" + _ticket.WTGModel + "</td>" +
                            "</tr>");


            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                                       "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Description</td>" +
                                       "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Assignee/Approver Remark</td>" +
                                       "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + _ticket.RequestDiscription + "</td>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + _ticket.AssigneeRemark1 + "</td>" +
                            "</tr>");

            if (!string.IsNullOrEmpty(_ticket.CloseReopenRemark))
            {
                BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Close Remark</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Message</td>" +
                            "</tr>");
                BodyHtml.Append("<tr>" +
                                "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + _ticket.CloseReopenRemark + "</td>" +
                                "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + EnumCls.ActivityActionsString.SAP_Closed_Request + "</td>" +
                                "</tr>");
            }
            else
            {
                BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='10'>Message</td>" +
                            "</tr>");
                BodyHtml.Append("<tr>" +
                                "<td style='padding: 8px 20px; margin-right: 2px;' colspan='10'>" + EnumCls.ActivityActionsString.SAP_Closed_Request + "</td>" +
                                "</tr>");
            }


            BodyHtml.Append("</tbody></table>");

            BodyHtml.Append("<p style='margin-top:15px;'>Link to the TSD Portal is : <a href='https://ses.suzlon.com/TSD' target='_blank'>https://ses.suzlon.com/TSD</a> </p>");

            BodyHtml.Append("<p style='margin-top:20px;font-style:italic'>This is an system generated E-mail, do not reply</p>");
            BodyHtml.Append("<p style='margin-top: 20px; color: #003b72; font-weight: 600; font-size: 16px;'>Thanks and Regard's</p>" +
                            "<p style='margin-top:-10px;color:#003b72;'>Technical Service Desk</p>");

            BodyHtml.Append("</div>");

            SendMail(sSubject, BodyHtml.ToString(), toMail, ccMail, _ticket.CallType);
        }

        public void SendMailRevoke(RequestTicketModel _ticket, string remark, string toMail, string ccMail)
        {
            string sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " has been Revoked";

            StringBuilder BodyHtml = new StringBuilder();
            BodyHtml.Append("<div>");
            BodyHtml.Append("<h2 style='color:#003b72;'>Technical Service Desk Request</h2>");
            BodyHtml.Append("<table><tbody>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px;padding:8px 20px;margin-right:2px;' colspan='1'>Ticket No</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Requestor Name</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Assignee/Approver Name</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='1'>Status</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='1'>" + Convert.ToString(_ticket.TiketId) + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + Utility.UppercaseFirstEach(_ticket.RequesterName) + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + Utility.UppercaseFirstEach(_ticket.Assignee) + "(" + _ticket.AssigneeDomainId + ")" + "</td>" +
                            "<td style='padding: 8px 20px; margin-right: 2px; color:#d9534f; font-weight:bold;' colspan='1'>Revoked</td>" +
                            "</tr>");

            BodyHtml.Append(" <tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Request Type</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>WTG Model</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + _ticket.RequestType + "</td>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + (_ticket.CallType == "L5" ? _ticket.WTGModelL5 : _ticket.WTGModel) + "</td>" +
                            "</tr>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Description</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Reason for Revoke</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + _ticket.RequestDiscription + "</td>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + remark + "</td>" +
                            "</tr>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                        "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='10'>Message</td>" +
                        "</tr>");
            BodyHtml.Append("<tr>" +
                             "<td style='padding: 8px 20px; margin-right: 2px;' colspan='10'>" + EnumCls.ActivityActionsString.Requester_Revoke_Request + "</td>" +
                             "</tr>");

            BodyHtml.Append("</tbody></table>");
            BodyHtml.Append("<p style='margin-top:15px;'>Link to the TSD Portal is : <a href='https://ses.suzlon.com/TSD' target='_blank'>https://ses.suzlon.com/TSD</a> </p>");
            BodyHtml.Append("<p style='margin-top:20px;font-style:italic'>This is an system generated E-mail, do not reply</p>");
            BodyHtml.Append("<p style='margin-top: 20px; color: #003b72; font-weight: 600; font-size: 16px;'>Thanks and Regard's</p>" +
                            "<p style='margin-top:-10px;color:#003b72;'>Technical Service Desk</p>");
            BodyHtml.Append("</div>");

            SendMail(sSubject, BodyHtml.ToString(), toMail, ccMail, _ticket.CallType);
        }

        public void SendMailChangePriority(RequestTicketModel _ticket, string newPriority, string toMail, string ccMail)
        {
            string sSubject = "Request " + Convert.ToString(_ticket.TiketId) + " - Priority Changed to " + newPriority;

            StringBuilder BodyHtml = new StringBuilder();
            BodyHtml.Append("<div>");
            BodyHtml.Append("<h2 style='color:#003b72;'>Technical Service Desk Request</h2>");
            BodyHtml.Append("<table><tbody>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px;padding:8px 20px;margin-right:2px;' colspan='1'>Ticket No</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Requestor Name</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='4'>Assignee/Approver Name</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='1'>Status</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='1'>" + Convert.ToString(_ticket.TiketId) + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + Utility.UppercaseFirstEach(_ticket.RequesterName) + "</td>" +
                            "<td style='padding:8px 20px; margin-right:2px;' colspan='4'>" + Utility.UppercaseFirstEach(_ticket.Assignee) + "(" + _ticket.AssigneeDomainId + ")" + "</td>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='1'>" + _ticket.StatusName + "</td>" +
                            "</tr>");

            BodyHtml.Append(" <tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>Request Type</td>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='5'>New Priority</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5'>" + _ticket.RequestType + "</td>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='5;font-weight:bold;color:#d9534f;'>" + newPriority + "</td>" +
                            "</tr>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                            "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='10'>Description</td>" +
                            "</tr>");
            BodyHtml.Append("<tr>" +
                            "<td style='padding: 8px 20px; margin-right: 2px;' colspan='10'>" + _ticket.RequestDiscription + "</td>" +
                            "</tr>");

            BodyHtml.Append("<tr style='background:#b3dcf9;padding:10px;'>" +
                        "<td style='font-weight: 600; font-size: 16px; padding: 8px 20px; margin-right: 2px;' colspan='10'>Message</td>" +
                        "</tr>");
            BodyHtml.Append("<tr>" +
                             "<td style='padding: 8px 20px; margin-right: 2px;' colspan='10'>The priority of this ticket has been updated to <strong>" + newPriority + "</strong>.</td>" +
                             "</tr>");

            BodyHtml.Append("</tbody></table>");
            BodyHtml.Append("<p style='margin-top:15px;'>Link to the TSD Portal is : <a href='https://ses.suzlon.com/TSD' target='_blank'>https://ses.suzlon.com/TSD</a> </p>");
            BodyHtml.Append("<p style='margin-top:20px;font-style:italic'>This is an system generated E-mail, do not reply</p>");
            BodyHtml.Append("<p style='margin-top: 20px; color: #003b72; font-weight: 600; font-size: 16px;'>Thanks and Regard's</p>" +
                            "<p style='margin-top:-10px;color:#003b72;'>Technical Service Desk</p>");
            BodyHtml.Append("</div>");

            SendMail(sSubject, BodyHtml.ToString(), toMail, ccMail, _ticket.CallType);
        }

        public bool SendMail(string subject, string body, string mailTO, string mailCC,string CallType)
        {
            try
            {
                MailMessage msg = new MailMessage();
                msg.From = new MailAddress(Convert.ToString(ConfigurationManager.AppSettings["AppAlertMailID"]), Convert.ToString(ConfigurationManager.AppSettings["AppAlertName"]));
                bool isUAT = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUATActive"]);
                // TO
                if (isUAT)
                {
                    msg.To.Add(Convert.ToString(ConfigurationManager.AppSettings["ToMail"]));
                }
                else
                {
                    if (!String.IsNullOrEmpty(mailTO) && mailTO.Contains(","))
                    {
                        string[] mailTo = mailTO.Split(',');
                        for (int i = 0; i < mailTo.Length; i++)
                        {
                            if (!String.IsNullOrEmpty(mailTo[i]))
                                msg.To.Add(Convert.ToString(mailTo[i].Trim()));
                        }
                    }
                    else if (!String.IsNullOrEmpty(mailTO))
                    {
                        msg.To.Add(Convert.ToString(mailTO));
                    }
                }

                // CC
                if (isUAT)
                {
                    msg.CC.Add(Convert.ToString(ConfigurationManager.AppSettings["ToMail"]));
                }
                else
                {
                    if (!String.IsNullOrEmpty(mailCC) && mailCC.Contains(","))
                    {
                        string[] mailCc = mailCC.Split(',');
                        for (int i = 0; i < mailCc.Length; i++)
                        {
                            if (!String.IsNullOrEmpty(mailCc[i]))
                                msg.CC.Add(Convert.ToString(mailCc[i].Trim()));
                        }
                    }
                    else if (!String.IsNullOrEmpty(mailCC))
                    {
                        msg.CC.Add(Convert.ToString(mailCC));
                    }

                    if (CallType == "L5")
                    {
                        string externalCC = Convert.ToString(ConfigurationManager.AppSettings["ExternalCCMail"]);

                        if (!string.IsNullOrWhiteSpace(externalCC))
                        {
                            foreach (string cc in externalCC.Split(','))
                            {
                                if (!string.IsNullOrWhiteSpace(cc))
                                {
                                    msg.CC.Add(cc.Trim());
                                }
                            }
                        }
                    }

                }

                // BCC
                string mailBCC = "imran.mindnerves@suzlon.com";
                if (!String.IsNullOrEmpty(mailBCC) && mailBCC.Contains(","))
                {
                    string[] mailbcc = mailBCC.Split(',');
                    for (int i = 0; i < mailbcc.Length; i++)
                    {
                        if (!String.IsNullOrEmpty(mailbcc[i]))
                            msg.Bcc.Add(Convert.ToString(mailbcc[i].Trim()));
                    }
                }
                else if (!String.IsNullOrEmpty(mailBCC))
                {
                    msg.Bcc.Add(Convert.ToString(mailBCC));
                }


                msg.Subject = subject;
                msg.Body = body;
                msg.IsBodyHtml = true;

                SmtpClient client = new SmtpClient(Convert.ToString(ConfigurationManager.AppSettings["SMTPClient"]));
                client.Port = 25;
                ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
                client.Send(msg);
                client.Dispose();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

    }
}