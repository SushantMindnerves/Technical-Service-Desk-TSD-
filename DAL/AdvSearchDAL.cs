using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using TSD.Models;
using TSD.Util;

namespace TSD.DAL
{
    public class AdvSearchDAL
    {
        DBConnection objDb = null;
        public AdvSearchDAL()
        {
            objDb = new DBConnection();
        }

        //close of GetStatus()
        public List<string> GetRequestType()
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() { };
            List<string> lstRequestType = new List<string>();
            lstRequestType.Add("Select");
            var dt = objDb.ExecuteReader("[USP_Get_REQUEST_TYPE]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    lstRequestType.Add(dr.Table.Columns.Contains("RequestType") ? dr["RequestType"].ToString() : null);
                }
            }
            return lstRequestType;
        }
        public List<string> GetCategory()
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() { };
            List<string> lstRequestType = new List<string>();
            lstRequestType.Add("Select");
            var dt = objDb.ExecuteReader("[USP_Get_Catergory_For_AdvSearch]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    lstRequestType.Add(dr.Table.Columns.Contains("Category") ? dr["Category"].ToString() : null);
                }
            }
            return lstRequestType;
        }

        public List<string> GetAssemblyMain()
        {

            List<SqlParameter> lstparam = new List<SqlParameter>() { };
            List<string> lstRequestType = new List<string>();
            lstRequestType.Add("Select");
            var dt = objDb.ExecuteReader("[USP_Get_Assembly_For_AdvSearch]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    lstRequestType.Add(dr.Table.Columns.Contains("AssemblyMain") ? dr["AssemblyMain"].ToString() : null);
                }
            }
            return lstRequestType;
        }

        public List<string> GetSubAssembly()
        {

            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
            };
            List<string> lstRequestType = new List<string>();
            lstRequestType.Add("Select Sub Assembly");
            var dt = objDb.ExecuteReader("[USP_Get_SubAssembly_For_AdvSearch]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    lstRequestType.Add(dr.Table.Columns.Contains("SubAssembly") ? dr["SubAssembly"].ToString() : null);
                }
            }

            List<string> ModiefiedList = new List<string>();
            foreach (string sub in lstRequestType)
            {
                if (sub.Contains("/"))
                {
                    string[] singelData = sub.Split('/');
                    ModiefiedList.AddRange(new List<string>(singelData));
                }
                else
                {
                    ModiefiedList.Add(sub);
                }
            }


            return ModiefiedList.Distinct().ToList();
        }

        public List<string> GetWTGModel()
        {

            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
            };
            List<string> lstRequestType = new List<string>();
            lstRequestType.Add("Select WTG Model");

            var dt = objDb.ExecuteReader("[USP_Get_WTGModel_For_AdvSearch]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    lstRequestType.Add(dr.Table.Columns.Contains("WTGModel") ? dr["WTGModel"].ToString() : null);
                }
            }
            List<string> ModiefiedList = new List<string>();
            foreach (string sub in lstRequestType)
            {
                if (sub.Contains("/"))
                {
                    string[] singelData = sub.Split('/');
                    ModiefiedList.AddRange(new List<string>(singelData));
                }
                else
                {
                    ModiefiedList.Add(sub);
                }
            }


            return ModiefiedList.Distinct().ToList();
        }

        public List<RequestTicketModel> GetSearchResult(AdvSearchModel advSearchModel)
        {
            long ticketID = 0;
            if (advSearchModel != null)
            {
                try
                {
                    ticketID = Convert.ToInt32(advSearchModel.TicketId);
                }
                catch (Exception)
                {
                    ticketID = 0;
                }
            }



            List<SqlParameter> lstparam = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@TicketId", SqlDbType = SqlDbType.BigInt, Value= ticketID},
                    new SqlParameter() {ParameterName = "@Requestor", SqlDbType = SqlDbType.VarChar, Value= !IsNullOrEmpty(advSearchModel.Requestor) ? advSearchModel.Requestor : null},
                    new SqlParameter() {ParameterName = "@Assignee", SqlDbType = SqlDbType.VarChar, Value= !IsNullOrEmpty(advSearchModel.Assignee) ? advSearchModel.Assignee : null},
                    new SqlParameter() {ParameterName = "@RequestType", SqlDbType =SqlDbType.VarChar, Value= !IsNullOrEmpty(advSearchModel.RequestType) ? advSearchModel.RequestType : null},
                    new SqlParameter() {ParameterName = "@Category", SqlDbType =SqlDbType.VarChar, Value= !IsNullOrEmpty(advSearchModel.Category) ? advSearchModel.Category : null },
                    new SqlParameter() {ParameterName = "@AssemblyMain", SqlDbType = SqlDbType.VarChar, Value= !IsNullOrEmpty(advSearchModel.AssemblyMain)? advSearchModel.AssemblyMain : null},
                    new SqlParameter() {ParameterName = "@SubAssembly", SqlDbType = SqlDbType.VarChar, Value= !IsNullOrEmpty(advSearchModel.SubAssembly) ? advSearchModel.SubAssembly : null},
                    new SqlParameter() {ParameterName = "@WTGModel", SqlDbType = SqlDbType.VarChar, Value= !IsNullOrEmpty(advSearchModel.WTGModel) ? advSearchModel.WTGModel : null},
                    new SqlParameter() {ParameterName = "@KeyWord", SqlDbType = SqlDbType.VarChar, Value=IsNullOrEmpty(advSearchModel.KeyWord) ? null : advSearchModel.KeyWord},
                    new SqlParameter() {ParameterName = "@FromDate", SqlDbType = SqlDbType.VarChar, Value= IsNullOrEmpty(advSearchModel.FromDate) ? null : advSearchModel.FromDate},
                    new SqlParameter() {ParameterName = "@ToDate", SqlDbType = SqlDbType.VarChar, Value= IsNullOrEmpty(advSearchModel.ToDate) ? null : advSearchModel.ToDate }
            };

            List<RequestTicketModel> lstTicketModels = new List<RequestTicketModel>();

            var dt = objDb.ExecuteReader("[USP_Get_SearchResult_AdvSearch]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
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
                    requestTicketModel.WTGModel = dr.Table.Columns.Contains("WTGModel") ? dr["WTGModel"].ToString() : null;
                    requestTicketModel.CallType = dr.Table.Columns.Contains("CallType") ? dr["CallType"].ToString() : null;
                    requestTicketModel.Assignee = dr.Table.Columns.Contains("Assignee") ? dr["Assignee"].ToString() : null;
                    requestTicketModel.AssigneeId = dr.Table.Columns.Contains("AssigneeId") ? Convert.ToUInt32(dr["AssigneeId"].ToString()) : 0;
                    requestTicketModel.ApproverLevel = dr.Table.Columns.Contains("ApproverLevel") ? Convert.ToInt16(dr["ApproverLevel"].ToString()) : 0;
                    requestTicketModel.AssigneeDomainId = dr.Table.Columns.Contains("AssigneeDomainId") ? dr["AssigneeDomainId"].ToString() : null;
                    requestTicketModel.AssigneeEmail = dr.Table.Columns.Contains("AssigneeEmail") ? dr["AssigneeEmail"].ToString() : null;
                    requestTicketModel.AssigneeDepartment = dr.Table.Columns.Contains("Department") ? dr["Department"].ToString() : null;
                    requestTicketModel.Status = dr.Table.Columns.Contains("Status") ? Convert.ToUInt16(dr["Status"].ToString()) : 0;
                    requestTicketModel.ProposedSLA = dr.Table.Columns.Contains("ProposedSLA") ? Convert.ToUInt16(dr["ProposedSLA"].ToString()) : 0;
                    requestTicketModel.StatusName = dr.Table.Columns.Contains("StatusName") ? dr["StatusName"].ToString() : "Open";
                    requestTicketModel.RequestDiscription = dr.Table.Columns.Contains("RequestDiscription") ? dr["RequestDiscription"].ToString() : null;
                    requestTicketModel.ReasonForRequirement = dr.Table.Columns.Contains("ReasonForRequirement") ? dr["ReasonForRequirement"].ToString() : null;
                    requestTicketModel.AssigneeRemark1 = dr.Table.Columns.Contains("AssigneeRemark1") ? dr["AssigneeRemark1"].ToString() : null;
                    requestTicketModel.attachment = dr.Table.Columns.Contains("attachment") ? dr["attachment"].ToString() : null;
                    requestTicketModel.CreatedDate = dr.Table.Columns.Contains("CreatedDate") ? dr["CreatedDate"].ToString() : null;
                    requestTicketModel.ModifiedDate = dr.Table.Columns.Contains("ModifiedDate") ? dr["ModifiedDate"].ToString() : null;
                    requestTicketModel.ModifiedBy = dr.Table.Columns.Contains("ModifiedBy") ? dr["ModifiedBy"].ToString() : null;
                    requestTicketModel.ExpCloseDate = dr.Table.Columns.Contains("ExpCloseDate") ? dr["ExpCloseDate"].ToString() : null;
                    requestTicketModel.ResolvedDate = dr.Table.Columns.Contains("ResolvedDate") ? dr["ResolvedDate"].ToString() : null;
                    requestTicketModel.ClosedDate = dr.Table.Columns.Contains("ClosedDate") ? dr["ClosedDate"].ToString() : null;
                    requestTicketModel.IsVoileted = dr.Table.Columns.Contains("IsVoileted") ? Convert.ToBoolean(dr["IsVoileted"]) : false;
                    requestTicketModel.Flex5Model= dr.Table.Columns.Contains("Flex5Model") ? dr["Flex5Model"].ToString() : null;
                    requestTicketModel.WTGCertificate= dr.Table.Columns.Contains("WTGCertificate") ? dr["WTGCertificate"].ToString() : null;
                    requestTicketModel.LoadCondition= dr.Table.Columns.Contains("LoadCondition") ? dr["LoadCondition"].ToString() : null;
                    requestTicketModel.WTGCertificate= dr.Table.Columns.Contains("WTGCertificate") ? dr["WTGCertificate"].ToString() : null;
                    requestTicketModel.CustomerName= dr.Table.Columns.Contains("CustomerName") ? dr["CustomerName"].ToString() : null;
                    requestTicketModel.SiteNo= dr.Table.Columns.Contains("SiteNo") ? dr["SiteNo"].ToString() : null;
                    requestTicketModel.SiteName= dr.Table.Columns.Contains("SiteName") ? dr["SiteName"].ToString() : null;
                    requestTicketModel.SiteLocation= dr.Table.Columns.Contains("SiteLocation") ? dr["SiteLocation"].ToString() : null;
                    lstTicketModels.Add(requestTicketModel);
                }
            }
            return lstTicketModels;
        }

        public List<RequestTicketModelForExport> GetExportResult(AdvSearchModel advSearchModel)
        {
            long ticketID = 0;
            if (advSearchModel != null)
            {
                try
                {
                    ticketID = Convert.ToInt32(advSearchModel.TicketId);
                }
                catch (Exception)
                {
                    ticketID = 0;
                }
            }

            List<SqlParameter> lstparam = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@TicketId", SqlDbType = SqlDbType.BigInt, Value= ticketID},
                    new SqlParameter() {ParameterName = "@Requestor", SqlDbType = SqlDbType.VarChar, Value= !IsNullOrEmpty(advSearchModel.Requestor) ? advSearchModel.Requestor : null},
                    new SqlParameter() {ParameterName = "@Assignee", SqlDbType = SqlDbType.VarChar, Value= !IsNullOrEmpty(advSearchModel.Assignee) ? advSearchModel.Assignee : null},
                    new SqlParameter() {ParameterName = "@RequestType", SqlDbType =SqlDbType.VarChar, Value= !IsNullOrEmpty(advSearchModel.RequestType) ? advSearchModel.RequestType : null},
                    new SqlParameter() {ParameterName = "@Category", SqlDbType =SqlDbType.VarChar, Value= !IsNullOrEmpty(advSearchModel.Category) ? advSearchModel.Category : null },
                    new SqlParameter() {ParameterName = "@AssemblyMain", SqlDbType = SqlDbType.VarChar, Value= !IsNullOrEmpty(advSearchModel.AssemblyMain)? advSearchModel.AssemblyMain : null},
                    new SqlParameter() {ParameterName = "@SubAssembly", SqlDbType = SqlDbType.VarChar, Value= !IsNullOrEmpty(advSearchModel.SubAssembly) ? advSearchModel.SubAssembly : null},
                    new SqlParameter() {ParameterName = "@WTGModel", SqlDbType = SqlDbType.VarChar, Value= !IsNullOrEmpty(advSearchModel.WTGModel) ? advSearchModel.WTGModel : null},
                    new SqlParameter() {ParameterName = "@KeyWord", SqlDbType = SqlDbType.VarChar, Value=IsNullOrEmpty(advSearchModel.KeyWord) ? null : advSearchModel.KeyWord},
                    new SqlParameter() {ParameterName = "@FromDate", SqlDbType = SqlDbType.VarChar, Value= IsNullOrEmpty(advSearchModel.FromDate) ? null : advSearchModel.FromDate},
                    new SqlParameter() {ParameterName = "@ToDate", SqlDbType = SqlDbType.VarChar, Value= IsNullOrEmpty(advSearchModel.ToDate) ? null : advSearchModel.ToDate }
            };

            List<RequestTicketModelForExport> lstTicketModels = new List<RequestTicketModelForExport>();

            try
            {

                var dt = objDb.ExecuteReader("[USP_Get_SearchResult_For_Export]", lstparam);
                // var dt = objDb.ExecuteReader("[SP_TEST1]", lstparam);
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        RequestTicketModelForExport requestTicketModel = new RequestTicketModelForExport();

                        requestTicketModel.TiketId = dr.Table.Columns.Contains("TicketId") ? Convert.ToUInt32(dr["TicketId"].ToString()) : 0;

                        requestTicketModel.RequesterName = dr.Table.Columns.Contains("Requester Name") ? dr["Requester Name"].ToString() : null;
                        requestTicketModel.RequesterDomainId = dr.Table.Columns.Contains("Requester DomainId") ? dr["Requester DomainId"].ToString() : null;
                        requestTicketModel.RequesterContact = dr.Table.Columns.Contains("Requester Contact") ? dr["Requester Contact"].ToString() : null;
                        requestTicketModel.RequesterEmail = dr.Table.Columns.Contains("Requester Email") ? dr["Requester Email"].ToString() : null;

                        requestTicketModel.Assignee = dr.Table.Columns.Contains("Assignee Name") ? dr["Assignee Name"].ToString() : null;
                        requestTicketModel.AssigneeDomainId = dr.Table.Columns.Contains("Assignee DomainId") ? dr["Assignee DomainId"].ToString() : null;
                        requestTicketModel.AssigneeEmail = dr.Table.Columns.Contains("Assignee Email") ? dr["Assignee Email"].ToString() : null;
                        requestTicketModel.AssigneeDepartment = dr.Table.Columns.Contains("Department") ? dr["Department"].ToString() : null;

                        requestTicketModel.RequestType = dr.Table.Columns.Contains("RequestType") ? dr["RequestType"].ToString() : null;
                        requestTicketModel.Category = dr.Table.Columns.Contains("Category") ? dr["Category"].ToString() : null;
                        requestTicketModel.AssemblyMain = dr.Table.Columns.Contains("Assembly") ? dr["Assembly"].ToString() : null;
                        requestTicketModel.SubAssembly = dr.Table.Columns.Contains("Sub Assembly") ? dr["Sub Assembly"].ToString() : null;

                        //for L5 workflow
                        requestTicketModel.Flex5Model = dr.Table.Columns.Contains("Flex 5 W & S Model") ? dr["Flex 5 W & S Model"].ToString() : null;
                        requestTicketModel.WTGCertificate = dr.Table.Columns.Contains("WTG Certificate") ? dr["WTG Certificate"].ToString() : null;
                        requestTicketModel.LoadCondition = dr.Table.Columns.Contains("Load Condition") ? dr["Load Condition"].ToString() : null;
                        requestTicketModel.WTGLifetime = dr.Table.Columns.Contains("WTG LifeTime") ? dr["WTG LifeTime"].ToString() : null;
                        
                        requestTicketModel.WTGModel = dr.Table.Columns.Contains("WTG Model") ? dr["WTG Model"].ToString() : null;
                        requestTicketModel.RequestDiscription = dr.Table.Columns.Contains("Request Discription") ? dr["Request Discription"].ToString() : null;
                        requestTicketModel.ReasonForRequirement = dr.Table.Columns.Contains("Reason For Requirement") ? dr["Reason For Requirement"].ToString() : null;

                        requestTicketModel.ChangesRequiredInDoc = dr.Table.Columns.Contains("ChangesRequiredInDoc") ? dr["ChangesRequiredInDoc"].ToString() : null;
                        requestTicketModel.ClauseNo = dr.Table.Columns.Contains("ClauseNo") ? dr["ClauseNo"].ToString() : null;
                        requestTicketModel.ToBeAmended = dr.Table.Columns.Contains("ToBeAmended") ? dr["ToBeAmended"].ToString() : null;
                        requestTicketModel.IsErrorCorrection = dr.Table.Columns.Contains("IsErrorCorrection") ? (!string.IsNullOrEmpty(dr["IsErrorCorrection"].ToString()) ? Convert.ToUInt16(dr["IsErrorCorrection"].ToString()): 1): 1;
                        requestTicketModel.DocumentChange = dr.Table.Columns.Contains("DocumentChange") ? (!string.IsNullOrEmpty(dr["DocumentChange"].ToString()) ? Convert.ToUInt16(dr["DocumentChange"].ToString()): 1): 1;
                        requestTicketModel.CustomerName = dr.Table.Columns.Contains("Customer Name") ? dr["Customer Name"].ToString() : null;
                        requestTicketModel.SiteName = dr.Table.Columns.Contains("Site Name") ? dr["Site Name"].ToString() : null;
                        requestTicketModel.SiteNo = dr.Table.Columns.Contains("Site No") ? dr["Site No"].ToString() : null;
                        requestTicketModel.SiteLocation = dr.Table.Columns.Contains("Site Location") ? dr["Site Location"].ToString() : null;

                        requestTicketModel.CallType = dr.Table.Columns.Contains("Call Type") ? dr["Call Type"].ToString() : null;

                        requestTicketModel.StatusName = dr.Table.Columns.Contains("Status") ? dr["Status"].ToString() : "Open";
                        requestTicketModel.CloseReopenRemark = dr.Table.Columns.Contains("CloseReopenRemark") ? dr["CloseReopenRemark"].ToString() : null;
                        requestTicketModel.SLA_Timeline = dr.Table.Columns.Contains("SLA Timeline(Days)") ? Convert.ToUInt16(dr["SLA Timeline(Days)"].ToString()) : 0;
                        requestTicketModel.SLA_Violation_Status = dr.Table.Columns.Contains("SLA Violation Status") ? dr["SLA Violation Status"].ToString() : "No";
                        requestTicketModel.IsReopened = dr.Table.Columns.Contains("IsReopened") ? dr["IsReopened"].ToString() : "No";
                      
                        requestTicketModel.AssigneeRemark1 = dr.Table.Columns.Contains("AssigneeRemark1") ? dr["AssigneeRemark1"].ToString() : "";
                        requestTicketModel.CloseRemark = dr.Table.Columns.Contains("ClosedRemark") ? dr["ClosedRemark"].ToString() : "";
                        requestTicketModel.ReOpenRemark = dr.Table.Columns.Contains("ReopenRemark") ? dr["ReopenRemark"].ToString() : "";

                        requestTicketModel.StartDate = dr.Table.Columns.Contains("RestartDate") ? dr["RestartDate"].ToString() : null;
                        requestTicketModel.CreatedDate = dr.Table.Columns.Contains("Created Date") ? dr["Created Date"].ToString() : null;
                        requestTicketModel.ModifiedDate = dr.Table.Columns.Contains("Modified Date") ? dr["Modified Date"].ToString() : null;
                        requestTicketModel.ExpCloseDate = dr.Table.Columns.Contains("ExpClose Date") ? dr["ExpClose Date"].ToString() : null;
                        requestTicketModel.ResolvedDate = dr.Table.Columns.Contains("Resolved Date") ? dr["Resolved Date"].ToString() : null;
                        requestTicketModel.ClosedDate = dr.Table.Columns.Contains("Closed Date") ? dr["Closed Date"].ToString() : null;
                        requestTicketModel.Action_Time = dr.Table.Columns.Contains("Action Time") ? dr["Action Time"].ToString() : null;

                        requestTicketModel.SCMData = dr.Table.Columns.Contains("SCMData") ? dr["SCMData"].ToString() : null;
                        requestTicketModel.Approver1Data = dr.Table.Columns.Contains("Approver1Data") ? dr["Approver1Data"].ToString() : null;
                        requestTicketModel.Approver2Data = dr.Table.Columns.Contains("Approver2Data") ? dr["Approver2Data"].ToString() : null;
                        requestTicketModel.Approver3Data = dr.Table.Columns.Contains("Approver3Data") ? dr["Approver3Data"].ToString() : null;
                        requestTicketModel.Approver4Data = dr.Table.Columns.Contains("Approver4Data") ? dr["Approver4Data"].ToString() : null;
                        requestTicketModel.Approver5Data = dr.Table.Columns.Contains("Approver5Data") ? dr["Approver5Data"].ToString() : null;
                        requestTicketModel.Approver6Data = dr.Table.Columns.Contains("Approver6Data") ? dr["Approver6Data"].ToString() : null;


                        if (!string.IsNullOrEmpty(requestTicketModel.CallType) && requestTicketModel.CallType == EnumCls.CallType.L1)
                        {
                            if (!string.IsNullOrEmpty(requestTicketModel.Approver1Data))
                            {
                                requestTicketModel.SMEDataobj = splitApproverData(requestTicketModel.Approver1Data);
                            }
                            else
                            {
                                requestTicketModel.SMEDataobj = splitApproverData(requestTicketModel.SCMData);
                            }

                            requestTicketModel.SCMDataobj = splitApproverData(null);
                            requestTicketModel.Approver1Obj = splitApproverData(null);
                            requestTicketModel.Approver2Obj = splitApproverData(null);
                            requestTicketModel.Approver3Obj = splitApproverData(null);
                            requestTicketModel.Approver4Obj = splitApproverData(null);
                            requestTicketModel.Approver5Obj = splitApproverData(null);

                        }
                        else if (!string.IsNullOrEmpty(requestTicketModel.CallType) && requestTicketModel.CallType == EnumCls.CallType.L2)
                        {
                            requestTicketModel.SMEDataobj = splitApproverData(requestTicketModel.Approver5Data);
                            requestTicketModel.SCMDataobj = splitApproverData(requestTicketModel.SCMData);
                            requestTicketModel.Approver1Obj = splitApproverData(requestTicketModel.Approver1Data);
                            requestTicketModel.Approver2Obj = splitApproverData(requestTicketModel.Approver2Data);
                            requestTicketModel.Approver3Obj = splitApproverData(requestTicketModel.Approver3Data);
                            requestTicketModel.Approver4Obj = splitApproverData(requestTicketModel.Approver4Data);
                            requestTicketModel.Approver5Obj = splitApproverData(null);
                        }
                        else if (!string.IsNullOrEmpty(requestTicketModel.CallType) && requestTicketModel.CallType == EnumCls.CallType.L3)
                        {
                            requestTicketModel.SMEDataobj = splitApproverData(requestTicketModel.Approver6Data);
                            requestTicketModel.SCMDataobj = splitApproverData(requestTicketModel.SCMData);
                            requestTicketModel.Approver1Obj = splitApproverData(requestTicketModel.Approver1Data);
                            requestTicketModel.Approver2Obj = splitApproverData(requestTicketModel.Approver2Data);
                            requestTicketModel.Approver3Obj = splitApproverData(requestTicketModel.Approver3Data);
                            requestTicketModel.Approver4Obj = splitApproverData(requestTicketModel.Approver4Data);
                            requestTicketModel.Approver5Obj = splitApproverData(requestTicketModel.Approver5Data);
                        }
                        else if (!string.IsNullOrEmpty(requestTicketModel.CallType) && requestTicketModel.CallType == EnumCls.CallType.L4)
                        {
                            requestTicketModel.SMEDataobj = splitApproverData(requestTicketModel.Approver4Data);
                            requestTicketModel.SCMDataobj = splitApproverData(requestTicketModel.SCMData);
                            requestTicketModel.Approver1Obj = splitApproverData(requestTicketModel.Approver1Data);
                            requestTicketModel.Approver2Obj = splitApproverData(requestTicketModel.Approver2Data);
                            requestTicketModel.Approver3Obj = splitApproverData(requestTicketModel.Approver3Data);
                            requestTicketModel.Approver4Obj = splitApproverData(null);
                            requestTicketModel.Approver5Obj = splitApproverData(null);
                        }
                        else if (!string.IsNullOrEmpty(requestTicketModel.CallType) && requestTicketModel.CallType == EnumCls.CallType.L5)
                        {
                            requestTicketModel.SMEDataobj = splitApproverData(requestTicketModel.Approver3Data);
                            requestTicketModel.SCMDataobj = splitApproverData(requestTicketModel.SCMData);
                            requestTicketModel.Approver1Obj = splitApproverData(requestTicketModel.Approver2Data);
                            requestTicketModel.Approver2Obj = splitApproverData(requestTicketModel.Approver3Data);
                            requestTicketModel.Approver3Obj = splitApproverData(requestTicketModel.Approver4Data);
                            requestTicketModel.Approver4Obj = splitApproverData(null);
                            requestTicketModel.Approver5Obj = splitApproverData(null);
                        }


                        lstTicketModels.Add(requestTicketModel);
                    }
                }

            }catch(Exception e)
            {
                Console.WriteLine(e.Message);
            }
                return lstTicketModels;
        }


        public DataTable GetReport(AdvSearchModel advSearchModel)
        {
            long ticketID = 0;
            if (advSearchModel != null)
            {
                try
                {
                    ticketID = Convert.ToInt32(advSearchModel.TicketId);
                }
                catch (Exception)
                {
                    ticketID = 0;
                }
            }

            List<SqlParameter> lstparam = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@TicketId", SqlDbType = SqlDbType.BigInt, Value= ticketID},
                    new SqlParameter() {ParameterName = "@DomainId", SqlDbType = SqlDbType.VarChar, Value= !IsNullOrEmpty(advSearchModel.Requestor) ? advSearchModel.Requestor : null},
                    new SqlParameter() {ParameterName = "@RequestType", SqlDbType =SqlDbType.VarChar, Value= !IsNullOrEmpty(advSearchModel.RequestType) ? advSearchModel.RequestType : null},
                    new SqlParameter() {ParameterName = "@Category", SqlDbType =SqlDbType.VarChar, Value= !IsNullOrEmpty(advSearchModel.Category) ? advSearchModel.Category : null },
                    new SqlParameter() {ParameterName = "@AssemblyMain", SqlDbType = SqlDbType.VarChar, Value= !IsNullOrEmpty(advSearchModel.AssemblyMain)? advSearchModel.AssemblyMain : null},
                    new SqlParameter() {ParameterName = "@SubAssembly", SqlDbType = SqlDbType.VarChar, Value= !IsNullOrEmpty(advSearchModel.SubAssembly) ? advSearchModel.SubAssembly : null},
                    new SqlParameter() {ParameterName = "@WTGModel", SqlDbType = SqlDbType.VarChar, Value= !IsNullOrEmpty(advSearchModel.WTGModel) ? advSearchModel.WTGModel : null},
                    new SqlParameter() {ParameterName = "@KeyWord", SqlDbType = SqlDbType.VarChar, Value=IsNullOrEmpty(advSearchModel.KeyWord) ? null : advSearchModel.KeyWord},
                    new SqlParameter() {ParameterName = "@FromDate", SqlDbType = SqlDbType.VarChar, Value= IsNullOrEmpty(advSearchModel.FromDate) ? null : advSearchModel.FromDate},
                    new SqlParameter() {ParameterName = "@ToDate", SqlDbType = SqlDbType.VarChar, Value= IsNullOrEmpty(advSearchModel.ToDate) ? null : advSearchModel.ToDate }
            };

            DataTable dt = objDb.ExecuteReader("[USP_Get_SearchResult_For_Export]", lstparam);
            return dt;
        }

        ManageRequest splitApproverData(string approverDataStr)
        {
            ManageRequest splitApproverData = new ManageRequest();
            try
            {
                if (!string.IsNullOrEmpty(approverDataStr))
                {
                    string[] splitData = approverDataStr.Split(new string[] { "&&&" }, StringSplitOptions.None);
                    splitApproverData.ApproverName = splitData[0];
                    splitApproverData.DomainId = splitData[1];
                    splitApproverData.Email = splitData[2];
                    splitApproverData.Status = splitData[3];
                    splitApproverData.LogDescription = splitData[4];
                    splitApproverData.Remarks = splitData[5];
                    splitApproverData.CreatedOn = splitData[6];
                    splitApproverData.ApproverLevel = Convert.ToInt16(splitData[7]);
                }
            }catch(Exception e)
            {
                
            }
                return splitApproverData;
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