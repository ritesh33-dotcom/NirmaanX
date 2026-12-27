using System;
using System.Data;
using System.Globalization;
using System.Web;
using NirmaanX.Web.BLL;
using NirmaanX.Web.Helpers;

namespace NirmaanX.Web.Pages.School
{
    public partial class SchoolApprovalHistory : ProtectedPage
    {
        private readonly SchoolBLL schoolBLL = new SchoolBLL();
        private const string RepresentativeRole = "School Representative";
        private const string Unavailable = "School history is unavailable or access was denied.";
        private int loadedForUserId;

        protected override string[] AllowedRoles
        {
            get { return new[] { RepresentativeRole, "Verifier", "Administrator" }; }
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

        private static bool HasAccess()
        {
            return SessionHelper.IsLoggedIn() && SessionHelper.GetUserID() > 0 &&
                (SessionHelper.HasRole(RepresentativeRole) ||
                 SessionHelper.HasRole("Verifier") ||
                 SessionHelper.HasRole("Administrator"));
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();

            HideHistory();
            pnlMessage.Visible = false;
            if (!HasAccess()) return;

            string[] ids = Request.QueryString.GetValues("SchoolID");
            int schoolId;
            if (ids == null || ids.Length != 1 ||
                !int.TryParse(ids[0], NumberStyles.None, CultureInfo.InvariantCulture, out schoolId) ||
                schoolId <= 0)
            {
                ShowError("Invalid school selection. Open the history from a school profile or approval details.");
                return;
            }

            // History controls have ViewState disabled. Reauthorize and bind on every request.
            try
            {
                loadedForUserId = SessionHelper.GetUserID();
                DataTable history;
                string message;
                if (!schoolBLL.TryGetSchoolApprovalHistory(schoolId, out history, out message))
                {
                    ShowError(string.IsNullOrWhiteSpace(message) ? Unavailable : message);
                    return;
                }

                if (history == null || history.Rows.Count == 0)
                {
                    // An authorized school normally has at least its registration event.
                    ShowError(Unavailable);
                    return;
                }

                DataRow summary = history.Rows[0];
                if (Convert.ToInt32(summary["SchoolID"], CultureInfo.InvariantCulture) != schoolId ||
                    !ConfigureBackLink(schoolId, ReadText(summary, "AccessMode")))
                {
                    ShowError(Unavailable);
                    return;
                }

                BindSummary(summary);
                BindTimeline(history);
                pnlHistory.Visible = true;
                lnkBack.Visible = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "School history page failed for school {0}: {1}", schoolId, ex.GetType().FullName);
                ShowError("Unable to display the school history. Please try again later.");
            }
        }

        private bool ConfigureBackLink(int schoolId, string mode)
        {
            string query = "?SchoolID=" + schoolId.ToString(CultureInfo.InvariantCulture);
            if (mode == "Representative" && SessionHelper.HasRole(RepresentativeRole))
            {
                lnkBack.Text = "Back to School Profile";
                lnkBack.NavigateUrl = "~/Pages/School/SchoolProfile.aspx" + query;
                return true;
            }

            if (mode == "Reviewer" &&
                (SessionHelper.HasRole("Verifier") || SessionHelper.HasRole("Administrator")))
            {
                lnkBack.Text = "Back to Approval Details";
                lnkBack.NavigateUrl = "~/Pages/School/SchoolApprovalDetails.aspx" + query;
                return true;
            }

            return false;
        }

        private static string ReadText(DataRow row, string column)
        {
            return Convert.ToString(row[column], CultureInfo.InvariantCulture).Trim();
        }

        private void BindSummary(DataRow row)
        {
            // The ASPX literals use Mode="Encode". The DAL already formats dates in IST.
            litSchoolName.Text = ReadText(row, "SchoolName");
            litUDISECode.Text = ReadText(row, "UDISECode");
            litRegisteredAt.Text = ReadText(row, "RegisteredAtText");
            litReviewCount.Text = ReadText(row, "ReviewCount");
            litResubmissionCount.Text = ReadText(row, "ResubmissionCount");

            string status = ReadText(row, "VerificationStatus");
            switch (status)
            {
                case "Approved":
                case "Pending":
                case "Rejected":
                    currentStatus.InnerText = status;
                    break;
                case "ChangesRequested":
                    currentStatus.InnerText = "Changes Requested";
                    break;
                default:
                    status = "Unknown";
                    currentStatus.InnerText = "Status unavailable";
                    break;
            }
            currentStatus.Attributes["data-status"] = status;
        }

        private void BindTimeline(DataTable history)
        {
            // Keep the DAL's chronological order, including ties between events.
            // Registration is an event even when there are zero reviews.
            DataView events = new DataView(history);
            events.RowFilter = "Kind IS NOT NULL AND Kind <> ''";
            pnlEmpty.Visible = events.Count == 0;
            pnlTimeline.Visible = events.Count > 0;
            rptTimeline.DataSource = events;
            rptTimeline.DataBind();
        }

        private void HideHistory()
        {
            pnlHistory.Visible = false;
            pnlTimeline.Visible = false;
            pnlEmpty.Visible = false;
            lnkBack.Visible = false;
        }

        private void ShowError(string message)
        {
            HideHistory();
            litMessage.Text = message;
            pnlMessage.Visible = true;
        }

        protected override void OnPreRender(EventArgs e)
        {
            if (!HasAccess() ||
                (loadedForUserId > 0 && loadedForUserId != SessionHelper.GetUserID()))
            {
                HideHistory();
                pnlMessage.Visible = false;
            }
            base.OnPreRender(e);
        }
    }
}