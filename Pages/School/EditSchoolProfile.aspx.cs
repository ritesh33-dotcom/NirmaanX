using System;
using System.Web;
using System.Web.UI;
using NirmaanX.Web.BLL;
using NirmaanX.Web.Helpers;
using NirmaanX.Web.Models;

namespace NirmaanX.Web.Pages.School
{
    public partial class EditSchoolProfile : ProtectedPage
    {
        private readonly SchoolBLL schoolBLL =
            new SchoolBLL();

        private bool isAuthorized;
        private bool canEdit;
        private bool redirecting;
        private int currentSchoolId;

        // Define permitted roles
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

        // Initialize protected page
        protected override void OnInit(EventArgs e)
        {
            if (SessionHelper.IsLoggedIn())
            {
                ViewStateUserKey =
                    Session.SessionID + ":" +
                    SessionHelper.GetUserID().ToString();
            }

            base.OnInit(e);

            isAuthorized =
                SessionHelper.IsLoggedIn() &&
                SessionHelper.HasRole(
                    "School Representative");

            if (!isAuthorized)
            {
                pnlEditProfile.Visible = false;
                return;
            }

            // Connect button events
            btnSaveChanges.Click += btnSaveChanges_Click;

            btnCancel.Click += btnCancel_Click;
        }

        // Page Load
        protected void Page_Load(
            object sender,
            EventArgs e)
        {
            Response.Cache.SetCacheability(
                HttpCacheability.NoCache);

            Response.Cache.SetNoStore();

            if (!isAuthorized)
                return;

            lblMessage.Visible = false;

            pnlEditProfile.Visible = false;

            btnSaveChanges.Enabled = false;
            btnCancel.Enabled = false;

            // Validate requested SchoolID
            if (!int.TryParse(
                Request.QueryString["SchoolID"],
                out currentSchoolId) ||
                currentSchoolId <= 0)
            {
                ShowMessage(
                    "Invalid school selection.",
                    false);

                return;
            }

            // Validate form state on postback
            if (IsPostBack)
            {
                object savedSchoolId =
                    ViewState["EditSchoolID"];

                byte[] originalVersion =
                    ViewState["OriginalRowVersion"] as byte[];

                if (!(savedSchoolId is int) ||
                    (int)savedSchoolId != currentSchoolId ||
                    originalVersion == null ||
                    originalVersion.Length != 8)
                {
                    ShowMessage(
                        "Invalid form session. Please reload the page.",
                        false);

                    return;
                }
            }

            // Verify school access
            LoadSchoolDetails();
        }

        // Retrieve existing school information
        private void LoadSchoolDetails()
        {
            SchoolModel school;
            SchoolMemberModel member;
            string representativeName;
            string message;

            bool success =
                schoolBLL.TryGetSchoolProfile(
                    currentSchoolId,
                    out school,
                    out member,
                    out representativeName,
                    out message);

            if (!success)
            {
                ShowMessage(message, false);
                return;
            }

            // Verify school and membership
            if (school == null ||
                member == null ||
                !member.IsActive ||
                !member.IsPrimary ||
                member.UserID != SessionHelper.GetUserID() ||
                member.SchoolID != currentSchoolId ||
                school.SchoolID != currentSchoolId)
            {
                ShowMessage(
                    "Only the primary representative can edit this profile.",
                    false);

                return;
            }

            // Check editing permission
            if (!string.Equals(
                school.VerificationStatus,
                "Pending",
                StringComparison.Ordinal))
            {
                ShowMessage(
                    "Only pending school profiles can currently be edited.",
                    false);

                return;
            }

            // Validate database row version
            if (school.RowVersion == null ||
                school.RowVersion.Length != 8)
            {
                ShowMessage(
                    "Unable to retrieve school record version.",
                    false);

                return;
            }

            canEdit = true;

            pnlEditProfile.Visible = true;

            btnSaveChanges.Enabled = true;
            btnCancel.Enabled = true;

            // Read-only information
            txtUDISECode.Text =
                school.UDISECode;

            txtVerificationStatus.Text =
                school.VerificationStatus;

            // Load editable fields only on first request
            if (!IsPostBack)
            {
                // Preserve original school ID
                ViewState["EditSchoolID"] =
                    school.SchoolID;

                // Preserve original concurrency token
                ViewState["OriginalRowVersion"] =
                    (byte[])school.RowVersion.Clone();

                // School information
                txtSchoolName.Text =
                    school.SchoolName;

                txtSchoolType.Text =
                    school.SchoolType;

                // Address information
                txtAddress.Text =
                    school.Address;

                txtVillageOrCity.Text =
                    school.VillageOrCity ?? string.Empty;

                txtTaluka.Text =
                    school.Taluka;

                txtDistrict.Text =
                    school.District;

                txtState.Text =
                    school.State;

                txtPincode.Text =
                    school.Pincode ?? string.Empty;

                // Contact information
                txtContactNumber.Text =
                    school.ContactNumber ?? string.Empty;
            }
        }

        // Save Changes button click
        protected void btnSaveChanges_Click(
            object sender,
            EventArgs e)
        {
            // Verify authorization
            if (!isAuthorized ||
                !canEdit ||
                !IsPostBack ||
                !SessionHelper.IsLoggedIn() ||
                !SessionHelper.HasRole(
                    "School Representative"))
            {
                Response.StatusCode = 403;
                return;
            }

            // Validate page
            if (!Page.IsValid)
            {
                ShowMessage(
                    "Please correct the form details.",
                    false);

                return;
            }

            // Retrieve original concurrency token
            byte[] originalRowVersion =
                ViewState["OriginalRowVersion"] as byte[];

            if (originalRowVersion == null ||
                originalRowVersion.Length != 8)
            {
                ShowMessage(
                    "Invalid record version. Please reload the page.",
                    false);

                return;
            }

            // Collect editable school details
            SchoolModel school = new SchoolModel
            {
                SchoolID = currentSchoolId,

                SchoolName =
                    txtSchoolName.Text.Trim(),

                SchoolType =
                    txtSchoolType.Text.Trim(),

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

                ContactNumber =
                    txtContactNumber.Text.Trim(),

                RowVersion =
                    (byte[])originalRowVersion.Clone()
            };

            string message;

            // Execute update through BLL
            bool updated =
                schoolBLL.TryUpdateSchoolProfile(
                    school,
                    out message);

            if (!updated)
            {
                ShowMessage(message, false);
                return;
            }

            // Clear old form state
            ViewState.Remove("EditSchoolID");

            ViewState.Remove("OriginalRowVersion");

            // Return to updated school profile
            RedirectToProfile();
        }

        // Cancel button click
        protected void btnCancel_Click(
            object sender,
            EventArgs e)
        {
            if (!isAuthorized ||
                !canEdit ||
                !SessionHelper.IsLoggedIn() ||
                currentSchoolId <= 0)
            {
                return;
            }

            RedirectToProfile();
        }

        // Redirect to school profile
        private void RedirectToProfile()
        {
            string url = ResolveUrl(
                "~/Pages/School/SchoolProfile.aspx?SchoolID="
                + currentSchoolId.ToString());

            redirecting = true;

            Response.Redirect(url, false);

            Context.ApplicationInstance.CompleteRequest();
        }

        // Display notification messages
        private void ShowMessage(
            string message,
            bool success)
        {
            lblMessage.Visible = true;

            lblMessage.Text =
                Server.HtmlEncode(message);

            lblMessage.CssClass = success
                ? "nx-edit-message nx-edit-success"
                : "nx-edit-message";
        }

        // Prevent unauthorized page rendering
        protected override void Render(
            HtmlTextWriter writer)
        {
            if (!isAuthorized || redirecting)
                return;

            base.Render(writer);
        }
    }
}