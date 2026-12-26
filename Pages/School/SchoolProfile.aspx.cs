using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using NirmaanX.Web.BLL;
using NirmaanX.Web.Helpers;
using NirmaanX.Web.Models;

namespace NirmaanX.Web.Pages.School
{
    public partial class SchoolProfile : ProtectedPage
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

        private bool canEditProfile;

        private int currentSchoolId;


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
                pnlProfile.Visible = false;

                return;
            }
        }


        // =====================================================
        // PAGE LOAD
        // =====================================================

        protected void Page_Load(
            object sender,
            EventArgs e)
        {
            // Prevent caching private school information
            Response.Cache.SetCacheability(
                HttpCacheability.NoCache);

            Response.Cache.SetNoStore();

            if (!isAuthorized)
            {
                return;
            }

            // Reset page controls
            lblMessage.Visible = false;

            pnlProfile.Visible = false;

            btnEditProfile.Visible = false;

            btnEditProfile.Enabled = false;

            lnkSchoolMembers.Visible = false;

            lnkSchoolMembers.NavigateUrl = string.Empty;

            canEditProfile = false;

            // Validate requested school ID
            if (!int.TryParse(
                Request.QueryString["SchoolID"],
                out currentSchoolId) ||
                currentSchoolId <= 0)
            {
                ShowMessage(
                    "Please select a valid school to view its profile.",
                    false);

                return;
            }

            // Validate original school selection on postback
            if (IsPostBack)
            {
                object savedSchoolId =
                    ViewState["ProfileSchoolID"];

                if (!(savedSchoolId is int) ||
                    (int)savedSchoolId != currentSchoolId)
                {
                    ShowMessage(
                        "Invalid form session. Please reload the page.",
                        false);

                    return;
                }
            }

            // Retrieve latest profile and permissions
            if (!LoadSchoolProfile())
            {
                return;
            }

            if (!IsPostBack)
            {
                ViewState["ProfileSchoolID"] =
                    currentSchoolId;
            }
        }


        // =====================================================
        // LOAD SCHOOL PROFILE
        // =====================================================

        private bool LoadSchoolProfile()
        {
            SchoolModel school;

            SchoolMemberModel member;

            string representativeName;

            string message;

            // Reset management access
            canEditProfile = false;

            pnlProfile.Visible = false;

            btnEditProfile.Visible = false;

            btnEditProfile.Enabled = false;

            lnkSchoolMembers.Visible = false;

            lnkSchoolMembers.NavigateUrl = string.Empty;

            // Verify authentication
            if (!SessionHelper.IsLoggedIn() ||
                !SessionHelper.HasRole(
                    "School Representative"))
            {
                ShowMessage(
                    "You are not authorized to access this profile.",
                    false);

                return false;
            }

            // Retrieve school profile through BLL
            bool success =
                schoolBLL.TryGetSchoolProfile(
                    currentSchoolId,
                    out school,
                    out member,
                    out representativeName,
                    out message);

            if (!success)
            {
                ShowMessage(
                    string.IsNullOrWhiteSpace(message)
                        ? "Unable to load school profile."
                        : message,
                    false);

                return false;
            }

            // Validate school and membership
            if (school == null ||
                member == null ||
                school.SchoolID != currentSchoolId ||
                member.SchoolID != currentSchoolId ||
                member.UserID != SessionHelper.GetUserID() ||
                !member.IsActive)
            {
                ShowMessage(
                    "School profile unavailable or access denied.",
                    false);

                return false;
            }

            // Bind school information
            BindSchoolDetails(school);

            // Bind representative information
            BindMemberDetails(
                member,
                representativeName);

            // Bind verification status
            BindVerificationStatus(
                school.VerificationStatus);

            // Configure dynamic profile navigation
            ConfigureNavigation(
                school,
                member);

            // Display authorized profile
            pnlProfile.Visible = true;

            return true;
        }


        // =====================================================
        // BIND SCHOOL DETAILS
        // =====================================================

        private void BindSchoolDetails(
            SchoolModel school)
        {
            // School identity
            lblSchoolName.Text =
                DisplayValue(school.SchoolName);

            lblUDISECode.Text =
                DisplayValue(school.UDISECode);

            // Basic information
            lblSchoolType.Text =
                DisplayValue(school.SchoolType);

            lblContactNumber.Text =
                DisplayValue(school.ContactNumber);

            lblCreatedAt.Text =
                FormatDate(school.CreatedAt);

            lblUpdatedAt.Text =
                FormatDate(school.UpdatedAt);

            // Address information
            lblAddress.Text =
                DisplayValue(school.Address);

            lblVillageOrCity.Text =
                DisplayValue(school.VillageOrCity);

            lblTaluka.Text =
                DisplayValue(school.Taluka);

            lblDistrict.Text =
                DisplayValue(school.District);

            lblState.Text =
                DisplayValue(school.State);

            lblPincode.Text =
                DisplayValue(school.Pincode);
        }


        // =====================================================
        // BIND SCHOOL REPRESENTATIVE DETAILS
        // =====================================================

        private void BindMemberDetails(
            SchoolMemberModel member,
            string representativeName)
        {
            // Representative name
            lblRepresentativeName.Text =
                DisplayValue(representativeName);

            // Designation
            lblDesignation.Text =
                DisplayValue(member.Designation);

            // Membership type
            if (member.IsPrimary)
            {
                lblMembershipType.Text =
                    "Primary Representative";

                lblMembershipType.CssClass =
                    "nx-profile-membership nx-profile-primary";
            }
            else
            {
                lblMembershipType.Text =
                    "Regular Member";

                lblMembershipType.CssClass =
                    "nx-profile-membership nx-profile-regular";
            }

            // Membership joining date
            lblJoinedAt.Text =
                FormatDate(member.JoinedAt);
        }


        // =====================================================
        // BIND SCHOOL VERIFICATION STATUS
        // =====================================================

        private void BindVerificationStatus(
            string verificationStatus)
        {
            string status =
                (verificationStatus ?? string.Empty).Trim();

            switch (status.ToUpperInvariant())
            {
                case "PENDING":

                    lblVerificationStatus.Text =
                        "Pending Verification";

                    lblVerificationStatus.CssClass =
                        "nx-profile-status nx-profile-pending";

                    break;


                case "APPROVED":

                    lblVerificationStatus.Text =
                        "Approved";

                    lblVerificationStatus.CssClass =
                        "nx-profile-status nx-profile-approved";

                    break;


                case "VERIFIED":

                    lblVerificationStatus.Text =
                        "Verified";

                    lblVerificationStatus.CssClass =
                        "nx-profile-status nx-profile-approved";

                    break;


                case "REJECTED":

                    lblVerificationStatus.Text =
                        "Rejected";

                    lblVerificationStatus.CssClass =
                        "nx-profile-status nx-profile-rejected";

                    break;


                default:

                    lblVerificationStatus.Text =
                        string.IsNullOrWhiteSpace(status)
                            ? "Status unavailable"
                            : Server.HtmlEncode(status);

                    lblVerificationStatus.CssClass =
                        "nx-profile-status";

                    break;
            }
        }


        // =====================================================
        // DYNAMIC SCHOOL NAVIGATION
        // =====================================================

        private void ConfigureNavigation(
            SchoolModel school,
            SchoolMemberModel member)
        {
            // Reset navigation permissions
            lnkSchoolMembers.Visible = false;

            lnkSchoolMembers.NavigateUrl = string.Empty;

            btnEditProfile.Visible = false;

            btnEditProfile.Enabled = false;

            canEditProfile = false;

            // Verify authorized membership
            if (school == null ||
                member == null ||
                school.SchoolID <= 0 ||
                school.SchoolID != currentSchoolId ||
                member.SchoolID != school.SchoolID ||
                member.UserID != SessionHelper.GetUserID() ||
                !member.IsActive)
            {
                return;
            }

            // =============================================
            // SCHOOL MEMBERS NAVIGATION
            // =============================================

            // Available to all active school members
            lnkSchoolMembers.NavigateUrl =
                "~/Pages/School/SchoolMembers.aspx?SchoolID=" +
                school.SchoolID.ToString(
                    CultureInfo.InvariantCulture);

            lnkSchoolMembers.Visible = true;

            // Dynamic tooltip
            lnkSchoolMembers.ToolTip =
                member.IsPrimary
                    ? "View and manage school members"
                    : "View school members";


            // =============================================
            // EDIT SCHOOL PROFILE PERMISSION
            // =============================================

            bool isPending =
                string.Equals(
                    (school.VerificationStatus ??
                        string.Empty).Trim(),
                    "Pending",
                    StringComparison.OrdinalIgnoreCase);

            // Only active primary representative can
            // edit a pending school profile.
            canEditProfile =
                member.IsPrimary &&
                member.IsActive &&
                isPending;

            btnEditProfile.Visible = canEditProfile;

            btnEditProfile.Enabled = canEditProfile;
        }


        // =====================================================
        // EDIT PROFILE BUTTON
        // =====================================================

        protected void btnEditProfile_Click(
            object sender,
            EventArgs e)
        {
            // Verify authenticated session
            if (!isAuthorized ||
                !IsPostBack ||
                !SessionHelper.IsLoggedIn() ||
                !SessionHelper.HasRole(
                    "School Representative"))
            {
                Response.StatusCode = 403;

                ShowMessage(
                    "Access denied.",
                    false);

                return;
            }

            // Verify original profile school ID
            object savedSchoolId =
                ViewState["ProfileSchoolID"];

            if (!(savedSchoolId is int) ||
                (int)savedSchoolId != currentSchoolId ||
                currentSchoolId <= 0)
            {
                ShowMessage(
                    "Invalid school selection.",
                    false);

                return;
            }

            // Permission was refreshed during Page_Load
            if (!canEditProfile)
            {
                Response.StatusCode = 403;

                ShowMessage(
                    "You are not authorized to edit this school profile.",
                    false);

                return;
            }

            // Dynamic edit profile URL
            string url =
                ResolveUrl(
                    "~/Pages/School/EditSchoolProfile.aspx") +
                "?SchoolID=" +
                currentSchoolId.ToString(
                    CultureInfo.InvariantCulture);

            Response.Redirect(url, false);

            Context.ApplicationInstance.CompleteRequest();

            return;
        }


        // =====================================================
        // DISPLAY SAFE DATABASE VALUES
        // =====================================================

        private string DisplayValue(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "—";
            }

            return Server.HtmlEncode(value.Trim());
        }


        // =====================================================
        // FORMAT DATE
        // =====================================================

        private string FormatDate(DateTime? value)
        {
            if (!value.HasValue ||
                value.Value == DateTime.MinValue)
            {
                return "—";
            }

            return value.Value.ToString(
                "dd MMM yyyy",
                CultureInfo.InvariantCulture);
        }


        // =====================================================
        // DISPLAY SUCCESS OR ERROR MESSAGE
        // =====================================================

        private void ShowMessage(
            string message,
            bool success)
        {
            lblMessage.Visible = true;

            lblMessage.Text =
                Server.HtmlEncode(message);

            lblMessage.CssClass = success
                ? "nx-profile-message nx-profile-success"
                : "nx-profile-message";
        }


        // =====================================================
        // PREVENT UNAUTHORIZED PAGE RENDERING
        // =====================================================

        protected override void Render(
            HtmlTextWriter writer)
        {
            if (!isAuthorized)
            {
                return;
            }

            base.Render(writer);
        }
    }
}