using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Security;
using NirmaanX.Web.BLL;
using NirmaanX.Web.Helpers;

namespace NirmaanX.Web.Pages.School
{
    public partial class Dashboard : ProtectedPage
    {
        private readonly SchoolBLL bll = new SchoolBLL();
        private const string Role = "School Representative";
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
            pnlDashboard.Visible = false;
            lblMessage.Visible = false;
            btnLogout.Visible = SessionHelper.IsLoggedIn();
        }

        private bool signingOut;

        protected override void OnPreRender(EventArgs e)
        {
            if (!signingOut && SessionHelper.IsLoggedIn() &&
                SessionHelper.GetUserID() > 0 && SessionHelper.HasRole(Role))
            {
                try
                {
                    DataTable schools;
                    string message;
                    if (bll.TryGetMySchools(out schools, out message) && schools != null)
                    {
                        BindDashboard(schools);
                        pnlDashboard.Visible = true;
                    }
                    else
                    {
                        ShowError();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError("School dashboard: {0}", ex.GetType().Name);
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
            var schools = table.Rows.Cast<DataRow>()
                .Where(r => Convert.ToInt32(r["UserID"]) == userId && Convert.ToBoolean(r["IsActive"]))
                .GroupBy(r => Convert.ToInt32(r["SchoolID"]))
                .Select(g => g.First())
                .OrderByDescending(Registered)
                .ThenByDescending(r => Convert.ToInt32(r["SchoolID"]))
                .ToList();

            int total = schools.Count;
            litTotal.Text = total.ToString(Inv);
            pnlEmpty.Visible = total == 0;
            pnlRecords.Visible = total > 0;
            pnlAlerts.Visible = false;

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
            if (total == 0) return;

            var legend = stats.Where(s => s.Name != "Other" || s.Count > 0).ToList();
            rptLegend.DataSource = legend;
            rptLegend.DataBind();
            litRate.Text = (100.0 * stats[0].Count / total).ToString("0.#", Inv) + "%";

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
            statusRing.Style["background"] = "conic-gradient(" + string.Join(", ", stops) + ")";

            var updates = new List<string>();
            if (stats[2].Count > 0) updates.Add("Changes requested: " + stats[2].Count);
            if (stats[3].Count > 0) updates.Add("Rejected: " + stats[3].Count);
            if (stats[1].Count > 0) updates.Add("Awaiting review: " + stats[1].Count);
            pnlAlerts.Visible = updates.Count > 0;
            litAlerts.Text = string.Join(" · ", updates);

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

            rptRecent.DataSource = schools.Take(5).Select(r =>
            {
                int id = Convert.ToInt32(r["SchoolID"]);
                string query = "?SchoolID=" + id.ToString(Inv);
                string status = Status(r);
                DateTime? date = Registered(r);
                return new
                {
                    Name = Value(r, "SchoolName"),
                    Code = Value(r, "UDISECode"),
                    District = Value(r, "District"),
                    Registered = date.HasValue ? date.Value.ToString("dd MMM yyyy", Inv) : "—",
                    Status = status,
                    Css = status == "Changes Requested" ? "changes" : status.ToLowerInvariant(),
                    Members = MemberCount(id),
                    MembersUrl = "~/Pages/School/SchoolMembers.aspx" + query,
                    ProfileUrl = "~/Pages/School/SchoolProfile.aspx" + query
                };
            }).ToList();
            rptRecent.DataBind();
        }

        private string MemberCount(int id)
        {
            DataTable members;
            string message;
            if (!bll.TryGetSchoolMembers(id, out members, out message) || members == null)
                return "View members";

            int count = members.Rows.Cast<DataRow>()
                .Count(r => !r.IsNull("IsActive") && Convert.ToBoolean(r["IsActive"]));
            return count.ToString(Inv) + (count == 1 ? " member" : " members");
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