using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using System.Web.Mvc;
using TSD.DAL;
using TSD.Models;
using TSD.Util;

namespace TSD.Controllers
{
    public class KPIChartController : Controller
    {
        ClsResponse objRes;
        TSDDAL tSDDAL;

        public KPIChartController()
        {
            tSDDAL = new TSDDAL();
            objRes = new ClsResponse();
        }
        // GET: KPIChart
        public ActionResult Index()
        {

            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            KPIDetailsModel kPIDetailsModel = new KPIDetailsModel();         

            List<FinancialYearModel> financialYears = GetFinancialYears();
            ViewBag.FinancialYear = financialYears;

            // Assuming FinancialYearModel has a property called "Year" that looks like "2023-2024"
            string financialYear = financialYears[financialYears.Count - 1].FinancialYear; // Or adjust as per your model

            var parts = financialYear.Split('-');
            if (parts.Length == 2)
            {
                string  stringpastYear = parts[0];
                string stringcurrentYear = parts[1];

                kPIDetailsModel.sLA_AdherenceModel = tSDDAL.GetSLA_Adhere_TrendGraphData(stringpastYear, stringcurrentYear);
                kPIDetailsModel.sLA_AdherenceModel_CallType = tSDDAL.GetSLA_Adhere_Trend_CallTypeGraphData(stringpastYear, stringcurrentYear);
                kPIDetailsModel.TSDRejectionRate = tSDDAL.GetTSDRejectionRateGraphData(stringpastYear, stringcurrentYear);
                kPIDetailsModel.serviceQualityTrendModel = tSDDAL.GetServiceQualityTrendGraphData(stringpastYear, stringcurrentYear);
                kPIDetailsModel.departmentWises = tSDDAL.GetDepartmentWiseGraphData(stringpastYear, stringcurrentYear);
                kPIDetailsModel.wTGModelWises = tSDDAL.GetWTGModelWiseGraphData(stringpastYear, stringcurrentYear);
                kPIDetailsModel.callsTypeWises = tSDDAL.GetCallsTypeWiseGraphData(stringpastYear, stringcurrentYear);
                kPIDetailsModel.adherenceModelPies = tSDDAL.GetSLA_Adhere_TrendPieGraphData(stringpastYear, stringcurrentYear);
            }

            return View(kPIDetailsModel);

        }
           

        public static List<FinancialYearModel> GetFinancialYears()
        {
            int currentYear = DateTime.Now.Year;
            int startYear = 2022;
            List<FinancialYearModel> listFinanceYear = new List<FinancialYearModel>();

            for (int year = startYear; year < currentYear; year++)
            {
                string financialYear = $"{year}-{year + 1}";
                listFinanceYear.Add(new FinancialYearModel() { FinancialYear = financialYear });
            }

            // Add the next financial year if the current date is after April 1st
            if (DateTime.Now.Month >= 4)
            {
                string nextFinancialYear = $"{currentYear}-{currentYear + 1}";
                listFinanceYear.Add(new FinancialYearModel() { FinancialYear = nextFinancialYear });
            }

            return listFinanceYear;
        }

        public ActionResult GetSLA_AdherenceYearWiseChartData(string financialYear)
        {
            Models.UserInfo _UserInfo = (Models.UserInfo)HttpContext.Session["__userDetails"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            Session["__userDetails"] = _UserInfo;

            int currentMonth = DateTime.Now.Month;
            int currentYear = DateTime.Now.Year;
            int startYear = currentYear;
            int endYear = currentYear;

            if (!string.IsNullOrEmpty(financialYear))
            {
                var parts = financialYear.Split('-');
                if (parts.Length == 2)
                {
                    int.TryParse(parts[0], out startYear);
                    int.TryParse(parts[1], out endYear);
                }
            }

            KPIDetailsModel kPIDetailsModel = new KPIDetailsModel();
            kPIDetailsModel.sLA_AdherenceModel = tSDDAL.GetSLA_Adhere_TrendGraphData(startYear.ToString(), endYear.ToString());

            return PartialView("_PartialSLA_Adherence", kPIDetailsModel.sLA_AdherenceModel);
        }

        public ActionResult GetSLA_Adherence_CallTypeYearWiseChartData(string financialYear)
        {
            Models.UserInfo _UserInfo = (Models.UserInfo)HttpContext.Session["__userDetails"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            Session["__userDetails"] = _UserInfo;

            int startYear = DateTime.Now.Year;
            int endYear = startYear;

            if (!string.IsNullOrEmpty(financialYear))
            {
                var parts = financialYear.Split('-');
                if (parts.Length == 2)
                {
                    int.TryParse(parts[0], out startYear);
                    int.TryParse(parts[1], out endYear);
                }
            }

            var data = tSDDAL.GetSLA_Adhere_Trend_CallTypeGraphData(startYear.ToString(), endYear.ToString());

            return PartialView("_PartialSLA_Adherence_CallType", data);
        }

        public ActionResult GetSLA_AdherencePieYearWiseChartData(string financialYear)
        {
            Models.UserInfo _UserInfo = (Models.UserInfo)HttpContext.Session["__userDetails"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            Session["__userDetails"] = _UserInfo;

            int currentMonth = DateTime.Now.Month;
            int currentYear = DateTime.Now.Year;
            int startYear = currentYear;
            int endYear = currentYear;

            if (!string.IsNullOrEmpty(financialYear))
            {
                var parts = financialYear.Split('-');
                if (parts.Length == 2)
                {
                    int.TryParse(parts[0], out startYear);
                    int.TryParse(parts[1], out endYear);
                }
            }

            KPIDetailsModel kPIDetailsModel = new KPIDetailsModel();
            kPIDetailsModel.adherenceModelPies = tSDDAL.GetSLA_Adhere_TrendPieGraphData(startYear.ToString(), endYear.ToString());

            return PartialView("_PartialOpenPieChart", kPIDetailsModel.adherenceModelPies);
        }
        public ActionResult GetTSDRejectionRateYearWiseChartData(string financialYear)
         {
            Models.UserInfo _UserInfo = (Models.UserInfo)HttpContext.Session["__userDetails"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            Session["__userDetails"] = _UserInfo;

            int currentMonth = DateTime.Now.Month;
            int currentYear = DateTime.Now.Year;
            int startYear = currentYear;
            int endYear = currentYear;

            if (!string.IsNullOrEmpty(financialYear))
            {
                var parts = financialYear.Split('-');
                if (parts.Length == 2)
                {
                    int.TryParse(parts[0], out startYear);
                    int.TryParse(parts[1], out endYear);
                }
            }

            KPIDetailsModel kPIDetailsModel = new KPIDetailsModel();
            kPIDetailsModel.TSDRejectionRate = tSDDAL.GetTSDRejectionRateGraphData(startYear.ToString(), endYear.ToString());

            return PartialView("_PartialTSDRejectionRate", kPIDetailsModel.TSDRejectionRate);
         
         }  
        
        public ActionResult GetServiceQualityTrendYearWiseChartData(string financialYear)
        {
            Models.UserInfo _UserInfo = (Models.UserInfo)HttpContext.Session["__userDetails"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            Session["__userDetails"] = _UserInfo;

            int currentMonth = DateTime.Now.Month;
            int currentYear = DateTime.Now.Year;
            int startYear = currentYear;
            int endYear = currentYear;

            if (!string.IsNullOrEmpty(financialYear))
            {
                var parts = financialYear.Split('-');
                if (parts.Length == 2)
                {
                    int.TryParse(parts[0], out startYear);
                    int.TryParse(parts[1], out endYear);
                }
            }

            KPIDetailsModel kPIDetailsModel = new KPIDetailsModel();

            kPIDetailsModel.serviceQualityTrendModel = tSDDAL.GetServiceQualityTrendGraphData(startYear.ToString(), endYear.ToString());

            return PartialView("_PartialServiceQualityTrend", kPIDetailsModel.serviceQualityTrendModel);
        }

        public ActionResult GetDepartmentWiseGraphData(string financialYear)
        {
            Models.UserInfo _UserInfo = (Models.UserInfo)HttpContext.Session["__userDetails"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            Session["__userDetails"] = _UserInfo;

            int currentMonth = DateTime.Now.Month;
            int currentYear = DateTime.Now.Year;
            int startYear = currentYear;
            int endYear = currentYear;

            if (!string.IsNullOrEmpty(financialYear))
            {
                var parts = financialYear.Split('-');
                if (parts.Length == 2)
                {
                    int.TryParse(parts[0], out startYear);
                    int.TryParse(parts[1], out endYear);
                }
            }

            KPIDetailsModel kPIDetailsModel = new KPIDetailsModel();

            kPIDetailsModel.departmentWises = tSDDAL.GetDepartmentWiseGraphData(startYear.ToString(), endYear.ToString());

            return PartialView("_PartialDepartmentWiseChart", kPIDetailsModel.departmentWises);
        }  
        
        public ActionResult GetWTGModelWiseGraphData(string financialYear)
        {
            Models.UserInfo _UserInfo = (Models.UserInfo)HttpContext.Session["__userDetails"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            Session["__userDetails"] = _UserInfo;

            int currentMonth = DateTime.Now.Month;
            int currentYear = DateTime.Now.Year;
            int startYear = currentYear;
            int endYear = currentYear;

            if (!string.IsNullOrEmpty(financialYear))
            {
                var parts = financialYear.Split('-');
                if (parts.Length == 2)
                {
                    int.TryParse(parts[0], out startYear);
                    int.TryParse(parts[1], out endYear);
                }
            }

            KPIDetailsModel kPIDetailsModel = new KPIDetailsModel();

            kPIDetailsModel.wTGModelWises = tSDDAL.GetWTGModelWiseGraphData(startYear.ToString(), endYear.ToString());

            return PartialView("_PartialWTGModelWiseChart", kPIDetailsModel.wTGModelWises);
        }

        public ActionResult GetCallsTypeWiseChartData(string financialYear)
        {
            Models.UserInfo _UserInfo = (Models.UserInfo)HttpContext.Session["__userDetails"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            Session["__userDetails"] = _UserInfo;

            int currentMonth = DateTime.Now.Month;
            int currentYear = DateTime.Now.Year;
            int startYear = currentYear;
            int endYear = currentYear;

            if (!string.IsNullOrEmpty(financialYear))
            {
                var parts = financialYear.Split('-');
                if (parts.Length == 2)
                {
                    int.TryParse(parts[0], out startYear);
                    int.TryParse(parts[1], out endYear);
                }
            }

            KPIDetailsModel kPIDetailsModel = new KPIDetailsModel();

            kPIDetailsModel.callsTypeWises = tSDDAL.GetCallsTypeWiseGraphData(startYear.ToString(), endYear.ToString());

            return PartialView("_PartialCallsType", kPIDetailsModel.callsTypeWises);
        }

        public JsonResult GetMonthsForFinancialYearForSummery(string financialYear)
        {
            var months = new List<SelectListItem>();
            var parts = financialYear.Split('-');
            if (parts.Length == 2)
            {
                int startYear, endYear;
                if (int.TryParse(parts[0], out startYear) && int.TryParse(parts[1], out endYear))
                {
                    var startDate = new DateTime(startYear, 4, 1);
                    var endDate = new DateTime(endYear, 3, 31);

                    for (var date = startDate; date <= endDate; date = date.AddMonths(1))
                    {
                        months.Add(new SelectListItem
                        {
                            Value = date.ToString("yyyyMM"),
                            Text = date.ToString("MMMM yyyy")
                        });
                    }
                }
            }

            return Json(months, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetSummaryKPIData(string financialYear, string monthKey)
        {
            Models.UserInfo _UserInfo = (Models.UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return Json(new { success = false, message = "Session expired. Please login again." });
            }

            int startYear, endYear;
            int currentYear = DateTime.Now.Year;
            int currentMonth = DateTime.Now.Month;

            // If both are null or empty, use current financial year and monthKey
            if (string.IsNullOrEmpty(financialYear) && string.IsNullOrEmpty(monthKey))
            {
                // Calculate financial year based on current date (April to March)
                if (currentMonth >= 4) // April or later
                {
                    startYear = currentYear;
                    endYear = currentYear + 1;
                }
                else // Jan-Mar
                {
                    startYear = currentYear - 1;
                    endYear = currentYear;
                }
                financialYear = $"{startYear}-{endYear}";
                monthKey = DateTime.Now.ToString("yyyyMM");
            }
            else if (!string.IsNullOrEmpty(financialYear))
            {
                var parts = financialYear.Split('-');
                int sy, ey;
                startYear = parts.Length == 2 && int.TryParse(parts[0], out sy) ? sy : currentYear;
                endYear = parts.Length == 2 && int.TryParse(parts[1], out ey) ? ey : currentYear;
                // If monthKey is still null or empty, use current monthKey
                if (string.IsNullOrEmpty(monthKey))
                {
                    monthKey = DateTime.Now.ToString("yyyyMM");
                }
            }
            else
            {
                // financialYear is null/empty but monthKey is provided, use current year for both
                startYear = currentYear;
                endYear = currentYear;
            }

            KPISummaryModel kPISummaryModel = tSDDAL.GetSummaryKPIData(startYear.ToString(), endYear.ToString(), monthKey);

            return Json(kPISummaryModel, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SaveComment(int row, string comment, string monthKey)
        {


            Models.UserInfo _UserInfo = (Models.UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return Json(new { success = false, message = "Session expired. Please login again." });
            }

            try
            {
                // Save with monthKey!
                bool isSaved = tSDDAL.SaveKPIComment(row, comment, monthKey);

                if (isSaved)
                {
                    return Json(new { success = true, message = "Comment saved successfully." });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to save comment." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }
    }
}