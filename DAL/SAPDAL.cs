using TSD.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace TSD.DAL
{
    public class SAPDAL
    {
        SAPDBConnection objDb = null;
        public SAPDAL()
        {
            objDb = new SAPDBConnection();
        }

        // Getting reporting manager details using Employee name
        public DataTable GetReportingManagerDetails(string EmployeeName)
        {
            SAPDBConnection _DBConnection = new SAPDBConnection();
            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@EmployeeName", SqlDbType=SqlDbType.VarChar, Value = EmployeeName ?? "" }
            };
            DataTable dt = _DBConnection.ExecuteReader("[USP_TSD_GET_EmployeeDetails]", lstparam);
            return dt;
        }

    }//Close of class

}//close of namespace