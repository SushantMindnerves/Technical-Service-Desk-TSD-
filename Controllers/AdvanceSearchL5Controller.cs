using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using TSD.DAL;
using TSD.Models;
using TSD.Util;

namespace TSD.Controllers
{
    public class AdvanceSearchL5Controller : Controller
    {

        AdvSearchDALL5 objDal;
        public AdvanceSearchL5Controller()
        {
            objDal = new AdvSearchDALL5();
        }


        // GET: AdvanceSearchL5
        public ActionResult Index()
        {

            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            AdvSearchL5Model adsearchL5 = new AdvSearchL5Model();
            return View(adsearchL5);
        }


        public ActionResult DisplayRequest(long TicketId = 0)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            else
            {
                TSDDAL tsdDAL = new TSDDAL();
                RequestTicketModel reqModel = new RequestTicketModel();

                if (TicketId > 0)
                {
                    reqModel = tsdDAL.GetRequestDataByID(TicketId);

                    MenuTreeModel menuTreeModel = new MenuTreeModel();
                    menuTreeModel.MenuId = reqModel.Status;
                    menuTreeModel.MenuName = reqModel.StatusName;
                    List<MenuTreeModel> StatusList = new List<MenuTreeModel>();
                    StatusList.Add(menuTreeModel);
                    ViewBag.StatusList = StatusList;
                 
                    ViewBag.Attachments = tsdDAL.GetAttachment(TicketId);
                    ViewBag.lstActivityLog = tsdDAL.GetActivityLog(TicketId);
                    ViewBag.lstExcelTempateData = tsdDAL.GetExcelTemplateData(TicketId);
                    ViewBag.lstExcelVersionList = tsdDAL.GetExcelTemplateDataversionWise(TicketId, reqModel.Version);
                    ViewBag.lstVersionList = tsdDAL.GetVersionList(TicketId);

                    if (reqModel.CallType == EnumCls.CallType.L2)
                    {
                        ViewBag.Approvers = tsdDAL.GetApproversL2(reqModel.TiketId);
                    }
                    else if (reqModel.CallType == EnumCls.CallType.L3)
                    {
                        ViewBag.Approvers = tsdDAL.GetApproversL3(reqModel.TiketId);
                    }
                }
                else
                {
                    reqModel.TiketId = 0;
                    reqModel.RequesterDomainId = _UserInfo.DomainID;
                    reqModel.RequesterName = _UserInfo.Name + " (" + _UserInfo.DomainID + ")";
                    reqModel.RequesterEmail = _UserInfo.EmailId;
                    reqModel.RequesterContact = _UserInfo.Telephone;
                    ViewBag.RequestTypelist = tsdDAL.GetRequestType();
                }
                ViewBag.TemplateList = EnumCls.GetTemplateList();

               
                return View(reqModel);
            }
        }

        public ActionResult SearchClick(string TicketId = null, string Requestor = null, string Assignee = null, string keyword = null, string fromDate = null, string toDate = null, string RequestType = null, string WTGCertificate = null, string Flex5Model = null,  string WTGModel = null)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            AdvSearchL5Model advSearchModel = new AdvSearchL5Model();
            advSearchModel.TicketId = TicketId;
            advSearchModel.Requestor = Requestor;
            advSearchModel.Assignee = Assignee;
            advSearchModel.ToDate = toDate;
            advSearchModel.FromDate = fromDate;
            advSearchModel.KeyWord = keyword;
            advSearchModel.RequestType = RequestType;
            advSearchModel.WTGCertificate = WTGCertificate;
            advSearchModel.Flex5Model = Flex5Model;
            advSearchModel.WTGModel = WTGModel;
            ViewBag.listRequestL5 = objDal.GetSearchResult(advSearchModel);
            return PartialView("PartialAdvsearchTableL5", ViewBag.listRequestL5);
        }

        public ActionResult ExportClick(string TicketId = null, string Requestor = null, string Assignee = null, string keyword = null, string fromDate = null, string toDate = null, string RequestType = null, string WTGCertificate = null, string Flex5model = null,  string WTGModel = null)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            AdvSearchL5Model advSearchModel = new AdvSearchL5Model();
            advSearchModel.TicketId = TicketId;
            advSearchModel.Requestor = Requestor;
            advSearchModel.Assignee = Assignee;
            advSearchModel.ToDate = toDate;
            advSearchModel.FromDate = fromDate;
            advSearchModel.KeyWord = keyword;
            advSearchModel.RequestType = RequestType;
            advSearchModel.WTGCertificate = WTGCertificate;
            advSearchModel.Flex5Model = Flex5model;
            advSearchModel.WTGModel = WTGModel;

            ViewBag.listRequestL5 = objDal.GetExportResult(advSearchModel);
            return PartialView("PartialAdvExportTableL5", ViewBag.listRequestL5);
        }



        public ActionResult DownloadExcel(string TicketId = null, string Requestor = null, string Assignee = null, string keyword = null, string fromDate = null, string toDate = null, string RequestType = null, string WTGCertificate = null, string Flex5model = null,  string WTGModel = null)
        {
            UserInfo usr = (UserInfo)HttpContext.Session["__userDetails"];
            if (usr != null)
            {
                AdvSearchL5Model advSearchModel = new AdvSearchL5Model();
                advSearchModel.TicketId = TicketId;
                advSearchModel.Requestor = Requestor;
                advSearchModel.Assignee = Assignee;
                advSearchModel.ToDate = toDate;
                advSearchModel.FromDate = fromDate;
                advSearchModel.KeyWord = keyword;
                advSearchModel.RequestType = RequestType;
                advSearchModel.WTGCertificate = WTGCertificate;
                advSearchModel.Flex5Model = Flex5model;
                advSearchModel.WTGModel = WTGModel;

                string FileName = "Report-" + DateTime.Now.ToString("dd-MMM-yyyy-HH-mm-ss") + ".xls";
                var gv = new GridView();
                DataTable dt = objDal.GetReport(advSearchModel);
                gv.DataSource = dt;
                gv.DataBind();
                StringWriter objStringWriter = new StringWriter();
                System.Web.UI.HtmlTextWriter objHtmlTextWriter = new System.Web.UI.HtmlTextWriter(objStringWriter);
                gv.RenderControl(objHtmlTextWriter);
                byte[] bytes = Encoding.UTF8.GetBytes(objStringWriter.ToString());

                MemoryStream stream = new MemoryStream();
                stream.Flush();
                stream.Write(bytes, 0, bytes.Length);
                stream.Position = 0;
                byte[] streamArray = stream.ToArray();
                const string contentType = "application/octet-stream";
                //return File(streamArray, "application/vnd.ms-excel", FileName);
                ActionResult actionResult = File(streamArray, contentType, FileName);
                return actionResult;
            }
            else
            {
                return RedirectToAction("Index", "Auth");
            }
        }

    }
}