using TSD.DAL;
using TSD.Models;
using System;
using System.Configuration;
using System.Web.Mvc;
using System.DirectoryServices;
using System.Security.Principal;

namespace TSD.Controllers
{
    public class AuthController : Controller
    {

        ClsResponse objRes = new ClsResponse();
        // GET: Auth
        public ActionResult Index(string DomainId) // 38486 38632 YSANJAY SPURVIN
        {
            string url = string.Empty;
            if (!string.IsNullOrEmpty(DomainId))
            {
                //DomainId=Utility.ConvertFromBase64String(DomainId);               
                return AutoLogin(DomainId);
            }           
            else
            {
                DomainId = getUser();
                if (!string.IsNullOrEmpty(DomainId))
                {
                    return AutoLogin(DomainId);
                }
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
        }


        ActionResult AutoLogin(string DomainId)
        {
            UserDAL objusr = new UserDAL();

            UserInfo _userAd = new UserInfo();
            _userAd.DomainID = DomainId;
            _userAd.Password = ConfigurationManager.AppSettings["MasterPass"].ToString();

            _userAd = GetCheckUserInActiveDirectory(_userAd);    

            if (!string.IsNullOrEmpty(_userAd.EmailId) && !string.IsNullOrEmpty(_userAd.DomainID))
            {
                UserInfo _userSAP = objusr.GetLoggedUserInfo(DomainId);

                if (!string.IsNullOrEmpty(_userSAP.Department))
                {
                    _userAd.Department = _userSAP.Department;
                }

                if (!string.IsNullOrEmpty(_userSAP.Name))
                {
                    _userAd.Name = _userSAP.Name;
                }

                _userAd.RoleId = _userSAP.RoleId;

                Session["__userDetails"] = _userAd;
                Session.Timeout = 30;
                return RedirectToAction("Index", "Home");
            }
            else
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
        }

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



    }
}