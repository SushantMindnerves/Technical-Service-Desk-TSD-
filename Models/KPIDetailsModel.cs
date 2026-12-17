using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;

namespace TSD.Models
{
    public class KPIDetailsModel
    {
        public List<SLA_AdherenceModel> sLA_AdherenceModel { get; set; }
        public List<SLA_AdherenceModel_CallType> sLA_AdherenceModel_CallType { get; set; }
        public List<ServiceQualityTrendModel> serviceQualityTrendModel { get; set; }
        public List<TSDRejectionRate> TSDRejectionRate { get; set; }
        public List<DepartmentWiseModel> departmentWises { get; set; }
        public List<WTGModelWiseModel> wTGModelWises { get; set; }
        public List<CallsTypeWiseModel> callsTypeWises { get; set; }
        public List<SLA_AdherenceModelPie> adherenceModelPies { get; set; }

    }

    public class SLA_AdherenceModel
    {
        public string Month { get; set; }   
        public int TotalCount { get; set; }
        public int SLAMeetsTickets { get; set; }
        public int SLANotMeetsTickets { get; set; }
        public int SLATrend { get; set; }
        public int Target { get; set; }
        public int OpenRequests { get; set; }
        public int OpenRequestsSLANotMeet { get; set; }
        public int MonthlyPerforamce { get; set; }

    }

    public class SLA_AdherenceModel_CallType
    {
        public string Month { get; set; }

        public string CallType { get; set; }
        public int TotalCount { get; set; }
        public int SLAMeetsTickets { get; set; }
        public int SLANotMeetsTickets { get; set; }
        public int SLATrend { get; set; }
        public int Target { get; set; }
        public int OpenRequests { get; set; }
        public int OpenRequestsSLANotMeet { get; set; }
        public int MonthlyPerforamce { get; set; }

    }

    public class ServiceQualityTrendModel
    {
        public string Month { get; set; }
        public int TotalCount { get; set; }
        public int ClosedCount { get; set; }
        public int ReopenedCount { get; set; }
        public int Target { get; set; }
        public int MonthlyPerforamce { get; set; }


    }

    public class TSDRejectionRate
    {


        public string Month { get; set; }
        public int TotalCount { get; set; }
        public int RejectedCount { get; set; }
        public int Target { get; set; }
        public int RejectionRate { get; set; }


    }
    
    public class FinancialYearModel
    {


        public string startYear { get; set; }
        public string endYear { get; set; }
        public string FinancialYear { get; set; }
      

    }
    
    public class DepartmentWiseModel
    {


        public string Department { get; set; }
        public int TotalCount { get; set; }
 
      

    } 
    
    public class WTGModelWiseModel
    {


        public string WTGModel { get; set; }
        public int TotalCount { get; set; }
 
      

    }

    public class CallsTypeWiseModel
    {
        public string Month { get; set; }
        public int TotalCount { get; set; }
        public int L1Count { get; set; }
        public int L2Count { get; set; }
        public int L3Count { get; set; }
        public int L4Count { get; set; }
        public int L5Count { get; set; }
        


    }

    public class KPISummaryModel
    {
        public int sLA_AdherenceTarget { get; set; }
        public int sLA_AdherenceActualMonth { get; set; }
        public int sLA_AdherenceActualYTD{ get; set; }   
        public string sLA_AdherenceComment { get; set; }   
        public int serviceQualityActualMonth { get; set; }
        public int serviceQualityActualYTD { get; set; }  
        public string serviceQualityComment { get; set; }
        public int serviceQualityTarget { get; set; }
        public int tSDRejectionActualMonth { get; set; }
        public int tSDRejectionActualYTD { get; set; }
        public int tSDRejectionTarget { get; set; }
        public string tSDRejectionComment { get; set; }
        

    }
    public class SLA_AdherenceModelPie
    {
        
        public int OpenRequests { get; set; }
        public int OpenRequestsSLANotMeet { get; set; }


    }
}