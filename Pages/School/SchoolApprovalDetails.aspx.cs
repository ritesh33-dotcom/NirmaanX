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
        private readonly SchoolBLL schoolBLL = new SchoolBLL();
        private int schoolId;
        private byte[] originalVersion;
        private bool canReview;

        protected override string[] AllowedRoles
        {
            get { return new[] { "Administrator", "Verifier" }; }
        }

        protected override void OnInit(EventArgs e)
        {
            if (SessionHelper.IsLoggedIn())
            {
                ViewStateUserKey = Session.SessionID + ":" +
                    SessionHelper.GetUserID().ToString(CultureInfo.InvariantCulture);
            }
            base.OnInit(e);
        }

        private bool HasAccess()
        {
            return SessionHelper.IsLoggedIn() && SessionHelper.GetUserID() > 0 &&
                (SessionHelper.HasRole("Administrator") || SessionHelper.HasRole("Verifier"));
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            lblMessage.Visible = false;
            pnlApprovalDetails.Visible = false;
            SetActions(false);

            if (!HasAccess()) return;

            string[] ids = Request.QueryString.GetValues("SchoolID");
            if (ids == null || ids.Length != 1 ||
                !int.TryParse(ids[0], NumberStyles.None, CultureInfo.InvariantCulture, out schoolId)
                || schoolId <= 0)
            {
                ShowMessage("Invalid school ID. Open the school from the approval queue.", false);
                return;
            }

            if (IsPostBack)
            {
                // Never replace the version the reviewer saw with a fresh database version.
                originalVersion = ViewState["ReviewVersion"] as byte[];
                if (!object.Equals(ViewState["ReviewSchoolID"], schoolId) ||
                    originalVersion == null || originalVersion.Length != 8)
                {
                    ShowMessage("Review expired. Reopen this school from the queue.", false);
                    return;
                }
            }
            LoadDetails();
        }

        private void LoadDetails()
        {
            SetActions(false);
            pnlApprovalDetails.Visible = false;
            pnlReadOnly.Visible = false;
            try
            {
                DataRow row;
                string message;
                if (!schoolBLL.TryGetSchoolApprovalDetails(schoolId, out row, out message)
                    || row == null || Convert.ToInt32(row["SchoolID"]) != schoolId)
                {
                    ShowMessage(string.IsNullOrWhiteSpace(message)
                        ? "School not found or access denied." : message, false);
                    return;
                }

                BindDetails(row);
                // Allow viewing history even when the review actions are read-only.
                lnkApprovalHistory.NavigateUrl = "~/Pages/School/SchoolApprovalHistory.aspx?SchoolID=" +
                    schoolId.ToString(CultureInfo.InvariantCulture);
                lnkApprovalHistory.Visible = true;
                pnlApprovalDetails.Visible = true;
                string status = Convert.ToString(row["VerificationStatus"]).Trim();
                if (!string.Equals(status, "Pending", StringComparison.OrdinalIgnoreCase))
                {
                    ReadOnlyNotice("This registration is no longer pending. Review actions are unavailable.");
                    return;
                }

                byte[] current = row["RowVersion"] as byte[];
                if (current == null || current.Length != 8)
                {
                    ReadOnlyNotice("The record version is unavailable. Reopen the school from the queue.");
                    return;
                }

                if (!IsPostBack)
                {
                    originalVersion = (byte[])current.Clone();
                    ViewState["ReviewSchoolID"] = schoolId;
                    ViewState["ReviewVersion"] = originalVersion;
                }
                else if (Convert.ToBase64String(originalVersion) != Convert.ToBase64String(current))
                {
                    ReadOnlyNotice("The school changed after you opened it. Reopen it from the queue before deciding.");
                    return;
                }
                SetActions(true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("School approval details: {0}", ex.GetType().Name);
                pnlApprovalDetails.Visible = false;
                SetActions(false);
                ShowMessage("Unable to display this registration. Please reopen it from the queue.", false);
            }
        }

        private void BindDetails(DataRow row)
        {
            lblReviewerRole.Text = SessionHelper.HasRole("Administrator") ? "Administrator" : "Verifier";
            lblSchoolName.Text = Display(row["SchoolName"]);
            lblUDISECode.Text = Display(row["UDISECode"]);
            lblSchoolType.Text = Display(row["SchoolType"]);
            lblContactNumber.Text = Display(row["ContactNumber"]);
            lblCreatedAt.Text = DateText(row["CreatedAt"]);
            lblUpdatedAt.Text = DateText(row["UpdatedAt"]);
            lblAddress.Text = Display(row["Address"]);
            lblVillageOrCity.Text = Display(row["VillageOrCity"]);
            lblTaluka.Text = Display(row["Taluka"]);
            lblDistrict.Text = Display(row["District"]);
            lblState.Text = Display(row["State"]);
            lblPincode.Text = Display(row["Pincode"]);
            lblRepresentativeName.Text = Display(row["RepresentativeName"]);
            lblDesignation.Text = Display(row["Designation"]);
            lblRepresentativeJoinedAt.Text = DateText(row["RepresentativeJoinedAt"]);

            string status = Convert.ToString(row["VerificationStatus"]).Trim().ToUpperInvariant();
            string css;
            switch (status)
            {
                case "PENDING": lblVerificationStatus.Text = "Pending"; css = "pending"; break;
                case "APPROVED": lblVerificationStatus.Text = "Approved"; css = "approved"; break;
                case "REJECTED": lblVerificationStatus.Text = "Rejected"; css = "rejected"; break;
                case "CHANGESREQUESTED": lblVerificationStatus.Text = "Changes Requested"; css = "changes"; break;
                default: lblVerificationStatus.Text = "Unknown"; css = "unknown"; break;
            }
            lblVerificationStatus.CssClass = "nx-ad-status nx-ad-" + css;
        }

        private static string Display(object value)
        {
            string text = Convert.ToString(value).Trim();
            return text.Length == 0 ? "—" : HttpUtility.HtmlEncode(text);
        }

        private static string DateText(object value)
        {
            return value is DateTime
                ? ((DateTime)value).ToString("dd MMM yyyy, hh:mm tt", CultureInfo.InvariantCulture)
                : Display(value);
        }

        private void SetActions(bool enabled)
        {
            canReview = enabled;
            pnlReviewActions.Visible = enabled;
            txtReviewRemarks.Enabled = enabled;
            btnApprove.Enabled = enabled;
            btnReject.Enabled = enabled;
            btnRequestChanges.Enabled = enabled;
        }

        private void ReadOnlyNotice(string text)
        {
            SetActions(false);
            pnlReadOnly.Visible = true;
            lblReadOnlyMessage.Text = HttpUtility.HtmlEncode(text);
        }

        protected void btnApprove_Click(object sender, EventArgs e)
        {
            SubmitReview("Approved");
        }

        protected void btnReject_Click(object sender, EventArgs e)
        {
            SubmitReview("Rejected");
        }

        protected void btnRequestChanges_Click(object sender, EventArgs e)
        {
            SubmitReview("ChangesRequested");
        }

        private void SubmitReview(string decision)
        {
            if (!IsPostBack || !canReview || !HasAccess() || originalVersion == null) return;

            string remarks = txtReviewRemarks.Text.Replace("\r\n", "\n").Trim();
            if (remarks.Length > 500 || (decision != "Approved" && remarks.Length == 0))
            {
                ShowMessage(remarks.Length > 500 ? "Use at most 500 characters."
                    : "Please explain the rejection or requested changes.", false);
                txtReviewRemarks.Focus();
                return;
            }

            SetActions(false);
            string message;
            bool saved = schoolBLL.TryReviewSchoolRegistration(
                schoolId, decision, remarks, originalVersion, out message);

            ViewState.Remove("ReviewVersion");
            ViewState.Remove("ReviewSchoolID");
            if (!saved)
            {
                ReadOnlyNotice("Reopen the school from the queue to check its current status before retrying.");
                ShowMessage(message, false);
                return;
            }

            txtReviewRemarks.Text = string.Empty;
            // Redirect to a fresh GET so refresh cannot submit the same decision again.
            string key = "ReviewSaved:" + schoolId.ToString(CultureInfo.InvariantCulture);
            Session[key] = message;
            Response.Redirect(ResolveUrl("~/Pages/School/SchoolApprovalDetails.aspx?SchoolID=" +
                schoolId.ToString(CultureInfo.InvariantCulture)), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected override void OnPreRender(EventArgs e)
        {
            if (!HasAccess())
            {
                pnlApprovalDetails.Visible = false;
                lblMessage.Visible = false;
            }
            else if (!IsPostBack && pnlApprovalDetails.Visible)
            {
                string key = "ReviewSaved:" + schoolId.ToString(CultureInfo.InvariantCulture);
                string success = Session[key] as string;
                Session.Remove(key);
                if (!string.IsNullOrEmpty(success)) ShowMessage(success, true);
            }
            base.OnPreRender(e);
        }

        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = HttpUtility.HtmlEncode(message);
            lblMessage.CssClass = success ? "nx-ad-message nx-ad-success" : "nx-ad-message nx-ad-error";
            lblMessage.Visible = true;
        }
    }
}