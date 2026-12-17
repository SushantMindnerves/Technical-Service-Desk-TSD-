using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using TSD.Models;
using TSD.Util;

namespace TSD.DAL
{
    public class TransferDAL
    {
        DBConnection objDb = null;
        public TransferDAL()
        {
            objDb = new DBConnection();
        }

        public List<RequestTicketModel> GetTransfer(string DomainId)
        {
           List<SqlParameter> lstparam = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@DomainId", SqlDbType = SqlDbType.VarChar, Value= !IsNullOrEmpty(DomainId) ? DomainId : null},
                    };

            List<RequestTicketModel> lstTicketModels = new List<RequestTicketModel>();

            var dt = objDb.ExecuteReader("[USP_Get_Transfer_Requests]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    lstTicketModels.Add(getTicketModelFromDR(dr));
                }
            }
            return lstTicketModels;
        }

        public List<RequestTicketModel> GetTransferAdmin()
        {
           List<SqlParameter> lstparam = new List<SqlParameter>() {                   
                    };

            List<RequestTicketModel> lstTicketModels = new List<RequestTicketModel>();
            var dt = objDb.ExecuteReader("[USP_Get_Transfer_Requests_Admin]", lstparam);

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    lstTicketModels.Add(getTicketModelFromDR(dr));
                }
            }
            return lstTicketModels;
        }


        RequestTicketModel getTicketModelFromDR(DataRow dr)
        {
            RequestTicketModel requestTicketModel = new RequestTicketModel();
            requestTicketModel.TiketId = dr.Table.Columns.Contains("TicketId") ? Convert.ToUInt32(dr["TicketId"].ToString()) : 0;
            requestTicketModel.RequesterDomainId = dr.Table.Columns.Contains("RequesterDomainId") ? dr["RequesterDomainId"].ToString() : null;
            requestTicketModel.RequesterName = dr.Table.Columns.Contains("RequesterName") ? dr["RequesterName"].ToString() : null;
            requestTicketModel.RequesterContact = dr.Table.Columns.Contains("RequesterContact") ? dr["RequesterContact"].ToString() : null;
            requestTicketModel.RequesterEmail = dr.Table.Columns.Contains("RequesterEmail") ? dr["RequesterEmail"].ToString() : null;
            requestTicketModel.RequestType = dr.Table.Columns.Contains("RequestType") ? dr["RequestType"].ToString() : null;
            requestTicketModel.Category = dr.Table.Columns.Contains("Category") ? dr["Category"].ToString() : null;
            requestTicketModel.AssemblyMain = dr.Table.Columns.Contains("AssemblyMain") ? dr["AssemblyMain"].ToString() : null;
            requestTicketModel.SubAssembly = dr.Table.Columns.Contains("SubAssembly") ? dr["SubAssembly"].ToString() : null;
            requestTicketModel.SingleSubAssembly = dr.Table.Columns.Contains("SubAssembly") ? dr["SubAssembly"].ToString() : null;
            requestTicketModel.WTGModel = dr.Table.Columns.Contains("WTGModel") ? dr["WTGModel"].ToString() : null;
            requestTicketModel.SingleWTGModel = dr.Table.Columns.Contains("WTGModel") ? dr["WTGModel"].ToString() : null;
            requestTicketModel.CallType = dr.Table.Columns.Contains("CallType") ? dr["CallType"].ToString() : null;
            requestTicketModel.Assignee = dr.Table.Columns.Contains("Assignee") ? dr["Assignee"].ToString() : null;
            requestTicketModel.AssigneeId = dr.Table.Columns.Contains("AssigneeId") ? Convert.ToUInt32(dr["AssigneeId"].ToString()) : 0;
            requestTicketModel.ApproverLevel = dr.Table.Columns.Contains("ApproverLevel") ? Convert.ToInt16(dr["ApproverLevel"].ToString()) : 0;
            requestTicketModel.AssigneeDomainId = dr.Table.Columns.Contains("AssigneeDomainId") ? dr["AssigneeDomainId"].ToString() : null;
            requestTicketModel.HOD = dr.Table.Columns.Contains("HOD") ? dr["HOD"].ToString() : null;
            requestTicketModel.HOS = dr.Table.Columns.Contains("HOS") ? dr["HOS"].ToString() : null;
            requestTicketModel.AssigneeEmail = dr.Table.Columns.Contains("AssigneeEmail") ? dr["AssigneeEmail"].ToString() : null;
            requestTicketModel.Status = dr.Table.Columns.Contains("Status") ? Convert.ToUInt16(dr["Status"].ToString()) : 0;
            requestTicketModel.StatusName = dr.Table.Columns.Contains("StatusName") ? dr["StatusName"].ToString() : "Open";
            requestTicketModel.RequestDiscription = dr.Table.Columns.Contains("RequestDiscription") ? dr["RequestDiscription"].ToString() : null;
            requestTicketModel.ReasonForRequirement = dr.Table.Columns.Contains("ReasonForRequirement") ? dr["ReasonForRequirement"].ToString() : null;
            requestTicketModel.AssigneeRemark1 = dr.Table.Columns.Contains("AssigneeRemark1") ? dr["AssigneeRemark1"].ToString() : null;
            requestTicketModel.attachment = dr.Table.Columns.Contains("attachment") ? dr["attachment"].ToString() : null;
            requestTicketModel.CreatedDate = dr.Table.Columns.Contains("CreatedDate") ? dr["CreatedDate"].ToString() : null;
            requestTicketModel.ModifiedDate = dr.Table.Columns.Contains("ModifiedDate") ? dr["ModifiedDate"].ToString() : null;
            requestTicketModel.ModifiedBy = dr.Table.Columns.Contains("ModifiedBy") ? dr["ModifiedBy"].ToString() : null;
            requestTicketModel.ExpCloseDate = dr.Table.Columns.Contains("ExpCloseDate") ? dr["ExpCloseDate"].ToString() : null;
            requestTicketModel.Reminder1 = dr.Table.Columns.Contains("Reminder1") ? dr["Reminder1"].ToString() : null;
            requestTicketModel.Reminder2 = dr.Table.Columns.Contains("Reminder2") ? dr["Reminder2"].ToString() : null;
            requestTicketModel.Escalation1 = dr.Table.Columns.Contains("Escalation1") ? dr["Escalation1"].ToString() : null;
            requestTicketModel.Escalation2 = dr.Table.Columns.Contains("Escalation2") ? dr["Escalation2"].ToString() : null;
            requestTicketModel.AssigneeQueryDomainId = dr.Table.Columns.Contains("AssigneeQueryDomainId") ? dr["AssigneeQueryDomainId"].ToString() : null;
            requestTicketModel.AssigneeQuery = dr.Table.Columns.Contains("AssigneeQuery") ? dr["AssigneeQuery"].ToString() : null;
            requestTicketModel.AnswerQuery = dr.Table.Columns.Contains("AnswerQuery") ? dr["AnswerQuery"].ToString() : null;
            requestTicketModel.SMEDomainId = dr.Table.Columns.Contains("SMEDomainId") ? dr["SMEDomainId"].ToString() : null;
            requestTicketModel.SMEEmail = dr.Table.Columns.Contains("SMEEmail") ? dr["SMEEmail"].ToString() : null;
            requestTicketModel.SMEApproverLevel = dr.Table.Columns.Contains("SMEApproverLevel") ? Convert.ToUInt16(dr["SMEApproverLevel"].ToString()) : 0;
            requestTicketModel.CloseReopenRemark = dr.Table.Columns.Contains("CloseReopenRemark") ? dr["CloseReopenRemark"].ToString() : "";

            requestTicketModel.ChangesRequiredInDoc = dr.Table.Columns.Contains("ChangesRequiredInDoc") ? dr["ChangesRequiredInDoc"].ToString() : null;
            requestTicketModel.ClauseNo = dr.Table.Columns.Contains("ClauseNo") ? dr["ClauseNo"].ToString() : null;
            requestTicketModel.ToBeAmended = dr.Table.Columns.Contains("ToBeAmended") ? dr["ToBeAmended"].ToString() : null;
            requestTicketModel.Flex5Model = dr.Table.Columns.Contains("Flex5Model") ? dr["Flex5Model"].ToString() : null;
            requestTicketModel.WTGCertificate = dr.Table.Columns.Contains("WTGCertificate") ? dr["WTGCertificate"].ToString() : null;
            requestTicketModel.LoadCondition = dr.Table.Columns.Contains("LoadCondition") ? dr["LoadCondition"].ToString() : null;
            requestTicketModel.WTGLifetime = dr.Table.Columns.Contains("WTGLifetime") ? dr["WTGLifetime"].ToString() : null;
            requestTicketModel.CustomerName = dr.Table.Columns.Contains("CustomerName") ? dr["CustomerName"].ToString() : null;
            requestTicketModel.SiteName = dr.Table.Columns.Contains("SiteName") ? dr["SiteName"].ToString() : null;
            requestTicketModel.SiteNo = dr.Table.Columns.Contains("SiteNo") ? dr["SiteNo"].ToString() : null;
            requestTicketModel.SiteLocation = dr.Table.Columns.Contains("SiteLocation") ? dr["SiteLocation"].ToString() : null;
            requestTicketModel.WTGModelL5 = dr.Table.Columns.Contains("WTGModel") ? dr["WTGModel"].ToString() : null;


            return requestTicketModel;
        }


        public ClsResponse TranseferRequest(RequestTicketModel requestTicketModel)
        {
            ClsResponse clsResponse = new ClsResponse();
                try
                {
                    List<SqlParameter> lstparam = new List<SqlParameter>() {
                    new SqlParameter { ParameterName="@TicketId", SqlDbType=SqlDbType.NVarChar, Value=requestTicketModel.TiketId},
                    new SqlParameter { ParameterName="@AssigneeId", SqlDbType=SqlDbType.NVarChar, Value=requestTicketModel.AssigneeId },
                    new SqlParameter { ParameterName="@Assignee", SqlDbType=SqlDbType.NVarChar, Value= requestTicketModel.Assignee },
                    new SqlParameter { ParameterName="@AssigneeDomainId", SqlDbType=SqlDbType.NVarChar, Value= requestTicketModel.AssigneeDomainId },
                    new SqlParameter { ParameterName="@AssigneeEmail", SqlDbType=SqlDbType.NVarChar, Value= requestTicketModel.AssigneeEmail },
                };

                if (requestTicketModel.CallType == EnumCls.CallType.L1)
                {
                    clsResponse.Id = objDb.ExecuteScalar("[USP_Transfer_Request]", lstparam);
                }
                else
                {
                    clsResponse.Id = objDb.ExecuteScalar("[USP_Transfer_Request_L2_L3]", lstparam);
                }

                if (clsResponse.Id > 0)
                {
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "Transferred Successfully!";
                }
                else
                {
                    clsResponse.IsSuccess = false;
                    clsResponse.Msg = "Something went wrong!";
                }

            }
            catch (Exception e)
            {
                clsResponse.IsSuccess = false;
                clsResponse.Msg = "Something went wrong!" + e.Message;
            }

            return clsResponse;
        }


        private bool IsNullOrEmpty(string keyWord)
        {
            if (keyWord == null || keyWord == "")
            {
                return true;
            }
            return false;
        }
    }
}