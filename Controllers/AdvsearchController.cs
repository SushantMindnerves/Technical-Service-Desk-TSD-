using System.Web.Mvc;
using TSD.DAL;
using TSD.Models;
using System.Web.UI.WebControls;
using System.IO;
using System.Text;
using System;
using System.Data;
using TSD.Util;
using System.Collections.Generic;

namespace TSD.Controllers
{
    public class AdvsearchController : Controller
    {
        AdvSearchDAL objDal;
        public AdvsearchController()
        {
            objDal = new AdvSearchDAL();
        }
        
        // GET: Advsearch
        public ActionResult Index()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

           //ViewBag.RequestTypeList = objDal.GetRequestType();
           // ViewBag.CategoryList = objDal.GetCategory();
           // ViewBag.AssemblyList = objDal.GetAssemblyMain();
           // ViewBag.SubAssemblyList = objDal.GetSubAssembly();
           // ViewBag.WTGModelList = objDal.GetWTGModel();

            AdvSearchModel advSearchModel = new AdvSearchModel();            
            return View(advSearchModel);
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
                return View(reqModel);
            }
        }

        public ActionResult SearchClick(string TicketId=null,string Requestor= null,string Assignee=null, string keyword=null, string fromDate=null, string toDate=null, string RequestType = null, string Category = null, string AssemblyMain = null, string SubAssembly = null, string WTGModel = null)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
           
            AdvSearchModel advSearchModel = new AdvSearchModel();
            advSearchModel.TicketId = TicketId;
            advSearchModel.Requestor = Requestor;
            advSearchModel.Assignee = Assignee;
            advSearchModel.ToDate = toDate;
            advSearchModel.FromDate = fromDate;
            advSearchModel.KeyWord = keyword;
            advSearchModel.RequestType = RequestType;
            advSearchModel.Category = Category;
            advSearchModel.AssemblyMain = AssemblyMain;
            advSearchModel.SubAssembly = SubAssembly;
            advSearchModel.WTGModel = WTGModel;

            ViewBag.listRequest= objDal.GetSearchResult(advSearchModel);           
            return PartialView("PartialAdvsearchTable", ViewBag.listRequest);            
        }

        public ActionResult ExportClick(string TicketId = null, string Requestor = null, string Assignee = null, string keyword = null, string fromDate = null, string toDate = null, string RequestType = null, string Category = null, string AssemblyMain = null, string SubAssembly = null, string WTGModel = null)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            AdvSearchModel advSearchModel = new AdvSearchModel();
            advSearchModel.TicketId = TicketId;
            advSearchModel.Requestor = Requestor;
            advSearchModel.Assignee = Assignee;
            advSearchModel.ToDate = toDate;
            advSearchModel.FromDate = fromDate;
            advSearchModel.KeyWord = keyword;
            advSearchModel.RequestType = RequestType;
            advSearchModel.Category = Category;
            advSearchModel.AssemblyMain = AssemblyMain;
            advSearchModel.SubAssembly = SubAssembly;
            advSearchModel.WTGModel = WTGModel;

            ViewBag.listRequest = objDal.GetExportResult(advSearchModel);
            return PartialView("PartialAdvExportTable", ViewBag.listRequest);
        }

        // Getting excel using from date and to date
        public  ActionResult DownloadExcel(string TicketId = null, string Requestor = null, string Assignee = null, string keyword = null, string fromDate = null, string toDate = null, string RequestType = null, string Category = null, string AssemblyMain = null, string SubAssembly = null, string WTGModel = null)
        {
            UserInfo usr = (UserInfo)HttpContext.Session["__userDetails"];
            if (usr != null)
            {
                AdvSearchModel advSearchModel = new AdvSearchModel();
                advSearchModel.TicketId = TicketId;
                advSearchModel.Requestor = Requestor;
                advSearchModel.Assignee = Assignee;
                advSearchModel.ToDate = toDate;
                advSearchModel.FromDate = fromDate;
                advSearchModel.KeyWord = keyword;
                advSearchModel.RequestType = RequestType;
                advSearchModel.Category = Category;
                advSearchModel.AssemblyMain = AssemblyMain;
                advSearchModel.SubAssembly = SubAssembly;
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
                ActionResult actionResult= File(streamArray, contentType, FileName);
                return actionResult;
            }
            else
            {
                return RedirectToAction("Index", "Auth");
            }
        }
   
    }
}