using System;
using System.Data;
using System.Globalization;
using System.Web;
using NirmaanX.Web.BLL;
using NirmaanX.Web.Helpers;

namespace NirmaanX.Web.Pages.School
{
    public partial class SchoolApprovalDetails : ProtectedPage
    {
        // =====================================================
        // BUSINESS LOGIC LAYER
        // =====================================================

        private readonly SchoolBLL schoolBLL =
            new SchoolBLL();


        // =====================================================
        // PAGE VARIABLES
        // =====================================================

        private int schoolId;

        private byte[] originalVersion;

        private bool canReview;


        // =====================================================
        // ALLOWED ROLES
        // =====================================================

        protected override string[] AllowedRoles
        {
            get
            {
                return new string[]
                {
                    "Administrator",
                    "Verifier"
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
                    SessionHelper.GetUserID().ToString(
                        CultureInfo.InvariantCulture);
            }

            base.OnInit(e);
        }


        // =====================================================
        // VALIDATE REVIEWER ACCESS
        // =====================================================

        private bool HasAccess()
        {
            return SessionHelper.IsLoggedIn()

                && SessionHelper.GetUserID() > 0

                && (
                    SessionHelper.HasRole("Administrator")

                    ||

                    SessionHelper.HasRole("Verifier")
                );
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

            // Reset page visibility

            lblMessage.Visible = false;

            pnlApprovalDetails.Visible = false;

            SetActions(false);

            // Validate reviewer authorization

            if (!HasAccess())
            {
                return;
            }

            // Retrieve school ID from URL

            string[] ids =
                Request.QueryString.GetValues("SchoolID");

            // Validate school ID

            if (ids == null ||
                ids.Length != 1 ||
                !int.TryParse(
                    ids[0],
                    NumberStyles.None,
                    CultureInfo.InvariantCulture,
                    out schoolId) ||
                schoolId <= 0)
            {
                ShowMessage(
                    "Invalid school ID. Open the school from the approval queue.",
                    false);

                return;
            }

            // Retrieve original record version on postback

            if (IsPostBack)
            {
                originalVersion =
                    ViewState["ReviewVersion"] as byte[];

                if (!object.Equals(
                        ViewState["ReviewSchoolID"],
                        schoolId)

                    || originalVersion == null

                    || originalVersion.Length != 8)
                {
                    ShowMessage(
                        "Review expired. Reopen this school from the approval queue.",
                        false);

                    return;
                }
            }

            // Retrieve current database information

            LoadDetails();
        }


        // =====================================================
        // LOAD SCHOOL APPROVAL DETAILS
        // =====================================================

        private void LoadDetails()
        {
            SetActions(false);

            pnlApprovalDetails.Visible = false;

            pnlReadOnly.Visible = false;

            try
            {
                DataRow row;

                string message;

                // Retrieve authorized school details

                bool success =
                    schoolBLL.TryGetSchoolApprovalDetails(
                        schoolId,
                        out row,
                        out message);

                // Validate database result

                if (!success ||
                    row == null ||
                    Convert.ToInt32(
                        row["SchoolID"]) != schoolId)
                {
                    ShowMessage(
                        string.IsNullOrWhiteSpace(message)
                            ? "School not found or access denied."
                            : message,
                        false);

                    return;
                }

                // Bind school details

                BindDetails(row);

                pnlApprovalDetails.Visible = true;

                // Retrieve verification status

                string status =
                    Convert.ToString(
                        row["VerificationStatus"]).Trim();

                // Allow decisions only for pending schools

                if (!string.Equals(
                        status,
                        "Pending",
                        StringComparison.OrdinalIgnoreCase))
                {
                    ReadOnlyNotice(
                        "This registration is no longer pending. "
                        + "Review actions are unavailable.");

                    return;
                }

                // Retrieve database RowVersion

                byte[] current =
                    row["RowVersion"] as byte[];

                if (current == null ||
                    current.Length != 8)
                {
                    ReadOnlyNotice(
                        "The record version is unavailable. "
                        + "Reopen the school from the approval queue.");

                    return;
                }

                // Preserve the original version on first load

                if (!IsPostBack)
                {
                    originalVersion =
                        (byte[])current.Clone();

                    ViewState["ReviewSchoolID"] =
                        schoolId;

                    ViewState["ReviewVersion"] =
                        originalVersion;
                }
                else
                {
                    // Detect concurrent database changes

                    if (Convert.ToBase64String(
                            originalVersion)

                        != Convert.ToBase64String(
                            current))
                    {
                        ReadOnlyNotice(
                            "The school information changed after you opened it. "
                            + "Reopen the school from the approval queue before reviewing.");

                        return;
                    }
                }

                // Enable authorized review actions

                SetActions(true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "School approval details error: {0}",
                    ex.GetType().Name);

                pnlApprovalDetails.Visible = false;

                SetActions(false);

                ShowMessage(
                    "Unable to display this registration. "
                    + "Please reopen it from the approval queue.",
                    false);
            }
        }


        // =====================================================
        // BIND SCHOOL DETAILS
        // =====================================================

        private void BindDetails(DataRow row)
        {
            // =============================================
            // REVIEWER INFORMATION
            // =============================================

            lblReviewerRole.Text =
                SessionHelper.HasRole("Administrator")
                    ? "Administrator"
                    : "Verifier";


            // =============================================
            // SCHOOL BASIC INFORMATION
            // =============================================

            lblSchoolName.Text =
                Display(row["SchoolName"]);

            lblUDISECode.Text =
                Display(row["UDISECode"]);

            lblSchoolType.Text =
                Display(row["SchoolType"]);

            lblContactNumber.Text =
                Display(row["ContactNumber"]);

            lblCreatedAt.Text =
                DateText(row["CreatedAt"]);

            lblUpdatedAt.Text =
                DateText(row["UpdatedAt"]);


            // =============================================
            // SCHOOL ADDRESS
            // =============================================

            lblAddress.Text =
                Display(row["Address"]);

            lblVillageOrCity.Text =
                Display(row["VillageOrCity"]);

            lblTaluka.Text =
                Display(row["Taluka"]);

            lblDistrict.Text =
                Display(row["District"]);

            lblState.Text =
                Display(row["State"]);

            lblPincode.Text =
                Display(row["Pincode"]);


            // =============================================
            // PRIMARY REPRESENTATIVE
            // =============================================

            lblRepresentativeName.Text =
                Display(row["RepresentativeName"]);

            lblDesignation.Text =
                Display(row["Designation"]);

            lblRepresentativeJoinedAt.Text =
                DateText(row["RepresentativeJoinedAt"]);


            // =============================================
            // VERIFICATION STATUS
            // =============================================

            string status =
                Convert.ToString(
                    row["VerificationStatus"])
                .Trim()
                .ToUpperInvariant();

            string css;

            switch (status)
            {
                case "PENDING":

                    lblVerificationStatus.Text =
                        "Pending";

                    css = "pending";

                    break;


                case "APPROVED":

                    lblVerificationStatus.Text =
                        "Approved";

                    css = "approved";

                    break;


                case "REJECTED":

                    lblVerificationStatus.Text =
                        "Rejected";

                    css = "rejected";

                    break;


                case "CHANGESREQUESTED":

                    lblVerificationStatus.Text =
                        "Changes Requested";

                    css = "changes";

                    break;


                default:

                    lblVerificationStatus.Text =
                        "Unknown";

                    css = "unknown";

                    break;
            }

            lblVerificationStatus.CssClass =
                "nx-ad-status nx-ad-" + css;
        }


        // =====================================================
        // FORMAT DISPLAY VALUES
        // =====================================================

        private static string Display(
            object value)
        {
            string text =
                Convert.ToString(value).Trim();

            return text.Length == 0
                ? "—"
                : HttpUtility.HtmlEncode(text);
        }


        // =====================================================
        // FORMAT DATABASE DATES
        // =====================================================

        private static string DateText(
            object value)
        {
            return value is DateTime

                ? ((DateTime)value).ToString(
                    "dd MMM yyyy, hh:mm tt",
                    CultureInfo.InvariantCulture)

                : Display(value);
        }


        // =====================================================
        // ENABLE OR DISABLE REVIEW ACTIONS
        // =====================================================

        private void SetActions(bool enabled)
        {
            canReview = enabled;

            pnlReviewActions.Visible = enabled;

            txtReviewRemarks.Enabled = enabled;

            btnApprove.Enabled = enabled;

            btnReject.Enabled = enabled;

            btnRequestChanges.Enabled = enabled;
        }


        // =====================================================
        // DISPLAY READ ONLY INFORMATION
        // =====================================================

        private void ReadOnlyNotice(
            string text)
        {
            SetActions(false);

            pnlReadOnly.Visible = true;

            lblReadOnlyMessage.Text =
                HttpUtility.HtmlEncode(text);
        }


        // =====================================================
        // APPROVE SCHOOL BUTTON
        // =====================================================

        protected void btnApprove_Click(
            object sender,
            EventArgs e)
        {
            SubmitReview("Approved");
        }


        // =====================================================
        // REJECT SCHOOL BUTTON
        // =====================================================

        protected void btnReject_Click(
            object sender,
            EventArgs e)
        {
            SubmitReview("Rejected");
        }


        // =====================================================
        // REQUEST CHANGES BUTTON
        // =====================================================

        protected void btnRequestChanges_Click(
            object sender,
            EventArgs e)
        {
            SubmitReview("ChangesRequested");
        }


        // =====================================================
        // SUBMIT SCHOOL REVIEW DECISION
        // =====================================================

        private void SubmitReview(
            string decision)
        {
            // Validate server-side authorization

            if (!IsPostBack ||
                !canReview ||
                !HasAccess() ||
                originalVersion == null)
            {
                return;
            }

            // Retrieve reviewer remarks

            string remarks =
                txtReviewRemarks.Text
                .Replace("\r\n", "\n")
                .Trim();

            // Validate remarks

            if (remarks.Length > 500 ||
                (decision != "Approved" &&
                 remarks.Length == 0))
            {
                ShowMessage(
                    remarks.Length > 500

                        ? "Use at most 500 characters."

                        : "Please explain the rejection or requested changes.",

                    false);

                txtReviewRemarks.Focus();

                return;
            }

            // Disable further review actions

            SetActions(false);

            string message;

            // Execute review through BLL

            bool saved =
                schoolBLL.TryReviewSchoolRegistration(
                    schoolId,
                    decision,
                    remarks,
                    originalVersion,
                    out message);

            // Remove consumed ViewState values

            ViewState.Remove("ReviewVersion");

            ViewState.Remove("ReviewSchoolID");

            // Handle unsuccessful decision

            if (!saved)
            {
                ReadOnlyNotice(
                    "Reopen the school from the approval queue "
                    + "to check its current status before retrying.");

                ShowMessage(message, false);

                return;
            }

            // Clear remarks

            txtReviewRemarks.Text =
                string.Empty;

            // Store success message temporarily

            string key =
                "ReviewSaved:" +
                schoolId.ToString(
                    CultureInfo.InvariantCulture);

            Session[key] = message;

            // Redirect after successful decision
            // to prevent duplicate form submission

            Response.Redirect(
                ResolveUrl(
                    "~/Pages/School/SchoolApprovalDetails.aspx?SchoolID="

                    + schoolId.ToString(
                        CultureInfo.InvariantCulture)),
                false);

            Context.ApplicationInstance.CompleteRequest();

            return;
        }


        // =====================================================
        // PRE-RENDER AUTHORIZATION AND SUCCESS MESSAGE
        // =====================================================

        protected override void OnPreRender(
            EventArgs e)
        {
            // Prevent unauthorized content display

            if (!HasAccess())
            {
                pnlApprovalDetails.Visible = false;

                lblMessage.Visible = false;
            }
            else if (!IsPostBack &&
                     pnlApprovalDetails.Visible)
            {
                // Retrieve success message after redirect

                string key =
                    "ReviewSaved:" +
                    schoolId.ToString(
                        CultureInfo.InvariantCulture);

                string success =
                    Session[key] as string;

                Session.Remove(key);

                if (!string.IsNullOrEmpty(success))
                {
                    ShowMessage(success, true);
                }
            }

            base.OnPreRender(e);
        }


        // =====================================================
        // DISPLAY SUCCESS OR ERROR MESSAGE
        // =====================================================

        private void ShowMessage(
            string message,
            bool success)
        {
            lblMessage.Text =
                HttpUtility.HtmlEncode(message);

            lblMessage.CssClass = success

                ? "nx-ad-message nx-ad-success"

                : "nx-ad-message nx-ad-error";

            lblMessage.Visible = true;
        }
    }
}