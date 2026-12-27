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
    public partial class EditSchoolProfile : ProtectedPage
    {
        private const string Role = "School Representative";
        private readonly SchoolBLL bll = new SchoolBLL();
        private int schoolId;
        private int requestId;
        private byte[] original;
        private bool ready;

        protected override string[] AllowedRoles
        {
            get { return new[] { Role }; }
        }

        private static bool Authorized()
        {
            return SessionHelper.IsLoggedIn() && SessionHelper.GetUserID() > 0
                && SessionHelper.HasRole(Role);
        }

        protected override void OnInit(EventArgs e)
        {
            if (SessionHelper.IsLoggedIn())
                ViewStateUserKey = Session.SessionID + ":" +
                    SessionHelper.GetUserID().ToString(CultureInfo.InvariantCulture);
            base.OnInit(e);
        }

        private void Notice(string text, bool success = false)
        {
            lblMessage.Text = HttpUtility.HtmlEncode(text);
            lblMessage.CssClass = success ? "nx-edit-message nx-edit-success" : "nx-edit-message";
            lblMessage.Visible = true;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            ready = false;
            pnlEditProfile.Visible = false;
            pnlCorrection.Visible = false;
            lblMessage.Visible = false;
            lnkProfile.NavigateUrl = "~/Pages/School/MySchools.aspx";
            lnkProfile.Text = "My Schools";
            if (!Authorized()) return;
            string[] ids = Request.QueryString.GetValues("SchoolID");
            if (ids == null || ids.Length != 1 || !int.TryParse(ids[0], NumberStyles.None,
                CultureInfo.InvariantCulture, out schoolId) || schoolId <= 0)
            {
                Notice("Open the school from My Schools.");
                return;
            }

            try { PrepareForm(); }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Edit profile load: {0}", ex.GetType().Name);
                Notice("Unable to load this profile. Please reopen it from My Schools.");
            }
        }

        private void PrepareForm()
        {
            SchoolModel s;
            SchoolMemberModel member;
            string name, message;
            if (!bll.TryGetSchoolProfile(schoolId, out s, out member, out name, out message))
            {
                Notice(message);
                return;
            }
            lnkProfile.NavigateUrl = "~/Pages/School/SchoolProfile.aspx?SchoolID=" +
                schoolId.ToString(CultureInfo.InvariantCulture);
            lnkProfile.Text = "School Profile";
            if (!member.IsPrimary || !member.IsActive || member.UserID != SessionHelper.GetUserID()
                || member.SchoolID != schoolId || s.SchoolID != schoolId)
            {
                Notice("Only the active primary representative can edit this school.");
                return;
            }

            bool correction = s.VerificationStatus == "ChangesRequested";
            if (!correction && s.VerificationStatus != "Pending")
            {
                Notice("This school is no longer open for editing.");
                return;
            }
            if (s.RowVersion == null || s.RowVersion.Length != 8)
            {
                Notice("The school version is unavailable. Reopen the profile.");
                return;
            }
            if (correction)
            {
                DataRow row;
                if (!bll.TryGetSchoolCorrectionRequest(schoolId, out row, out message) || row == null)
                {
                    Notice(message);
                    return;
                }
                byte[] token = row["RowVersion"] as byte[];
                requestId = Convert.ToInt32(row["ApprovalHistoryID"]);
                if (requestId <= 0 || Convert.ToInt32(row["SchoolID"]) != schoolId ||
                    token == null || !token.SequenceEqual(s.RowVersion))
                {
                    Notice("The correction request changed. Reopen the profile.");
                    return;
                }
                litRemarks.Text = Convert.ToString(row["ReviewRemarks"]);
                pnlCorrection.Visible = true;
            }

            if (IsPostBack)
            {
                original = ViewState["EditVersion"] as byte[];
                if (!object.Equals(ViewState["EditSchool"], schoolId) ||
                    !object.Equals(ViewState["EditRequest"], requestId) ||
                    original == null || !original.SequenceEqual(s.RowVersion))
                {
                    Notice("The profile changed or the form expired. Reopen the school before saving.");
                    return;
                }
            }
            else
            {
                original = (byte[])s.RowVersion.Clone();
                ViewState["EditVersion"] = original;
                ViewState["EditSchool"] = schoolId;
                ViewState["EditRequest"] = requestId;
                txtSchoolName.Text = s.SchoolName;
                txtSchoolType.Text = s.SchoolType;
                txtAddress.Text = s.Address;
                txtVillageOrCity.Text = s.VillageOrCity;
                txtTaluka.Text = s.Taluka;
                txtDistrict.Text = s.District;
                txtState.Text = s.State;
                txtPincode.Text = s.Pincode;
                txtContactNumber.Text = s.ContactNumber;
            }

            txtUDISECode.Text = s.UDISECode;
            txtVerificationStatus.Text = correction ? "Changes Requested" : "Pending";
            btnSaveChanges.Text = correction ? "Save & Resubmit" : "Save Changes";
            btnSaveChanges.OnClientClick = correction
                ? "return window.confirm('Save corrections and send this school back for verification?');"
                : string.Empty;
            pnlEditProfile.Visible = true;
            ready = true;
        }

        protected void btnSaveChanges_Click(object sender, EventArgs e)
        {
            if (!IsPostBack || !ready || !Authorized()) return;
            var model = new SchoolModel
            {
                SchoolID = schoolId,
                RowVersion = original,
                SchoolName = txtSchoolName.Text,
                SchoolType = txtSchoolType.Text,
                Address = txtAddress.Text,
                VillageOrCity = txtVillageOrCity.Text,
                Taluka = txtTaluka.Text,
                District = txtDistrict.Text,
                State = txtState.Text,
                Pincode = txtPincode.Text,
                ContactNumber = txtContactNumber.Text
            };
            string message;
            bool ok = requestId > 0
                ? bll.TryResubmitSchoolProfile(model, requestId, out message)
                : bll.TryUpdateSchoolProfile(model, out message);
            if (!ok)
            {
                Notice(message);
                return;
            }
            ready = false;
            pnlEditProfile.Visible = false;
            ViewState.Remove("EditVersion");
            GoBack();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            if (Authorized()) GoBack();
        }

        private void GoBack()
        {
            Response.Redirect(ResolveUrl(lnkProfile.NavigateUrl), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected override void OnPreRender(EventArgs e)
        {
            if (!Authorized())
            {
                pnlEditProfile.Visible = false;
                lblMessage.Visible = false;
            }
            base.OnPreRender(e);
        }
    }
}