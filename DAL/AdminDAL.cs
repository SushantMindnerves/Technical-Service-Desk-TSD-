using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using TSD.Models;
using TSD.Util;

namespace TSD.DAL
{
    public class AdminDAL
    {
        DBConnection objDb = null;
        public AdminDAL()
        {
            objDb = new DBConnection();
        }
        public CountModel GetAdminCount()
        {
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
            };

            CountModel countModel = new CountModel();
            var dt = objDb.ExecuteReader("[USP_Get_AdminCount]", lstparam);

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

                }
            }
            return countModel;
        }


        public CountModel GetAdminCountForL5()
        {
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
            };

            CountModel countModel = new CountModel();
            var dt = objDb.ExecuteReader("[USP_Get_AdminCountforL5]", lstparam);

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

                }
            }
            return countModel;
        }


        public List<RequestTicketModel> GetAdminRequests(int Status)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@Status", SqlDbType=SqlDbType.Int, Value=Status }
                };
            List<RequestTicketModel> lstTicketModels = new List<RequestTicketModel>();
            try
            {
                var dt = objDb.ExecuteReader("[USP_GET_ADMIN_REQUEST]", lstparam);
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


        public List<RequestTicketModel> GetAdminRequestsForL5(int Status)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@Status", SqlDbType=SqlDbType.Int, Value=Status }
                };
            List<RequestTicketModel> lstTicketModels = new List<RequestTicketModel>();
            try
            {
                var dt = objDb.ExecuteReader("[USP_GET_ADMIN_REQUESTForL5]", lstparam);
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
            requestTicketModel.AssigneeEmail = dr.Table.Columns.Contains("AssigneeEmail") ? dr["AssigneeEmail"].ToString() : null;

            requestTicketModel.HOD = dr.Table.Columns.Contains("HOD") ? dr["HOD"].ToString() : null;
            requestTicketModel.HOS = dr.Table.Columns.Contains("HOS") ? dr["HOS"].ToString() : null;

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
            requestTicketModel.SiteNo = dr.Table.Columns.Contains("SiteNo") ? dr["SiteNo"].ToString() : null;
            requestTicketModel.SiteName = dr.Table.Columns.Contains("SiteName") ? dr["SiteName"].ToString() : null;
            requestTicketModel.SiteLocation = dr.Table.Columns.Contains("SiteLocation") ? dr["SiteLocation"].ToString() : null;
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

        public AssigneeMaster GetAssigneeMaster(AssigneeModel assigneeModel)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@RequestType", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.RequestType },
                new SqlParameter { ParameterName="@Category", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.Category },
                new SqlParameter { ParameterName="@AssemblyMain", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.AssemblyMain },
                new SqlParameter { ParameterName="@SubAssembly", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.SubAssembly },
                new SqlParameter { ParameterName="@WTGModel", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.WTGModel },
            };

            AssigneeMaster assigneeMaster = new AssigneeMaster();
            var dt = objDb.ExecuteReader("[USP_Get_TSD_NODE]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    assigneeMaster = Utility.MapToEntity<AssigneeMaster>(Utility.ToDictionary(dr));
                }
            }

            return assigneeMaster;
        }


        public AssigneeMaster GetAssigneeMasterL5(AssigneeModel assigneeModel)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@RequestType", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.RequestType },
                new SqlParameter { ParameterName="@WTGModel", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.WTGModelL5 },
                new SqlParameter { ParameterName="@HubHeight", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.HubHeight },
                new SqlParameter { ParameterName="@WTGCertificate", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.WTGCertificate },
                new SqlParameter { ParameterName="@Flex5Model", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.Flex5Model },
                new SqlParameter { ParameterName="@LoadCondition", SqlDbType=SqlDbType.NVarChar, Value=assigneeModel.LoadCondition },
            };

            AssigneeMaster assigneeMaster = new AssigneeMaster();
            var dt = objDb.ExecuteReader("[USP_Get_TSD_NODEL5]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    assigneeMaster = Utility.MapToEntity<AssigneeMaster>(Utility.ToDictionary(dr));
                }
            }

            return assigneeMaster;
        }
        public List<HOD_HOSMaster> GetAllHOD_HOS()
        {
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
            };

            List<HOD_HOSMaster> hOD_HOSMasters = new List<HOD_HOSMaster>();
            var dt = objDb.ExecuteReader("[USP_Get_HOD_HOS]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    hOD_HOSMasters.Add(Utility.MapToEntity<HOD_HOSMaster>(Utility.ToDictionary(dr)));
                }
            }
            return hOD_HOSMasters;
        }

        public HOD_HOSMaster GetHOD_HOS_ID(string DomainId)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
                 new SqlParameter { ParameterName="@DomainId", SqlDbType=SqlDbType.NVarChar, Value=DomainId },
                  };

            HOD_HOSMaster hOD_HOSMasters = new HOD_HOSMaster();
            var dt = objDb.ExecuteReader("[USP_Get_HOD_HOS_BY_ID]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    hOD_HOSMasters = Utility.MapToEntity<HOD_HOSMaster>(Utility.ToDictionary(dr));
                }
            }
            return hOD_HOSMasters;
        }

        public ClsResponse HOD_HOS_Update(HOD_HOSMaster hOD_HOSMaster)
        {
            ClsResponse clsResponse = new ClsResponse();
            try
            {
                List<SqlParameter> lstparam = new List<SqlParameter>() {
                    new SqlParameter { ParameterName="@ID", SqlDbType=SqlDbType.NVarChar, Value=hOD_HOSMaster.id},
                    new SqlParameter { ParameterName="@SMEName", SqlDbType=SqlDbType.NVarChar, Value=hOD_HOSMaster.SMEName },
                    new SqlParameter { ParameterName="@SMEDomainId", SqlDbType=SqlDbType.NVarChar, Value= hOD_HOSMaster.SMEDomainId },
                    new SqlParameter { ParameterName="@HODName", SqlDbType=SqlDbType.NVarChar, Value= hOD_HOSMaster.HODName ?? "" },
                    new SqlParameter { ParameterName="@HODDomainId", SqlDbType=SqlDbType.NVarChar, Value= hOD_HOSMaster.HODDomainId ?? "" },
                    new SqlParameter { ParameterName="@HOSName", SqlDbType=SqlDbType.NVarChar, Value= hOD_HOSMaster.HOSName ?? ""},
                    new SqlParameter { ParameterName="@HOSDomainId", SqlDbType=SqlDbType.NVarChar, Value= hOD_HOSMaster.HOSDomainId ?? ""   },
                    new SqlParameter { ParameterName="@Department", SqlDbType=SqlDbType.NVarChar, Value= hOD_HOSMaster.Department ?? ""  }
                };

                clsResponse.Id = objDb.ExecuteScalar("[USP_INS_HOD_HOS]", lstparam);

                if (clsResponse.Id > 0)
                {
                    clsResponse.IsSuccess = true;
                    if (hOD_HOSMaster.id > 0)
                    {
                        clsResponse.Msg = "HOD - HOS updated Successfully!";
                    }
                    else
                    {
                        clsResponse.Msg = "HOD - HOS Submited Successfully!";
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

        public ClsResponse DeleteHOD_HOS(long id)
        {
            ClsResponse clsResponse = new ClsResponse();
            try
            {
                List<SqlParameter> Input = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@Id", SqlDbType = SqlDbType.BigInt, Value= id }

            };
                clsResponse.Id = objDb.ExecuteNonQuery("[USP_Del_HOD_HOS_ID]", Input);

                if (clsResponse.Id > 0)
                {
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "Deleted Successfully!";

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
        
        public ClsResponse SubmitCallL1Master(AssigneeMaster _assigneeMaster)
        {
            ClsResponse clsResponse = new ClsResponse();
            try
            {
                List<SqlParameter> lstparam = new List<SqlParameter>() {
                    new SqlParameter(){ ParameterName="@AssigneeId", SqlDbType=SqlDbType.BigInt, Value=_assigneeMaster.AssigneeId},
                    new SqlParameter() {ParameterName = "@RequestType", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.RequestType ?? ""},
                    new SqlParameter() {ParameterName = "@Category", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Category ?? "" },
                    new SqlParameter() {ParameterName = "@AssemblyMain", SqlDbType = SqlDbType.VarChar, Value= _assigneeMaster.AssemblyMain ?? ""},
                    new SqlParameter() {ParameterName = "@SubAssembly", SqlDbType = SqlDbType.VarChar, Value= _assigneeMaster.SubAssembly ?? ""},
                    new SqlParameter() {ParameterName = "@WTGModel", SqlDbType = SqlDbType.VarChar, Value= _assigneeMaster.WTGModel ?? ""},
                    new SqlParameter() {ParameterName = "@CallType", SqlDbType = SqlDbType.VarChar, Value= _assigneeMaster.CallType ?? ""},
                    new SqlParameter() {ParameterName = "@Department", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Department ?? ""},
                    new SqlParameter() {ParameterName = "@SMEName", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.SMEName ?? ""},
                    new SqlParameter() {ParameterName = "@SMEDomainId", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.SMEDomainId ?? ""},
                    new SqlParameter() {ParameterName = "@SLADaysSME1", SqlDbType =SqlDbType.Int, Value= _assigneeMaster.SLADaysSME1 },
                    new SqlParameter() {ParameterName = "@ProposedSLA", SqlDbType =SqlDbType.Int, Value= _assigneeMaster.ProposedSLA },
                    new SqlParameter() {ParameterName = "@Reminder1", SqlDbType =SqlDbType.Int, Value= _assigneeMaster.Reminder1},
                    new SqlParameter() {ParameterName = "@Reminder2", SqlDbType =SqlDbType.Int, Value= _assigneeMaster.Reminder2},
                    new SqlParameter() {ParameterName = "@Escalation1", SqlDbType =SqlDbType.Int, Value= _assigneeMaster.Escalation1},
                    new SqlParameter() {ParameterName = "@Escalation2", SqlDbType =SqlDbType.Int, Value= _assigneeMaster.Escalation2}

                   };

                clsResponse.Id = objDb.ExecuteScalar("[SP_Create_L1Master]", lstparam);

                if (clsResponse.Id > 0)
                {
                    clsResponse.IsSuccess = true;
                    if (_assigneeMaster.AssigneeId > 0)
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

        public ClsResponse SubmitCallL2Master(AssigneeMaster _assigneeMaster)
        {
            ClsResponse clsResponse = new ClsResponse();
            try
            {
                List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter () { ParameterName="@AssigneeId", SqlDbType=SqlDbType.BigInt, Value=_assigneeMaster.AssigneeId},
                  new SqlParameter() {ParameterName = "@RequestType", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.RequestType ?? ""},
                    new SqlParameter() {ParameterName = "@Category", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Category ?? "" },
                    new SqlParameter() {ParameterName = "@AssemblyMain", SqlDbType = SqlDbType.VarChar, Value= _assigneeMaster.AssemblyMain ?? ""},
                    new SqlParameter() {ParameterName = "@SubAssembly", SqlDbType = SqlDbType.VarChar, Value= _assigneeMaster.SubAssembly ?? ""},
                    new SqlParameter() {ParameterName = "@WTGModel", SqlDbType = SqlDbType.VarChar, Value= _assigneeMaster.WTGModel ?? ""},
                    new SqlParameter() {ParameterName = "@CallType", SqlDbType = SqlDbType.VarChar, Value= _assigneeMaster.CallType ?? ""},
                    new SqlParameter() {ParameterName = "@Department", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Department ?? ""},

                    new SqlParameter() {ParameterName = "@SCMQAName", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.SCMQAName ?? ""},
                    new SqlParameter() {ParameterName = "@SCMDomainId", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.SCMDomainId ?? ""},
                    new SqlParameter() {ParameterName = "@SCMSLA", SqlDbType =SqlDbType.Int, Value= _assigneeMaster.SCMSLA },


                    new SqlParameter() {ParameterName = "@SMEName", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.SMEName ?? ""},
                    new SqlParameter() {ParameterName = "@SMEDomainId", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.SMEDomainId ?? ""},
                    new SqlParameter() {ParameterName = "@SLADaysSME1", SqlDbType =SqlDbType.Int, Value= _assigneeMaster.SLADaysSME1 },

                    new SqlParameter() {ParameterName = "@Approver2Name", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Approver2Name ?? ""},
                    new SqlParameter() {ParameterName = "@Approver2DomainId", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Approver2DomainId ?? ""},
                    new SqlParameter() {ParameterName = "@Approver2SLA", SqlDbType =SqlDbType.Int, Value= _assigneeMaster.Approver2SLA },

                    new SqlParameter() {ParameterName = "@Approver3Name", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Approver3Name ?? ""},
                    new SqlParameter() {ParameterName = "@Approver3DomainId", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Approver3DomainId ?? ""},
                    new SqlParameter() {ParameterName = "@Approver3SLA", SqlDbType =SqlDbType.Int, Value= _assigneeMaster.Approver3SLA },

                    new SqlParameter() {ParameterName = "@Approver4Name", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Approver4Name ?? ""},
                    new SqlParameter() {ParameterName = "@Approver4DomainId", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Approver4DomainId ?? ""},
                    new SqlParameter() {ParameterName = "@Approver4SLA", SqlDbType =SqlDbType.Int, Value= _assigneeMaster.Approver4SLA },


                    new SqlParameter() {ParameterName = "@SAPUserName", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.SAPUserName ?? ""},
                    new SqlParameter() {ParameterName = "@SAPUserDomainId", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.SAPUserDomainId ?? ""},
                    new SqlParameter() {ParameterName = "@SAPUserEmail", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.SAPUserEmail ?? ""},

                    new SqlParameter() {ParameterName = "@ProposedSLA", SqlDbType =SqlDbType.Int, Value= _assigneeMaster.ProposedSLA },

                   };

                clsResponse.Id = objDb.ExecuteScalar("[SP_Create_L2Master]", lstparam);

                if (clsResponse.Id > 0)
                {
                    clsResponse.IsSuccess = true;
                    if (_assigneeMaster.AssigneeId > 0)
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

        public ClsResponse SubmitCallL3Master(AssigneeMaster _assigneeMaster)
        {
            ClsResponse clsResponse = new ClsResponse();
            try
            {


                List<SqlParameter> lstparam = new List<SqlParameter>() {
                    new SqlParameter() { ParameterName="@AssigneeId", SqlDbType=SqlDbType.BigInt, Value=_assigneeMaster.AssigneeId},
                    new SqlParameter() {ParameterName = "@RequestType", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.RequestType ?? ""},
                    new SqlParameter() {ParameterName = "@Category", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Category ?? "" },
                    new SqlParameter() {ParameterName = "@AssemblyMain", SqlDbType = SqlDbType.VarChar, Value= _assigneeMaster.AssemblyMain ?? ""},
                    new SqlParameter() {ParameterName = "@SubAssembly", SqlDbType = SqlDbType.VarChar, Value= _assigneeMaster.SubAssembly ?? ""},
                    new SqlParameter() {ParameterName = "@WTGModel", SqlDbType = SqlDbType.VarChar, Value= _assigneeMaster.WTGModel ?? ""},
                    new SqlParameter() {ParameterName = "@CallType", SqlDbType = SqlDbType.VarChar, Value= _assigneeMaster.CallType ?? ""},
                    new SqlParameter() {ParameterName = "@Department", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Department ?? ""},

                    new SqlParameter() {ParameterName = "@SCMQAName", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.SCMQAName ?? ""},
                    new SqlParameter() {ParameterName = "@SCMDomainId", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.SCMDomainId ?? ""},
                    new SqlParameter() {ParameterName = "@SCMSLA", SqlDbType =SqlDbType.Int, Value= _assigneeMaster.SCMSLA },


                    new SqlParameter() {ParameterName = "@SMEName", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.SMEName ?? ""},
                    new SqlParameter() {ParameterName = "@SMEDomainId", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.SMEDomainId ?? ""},
                    new SqlParameter() {ParameterName = "@SLADaysSME1", SqlDbType =SqlDbType.Int, Value= _assigneeMaster.SLADaysSME1 },

                    new SqlParameter() {ParameterName = "@Approver2Name", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Approver2Name ?? ""},
                    new SqlParameter() {ParameterName = "@Approver2DomainId", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Approver2DomainId ?? ""},
                    new SqlParameter() {ParameterName = "@Approver2SLA", SqlDbType =SqlDbType.Int, Value= _assigneeMaster.Approver2SLA },

                    new SqlParameter() {ParameterName = "@Approver3Name", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Approver3Name ?? ""},
                    new SqlParameter() {ParameterName = "@Approver3DomainId", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Approver3DomainId ?? ""},
                    new SqlParameter() {ParameterName = "@Approver3SLA", SqlDbType =SqlDbType.Int, Value= _assigneeMaster.Approver3SLA },

                    new SqlParameter() {ParameterName = "@Approver4Name", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Approver4Name ?? ""},
                    new SqlParameter() {ParameterName = "@Approver4DomainId", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Approver4DomainId ?? ""},
                    new SqlParameter() {ParameterName = "@Approver4SLA", SqlDbType =SqlDbType.Int, Value= _assigneeMaster.Approver4SLA },

                    new SqlParameter() {ParameterName = "@Approver5Name", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Approver5Name ?? ""},
                    new SqlParameter() {ParameterName = "@Approver5DomainId", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Approver5DomainId ?? ""},
                    new SqlParameter() {ParameterName = "@Approver5SLA", SqlDbType =SqlDbType.Int, Value= _assigneeMaster.Approver5SLA },

                    new SqlParameter() {ParameterName = "@Approver6Name", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Approver6Name ?? ""},
                    new SqlParameter() {ParameterName = "@Approver6DomainId", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Approver6DomainId ?? ""},
                    new SqlParameter() {ParameterName = "@Approver6SLA", SqlDbType =SqlDbType.Int, Value= _assigneeMaster.Approver6SLA },

                    new SqlParameter() {ParameterName = "@SAPUserName", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.SAPUserName ?? ""},
                    new SqlParameter() {ParameterName = "@SAPUserDomainId", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.SAPUserDomainId ?? ""},
                    new SqlParameter() {ParameterName = "@SAPUserEmail", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.SAPUserEmail ?? ""},

                    new SqlParameter() {ParameterName = "@ProposedSLA", SqlDbType =SqlDbType.Int, Value= _assigneeMaster.ProposedSLA },

                   };


                clsResponse.Id = objDb.ExecuteScalar("[SP_Create_L3Master]", lstparam);

                if (clsResponse.Id > 0)
                {
                    clsResponse.IsSuccess = true;
                    if (_assigneeMaster.AssigneeId > 0)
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

        public ClsResponse SubmitCallL4Master(AssigneeMaster _assigneeMaster)
        {
            ClsResponse clsResponse = new ClsResponse();
            try
            {
                List<SqlParameter> lstparam = new List<SqlParameter>() {
                    new SqlParameter() { ParameterName="@AssigneeId", SqlDbType=SqlDbType.BigInt, Value=_assigneeMaster.AssigneeId},
                    new SqlParameter() {ParameterName = "@RequestType", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.RequestType ?? ""},
                    new SqlParameter() {ParameterName = "@Category", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Category ?? "" },
                    new SqlParameter() {ParameterName = "@AssemblyMain", SqlDbType = SqlDbType.VarChar, Value= _assigneeMaster.AssemblyMain ?? ""},
                    new SqlParameter() {ParameterName = "@SubAssembly", SqlDbType = SqlDbType.VarChar, Value= _assigneeMaster.SubAssembly ?? ""},
                    new SqlParameter() {ParameterName = "@WTGModel", SqlDbType = SqlDbType.VarChar, Value= _assigneeMaster.WTGModel ?? ""},
                    new SqlParameter() {ParameterName = "@CallType", SqlDbType = SqlDbType.VarChar, Value= _assigneeMaster.CallType ?? ""},
                    new SqlParameter() {ParameterName = "@Department", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Department ?? ""},

                    new SqlParameter() {ParameterName = "@SCMQAName", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.SCMQAName ?? ""},
                    new SqlParameter() {ParameterName = "@SCMDomainId", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.SCMDomainId ?? ""},
                    new SqlParameter() {ParameterName = "@SCMSLA", SqlDbType =SqlDbType.Int, Value= _assigneeMaster.SCMSLA },

                    new SqlParameter() {ParameterName = "@Approver2Name", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Approver2Name ?? ""},
                    new SqlParameter() {ParameterName = "@Approver2DomainId", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Approver2DomainId ?? ""},
                    new SqlParameter() {ParameterName = "@Approver2SLA", SqlDbType =SqlDbType.Int, Value= _assigneeMaster.Approver2SLA },

                    new SqlParameter() {ParameterName = "@Approver3Name", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Approver3Name ?? ""},
                    new SqlParameter() {ParameterName = "@Approver3DomainId", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Approver3DomainId ?? ""},
                    new SqlParameter() {ParameterName = "@Approver3SLA", SqlDbType =SqlDbType.Int, Value= _assigneeMaster.Approver3SLA },

                    new SqlParameter() {ParameterName = "@Approver4Name", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Approver4Name ?? ""},
                    new SqlParameter() {ParameterName = "@Approver4DomainId", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Approver4DomainId ?? ""},
                    new SqlParameter() {ParameterName = "@Approver4SLA", SqlDbType =SqlDbType.Int, Value= _assigneeMaster.Approver4SLA },


                    new SqlParameter() {ParameterName = "@SMEName", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.SMEName ?? ""},
                    new SqlParameter() {ParameterName = "@SMEDomainId", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.SMEDomainId ?? ""},
                    new SqlParameter() {ParameterName = "@SLADaysSME1", SqlDbType =SqlDbType.Int, Value= _assigneeMaster.SLADaysSME1 },



                    new SqlParameter() {ParameterName = "@ProposedSLA", SqlDbType =SqlDbType.Int, Value= _assigneeMaster.ProposedSLA },

                   };

                clsResponse.Id = objDb.ExecuteScalar("[SP_Create_L4Master]", lstparam);

                if (clsResponse.Id > 0)
                {
                    clsResponse.IsSuccess = true;
                    if (_assigneeMaster.AssigneeId > 0)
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


        public ClsResponse SubmitCallL5Master(AssigneeMaster _assigneeMaster)
        {
            ClsResponse clsResponse = new ClsResponse();
            try
            {
                List<SqlParameter> lstparam = new List<SqlParameter>() {
                    new SqlParameter() { ParameterName="@AssigneeId", SqlDbType=SqlDbType.BigInt, Value=_assigneeMaster.AssigneeId},
                    new SqlParameter() {ParameterName = "@RequestType", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.RequestType ?? ""},
                    new SqlParameter() {ParameterName = "@Flex5Model", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Flex5Model ?? ""},
                    new SqlParameter() {ParameterName = "@WTGCertificate", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.WTGCertificate ?? "" },
                    new SqlParameter() {ParameterName = "@LoadCondition", SqlDbType = SqlDbType.VarChar, Value= _assigneeMaster.LoadCondition ?? ""},
                    new SqlParameter() {ParameterName = "@WTGLifetime", SqlDbType = SqlDbType.VarChar, Value= _assigneeMaster.WTGLifetime ?? ""},
                    new SqlParameter() {ParameterName = "@WTGModel", SqlDbType = SqlDbType.VarChar, Value= _assigneeMaster.WTGModel ?? ""},
                    new SqlParameter() {ParameterName = "@CallType", SqlDbType = SqlDbType.VarChar, Value= _assigneeMaster.CallType ?? ""},
                    new SqlParameter() {ParameterName = "@Department", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Department ?? ""},
                    new SqlParameter() {ParameterName = "@HubHeight", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.HubHeight ?? ""},
                    new SqlParameter() {ParameterName = "@SiteName", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.SiteName ?? ""},
                    new SqlParameter() {ParameterName = "@SiteNo", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.SiteNo ?? ""},
                    new SqlParameter() {ParameterName = "@CustomerName", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.CustomerName ?? ""},
                    new SqlParameter() {ParameterName = "@SiteLocation", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.SiteLocation ?? ""},

                    new SqlParameter() {ParameterName = "@SCMQAName", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.SCMQAName ?? ""},
                    new SqlParameter() {ParameterName = "@SCMDomainId", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.SCMDomainId ?? ""},
                    new SqlParameter() {ParameterName = "@SCMSLA", SqlDbType =SqlDbType.Int, Value= _assigneeMaster.SCMSLA },

                    new SqlParameter() {ParameterName = "@Approver2Name", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Approver2Name ?? ""},
                    new SqlParameter() {ParameterName = "@Approver2DomainId", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Approver2DomainId ?? ""},
                    new SqlParameter() {ParameterName = "@Approver2SLA", SqlDbType =SqlDbType.Int, Value= _assigneeMaster.Approver2SLA },

                    new SqlParameter() {ParameterName = "@Approver3Name", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Approver3Name ?? ""},
                    new SqlParameter() {ParameterName = "@Approver3DomainId", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Approver3DomainId ?? ""},
                    new SqlParameter() {ParameterName = "@Approver3SLA", SqlDbType =SqlDbType.Int, Value= _assigneeMaster.Approver3SLA },

                    new SqlParameter() {ParameterName = "@Approver4Name", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Approver4Name ?? ""},
                    new SqlParameter() {ParameterName = "@Approver4DomainId", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Approver4DomainId ?? ""},
                    new SqlParameter() {ParameterName = "@Approver4SLA", SqlDbType =SqlDbType.Int, Value= _assigneeMaster.Approver4SLA },
                  
                    new SqlParameter() {ParameterName = "@Approver5Name", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Approver5Name ?? ""},
                    new SqlParameter() {ParameterName = "@Approver5DomainId", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Approver5DomainId ?? ""},
                    new SqlParameter() {ParameterName = "@Approver5SLA", SqlDbType =SqlDbType.Int, Value= _assigneeMaster.Approver5SLA },
                  
                     new SqlParameter() {ParameterName = "@Approver6Name", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Approver6Name ?? ""},
                    new SqlParameter() {ParameterName = "@Approver6DomainId", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.Approver6DomainId ?? ""},
                    new SqlParameter() {ParameterName = "@Approver6SLA", SqlDbType =SqlDbType.Int, Value= _assigneeMaster.Approver6SLA },
                  


                    new SqlParameter() {ParameterName = "@SMEName", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.SMEName ?? ""},
                    new SqlParameter() {ParameterName = "@SMEDomainId", SqlDbType =SqlDbType.VarChar, Value= _assigneeMaster.SMEDomainId ?? ""},
                    new SqlParameter() {ParameterName = "@SLADaysSME1", SqlDbType =SqlDbType.Int, Value= _assigneeMaster.SLADaysSME1 },



                    new SqlParameter() {ParameterName = "@ProposedSLA", SqlDbType =SqlDbType.Int, Value= _assigneeMaster.ProposedSLA },

                   };

                clsResponse.Id = objDb.ExecuteScalar("[SP_Create_L5Master]", lstparam);

                if (clsResponse.Id > 0)
                {
                    clsResponse.IsSuccess = true;
                    if (_assigneeMaster.AssigneeId > 0)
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

        public ClsResponse DeleteMaster(long AssigneeId)
        {
            ClsResponse clsResponse = new ClsResponse();
            try
            {
                List<SqlParameter> Input = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@AssigneeId", SqlDbType = SqlDbType.BigInt, Value= AssigneeId }

            };
                clsResponse.Id = objDb.ExecuteNonQuery("[SP_Delete_Master]", Input);

                if (clsResponse.Id > 0)
                {
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "Deleted Successfully!";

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

        public List<DeputyAdmin> GetDeputyHistory()
        {
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
            };
            List<DeputyAdmin> lstDeputy = new List<DeputyAdmin>();
            var dt = objDb.ExecuteReader("[USP_Get_Deputy_History_Admin]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    DeputyAdmin deputy = new DeputyAdmin();
                    deputy.Id = dr.Table.Columns.Contains("Id") ? Convert.ToInt32(dr["Id"]) : 0;

                    deputy.UserDomainId = dr.Table.Columns.Contains("DomainId") ? dr["DomainId"].ToString() : null;
                    deputy.UserName = dr.Table.Columns.Contains("UserName") ? dr["UserName"].ToString() : null;
                    deputy.UserMail = dr.Table.Columns.Contains("UserEmail") ? dr["UserEmail"].ToString() : null;

                    deputy.DeputyName = dr.Table.Columns.Contains("DeputyName") ? dr["DeputyName"].ToString() : null;
                    deputy.DeputyDomainId = dr.Table.Columns.Contains("DeputyDomainId") ? dr["DeputyDomainId"].ToString() : null;
                    deputy.DeputyMail = dr.Table.Columns.Contains("DeputyMail") ? dr["DeputyMail"].ToString() : null;

                    deputy.FromDate = DateTime.Parse(dr.Table.Columns.Contains("FromDate") ? dr["FromDate"].ToString() : "").ToString("dd/MMM/yyyy");
                    deputy.ToDate = DateTime.Parse(dr.Table.Columns.Contains("ToDate") ? dr["ToDate"].ToString() : "").ToString("dd/MMM/yyyy");

                    lstDeputy.Add(deputy);
                }
            }
            return lstDeputy;
        }

        public DeputyAdmin GetDeputyById(long Id)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
              new SqlParameter { ParameterName="@Id", SqlDbType=SqlDbType.BigInt, Value=Id },
            };

            DeputyAdmin deputy = new DeputyAdmin();
            var dt = objDb.ExecuteReader("[USP_Get_Deputy_Admin_BY_ID]", lstparam);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    deputy.Id = dr.Table.Columns.Contains("Id") ? Convert.ToInt32(dr["Id"]) : 0;


                    deputy.UserDomainId = dr.Table.Columns.Contains("DomainId") ? dr["DomainId"].ToString() : null;
                    deputy.UserName = dr.Table.Columns.Contains("UserName") ? dr["UserName"].ToString() : null;
                    deputy.UserMail = dr.Table.Columns.Contains("UserEmail") ? dr["UserEmail"].ToString() : null;

                    deputy.DeputyName = dr.Table.Columns.Contains("DeputyName") ? dr["DeputyName"].ToString() : null;
                    deputy.DeputyDomainId = dr.Table.Columns.Contains("DeputyDomainId") ? dr["DeputyDomainId"].ToString() : null;
                    deputy.DeputyMail = dr.Table.Columns.Contains("DeputyMail") ? dr["DeputyMail"].ToString() : null;


                    deputy.FromDate = DateTime.Parse(dr.Table.Columns.Contains("FromDate") ? dr["FromDate"].ToString() : "").ToString("dd/MMM/yyyy");
                    deputy.ToDate = DateTime.Parse(dr.Table.Columns.Contains("ToDate") ? dr["ToDate"].ToString() : "").ToString("dd/MMM/yyyy");
                }
            }

            return deputy;
        }

        public ClsResponse InsertDeputy(DeputyAdmin requestDeputy)
        {
            ClsResponse clsResponse = new ClsResponse();
            try
            {
                List<SqlParameter> lstparam = new List<SqlParameter>() {
                        new SqlParameter { ParameterName="@Id", SqlDbType=SqlDbType.NVarChar, Value=requestDeputy.Id},
                        new SqlParameter { ParameterName="@DomainId", SqlDbType=SqlDbType.NVarChar, Value=requestDeputy.UserDomainId ?? ""},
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