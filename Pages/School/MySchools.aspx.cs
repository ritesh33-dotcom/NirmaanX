using System;
using System.Data;
using System.Globalization;
using System.Web;
using System.Web.UI;
using NirmaanX.Web.BLL;
using NirmaanX.Web.Helpers;

namespace NirmaanX.Web.Pages.School
{
    public partial class MySchools : ProtectedPage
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
                pnlMySchools.Visible = false;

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
            // Prevent private information caching
            Response.Cache.SetCacheability(
                HttpCacheability.NoCache);

            Response.Cache.SetNoStore();

            if (!isAuthorized)
            {
                return;
            }

            // Reset previous page information
            ResetPageState();

            // Verify authenticated user
            int currentUserId =
                SessionHelper.GetUserID();

            if (currentUserId <= 0)
            {
                ShowMessage(
                    "Invalid user session. Please log in again.",
                    false);

                return;
            }

            // Retrieve latest authorized schools
            bool loaded = LoadMySchools();

            if (!loaded)
            {
                return;
            }

            // Display registration success notification
            if (!IsPostBack)
            {
                DisplayRegistrationSuccess();
            }
        }


        // =====================================================
        // DISPLAY REGISTRATION SUCCESS NOTIFICATION
        // =====================================================

        private void DisplayRegistrationSuccess()
        {
            string successMessage =
                Session["SchoolRegistrationSuccess"]
                as string;

            if (string.IsNullOrWhiteSpace(successMessage))
            {
                return;
            }

            // Remove notification after displaying once
            Session.Remove("SchoolRegistrationSuccess");

            ShowMessage(
                successMessage,
                true);
        }


        // =====================================================
        // RESET PAGE STATE
        // =====================================================

        private void ResetPageState()
        {
            // Reset notifications
            lblMessage.Visible = false;

            lblMessage.Text = string.Empty;

            // Hide content until authorization is verified
            pnlMySchools.Visible = false;

            pnlSchoolList.Visible = false;

            pnlEmptySchools.Visible = false;

            // Reset counters
            ResetStatistics();

            // Clear previous school records
            rptSchools.DataSource = null;

            rptSchools.DataBind();
        }


        // =====================================================
        // LOAD AUTHORIZED SCHOOLS
        // =====================================================

        private bool LoadMySchools()
        {
            try
            {
                // Verify authenticated session
                if (!isAuthorized ||
                    !SessionHelper.IsLoggedIn() ||
                    !SessionHelper.HasRole(
                        "School Representative"))
                {
                    ShowMessage(
                        "You are not authorized to access this page.",
                        false);

                    return false;
                }

                DataTable schools;

                string message;

                // Retrieve school information through BLL
                bool success =
                    schoolBLL.TryGetMySchools(
                        out schools,
                        out message);

                if (!success)
                {
                    ShowMessage(
                        string.IsNullOrWhiteSpace(message)
                            ? "Unable to load your schools."
                            : message,
                        false);

                    return false;
                }

                // Validate database response
                if (schools == null)
                {
                    ShowMessage(
                        "School information is currently unavailable.",
                        false);

                    return false;
                }

                // Display empty state
                if (schools.Rows.Count == 0)
                {
                    DisplayEmptyState();

                    return true;
                }

                // Verify authorized school records
                if (!ValidateSchoolRecords(schools))
                {
                    ShowMessage(
                        "Unable to verify school membership information.",
                        false);

                    return false;
                }

                // Calculate latest statistics
                BindSchoolStatistics(schools);

                // Bind latest school records
                BindSchoolCards(schools);

                // Display authorized content
                pnlMySchools.Visible = true;

                pnlSchoolList.Visible = true;

                pnlEmptySchools.Visible = false;

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "MySchools page loading error: {0}",
                    ex.GetType().Name);

                ResetPageState();

                ShowMessage(
                    "An unexpected error occurred while loading " +
                    "your schools. Please try again.",
                    false);

                return false;
            }
        }


        // =====================================================
        // VALIDATE AUTHORIZED SCHOOL RECORDS
        // =====================================================

        private bool ValidateSchoolRecords(
            DataTable schools)
        {
            if (schools == null)
            {
                return false;
            }

            int currentUserId =
                SessionHelper.GetUserID();

            if (currentUserId <= 0)
            {
                return false;
            }

            // Required database columns
            string[] requiredColumns =
            {
                "SchoolID",
                "SchoolMemberID",
                "UserID",
                "SchoolName",
                "UDISECode",
                "SchoolType",
                "District",
                "Taluka",
                "State",
                "VerificationStatus",
                "Designation",
                "IsPrimary",
                "IsActive",
                "JoinedAt"
            };

            // Verify result structure
            foreach (string column in requiredColumns)
            {
                if (!schools.Columns.Contains(column))
                {
                    System.Diagnostics.Trace.TraceError(
                        "MySchools missing database column: {0}",
                        column);

                    return false;
                }
            }

            // Verify membership information
            foreach (DataRow row in schools.Rows)
            {
                if (row.IsNull("SchoolID") ||
                    row.IsNull("SchoolMemberID") ||
                    row.IsNull("UserID") ||
                    row.IsNull("IsActive") ||
                    row.IsNull("IsPrimary"))
                {
                    return false;
                }

                int schoolId =
                    Convert.ToInt32(
                        row["SchoolID"]);

                int schoolMemberId =
                    Convert.ToInt32(
                        row["SchoolMemberID"]);

                int memberUserId =
                    Convert.ToInt32(
                        row["UserID"]);

                bool isActive =
                    Convert.ToBoolean(
                        row["IsActive"]);

                // Validate identifiers
                if (schoolId <= 0 ||
                    schoolMemberId <= 0)
                {
                    return false;
                }

                // Verify current user's membership
                if (memberUserId != currentUserId)
                {
                    return false;
                }

                // Only active memberships are allowed
                if (!isActive)
                {
                    return false;
                }
            }

            return true;
        }


        // =====================================================
        // DYNAMIC SCHOOL STATISTICS
        // =====================================================

        private void BindSchoolStatistics(
            DataTable schools)
        {
            int totalSchools = schools.Rows.Count;

            int approvedSchools = 0;

            int pendingSchools = 0;

            int changesRequestedSchools = 0;

            foreach (DataRow row in schools.Rows)
            {
                string verificationStatus =
                    Convert.ToString(
                        row["VerificationStatus"]).Trim();

                switch (verificationStatus.ToUpperInvariant())
                {
                    case "APPROVED":

                        approvedSchools++;

                        break;


                    case "PENDING":

                        pendingSchools++;

                        break;


                    case "CHANGESREQUESTED":

                        changesRequestedSchools++;

                        break;


                    case "REJECTED":

                        // Included in total school count
                        break;
                }
            }

            // Total Schools
            lblTotalSchools.Text =
                totalSchools.ToString(
                    CultureInfo.InvariantCulture);

            // Approved Schools
            lblApprovedSchools.Text =
                approvedSchools.ToString(
                    CultureInfo.InvariantCulture);

            // Pending Schools
            lblPendingSchools.Text =
                pendingSchools.ToString(
                    CultureInfo.InvariantCulture);

            // Changes Requested Schools
            lblChangesRequestedSchools.Text =
                changesRequestedSchools.ToString(
                    CultureInfo.InvariantCulture);
        }


        // =====================================================
        // BIND DYNAMIC SCHOOL CARDS
        // =====================================================

        private void BindSchoolCards(
            DataTable schools)
        {
            if (schools == null ||
                schools.Rows.Count == 0)
            {
                DisplayEmptyState();

                return;
            }

            // Bind SQL Server records to Repeater
            rptSchools.DataSource = schools;

            rptSchools.DataBind();

            // Display school cards
            pnlSchoolList.Visible = true;

            // Hide empty state
            pnlEmptySchools.Visible = false;
        }


        // =====================================================
        // DISPLAY EMPTY SCHOOL STATE
        // =====================================================

        private void DisplayEmptyState()
        {
            // Clear school records
            rptSchools.DataSource = null;

            rptSchools.DataBind();

            // Reset statistics
            ResetStatistics();

            // Display main page
            pnlMySchools.Visible = true;

            // Hide school list
            pnlSchoolList.Visible = false;

            // Display empty state
            pnlEmptySchools.Visible = true;
        }


        // =====================================================
        // RESET SCHOOL STATISTICS
        // =====================================================

        private void ResetStatistics()
        {
            lblTotalSchools.Text = "0";

            lblApprovedSchools.Text = "0";

            lblPendingSchools.Text = "0";

            lblChangesRequestedSchools.Text = "0";
        }


        // =====================================================
        // DISPLAY SUCCESS OR ERROR NOTIFICATIONS
        // =====================================================

        private void ShowMessage(
            string message,
            bool success)
        {
            lblMessage.Visible = true;

            lblMessage.Text =
                Server.HtmlEncode(message);

            lblMessage.CssClass = success
                ? "nx-ms-message nx-ms-success"
                : "nx-ms-message";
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