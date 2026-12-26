using System;
using System.Data;
using System.Globalization;
using System.Web;
using System.Web.UI;
using NirmaanX.Web.BLL;
using NirmaanX.Web.Helpers;

namespace NirmaanX.Web.Pages.School
{
    public partial class SchoolApprovalQueue : ProtectedPage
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

            isAuthorized = HasReviewerAccess();

            pnlApprovalQueue.Visible = false;

            pnlSchoolRecords.Visible = false;

            pnlEmptyQueue.Visible = false;

            // Records are loaded directly from the database.

            pnlApprovalQueue.EnableViewState = false;
        }


        // =====================================================
        // VALIDATE REVIEWER ACCESS
        // =====================================================

        private bool HasReviewerAccess()
        {
            if (!SessionHelper.IsLoggedIn())
            {
                return false;
            }

            if (SessionHelper.GetUserID() <= 0)
            {
                return false;
            }

            bool isAdministrator =
                SessionHelper.HasRole("Administrator");

            bool isVerifier =
                SessionHelper.HasRole("Verifier");

            return isAdministrator || isVerifier;
        }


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

            // Reset previous page information

            ResetPageState();

            // Validate authorization

            if (!isAuthorized || !HasReviewerAccess())
            {
                pnlApprovalQueue.Visible = false;

                return;
            }

            // Retrieve current database records

            LoadSchoolApprovalQueue();
        }


        // =====================================================
        // BIND REVIEWER ROLE
        // =====================================================

        private void BindReviewerRole()
        {
            if (SessionHelper.HasRole("Administrator"))
            {
                lblReviewerRole.Text =
                    "Administrator";

                return;
            }

            if (SessionHelper.HasRole("Verifier"))
            {
                lblReviewerRole.Text =
                    "Verifier";

                return;
            }

            lblReviewerRole.Text = string.Empty;
        }


        // =====================================================
        // LOAD SCHOOL APPROVAL QUEUE
        // =====================================================

        private void LoadSchoolApprovalQueue()
        {
            try
            {
                // Verify authenticated reviewer

                if (!HasReviewerAccess())
                {
                    pnlApprovalQueue.Visible = false;

                    return;
                }

                // Declare output parameters

                DataTable schools;

                string message;

                // Retrieve authorized school records

                bool success =
                    schoolBLL.TryGetSchoolApprovalQueue(
                        out schools,
                        out message);

                // Handle unsuccessful operation

                if (!success)
                {
                    ShowMessage(
                        string.IsNullOrWhiteSpace(message)
                            ? "Unable to retrieve school approval records."
                            : message);

                    return;
                }

                // Validate database response

                if (schools == null)
                {
                    ShowMessage(
                        "School approval information is currently unavailable.");

                    return;
                }

                // Bind authenticated reviewer role

                BindReviewerRole();

                // Bind dynamic statistics

                BindApprovalStatistics(schools);

                // Handle empty approval queue

                if (schools.Rows.Count == 0)
                {
                    ShowEmptyQueue();
                }
                else
                {
                    BindSchoolRecords(schools);
                }

                // Display authorized content

                pnlApprovalQueue.Visible = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "SchoolApprovalQueue.LoadSchoolApprovalQueue: {0}",
                    ex.GetType().Name);

                ResetPageState();

                ShowMessage(
                    "Unable to load the school approval queue. Please try again later.");
            }
        }


        // =====================================================
        // BIND DYNAMIC APPROVAL STATISTICS
        // =====================================================

        private void BindApprovalStatistics(
            DataTable schools)
        {
            int totalSchools = schools.Rows.Count;

            int pendingSchools = 0;

            int approvedSchools = 0;

            int rejectedSchools = 0;

            int changesRequestedSchools = 0;

            foreach (DataRow row in schools.Rows)
            {
                string verificationStatus =
                    Convert.ToString(
                        row["VerificationStatus"]).Trim();

                switch (
                    verificationStatus.ToUpperInvariant())
                {
                    case "PENDING":

                        pendingSchools++;

                        break;

                    case "APPROVED":

                        approvedSchools++;

                        break;

                    case "REJECTED":

                        rejectedSchools++;

                        break;

                    case "CHANGESREQUESTED":

                        changesRequestedSchools++;

                        break;
                }
            }

            // Total school registrations

            lblTotalSchools.Text =
                totalSchools.ToString(
                    CultureInfo.InvariantCulture);

            // Pending schools

            lblPendingSchools.Text =
                pendingSchools.ToString(
                    CultureInfo.InvariantCulture);

            // Approved schools

            lblApprovedSchools.Text =
                approvedSchools.ToString(
                    CultureInfo.InvariantCulture);

            // Rejected schools

            lblRejectedSchools.Text =
                rejectedSchools.ToString(
                    CultureInfo.InvariantCulture);

            // Changes requested schools

            lblChangesRequestedSchools.Text =
                changesRequestedSchools.ToString(
                    CultureInfo.InvariantCulture);
        }


        // =====================================================
        // BIND SCHOOL RECORDS TO REPEATER
        // =====================================================

        private void BindSchoolRecords(
            DataTable schools)
        {
            if (schools == null ||
                schools.Rows.Count == 0)
            {
                ShowEmptyQueue();

                return;
            }

            // Hide empty state

            pnlEmptyQueue.Visible = false;

            // Bind authorized database records

            rptApprovalSchools.DataSource = schools;

            rptApprovalSchools.DataBind();

            // Display school records

            pnlSchoolRecords.Visible = true;
        }


        // =====================================================
        // DISPLAY EMPTY APPROVAL QUEUE
        // =====================================================

        private void ShowEmptyQueue()
        {
            rptApprovalSchools.DataSource = null;

            rptApprovalSchools.DataBind();

            pnlSchoolRecords.Visible = false;

            pnlEmptyQueue.Visible = true;
        }


        // =====================================================
        // RESET PAGE STATE
        // =====================================================

        private void ResetPageState()
        {
            // Reset message

            lblMessage.Visible = false;

            lblMessage.Text = string.Empty;

            // Reset reviewer role

            lblReviewerRole.Text = string.Empty;

            // Reset statistics

            lblTotalSchools.Text = "0";

            lblPendingSchools.Text = "0";

            lblApprovedSchools.Text = "0";

            lblRejectedSchools.Text = "0";

            lblChangesRequestedSchools.Text = "0";

            // Reset panels

            pnlApprovalQueue.Visible = false;

            pnlSchoolRecords.Visible = false;

            pnlEmptyQueue.Visible = false;

            // Clear existing records

            rptApprovalSchools.DataSource = null;

            rptApprovalSchools.DataBind();
        }


        // =====================================================
        // DISPLAY ERROR MESSAGE
        // =====================================================

        private void ShowMessage(string message)
        {
            pnlApprovalQueue.Visible = false;

            lblMessage.Visible = true;

            lblMessage.CssClass =
                "nx-aq-message alert alert-danger d-block";

            lblMessage.Text =
                HttpUtility.HtmlEncode(message);
        }


        // =====================================================
        // PREVENT UNAUTHORIZED CONTENT RENDERING
        // =====================================================

        protected override void Render(
            HtmlTextWriter writer)
        {
            if (!isAuthorized || !HasReviewerAccess())
            {
                pnlApprovalQueue.Visible = false;

                pnlSchoolRecords.Visible = false;

                pnlEmptyQueue.Visible = false;
            }

            base.Render(writer);
        }
    }
}