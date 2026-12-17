using TSD.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace TSD.DAL
{
    public class UserDAL
    {
        DBConnection objDb = null;
        public UserDAL()
        {
            objDb = new DBConnection();
        }

        public UserInfo GetLoggedUserInfo(string DomainId)
        {
            UserInfo usr = new UserInfo();
            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@DomainId", SqlDbType=SqlDbType.NVarChar, Value=DomainId }
            };
            var dt = objDb.ExecuteReader("[Usp_Get_TSD_getuserInfo]", lstparam);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                usr.DomainID = dr["DomainId"].ToString();
                usr.Name = dr["EmpName"].ToString();
                usr.EmailId = dr["EmailId"].ToString();
                usr.EmpCode = dr["EmpCode"].ToString();
                usr.Department = dr["Department"].ToString();
                usr.Telephone = dr["Contact"].ToString();
               // usr.Department = dr["DeptName"].ToString();
                usr.RoleId = Convert.ToInt32(dr["RoleId"]);
            }
            return usr;
        }
    }
}