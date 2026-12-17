using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TSD.DAL;
using TSD.Models;
using TSD.Util;

namespace TSD.Controllers
{
    public class AdminL5Controller : Controller
    {

        ClsResponse objRes;
        AdminDAL adminDAL;
        TSDDAL tsdDAL;

        public AdminL5Controller()
        {
            adminDAL = new AdminDAL();
            tsdDAL = new TSDDAL();
            objRes = new ClsResponse();
        }
        // GET: AdminL5
        public ActionResult Index()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            if ( _UserInfo.DomainID != "34726" && _UserInfo.DomainID != "40849")
            {
                return RedirectToAction("Index", "Home");
            }


            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }

            PartialTaskListClass listClass = new PartialTaskListClass();

            listClass.Mytask = adminDAL.GetAdminRequestsForL5(0);
            ViewBag.MyTaskCount = adminDAL.GetAdminCountForL5();

            return View(listClass);
        }


        public ActionResult GetAdminRequestsForL5(int Status = 0)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            if (_UserInfo.DomainID != "34726" && _UserInfo.DomainID != "40849")
            {
                return RedirectToAction("Index", "Home");
            }



            ViewBag.lstMyTask = adminDAL.GetAdminRequestsForL5(Status);
            return PartialView("PartialTaskTable", ViewBag.lstMyTask);
        }

        public ActionResult HOD_HOS_Index()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            if (_UserInfo.DomainID != "34726" && _UserInfo.DomainID != "40849")
            {
                return RedirectToAction("Index", "Home");
            }

            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }

            List<HOD_HOSMaster> hOD_HOSMasters = adminDAL.GetAllHOD_HOS();

            return View(hOD_HOSMasters);
        }

        public ActionResult Create_HOD_HOS(string DomainId = "")
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            if (_UserInfo.DomainID != "34726" && _UserInfo.DomainID != "40849")
            {
                return RedirectToAction("Index", "Home");
            }


            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }

            HOD_HOSMaster hOD_HOSMaster = adminDAL.GetHOD_HOS_ID(DomainId);
            return View(hOD_HOSMaster);
        }

        public ActionResult DeleteHOD_HOS(long id = 0)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            if (_UserInfo.DomainID != "34726" && _UserInfo.DomainID != "40849")
            {
                return RedirectToAction("Index", "Home");
            }


            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }

            TempData["ResultMessage"] = adminDAL.DeleteHOD_HOS(id);
            return RedirectToAction("HOD_HOS_Index", "Admin");
        }

        [HttpPost]
        public ActionResult POSTHOD_HOS(HOD_HOSMaster hOD_HOSMaster)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            if (_UserInfo.DomainID != "34726" && _UserInfo.DomainID != "40849")
            {
                return RedirectToAction("Index", "Home");
            }


            TempData["ResultMessage"] = adminDAL.HOD_HOS_Update(hOD_HOSMaster);

            return RedirectToAction("HOD_HOS_Index", "Admin");
        }

        public ActionResult deleteMasterNode(long AssigneeId)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            if (_UserInfo.DomainID != "34726" && _UserInfo.DomainID != "40849")
            {
                return RedirectToAction("Index", "Home");
            }



            ClsResponse clsResponse = adminDAL.DeleteMaster(AssigneeId);
            TempData["ResultMessage"] = clsResponse;

            return RedirectToAction("UpdateNode");
        }
        public ActionResult AddNode()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            if (_UserInfo.DomainID != "34726" && _UserInfo.DomainID != "40849")
            {
                return RedirectToAction("Index", "Home");
            }



            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }

            AssigneeMaster assigneeMaster = new AssigneeMaster();
            return View(assigneeMaster);
        }

        public ActionResult AddComponent()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            if (_UserInfo.DomainID != "34726" && _UserInfo.DomainID != "40849")
            {
                return RedirectToAction("Index", "Home");
            }



            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }
            ViewBag.Componentlist = tsdDAL.GetComponentType();

            // AssigneeMaster assigneeMaster = new AssigneeMaster();
            return View();
        }

        public ActionResult AddNewComponent(long Id, string ComponentName)
        {
            // Check if there's a message in TempData
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            if (_UserInfo.DomainID != "34726" && _UserInfo.DomainID != "40849")
            {
                return RedirectToAction("Index", "Home");
            }

            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }

            // Call the DAL method to add or update the component
            bool check = tsdDAL.AddComponentDetails(Id, ComponentName);

            // Prepare response
            
            ClsResponse clsResponse = new ClsResponse();
            if (check)
            {
                clsResponse.IsSuccess = true;
                clsResponse.Msg = "Component Added successfully..!";
            }
            else
            {
                clsResponse.IsWarn = true;
                clsResponse.Msg = "Something went wrong..!";
            }

            return Json(clsResponse, JsonRequestBehavior.AllowGet);
        }
        public ActionResult DeleteComponent(long Id)
        {
            // Check if there's a message in TempData
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            if (_UserInfo.DomainID != "34726" && _UserInfo.DomainID != "40849")
            {
                return RedirectToAction("Index", "Home");
            }

            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }

            // Call the DAL method to add or update the component
            bool check = tsdDAL.DeleteComponentDetails(Id);

            // Prepare response

            ClsResponse clsResponse = new ClsResponse();
            if (check)
            {
                clsResponse.IsSuccess = true;
                clsResponse.Msg = "Component deleted successfully..!";
            }
            else
            {
                clsResponse.IsSuccess = true;
                clsResponse.Msg = "Component deleted successfully..!";
            }

            return Json(clsResponse, JsonRequestBehavior.AllowGet);
        }


        public ActionResult UpdateNode()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            if (_UserInfo.DomainID != "34726" && _UserInfo.DomainID != "40849")
            {
                return RedirectToAction("Index", "Home");
            }



            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }

            UpdateNode assigneeMaster = new UpdateNode();
            ViewBag.RequestTypelist = tsdDAL.GetRequestType();
            return View(assigneeMaster);
        }

        public ActionResult LoadL5Partial()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            AssigneeMaster assigneeMaster = new AssigneeMaster();
            return PartialView("PartialL5Form", assigneeMaster);
        }

        public ActionResult SubmitCallL5Master(AssigneeMaster _assigneeMaster)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            if (_UserInfo.DomainID != "34726" && _UserInfo.DomainID != "40849")
            {
                return RedirectToAction("Index", "Home");
            }

            _assigneeMaster.CallType = EnumCls.CallType.L5;
            TempData["ResultMessage"] = adminDAL.SubmitCallL5Master(_assigneeMaster);
            return RedirectToAction("UpdateNode");
        }

        public ActionResult GetAssigneeMasterL5(string requestType, string wtgmodel, string hubheight, string wtgcertificate, string flexmodel, string loadcondition)
        {
            AssigneeModel assigneeModel = new AssigneeModel();
            assigneeModel.RequestType = requestType;
            assigneeModel.WTGModelL5 = wtgmodel;
            assigneeModel.HubHeight = hubheight;
            assigneeModel.WTGCertificate = wtgcertificate;
            assigneeModel.Flex5Model = flexmodel;
            assigneeModel.LoadCondition = loadcondition;

            AssigneeMaster assigneeMaster = adminDAL.GetAssigneeMasterL5(assigneeModel);

            //if (!string.IsNullOrEmpty(assigneeMaster.CallType) && assigneeMaster.CallType == EnumCls.CallType.L5)
            //{
            //    return PartialView("PartialL5Form", assigneeMaster);
            //}
            //else if (!string.IsNullOrEmpty(assigneeMaster.CallType) && assigneeMaster.CallType == EnumCls.CallType.L2)
            //{
            //    return PartialView("PartialL2Form", assigneeMaster);
            //}
            //else if (!string.IsNullOrEmpty(assigneeMaster.CallType) && assigneeMaster.CallType == EnumCls.CallType.L4)
            //{
            //    return PartialView("PartialL4Form", assigneeMaster);
            //}
            //else
            //{
                return PartialView("PartialL5Form", assigneeMaster);
            //}

            // return new JsonResult { Data = adminDAL.GetAssigneeMaster(assigneeModel), JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }

    }
}