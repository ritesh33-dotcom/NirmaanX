using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Data.SqlClient;
using NirmaanX.Web.DAL;
using System.Web;
using System.Web.Security;
using NirmaanX.Web.BLL;
using NirmaanX.Web.Helpers;

namespace NirmaanX.Web.Pages.Verifier
{
    public partial class Dashboard : ProtectedPage
    {
        private readonly SchoolBLL bll = new SchoolBLL();
        private const string Role = "Verifier";
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        private static readonly TimeSpan IndiaOffset = TimeSpan.FromMinutes(330);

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

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            pnlDashboard.Visible = SessionHelper.IsLoggedIn() && SessionHelper.HasRole(Role);
            lblMessage.Visible = false;
            btnLogout.Visible = SessionHelper.IsLoggedIn();
        }

        private bool signingOut;

        protected override void OnPreRender(EventArgs e)
        {
            pnlDashboard.Visible = false;
            if (!signingOut && SessionHelper.IsLoggedIn() &&
                SessionHelper.GetUserID() > 0 && SessionHelper.HasRole(Role))
            {
                try
                {
                    DataTable schools;
                    string message;
                    if (bll.TryGetSchoolApprovalQueue(out schools, out message) && schools != null)
                    {
                        BindDashboard(schools);
                    }
                    else
                    {
                        ShowError();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError("Verifier dashboard: {0}", ex.GetType().Name);
                    ShowError();
                }
            }
            base.OnPreRender(e);
        }

        private void ShowError()
        {
            pnlDashboard.Visible = false;
            lblMessage.Text = "School records could not be loaded. Please refresh or sign in again.";
            lblMessage.Visible = true;
        }

        private static string Value(DataRow row, string column)
        {
            string text = Convert.ToString(row[column], Inv).Trim();
            return text.Length == 0 ? "—" : text;
        }

        private static string Status(DataRow row)
        {
            switch (Value(row, "VerificationStatus").ToUpperInvariant())
            {
                case "PENDING": return "Pending";
                case "APPROVED": return "Approved";
                case "REJECTED": return "Rejected";
                case "CHANGESREQUESTED": return "Changes Requested";
                default: return "Other";
            }
        }

        // SQL datetime2 is assumed to contain UTC, matching the DAL's UTC timestamps.
        private static DateTime? Registered(DataRow row)
        {
            if (row.IsNull("CreatedAt")) return null;
            return Convert.ToDateTime(row["CreatedAt"], Inv).Add(IndiaOffset);
        }

        private void BindDashboard(DataTable table)
        {
            int userId = SessionHelper.GetUserID();

            DataTable history;
            string reviewer = VerifierDashboardData.ReadReviewer(userId, out history);
            if (string.IsNullOrWhiteSpace(reviewer))
            {
                ShowError();
                return;
            }
            pnlDashboard.Visible = true;
            litReviewer.Text = reviewer;
            var schools = table.Rows.Cast<DataRow>()
                .GroupBy(r => Convert.ToInt32(r["SchoolID"]))
                .Select(g => g.First())
                .OrderBy(r => Status(r) == "Pending" ? 0 : 1)
                .ThenBy(r => Status(r) == "Pending" ? Registered(r) : null)
                .ThenByDescending(Registered)
                .ThenBy(r => Convert.ToInt32(r["SchoolID"])).ToList();

            int total = schools.Count;
            litTotal.Text = total.ToString(Inv);
            var pending = schools.Where(r => Status(r) == "Pending").ToList();
            lnkNext.Visible = pending.Count > 0;
            if (pending.Count > 0) lnkNext.NavigateUrl = DetailsUrl(pending[0]);
            litAlerts.Text = pending.Count == 0 ? "No pending requests in your queue."
                : "Awaiting review: " + pending.Count.ToString(Inv) + ". ";

            BindRequests(schools);
            var allowed = new HashSet<int>(schools.Select(r => Convert.ToInt32(r["SchoolID"])));
            var reviews = history.Rows.Cast<DataRow>()
                .Where(r => allowed.Contains(Convert.ToInt32(r["SchoolID"])))
                .Select(r => new
                {
                    Name = Value(r, "SchoolName"),
                    Url = ResolveUrl(DetailsUrl(r)),
                    Old = Value(r, "OldStatus").Replace("ChangesRequested", "Changes Requested"),
                    New = Value(r, "NewStatus").Replace("ChangesRequested", "Changes Requested"),
                    Date = Convert.ToDateTime(r["ReviewedAt"], Inv).Add(IndiaOffset)
                        .ToString("dd MMM yyyy, hh:mm tt", Inv)
                }).ToList();
            pnlHistory.Visible = reviews.Count > 0;
            litHistory.Text = reviews.Count == 0 ? "No reviews to display yet."
                : "Your latest decisions for schools you can still access.";
            rptHistory.DataSource = reviews;
            rptHistory.DataBind();

            string[] labels = { "Approved", "Pending", "Changes Requested", "Rejected", "Other" };
            string[] colors = { "#198456", "#e3a122", "#396db4", "#bd4051", "#708090" };
            var stats = labels.Select((label, i) => new
            {
                Name = label,
                Color = colors[i],
                Count = schools.Count(r => Status(r) == label)
            }).ToList();

            rptStats.DataSource = stats.Take(4).ToList();
            rptStats.DataBind();


            var legend = stats.Where(s => s.Name != "Other" || s.Count > 0).ToList();
            rptLegend.DataSource = legend;
            rptLegend.DataBind();
            litRate.Text = total == 0 ? "—" : (100.0 * stats[0].Count / total).ToString("0.#", Inv) + "%";

            var stops = new List<string>();
            int running = 0;
            foreach (var item in legend)
            {
                if (item.Count == 0) continue;
                string start = (360.0 * running / total).ToString("0.###", Inv);
                running += item.Count;
                string end = (360.0 * running / total).ToString("0.###", Inv);
                stops.Add(item.Color + " " + start + "deg " + end + "deg");
            }
            statusRing.Style.Remove("background");
            if (total > 0) statusRing.Style["background"] = "conic-gradient(" + string.Join(", ", stops) + ")";

            DateTime today = DateTime.UtcNow.Add(IndiaOffset);
            DateTime first = new DateTime(today.Year, today.Month, 1).AddMonths(-5);
            int[] counts = new int[6];
            foreach (DataRow school in schools)
            {
                DateTime? date = Registered(school);
                if (!date.HasValue) continue;
                int index = (date.Value.Year - first.Year) * 12 + date.Value.Month - first.Month;
                if (index >= 0 && index < 6) counts[index]++;
            }
            int peak = Math.Max(1, counts.Max());
            rptMonths.DataSource = Enumerable.Range(0, 6).Select(i => new
            {
                Month = first.AddMonths(i).ToString("MMM", Inv),
                FullMonth = first.AddMonths(i).ToString("MMMM yyyy", Inv),
                Count = counts[i],
                Height = counts[i] == 0 ? 0 : Math.Max(3, (int)Math.Round(122.0 * counts[i] / peak))
            }).ToList();
            rptMonths.DataBind();


        }

        private const int PageSize = 8;
        private int CurrentIndex
        {
            get { return (int)(ViewState["VerifierPage"] ?? 0); }
            set { ViewState["VerifierPage"] = Math.Max(0, value); }
        }

        protected void btnSearch_Click(object sender, EventArgs e) { CurrentIndex = 0; }
        protected void btnPrev_Click(object sender, EventArgs e) { CurrentIndex--; }
        protected void btnNext_Click(object sender, EventArgs e) { CurrentIndex++; }

        private static string DetailsUrl(DataRow row)
        {
            return "~/Pages/School/SchoolApprovalDetails.aspx?SchoolID=" +
                Convert.ToInt32(row["SchoolID"]).ToString(Inv);
        }

        private void BindRequests(List<DataRow> schools)
        {
            string q = txtSearch.Text.Trim();
            string status = ddlStatus.SelectedValue;
            var rows = schools.Where(r => (status == "All" || Status(r) == status) &&
                (q.Length == 0 || Value(r, "SchoolName").IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                Value(r, "UDISECode").IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                Value(r, "District").IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();
            CurrentIndex = Math.Min(CurrentIndex, Math.Max(0, rows.Count - 1) / PageSize);
            int start = CurrentIndex * PageSize;
            btnPrev.Visible = CurrentIndex > 0;
            btnNext.Visible = start + PageSize < rows.Count;
            pnlResults.Visible = rows.Count > 0;
            litResult.Text = rows.Count == 0 ? "No matching requests. Try All statuses or reset your search."
                : string.Format(Inv, "Showing {0}–{1} of {2}", start + 1, Math.Min(start + PageSize, rows.Count), rows.Count);

            rptRequests.DataSource = rows.Skip(start).Take(PageSize).Select(r =>
            {
                string state = Status(r);
                DateTime? date = Registered(r);
                return new
                {
                    Name = Value(r, "SchoolName"),
                    Code = Value(r, "UDISECode"),
                    District = Value(r, "District"),
                    Status = state,
                    Registered = date.HasValue ? date.Value.ToString("dd MMM yyyy", Inv) : "—",
                    Css = state == "Changes Requested" ? "changes" : state.ToLowerInvariant(),
                    Action = state == "Pending" ? "Review school" : "View details",
                    Url = DetailsUrl(r)
                };
            }).ToList();
            rptRequests.DataBind();
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            signingOut = true;
            Session.Clear();
            Session.Abandon();
            FormsAuthentication.SignOut();
            Response.Cookies.Set(new HttpCookie("NirmaanX_LoginRenewal", "")
            {
                Path = "/",
                Expires = DateTime.UtcNow.AddDays(-1),
                HttpOnly = true,
                Secure = true
            });
            Response.Redirect(ResolveUrl("~/Pages/Account/Login.aspx"), false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}

// Kept in the same source file so no extra project item is required.
namespace NirmaanX.Web.DAL
{
    internal static class VerifierDashboardData
    {
        internal static string ReadReviewer(int userId, out DataTable history)
        {
            history = new DataTable();
            const string sql = @"
                SET NOCOUNT ON;
                SELECT COALESCE(NULLIF(LTRIM(RTRIM(u.FullName)), N''), N'Verifier') AS Reviewer
                FROM dbo.Users u
                WHERE u.UserID = @UserID AND u.IsActive = 1
                  AND EXISTS (
                      SELECT 1 FROM dbo.UserRoles ur
                      JOIN dbo.Roles r ON r.RoleID = ur.RoleID
                      WHERE ur.UserID = u.UserID AND r.IsActive = 1 AND r.RoleName = N'Verifier'
                  );
                IF @@ROWCOUNT = 0 RETURN;

                SELECT TOP (5) s.SchoolID, s.SchoolName, h.OldStatus, h.NewStatus, h.ReviewedAt
                FROM dbo.SchoolApprovalHistory h
                JOIN dbo.Schools s ON s.SchoolID = h.SchoolID
                WHERE h.ReviewedBy = @UserID
                  AND s.VerificationStatus IN (N'Pending',N'Approved',N'Rejected',N'ChangesRequested')
                  AND NOT EXISTS (
                      SELECT 1 FROM dbo.SchoolMembers sm
                      WHERE sm.SchoolID = s.SchoolID AND sm.UserID = @UserID AND sm.IsActive = 1
                  )
                ORDER BY h.ReviewedAt DESC, h.ApprovalHistoryID DESC;";
            using (SqlConnection con = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return null;
                    string name = Convert.ToString(reader["Reviewer"]);
                    if (reader.NextResult()) history.Load(reader);
                    return name;
                }
            }
        }
    }
}