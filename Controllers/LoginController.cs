using TSD.Models;
using System;
using System.Configuration;
using System.Web.Mvc;
using TSD.DAL;
using System.DirectoryServices;
using System.Security.Principal;

namespace TSD.Controllers
{
    public class LoginController : Controller
    {
        ClsResponse objRes = new ClsResponse();

        // GET: Login
        public ActionResult Index(bool isDiffUser = false)
        {
            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }

            UserInfo userInfo = new UserInfo();
            string DomainId = getUser();

            if (!string.IsNullOrEmpty(DomainId) && !isDiffUser)
            {
                userInfo.DomainID = DomainId;
                userInfo.Password = ConfigurationManager.AppSettings["MasterPass"].ToString();
                UserInfo _userAd = GetCheckUserInActiveDirectory(userInfo);
                if (!string.IsNullOrEmpty(_userAd.EmailId))
                {
                    UserDAL objUser = new UserDAL();
                    UserInfo _userSAP = objUser.GetLoggedUserInfo(userInfo.DomainID);
                    if (!string.IsNullOrEmpty(_userSAP.DomainID))
                    {
                        _userSAP.Telephone = _userAd.Telephone;
                        Session["__userDetails"] = _userSAP;
                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        userInfo.DomainID = string.Empty;
                    }
                }
            }
            return View(userInfo);
        }

        [HttpPost]
        public ActionResult ValidateUser(UserInfo _userInfo)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    UserDAL objUser = new UserDAL();
                    UserInfo _userAd = GetCheckUserInActiveDirectory(_userInfo);

                    if (!string.IsNullOrEmpty(_userAd.EmailId))
                    {
                        UserInfo _userSAP = objUser.GetLoggedUserInfo(_userInfo.DomainID);

                        if (!string.IsNullOrEmpty(_userSAP.Department))
                        {
                            _userAd.Department = _userSAP.Department;
                        }

                        if (!string.IsNullOrEmpty(_userSAP.Name))
                        {
                            _userAd.Name = _userSAP.Name;
                        }

                        _userAd.RoleId = _userSAP.RoleId;

                        _userSAP.Telephone = _userAd.Telephone;
                        Session["__userDetails"] = _userAd;
                        return RedirectToAction("Index", "Home");

                    }
                    else
                    {
                        objRes.IsWarn = true;
                        objRes.Msg = "Invalid username or password";
                        TempData["ResultMessage"] = objRes;
                        return RedirectToAction("Index", "Login", new { isDiffUser = true });
                    }
                }
                catch (Exception ex)
                {
                    ex.Message.ToString();
                    objRes.IsWarn = true;
                    objRes.Msg = "Invalid username or password";
                    // objRes.Msg = ex.ToString();
                    TempData["ResultMessage"] = objRes;
                }
            }
            return RedirectToAction("Index", "Login", new { isDiffUser = true });
        }

        #region checking data into Active Directory
        private UserInfo GetCheckUserInActiveDirectory(UserInfo objUser)
        {
            try
            {
                string LDAPPath = ConfigurationManager.AppSettings["LDAPPath"].ToString();

                string ADUserAccess = objUser.DomainID;
                string SecurityPwd = objUser.Password;
                if (ConfigurationManager.AppSettings["MasterPass"].ToString().Equals(SecurityPwd))
                {
                    ADUserAccess = ConfigurationManager.AppSettings["LDAPUser"].ToString();
                    SecurityPwd = ConfigurationManager.AppSettings["LDAPPwd"].ToString();
                }
                DirectoryEntry de = new DirectoryEntry(LDAPPath, ADUserAccess, SecurityPwd, AuthenticationTypes.Secure);

                string strAccountFilter = "samaccountname";
                string strSearch = strAccountFilter + "=" + objUser.DomainID;

                DirectorySearcher dsSystem = new DirectorySearcher(de, strSearch);
                SearchResult srResult = dsSystem.FindOne();
                if (srResult != null)
                {
                    if (srResult.Properties.Contains("mail"))
                        objUser.EmailId = srResult.Properties["mail"][0].ToString() ?? "";
                    if (srResult.Properties.Contains("displayName"))
                        objUser.Name = srResult.Properties["displayName"][0].ToString() ?? "";
                    if (srResult.Properties.Contains("department"))
                        objUser.Department = srResult.Properties["department"][0].ToString() ?? ""; // Setting Department
                    if (srResult.Properties.Contains("telephonenumber"))
                        objUser.Telephone = srResult.Properties["telephonenumber"][0].ToString() ?? ""; // Setting Contact Number
                    if (srResult.Properties.Contains("mobile"))
                        objUser.Mobile = srResult.Properties["mobile"][0].ToString() ?? ""; // Setting Mobile Number
                    if (!string.IsNullOrEmpty(objUser.EmailId))
                        objUser.IsActive = true;
                }
            }
            catch (Exception ex)
            {
                objUser.EmailId = string.Empty;
                objUser.Name = string.Empty;
                objUser.IsActive = false;
            }

            return objUser;
        }
        
        #endregion checking data into Active Directory
        public ActionResult SignOut()
        {
            Session["__userDetails"] = null;
            Session.Abandon();
            return RedirectToAction("Index", "Login", new { isDiffUser = true });
        }

        #region for extending of session timeout
        [HttpGet]
        public ActionResult ExtendSession()
        {
            var data = true; // new { IsSuccess = true };
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        #endregion for extending of session timeout

        string getUser()
        {
            string DomainID = string.Empty;
            //string userName = WindowsIdentity.GetCurrent().Name;
            var user = HttpContext.User.Identity as WindowsIdentity;
            if (user != null && user.Name != "")
            {
                var arr = user.Name.Split('\\');
                if (arr.Length > 0)
                {
                    DomainID = arr[1];
                }
                else
                {
                    DomainID = arr[0];
                }
            }
            return DomainID;
        }

    }
}