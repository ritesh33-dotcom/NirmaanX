using System;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using NirmaanX.Web.BLL;
using NirmaanX.Web.Helpers;
using NirmaanX.Web.Models;

namespace NirmaanX.Web.Pages.School
{
    public partial class SchoolProfile : ProtectedPage
    {
        private const string Role = "School Representative";
        private readonly SchoolBLL schoolBLL = new SchoolBLL();
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        protected override string[] AllowedRoles
        {
            get { return new[] { Role }; }
        }

        protected override void OnInit(EventArgs e)
        {
            if (SessionHelper.IsLoggedIn())
                ViewStateUserKey = Session.SessionID + ":" + SessionHelper.GetUserID().ToString(Inv);
            base.OnInit(e);
        }

        private static bool HasAccess()
        {
            return SessionHelper.IsLoggedIn() && SessionHelper.GetUserID() > 0
                && SessionHelper.HasRole(Role);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            lblMessage.Visible = false;
            pnlProfile.Visible = false;
            pnlCorrection.Visible = false;
            pnlRemarks.Visible = false;
            lnkEdit.Visible = false;
            if (!HasAccess()) return;

            string[] ids = Request.QueryString.GetValues("SchoolID");
            int schoolId;
            if (ids == null || ids.Length != 1 ||
                !int.TryParse(ids[0], NumberStyles.None, Inv, out schoolId) || schoolId <= 0)
            {
                ShowError("Open a school from My Schools to view its profile.");
                return;
            }

            try
            {
                SchoolModel school;
                SchoolMemberModel member;
                string representative, message;
                if (!schoolBLL.TryGetSchoolProfile(schoolId, out school, out member,
                    out representative, out message))
                {
                    ShowError(message);
                    return;
                }

                BindProfile(school, member, representative);
                pnlProfile.Visible = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("School profile lookup failed: {0}", ex.GetType().Name);
                ShowError("Unable to load the school profile. Please try again.");
            }
        }

        private void BindProfile(SchoolModel s, SchoolMemberModel member, string representative)
        {
            lblSchoolName.Text = Display(s.SchoolName);
            lblUDISECode.Text = Display(s.UDISECode);
            lblSchoolType.Text = Display(s.SchoolType);
            lblContactNumber.Text = Display(s.ContactNumber);
            lblCreatedAt.Text = FormatDate(s.CreatedAt);
            lblUpdatedAt.Text = FormatDate(s.UpdatedAt);
            lblAddress.Text = Display(s.Address);
            lblVillageOrCity.Text = Display(s.VillageOrCity);
            lblTaluka.Text = Display(s.Taluka);
            lblDistrict.Text = Display(s.District);
            lblState.Text = Display(s.State);
            lblPincode.Text = Display(s.Pincode);
            lblRepresentativeName.Text = Display(representative);
            lblDesignation.Text = Display(member.Designation);
            lblMembershipType.Text = member.IsPrimary ? "Primary representative" : "Member";
            lblJoinedAt.Text = FormatDate(member.JoinedAt);

            string query = "?SchoolID=" + s.SchoolID.ToString(Inv);
            string editUrl = "~/Pages/School/EditSchoolProfile.aspx" + query;
            lnkMembers.NavigateUrl = "~/Pages/School/SchoolMembers.aspx" + query;
            bool primary = member.IsActive && member.IsPrimary &&
                member.UserID == SessionHelper.GetUserID() && member.SchoolID == s.SchoolID;

            // The history DAL restricts member access to the active primary representative.
            lnkApprovalHistory.Visible = primary;
            if (primary)
                lnkApprovalHistory.NavigateUrl = "~/Pages/School/SchoolApprovalHistory.aspx" + query;

            switch ((s.VerificationStatus ?? string.Empty).Trim().ToUpperInvariant())
            {
                case "PENDING":
                    SetStatus("Pending", "pending");
                    lnkEdit.Visible = primary;
                    if (primary) lnkEdit.NavigateUrl = editUrl;
                    break;
                case "APPROVED":
                    SetStatus("Approved", "approved");
                    break;
                case "REJECTED":
                    SetStatus("Rejected", "rejected");
                    break;
                case "CHANGESREQUESTED":
                    SetStatus("Changes Requested", "changes");
                    BindCorrection(s, primary, editUrl);
                    break;
                default:
                    SetStatus("Status unavailable", "unknown");
                    break;
            }
        }

        private void BindCorrection(SchoolModel school, bool primary, string editUrl)
        {
            pnlCorrection.Visible = true;
            if (!primary)
            {
                litNotice.Text = "Please contact your school's primary representative to review the requested changes.";
                return;
            }

            DataRow request;
            string message;
            if (!schoolBLL.TryGetSchoolCorrectionRequest(school.SchoolID, out request, out message)
                || request == null)
            {
                litNotice.Text = string.IsNullOrWhiteSpace(message)
                    ? "Reviewer remarks are unavailable. Refresh this profile." : message;
                return;
            }

            byte[] version = request["RowVersion"] as byte[];
            if (Convert.ToInt32(request["SchoolID"], Inv) != school.SchoolID ||
                school.RowVersion == null || version == null || version.Length != 8 ||
                !version.SequenceEqual(school.RowVersion))
            {
                litNotice.Text = "This school record has changed. Refresh the profile before editing.";
                return;
            }

            string remarks = Convert.ToString(request["ReviewRemarks"], Inv).Trim();
            litRemarks.Text = remarks.Length == 0 ? "No remarks provided." : remarks;
            litReviewDate.Text = request.IsNull("ReviewedAt") ? "—" :
                Convert.ToDateTime(request["ReviewedAt"], Inv).AddMinutes(330)
                    .ToString("dd MMM yyyy, hh:mm tt", Inv) + " IST";
            litNotice.Text = "Review the remarks below before editing your school details.";
            // Navigation only. The edit page must authorize and validate the save independently.
            lnkCorrection.NavigateUrl = editUrl;
            pnlRemarks.Visible = true;
        }

        private void SetStatus(string text, string css)
        {
            lblVerificationStatus.Text = text;
            lblVerificationStatus.CssClass = "nx-profile-status nx-status-" + css;
        }

        private static string Display(object value)
        {
            string text = Convert.ToString(value, Inv).Trim();
            return string.IsNullOrWhiteSpace(text) ? "—" : HttpUtility.HtmlEncode(text);
        }

        private static string FormatDate(DateTime? date)
        {
            return date.HasValue ? date.Value.ToString("dd MMM yyyy", Inv) : "—";
        }

        private void ShowError(string message)
        {
            pnlProfile.Visible = false;
            lblMessage.Text = Display(message);
            lblMessage.Visible = true;
        }

        protected override void OnPreRender(EventArgs e)
        {
            if (!HasAccess())
            {
                pnlProfile.Visible = false;
                lblMessage.Visible = false;
            }
            base.OnPreRender(e);
        }
    }
}
