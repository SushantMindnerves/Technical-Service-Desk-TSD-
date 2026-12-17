using TSD.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using TSD.Util;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using Newtonsoft.Json;
using System.DirectoryServices.ActiveDirectory;
using static TSD.Util.EnumCls;
using System.Linq;

namespace TSD.DAL
{
    public class TSDDAL
    {
        DBConnection objDb = null;
        public TSDDAL()
        {
            objDb = new DBConnection();
        }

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


        public List<GroupMasterModel> GetVersionList(long RequestId)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
              new SqlParameter { ParameterName="@RequestId", SqlDbType=SqlDbType.NVarChar, Value=RequestId },
             // new SqlParameter { ParameterName="@Version", SqlDbType=SqlDbType.NVarChar, Value =version },
            };
            List<GroupMasterModel> lstGroupType = new List<GroupMasterModel>();
            var dt = objDb.ExecuteReader("[sp_GetGroupMasterById]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    GroupMasterModel GroupModel = new GroupMasterModel();
                    GroupModel.Version = dr.Table.Columns.Contains("Version") && dr["Version"] != DBNull.Value ? Convert.ToInt32(dr["Version"].ToString()) : 0;
                    GroupModel.NoOfGroup = dr.Table.Columns.Contains("NoOfGroup") && dr["NoOfGroup"] != DBNull.Value ? Convert.ToInt32(dr["NoOfGroup"].ToString()) : 0;
                    GroupModel.SumOFWTGNo = dr.Table.Columns.Contains("SumOFWTG") && dr["SumOFWTG"] != DBNull.Value ? Convert.ToInt32(dr["SumOFWTG"].ToString()) : 0;
                    GroupModel.YearData = dr.Table.Columns.Contains("YearData") && dr["YearData"] != DBNull.Value ? Convert.ToInt32(dr["YearData"].ToString()) : 0;
                    lstGroupType.Add(GroupModel);
                }
            }
            return lstGroupType;
        }


        public List<Deputy> GetDeputy(string DomainId, string Department)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
              new SqlParameter { ParameterName="@DomainId", SqlDbType=SqlDbType.NVarChar, Value=DomainId },
              new SqlParameter { ParameterName="@Department", SqlDbType=SqlDbType.NVarChar, Value=Department }
            };
            List<Deputy> lstDeputy = new List<Deputy>();
            var dt = objDb.ExecuteReader("[USP_Get_Deputy]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    Deputy deputy = new Deputy();
                    deputy.DeputyName = dr.Table.Columns.Contains("SMEName") ? dr["SMEName"].ToString() : null;
                    deputy.DeputyDomainId = dr.Table.Columns.Contains("SMEDomainId") ? dr["SMEDomainId"].ToString() : null;
                    deputy.Department = dr.Table.Columns.Contains("Department") ? dr["Department"].ToString() : null;
                    lstDeputy.Add(deputy);
                }
            }
            return lstDeputy;
        }

        public CountModel GetMyInstanceCount(string DomainId)
        {
            return GetCount(DomainId, "USP_Get_MyInstanceCount");
        }

        public CountModel GetMyTaskCount(string DomainId)
        {
            return GetCount(DomainId, "USP_Get_MyTaskCount");
        }

        public CountModel GetCount(string DomainId, string SPName)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
              new SqlParameter { ParameterName="@DomainId", SqlDbType=SqlDbType.NVarChar, Value=DomainId },
            };

            CountModel countModel = new CountModel();
            var dt = objDb.ExecuteReader(SPName, lstparam);

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];

                    countModel.AllCount = Convert.ToInt32(dr["AllCount"].ToString());
                    countModel.OpenCount = Convert.ToInt32(dr["OpenCount"].ToString());
                    countModel.ResolvedCount = Convert.ToInt32(dr["ResolvedCount"].ToString());
                    countModel.ClosedCount = Convert.ToInt32(dr["ClosedCount"].ToString());
                    countModel.InProgressCount = Convert.ToInt32(dr["InProgressCount"].ToString());
                    countModel.QueryToUserCount = Convert.ToInt32(dr["QueryToUserCount"].ToString());
                    countModel.RejectCount = Convert.ToInt32(dr["RejectCount"].ToString());
                    countModel.Re_categorize_Request = Convert.ToInt32(dr["TransferCallCount"].ToString());
                    countModel.ReopenCount = Convert.ToInt32(dr["ReopenCount"].ToString());
                    countModel.ApprovedCount = Convert.ToInt32(dr["ApprovedCount"].ToString());

                    if (SPName == "USP_Get_MyTaskCount")
                    {
                        countModel.AllCount = countModel.AllCount + countModel.ApprovedCount;
                    }
                }
            }
            return countModel;
        }


        public List<RequestDeputy> GetDeputyHistory(string DomainId)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
              new SqlParameter { ParameterName="@DomainId", SqlDbType=SqlDbType.NVarChar, Value=DomainId },
            };
            List<RequestDeputy> lstDeputy = new List<RequestDeputy>();
            var dt = objDb.ExecuteReader("[USP_Get_Deputy_History]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    RequestDeputy deputy = new RequestDeputy();
                    deputy.Id = dr.Table.Columns.Contains("Id") ? Convert.ToInt32(dr["Id"]) : 0;
                    deputy.DomainId = dr.Table.Columns.Contains("DomainId") ? dr["DomainId"].ToString() : null;
                    deputy.DeputyName = dr.Table.Columns.Contains("DeputyName") ? dr["DeputyName"].ToString() : null;
                    deputy.DeputyDomainId = dr.Table.Columns.Contains("DeputyDomainId") ? dr["DeputyDomainId"].ToString() : null;
                    deputy.FromDate = DateTime.Parse(dr.Table.Columns.Contains("FromDate") ? dr["FromDate"].ToString() : "").ToString("dd/MMM/yyyy");
                    deputy.ToDate = DateTime.Parse(dr.Table.Columns.Contains("ToDate") ? dr["ToDate"].ToString() : "").ToString("dd/MMM/yyyy");
                    lstDeputy.Add(deputy);
                }
            }
            return lstDeputy;
        }

        public RequestDeputy GetDeputyById(long Id)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
              new SqlParameter { ParameterName="@Id", SqlDbType=SqlDbType.BigInt, Value=Id },
            };

            RequestDeputy deputy = new RequestDeputy();
            var dt = objDb.ExecuteReader("[USP_Get_Deputy_BY_ID]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    deputy.Id = dr.Table.Columns.Contains("Id") ? Convert.ToInt32(dr["Id"]) : 0;
                    deputy.DomainId = dr.Table.Columns.Contains("DomainId") ? dr["DomainId"].ToString() : null;
                    deputy.DeputyDomainId = dr.Table.Columns.Contains("DeputyDomainId") ? dr["DeputyDomainId"].ToString() : null;
                    deputy.DeputyName = dr.Table.Columns.Contains("DeputyName") ? dr["DeputyName"].ToString() : null;
                    deputy.DeputyMail = dr.Table.Columns.Contains("DeputyMail") ? dr["DeputyMail"].ToString() : null;
                    deputy.FromDate = DateTime.Parse(dr.Table.Columns.Contains("FromDate") ? dr["FromDate"].ToString() : "").ToString("dd/MMM/yyyy");
                    deputy.ToDate = DateTime.Parse(dr.Table.Columns.Contains("ToDate") ? dr["ToDate"].ToString() : "").ToString("dd/MMM/yyyy");
                }
            }

            return deputy;
        }

        public string GetExpCloseDate(long AssigneeId)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
              new SqlParameter { ParameterName="@AssigneeId", SqlDbType=SqlDbType.BigInt, Value=AssigneeId },
            };

            string ExpCloseDate = DateTime.Now.ToString();
            var dt = objDb.ExecuteReader("[USP_GET_EXP_CLOSE_DATE]", lstparam);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                ExpCloseDate = dr.Table.Columns.Contains("ExpCloseDate") ? dr["ExpCloseDate"].ToString() : ExpCloseDate;
            }
            return ExpCloseDate;
        }

        public string GetAllAsigneeMail(long AssigneeId)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
              new SqlParameter { ParameterName="@AssigneeId", SqlDbType=SqlDbType.BigInt, Value=AssigneeId },
            };

            string AllAssigneeMail = string.Empty;
            var dt = objDb.ExecuteReader("[USP_Get_ALL_AssigneeMailId]", lstparam);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                AllAssigneeMail = dr.Table.Columns.Contains("AllAssigneeMail") ? dr["AllAssigneeMail"].ToString() : AllAssigneeMail;
            }
            return AllAssigneeMail;
        }


        public ClsResponse InsertDeputy(RequestDeputy requestDeputy)
        {
            ClsResponse clsResponse = new ClsResponse();
            try
            {
                List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@Id", SqlDbType=SqlDbType.NVarChar, Value=requestDeputy.Id},
                new SqlParameter { ParameterName="@DomainId", SqlDbType=SqlDbType.NVarChar, Value=requestDeputy.DomainId ?? ""},
                new SqlParameter { ParameterName="@DeputyDomainId", SqlDbType=SqlDbType.NVarChar, Value=requestDeputy.DeputyDomainId ?? "" },
                new SqlParameter { ParameterName="@DeputyName", SqlDbType=SqlDbType.NVarChar, Value=requestDeputy.DeputyName ?? ""},
                new SqlParameter { ParameterName="@DeputyMail", SqlDbType=SqlDbType.NVarChar, Value=requestDeputy.DeputyMail ?? "" },
                new SqlParameter { ParameterName="@FromDate", SqlDbType=SqlDbType.NVarChar, Value=requestDeputy.FromDate ?? ""},
                new SqlParameter { ParameterName="@ToDate", SqlDbType=SqlDbType.NVarChar, Value=requestDeputy.ToDate ?? ""}
            };

                clsResponse.Id = objDb.ExecuteScalar("[Usp_Ins_Deputy]", lstparam);
                if (clsResponse.Id > 0)
                {
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "Deputy Assigned Successfully!";
                }
                else
                {
                    clsResponse.IsSuccess = false;
                    clsResponse.Msg = "Something went wrong! ";
                }

            }
            catch (Exception e)
            {
                clsResponse.IsSuccess = false;
                clsResponse.Msg = "Something went wrong! " + e.Message;
            }

            return clsResponse;
        }

        public ClsResponse DeleteDeputy(long Id)
        {
            ClsResponse clsResponse = new ClsResponse();
            try
            {
                List<SqlParameter> lstparam = new List<SqlParameter>() {
                         new SqlParameter { ParameterName="@Id", SqlDbType=SqlDbType.BigInt, Value=Id}
                     };

                clsResponse.Id = objDb.ExecuteScalar("[USP_Del_Deputy_BY_ID]", lstparam);

                if (clsResponse.Id > 0)
                {
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "Deputy Deleted Successfully!";
                }
                else
                {
                    clsResponse.IsSuccess = false;
                    clsResponse.Msg = "Something went wrong! ";
                }

            }
            catch (Exception e)
            {
                clsResponse.IsSuccess = false;
                clsResponse.Msg = "Something went wrong! " + e.Message;
            }

            return clsResponse;
        }


        public List<string> GetCategory(AssigneeModel assigneeModel)
        {

            List<SqlParameter> lstparam = new List<SqlParameter>() {
                 new SqlParameter { ParameterName="@RequestType", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.RequestType }
            };

            List<string> lstRequestType = new List<string>();
            var dt = objDb.ExecuteReader("[USP_Get_CATEGORY]", lstparam);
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

        public List<string> GetAssemblyMain(AssigneeModel assigneeModel)
        {

            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@RequestType", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.RequestType },
                new SqlParameter { ParameterName="@Category", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.Category }
            };

            List<string> lstRequestType = new List<string>();
            var dt = objDb.ExecuteReader("[USP_Get_ASSEMBLY_MAIN]", lstparam);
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


        public List<string> GetSubAssembly(AssigneeModel assigneeModel)
        {

            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@RequestType", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.RequestType },
                new SqlParameter { ParameterName="@Category", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.Category },
                new SqlParameter { ParameterName="@AssemblyMain", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.AssemblyMain }
            };
            List<string> lstRequestType = new List<string>();
            // lstRequestType.Add("Select Sub Assembly");
            var dt = objDb.ExecuteReader("[USP_Get_SUBASSEMBLY]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    lstRequestType.Add(dr.Table.Columns.Contains("SubAssembly") ? dr["SubAssembly"].ToString() : null);
                }
            }
            return lstRequestType;
        }


        public List<string> GetWTGModel(AssigneeModel assigneeModel)
        {

            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@RequestType", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.RequestType },
                new SqlParameter { ParameterName="@Category", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.Category },
                new SqlParameter { ParameterName="@AssemblyMain", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.AssemblyMain },
                new SqlParameter { ParameterName="@SubAssembly", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.SubAssembly }
            };
            List<string> lstRequestType = new List<string>();
            // lstRequestType.Add("Select WTG Model");

            var dt = objDb.ExecuteReader("[USP_Get_WTGMODEL]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    lstRequestType.Add(dr.Table.Columns.Contains("WTGModel") ? dr["WTGModel"].ToString() : null);
                }
            }
            return lstRequestType;
        }


        public AssigneeModel GetAllAssignee(AssigneeModel assigneeModel)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@RequestType", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.RequestType },
                new SqlParameter { ParameterName="@Category", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.Category },
                new SqlParameter { ParameterName="@AssemblyMain", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.AssemblyMain },
                new SqlParameter { ParameterName="@SubAssembly", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.SubAssembly },
                new SqlParameter { ParameterName="@WTGModel", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.WTGModel },
            };
            List<AssigneeModel> lstAssigneeModel = new List<AssigneeModel>();
            var dt = objDb.ExecuteReader("[USP_Get_AssigneeData]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    AssigneeModel asgModel = new AssigneeModel();
                    asgModel.AssigneeId = dr.Table.Columns.Contains("AssigneeId") ? Convert.ToUInt32(dr["AssigneeId"].ToString()) : 0;
                    asgModel.RequestType = dr.Table.Columns.Contains("RequestType") ? dr["RequestType"].ToString() : null;
                    asgModel.Category = dr.Table.Columns.Contains("Category") ? dr["Category"].ToString() : null;
                    asgModel.AssemblyMain = dr.Table.Columns.Contains("AssemblyMain") ? dr["AssemblyMain"].ToString() : null;
                    asgModel.SubAssembly = dr.Table.Columns.Contains("SubAssembly") ? dr["SubAssembly"].ToString() : null;
                    asgModel.WTGModel = dr.Table.Columns.Contains("WTGModel") ? dr["WTGModel"].ToString() : null;
                    asgModel.Department = dr.Table.Columns.Contains("Department") ? dr["Department"].ToString() : null;
                    asgModel.CallType = dr.Table.Columns.Contains("CallType") ? dr["CallType"].ToString() : null;
                    asgModel.SMEName = dr.Table.Columns.Contains("SMEName") ? dr["SMEName"].ToString() : null;
                    asgModel.ApproverLevel = dr.Table.Columns.Contains("ApproverLevel") ? Convert.ToInt16(dr["ApproverLevel"]) : 0;
                    asgModel.SMEDomainId = dr.Table.Columns.Contains("SMEDomainId") ? dr["SMEDomainId"].ToString() : null;
                    asgModel.AssigneeEmail = dr.Table.Columns.Contains("AssigneeEmail") ? dr["AssigneeEmail"].ToString() : null;
                    asgModel.SCMQAName = dr.Table.Columns.Contains("SCMQAName") ? dr["SCMQAName"].ToString() : null;
                    asgModel.SCMDomainId = dr.Table.Columns.Contains("SCMDomainId") ? dr["SCMDomainId"].ToString() : null;
                    asgModel.SCMEmail = dr.Table.Columns.Contains("SCMEmail") ? dr["SCMEmail"].ToString() : null;
                    if (asgModel.CallType != EnumCls.CallType.L1 && !string.IsNullOrEmpty(asgModel.SCMDomainId))
                    {
                        asgModel.SCMApproverLevel = dr.Table.Columns.Contains("SCMApproverLevel") ? Convert.ToUInt16(dr["SCMApproverLevel"].ToString()) : 0;
                        asgModel.SCMSLA = dr.Table.Columns.Contains("SCMSLA") ? Convert.ToUInt16(dr["SCMSLA"].ToString()) : 0;
                    }
                    asgModel.SLADays = dr.Table.Columns.Contains("SLADays") ? Convert.ToUInt16(dr["SLADays"].ToString()) : 0;
                    asgModel.HOD = dr.Table.Columns.Contains("HOD") ? dr["HOD"].ToString() : null;
                    asgModel.HOS = dr.Table.Columns.Contains("HOS") ? dr["HOS"].ToString() : null;
                    lstAssigneeModel.Add(asgModel);
                }

            }
            if (lstAssigneeModel.Count > 0)
            {
                if (lstAssigneeModel[0].CallType != EnumCls.CallType.L4)
                {
                    return lstAssigneeModel[0];
                }
                else
                {
                    int approverLevel = 0;
                    while (true)
                    {
                        if (approverLevel <= 4)
                        {
                            AssigneeModel assigneeModelL4 = GetAssigneByApproverLevelL4(approverLevel, lstAssigneeModel[0].AssigneeId);
                            if (!string.IsNullOrEmpty(assigneeModelL4.SMEDomainId))
                            {
                                lstAssigneeModel[0].ApproverLevel = assigneeModelL4.ApproverLevel;
                                lstAssigneeModel[0].SMEDomainId = assigneeModelL4.SMEDomainId;
                                lstAssigneeModel[0].AssigneeEmail = assigneeModelL4.AssigneeEmail;
                                lstAssigneeModel[0].SMEName = assigneeModelL4.SMEName;
                                lstAssigneeModel[0].SLADays = assigneeModelL4.SLADays;
                                break;
                            }
                            else
                            {
                                approverLevel++;
                            }
                        }
                        else
                        {
                            approverLevel++;
                        }
                    }
                    return lstAssigneeModel[0];
                }

            }
            else
                return null;
        }


        public AssigneeModel GetAssigneeofL5workflow(AssigneeModel assigneeModel)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@RequestType", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.RequestType },
                new SqlParameter { ParameterName="@Flex5Model", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.Flex5Model },
                new SqlParameter { ParameterName="@WTGCertificate", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.WTGCertificate },
                new SqlParameter { ParameterName="@LoadCondition", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.LoadCondition },
                new SqlParameter { ParameterName="@WTGModelL5", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.WTGModelL5 },
                new SqlParameter { ParameterName="@HubHeight", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.HubHeight },
            };
            List<AssigneeModel> lstAssigneeModel = new List<AssigneeModel>();
            var dt = objDb.ExecuteReader("[USP_Get_AssigneeDataForL5]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    AssigneeModel asgModel = new AssigneeModel();
                    asgModel.AssigneeId = dr.Table.Columns.Contains("AssigneeId") ? Convert.ToUInt32(dr["AssigneeId"].ToString()) : 0;
                    asgModel.RequestType = dr.Table.Columns.Contains("RequestType") ? dr["RequestType"].ToString() : null;
                    asgModel.Flex5Model = dr.Table.Columns.Contains("Flex5Model") ? dr["Flex5Model"].ToString() : null;
                    asgModel.WTGCertificate = dr.Table.Columns.Contains("WTGCertificate") ? dr["WTGCertificate"].ToString() : null;
                    asgModel.LoadCondition = dr.Table.Columns.Contains("LoadCondition") ? dr["LoadCondition"].ToString() : null;
                    asgModel.WTGModelL5 = dr.Table.Columns.Contains("WTGModel") ? dr["WTGModel"].ToString() : null;
                    asgModel.HubHeight = dr.Table.Columns.Contains("HubHeight") ? dr["HubHeight"].ToString() : null;
                    asgModel.Department = dr.Table.Columns.Contains("Department") ? dr["Department"].ToString() : null;
                    asgModel.CallType = dr.Table.Columns.Contains("CallType") ? dr["CallType"].ToString() : null;
                    asgModel.SMEName = dr.Table.Columns.Contains("SMEName") ? dr["SMEName"].ToString() : null;
                    //asgModel.ApproverLevel = dr.Table.Columns.Contains("ApproverLevel") ? Convert.ToInt16(dr["ApproverLevel"]) : 0;
                    asgModel.SMEDomainId = dr.Table.Columns.Contains("SMEDomainId") ? dr["SMEDomainId"].ToString() : null;
                    asgModel.AssigneeEmail = dr.Table.Columns.Contains("AssigneeEmail") ? dr["AssigneeEmail"].ToString() : null;
                    asgModel.SCMQAName = dr.Table.Columns.Contains("SCMQAName") ? dr["SCMQAName"].ToString() : null;
                    asgModel.SCMDomainId = dr.Table.Columns.Contains("SCMDomainId") ? dr["SCMDomainId"].ToString() : null;
                    asgModel.SCMEmail = dr.Table.Columns.Contains("SCMEmail") ? dr["SCMEmail"].ToString() : null;
                    asgModel.HOD = dr.Table.Columns.Contains("HOD") ? dr["HOD"].ToString() : null;
                    asgModel.HOS = dr.Table.Columns.Contains("HOS") ? dr["HOS"].ToString() : null;
                    // asgModel.IsApproval1 = Convert.ToBoolean(dr["IsApproval1"]);
                    asgModel.IsApproval1 = dr["IsApproval1"] != DBNull.Value? Convert.ToBoolean(dr["IsApproval1"]): false; // or true, depending on the default value you need
                    lstAssigneeModel.Add(asgModel);
                }

            }
            return lstAssigneeModel[0];
        }

        //    if (lstAssigneeModel.Count > 0)
        //    {
        //        if (lstAssigneeModel[0].CallType != EnumCls.CallType.L5)
        //        {
        //            return lstAssigneeModel[0];
        //        }
        //        else
        //        {
        //            int approverLevel = 0;
        //            while (true)
        //            {
        //                if (approverLevel <= 4)
        //                {
        //                    AssigneeModel assigneeModelL4 = GetAssigneByApproverLevelL4(approverLevel, lstAssigneeModel[0].AssigneeId);
        //                    if (!string.IsNullOrEmpty(assigneeModelL4.SMEDomainId))
        //                    {
        //                        lstAssigneeModel[0].ApproverLevel = assigneeModelL4.ApproverLevel;
        //                        lstAssigneeModel[0].SMEDomainId = assigneeModelL4.SMEDomainId;
        //                        lstAssigneeModel[0].AssigneeEmail = assigneeModelL4.AssigneeEmail;
        //                        lstAssigneeModel[0].SMEName = assigneeModelL4.SMEName;
        //                        lstAssigneeModel[0].SLADays = assigneeModelL4.SLADays;
        //                        break;
        //                    }
        //                    else
        //                    {
        //                        approverLevel++;
        //                    }
        //                }
        //                else
        //                {
        //                    approverLevel++;
        //                }
        //            }
        //            //   return lstAssigneeModel[0];
        //            return lstAssigneeModel.Count > 0 ? lstAssigneeModel[0] : null;
        //        }

        //    }
        //    else
        //        return null;

        //}
        public List<string> GetFlex5ModelType(AssigneeModel assigneeModel)
        {

            List<SqlParameter> lstparam = new List<SqlParameter>() {
                 new SqlParameter { ParameterName="@RequestType", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.RequestType }
            };

            List<string> lstRequestType = new List<string>();
            var dt = objDb.ExecuteReader("[USP_Get_FlexModel]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    lstRequestType.Add(dr.Table.Columns.Contains("Flex5Model") ? dr["Flex5Model"].ToString() : null);

                }
            }
            return lstRequestType;
        }


        public List<string> GetWTGL5ModelType(AssigneeModel assigneeModel)
        {

            List<SqlParameter> lstparam = new List<SqlParameter>() {
                 new SqlParameter { ParameterName="@RequestType", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.RequestType }
            };

            List<string> lstRequestType = new List<string>();
            var dt = objDb.ExecuteReader("[USP_Get_WTGL5Model]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    lstRequestType.Add(dr.Table.Columns.Contains("WTGModel") ? dr["WTGModel"].ToString() : null);

                }
            }
            return lstRequestType;
        }

        public List<string> GetHubHeight(AssigneeModel assigneeModel)
        {

            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@RequestType", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.RequestType },
                new SqlParameter { ParameterName="@WTGModel", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.WTGModelL5 }
            };

            List<string> lstRequestType = new List<string>();
            var dt = objDb.ExecuteReader("[USP_Get_HubHeight]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    lstRequestType.Add(dr.Table.Columns.Contains("HubHeight") ? dr["HubHeight"].ToString() : null);
                }
            }
            return lstRequestType;
        }

        public List<string> GetTypeWTGCertificate(AssigneeModel assigneeModel)
        {

            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@RequestType", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.RequestType },
                new SqlParameter { ParameterName="@WTGModel", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.WTGModelL5 },
                new SqlParameter { ParameterName="@HubHeight", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.HubHeight },
            };

            List<string> lstRequestType = new List<string>();
            var dt = objDb.ExecuteReader("[USP_Get_WTGCertificate]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    lstRequestType.Add(dr.Table.Columns.Contains("WTGCertificate") ? dr["WTGCertificate"].ToString() : null);
                }
            }
            return lstRequestType;
        }

        public List<string> GetFlexFiveModel(AssigneeModel assigneeModel)
        {

            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@RequestType", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.RequestType },
                new SqlParameter { ParameterName="@WTGModel", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.WTGModelL5 },
                new SqlParameter { ParameterName="@HubHeight", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.HubHeight },
            };

            List<string> lstRequestType = new List<string>();
            var dt = objDb.ExecuteReader("[USP_Get_FlexFiveModel]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    lstRequestType.Add(dr.Table.Columns.Contains("Flex5Model") ? dr["Flex5Model"].ToString() : null);
                }
            }
            return lstRequestType;
        }



        public AssigneeModel GetAssigneByApproverLevel(int ApproverLevel, long AssigneeId)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@ApproverLevel", SqlDbType=SqlDbType.NVarChar, Value=ApproverLevel },
                new SqlParameter { ParameterName="@AssigneeId", SqlDbType=SqlDbType.NVarChar, Value=AssigneeId }
            };

            List<AssigneeModel> lstAssigneeModel = new List<AssigneeModel>();
            var dt = objDb.ExecuteReader("[USP_Get_Assignee_BasedOnLevel]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    AssigneeModel asgModel = new AssigneeModel();
                    asgModel.AssigneeId = dr.Table.Columns.Contains("AssigneeId") ? Convert.ToUInt32(dr["AssigneeId"].ToString()) : 0;
                    asgModel.RequestType = dr.Table.Columns.Contains("RequestType") ? dr["RequestType"].ToString() : null;
                    asgModel.Category = dr.Table.Columns.Contains("Category") ? dr["Category"].ToString() : null;
                    asgModel.AssemblyMain = dr.Table.Columns.Contains("AssemblyMain") ? dr["AssemblyMain"].ToString() : null;
                    asgModel.SubAssembly = dr.Table.Columns.Contains("SubAssembly") ? dr["SubAssembly"].ToString() : null;
                    asgModel.WTGModel = dr.Table.Columns.Contains("WTGModel") ? dr["WTGModel"].ToString() : null;
                    asgModel.Department = dr.Table.Columns.Contains("Department") ? dr["Department"].ToString() : null;
                    asgModel.CallType = dr.Table.Columns.Contains("CallType") ? dr["CallType"].ToString() : null;
                    asgModel.SMEName = dr.Table.Columns.Contains("SMEName") ? dr["SMEName"].ToString() : null;
                    asgModel.ApproverLevel = dr.Table.Columns.Contains("ApproverLevel") ? Convert.ToInt16(dr["ApproverLevel"]) : 0;
                    asgModel.SMEDomainId = dr.Table.Columns.Contains("SMEDomainId") ? dr["SMEDomainId"].ToString() : null;
                    asgModel.AssigneeEmail = dr.Table.Columns.Contains("AssigneeEmail") ? dr["AssigneeEmail"].ToString() : null;
                    asgModel.SLADays = dr.Table.Columns.Contains("SLADays") ? Convert.ToUInt16(dr["SLADays"].ToString()) : 0;
                    asgModel.HOD = dr.Table.Columns.Contains("HOD") ? dr["HOD"].ToString() : null;
                    asgModel.HOS = dr.Table.Columns.Contains("HOS") ? dr["HOS"].ToString() : null;
                    asgModel.SCMQAName = dr.Table.Columns.Contains("SCMQAName") ? dr["SCMQAName"].ToString() : null;
                    asgModel.SCMDomainId = dr.Table.Columns.Contains("SCMDomainId") ? dr["SCMDomainId"].ToString() : null;
                    asgModel.SCMEmail = dr.Table.Columns.Contains("SCMEmail") ? dr["SCMEmail"].ToString() : null;
                    if (asgModel.CallType != EnumCls.CallType.L1)
                    {
                        asgModel.SCMSLA = dr.Table.Columns.Contains("SCMSLA") ? Convert.ToUInt16(dr["SCMSLA"].ToString()) : 0;
                    }
                    asgModel.SCMApproverLevel = dr.Table.Columns.Contains("SCMApproverLevel") ? Convert.ToUInt16(dr["SCMApproverLevel"].ToString()) : 0;

                    lstAssigneeModel.Add(asgModel);
                }

            }
            if (lstAssigneeModel.Count > 0)
                return lstAssigneeModel[0];
            else
                return null;
        }

        public List<string> GetWTGCertificate(AssigneeModel assigneeModel)
        {

            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@RequestType", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.RequestType },
                new SqlParameter { ParameterName="@FlexModel", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.Flex5Model }
            };

            List<string> lstRequestType = new List<string>();
            var dt = objDb.ExecuteReader("[USP_Get_WTGCertificate]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    lstRequestType.Add(dr.Table.Columns.Contains("WTGCertificate") ? dr["WTGCertificate"].ToString() : null);
                }
            }
            return lstRequestType;
        }

        public List<string> GetLoadFrozen(AssigneeModel assigneeModel)
        {

            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@RequestType", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.RequestType },
                new SqlParameter { ParameterName="@Flexmodel", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.Flex5Model },
                new SqlParameter { ParameterName="@Wtgcertificate", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.WTGCertificate },

            };
            List<string> lstRequestType = new List<string>();

            var dt = objDb.ExecuteReader("[USP_Get_LoadFrozen]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    lstRequestType.Add(dr.Table.Columns.Contains("LoadFrozen") ? dr["LoadFrozen"].ToString() : null);
                }
            }
            return lstRequestType;
        }

        public List<string> GetLoadCondition(AssigneeModel assigneeModel)
        {

            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@RequestType", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.RequestType },
                new SqlParameter { ParameterName="@WTGModel", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.WTGModelL5 },
                new SqlParameter { ParameterName="@HubHeight", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.HubHeight },
                new SqlParameter { ParameterName="@Flexmodel", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.Flex5Model },
                new SqlParameter { ParameterName="@Wtgcertificate", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.WTGCertificate },

            };
            List<string> lstRequestType = new List<string>();
            // lstRequestType.Add("Select WTG Model");

            var dt = objDb.ExecuteReader("[USP_Get_LoadCondition]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    lstRequestType.Add(dr.Table.Columns.Contains("LoadCondition") ? dr["LoadCondition"].ToString() : null);
                }
            }
            return lstRequestType;
        }

        public List<string> GetWTGLifeTime(AssigneeModel assigneeModel)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
                 new SqlParameter { ParameterName="@RequestType", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.RequestType },
                new SqlParameter { ParameterName="@WTGModel", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.WTGModelL5 },
                new SqlParameter { ParameterName="@HubHeight", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.HubHeight },
                new SqlParameter { ParameterName="@Flexmodel", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.Flex5Model },
                new SqlParameter { ParameterName="@Wtgcertificate", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.WTGCertificate },
                new SqlParameter { ParameterName="@loadcondition", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.LoadCondition },
            };

            List<string> lstRequestType = new List<string>();
            // lstRequestType.Add("Select WTG Model");
            var dt = objDb.ExecuteReader("[USP_Get_Wtglifetime]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    lstRequestType.Add(dr.Table.Columns.Contains("WTGLifetime") ? dr["WTGLifetime"].ToString() : null);
                }
            }
            return lstRequestType;
        }


        public List<string> GetWTGModelL5(AssigneeModel assigneeModel)
        {

            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@RequestType", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.RequestType },
                new SqlParameter { ParameterName="@Flexmodel", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.Flex5Model },
                new SqlParameter { ParameterName="@Wtgcertificate", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.WTGCertificate },
                new SqlParameter { ParameterName="@loadcondition", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.LoadCondition },

            };
            List<string> lstRequestType = new List<string>();
            // lstRequestType.Add("Select WTG Model");

            var dt = objDb.ExecuteReader("[USP_Get_WTGModelL5]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    lstRequestType.Add(dr.Table.Columns.Contains("WTGModel") ? dr["WTGModel"].ToString() : null);
                }
            }
            return lstRequestType;
        }

        public AssigneeModel GetAssigneByApproverLevelL4(int ApproverLevel, long AssigneeId)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@ApproverLevel", SqlDbType=SqlDbType.NVarChar, Value=ApproverLevel },
                new SqlParameter { ParameterName="@AssigneeId", SqlDbType=SqlDbType.NVarChar, Value=AssigneeId }
            };

            List<AssigneeModel> lstAssigneeModel = new List<AssigneeModel>();
            var dt = objDb.ExecuteReader("[USP_Get_Assignee_BasedOnLevel_L4]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    AssigneeModel asgModel = new AssigneeModel();
                    asgModel.AssigneeId = dr.Table.Columns.Contains("AssigneeId") ? Convert.ToUInt32(dr["AssigneeId"].ToString()) : 0;
                    asgModel.RequestType = dr.Table.Columns.Contains("RequestType") ? dr["RequestType"].ToString() : null;
                    asgModel.Category = dr.Table.Columns.Contains("Category") ? dr["Category"].ToString() : null;
                    asgModel.AssemblyMain = dr.Table.Columns.Contains("AssemblyMain") ? dr["AssemblyMain"].ToString() : null;
                    asgModel.SubAssembly = dr.Table.Columns.Contains("SubAssembly") ? dr["SubAssembly"].ToString() : null;
                    asgModel.WTGModel = dr.Table.Columns.Contains("WTGModel") ? dr["WTGModel"].ToString() : null;
                    asgModel.Department = dr.Table.Columns.Contains("Department") ? dr["Department"].ToString() : null;
                    asgModel.CallType = dr.Table.Columns.Contains("CallType") ? dr["CallType"].ToString() : null;
                    asgModel.SMEName = dr.Table.Columns.Contains("SMEName") ? dr["SMEName"].ToString() : null;


                    asgModel.SMEDomainId = dr.Table.Columns.Contains("SMEDomainId") ? dr["SMEDomainId"].ToString() : null;
                    asgModel.AssigneeEmail = dr.Table.Columns.Contains("AssigneeEmail") ? dr["AssigneeEmail"].ToString() : null;

                    if (string.IsNullOrEmpty(asgModel.SMEDomainId))
                    {
                        asgModel.ApproverLevel = ApproverLevel;
                        asgModel.SLADays = 0;
                    }
                    else
                    {
                        asgModel.ApproverLevel = dr.Table.Columns.Contains("ApproverLevel") ? Convert.ToInt16(dr["ApproverLevel"]) : 0;
                        asgModel.SLADays = dr.Table.Columns.Contains("SLADays") ? Convert.ToUInt16(dr["SLADays"].ToString()) : 0;
                    }

                    asgModel.HOD = dr.Table.Columns.Contains("HOD") ? dr["HOD"].ToString() : null;
                    asgModel.HOS = dr.Table.Columns.Contains("HOS") ? dr["HOS"].ToString() : null;
                    asgModel.SCMQAName = dr.Table.Columns.Contains("SCMQAName") ? dr["SCMQAName"].ToString() : null;
                    asgModel.SCMDomainId = dr.Table.Columns.Contains("SCMDomainId") ? dr["SCMDomainId"].ToString() : null;
                    asgModel.SCMEmail = dr.Table.Columns.Contains("SCMEmail") ? dr["SCMEmail"].ToString() : null;
                    if (!string.IsNullOrEmpty(asgModel.SCMDomainId))
                    {
                        asgModel.SCMSLA = dr.Table.Columns.Contains("SCMSLA") ? Convert.ToUInt16(dr["SCMSLA"].ToString()) : 0;
                        asgModel.SCMApproverLevel = dr.Table.Columns.Contains("SCMApproverLevel") ? Convert.ToUInt16(dr["SCMApproverLevel"].ToString()) : 0;
                    }

                    lstAssigneeModel.Add(asgModel);
                }

            }
            if (lstAssigneeModel.Count > 0)
                return lstAssigneeModel[0];
            else
                return null;
        }

        public AssigneeModel GetAssigneByApproverLevelL5(int ApproverLevel, long AssigneeId)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@ApproverLevel", SqlDbType=SqlDbType.NVarChar, Value=ApproverLevel },
                new SqlParameter { ParameterName="@AssigneeId", SqlDbType=SqlDbType.NVarChar, Value=AssigneeId }
            };

            List<AssigneeModel> lstAssigneeModel = new List<AssigneeModel>();
            var dt = objDb.ExecuteReader("[USP_Get_Assignee_BasedOnLevel_L5]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    AssigneeModel asgModel = new AssigneeModel();
                    asgModel.AssigneeId = dr.Table.Columns.Contains("AssigneeId") ? Convert.ToUInt32(dr["AssigneeId"].ToString()) : 0;
                    asgModel.RequestType = dr.Table.Columns.Contains("RequestType") ? dr["RequestType"].ToString() : null;
                    asgModel.Category = dr.Table.Columns.Contains("Category") ? dr["Category"].ToString() : null;
                    asgModel.AssemblyMain = dr.Table.Columns.Contains("AssemblyMain") ? dr["AssemblyMain"].ToString() : null;
                    asgModel.SubAssembly = dr.Table.Columns.Contains("SubAssembly") ? dr["SubAssembly"].ToString() : null;
                    asgModel.WTGModel = dr.Table.Columns.Contains("WTGModel") ? dr["WTGModel"].ToString() : null;
                    asgModel.Department = dr.Table.Columns.Contains("Department") ? dr["Department"].ToString() : null;
                    asgModel.CallType = dr.Table.Columns.Contains("CallType") ? dr["CallType"].ToString() : null;
                    asgModel.SMEName = dr.Table.Columns.Contains("SMEName") ? dr["SMEName"].ToString() : null;
                    // asgModel.ApproverLevel = dr.Table.Columns.Contains("ApproverLevel") ? Convert.ToInt16(dr["ApproverLevel"]) : 0;
                    asgModel.SMEDomainId = dr.Table.Columns.Contains("SMEDomainId") ? dr["SMEDomainId"].ToString() : null;
                    asgModel.AssigneeEmail = dr.Table.Columns.Contains("AssigneeEmail") ? dr["AssigneeEmail"].ToString() : null;
                    if (string.IsNullOrEmpty(asgModel.SMEDomainId))
                    {
                        asgModel.ApproverLevel = ApproverLevel;
                        asgModel.SLADays = 0;
                    }
                    else
                    {
                        asgModel.ApproverLevel = dr.Table.Columns.Contains("ApproverLevel") ? Convert.ToInt16(dr["ApproverLevel"]) : 0;
                        asgModel.SLADays = dr.Table.Columns.Contains("SLADays") ? Convert.ToUInt16(dr["SLADays"].ToString()) : 0;
                    }

                    // asgModel.SLADays = dr.Table.Columns.Contains("SLADays") ? Convert.ToUInt16(dr["SLADays"].ToString()) : 0;
                    asgModel.HOD = dr.Table.Columns.Contains("HOD") ? dr["HOD"].ToString() : null;
                    asgModel.HOS = dr.Table.Columns.Contains("HOS") ? dr["HOS"].ToString() : null;
                    asgModel.SCMQAName = dr.Table.Columns.Contains("SCMQAName") ? dr["SCMQAName"].ToString() : null;
                    asgModel.SCMDomainId = dr.Table.Columns.Contains("SCMDomainId") ? dr["SCMDomainId"].ToString() : null;
                    asgModel.SCMEmail = dr.Table.Columns.Contains("SCMEmail") ? dr["SCMEmail"].ToString() : null;
                    if (!string.IsNullOrEmpty(asgModel.SCMDomainId))
                    {
                        asgModel.SCMSLA = dr.Table.Columns.Contains("SCMSLA") ? Convert.ToUInt16(dr["SCMSLA"].ToString()) : 0;
                        asgModel.SCMApproverLevel = dr.Table.Columns.Contains("SCMApproverLevel") ? Convert.ToUInt16(dr["SCMApproverLevel"].ToString()) : 0;
                    }

                    lstAssigneeModel.Add(asgModel);
                }

            }
            if (lstAssigneeModel.Count > 0)
                return lstAssigneeModel[0];
            else
                return null;
        }




        public ClsResponse SubmitTicketDetails(RequestTicketModel _ticket)
        {
            ClsResponse clsResponse = new ClsResponse();
            clsResponse.Id = _ticket.TiketId;
            try
            {
                List<SqlParameter> ticketpara = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@TicketId", SqlDbType = SqlDbType.BigInt, Value= _ticket.TiketId},
                    new SqlParameter() {ParameterName = "@RequesterDomainId", SqlDbType = SqlDbType.VarChar, Value= _ticket.RequesterDomainId ?? "" },
                    new SqlParameter() {ParameterName = "@RequesterName", SqlDbType = SqlDbType.VarChar, Value= _ticket.RequesterName ?? "" },
                    new SqlParameter() {ParameterName = "@RequesterContact", SqlDbType = SqlDbType.VarChar, Value= _ticket.RequesterContact ?? "" },
                    new SqlParameter() {ParameterName = "@RequesterEmail", SqlDbType =SqlDbType.VarChar, Value= _ticket.RequesterEmail ?? "" },
                    new SqlParameter() {ParameterName = "@RequestType", SqlDbType =SqlDbType.VarChar, Value= _ticket.RequestType ?? ""},
                    new SqlParameter() {ParameterName = "@Category", SqlDbType =SqlDbType.VarChar, Value= _ticket.Category ?? "" },
                    new SqlParameter() {ParameterName = "@AssemblyMain", SqlDbType = SqlDbType.VarChar, Value= _ticket.AssemblyMain ?? ""},
                    new SqlParameter() {ParameterName = "@SubAssembly", SqlDbType = SqlDbType.VarChar, Value= _ticket.SingleSubAssembly ?? ""},
                    new SqlParameter() {ParameterName = "@WTGModel", SqlDbType = SqlDbType.VarChar, Value= _ticket.SingleWTGModel ?? ""},
                    new SqlParameter() {ParameterName = "@CallType", SqlDbType = SqlDbType.VarChar, Value= _ticket.CallType ?? ""},
                    new SqlParameter() {ParameterName = "@Assignee", SqlDbType =SqlDbType.VarChar, Value= _ticket.Assignee ?? ""},
                    new SqlParameter() {ParameterName = "@AssigneeId", SqlDbType =SqlDbType.BigInt, Value= _ticket.AssigneeId},
                    new SqlParameter() {ParameterName = "@ApproverLevel", SqlDbType =SqlDbType.Int, Value= _ticket.ApproverLevel},
                    new SqlParameter() {ParameterName = "@AssigneeDomainId", SqlDbType =SqlDbType.VarChar, Value= _ticket.AssigneeDomainId ?? ""},
                    new SqlParameter() {ParameterName = "@AssigneeEmail", SqlDbType =SqlDbType.VarChar, Value= _ticket.AssigneeEmail ?? ""},
                    new SqlParameter() {ParameterName = "@AssigneeRemark1", SqlDbType =SqlDbType.VarChar, Value= _ticket.AssigneeRemark1 ?? ""},
                    new SqlParameter() {ParameterName = "@HOD", SqlDbType =SqlDbType.VarChar, Value= _ticket.HOD ?? ""},
                    new SqlParameter() {ParameterName = "@HOS", SqlDbType =SqlDbType.VarChar, Value= _ticket.HOS ?? ""},
                    new SqlParameter() {ParameterName = "@Status", SqlDbType =SqlDbType.Int, Value= _ticket.Status},
                    new SqlParameter() {ParameterName = "@RequestDiscription", SqlDbType =SqlDbType.VarChar, Value= _ticket.RequestDiscription ??"" },
                    new SqlParameter() {ParameterName = "@ReasonForRequirement", SqlDbType =SqlDbType.VarChar, Value= _ticket.ReasonForRequirement ?? "" },
                    new SqlParameter() {ParameterName = "@attachment", SqlDbType =SqlDbType.VarChar, Value= _ticket.attachment ?? ""},
                    new SqlParameter() {ParameterName = "@ActionBy", SqlDbType =SqlDbType.VarChar, Value= _ticket.ActionBy ?? ""},
                    new SqlParameter() {ParameterName = "@AssigneeQueryDomainId", SqlDbType =SqlDbType.VarChar, Value= _ticket.AssigneeQueryDomainId ?? ""},
                    new SqlParameter() {ParameterName = "@AssigneeQuery", SqlDbType =SqlDbType.VarChar, Value= _ticket.AssigneeQuery ?? ""},
                    new SqlParameter() {ParameterName = "@AnswerQuery", SqlDbType =SqlDbType.VarChar, Value= _ticket.AnswerQuery ?? ""},
                    new SqlParameter() {ParameterName = "@CloseReopenRemark", SqlDbType =SqlDbType.VarChar, Value= _ticket.CloseReopenRemark ?? ""},
                    new SqlParameter() {ParameterName = "@SLADays", SqlDbType =SqlDbType.Int, Value= _ticket.SLADays},
                };

                clsResponse.Id = objDb.ExecuteScalar("[SP_Create_Request]", ticketpara);

                if (clsResponse.Id > 0)
                {
                    clsResponse.IsSuccess = true;
                    if (_ticket.TiketId > 0)
                    {
                        clsResponse.Msg = "Updated Successfully!";
                    }
                    else
                    {
                        clsResponse.Msg = "Submited Successfully!";
                    }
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

        public ClsResponse SubmitTicketDetailsL2(RequestTicketModel _ticket)
        {
            ClsResponse clsResponse = new ClsResponse();
            clsResponse.Id = _ticket.TiketId;
            try
            {
                List<SqlParameter> ticketpara = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@TicketId", SqlDbType = SqlDbType.BigInt, Value= _ticket.TiketId},
                    new SqlParameter() {ParameterName = "@RequesterDomainId", SqlDbType = SqlDbType.VarChar, Value= _ticket.RequesterDomainId ?? "" },
                    new SqlParameter() {ParameterName = "@RequesterName", SqlDbType = SqlDbType.VarChar, Value= _ticket.RequesterName ?? "" },
                    new SqlParameter() {ParameterName = "@RequesterContact", SqlDbType = SqlDbType.VarChar, Value= _ticket.RequesterContact ?? "" },
                    new SqlParameter() {ParameterName = "@RequesterEmail", SqlDbType =SqlDbType.VarChar, Value= _ticket.RequesterEmail ?? "" },
                    new SqlParameter() {ParameterName = "@RequestType", SqlDbType =SqlDbType.VarChar, Value= _ticket.RequestType ?? ""},
                    new SqlParameter() {ParameterName = "@Category", SqlDbType =SqlDbType.VarChar, Value= _ticket.Category ?? "" },
                    new SqlParameter() {ParameterName = "@AssemblyMain", SqlDbType = SqlDbType.VarChar, Value= _ticket.AssemblyMain ?? ""},
                    new SqlParameter() {ParameterName = "@SubAssembly", SqlDbType = SqlDbType.VarChar, Value= _ticket.SingleSubAssembly ?? ""},
                    new SqlParameter() {ParameterName = "@WTGModel", SqlDbType = SqlDbType.VarChar, Value= _ticket.SingleWTGModel ?? ""},
                    new SqlParameter() {ParameterName = "@CallType", SqlDbType = SqlDbType.VarChar, Value= _ticket.CallType ?? ""},
                    new SqlParameter() {ParameterName = "@Assignee", SqlDbType =SqlDbType.VarChar, Value= _ticket.Assignee ?? ""},
                    new SqlParameter() {ParameterName = "@AssigneeId", SqlDbType =SqlDbType.BigInt, Value= _ticket.AssigneeId},
                    new SqlParameter() {ParameterName = "@ApproverLevel", SqlDbType =SqlDbType.Int, Value= _ticket.ApproverLevel},
                    new SqlParameter() {ParameterName = "@IsErrorCorrection", SqlDbType =SqlDbType.Int, Value= _ticket.IsErrorCorrection},
                    new SqlParameter() {ParameterName = "@DocumentChange", SqlDbType =SqlDbType.Int, Value= _ticket.DocumentChange},
                    new SqlParameter() {ParameterName = "@AssigneeDomainId", SqlDbType =SqlDbType.VarChar, Value= _ticket.AssigneeDomainId ?? ""},
                    new SqlParameter() {ParameterName = "@AssigneeEmail", SqlDbType =SqlDbType.VarChar, Value= _ticket.AssigneeEmail ?? ""},
                    new SqlParameter() {ParameterName = "@AssigneeRemark1", SqlDbType =SqlDbType.VarChar, Value= _ticket.AssigneeRemark1 ?? ""},
                    new SqlParameter() {ParameterName = "@HOD", SqlDbType =SqlDbType.VarChar, Value= _ticket.HOD ?? ""},
                    new SqlParameter() {ParameterName = "@HOS", SqlDbType =SqlDbType.VarChar, Value= _ticket.HOS ?? ""},
                    new SqlParameter() {ParameterName = "@SLADays", SqlDbType =SqlDbType.Int, Value= _ticket.SLADays},
                    new SqlParameter() {ParameterName = "@Status", SqlDbType =SqlDbType.Int, Value= _ticket.Status},
                    new SqlParameter() {ParameterName = "@RequestDiscription", SqlDbType =SqlDbType.VarChar, Value= _ticket.RequestDiscription ??"" },
                    new SqlParameter() {ParameterName = "@ReasonForRequirement", SqlDbType =SqlDbType.VarChar, Value= _ticket.ReasonForRequirement ?? "" },
                    new SqlParameter() {ParameterName = "@attachment", SqlDbType =SqlDbType.VarChar, Value= _ticket.attachment ?? ""},
                    new SqlParameter() {ParameterName = "@ActionBy", SqlDbType =SqlDbType.VarChar, Value= _ticket.ActionBy ?? ""},
                    new SqlParameter() {ParameterName = "@AssigneeQueryDomainId", SqlDbType =SqlDbType.VarChar, Value= _ticket.AssigneeQueryDomainId ?? ""},
                    new SqlParameter() {ParameterName = "@AssigneeQuery", SqlDbType =SqlDbType.VarChar, Value= _ticket.AssigneeQuery ?? ""},
                    new SqlParameter() {ParameterName = "@AnswerQuery", SqlDbType =SqlDbType.VarChar, Value= _ticket.AnswerQuery ?? ""},
                    new SqlParameter() {ParameterName = "@ChangesRequiredInDoc", SqlDbType =SqlDbType.VarChar, Value= _ticket.ChangesRequiredInDoc ?? ""},
                    new SqlParameter() {ParameterName = "@ClauseNo", SqlDbType =SqlDbType.VarChar, Value= _ticket.ClauseNo ?? ""},
                    new SqlParameter() {ParameterName = "@ToBeAmended", SqlDbType =SqlDbType.VarChar, Value= _ticket.ToBeAmended ?? ""},
                };

                clsResponse.Id = objDb.ExecuteScalar("[SP_Create_Request_L2]", ticketpara);

                if (clsResponse.Id > 0)
                {
                    clsResponse.IsSuccess = true;
                    if (_ticket.TiketId > 0)
                    {
                        clsResponse.Msg = "Updated Successfully!";
                    }
                    else
                    {
                        clsResponse.Msg = "Submited Successfully!";
                    }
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




        public ClsResponse SubmitTicketDetailsL3(RequestTicketModel _ticket)
        {
            ClsResponse clsResponse = new ClsResponse();
            clsResponse.Id = _ticket.TiketId;
            try
            {
                List<SqlParameter> ticketpara = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@TicketId", SqlDbType = SqlDbType.BigInt, Value= _ticket.TiketId},
                    new SqlParameter() {ParameterName = "@RequesterDomainId", SqlDbType = SqlDbType.VarChar, Value= _ticket.RequesterDomainId ?? "" },
                    new SqlParameter() {ParameterName = "@RequesterName", SqlDbType = SqlDbType.VarChar, Value= _ticket.RequesterName ?? "" },
                    new SqlParameter() {ParameterName = "@RequesterContact", SqlDbType = SqlDbType.VarChar, Value= _ticket.RequesterContact ?? "" },
                    new SqlParameter() {ParameterName = "@RequesterEmail", SqlDbType =SqlDbType.VarChar, Value= _ticket.RequesterEmail ?? "" },
                    new SqlParameter() {ParameterName = "@RequestType", SqlDbType =SqlDbType.VarChar, Value= _ticket.RequestType ?? ""},
                    new SqlParameter() {ParameterName = "@Category", SqlDbType =SqlDbType.VarChar, Value= _ticket.Category ?? "" },
                    new SqlParameter() {ParameterName = "@AssemblyMain", SqlDbType = SqlDbType.VarChar, Value= _ticket.AssemblyMain ?? ""},
                    new SqlParameter() {ParameterName = "@SubAssembly", SqlDbType = SqlDbType.VarChar, Value= _ticket.SingleSubAssembly ?? ""},
                    new SqlParameter() {ParameterName = "@WTGModel", SqlDbType = SqlDbType.VarChar, Value= _ticket.SingleWTGModel ?? ""},
                    new SqlParameter() {ParameterName = "@CallType", SqlDbType = SqlDbType.VarChar, Value= _ticket.CallType ?? ""},
                    new SqlParameter() {ParameterName = "@Assignee", SqlDbType =SqlDbType.VarChar, Value= _ticket.Assignee ?? ""},
                    new SqlParameter() {ParameterName = "@AssigneeId", SqlDbType =SqlDbType.BigInt, Value= _ticket.AssigneeId},
                    new SqlParameter() {ParameterName = "@ApproverLevel", SqlDbType =SqlDbType.Int, Value= _ticket.ApproverLevel},
                    new SqlParameter() {ParameterName = "@AssigneeDomainId", SqlDbType =SqlDbType.VarChar, Value= _ticket.AssigneeDomainId ?? ""},
                    new SqlParameter() {ParameterName = "@AssigneeEmail", SqlDbType =SqlDbType.VarChar, Value= _ticket.AssigneeEmail ?? ""},
                    new SqlParameter() {ParameterName = "@AssigneeRemark1", SqlDbType =SqlDbType.VarChar, Value= _ticket.AssigneeRemark1 ?? ""},
                    new SqlParameter() {ParameterName = "@HOD", SqlDbType =SqlDbType.VarChar, Value= _ticket.HOD ?? ""},
                    new SqlParameter() {ParameterName = "@HOS", SqlDbType =SqlDbType.VarChar, Value= _ticket.HOS ?? ""},
                    new SqlParameter() {ParameterName = "@SLADays", SqlDbType =SqlDbType.Int, Value= _ticket.SLADays},
                    new SqlParameter() {ParameterName = "@Status", SqlDbType =SqlDbType.Int, Value= _ticket.Status},
                    new SqlParameter() {ParameterName = "@RequestDiscription", SqlDbType =SqlDbType.VarChar, Value= _ticket.RequestDiscription ??"" },
                    new SqlParameter() {ParameterName = "@ReasonForRequirement", SqlDbType =SqlDbType.VarChar, Value= _ticket.ReasonForRequirement ?? "" },
                    new SqlParameter() {ParameterName = "@attachment", SqlDbType =SqlDbType.VarChar, Value= _ticket.attachment ?? ""},
                    new SqlParameter() {ParameterName = "@ActionBy", SqlDbType =SqlDbType.VarChar, Value= _ticket.ActionBy ?? ""},
                    new SqlParameter() {ParameterName = "@AssigneeQueryDomainId", SqlDbType =SqlDbType.VarChar, Value= _ticket.AssigneeQueryDomainId ?? ""},
                    new SqlParameter() {ParameterName = "@AssigneeQuery", SqlDbType =SqlDbType.VarChar, Value= _ticket.AssigneeQuery ?? ""},
                    new SqlParameter() {ParameterName = "@AnswerQuery", SqlDbType =SqlDbType.VarChar, Value= _ticket.AnswerQuery ?? ""},
                    new SqlParameter() {ParameterName = "@SMEDomainId", SqlDbType =SqlDbType.VarChar, Value= _ticket.SMEDomainId ?? ""},
                    new SqlParameter() {ParameterName = "@SMEEmail", SqlDbType =SqlDbType.VarChar, Value= _ticket.SMEEmail ?? ""},
                    new SqlParameter() {ParameterName = "@SMEApproverLevel", SqlDbType =SqlDbType.Int, Value= _ticket.SMEApproverLevel},
                };


                clsResponse.Id = objDb.ExecuteScalar("[SP_Create_Request_L3]", ticketpara);

                if (clsResponse.Id > 0)
                {
                    clsResponse.IsSuccess = true;
                    if (_ticket.TiketId > 0)
                    {
                        clsResponse.Msg = "Updated Successfully!";
                    }
                    else
                    {
                        clsResponse.Msg = "Submited Successfully!";
                    }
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



        public ClsResponse SubmitTicketDetailsL4(RequestTicketModel _ticket)
        {
            ClsResponse clsResponse = new ClsResponse();
            clsResponse.Id = _ticket.TiketId;
            try
            {
                List<SqlParameter> ticketpara = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@TicketId", SqlDbType = SqlDbType.BigInt, Value= _ticket.TiketId},
                    new SqlParameter() {ParameterName = "@RequesterDomainId", SqlDbType = SqlDbType.VarChar, Value= _ticket.RequesterDomainId ?? "" },
                    new SqlParameter() {ParameterName = "@RequesterName", SqlDbType = SqlDbType.VarChar, Value= _ticket.RequesterName ?? "" },
                    new SqlParameter() {ParameterName = "@RequesterContact", SqlDbType = SqlDbType.VarChar, Value= _ticket.RequesterContact ?? "" },
                    new SqlParameter() {ParameterName = "@RequesterEmail", SqlDbType =SqlDbType.VarChar, Value= _ticket.RequesterEmail ?? "" },
                    new SqlParameter() {ParameterName = "@RequestType", SqlDbType =SqlDbType.VarChar, Value= _ticket.RequestType ?? ""},
                    new SqlParameter() {ParameterName = "@Category", SqlDbType =SqlDbType.VarChar, Value= _ticket.Category ?? "" },
                    new SqlParameter() {ParameterName = "@AssemblyMain", SqlDbType = SqlDbType.VarChar, Value= _ticket.AssemblyMain ?? ""},
                    new SqlParameter() {ParameterName = "@SubAssembly", SqlDbType = SqlDbType.VarChar, Value= _ticket.SingleSubAssembly ?? ""},
                    new SqlParameter() {ParameterName = "@WTGModel", SqlDbType = SqlDbType.VarChar, Value= _ticket.SingleWTGModel ?? ""},
                    new SqlParameter() {ParameterName = "@CallType", SqlDbType = SqlDbType.VarChar, Value= _ticket.CallType ?? ""},
                    new SqlParameter() {ParameterName = "@Assignee", SqlDbType =SqlDbType.VarChar, Value= _ticket.Assignee ?? ""},
                    new SqlParameter() {ParameterName = "@AssigneeId", SqlDbType =SqlDbType.BigInt, Value= _ticket.AssigneeId},
                    new SqlParameter() {ParameterName = "@ApproverLevel", SqlDbType =SqlDbType.Int, Value= _ticket.ApproverLevel},
                    new SqlParameter() {ParameterName = "@AssigneeDomainId", SqlDbType =SqlDbType.VarChar, Value= _ticket.AssigneeDomainId ?? ""},
                    new SqlParameter() {ParameterName = "@AssigneeEmail", SqlDbType =SqlDbType.VarChar, Value= _ticket.AssigneeEmail ?? ""},
                    new SqlParameter() {ParameterName = "@AssigneeRemark1", SqlDbType =SqlDbType.VarChar, Value= _ticket.AssigneeRemark1 ?? ""},
                    new SqlParameter() {ParameterName = "@HOD", SqlDbType =SqlDbType.VarChar, Value= _ticket.HOD ?? ""},
                    new SqlParameter() {ParameterName = "@HOS", SqlDbType =SqlDbType.VarChar, Value= _ticket.HOS ?? ""},
                    new SqlParameter() {ParameterName = "@SLADays", SqlDbType =SqlDbType.Int, Value= _ticket.SLADays},
                    new SqlParameter() {ParameterName = "@Status", SqlDbType =SqlDbType.Int, Value= _ticket.Status},
                    new SqlParameter() {ParameterName = "@RequestDiscription", SqlDbType =SqlDbType.VarChar, Value= _ticket.RequestDiscription ??"" },
                    new SqlParameter() {ParameterName = "@ReasonForRequirement", SqlDbType =SqlDbType.VarChar, Value= _ticket.ReasonForRequirement ?? "" },
                    new SqlParameter() {ParameterName = "@attachment", SqlDbType =SqlDbType.VarChar, Value= _ticket.attachment ?? ""},
                    new SqlParameter() {ParameterName = "@ActionBy", SqlDbType =SqlDbType.VarChar, Value= _ticket.ActionBy ?? ""},
                    new SqlParameter() {ParameterName = "@AssigneeQueryDomainId", SqlDbType =SqlDbType.VarChar, Value= _ticket.AssigneeQueryDomainId ?? ""},
                    new SqlParameter() {ParameterName = "@AssigneeQuery", SqlDbType =SqlDbType.VarChar, Value= _ticket.AssigneeQuery ?? ""},
                    new SqlParameter() {ParameterName = "@AnswerQuery", SqlDbType =SqlDbType.VarChar, Value= _ticket.AnswerQuery ?? ""},
                    new SqlParameter() {ParameterName = "@CloseReopenRemark", SqlDbType =SqlDbType.VarChar, Value= _ticket.CloseReopenRemark ?? ""},


                };

                clsResponse.Id = objDb.ExecuteScalar("[SP_Create_Request_L4]", ticketpara);

                if (clsResponse.Id > 0)
                {
                    clsResponse.IsSuccess = true;
                    if (_ticket.TiketId > 0)
                    {
                        clsResponse.Msg = "Updated Successfully!";
                    }
                    else
                    {
                        clsResponse.Msg = "Submited Successfully!";
                    }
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

        public ClsResponse SubmitTicketDetailsL5(RequestTicketModel _ticket, UserInfo _UserInfo)
        {
            ClsResponse clsResponse = new ClsResponse();
            clsResponse.Id = _ticket.TiketId;
            var versionNo = _ticket.Version;

            if (_ticket.TiketId > 0 && _ticket.Status == (int)EnumCls.RequestStatus.Re_open && _ticket.RequesterDomainId.ToLower() == _UserInfo.DomainID.ToLower())
            {
                versionNo = versionNo + 1;

            }

            try
            {
                string otherAffectedWTGModelString = string.Join("/", _ticket.OtherAffectedWTGModel);

                List<SqlParameter> ticketpara = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@TicketId", SqlDbType = SqlDbType.BigInt, Value= _ticket.TiketId},
                    new SqlParameter() {ParameterName = "@Version", SqlDbType = SqlDbType.BigInt, Value= versionNo},
                    new SqlParameter() {ParameterName = "@RequesterDomainId", SqlDbType = SqlDbType.VarChar, Value= _ticket.RequesterDomainId ?? "" },
                    new SqlParameter() {ParameterName = "@RequesterName", SqlDbType = SqlDbType.VarChar, Value= _ticket.RequesterName ?? "" },
                    new SqlParameter() {ParameterName = "@RequesterContact", SqlDbType = SqlDbType.VarChar, Value= _ticket.RequesterContact ?? "" },
                    new SqlParameter() {ParameterName = "@RequesterEmail", SqlDbType =SqlDbType.VarChar, Value= _ticket.RequesterEmail ?? "" },
                    new SqlParameter() {ParameterName = "@RequestType", SqlDbType =SqlDbType.VarChar, Value= _ticket.RequestType ?? ""},
                    new SqlParameter() {ParameterName = "@Flex5Model", SqlDbType =SqlDbType.VarChar, Value= _ticket.Flex5Model ?? ""},
                    new SqlParameter() {ParameterName = "@WTGCertificate", SqlDbType =SqlDbType.VarChar, Value= _ticket.WTGCertificate ?? ""},
                    new SqlParameter() {ParameterName = "@LoadCondition", SqlDbType =SqlDbType.VarChar, Value= _ticket.LoadCondition ?? ""},
                    new SqlParameter() {ParameterName = "@WTGLifetime", SqlDbType =SqlDbType.VarChar, Value= _ticket.WTGLifetime ?? ""},
                    new SqlParameter() {ParameterName = "@WTGModel", SqlDbType =SqlDbType.VarChar, Value= _ticket.WTGModelL5 ?? ""},
                    new SqlParameter() {ParameterName = "@HubHeight", SqlDbType =SqlDbType.VarChar, Value= _ticket.HubHeight ?? ""},
                    new SqlParameter() {ParameterName = "@CustomerName", SqlDbType =SqlDbType.VarChar, Value= _ticket.CustomerName ?? ""},
                    new SqlParameter() {ParameterName = "@SiteNo", SqlDbType =SqlDbType.VarChar, Value= _ticket.SiteNo ?? ""},
                    new SqlParameter() {ParameterName = "@SiteName", SqlDbType =SqlDbType.VarChar, Value= _ticket.SiteName ?? ""},
                    new SqlParameter() {ParameterName = "@SiteLocation", SqlDbType =SqlDbType.VarChar, Value= _ticket.SiteLocation ?? ""},
                    new SqlParameter() {ParameterName = "@CallType", SqlDbType = SqlDbType.VarChar, Value= _ticket.CallType ?? ""},
                    new SqlParameter() {ParameterName = "@Assignee", SqlDbType =SqlDbType.VarChar, Value= _ticket.Assignee ?? ""},
                    new SqlParameter() {ParameterName = "@AssigneeId", SqlDbType =SqlDbType.BigInt, Value= _ticket.AssigneeId},
                    new SqlParameter() {ParameterName = "@ApproverLevel", SqlDbType =SqlDbType.Int, Value= _ticket.ApproverLevel},
                    new SqlParameter() {ParameterName = "@AssigneeDomainId", SqlDbType =SqlDbType.VarChar, Value= _ticket.AssigneeDomainId ?? ""},
                    new SqlParameter() {ParameterName = "@AssigneeEmail", SqlDbType =SqlDbType.VarChar, Value= _ticket.AssigneeEmail ?? ""},
                    new SqlParameter() {ParameterName = "@AssigneeRemark1", SqlDbType =SqlDbType.VarChar, Value= _ticket.AssigneeRemark1 ?? ""},
                    new SqlParameter() {ParameterName = "@HOD", SqlDbType =SqlDbType.VarChar, Value= _ticket.HOD ?? ""},
                    new SqlParameter() {ParameterName = "@HOS", SqlDbType =SqlDbType.VarChar, Value= _ticket.HOS ?? ""},
                    new SqlParameter() {ParameterName = "@SLADays", SqlDbType =SqlDbType.Int, Value= _ticket.SLADays},
                    new SqlParameter() {ParameterName = "@Status", SqlDbType =SqlDbType.Int, Value= _ticket.Status},
                    new SqlParameter() {ParameterName = "@RequestDiscription", SqlDbType =SqlDbType.VarChar, Value= _ticket.RequestDiscription ??"" },
                    new SqlParameter() {ParameterName = "@ReasonForRequirement", SqlDbType =SqlDbType.VarChar, Value= _ticket.ReasonForRequirement ?? "" },
                    new SqlParameter() {ParameterName = "@attachment", SqlDbType =SqlDbType.VarChar, Value= _ticket.attachment ?? ""},
                    new SqlParameter() {ParameterName = "@ActionBy", SqlDbType =SqlDbType.VarChar, Value= _ticket.ActionBy ?? ""},
                    new SqlParameter() {ParameterName = "@AssigneeQueryDomainId", SqlDbType =SqlDbType.VarChar, Value= _ticket.AssigneeQueryDomainId ?? ""},
                    new SqlParameter() {ParameterName = "@AssigneeQuery", SqlDbType =SqlDbType.VarChar, Value= _ticket.AssigneeQuery ?? ""},
                    new SqlParameter() {ParameterName = "@AnswerQuery", SqlDbType =SqlDbType.VarChar, Value= _ticket.AnswerQuery ?? ""},
                    new SqlParameter() {ParameterName = "@CloseReopenRemark", SqlDbType =SqlDbType.VarChar, Value= _ticket.CloseReopenRemark ?? ""},
                    new SqlParameter() {ParameterName = "@Link", SqlDbType =SqlDbType.VarChar, Value= _ticket.Link ?? ""},
                    new SqlParameter() {ParameterName = "@AddTemplate", SqlDbType =SqlDbType.VarChar, Value= _ticket.AddTemplate ?? ""},
                    new SqlParameter() {ParameterName = "@AssigneeQueryName", SqlDbType =SqlDbType.VarChar, Value= _ticket.AssigneeQueryName ?? ""},
                    new SqlParameter() {ParameterName = "@AssigneeQueryEmail", SqlDbType =SqlDbType.VarChar, Value= _ticket.AssigneeQueryEmail ?? ""},
                    new SqlParameter() {ParameterName = "@IsApproval1", SqlDbType =SqlDbType.Bit, Value= _ticket.IsApproval1},



                    new SqlParameter(){ ParameterName = "@OtherAffectedWTGModel",SqlDbType = SqlDbType.VarChar,Value = otherAffectedWTGModelString},
                    new SqlParameter() {ParameterName = "@Type", SqlDbType =SqlDbType.VarChar, Value= _ticket.Type},
                    new SqlParameter() {ParameterName = "@SingleType", SqlDbType =SqlDbType.VarChar, Value= _ticket.SingleType},
                    new SqlParameter() {ParameterName = "@Rating", SqlDbType =SqlDbType.VarChar, Value= _ticket.Rating},
                    new SqlParameter() {ParameterName = "@SingleRating", SqlDbType =SqlDbType.VarChar, Value= _ticket.SingleRating},
                    };

                clsResponse.Id = objDb.ExecuteScalar("[SP_Create_Request_L5]", ticketpara);
                if (clsResponse.Id > 0)
                {
                    if (_ticket.AddTemplate != null && _ticket.AddTemplate.ToLower() == "yes")
                    {

                        if (_ticket.GroupMaster == null)
                        {
                            _ticket.GroupMaster = new GroupMasterModel();
                        }
                        ClsResponse groupMasterResponse = SubmitGroupMasterData(_ticket.GroupMaster, clsResponse.Id, versionNo);

                        if (groupMasterResponse.IsSuccess)
                        {
                            ClsResponse excelTemplateResponse = SubmitExcelTemplateData(_ticket.ExcelComponentData, clsResponse.Id, groupMasterResponse.Id, versionNo);

                            if (excelTemplateResponse.IsSuccess)
                            {
                                clsResponse.IsSuccess = true;
                                clsResponse.Msg = "Updated Successfully!";
                            }
                            else
                            {
                                clsResponse.IsSuccess = false;
                                clsResponse.Msg = "Failed to submit Excel template data: " + excelTemplateResponse.Msg;
                            }
                        }
                        else
                        {
                            clsResponse.IsSuccess = false;
                            clsResponse.Msg = "Failed to submit Group Master data: " + groupMasterResponse.Msg;
                        }
                    }

                    clsResponse.IsSuccess = true;
                    if (_ticket.TiketId > 0)
                    {
                        clsResponse.Msg = "Updated Successfully!";
                    }
                    else
                    {
                        clsResponse.Msg = "Submited Successfully!";
                    }
                }

                else if (clsResponse.Id == -1)
                {
                    clsResponse.IsWarn = true;
                    clsResponse.Msg = "Do not raised ticket for duplicate TIckeId";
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

        public ClsResponse SubmitGroupMasterData(GroupMasterModel _model, long ticketId, long versionNo)
        {
            ClsResponse clsResponse = new ClsResponse();

            clsResponse.Id = _model.Id;

            try
            {
                List<SqlParameter> ticketpara = new List<SqlParameter>()
        {
            new SqlParameter() { ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value = ticketId },
            new SqlParameter() { ParameterName = "@Id", SqlDbType = SqlDbType.BigInt, Value = _model.Id },
            new SqlParameter() { ParameterName = "@NoOfGroup", SqlDbType = SqlDbType.BigInt, Value = _model.NoOfGroup },
            new SqlParameter() { ParameterName = "@YearData", SqlDbType = SqlDbType.BigInt, Value = _model.YearData },
            new SqlParameter() { ParameterName = "@Version", SqlDbType = SqlDbType.BigInt, Value = versionNo },
            new SqlParameter() { ParameterName = "@SumOFWTG", SqlDbType = SqlDbType.BigInt, Value = _model.SumOFWTGNo },
            new SqlParameter() { ParameterName = "@NoOfWTGG1", SqlDbType = SqlDbType.BigInt, Value = (object)_model.NoOfWTGG1 ?? DBNull.Value },
            new SqlParameter() { ParameterName = "@NoOfWTGG2", SqlDbType = SqlDbType.BigInt, Value = (object)_model.NoOfWTGG2 ?? DBNull.Value },
            new SqlParameter() { ParameterName = "@NoOfWTGG3", SqlDbType = SqlDbType.BigInt, Value = (object)_model.NoOfWTGG3 ?? DBNull.Value },
            new SqlParameter() { ParameterName = "@NoOfWTGG4", SqlDbType = SqlDbType.BigInt, Value = (object)_model.NoOfWTGG4 ?? DBNull.Value },
            new SqlParameter() { ParameterName = "@NoOfWTGG5", SqlDbType = SqlDbType.BigInt, Value = (object)_model.NoOfWTGG5 ?? DBNull.Value },
            new SqlParameter() { ParameterName = "@NoOfWTGG6", SqlDbType = SqlDbType.BigInt, Value = (object)_model.NoOfWTGG6 ?? DBNull.Value },
            new SqlParameter() { ParameterName = "@NoOfWTGG7", SqlDbType = SqlDbType.BigInt, Value = (object)_model.NoOfWTGG7 ?? DBNull.Value },
            new SqlParameter() { ParameterName = "@NoOfWTGG8", SqlDbType = SqlDbType.BigInt, Value = (object)_model.NoOfWTGG8 ?? DBNull.Value },
            new SqlParameter() { ParameterName = "@NoOfWTGG9", SqlDbType = SqlDbType.BigInt, Value = (object)_model.NoOfWTGG9 ?? DBNull.Value },
            new SqlParameter() { ParameterName = "@NoOfWTGG10", SqlDbType = SqlDbType.BigInt, Value = (object)_model.NoOfWTGG10 ?? DBNull.Value },
            new SqlParameter() { ParameterName = "@NoOfWTGG11", SqlDbType = SqlDbType.BigInt, Value = (object)_model.NoOfWTGG11 ?? DBNull.Value },
            new SqlParameter() { ParameterName = "@NoOfWTGG12", SqlDbType = SqlDbType.BigInt, Value = (object)_model.NoOfWTGG12 ?? DBNull.Value },
            new SqlParameter() { ParameterName = "@NoOfWTGG13", SqlDbType = SqlDbType.BigInt, Value = (object)_model.NoOfWTGG13 ?? DBNull.Value },
            new SqlParameter() { ParameterName = "@NoOfWTGG14", SqlDbType = SqlDbType.BigInt, Value = (object)_model.NoOfWTGG14 ?? DBNull.Value },
            new SqlParameter() { ParameterName = "@NoOfWTGG15", SqlDbType = SqlDbType.BigInt, Value = (object)_model.NoOfWTGG15 ?? DBNull.Value },
            new SqlParameter() { ParameterName = "@NoOfWTGG16", SqlDbType = SqlDbType.BigInt, Value = (object)_model.NoOfWTGG16 ?? DBNull.Value },
            new SqlParameter() { ParameterName = "@NoOfWTGG17", SqlDbType = SqlDbType.BigInt, Value = (object)_model.NoOfWTGG17 ?? DBNull.Value },
            new SqlParameter() { ParameterName = "@NoOfWTGG18", SqlDbType = SqlDbType.BigInt, Value = (object)_model.NoOfWTGG18 ?? DBNull.Value },
            new SqlParameter() { ParameterName = "@NoOfWTGG19", SqlDbType = SqlDbType.BigInt, Value = (object)_model.NoOfWTGG19 ?? DBNull.Value },
            new SqlParameter() { ParameterName = "@NoOfWTGG20", SqlDbType = SqlDbType.BigInt, Value = (object)_model.NoOfWTGG20 ?? DBNull.Value },
            new SqlParameter() { ParameterName = "@NoOfWTGG21", SqlDbType = SqlDbType.BigInt, Value = (object)_model.NoOfWTGG21 ?? DBNull.Value },
            new SqlParameter() { ParameterName = "@NoOfWTGG22", SqlDbType = SqlDbType.BigInt, Value = (object)_model.NoOfWTGG22 ?? DBNull.Value },
            new SqlParameter() { ParameterName = "@NoOfWTGG23", SqlDbType = SqlDbType.BigInt, Value = (object)_model.NoOfWTGG23 ?? DBNull.Value },
            new SqlParameter() { ParameterName = "@NoOfWTGG24", SqlDbType = SqlDbType.BigInt, Value = (object)_model.NoOfWTGG24 ?? DBNull.Value },
            new SqlParameter() { ParameterName = "@NoOfWTGG25", SqlDbType = SqlDbType.BigInt, Value = (object)_model.NoOfWTGG25 ?? DBNull.Value },
            new SqlParameter() { ParameterName = "@NoOfWTGG26", SqlDbType = SqlDbType.BigInt, Value = (object)_model.NoOfWTGG26 ?? DBNull.Value },
            new SqlParameter() { ParameterName = "@NoOfWTGG27", SqlDbType = SqlDbType.BigInt, Value = (object)_model.NoOfWTGG27 ?? DBNull.Value },
            new SqlParameter() { ParameterName = "@NoOfWTGG28", SqlDbType = SqlDbType.BigInt, Value = (object)_model.NoOfWTGG28 ?? DBNull.Value },
            new SqlParameter() { ParameterName = "@NoOfWTGG29", SqlDbType = SqlDbType.BigInt, Value = (object)_model.NoOfWTGG29 ?? DBNull.Value },
            new SqlParameter() { ParameterName = "@NoOfWTGG30", SqlDbType = SqlDbType.BigInt, Value = (object)_model.NoOfWTGG30 ?? DBNull.Value },
        };

                clsResponse.Id = objDb.ExecuteScalar("[sp_InsertGroupMaster]", ticketpara);

                if (clsResponse.Id > 0)
                {
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "Submitted Successfully!";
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
                clsResponse.Msg = "Something went wrong! " + e.Message;
            }

            return clsResponse;
        }

        public ClsResponse SubmitExcelTemplateData(string excelTemplates, long ticketId, long groupMasterId, long VersionNo)
        {
            ClsResponse clsResponse = new ClsResponse();
            clsResponse.Id = ticketId;

            try
            {
                string excelTemplateJson = excelTemplates;
                List<SqlParameter> parameters = new List<SqlParameter>()
                {
                    new SqlParameter() { ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value = clsResponse.Id },
                    new SqlParameter() { ParameterName = "@GroupMasterId", SqlDbType = SqlDbType.BigInt, Value = groupMasterId},
                    new SqlParameter() { ParameterName = "@Version", SqlDbType = SqlDbType.BigInt, Value = VersionNo},
                    new SqlParameter() { ParameterName = "@JsonTemplateData", SqlDbType = SqlDbType.NVarChar, Value = excelTemplateJson }
                };


                int rowsAffected = objDb.ExecuteNonQuery("[SP_Insert_ExcelTemplateData]", parameters);

                if (rowsAffected > 0)
                {
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "Submitted Successfully!";
                }
                else
                {
                    clsResponse.IsSuccess = false;
                    clsResponse.Msg = "No rows were affected, something might be wrong!";
                }
            }
            catch (SqlException sqlEx)
            {
                clsResponse.IsSuccess = false;
                clsResponse.Msg = "SQL Error: " + sqlEx.Message;
            }
            catch (Exception e)
            {
                clsResponse.IsSuccess = false;
                clsResponse.Msg = "Something went wrong! " + e.Message;
            }

            return clsResponse;
        }



        public List<RequestTicketModel> GetSAPRequest(string DomainId)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@DomainId", SqlDbType=SqlDbType.NVarChar, Value=DomainId },

                };
            List<RequestTicketModel> lstTicketModels = new List<RequestTicketModel>();
            try
            {
                var dt = objDb.ExecuteReader("USP_Get_SAP_Request", lstparam);
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        lstTicketModels.Add(getTicketModelFromDR(dr));
                    }
                }
            }
            catch (Exception)
            {
                return lstTicketModels;
            }
            return lstTicketModels;
        }

        public List<RequestTicketModel> GetMyInstance(string DomainId, int Status = 0)
        {
            return GetRequestData(DomainId, "[USP_Get_Initiator_Request]", Status);
        }

        public List<RequestTicketModel> GetMyTask(string DomainId, int Status)
        {
            return GetRequestData(DomainId, "[USP_Get_Approver_Request]", Status);
        }

        public List<RequestTicketModel> GetRequestData(string DomainId, string SP, int Status)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@DomainId", SqlDbType=SqlDbType.NVarChar, Value=DomainId },
                new SqlParameter { ParameterName="@Status", SqlDbType=SqlDbType.Int, Value=Status }
                };
            List<RequestTicketModel> lstTicketModels = new List<RequestTicketModel>();
            try
            {
                var dt = objDb.ExecuteReader(SP, lstparam);
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        lstTicketModels.Add(getTicketModelFromDR(dr));
                    }
                }
            }
            catch (Exception)
            {
                return lstTicketModels;
            }
            return lstTicketModels;
        }


        public List<RequestTicketModel> GetRequestDataNew(string DomainId, string SP, int Status)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@DomainId", SqlDbType=SqlDbType.NVarChar, Value=DomainId },
                new SqlParameter { ParameterName="@Status", SqlDbType=SqlDbType.Int, Value=Status }
                };
            List<RequestTicketModel> lstTicketModels = new List<RequestTicketModel>();
            try
            {
                var dt = objDb.ExecuteReader(SP, lstparam);
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        lstTicketModels.Add(getTicketModelFromDRNew(dr));
                    }
                }
            }
            catch (Exception)
            {
                return lstTicketModels;
            }
            return lstTicketModels;
        }


        public RequestTicketModel GetRequestDataByID(long ticketId)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@TicketId", SqlDbType=SqlDbType.BigInt, Value=ticketId }
                };
            RequestTicketModel requestTicketModel = null;
            try
            {
                var dt = objDb.ExecuteReader("[USP_Get_Request_BY_ID]", lstparam);
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    requestTicketModel = getTicketModelFromDRNew(dr);
                }
            }
            catch (Exception)
            {
                return requestTicketModel;

            }
            return requestTicketModel;
        }

        public GroupMasterModel GetGroupMasterDataByID(long RequestId)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@RequestId", SqlDbType=SqlDbType.BigInt, Value=RequestId }
                };
            GroupMasterModel groupdata = null;
            try
            {
                var dt = objDb.ExecuteReader("[sp_Get_GroupMasterData]", lstparam);
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    groupdata = getGroupData(dr);
                }
            }
            catch (Exception)
            {
                return groupdata;

            }
            return groupdata;
        }



        public List<ComponentModel> GetComponentType()
        {
            List<SqlParameter> lstparam = new List<SqlParameter>();
            List<ComponentModel> lstComponentType = new List<ComponentModel>();

            try
            {
                var dt = objDb.ExecuteReader("[USP_Get_ComponentList]", lstparam);
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        ComponentModel componentModel = new ComponentModel();
                        componentModel.Id = dr.Table.Columns.Contains("Id") && dr["Id"] != DBNull.Value ? Convert.ToUInt32(dr["Id"].ToString()) : 0;
                        componentModel.ComponentName = dr.Table.Columns.Contains("ComponentName") && dr["ComponentName"] != DBNull.Value ? dr["ComponentName"].ToString() : null;
                        lstComponentType.Add(componentModel);
                    }
                }
            }
            catch (Exception ex)
            {
                // Optionally, log the exception or handle it as needed
                // e.g., Console.WriteLine(ex.Message);
            }
            return lstComponentType;
        }

        public List<ExcelTemplateDetailsModel> GetExcelTemplateData(long RequestId)
        {
            List<ExcelTemplateDetailsModel> ExcelTemplateModel = new List<ExcelTemplateDetailsModel>();

            try
            {
                List<SqlParameter> lstparam = new List<SqlParameter>()
        {
            new SqlParameter { ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value = RequestId }
        };

                var dt = objDb.ExecuteReader("[sp_Get_ExcelTemplateData]", lstparam);

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        ExcelTemplateDetailsModel Exceltemplate = new ExcelTemplateDetailsModel();

                        Exceltemplate.Id = dr.Table.Columns.Contains("Id") && dr["Id"] != DBNull.Value ? Convert.ToInt32(dr["Id"]) : 0;
                        Exceltemplate.RequestId = dr.Table.Columns.Contains("RequestId") && dr["RequestId"] != DBNull.Value ? Convert.ToInt32(dr["RequestId"]) : 0;
                        Exceltemplate.GroupMasterId = dr.Table.Columns.Contains("GroupMasterId") && dr["GroupMasterId"] != DBNull.Value ? Convert.ToInt32(dr["GroupMasterId"]) : 0;
                        Exceltemplate.ComponentID = dr.Table.Columns.Contains("ComponentID") && dr["ComponentID"] != DBNull.Value ? Convert.ToInt32(dr["ComponentID"]) : 0;
                        // Exceltemplate.ver = dr.Table.Columns.Contains("ComponentID") && dr["ComponentID"] != DBNull.Value ? Convert.ToInt32(dr["ComponentID"]) : 0;
                        Exceltemplate.ComponentName = dr.Table.Columns.Contains("ComponentName") ? (dr["ComponentName"].ToString()) : "";
                        Exceltemplate.Remark = dr.Table.Columns.Contains("Remark") ? (dr["Remark"].ToString()) : "";
                        Exceltemplate.G1 = dr.Table.Columns.Contains("G1") ? (dr["G1"].ToString()) : "";
                        Exceltemplate.G2 = dr.Table.Columns.Contains("G2") ? (dr["G2"].ToString()) : "";
                        Exceltemplate.G3 = dr.Table.Columns.Contains("G3") ? (dr["G3"].ToString()) : "";
                        Exceltemplate.G4 = dr.Table.Columns.Contains("G4") ? (dr["G4"].ToString()) : "";
                        Exceltemplate.G5 = dr.Table.Columns.Contains("G5") ? (dr["G5"].ToString()) : "";
                        Exceltemplate.G6 = dr.Table.Columns.Contains("G6") ? (dr["G6"].ToString()) : "";
                        Exceltemplate.G7 = dr.Table.Columns.Contains("G7") ? (dr["G7"].ToString()) : "";
                        Exceltemplate.G8 = dr.Table.Columns.Contains("G8") ? (dr["G8"].ToString()) : "";
                        Exceltemplate.G9 = dr.Table.Columns.Contains("G9") ? (dr["G9"].ToString()) : "";
                        Exceltemplate.G10 = dr.Table.Columns.Contains("G10") ? (dr["G10"].ToString()) : "";
                        Exceltemplate.G11 = dr.Table.Columns.Contains("G11") ? (dr["G11"].ToString()) : "";
                        Exceltemplate.G12 = dr.Table.Columns.Contains("G12") ? (dr["G12"].ToString()) : "";
                        Exceltemplate.G13 = dr.Table.Columns.Contains("G13") ? (dr["G13"].ToString()) : "";
                        Exceltemplate.G14 = dr.Table.Columns.Contains("G14") ? (dr["G14"].ToString()) : "";
                        Exceltemplate.G15 = dr.Table.Columns.Contains("G15") ? (dr["G15"].ToString()) : "";
                        Exceltemplate.G16 = dr.Table.Columns.Contains("G16") ? (dr["G16"].ToString()) : "";
                        Exceltemplate.G17 = dr.Table.Columns.Contains("G17") ? (dr["G17"].ToString()) : "";
                        Exceltemplate.G18 = dr.Table.Columns.Contains("G18") ? (dr["G18"].ToString()) : "";
                        Exceltemplate.G19 = dr.Table.Columns.Contains("G19") ? (dr["G19"].ToString()) : "";
                        Exceltemplate.G20 = dr.Table.Columns.Contains("G20") ? (dr["G20"].ToString()) : "";
                        Exceltemplate.G21 = dr.Table.Columns.Contains("G21") ? (dr["G21"].ToString()) : "";
                        Exceltemplate.G22 = dr.Table.Columns.Contains("G22") ? (dr["G22"].ToString()) : "";
                        Exceltemplate.G23 = dr.Table.Columns.Contains("G23") ? (dr["G23"].ToString()) : "";
                        Exceltemplate.G24 = dr.Table.Columns.Contains("G24") ? (dr["G24"].ToString()) : "";
                        Exceltemplate.G25 = dr.Table.Columns.Contains("G25") ? (dr["G25"].ToString()) : "";
                        Exceltemplate.G26 = dr.Table.Columns.Contains("G26") ? (dr["G26"].ToString()) : "";
                        Exceltemplate.G27 = dr.Table.Columns.Contains("G27") ? (dr["G27"].ToString()) : "";
                        Exceltemplate.G28 = dr.Table.Columns.Contains("G28") ? (dr["G28"].ToString()) : "";
                        Exceltemplate.G29 = dr.Table.Columns.Contains("G29") ? (dr["G29"].ToString()) : "";
                        Exceltemplate.G30 = dr.Table.Columns.Contains("G30") ? (dr["G30"].ToString()) : "";

                        ExcelTemplateModel.Add(Exceltemplate);
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions, log them, or throw further as necessary
                Console.WriteLine($"Exception in GetExcelTemplateData: {ex.Message}");
            }

            return ExcelTemplateModel;
        }

        public List<ExcelTemplateDetailsModel> GetExcelTemplateDataversionWise(long RequestId, int version)
        {
            List<ExcelTemplateDetailsModel> ExcelTemplateModel = new List<ExcelTemplateDetailsModel>();

            try
            {
                List<SqlParameter> lstparam = new List<SqlParameter>()
        {
            new SqlParameter { ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value = RequestId },
            new SqlParameter { ParameterName = "@version", SqlDbType = SqlDbType.BigInt, Value = version },
        };

                var dt = objDb.ExecuteReader("sp_Get_ExcelTemplateDataVersionWise", lstparam);

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        ExcelTemplateDetailsModel Exceltemplate = new ExcelTemplateDetailsModel();

                        Exceltemplate.Id = dr.Table.Columns.Contains("Id") && dr["Id"] != DBNull.Value ? Convert.ToInt32(dr["Id"]) : 0;
                        Exceltemplate.RequestId = dr.Table.Columns.Contains("RequestId") && dr["RequestId"] != DBNull.Value ? Convert.ToInt32(dr["RequestId"]) : 0;
                        Exceltemplate.GroupMasterId = dr.Table.Columns.Contains("GroupMasterId") && dr["GroupMasterId"] != DBNull.Value ? Convert.ToInt32(dr["GroupMasterId"]) : 0;
                        Exceltemplate.ComponentID = dr.Table.Columns.Contains("ComponentID") && dr["ComponentID"] != DBNull.Value ? Convert.ToInt32(dr["ComponentID"]) : 0;
                        Exceltemplate.ComponentName = dr.Table.Columns.Contains("ComponentName") ? (dr["ComponentName"].ToString()) : "";
                        Exceltemplate.Remark = dr.Table.Columns.Contains("Remark") ? (dr["Remark"].ToString()) : "";
                        Exceltemplate.G1 = dr.Table.Columns.Contains("G1") ? (dr["G1"].ToString()) : "";
                        Exceltemplate.G2 = dr.Table.Columns.Contains("G2") ? (dr["G2"].ToString()) : "";
                        Exceltemplate.G3 = dr.Table.Columns.Contains("G3") ? (dr["G3"].ToString()) : "";
                        Exceltemplate.G4 = dr.Table.Columns.Contains("G4") ? (dr["G4"].ToString()) : "";
                        Exceltemplate.G5 = dr.Table.Columns.Contains("G5") ? (dr["G5"].ToString()) : "";
                        Exceltemplate.G6 = dr.Table.Columns.Contains("G6") ? (dr["G6"].ToString()) : "";
                        Exceltemplate.G7 = dr.Table.Columns.Contains("G7") ? (dr["G7"].ToString()) : "";
                        Exceltemplate.G8 = dr.Table.Columns.Contains("G8") ? (dr["G8"].ToString()) : "";
                        Exceltemplate.G9 = dr.Table.Columns.Contains("G9") ? (dr["G9"].ToString()) : "";
                        Exceltemplate.G10 = dr.Table.Columns.Contains("G10") ? (dr["G10"].ToString()) : "";
                        Exceltemplate.G11 = dr.Table.Columns.Contains("G11") ? (dr["G11"].ToString()) : "";
                        Exceltemplate.G12 = dr.Table.Columns.Contains("G12") ? (dr["G12"].ToString()) : "";
                        Exceltemplate.G13 = dr.Table.Columns.Contains("G13") ? (dr["G13"].ToString()) : "";
                        Exceltemplate.G14 = dr.Table.Columns.Contains("G14") ? (dr["G14"].ToString()) : "";
                        Exceltemplate.G15 = dr.Table.Columns.Contains("G15") ? (dr["G15"].ToString()) : "";
                        Exceltemplate.G16 = dr.Table.Columns.Contains("G16") ? (dr["G16"].ToString()) : "";
                        Exceltemplate.G17 = dr.Table.Columns.Contains("G17") ? (dr["G17"].ToString()) : "";
                        Exceltemplate.G18 = dr.Table.Columns.Contains("G18") ? (dr["G18"].ToString()) : "";
                        Exceltemplate.G19 = dr.Table.Columns.Contains("G19") ? (dr["G19"].ToString()) : "";
                        Exceltemplate.G20 = dr.Table.Columns.Contains("G20") ? (dr["G20"].ToString()) : "";
                        Exceltemplate.G21 = dr.Table.Columns.Contains("G21") ? (dr["G21"].ToString()) : "";
                        Exceltemplate.G22 = dr.Table.Columns.Contains("G22") ? (dr["G22"].ToString()) : "";
                        Exceltemplate.G23 = dr.Table.Columns.Contains("G23") ? (dr["G23"].ToString()) : "";
                        Exceltemplate.G24 = dr.Table.Columns.Contains("G24") ? (dr["G24"].ToString()) : "";
                        Exceltemplate.G25 = dr.Table.Columns.Contains("G25") ? (dr["G25"].ToString()) : "";
                        Exceltemplate.G26 = dr.Table.Columns.Contains("G26") ? (dr["G26"].ToString()) : "";
                        Exceltemplate.G27 = dr.Table.Columns.Contains("G27") ? (dr["G27"].ToString()) : "";
                        Exceltemplate.G28 = dr.Table.Columns.Contains("G28") ? (dr["G28"].ToString()) : "";
                        Exceltemplate.G29 = dr.Table.Columns.Contains("G29") ? (dr["G29"].ToString()) : "";
                        Exceltemplate.G30 = dr.Table.Columns.Contains("G30") ? (dr["G30"].ToString()) : "";

                        ExcelTemplateModel.Add(Exceltemplate);
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions, log them, or throw further as necessary
                Console.WriteLine($"Exception in GetExcelTemplateData: {ex.Message}");
            }

            return ExcelTemplateModel;
        }

        public List<GroupMasterModel> GetGroupMasterDataversionWise(long RequestId, int version)
        {
            List<GroupMasterModel> GroupMasterModel = new List<GroupMasterModel>();

            try
            {
                List<SqlParameter> lstparam = new List<SqlParameter>()
                {
                        new SqlParameter { ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value = RequestId },
                        new SqlParameter { ParameterName = "@version", SqlDbType = SqlDbType.BigInt, Value = version },
                            };

                var dt = objDb.ExecuteReader("sp_Get_GroupMasterDataVersionWise", lstparam);

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        GroupMasterModel groupMasterModel = new GroupMasterModel();
                        {

                            groupMasterModel.Id = dr.Table.Columns.Contains("Id") ? Convert.ToInt32(dr["Id"]) : 0;
                            groupMasterModel.NoOfGroup = dr.Table.Columns.Contains("NoOfGroup") ? Convert.ToInt32(dr["NoOfGroup"]) : 0;
                            groupMasterModel.YearData = dr.Table.Columns.Contains("YearData") ? Convert.ToInt32(dr["YearData"]) : 0;
                            groupMasterModel.Version = dr.Table.Columns.Contains("Version") ? Convert.ToInt32(dr["Version"]) : 0;
                            groupMasterModel.SumOFWTGNo = dr.Table.Columns.Contains("SumOFWTG") ? Convert.ToInt32(dr["SumOFWTG"]) : 0;

                            groupMasterModel.NoOfWTGG1 = dr.Table.Columns.Contains("NoOfWTGG1") && dr["NoOfWTGG1"] != DBNull.Value
                           ? Convert.ToInt32(dr["NoOfWTGG1"])
                                    : 0;
                            groupMasterModel.NoOfWTGG2 = dr.Table.Columns.Contains("NoOfWTGG2") && dr["NoOfWTGG2"] != DBNull.Value
                                ? Convert.ToInt32(dr["NoOfWTGG2"])
                                : 0;
                            groupMasterModel.NoOfWTGG3 = dr.Table.Columns.Contains("NoOfWTGG3") && dr["NoOfWTGG3"] != DBNull.Value
                                ? Convert.ToInt32(dr["NoOfWTGG3"])
                                : 0;
                            groupMasterModel.NoOfWTGG4 = dr.Table.Columns.Contains("NoOfWTGG4") && dr["NoOfWTGG4"] != DBNull.Value
                                ? Convert.ToInt32(dr["NoOfWTGG4"])
                                : 0;
                            groupMasterModel.NoOfWTGG5 = dr.Table.Columns.Contains("NoOfWTGG5") && dr["NoOfWTGG5"] != DBNull.Value
                                ? Convert.ToInt32(dr["NoOfWTGG5"])
                                : 0;
                            groupMasterModel.NoOfWTGG6 = dr.Table.Columns.Contains("NoOfWTGG6") && dr["NoOfWTGG6"] != DBNull.Value
                                ? Convert.ToInt32(dr["NoOfWTGG6"])
                                : 0;
                            groupMasterModel.NoOfWTGG7 = dr.Table.Columns.Contains("NoOfWTGG7") && dr["NoOfWTGG7"] != DBNull.Value
                                ? Convert.ToInt32(dr["NoOfWTGG7"])
                                : 0;
                            groupMasterModel.NoOfWTGG8 = dr.Table.Columns.Contains("NoOfWTGG8") && dr["NoOfWTGG8"] != DBNull.Value
                                ? Convert.ToInt32(dr["NoOfWTGG8"])
                                : 0;
                            groupMasterModel.NoOfWTGG9 = dr.Table.Columns.Contains("NoOfWTGG9") && dr["NoOfWTGG9"] != DBNull.Value
                                ? Convert.ToInt32(dr["NoOfWTGG9"])
                                : 0;
                            groupMasterModel.NoOfWTGG10 = dr.Table.Columns.Contains("NoOfWTGG10") && dr["NoOfWTGG10"] != DBNull.Value
                                ? Convert.ToInt32(dr["NoOfWTGG10"])
                                : 0;
                            groupMasterModel.NoOfWTGG11 = dr.Table.Columns.Contains("NoOfWTGG11") && dr["NoOfWTGG11"] != DBNull.Value
                               ? Convert.ToInt32(dr["NoOfWTGG11"])
                               : 0;
                            groupMasterModel.NoOfWTGG12 = dr.Table.Columns.Contains("NoOfWTGG12") && dr["NoOfWTGG12"] != DBNull.Value
                               ? Convert.ToInt32(dr["NoOfWTGG12"])
                               : 0;
                            groupMasterModel.NoOfWTGG13 = dr.Table.Columns.Contains("NoOfWTGG13") && dr["NoOfWTGG13"] != DBNull.Value
                                   ? Convert.ToInt32(dr["NoOfWTGG13"])
                                   : 0;
                            groupMasterModel.NoOfWTGG14 = dr.Table.Columns.Contains("NoOfWTGG14") && dr["NoOfWTGG14"] != DBNull.Value
                               ? Convert.ToInt32(dr["NoOfWTGG14"])
                               : 0;
                            groupMasterModel.NoOfWTGG15 = dr.Table.Columns.Contains("NoOfWTGG15") && dr["NoOfWTGG15"] != DBNull.Value
                               ? Convert.ToInt32(dr["NoOfWTGG15"])
                               : 0;
                            groupMasterModel.NoOfWTGG16 = dr.Table.Columns.Contains("NoOfWTGG16") && dr["NoOfWTGG16"] != DBNull.Value
                               ? Convert.ToInt32(dr["NoOfWTGG16"])
                               : 0;
                            groupMasterModel.NoOfWTGG17 = dr.Table.Columns.Contains("NoOfWTGG17") && dr["NoOfWTGG17"] != DBNull.Value
                                   ? Convert.ToInt32(dr["NoOfWTGG17"])
                                   : 0;
                            groupMasterModel.NoOfWTGG18 = dr.Table.Columns.Contains("NoOfWTGG18") && dr["NoOfWTGG18"] != DBNull.Value
                                  ? Convert.ToInt32(dr["NoOfWTGG18"])
                                  : 0;
                            groupMasterModel.NoOfWTGG19 = dr.Table.Columns.Contains("NoOfWTGG19") && dr["NoOfWTGG19"] != DBNull.Value
                                  ? Convert.ToInt32(dr["NoOfWTGG19"])
                                  : 0;
                            groupMasterModel.NoOfWTGG20 = dr.Table.Columns.Contains("NoOfWTGG20") && dr["NoOfWTGG20"] != DBNull.Value
                                  ? Convert.ToInt32(dr["NoOfWTGG20"])
                                  : 0;
                            groupMasterModel.NoOfWTGG21 = dr.Table.Columns.Contains("NoOfWTGG21") && dr["NoOfWTGG21"] != DBNull.Value
                                 ? Convert.ToInt32(dr["NoOfWTGG21"])
                                 : 0;
                            groupMasterModel.NoOfWTGG22 = dr.Table.Columns.Contains("NoOfWTGG22") && dr["NoOfWTGG22"] != DBNull.Value
                                ? Convert.ToInt32(dr["NoOfWTGG22"])
                                : 0;
                            groupMasterModel.NoOfWTGG23 = dr.Table.Columns.Contains("NoOfWTGG23") && dr["NoOfWTGG23"] != DBNull.Value
                                ? Convert.ToInt32(dr["NoOfWTGG23"])
                                : 0;
                            groupMasterModel.NoOfWTGG24 = dr.Table.Columns.Contains("NoOfWTGG24") && dr["NoOfWTGG24"] != DBNull.Value
                                ? Convert.ToInt32(dr["NoOfWTGG24"])
                                : 0;
                            groupMasterModel.NoOfWTGG25 = dr.Table.Columns.Contains("NoOfWTGG25") && dr["NoOfWTGG25"] != DBNull.Value
                                ? Convert.ToInt32(dr["NoOfWTGG25"])
                                : 0;
                            groupMasterModel.NoOfWTGG26 = dr.Table.Columns.Contains("NoOfWTGG26") && dr["NoOfWTGG26"] != DBNull.Value
                                ? Convert.ToInt32(dr["NoOfWTGG26"])
                                : 0;
                            groupMasterModel.NoOfWTGG27 = dr.Table.Columns.Contains("NoOfWTGG27") && dr["NoOfWTGG27"] != DBNull.Value
                                ? Convert.ToInt32(dr["NoOfWTGG27"])
                                : 0;
                            groupMasterModel.NoOfWTGG28 = dr.Table.Columns.Contains("NoOfWTGG28") && dr["NoOfWTGG28"] != DBNull.Value
                                ? Convert.ToInt32(dr["NoOfWTGG28"])
                                : 0;
                            groupMasterModel.NoOfWTGG29 = dr.Table.Columns.Contains("NoOfWTGG29") && dr["NoOfWTGG29"] != DBNull.Value
                                ? Convert.ToInt32(dr["NoOfWTGG29"])
                                : 0;
                            groupMasterModel.NoOfWTGG30 = dr.Table.Columns.Contains("NoOfWTGG30") && dr["NoOfWTGG30"] != DBNull.Value
                                ? Convert.ToInt32(dr["NoOfWTGG30"])
                                : 0;
                        };

                        GroupMasterModel.Add(groupMasterModel);
                    }
                }

            }

            catch (Exception ex)
            {
                // Handle exceptions, log them, or throw further as necessary
                Console.WriteLine($"Exception in GetExcelTemplateData: {ex.Message}");
            }

            return GroupMasterModel;
        }

        public Approvers GetApproversL2(long ticketId)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@TicketId", SqlDbType=SqlDbType.BigInt, Value=ticketId }
                };
            Approvers approvers = new Approvers();
            try
            {
                var dt = objDb.ExecuteReader("[USP_GET_Approvers_List_L2]", lstparam);
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];

                    approvers.SCMQAName = dr.Table.Columns.Contains("SCMQAName") ? dr["SCMQAName"].ToString() : null;
                    approvers.SCMDomainId = dr.Table.Columns.Contains("SCMDomainId") ? dr["SCMDomainId"].ToString() : null;
                    approvers.SCMStartTime = dr.Table.Columns.Contains("SCMStartDate") ? dr["SCMStartDate"].ToString() : null;
                    approvers.SCMCloseTime = dr.Table.Columns.Contains("SCMCloseTime") ? dr["SCMCloseTime"].ToString() : null;
                    approvers.SCMStatus = dr.Table.Columns.Contains("SCMStatus") ? dr["SCMStatus"].ToString() : null;

                    approvers.Approver1Name = dr.Table.Columns.Contains("Approver1Name") ? dr["Approver1Name"].ToString() : null;
                    approvers.Approver1DomainId = dr.Table.Columns.Contains("Approver1DomainId") ? dr["Approver1DomainId"].ToString() : null;
                    approvers.Approver1CloseTime = dr.Table.Columns.Contains("Approver1CloseTime") ? dr["Approver1CloseTime"].ToString() : null;
                    approvers.Approver1Status = dr.Table.Columns.Contains("Approver1Status") ? dr["Approver1Status"].ToString() : null;

                    approvers.Approver2Name = dr.Table.Columns.Contains("Approver2Name") ? dr["Approver2Name"].ToString() : null;
                    approvers.Approver2DomainId = dr.Table.Columns.Contains("Approver2DomainId") ? dr["Approver2DomainId"].ToString() : null;
                    approvers.Approver2CloseTime = dr.Table.Columns.Contains("Approver2CloseTime") ? dr["Approver2CloseTime"].ToString() : null;
                    approvers.Approver2Status = dr.Table.Columns.Contains("Approver2Status") ? dr["Approver2Status"].ToString() : null;

                    approvers.Approver3Name = dr.Table.Columns.Contains("Approver3Name") ? dr["Approver3Name"].ToString() : null;
                    approvers.Approver3DomainId = dr.Table.Columns.Contains("Approver3DomainId") ? dr["Approver3DomainId"].ToString() : null;
                    approvers.Approver3CloseTime = dr.Table.Columns.Contains("Approver3CloseTime") ? dr["Approver3CloseTime"].ToString() : null;
                    approvers.Approver3Status = dr.Table.Columns.Contains("Approver3Status") ? dr["Approver3Status"].ToString() : null;

                    approvers.Approver4Name = dr.Table.Columns.Contains("Approver4Name") ? dr["Approver4Name"].ToString() : null;
                    approvers.Approver4DomainId = dr.Table.Columns.Contains("Approver4DomainId") ? dr["Approver4DomainId"].ToString() : null;
                    approvers.Approver4CloseTime = dr.Table.Columns.Contains("Approver4CloseTime") ? dr["Approver4CloseTime"].ToString() : null;
                    approvers.Approver4Status = dr.Table.Columns.Contains("Approver4Status") ? dr["Approver4Status"].ToString() : null;

                    approvers.SMEName = dr.Table.Columns.Contains("SMEName") ? dr["SMEName"].ToString() : null;
                    approvers.SMEDomainId = dr.Table.Columns.Contains("SMEDomainId") ? dr["SMEDomainId"].ToString() : null;
                    approvers.SMECloseTime = dr.Table.Columns.Contains("SMECloseTime") ? dr["SMECloseTime"].ToString() : null;
                    approvers.SMEStatus = dr.Table.Columns.Contains("SMEStatus") ? dr["SMEStatus"].ToString() : null;

                }
            }
            catch (Exception)
            {
                return approvers;
            }

            return approvers;
        }

        public Approvers GetApproversL3(long ticketId)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@TicketId", SqlDbType=SqlDbType.BigInt, Value=ticketId }
                };
            Approvers approvers = new Approvers();
            try
            {
                var dt = objDb.ExecuteReader("[USP_GET_Approvers_List_L3]", lstparam);
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];

                    approvers.SCMQAName = dr.Table.Columns.Contains("SCMQAName") ? dr["SCMQAName"].ToString() : null;
                    approvers.SCMDomainId = dr.Table.Columns.Contains("SCMDomainId") ? dr["SCMDomainId"].ToString() : null;
                    approvers.SCMStartTime = dr.Table.Columns.Contains("SCMStartDate") ? dr["SCMStartDate"].ToString() : null;
                    approvers.SCMCloseTime = dr.Table.Columns.Contains("SCMCloseTime") ? dr["SCMCloseTime"].ToString() : null;
                    approvers.SCMStatus = dr.Table.Columns.Contains("SCMStatus") ? dr["SCMStatus"].ToString() : null;

                    approvers.Approver1Name = dr.Table.Columns.Contains("Approver2Name") ? dr["Approver2Name"].ToString() : null;
                    approvers.Approver1DomainId = dr.Table.Columns.Contains("Approver2DomainId") ? dr["Approver2DomainId"].ToString() : null;
                    approvers.Approver1CloseTime = dr.Table.Columns.Contains("Approver2CloseTime") ? dr["Approver2CloseTime"].ToString() : null;
                    approvers.Approver1Status = dr.Table.Columns.Contains("Approver2Status") ? dr["Approver2Status"].ToString() : null;

                    approvers.Approver2Name = dr.Table.Columns.Contains("Approver3Name") ? dr["Approver3Name"].ToString() : null;
                    approvers.Approver2DomainId = dr.Table.Columns.Contains("Approver3DomainId") ? dr["Approver3DomainId"].ToString() : null;
                    approvers.Approver2CloseTime = dr.Table.Columns.Contains("Approver3CloseTime") ? dr["Approver3CloseTime"].ToString() : null;
                    approvers.Approver2Status = dr.Table.Columns.Contains("Approver3Status") ? dr["Approver3Status"].ToString() : null;

                    approvers.Approver3Name = dr.Table.Columns.Contains("Approver4Name") ? dr["Approver4Name"].ToString() : null;
                    approvers.Approver3DomainId = dr.Table.Columns.Contains("Approver4DomainId") ? dr["Approver4DomainId"].ToString() : null;
                    approvers.Approver3CloseTime = dr.Table.Columns.Contains("Approver4CloseTime") ? dr["Approver4CloseTime"].ToString() : null;
                    approvers.Approver3Status = dr.Table.Columns.Contains("Approver4Status") ? dr["Approver4Status"].ToString() : null;

                    approvers.Approver4Name = dr.Table.Columns.Contains("Approver5Name") ? dr["Approver5Name"].ToString() : null;
                    approvers.Approver4DomainId = dr.Table.Columns.Contains("Approver5DomainId") ? dr["Approver5DomainId"].ToString() : null;
                    approvers.Approver4CloseTime = dr.Table.Columns.Contains("Approver5CloseTime") ? dr["Approver5CloseTime"].ToString() : null;
                    approvers.Approver4Status = dr.Table.Columns.Contains("Approver5Status") ? dr["Approver5Status"].ToString() : null;

                    approvers.Approver5Name = dr.Table.Columns.Contains("Approver6Name") ? dr["Approver6Name"].ToString() : null;
                    approvers.Approver5DomainId = dr.Table.Columns.Contains("Approver6DomainId") ? dr["Approver6DomainId"].ToString() : null;
                    approvers.Approver5CloseTime = dr.Table.Columns.Contains("Approver6CloseTime") ? dr["Approver6CloseTime"].ToString() : null;
                    approvers.Approver5Status = dr.Table.Columns.Contains("Approver6Status") ? dr["Approver6Status"].ToString() : null;

                    approvers.SMEName = dr.Table.Columns.Contains("SMEName") ? dr["SMEName"].ToString() : null;
                    approvers.SMEDomainId = dr.Table.Columns.Contains("SMEDomainId") ? dr["SMEDomainId"].ToString() : null;
                    approvers.SMECloseTime = dr.Table.Columns.Contains("SMECloseTime") ? dr["SMECloseTime"].ToString() : null;
                    approvers.SMEStatus = dr.Table.Columns.Contains("SMEStatus") ? dr["SMEStatus"].ToString() : null;

                }
            }
            catch (Exception)
            {
                return approvers;
            }

            return approvers;
        }

        public List<ApproverModel> GetApproversL4(long ticketId)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
               new SqlParameter { ParameterName="@TicketId", SqlDbType=SqlDbType.BigInt, Value=ticketId }
            };

            List<ApproverModel> approverModels = new List<ApproverModel>();
            var dt = objDb.ExecuteReader("[USP_GET_Approvers_List_L4]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    if (!dr.IsNull("ApproverDomainId"))
                    {
                        approverModels.Add(Utility.MapToEntity<ApproverModel>(Utility.ToDictionary(dr)));
                    }
                }
            }
            return approverModels;
        }


        public List<ApproverModel> GetApproversL5(long ticketId, bool IsApproval1,int Version)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
               new SqlParameter { ParameterName="@TicketId", SqlDbType=SqlDbType.BigInt, Value=ticketId },
               new SqlParameter { ParameterName="@IsApproval1", SqlDbType=SqlDbType.Bit, Value=IsApproval1 },
               new SqlParameter { ParameterName="@Version", SqlDbType=SqlDbType.Int, Value=Version }
            };

            List<ApproverModel> approverModels = new List<ApproverModel>();
            var dt = objDb.ExecuteReader("[USP_GET_Approvers_List_L5]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    if (!dr.IsNull("ApproverDomainId"))
                    {
                        approverModels.Add(Utility.MapToEntity<ApproverModel>(Utility.ToDictionary(dr)));
                    }
                }
            }
            return approverModels;
        }
        public List<RequestTicketModel> GetApprovedRequests(string DomainId)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@DomainId", SqlDbType=SqlDbType.VarChar, Value=DomainId }
                };

            List<RequestTicketModel> lstTicketModels = new List<RequestTicketModel>();
            try
            {
                var dt = objDb.ExecuteReader("[USP_GET_APPOVED_REQUEST]", lstparam);
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        lstTicketModels.Add(getTicketModelFromDRForApproved(dr));
                    }
                }
            }
            catch (Exception e)
            {
                return lstTicketModels;
            }
            return lstTicketModels;
        }


        RequestTicketModel getTicketModelFromDRNew(DataRow dr)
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
            requestTicketModel.CallType = dr.Table.Columns.Contains("CallType") ? dr["CallType"].ToString() : null;
            requestTicketModel.SingleSubAssembly = dr.Table.Columns.Contains("SubAssembly") ? dr["SubAssembly"].ToString() : null;
            if(requestTicketModel.CallType == "L5")
            {
                requestTicketModel.WTGModelL5 = dr.Table.Columns.Contains("WTGModel") ? dr["WTGModel"].ToString() : null;
            }
            else
            {
                requestTicketModel.WTGModel = dr.Table.Columns.Contains("WTGModel") ? dr["WTGModel"].ToString() : null;
            }

            requestTicketModel.SingleWTGModel = dr.Table.Columns.Contains("WTGModel") ? dr["WTGModel"].ToString() : null;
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
            requestTicketModel.IsErrorCorrection = dr.Table.Columns.Contains("IsErrorCorrection") ? Convert.ToUInt16(dr["IsErrorCorrection"].ToString()) : 1;
            requestTicketModel.DocumentChange = dr.Table.Columns.Contains("DocumentChange") ? Convert.ToUInt16(dr["DocumentChange"].ToString()) : 1;
            requestTicketModel.CloseReopenRemark = dr.Table.Columns.Contains("CloseReopenRemark") ? dr["CloseReopenRemark"].ToString() : "";
            requestTicketModel.SLADays = dr.Table.Columns.Contains("SLADays") ? Convert.ToUInt16(dr["SLADays"].ToString()) : 0;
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
            requestTicketModel.Link = dr.Table.Columns.Contains("Link") ? dr["Link"].ToString() : null;
            requestTicketModel.HubHeight = dr.Table.Columns.Contains("HubHeight") ? dr["HubHeight"].ToString() : null;
            requestTicketModel.AssigneeQueryEmail = dr.Table.Columns.Contains("AssigneeQueryEmail") ? dr["AssigneeQueryEmail"].ToString() : null;
            requestTicketModel.AssigneeQueryName = dr.Table.Columns.Contains("AssigneeQueryName") ? dr["AssigneeQueryName"].ToString() : null;
            requestTicketModel.Version = Convert.ToInt32(dr["Version"].ToString());
            requestTicketModel.IsApproval1 = dr["IsApproval1"] != DBNull.Value?Convert.ToBoolean(dr["IsApproval1"].ToString()):false;
            requestTicketModel.AddTemplate = dr.Table.Columns.Contains("AddTemplate") ? dr["AddTemplate"].ToString() : null;

            requestTicketModel.Type = dr.Table.Columns.Contains("Type") ? dr["Type"].ToString() : null;
            requestTicketModel.Rating = dr.Table.Columns.Contains("Rating") ? dr["Rating"].ToString() : null;
            requestTicketModel.SingleRating = dr.Table.Columns.Contains("SingleRating") ? dr["SingleRating"].ToString() : null;
            requestTicketModel.SingleType = dr.Table.Columns.Contains("SingleType") ? dr["SingleType"].ToString() : null;

            requestTicketModel.OtherAffectedWTGModel = dr.Table.Columns.Contains("OtherAffectedWTGModel") && dr["OtherAffectedWTGModel"] != DBNull.Value
                ? dr["OtherAffectedWTGModel"].ToString().Split('/').Select(x => x.Trim()).Where(x => !string.IsNullOrEmpty(x)).ToList()
                : new List<string>();

            requestTicketModel.IsApproved = false;
            if (dr.Table.Columns.Contains("CallType") && dr.Table.Columns.Contains("AddTemplate"))
            {
                if (dr["CallType"].ToString() == "L5" && dr["AddTemplate"].ToString() == "Yes")
                {
                    // Assuming GetGroupMasterDataByID returns GroupMasterModel
                    GroupMasterModel groupData = GetGroupMasterDataByID(Convert.ToInt64(requestTicketModel.TiketId));
                    if (groupData != null)
                    {
                        // Assign GroupMasterModel properties to requestTicketModel or process as needed
                        requestTicketModel.GroupMaster = new GroupMasterModel
                        {
                            Id = groupData.Id,
                            NoOfGroup = groupData.NoOfGroup,
                            NoOfWTGG1 = groupData.NoOfWTGG1,
                            NoOfWTGG2 = groupData.NoOfWTGG2,
                            NoOfWTGG3 = groupData.NoOfWTGG3,
                            NoOfWTGG4 = groupData.NoOfWTGG4,
                            NoOfWTGG5 = groupData.NoOfWTGG5,
                            NoOfWTGG6 = groupData.NoOfWTGG6,
                            NoOfWTGG7 = groupData.NoOfWTGG7,
                            NoOfWTGG8 = groupData.NoOfWTGG8,
                            NoOfWTGG9 = groupData.NoOfWTGG9,
                            NoOfWTGG10 = groupData.NoOfWTGG10,
                            NoOfWTGG11 = groupData.NoOfWTGG11,
                            NoOfWTGG12 = groupData.NoOfWTGG12,
                            NoOfWTGG13 = groupData.NoOfWTGG13,
                            NoOfWTGG14 = groupData.NoOfWTGG14,
                            NoOfWTGG15 = groupData.NoOfWTGG15,
                            NoOfWTGG16 = groupData.NoOfWTGG16,
                            NoOfWTGG17 = groupData.NoOfWTGG17,
                            NoOfWTGG18 = groupData.NoOfWTGG18,
                            NoOfWTGG19 = groupData.NoOfWTGG19,
                            NoOfWTGG20 = groupData.NoOfWTGG20,
                            NoOfWTGG21 = groupData.NoOfWTGG21,
                            NoOfWTGG22 = groupData.NoOfWTGG22,
                            NoOfWTGG23 = groupData.NoOfWTGG23,
                            NoOfWTGG24 = groupData.NoOfWTGG24,
                            NoOfWTGG25 = groupData.NoOfWTGG25,
                            NoOfWTGG26 = groupData.NoOfWTGG26,
                            NoOfWTGG27 = groupData.NoOfWTGG27,
                            NoOfWTGG28 = groupData.NoOfWTGG28,
                            NoOfWTGG29 = groupData.NoOfWTGG29,
                            NoOfWTGG30 = groupData.NoOfWTGG30
                            // Add other properties as needed
                        };
                    }
                }
            }

            return requestTicketModel;
        }
        GroupMasterModel getGroupData(DataRow dr)
        {
            GroupMasterModel groupMasterModel = new GroupMasterModel();

            groupMasterModel.Id = dr.Table.Columns.Contains("Id") ? Convert.ToInt32(dr["Id"]) : 0;
            groupMasterModel.NoOfGroup = dr.Table.Columns.Contains("NoOfGroup") ? Convert.ToInt32(dr["NoOfGroup"]) : 0;
            groupMasterModel.YearData = dr.Table.Columns.Contains("YearData") ? Convert.ToInt32(dr["YearData"]) : 0;

            // Handle conversion for each NoOfWTGG property with error handling
            try
            {
                groupMasterModel.NoOfWTGG1 = dr.Table.Columns.Contains("NoOfWTGG1") && dr["NoOfWTGG1"] != DBNull.Value
        ? Convert.ToInt32(dr["NoOfWTGG1"])
        : 0;
                groupMasterModel.NoOfWTGG2 = dr.Table.Columns.Contains("NoOfWTGG2") && dr["NoOfWTGG2"] != DBNull.Value
                    ? Convert.ToInt32(dr["NoOfWTGG2"])
                    : 0;
                groupMasterModel.NoOfWTGG3 = dr.Table.Columns.Contains("NoOfWTGG3") && dr["NoOfWTGG3"] != DBNull.Value
                    ? Convert.ToInt32(dr["NoOfWTGG3"])
                    : 0;
                groupMasterModel.NoOfWTGG4 = dr.Table.Columns.Contains("NoOfWTGG4") && dr["NoOfWTGG4"] != DBNull.Value
                    ? Convert.ToInt32(dr["NoOfWTGG4"])
                    : 0;
                groupMasterModel.NoOfWTGG5 = dr.Table.Columns.Contains("NoOfWTGG5") && dr["NoOfWTGG5"] != DBNull.Value
                    ? Convert.ToInt32(dr["NoOfWTGG5"])
                    : 0;
                groupMasterModel.NoOfWTGG6 = dr.Table.Columns.Contains("NoOfWTGG6") && dr["NoOfWTGG6"] != DBNull.Value
                    ? Convert.ToInt32(dr["NoOfWTGG6"])
                    : 0;
                groupMasterModel.NoOfWTGG7 = dr.Table.Columns.Contains("NoOfWTGG7") && dr["NoOfWTGG7"] != DBNull.Value
                    ? Convert.ToInt32(dr["NoOfWTGG7"])
                    : 0;
                groupMasterModel.NoOfWTGG8 = dr.Table.Columns.Contains("NoOfWTGG8") && dr["NoOfWTGG8"] != DBNull.Value
                    ? Convert.ToInt32(dr["NoOfWTGG8"])
                    : 0;
                groupMasterModel.NoOfWTGG9 = dr.Table.Columns.Contains("NoOfWTGG9") && dr["NoOfWTGG9"] != DBNull.Value
                    ? Convert.ToInt32(dr["NoOfWTGG9"])
                    : 0;
                groupMasterModel.NoOfWTGG10 = dr.Table.Columns.Contains("NoOfWTGG10") && dr["NoOfWTGG10"] != DBNull.Value
                    ? Convert.ToInt32(dr["NoOfWTGG10"])
                    : 0;
                groupMasterModel.NoOfWTGG11 = dr.Table.Columns.Contains("NoOfWTGG11") && dr["NoOfWTGG11"] != DBNull.Value
                   ? Convert.ToInt32(dr["NoOfWTGG11"])
                   : 0;
                groupMasterModel.NoOfWTGG12 = dr.Table.Columns.Contains("NoOfWTGG12") && dr["NoOfWTGG12"] != DBNull.Value
                   ? Convert.ToInt32(dr["NoOfWTGG12"])
                   : 0;
                groupMasterModel.NoOfWTGG13 = dr.Table.Columns.Contains("NoOfWTGG13") && dr["NoOfWTGG13"] != DBNull.Value
                       ? Convert.ToInt32(dr["NoOfWTGG13"])
                       : 0;
                groupMasterModel.NoOfWTGG14 = dr.Table.Columns.Contains("NoOfWTGG14") && dr["NoOfWTGG14"] != DBNull.Value
                   ? Convert.ToInt32(dr["NoOfWTGG14"])
                   : 0;
                groupMasterModel.NoOfWTGG15 = dr.Table.Columns.Contains("NoOfWTGG15") && dr["NoOfWTGG15"] != DBNull.Value
                   ? Convert.ToInt32(dr["NoOfWTGG15"])
                   : 0;
                groupMasterModel.NoOfWTGG16 = dr.Table.Columns.Contains("NoOfWTGG16") && dr["NoOfWTGG16"] != DBNull.Value
                   ? Convert.ToInt32(dr["NoOfWTGG16"])
                   : 0;
                groupMasterModel.NoOfWTGG17 = dr.Table.Columns.Contains("NoOfWTGG17") && dr["NoOfWTGG17"] != DBNull.Value
                       ? Convert.ToInt32(dr["NoOfWTGG17"])
                       : 0;
                groupMasterModel.NoOfWTGG18 = dr.Table.Columns.Contains("NoOfWTGG18") && dr["NoOfWTGG18"] != DBNull.Value
                      ? Convert.ToInt32(dr["NoOfWTGG18"])
                      : 0;
                groupMasterModel.NoOfWTGG19 = dr.Table.Columns.Contains("NoOfWTGG19") && dr["NoOfWTGG19"] != DBNull.Value
                      ? Convert.ToInt32(dr["NoOfWTGG19"])
                      : 0;
                groupMasterModel.NoOfWTGG20 = dr.Table.Columns.Contains("NoOfWTGG20") && dr["NoOfWTGG20"] != DBNull.Value
                      ? Convert.ToInt32(dr["NoOfWTGG20"])
                      : 0;
                groupMasterModel.NoOfWTGG21 = dr.Table.Columns.Contains("NoOfWTGG21") && dr["NoOfWTGG21"] != DBNull.Value
                     ? Convert.ToInt32(dr["NoOfWTGG21"])
                     : 0;
                groupMasterModel.NoOfWTGG22 = dr.Table.Columns.Contains("NoOfWTGG22") && dr["NoOfWTGG22"] != DBNull.Value
                    ? Convert.ToInt32(dr["NoOfWTGG22"])
                    : 0;
                groupMasterModel.NoOfWTGG23 = dr.Table.Columns.Contains("NoOfWTGG23") && dr["NoOfWTGG23"] != DBNull.Value
                    ? Convert.ToInt32(dr["NoOfWTGG23"])
                    : 0;
                groupMasterModel.NoOfWTGG24 = dr.Table.Columns.Contains("NoOfWTGG24") && dr["NoOfWTGG24"] != DBNull.Value
                    ? Convert.ToInt32(dr["NoOfWTGG24"])
                    : 0;
                groupMasterModel.NoOfWTGG25 = dr.Table.Columns.Contains("NoOfWTGG25") && dr["NoOfWTGG25"] != DBNull.Value
                    ? Convert.ToInt32(dr["NoOfWTGG25"])
                    : 0;
                groupMasterModel.NoOfWTGG26 = dr.Table.Columns.Contains("NoOfWTGG26") && dr["NoOfWTGG26"] != DBNull.Value
                    ? Convert.ToInt32(dr["NoOfWTGG26"])
                    : 0;
                groupMasterModel.NoOfWTGG27 = dr.Table.Columns.Contains("NoOfWTGG27") && dr["NoOfWTGG27"] != DBNull.Value
                    ? Convert.ToInt32(dr["NoOfWTGG27"])
                    : 0;
                groupMasterModel.NoOfWTGG28 = dr.Table.Columns.Contains("NoOfWTGG28") && dr["NoOfWTGG28"] != DBNull.Value
                    ? Convert.ToInt32(dr["NoOfWTGG28"])
                    : 0;
                groupMasterModel.NoOfWTGG29 = dr.Table.Columns.Contains("NoOfWTGG29") && dr["NoOfWTGG29"] != DBNull.Value
                    ? Convert.ToInt32(dr["NoOfWTGG29"])
                    : 0;
                groupMasterModel.NoOfWTGG30 = dr.Table.Columns.Contains("NoOfWTGG30") && dr["NoOfWTGG30"] != DBNull.Value
                    ? Convert.ToInt32(dr["NoOfWTGG30"])
                    : 0;
            }
            catch (Exception ex)
            {

                Console.WriteLine("Error converting DataRow to GroupMasterModel: " + ex.Message);
                throw;
            }

            return groupMasterModel;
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
            requestTicketModel.IsErrorCorrection = dr.Table.Columns.Contains("IsErrorCorrection") ? Convert.ToUInt16(dr["IsErrorCorrection"].ToString()) : 1;
            requestTicketModel.DocumentChange = dr.Table.Columns.Contains("DocumentChange") ? Convert.ToUInt16(dr["DocumentChange"].ToString()) : 1;
            requestTicketModel.CloseReopenRemark = dr.Table.Columns.Contains("CloseReopenRemark") ? dr["CloseReopenRemark"].ToString() : "";
            requestTicketModel.SLADays = dr.Table.Columns.Contains("SLADays") ? Convert.ToUInt16(dr["SLADays"].ToString()) : 0;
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
            requestTicketModel.Link = dr.Table.Columns.Contains("Link") ? dr["Link"].ToString() : null;
            requestTicketModel.HubHeight = dr.Table.Columns.Contains("HubHeight") ? dr["HubHeight"].ToString() : null;
            requestTicketModel.Priority = dr.Table.Columns.Contains("Priority") ? dr["Priority"].ToString() : null;
            //requestTicketModel.Version =  Convert.ToInt32(dr["Version"].ToString());
            requestTicketModel.IsApproved = false;
            return requestTicketModel;
        }


        RequestTicketModel getTicketModelFromDRForApproved(DataRow dr)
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
            requestTicketModel.IsErrorCorrection = dr.Table.Columns.Contains("IsErrorCorrection") ? Convert.ToUInt16(dr["IsErrorCorrection"].ToString()) : 1;
            requestTicketModel.DocumentChange = dr.Table.Columns.Contains("DocumentChange") ? Convert.ToUInt16(dr["DocumentChange"].ToString()) : 1;
            requestTicketModel.CloseReopenRemark = dr.Table.Columns.Contains("CloseReopenRemark") ? dr["CloseReopenRemark"].ToString() : "";
            requestTicketModel.SLADays = dr.Table.Columns.Contains("SLADays") ? Convert.ToUInt16(dr["SLADays"].ToString()) : 0;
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
            requestTicketModel.Link = dr.Table.Columns.Contains("Link") ? dr["Link"].ToString() : null;
            requestTicketModel.HubHeight = dr.Table.Columns.Contains("HubHeight") ? dr["HubHeight"].ToString() : null;
            requestTicketModel.IsApproved = true;
            return requestTicketModel;
        }


        public long AddAttachments(AttachmentModel _attch)
        {
            List<SqlParameter> Input = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@TicketId", SqlDbType = SqlDbType.BigInt, Value= _attch.TicketId },
                    new SqlParameter() {ParameterName = "@FileName", SqlDbType = SqlDbType.VarChar, Value= _attch.FileName ??"" },
                    new SqlParameter() {ParameterName = "@DomainID", SqlDbType = SqlDbType.VarChar, Value= _attch.DomainID ??"" },
                    new SqlParameter() {ParameterName = "@UUID", SqlDbType = SqlDbType.VarChar, Value= _attch.UUID ??""},
                    new SqlParameter() {ParameterName = "@ActionBy", SqlDbType = SqlDbType.VarChar, Value= _attch.AttachBy ??"" }
            };
            return objDb.ExecuteNonQuery("[Usp_Ins_Attachments]", Input);
        }



        public ClsResponse AddActivityLog(ActivityLogModel activityLogModel)
        {
            ClsResponse clsResponse = new ClsResponse();
            try
            {
                List<SqlParameter> Input = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@TicketId", SqlDbType = SqlDbType.BigInt, Value= activityLogModel.TicketId },
                    new SqlParameter() {ParameterName = "@EmpName", SqlDbType = SqlDbType.VarChar, Value= activityLogModel.EmpName ??"" },
                    new SqlParameter() {ParameterName = "@EmpCode", SqlDbType = SqlDbType.VarChar, Value= activityLogModel.EmpCode ??""},
                    new SqlParameter() {ParameterName = "@Email", SqlDbType = SqlDbType.VarChar, Value= activityLogModel.Email ??"" },
                    new SqlParameter() {ParameterName = "@Status", SqlDbType = SqlDbType.Int, Value= activityLogModel.Status },
                    new SqlParameter() {ParameterName = "@ApproverLevel", SqlDbType = SqlDbType.Int, Value= activityLogModel.ApproverLevel },
                    new SqlParameter() {ParameterName = "@LogDescription", SqlDbType = SqlDbType.VarChar, Value= activityLogModel.LogDescription ??"" },
                    new SqlParameter() {ParameterName = "@Remarks", SqlDbType = SqlDbType.VarChar, Value= activityLogModel.Remarks ??"" },
                    new SqlParameter() {ParameterName = "@ActionTakenBy", SqlDbType = SqlDbType.VarChar, Value= activityLogModel.ActionTakenBy ??"" },
                    new SqlParameter() {ParameterName = "@Link", SqlDbType = SqlDbType.VarChar, Value= activityLogModel.Link ??"" },
                    new SqlParameter() {ParameterName = "@Version", SqlDbType = SqlDbType.BigInt, Value= activityLogModel.Version },

            };

                clsResponse.Id = objDb.ExecuteNonQuery("[Usp_Ins_ActivityLog]", Input);

                if (clsResponse.Id > 0)
                {
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "Submited Successfully!";

                }
                else
                {
                    clsResponse.IsSuccess = false;
                    clsResponse.Msg = "Something went wrong to add history!";
                }

            }
            catch (Exception e)
            {
                clsResponse.IsSuccess = false;
                clsResponse.Msg = "Something went wrong!" + e.Message;
            }
            return clsResponse;

        }


        public ClsResponse CloseL2AndL3Ticket(RequestTicketModel requestTicketModel)
        {
            ClsResponse clsResponse = new ClsResponse();
            try
            {
                List<SqlParameter> Input = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@TicketId", SqlDbType = SqlDbType.BigInt, Value= requestTicketModel.TiketId },
                    new SqlParameter() {ParameterName = "@CloseReopenRemark", SqlDbType = SqlDbType.VarChar, Value=requestTicketModel.CloseReopenRemark  ??"" }
              };

                clsResponse.Id = objDb.ExecuteNonQuery("[SP_Close_Request]", Input);

                if (clsResponse.Id > 0)
                {
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "Close request Successfully!";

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

        public List<ActivityLogModel> GetActivityLog(long TicketId)
        {
            List<SqlParameter> Input = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@TicketId", SqlDbType = SqlDbType.BigInt, Value= TicketId },
                    };
            List<ActivityLogModel> lstActivityLogModel = new List<ActivityLogModel>();
            try
            {
                var dt = objDb.ExecuteReader("[USP_Get_ActivityLog]", Input);
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        ActivityLogModel activityLogModel = new ActivityLogModel();
                        activityLogModel.ActivityId = dr.Table.Columns.Contains("ActivityId") ? Convert.ToUInt32(dr["ActivityId"].ToString()) : 0;
                        activityLogModel.TicketId = dr.Table.Columns.Contains("TicketId") ? Convert.ToUInt32(dr["TicketId"].ToString()) : 0;
                        activityLogModel.EmpName = dr.Table.Columns.Contains("EmpName") ? dr["EmpName"].ToString() : null;
                        activityLogModel.EmpCode = dr.Table.Columns.Contains("EmpCode") ? dr["EmpCode"].ToString() : null;
                        activityLogModel.Email = dr.Table.Columns.Contains("Email") ? dr["Email"].ToString() : null;
                        activityLogModel.Status = dr.Table.Columns.Contains("Status") ? Convert.ToInt16(dr["Status"].ToString()) : 0;
                        activityLogModel.ApproverLevel = dr.Table.Columns.Contains("ApproverLevel") ? Convert.ToInt16(dr["ApproverLevel"].ToString()) : 0;
                        activityLogModel.LogDescription = dr.Table.Columns.Contains("LogDescription") ? dr["LogDescription"].ToString() : null;
                        activityLogModel.Remarks = dr.Table.Columns.Contains("Remarks") ? dr["Remarks"].ToString() : null;
                        activityLogModel.ActionTakenOn = dr.Table.Columns.Contains("ActionTakenOn") ? dr["ActionTakenOn"].ToString() : null;
                        activityLogModel.ActionTakenBy = dr.Table.Columns.Contains("ActionTakenBy") ? dr["ActionTakenBy"].ToString() : null;
                        activityLogModel.StatusName = dr.Table.Columns.Contains("StatusName") ? dr["StatusName"].ToString() : null;
                        activityLogModel.Link = dr.Table.Columns.Contains("Link") ? dr["Link"].ToString() : null;
                        activityLogModel.Version = Convert.ToInt32(dr["Version"].ToString());
                        lstActivityLogModel.Add(activityLogModel);
                    }
                }
            }
            catch (Exception)
            {
                return lstActivityLogModel;
            }
            return lstActivityLogModel;
        }


        public SAPUser GetSAPUser(long AssigneeId)
        {
            List<SqlParameter> Input = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@AssigneeId", SqlDbType = SqlDbType.BigInt, Value= AssigneeId },
                    };
            SAPUser sapUser = new SAPUser();
            try
            {
                var dt = objDb.ExecuteReader("[USP_Get_SAP_USER]", Input);
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        sapUser.SAPUserName = dr.Table.Columns.Contains("SAPUserName") ? dr["SAPUserName"].ToString() : null;
                        sapUser.SAPUserEmail = dr.Table.Columns.Contains("SAPUserEmail") ? dr["SAPUserEmail"].ToString() : null;
                        sapUser.SAPUserDomainId = dr.Table.Columns.Contains("SAPUserDomainId") ? dr["SAPUserDomainId"].ToString() : null;
                    }
                }
            }
            catch (Exception)
            {
                return sapUser;
            }
            return sapUser;
        }


        public List<AttachmentModel> GetAttachment(long TicketId)
        {
            List<AttachmentModel> _Attachments = new List<AttachmentModel>();
            List<SqlParameter> Input = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@TicketId", SqlDbType = SqlDbType.BigInt, Value= TicketId }
            };
            DataTable dt = objDb.ExecuteReader("[Usp_Get_Attachments]", Input);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    AttachmentModel _attach = new AttachmentModel();
                    _attach.TicketId = Convert.ToInt32(dr["TicketId"].ToString());
                    _attach.AttachId = Convert.ToInt32(dr["Id"].ToString());
                    _attach.DomainID = dr["DomainId"].ToString();
                    _attach.FileName = dr["FileName"].ToString();
                    _attach.UUID = dr["UUID"].ToString();
                    _Attachments.Add(_attach);
                }
            }
            if (_Attachments.Count > 0)
            {
                return _Attachments;
            }
            else
            {
                return null;
            }
        }

        public List<MenuTreeModel> GetStatusList(long TicketId, int Status)
        {
            List<MenuTreeModel> StatusList = new List<MenuTreeModel>();
            List<SqlParameter> Input = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@Status", SqlDbType = SqlDbType.BigInt, Value= Status }
            };
            var dt_Status = objDb.ExecuteReader("[USP_Get_STATUS]", Input);
            if (dt_Status.Rows.Count > 0)
            {
                //if (TicketId > 0)
                //{
                foreach (DataRow dr in dt_Status.Rows)
                {
                    StatusList.Add(new MenuTreeModel()
                    {
                        MenuId = Convert.ToInt32(dr["ID"]),
                        MenuName = Convert.ToString(dr["Name"])
                    });
                }
                //}
                //else
                //{
                //    DataRow dr = dt_Status.Rows[0];
                //    StatusList.Add(new MenuTreeModel()
                //    {
                //        MenuId = Convert.ToInt32(dr["ID"]),
                //        MenuName = Convert.ToString(dr["Name"])
                //    });
                //}

                if (TicketId <= 0)
                {
                    for (int j = 0; j < StatusList.Count; j = j + 0)
                    {
                        MenuTreeModel treeModel = StatusList[j];
                        if (treeModel.MenuId != (int)EnumCls.RequestStatus.Open)
                        {
                            StatusList.RemoveAt(j);
                        }
                        else
                        {
                            j++;
                        }

                    }
                }
            }
            return StatusList;
        }//close of GetStatus()

        public long DeleteAttachment(long Id)
        {
            List<SqlParameter> Input = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@Id", SqlDbType = SqlDbType.BigInt, Value= Id }

            };
            return objDb.ExecuteNonQuery("[Usp_Del_Attachments]", Input);

        }//Close delete Attachment



        public DataTable GetMailTemplates(int Status)
        {
            List<SqlParameter> Input = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@StatusId", SqlDbType = SqlDbType.Int, Value= Status }
            };
            return objDb.ExecuteReader("USP_GET_MailTemplate", Input);
        }

        public List<RequestTicketModel> CheckDuplicateFieldData(long TicketId, string CustomerName, string Sitename, string SiteNo, string WTGModel)
        {
            List<RequestTicketModel> _tickets = new List<RequestTicketModel>();
            List<SqlParameter> Input = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@TicketId", SqlDbType = SqlDbType.BigInt, Value= TicketId },
                    new SqlParameter() {ParameterName = "@CustomerName", SqlDbType = SqlDbType.VarChar, Value= CustomerName },
                    new SqlParameter() {ParameterName = "@Sitename", SqlDbType = SqlDbType.VarChar, Value= Sitename },
                    new SqlParameter() {ParameterName = "@SiteNo", SqlDbType = SqlDbType.VarChar, Value= SiteNo },
                    new SqlParameter() {ParameterName = "@WTGModel", SqlDbType = SqlDbType.VarChar, Value= WTGModel }
            };

            DataTable dt = objDb.ExecuteReader("[CheckDuplicateFieldData]", Input);
            
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    RequestTicketModel _ticket = new RequestTicketModel();
                    _ticket.TiketId = Convert.ToInt32(dr["TicketId"].ToString());
                    _ticket.CustomerName = dr["CustomerName"].ToString();
                    _ticket.SiteName = dr["Sitename"].ToString();
                    _ticket.SiteNo = dr["SiteNo"].ToString();
                    _ticket.WTGModel = dr["WTGModel"].ToString();

                    _tickets.Add(_ticket);
                }
            }
            if (_tickets.Count > 0)
            {
                return _tickets;
            }
            else
            {
                return null;
            }



        }


        public bool AddComponentDetails(long Id, string ComponentName)
        {
            try
            {
                var parameters = new List<SqlParameter>()
        {
            new SqlParameter("@Id", SqlDbType.BigInt) { Value = Id }, // Ensure this matches the stored procedure
            new SqlParameter("@ComponentName", SqlDbType.VarChar, 200) { Value = ComponentName }
        };

                var result = objDb.ExecuteScalar("[dbo].[sp_ComponentDetails]", parameters);
                return result > 0; // Check if rows were affected
            }
            catch (Exception ex)
            {
                // Log the exception (consider using a logging framework)
                Console.WriteLine(ex.Message);
                return false;
            }
        }
         public bool DeleteComponentDetails(long Id)
        {
            try
            {
                var parameters = new List<SqlParameter>()
        {
            new SqlParameter("@Id", SqlDbType.BigInt) { Value = Id }, // Ensure this matches the stored procedure
        };

                var result = objDb.ExecuteScalar("[dbo].[sp_DeleteComponentDetails]", parameters);
                return result > 0; // Check if rows were affected
            }
            catch (Exception ex)
            {
                // Log the exception (consider using a logging framework)
                Console.WriteLine(ex.Message);
                return false;
            }
         }



        public List<SLA_AdherenceModel> GetSLA_Adhere_TrendGraphData(string pastYear, string currentYear)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
               new SqlParameter("@FYStartYear", SqlDbType.VarChar) { Value = pastYear }, // Ensure this matches the stored procedure
               new SqlParameter("@FYEndYear", SqlDbType.VarChar) { Value = currentYear }, // Ensure this matches the stored procedure

            };

            List<SLA_AdherenceModel> sLA_AdherenceModelModelList = new List<SLA_AdherenceModel>();
            var dt = objDb.ExecuteReader("[KPI_SP_SLA_Adhere_Trend]", lstparam);

            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        SLA_AdherenceModel _sLA_AdherenceModel = new SLA_AdherenceModel();
                        if (dr != null)
                        {
                            _sLA_AdherenceModel.Month = dr["Month"].ToString();
                            _sLA_AdherenceModel.SLAMeetsTickets = Convert.ToInt32(dr["SLAMeetsTickets"].ToString());
                            _sLA_AdherenceModel.SLANotMeetsTickets = Convert.ToInt32(dr["SLANotMeetsTickets"].ToString());

                            _sLA_AdherenceModel.TotalCount = Convert.ToInt32(dr["TotalCount"].ToString());
                            _sLA_AdherenceModel.Target = Convert.ToInt32(dr["Target"].ToString());



                            //_sLA_AdherenceModel.OpenRequests = Convert.ToInt32(dr["OpenRequests"].ToString());
                            //_sLA_AdherenceModel.OpenRequestsSLANotMeet = Convert.ToInt32(dr["OpenRequestsSLANotMeet"].ToString());
                            //double percentageCompleted = _sLA_AdherenceModel.TotalCount > 0
                            //    ? (_sLA_AdherenceModel.SLAMeetsTickets / (double)_sLA_AdherenceModel.TotalCount) * 100
                            //    : 0;

                            double totalCount = _sLA_AdherenceModel.SLAMeetsTickets + _sLA_AdherenceModel.SLANotMeetsTickets;
                            double percentageCompleted = _sLA_AdherenceModel.TotalCount > 0
                                ? (_sLA_AdherenceModel.SLANotMeetsTickets / (double) totalCount) * 100
                                : 0;
                            percentageCompleted = _sLA_AdherenceModel.TotalCount > 0 ? 100 -percentageCompleted : 0;    

                            int roundedPercentage = (int)Math.Round(percentageCompleted, MidpointRounding.AwayFromZero);
                            _sLA_AdherenceModel.MonthlyPerforamce = roundedPercentage;


                            sLA_AdherenceModelModelList.Add(_sLA_AdherenceModel);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return sLA_AdherenceModelModelList;
        }
        public List<SLA_AdherenceModel_CallType> GetSLA_Adhere_Trend_CallTypeGraphData(string pastYear, string currentYear)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
               new SqlParameter("@FYStartYear", SqlDbType.VarChar) { Value = pastYear },
               new SqlParameter("@FYEndYear", SqlDbType.VarChar) { Value = currentYear },
            };

            List<SLA_AdherenceModel_CallType> list = new List<SLA_AdherenceModel_CallType>();
            var dt = objDb.ExecuteReader("[KPI_SP_SLA_Adhere_Trend_CallType]", lstparam);

            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        if (dr != null)
                        {
                            SLA_AdherenceModel_CallType model = new SLA_AdherenceModel_CallType();
                            model.Month = dr["Month"].ToString();
                            model.CallType = dr["CallType"].ToString();
                            model.SLAMeetsTickets = Convert.ToInt32(dr["SLAMeetsTickets"].ToString());
                            model.SLANotMeetsTickets = Convert.ToInt32(dr["SLANotMeetsTickets"].ToString());
                            model.OpenRequests = Convert.ToInt32(dr["OpenRequests"]);
                            model.OpenRequestsSLANotMeet = Convert.ToInt32(dr["OpenRequestsSLANotMeet"]);
                            model.TotalCount = Convert.ToInt32(dr["TotalCount"].ToString());
                            model.Target = Convert.ToInt32(dr["Target"].ToString());

                            double totalCount = model.SLAMeetsTickets + model.SLANotMeetsTickets;
                            double percentageCompleted = totalCount > 0
                                ? (model.SLANotMeetsTickets / totalCount) * 100
                                : 0;
                            percentageCompleted = totalCount > 0 ? 100 - percentageCompleted : 0;

                            model.MonthlyPerforamce = (int)Math.Round(percentageCompleted, MidpointRounding.AwayFromZero);

                            list.Add(model);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return list;
        }

        public List<SLA_AdherenceModelPie> GetSLA_Adhere_TrendPieGraphData(string pastYear, string currentYear)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
               new SqlParameter("@FYStartYear", SqlDbType.VarChar) { Value = pastYear }, // Ensure this matches the stored procedure
               new SqlParameter("@FYEndYear", SqlDbType.VarChar) { Value = currentYear }, // Ensure this matches the stored procedure

            };

            List<SLA_AdherenceModelPie> sLA_AdherenceModelModelList = new List<SLA_AdherenceModelPie>();
            var dt = objDb.ExecuteReader("[KPI_SP_SLA_Adhere_Pie_Trend]", lstparam);

            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        SLA_AdherenceModelPie _sLA_AdherenceModel = new SLA_AdherenceModelPie();
                        if (dr != null)
                        {
                          
                            _sLA_AdherenceModel.OpenRequests = Convert.ToInt32(dr["OpenRequests"].ToString());
                            _sLA_AdherenceModel.OpenRequestsSLANotMeet = Convert.ToInt32(dr["OpenRequestsSLANotMeet"].ToString());
                                                     
                            sLA_AdherenceModelModelList.Add(_sLA_AdherenceModel);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return sLA_AdherenceModelModelList;
        }

        public List<TSDRejectionRate> GetTSDRejectionRateGraphData(string pastYear, string currentYear)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
                new SqlParameter("@FYStartYear", SqlDbType.VarChar) { Value = pastYear }, // Ensure this matches the stored procedure
                new SqlParameter("@FYEndYear", SqlDbType.VarChar) { Value = currentYear }, // Ensure this matches the stored procedure

            };

            List<TSDRejectionRate> tSDRejectionRateModelList = new List<TSDRejectionRate>();
            var dt = objDb.ExecuteReader("[KPI_SP_TSD_REJECTION_Rate]", lstparam);

            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        TSDRejectionRate _tSDRejectionRate = new TSDRejectionRate();
                        if (dr != null)
                        {
                            _tSDRejectionRate.Month = dr["Month"].ToString();


                            _tSDRejectionRate.TotalCount = Convert.ToInt32(dr["TotalCount"].ToString());
                            _tSDRejectionRate.Target = Convert.ToInt32(dr["Target"].ToString());
                            _tSDRejectionRate.RejectedCount = Convert.ToInt32(dr["RejectedCount"].ToString());
                            //_tSDRejectionRate.RejectedCount = 2;
                            double percentageCompleted = _tSDRejectionRate.TotalCount > 0
                                ? (_tSDRejectionRate.RejectedCount / (double)_tSDRejectionRate.TotalCount) * 100
                                : 0;
                            int roundedPercentage = (int)Math.Round(percentageCompleted, MidpointRounding.AwayFromZero);
                            _tSDRejectionRate.RejectionRate = roundedPercentage;


                            tSDRejectionRateModelList.Add(_tSDRejectionRate);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return tSDRejectionRateModelList;
        }

        public List<ServiceQualityTrendModel> GetServiceQualityTrendGraphData(string pastYear, string currentYear)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
                new SqlParameter("@FYStartYear", SqlDbType.VarChar) { Value = pastYear }, // Ensure this matches the stored procedure
                new SqlParameter("@FYEndYear", SqlDbType.VarChar) { Value = currentYear }, // Ensure this matches the stored procedure

            };

            List<ServiceQualityTrendModel> tSDRejectionRateModelList = new List<ServiceQualityTrendModel>();
            var dt = objDb.ExecuteReader("[KPI_SP_Service_qulity_trend]", lstparam);

            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        ServiceQualityTrendModel _tSDRejectionRate = new ServiceQualityTrendModel();

                        if (dr != null)
                        {

                            _tSDRejectionRate.Month = dr["Month"].ToString();


                            _tSDRejectionRate.TotalCount = dr["TotalCount"] != DBNull.Value ? Convert.ToInt32(dr["TotalCount"]) : 0;
                            _tSDRejectionRate.ClosedCount = dr["ClosedCount"] != DBNull.Value ? Convert.ToInt32(dr["ClosedCount"]) : 0;
                            _tSDRejectionRate.ReopenedCount = dr["ReopenedCount"] != DBNull.Value ? Convert.ToInt32(dr["ReopenedCount"]) : 0;
                            _tSDRejectionRate.Target = dr["Target"] != DBNull.Value ? Convert.ToInt32(dr["Target"]) : 0;

                            //double percentageCompleted = _tSDRejectionRate.TotalCount > 0
                            //  ? (_tSDRejectionRate.ClosedCount / (double)_tSDRejectionRate.TotalCount) * 100
                            //  : 0;

                            double total = _tSDRejectionRate.ClosedCount + _tSDRejectionRate.ReopenedCount;

                            double percentageCompleted = _tSDRejectionRate.TotalCount > 0
                             ? (_tSDRejectionRate.ReopenedCount / (double)total) * 100
                             : 0;

                            percentageCompleted = _tSDRejectionRate.TotalCount > 0
                             ? 100 - percentageCompleted
                             : 0;

                            int roundedPercentage = (int)Math.Round(percentageCompleted, MidpointRounding.AwayFromZero);
                            _tSDRejectionRate.MonthlyPerforamce = roundedPercentage;


                            tSDRejectionRateModelList.Add(_tSDRejectionRate);

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return tSDRejectionRateModelList;
        }


        public List<DepartmentWiseModel> GetDepartmentWiseGraphData(string pastYear, string currentYear)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
                new SqlParameter("@FYStartYear", SqlDbType.VarChar) { Value = pastYear }, // Ensure this matches the stored procedure
                new SqlParameter("@FYEndYear", SqlDbType.VarChar) { Value = currentYear }, // Ensure this matches the stored procedure

            };

            List<DepartmentWiseModel> DepartmentWiseModelList = new List<DepartmentWiseModel>();
            var dt = objDb.ExecuteReader("[KPI_SP_Department_Wise_trend]", lstparam);

            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        DepartmentWiseModel _DepartmentWiseModel = new DepartmentWiseModel();

                        if (dr != null)
                        {

                            _DepartmentWiseModel.Department = dr["Department"].ToString();
                            _DepartmentWiseModel.TotalCount = dr["TotalCount"] != DBNull.Value ? Convert.ToInt32(dr["TotalCount"]) : 0;
                            
                            DepartmentWiseModelList.Add(_DepartmentWiseModel);

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return DepartmentWiseModelList;
        } 
        public List<WTGModelWiseModel> GetWTGModelWiseGraphData(string pastYear, string currentYear)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
                new SqlParameter("@FYStartYear", SqlDbType.VarChar) { Value = pastYear }, // Ensure this matches the stored procedure
                new SqlParameter("@FYEndYear", SqlDbType.VarChar) { Value = currentYear }, // Ensure this matches the stored procedure

            };

            List<WTGModelWiseModel> WTGModelWiseModelList = new List<WTGModelWiseModel>();
            var dt = objDb.ExecuteReader("[KPI_SP_WTGModel_Wise_trend]", lstparam);

            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        WTGModelWiseModel _WTGModelWiseModel = new WTGModelWiseModel();

                        if (dr != null)
                        {

                            _WTGModelWiseModel.WTGModel = dr["WTGModel"].ToString();
                            _WTGModelWiseModel.TotalCount = dr["TotalCount"] != DBNull.Value ? Convert.ToInt32(dr["TotalCount"]) : 0;
                            
                            WTGModelWiseModelList.Add(_WTGModelWiseModel);

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return WTGModelWiseModelList;
        }

        public List<CallsTypeWiseModel> GetCallsTypeWiseGraphData(string pastYear, string currentYear)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
                new SqlParameter("@FYStartYear", SqlDbType.VarChar) { Value = pastYear }, // Ensure this matches the stored procedure
                new SqlParameter("@FYEndYear", SqlDbType.VarChar) { Value = currentYear }, // Ensure this matches the stored procedure

            };

            List<CallsTypeWiseModel> CallsTypeWiseModelList = new List<CallsTypeWiseModel>();
            var dt = objDb.ExecuteReader("[KPI_SP_Calls_Type_trend]", lstparam);

            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        CallsTypeWiseModel _CallsTypeWiseModel = new CallsTypeWiseModel();

                        if (dr != null)
                        {

                            _CallsTypeWiseModel.Month = dr["Month"].ToString();

                            _CallsTypeWiseModel.TotalCount = dr["TotalCount"] != DBNull.Value ? Convert.ToInt32(dr["TotalCount"]) : 0;
                            _CallsTypeWiseModel.L1Count = dr["L1Count"] != DBNull.Value ? Convert.ToInt32(dr["L1Count"]) : 0;
                            _CallsTypeWiseModel.L2Count = dr["L2Count"] != DBNull.Value ? Convert.ToInt32(dr["L2Count"]) : 0;
                            _CallsTypeWiseModel.L3Count = dr["L3Count"] != DBNull.Value ? Convert.ToInt32(dr["L3Count"]) : 0;
                            _CallsTypeWiseModel.L4Count = dr["L4Count"] != DBNull.Value ? Convert.ToInt32(dr["L4Count"]) : 0;
                            _CallsTypeWiseModel.L5Count = dr["L5Count"] != DBNull.Value ? Convert.ToInt32(dr["L5Count"]) : 0;
                          
                            CallsTypeWiseModelList.Add(_CallsTypeWiseModel);

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return CallsTypeWiseModelList;
        }

        public KPISummaryModel GetSummaryKPIData(string pastYear, string currentYear, string monthKey)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>
            {
                new SqlParameter("@FYStartYear", SqlDbType.VarChar) { Value = pastYear },
                new SqlParameter("@FYEndYear", SqlDbType.VarChar) { Value = currentYear },
                new SqlParameter("@MonthKey", SqlDbType.VarChar) { Value = monthKey },
            };

            KPISummaryModel kPISummaryModel = new KPISummaryModel();
            var dt = objDb.ExecuteReader("[TSD_GET_KPIDATAFOR_KPI_SUMMARY]", lstparam);

            try
            {
                if (dt.Rows.Count > 0)
                {
                    var dr = dt.Rows[0];

                    kPISummaryModel.sLA_AdherenceTarget = dr["sLA_AdherenceTarget"] != DBNull.Value ? Convert.ToInt32(dr["sLA_AdherenceTarget"]) : 0;
                    kPISummaryModel.sLA_AdherenceActualMonth = dr["sLA_AdherenceActualMonth"] != DBNull.Value ? Convert.ToInt32(dr["sLA_AdherenceActualMonth"]) : 0;
                    kPISummaryModel.sLA_AdherenceActualYTD = dr["sLA_AdherenceActualYTD"] != DBNull.Value ? Convert.ToInt32(dr["sLA_AdherenceActualYTD"]) : 0;   
                    kPISummaryModel.sLA_AdherenceComment = dr["sLA_AdherenceComment"].ToString();
                    kPISummaryModel.serviceQualityActualMonth = dr["serviceQualityActualMonth"] != DBNull.Value ? Convert.ToInt32(dr["serviceQualityActualMonth"]) : 0;
                    kPISummaryModel.serviceQualityActualYTD = dr["serviceQualityActualYTD"] != DBNull.Value ? Convert.ToInt32(dr["serviceQualityActualYTD"]) : 0;
                    kPISummaryModel.serviceQualityComment = dr["serviceQualityComment"].ToString();
                    kPISummaryModel.tSDRejectionActualMonth = dr["tSDRejectionActualMonth"] != DBNull.Value ? Convert.ToInt32(dr["tSDRejectionActualMonth"]) : 0;
                    kPISummaryModel.tSDRejectionActualYTD = dr["tSDRejectionActualYTD"] != DBNull.Value ? Convert.ToInt32(dr["tSDRejectionActualYTD"]) : 0;
                    kPISummaryModel.tSDRejectionComment = dr["tSDRejectionComment"].ToString();
                    kPISummaryModel.serviceQualityTarget = dr["serviceQualityTarget"] != DBNull.Value ? Convert.ToInt32(dr["serviceQualityTarget"]) : 0;
                    kPISummaryModel.tSDRejectionTarget = dr["tSDRejectionTarget"] != DBNull.Value ? Convert.ToInt32(dr["tSDRejectionTarget"]) : 0;



                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return kPISummaryModel;
        }
        public bool SaveKPIComment(int row, string comment, string monthKey)
        {
            try
            {
                List<SqlParameter> lstparam = new List<SqlParameter>
            {
                new SqlParameter("@RowId", SqlDbType.Int) { Value = row },
                new SqlParameter("@Comment", SqlDbType.VarChar) { Value = comment },
                new SqlParameter("@MonthKey", SqlDbType.VarChar) { Value = monthKey }
            };

                int affectedRows = objDb.ExecuteNonQuery("[TSD_SAVE_KPI_SUMMARY_COMMENT]", lstparam);
                return affectedRows > 0;
            }
            catch (Exception)
            {
                // Optionally log exception
                return false;
            }

        }



        public string GetCallTypeOnRequestType(string RequestType)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
                new SqlParameter { ParameterName = "@RequestType", SqlDbType = SqlDbType.VarChar, Value = RequestType }
            };

            string CallType = "";
            var dt = objDb.ExecuteReader("[USP_GetCallTypeOnRequestType]", lstparam);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                CallType = dr.Table.Columns.Contains("CallType") ? dr["CallType"].ToString() : CallType;
            }
            return CallType;
        }


        public string GetTypeL5(string requestType)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
                new SqlParameter { ParameterName = "@RequestType", SqlDbType = SqlDbType.NVarChar, Value = requestType },
            };

            var dt = objDb.ExecuteReader("[USP_Get_TYPE_L5]", lstparam);
            string lstType = string.Empty;

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    if (dr.Table.Columns.Contains("Type"))
                    {
                        lstType += dr["Type"].ToString(); // Append with comma
                    }
                }

                
            }

            return lstType;
        }
        public string GetRatingL5(string requestType)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
                new SqlParameter { ParameterName = "@RequestType", SqlDbType = SqlDbType.NVarChar, Value = requestType },
            };

            var dt = objDb.ExecuteReader("[USP_Get_RATING_L5]", lstparam);
            string lstRating = string.Empty;

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    if (dr.Table.Columns.Contains("Rating"))
                    {
                        lstRating += dr["Rating"].ToString(); // Append with comma
                    }
                }


            }

            return lstRating;
        }

        public ClsResponse RevokeRequest(long ticketId, string revokedBy, string remark)
        {
            ClsResponse clsResponse = new ClsResponse();
            try
            {
                List<SqlParameter> lstparam = new List<SqlParameter>()
                {
                    new SqlParameter { ParameterName = "@TicketId",   SqlDbType = SqlDbType.BigInt,    Value = ticketId },
                    new SqlParameter { ParameterName = "@RevokedBy",  SqlDbType = SqlDbType.VarChar, Size = 100,  Value = revokedBy ?? "" },
                    new SqlParameter { ParameterName = "@Remark",     SqlDbType = SqlDbType.VarChar, Size = 500,  Value = remark ?? "" }
                };

                clsResponse.Id = objDb.ExecuteScalar("[dbo].[SP_RevokeRequest]", lstparam);
                if (clsResponse.Id > 0)
                {
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "Request revoked successfully!";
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
                clsResponse.Msg = "Something went wrong! " + e.Message;
            }
            return clsResponse;
        }

        public ClsResponse UpdateRequestPriority(long ticketId, int priorityId, string domainId)
        {
            ClsResponse clsResponse = new ClsResponse();

            try
            {
                // Check High Priority Count
                List<SqlParameter> countParam = new List<SqlParameter>()
        {
            new SqlParameter
            {
                ParameterName = "@TicketId",
                SqlDbType = SqlDbType.BigInt,
                Value = ticketId
            }
        };

                int highPriorityCount = Convert.ToInt32(
                    objDb.ExecuteScalar("[dbo].[SP_GetHighPriorityRequestCount]", countParam));

                // If trying to set High Priority
                if (priorityId == 1 && highPriorityCount >= 3)
                {
                    clsResponse.IsSuccess = false;
                    clsResponse.Id = -1;
                    clsResponse.Msg = "Maximum 3 High Priority requests are allowed.";
                    return clsResponse;
                }

                List<SqlParameter> lstparam = new List<SqlParameter>()
        {
            new SqlParameter
            {
                ParameterName = "@TicketId",
                SqlDbType = SqlDbType.BigInt,
                Value = ticketId
            },
            new SqlParameter
            {
                ParameterName = "@PriorityId",
                SqlDbType = SqlDbType.Int,
                Value = priorityId
            },
            new SqlParameter
            {
                ParameterName = "@ModifiedBy",
                SqlDbType = SqlDbType.VarChar,
                Value = domainId
            }
        };

                clsResponse.Id = objDb.ExecuteScalar("[dbo].[SP_UpdateRequestPriority]", lstparam);

                if (Convert.ToInt32(clsResponse.Id) > 0)
                {
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "Priority updated successfully!";
                }
                else if (Convert.ToInt32(clsResponse.Id) == -1)
                {
                    clsResponse.IsSuccess = false;
                    clsResponse.Msg = "Maximum 3 High Priority requests are already active.";
                }
                else
                {
                    clsResponse.IsSuccess = false;
                    clsResponse.Msg = "Something went wrong!";
                }
            }
            catch (Exception ex)
            {
                clsResponse.IsSuccess = false;
                clsResponse.Msg = ex.Message;
            }

            return clsResponse;
        }

    } //Close of class

} //close of namespace