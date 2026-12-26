using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using NirmaanX.Web.BLL;
using NirmaanX.Web.Helpers;
using NirmaanX.Web.Models;

namespace NirmaanX.Web.Pages.School
{
    public partial class SchoolRegistration_aspx : ProtectedPage
    {
        // =====================================================
        // BUSINESS LOGIC LAYER
        // =====================================================

        private readonly SchoolBLL schoolBLL =
            new SchoolBLL();


        // =====================================================
        // PAGE VARIABLES
        // =====================================================

        private bool isAuthorized;

        private bool registrationProcessed;

        private bool redirectPending;


        // =====================================================
        // ALLOWED ROLES
        // =====================================================

        protected override string[] AllowedRoles
        {
            get
            {
                return new string[]
                {
                    "School Representative"
                };
            }
        }


        // =====================================================
        // INITIALIZE PROTECTED PAGE
        // =====================================================

        protected override void OnInit(EventArgs e)
        {
            // Bind ViewState to authenticated session
            if (SessionHelper.IsLoggedIn())
            {
                ViewStateUserKey =
                    Session.SessionID + ":" +
                    SessionHelper.GetUserID().ToString(
                        CultureInfo.InvariantCulture);
            }

            base.OnInit(e);

            // Verify authentication and role
            isAuthorized =
                SessionHelper.IsLoggedIn() &&
                SessionHelper.HasRole(
                    "School Representative");

            if (!isAuthorized)
            {
                btnRegister.Enabled = false;
                return;
            }

            // Enable registration button
            btnRegister.Enabled = true;

            // Connect registration button event
            btnRegister.Click -= btnRegister_Click;
            btnRegister.Click += btnRegister_Click;
        }


        // =====================================================
        // PAGE LOAD
        // =====================================================

        protected void Page_Load(
            object sender,
            EventArgs e)
        {
            // Prevent private information caching
            Response.Cache.SetCacheability(
                HttpCacheability.NoCache);

            Response.Cache.SetNoStore();

            if (!isAuthorized)
            {
                return;
            }

            // Reset notification
            lblMessage.Visible = false;

            lblMessage.Text = string.Empty;

            // Validate authenticated user ID
            int currentUserId =
                SessionHelper.GetUserID();

            if (currentUserId <= 0)
            {
                btnRegister.Enabled = false;

                ShowMessage(
                    "Your session has expired. Please log in again.",
                    false);

                return;
            }

            // Allow authorized registration
            btnRegister.Enabled = true;

            // Initial page setup
            if (!IsPostBack)
            {
                ClearRegistrationForm();
            }
        }


        // =====================================================
        // REGISTER SCHOOL BUTTON
        // =====================================================

        protected void btnRegister_Click(
            object sender,
            EventArgs e)
        {
            // Prevent duplicate execution
            // within the same request
            if (registrationProcessed)
            {
                return;
            }

            registrationProcessed = true;

            // Verify authentication
            if (!isAuthorized ||
                !IsPostBack ||
                !SessionHelper.IsLoggedIn())
            {
                Response.StatusCode = 403;

                ShowMessage(
                    "Please log in to register a school.",
                    false);

                return;
            }

            // Verify required role
            if (!SessionHelper.HasRole(
                "School Representative"))
            {
                Response.StatusCode = 403;

                ShowMessage(
                    "You are not authorized to register a school.",
                    false);

                return;
            }

            // Verify authenticated user ID
            int currentUserId =
                SessionHelper.GetUserID();

            if (currentUserId <= 0)
            {
                ShowMessage(
                    "Invalid user session. Please log in again.",
                    false);

                return;
            }

            // Validate ASP.NET form validators
            Page.Validate(btnRegister.ValidationGroup);

            if (!Page.IsValid)
            {
                ShowMessage(
                    "Please correct the highlighted form details.",
                    false);

                return;
            }

            try
            {
                // Retrieve registration form information
                SchoolModel school =
                    GetSchoolFormData();

                // Retrieve representative designation
                string designation =
                    txtDesignation.Text.Trim();

                int schoolId;

                string message;

                // Execute school registration through BLL
                bool success =
                    schoolBLL.TryRegisterSchool(
                        school,
                        designation,
                        out schoolId,
                        out message);

                // Handle unsuccessful registration
                if (!success || schoolId <= 0)
                {
                    ShowMessage(
                        string.IsNullOrWhiteSpace(message)
                            ? "Unable to register school. Please try again."
                            : message,
                        false);

                    return;
                }

                // Disable registration button
                btnRegister.Enabled = false;

                // Store one-time success notification
                Session["SchoolRegistrationSuccess"] =
                    "School registered successfully. " +
                    "Your school is pending verification.";

                // Redirect to My Schools page
                RedirectToMySchools();

                return;
            }
            catch (Exception ex)
            {
                // Log internal error information
                System.Diagnostics.Trace.TraceError(
                    "School registration page error: {0}",
                    ex.GetType().Name);

                // Allow retry
                btnRegister.Enabled = true;

                ShowMessage(
                    "Unable to confirm registration. " +
                    "Please check My Schools before trying again.",
                    false);
            }
        }


        // =====================================================
        // RETRIEVE SCHOOL REGISTRATION FORM DATA
        // =====================================================

        private SchoolModel GetSchoolFormData()
        {
            SchoolModel school = new SchoolModel
            {
                // School identity
                UDISECode =
                    txtUDISECode.Text.Trim(),

                SchoolName =
                    txtSchoolName.Text.Trim(),

                SchoolType =
                    txtSchoolType.Text.Trim(),

                // School address
                Address =
                    txtAddress.Text.Trim(),

                VillageOrCity =
                    txtVillageOrCity.Text.Trim(),

                Taluka =
                    txtTaluka.Text.Trim(),

                District =
                    txtDistrict.Text.Trim(),

                State =
                    txtState.Text.Trim(),

                Pincode =
                    txtPincode.Text.Trim(),

                // School contact information
                ContactNumber =
                    txtContactNumber.Text.Trim()
            };

            return school;
        }


        // =====================================================
        // AUTOMATIC REDIRECT TO MY SCHOOLS
        // =====================================================

        private void RedirectToMySchools()
        {
            string redirectUrl =
                ResolveUrl(
                    "~/Pages/School/MySchools.aspx");

            Response.Redirect(
                redirectUrl,
                false);

            redirectPending = true;

            Context.ApplicationInstance.CompleteRequest();
        }


        // =====================================================
        // CLEAR FORM BUTTON
        // =====================================================

        protected void btnClear_Click(
            object sender,
            EventArgs e)
        {
            if (!isAuthorized ||
                !SessionHelper.IsLoggedIn())
            {
                return;
            }

            ClearRegistrationForm();

            lblMessage.Visible = false;

            lblMessage.Text = string.Empty;

            btnRegister.Enabled = true;
        }


        // =====================================================
        // CLEAR SCHOOL REGISTRATION FORM
        // =====================================================

        private void ClearRegistrationForm()
        {
            // School information
            txtUDISECode.Text = string.Empty;

            txtSchoolName.Text = string.Empty;

            txtSchoolType.Text = string.Empty;

            // Address information
            txtAddress.Text = string.Empty;

            txtVillageOrCity.Text = string.Empty;

            txtTaluka.Text = string.Empty;

            txtDistrict.Text = string.Empty;

            txtState.Text = string.Empty;

            txtPincode.Text = string.Empty;

            // Contact and representative information
            txtContactNumber.Text = string.Empty;

            txtDesignation.Text = string.Empty;
        }


        // =====================================================
        // DISPLAY SUCCESS OR ERROR NOTIFICATION
        // =====================================================

        private void ShowMessage(
            string message,
            bool success)
        {
            lblMessage.Visible = true;

            lblMessage.Text =
                Server.HtmlEncode(message);

            lblMessage.CssClass = success
                ? "alert alert-success d-block"
                : "alert alert-danger d-block";
        }


        // =====================================================
        // PREVENT UNAUTHORIZED PAGE RENDERING
        // =====================================================

        protected override void Render(
            HtmlTextWriter writer)
        {
            if (!isAuthorized || redirectPending)
            {
                return;
            }

            base.Render(writer);
        }
    }
}