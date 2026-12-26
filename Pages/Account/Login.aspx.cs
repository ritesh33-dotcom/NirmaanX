using System;
using System.Diagnostics;
using System.Web;
using NirmaanX.Web.BLL;
using NirmaanX.Web.Helpers;
using NirmaanX.Web.Models;

namespace NirmaanX.Web.Pages.Account
{
    public partial class Login : System.Web.UI.Page
    {
        // =====================================================
        // BUSINESS LOGIC LAYER
        // =====================================================

        private readonly AuthBLL authBLL =
            new AuthBLL();


        // =====================================================
        // PAGE LOAD
        // =====================================================

        protected void Page_Load(
            object sender,
            EventArgs e)
        {
            // Prevent browser caching

            Response.Cache.SetCacheability(
                HttpCacheability.NoCache);

            Response.Cache.SetNoStore();

            Response.Cache.SetExpires(
                DateTime.UtcNow.AddMinutes(-1));

            if (!IsPostBack)
            {
                lblMessage.Visible = false;

                try
                {
                    // Complete secure session renewal

                    if (SessionRenewalHelper.HasPendingRenewal())
                    {
                        bool completed =
                            SessionRenewalHelper.CompleteRenewal();

                        if (!completed ||
                            !SessionHelper.IsLoggedIn())
                        {
                            ShowMessage(
                                "Unable to establish your login session. Please login again.",
                                false);

                            return;
                        }

                        RedirectUserByRole();

                        return;
                    }

                    // Redirect already authenticated users

                    if (SessionHelper.IsLoggedIn())
                    {
                        RedirectUserByRole();

                        return;
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError(
                        "Login session error: {0}",
                        ex.GetType().Name);

                    ShowMessage(
                        "Unable to initialize your session. Please try again.",
                        false);
                }
            }
        }


        // =====================================================
        // LOGIN BUTTON CLICK
        // =====================================================

        protected void btnLogin_Click(
            object sender,
            EventArgs e)
        {
            lblMessage.Visible = false;

            string email = txtEmail.Text.Trim();

            string password = txtPassword.Text;

            // Validate required fields

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrEmpty(password))
            {
                ShowMessage(
                    "Please enter your email and password.",
                    false);

                return;
            }

            try
            {
                string message;

                // Authenticate user through BLL

                UserModel user =
                    authBLL.Authenticate(
                        email,
                        password,
                        out message);

                // Handle invalid credentials

                if (user == null)
                {
                    ShowMessage(
                        string.IsNullOrWhiteSpace(message)
                            ? "Invalid email or password."
                            : message,
                        false);

                    return;
                }

                // Validate authenticated user

                if (user.UserID <= 0 || !user.IsActive)
                {
                    ShowMessage(
                        "Your account is unavailable. Please contact the administrator.",
                        false);

                    return;
                }

                // Validate assigned roles

                if (user.Roles == null ||
                    user.Roles.Count == 0)
                {
                    ShowMessage(
                        "No active role is assigned to your account.",
                        false);

                    return;
                }

                // Begin secure login session renewal

                SessionRenewalHelper.BeginRenewal(user);

                // Complete renewal through a fresh request

                RedirectToPage(
                    "~/Pages/Account/Login.aspx");

                return;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Login authentication failed: {0}",
                    ex.GetType().Name);

                ShowMessage(
                    "Unable to sign in. Please try again later.",
                    false);
            }
            finally
            {
                txtPassword.Text = string.Empty;
            }
        }


        // =====================================================
        // DYNAMIC ROLE BASED REDIRECTION
        // =====================================================

        private void RedirectUserByRole()
        {
            // Validate authenticated session

            if (!SessionHelper.IsLoggedIn() ||
                SessionHelper.GetUserID() <= 0)
            {
                ShowMessage(
                    "Your login session is invalid. Please login again.",
                    false);

                return;
            }


            // =============================================
            // ADMINISTRATOR
            // =============================================

            if (SessionHelper.HasRole("Administrator"))
            {
                RedirectToPage(
                    "~/Pages/Admin/Dashboard.aspx");

                return;
            }


            // =============================================
            // VERIFIER
            // =============================================

            if (SessionHelper.HasRole("Verifier"))
            {
                RedirectToPage(
                    "~/Pages/School/SchoolApprovalQueue.aspx");

                return;
            }


            // =============================================
            // SCHOOL REPRESENTATIVE
            // =============================================

            if (SessionHelper.HasRole(
                "School Representative"))
            {
                RedirectToPage(
                    "~/Pages/School/MySchools.aspx");

                return;
            }


            // =============================================
            // AUTHORITY REPRESENTATIVE
            // =============================================

            if (SessionHelper.HasRole(
                "Authority Representative"))
            {
                RedirectToPage(
                    "~/Default.aspx");

                return;
            }


            // =============================================
            // SUPPORTER
            // =============================================

            if (SessionHelper.HasRole("Supporter"))
            {
                RedirectToPage(
                    "~/Default.aspx");

                return;
            }


            // =============================================
            // UNSUPPORTED ROLE
            // =============================================

            ShowMessage(
                "No supported role is assigned to your account.",
                false);
        }


        // =====================================================
        // SAFE INTERNAL PAGE REDIRECTION
        // =====================================================

        private void RedirectToPage(string pageUrl)
        {
            Response.Redirect(
                ResolveUrl(pageUrl),
                false);

            Context.ApplicationInstance.CompleteRequest();
        }


        // =====================================================
        // DISPLAY MESSAGE
        // =====================================================

        private void ShowMessage(
            string message,
            bool success)
        {
            lblMessage.Text =
                Server.HtmlEncode(message);

            lblMessage.Visible = true;

            lblMessage.CssClass = success

                ? "nx-login-message nx-login-success"

                : "nx-login-message";
        }
    }
}