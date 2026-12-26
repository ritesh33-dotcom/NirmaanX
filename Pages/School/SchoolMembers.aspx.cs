using System;
using System.Data;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NirmaanX.Web.BLL;
using NirmaanX.Web.Helpers;

namespace NirmaanX.Web.Pages.School
{
    public partial class SchoolMembers_aspx : ProtectedPage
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
        private bool canManageMembers;

        private int currentSchoolId;

        private DataTable currentMembers;

        private string pendingDesignation;

        private const int ActionsColumnIndex = 5;

        private const int MaxDesignationLength = 100;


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
                pnlMembers.Visible = false;
                return;
            }

            // Connect Add Member button
            btnAddMember.Click += btnAddMember_Click;

            // Connect designation editing events
            gvMembers.RowEditing +=
                gvMembers_RowEditing;

            gvMembers.RowUpdating +=
                gvMembers_RowUpdating;

            gvMembers.RowCancelingEdit +=
                gvMembers_RowCancelingEdit;

            // Connect member management commands
            gvMembers.RowCommand +=
                gvMembers_RowCommand;

            // Allow Web Forms to receive submitted values
            txtMemberEmail.Enabled = true;
            txtDesignation.Enabled = true;
            btnAddMember.Enabled = true;
        }


        // =====================================================
        // PAGE LOAD
        // =====================================================

        protected void Page_Load(
            object sender,
            EventArgs e)
        {
            // Prevent caching private information
            Response.Cache.SetCacheability(
                HttpCacheability.NoCache);

            Response.Cache.SetNoStore();

            if (!isAuthorized)
            {
                return;
            }

            // Reset page controls
            lblMessage.Visible = false;

            pnlMembers.Visible = false;
            pnlEmptyMembers.Visible = false;
            pnlAddMember.Visible = false;

            lnkBackToProfile.Visible = false;
            lnkBackToProfile.NavigateUrl = string.Empty;

            canManageMembers = false;

            // Validate requested SchoolID
            if (!int.TryParse(
                Request.QueryString["SchoolID"],
                out currentSchoolId) ||
                currentSchoolId <= 0)
            {
                ShowMessage(
                    "Please select a valid school.",
                    false);

                return;
            }

            // Validate original school selection
            if (IsPostBack)
            {
                object savedSchoolId =
                    ViewState["MembersSchoolID"];

                if (!(savedSchoolId is int) ||
                    (int)savedSchoolId != currentSchoolId)
                {
                    ShowMessage(
                        "Invalid form session. Please reload the page.",
                        false);

                    return;
                }
            }

            // Verify current membership on every request
            if (!LoadSchoolMembers())
            {
                return;
            }

            // Initial page setup
            if (!IsPostBack)
            {
                ViewState["MembersSchoolID"] =
                    currentSchoolId;

                ClearMemberForm();

                ResetEditMode();
            }

            // Remove management access when permission changes
            if (!canManageMembers)
            {
                ResetEditMode();

                ClearMemberForm();
            }
        }


        // =====================================================
        // LOAD SCHOOL MEMBERS
        // =====================================================

        private bool LoadSchoolMembers()
        {
            DataTable members;
            string message;

            // Reset previous membership information
            currentMembers = null;

            canManageMembers = false;

            pnlMembers.Visible = false;
            pnlAddMember.Visible = false;
            pnlEmptyMembers.Visible = false;

            // Reset profile navigation
            lnkBackToProfile.Visible = false;
            lnkBackToProfile.NavigateUrl = string.Empty;

            // Verify authentication
            if (!isAuthorized ||
                !SessionHelper.IsLoggedIn() ||
                !SessionHelper.HasRole(
                    "School Representative"))
            {
                ShowMessage(
                    "Access denied.",
                    false);

                return false;
            }

            // Validate school ID
            if (currentSchoolId <= 0)
            {
                ShowMessage(
                    "Invalid school selection.",
                    false);

                return false;
            }

            // Retrieve latest database information
            bool success =
                schoolBLL.TryGetSchoolMembers(
                    currentSchoolId,
                    out members,
                    out message);

            if (!success)
            {
                ShowMessage(
                    string.IsNullOrWhiteSpace(message)
                        ? "Unable to load school members."
                        : message,
                    false);

                return false;
            }

            if (members == null ||
                members.Rows.Count == 0)
            {
                ShowMessage(
                    "School members unavailable or access denied.",
                    false);

                return false;
            }

            bool activeMember = false;
            bool primaryMember = false;

            int currentUserId =
                SessionHelper.GetUserID();

            // Verify authenticated user ID
            if (currentUserId <= 0)
            {
                ShowMessage(
                    "Invalid user session. Please log in again.",
                    false);

                return false;
            }

            // Verify current user's school membership
            foreach (DataRow row in members.Rows)
            {
                int memberUserId =
                    Convert.ToInt32(row["UserID"]);

                int memberSchoolId =
                    Convert.ToInt32(row["SchoolID"]);

                bool isActive =
                    Convert.ToBoolean(row["IsActive"]);

                // Reject unexpected school information
                if (memberSchoolId != currentSchoolId)
                {
                    ShowMessage(
                        "Invalid school membership information.",
                        false);

                    return false;
                }

                if (memberUserId == currentUserId &&
                    isActive)
                {
                    activeMember = true;

                    primaryMember =
                        Convert.ToBoolean(
                            row["IsPrimary"]);
                }
            }

            // Reject unauthorized school access
            if (!activeMember)
            {
                ShowMessage(
                    "You are not authorized to view these members.",
                    false);

                return false;
            }

            // Store latest membership information
            currentMembers = members;

            // Assign management permission
            canManageMembers = primaryMember;

            // Display school name
            lblSchoolName.Text =
                Server.HtmlEncode(
                    Convert.ToString(
                        members.Rows[0]["SchoolName"]));

            // Update statistics
            BindMemberStatistics(members);

            // Configure dynamic profile navigation
            ConfigureProfileNavigation();

            // Apply member management permissions
            pnlAddMember.Visible = canManageMembers;

            txtMemberEmail.Enabled = canManageMembers;

            txtDesignation.Enabled = canManageMembers;

            btnAddMember.Enabled = canManageMembers;

            // Display authorized content
            pnlMembers.Visible = true;

            return true;
        }


        // =====================================================
        // DYNAMIC BACK TO SCHOOL PROFILE NAVIGATION
        // =====================================================

        private void ConfigureProfileNavigation()
        {
            lnkBackToProfile.Visible = false;

            lnkBackToProfile.NavigateUrl = string.Empty;

            // Verify authorized school information
            if (!isAuthorized ||
                currentSchoolId <= 0 ||
                currentMembers == null ||
                !SessionHelper.IsLoggedIn())
            {
                return;
            }

            // Generate dynamic School Profile URL
            lnkBackToProfile.NavigateUrl =
                "~/Pages/School/SchoolProfile.aspx?SchoolID=" +
                currentSchoolId.ToString(
                    CultureInfo.InvariantCulture);

            // Display navigation button
            lnkBackToProfile.Visible = true;

            lnkBackToProfile.ToolTip =
                "Return to school profile";
        }


        // =====================================================
        // DYNAMIC MEMBER STATISTICS
        // =====================================================

        private void BindMemberStatistics(
            DataTable members)
        {
            int totalMembers = members.Rows.Count;

            int activeMembers = 0;
            int inactiveMembers = 0;
            int primaryMembers = 0;

            foreach (DataRow row in members.Rows)
            {
                bool isActive =
                    Convert.ToBoolean(row["IsActive"]);

                bool isPrimary =
                    Convert.ToBoolean(row["IsPrimary"]);

                if (isActive)
                {
                    activeMembers++;

                    if (isPrimary)
                    {
                        primaryMembers++;
                    }
                }
                else
                {
                    inactiveMembers++;
                }
            }

            lblTotalMembers.Text =
                totalMembers.ToString();

            lblActiveMembers.Text =
                activeMembers.ToString();

            lblInactiveMembers.Text =
                inactiveMembers.ToString();

            lblPrimaryMembers.Text =
                primaryMembers.ToString();
        }


        // =====================================================
        // BIND MEMBERS GRIDVIEW
        // =====================================================

        private void BindMembersGrid(
            DataTable members)
        {
            if (members == null ||
                members.Rows.Count == 0)
            {
                gvMembers.DataSource = null;

                gvMembers.DataBind();

                gvMembers.Visible = false;

                pnlEmptyMembers.Visible = true;

                lblEmptyMessage.Text =
                    "No school members found.";

                return;
            }

            // Display actions only to primary members
            gvMembers.Columns[ActionsColumnIndex].Visible =
                canManageMembers;

            gvMembers.DataSource = members;

            gvMembers.DataBind();

            gvMembers.Visible = true;

            pnlEmptyMembers.Visible = false;
        }


        // =====================================================
        // VERIFY MANAGEMENT PERMISSION
        // =====================================================

        private bool CanModifyMembers()
        {
            object savedSchoolId =
                ViewState["MembersSchoolID"];

            return isAuthorized
                && IsPostBack
                && canManageMembers
                && currentSchoolId > 0
                && currentMembers != null
                && SessionHelper.IsLoggedIn()
                && SessionHelper.HasRole(
                    "School Representative")
                && savedSchoolId is int
                && (int)savedSchoolId == currentSchoolId;
        }


        // =====================================================
        // ADD SCHOOL MEMBER
        // =====================================================

        protected void btnAddMember_Click(
            object sender,
            EventArgs e)
        {
            // Verify primary representative permission
            if (!CanModifyMembers())
            {
                Response.StatusCode = 403;

                ShowMessage(
                    "You are not authorized to add members.",
                    false);

                return;
            }

            // Validate form
            if (btnAddMember.CausesValidation &&
                !Page.IsValid)
            {
                ShowMessage(
                    "Please correct the form details.",
                    false);

                return;
            }

            // Retrieve form values
            string email =
                txtMemberEmail.Text.Trim();

            string designation =
                txtDesignation.Text.Trim();

            // Validate email
            if (string.IsNullOrWhiteSpace(email))
            {
                ShowMessage(
                    "Please enter the registered email address.",
                    false);

                return;
            }

            if (email.Length > 150)
            {
                ShowMessage(
                    "Email cannot exceed 150 characters.",
                    false);

                return;
            }

            // Validate designation
            if (designation.Length > MaxDesignationLength)
            {
                ShowMessage(
                    "Designation cannot exceed 100 characters.",
                    false);

                return;
            }

            string message;

            // Execute Add Member operation
            bool added =
                schoolBLL.TryAddSchoolMember(
                    currentSchoolId,
                    email,
                    designation,
                    out message);

            if (!added)
            {
                ShowMessage(
                    string.IsNullOrWhiteSpace(message)
                        ? "Unable to add school member."
                        : message,
                    false);

                return;
            }

            ClearMemberForm();

            ResetEditMode();

            // Refresh members and statistics
            if (!LoadSchoolMembers())
            {
                ShowMessage(
                    "Member added successfully, but the list " +
                    "could not be refreshed. Please reload the page.",
                    false);

                return;
            }

            ShowMessage(
                string.IsNullOrWhiteSpace(message)
                    ? "School member added successfully."
                    : message,
                true);
        }


        // =====================================================
        // GET MEMBERSHIP ID FROM GRIDVIEW
        // =====================================================

        private int GetSchoolMemberId(
            int rowIndex)
        {
            if (rowIndex < 0 ||
                rowIndex >= gvMembers.DataKeys.Count)
            {
                return 0;
            }

            DataKey key =
                gvMembers.DataKeys[rowIndex];

            if (key == null ||
                key.Value == null ||
                key.Value == DBNull.Value)
            {
                return 0;
            }

            int schoolMemberId;

            if (!int.TryParse(
                Convert.ToString(key.Value),
                out schoolMemberId))
            {
                return 0;
            }

            return schoolMemberId > 0
                ? schoolMemberId
                : 0;
        }


        // =====================================================
        // FIND MEMBER IN CURRENT SCHOOL
        // =====================================================

        private DataRow FindSchoolMember(
            int schoolMemberId)
        {
            if (currentMembers == null ||
                schoolMemberId <= 0)
            {
                return null;
            }

            foreach (DataRow row in currentMembers.Rows)
            {
                int memberId =
                    Convert.ToInt32(
                        row["SchoolMemberID"]);

                int schoolId =
                    Convert.ToInt32(
                        row["SchoolID"]);

                if (memberId == schoolMemberId &&
                    schoolId == currentSchoolId)
                {
                    return row;
                }
            }

            return null;
        }


        // =====================================================
        // FIND ACTIVE MEMBER INDEX
        // =====================================================

        private int FindActiveMemberIndex(
            int schoolMemberId)
        {
            DataRow member =
                FindSchoolMember(schoolMemberId);

            if (member == null ||
                !Convert.ToBoolean(member["IsActive"]))
            {
                return -1;
            }

            return currentMembers.Rows.IndexOf(member);
        }


        // =====================================================
        // EDIT MEMBER DESIGNATION
        // =====================================================

        protected void gvMembers_RowEditing(
            object sender,
            GridViewEditEventArgs e)
        {
            e.Cancel = true;

            if (!CanModifyMembers())
            {
                Response.StatusCode = 403;

                ShowMessage(
                    "You are not authorized to edit members.",
                    false);

                return;
            }

            int schoolMemberId =
                GetSchoolMemberId(e.NewEditIndex);

            int memberIndex =
                FindActiveMemberIndex(schoolMemberId);

            if (memberIndex < 0)
            {
                ResetEditMode();

                ShowMessage(
                    "The selected member is unavailable or inactive.",
                    false);

                return;
            }

            // Store original editing membership ID
            ViewState["EditingSchoolMemberID"] =
                schoolMemberId;

            gvMembers.EditIndex = memberIndex;

            lblMessage.Visible = false;
        }


        // =====================================================
        // SAVE UPDATED DESIGNATION
        // =====================================================

        protected void gvMembers_RowUpdating(
            object sender,
            GridViewUpdateEventArgs e)
        {
            e.Cancel = true;

            if (!CanModifyMembers())
            {
                Response.StatusCode = 403;

                ShowMessage(
                    "You are not authorized to update members.",
                    false);

                return;
            }

            // Validate editing row
            if (e.RowIndex < 0 ||
                e.RowIndex >= gvMembers.Rows.Count ||
                e.RowIndex != gvMembers.EditIndex)
            {
                ResetEditMode();

                ShowMessage(
                    "Invalid member selection.",
                    false);

                return;
            }

            int schoolMemberId =
                GetSchoolMemberId(e.RowIndex);

            object editingMemberId =
                ViewState["EditingSchoolMemberID"];

            // Verify original member information
            if (!(editingMemberId is int) ||
                (int)editingMemberId != schoolMemberId ||
                FindActiveMemberIndex(schoolMemberId) < 0)
            {
                ResetEditMode();

                ShowMessage(
                    "Member details have changed. Please try again.",
                    false);

                return;
            }

            GridViewRow row =
                gvMembers.Rows[e.RowIndex];

            TextBox txtEditDesignation =
                row.FindControl(
                    "txtEditDesignation") as TextBox;

            if (txtEditDesignation == null)
            {
                ShowMessage(
                    "Designation input could not be found.",
                    false);

                return;
            }

            string designation =
                txtEditDesignation.Text.Trim();

            // Preserve submitted designation
            pendingDesignation = designation;

            if (designation.Length > MaxDesignationLength)
            {
                ShowMessage(
                    "Designation cannot exceed 100 characters.",
                    false);

                return;
            }

            string message;

            // Execute update through BLL
            bool updated =
                schoolBLL.TryUpdateMemberDesignation(
                    currentSchoolId,
                    schoolMemberId,
                    designation,
                    out message);

            if (!updated)
            {
                ShowMessage(
                    string.IsNullOrWhiteSpace(message)
                        ? "Unable to update designation."
                        : message,
                    false);

                return;
            }

            ResetEditMode();

            if (!LoadSchoolMembers())
            {
                ShowMessage(
                    "Designation updated successfully, but the " +
                    "list could not be refreshed. Please reload.",
                    false);

                return;
            }

            ShowMessage(
                string.IsNullOrWhiteSpace(message)
                    ? "Member designation updated successfully."
                    : message,
                true);
        }


        // =====================================================
        // CANCEL DESIGNATION EDITING
        // =====================================================

        protected void gvMembers_RowCancelingEdit(
            object sender,
            GridViewCancelEditEventArgs e)
        {
            e.Cancel = true;

            ResetEditMode();

            if (isAuthorized &&
                currentMembers != null)
            {
                lblMessage.Visible = false;
            }
        }


        // =====================================================
        // MEMBER MANAGEMENT COMMANDS
        // =====================================================

        protected void gvMembers_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            // Ignore standard GridView commands
            if (e.CommandName != "ActivateMember" &&
                e.CommandName != "DeactivateMember" &&
                e.CommandName != "TransferPrimary")
            {
                return;
            }

            // Verify primary member permission
            if (!CanModifyMembers())
            {
                Response.StatusCode = 403;

                ShowMessage(
                    "You are not authorized to manage members.",
                    false);

                return;
            }

            // Validate membership ID
            int schoolMemberId;

            if (!int.TryParse(
                Convert.ToString(e.CommandArgument),
                out schoolMemberId) ||
                schoolMemberId <= 0)
            {
                ShowMessage(
                    "Invalid member selection.",
                    false);

                return;
            }

            // Retrieve original GridView row
            Control commandControl =
                e.CommandSource as Control;

            GridViewRow commandRow =
                commandControl == null
                    ? null
                    : commandControl.NamingContainer
                        as GridViewRow;

            // Validate original GridView membership ID
            if (commandRow == null ||
                commandRow.RowType !=
                    DataControlRowType.DataRow ||
                GetSchoolMemberId(commandRow.RowIndex)
                    != schoolMemberId)
            {
                ShowMessage(
                    "Invalid membership request.",
                    false);

                return;
            }

            // Retrieve latest member information
            DataRow member =
                FindSchoolMember(schoolMemberId);

            if (member == null)
            {
                ShowMessage(
                    "The selected school member was not found.",
                    false);

                return;
            }

            int memberUserId =
                Convert.ToInt32(member["UserID"]);

            bool isPrimary =
                Convert.ToBoolean(member["IsPrimary"]);

            bool isCurrentlyActive =
                Convert.ToBoolean(member["IsActive"]);

            // Prevent self-management operations
            if (memberUserId == SessionHelper.GetUserID())
            {
                ShowMessage(
                    "You cannot perform this action on yourself.",
                    false);

                return;
            }

            // Protect primary membership
            if (isPrimary)
            {
                ShowMessage(
                    "The selected member is already primary.",
                    false);

                return;
            }

            // Handle Transfer Primary command
            if (e.CommandName == "TransferPrimary")
            {
                if (!isCurrentlyActive)
                {
                    ShowMessage(
                        "Primary membership can only be transferred " +
                        "to an active school member.",
                        false);

                    return;
                }

                TransferPrimaryMembership(
                    schoolMemberId);

                return;
            }

            // Handle Activate and Deactivate commands
            bool activate =
                e.CommandName == "ActivateMember";

            if (isCurrentlyActive == activate)
            {
                ShowMessage(
                    activate
                        ? "This member is already active."
                        : "This member is already inactive.",
                    false);

                return;
            }

            UpdateMemberStatus(
                schoolMemberId,
                activate);
        }


        // =====================================================
        // ACTIVATE / DEACTIVATE SCHOOL MEMBER
        // =====================================================

        private void UpdateMemberStatus(
            int schoolMemberId,
            bool isActive)
        {
            if (!CanModifyMembers())
            {
                Response.StatusCode = 403;

                ShowMessage(
                    "You are not authorized to change member status.",
                    false);

                return;
            }

            string message;

            // Execute database operation through BLL
            bool updated =
                schoolBLL.TryUpdateSchoolMemberStatus(
                    currentSchoolId,
                    schoolMemberId,
                    isActive,
                    out message);

            if (!updated)
            {
                ShowMessage(
                    string.IsNullOrWhiteSpace(message)
                        ? "Unable to change membership status."
                        : message,
                    false);

                return;
            }

            ResetEditMode();

            // Refresh members, navigation and statistics
            if (!LoadSchoolMembers())
            {
                ShowMessage(
                    "Membership status updated successfully, " +
                    "but the list could not be refreshed. " +
                    "Please reload the page.",
                    false);

                return;
            }

            if (string.IsNullOrWhiteSpace(message))
            {
                message = isActive
                    ? "School member activated successfully."
                    : "School member deactivated successfully.";
            }

            ShowMessage(message, true);
        }


        // =====================================================
        // TRANSFER PRIMARY MEMBERSHIP
        // =====================================================

        private void TransferPrimaryMembership(
            int newPrimarySchoolMemberId)
        {
            // Verify current management permission
            if (!CanModifyMembers())
            {
                Response.StatusCode = 403;

                ShowMessage(
                    "Only the primary school representative " +
                    "can transfer primary membership.",
                    false);

                return;
            }

            // Validate new primary member ID
            if (newPrimarySchoolMemberId <= 0)
            {
                ShowMessage(
                    "Invalid school member selected.",
                    false);

                return;
            }

            // Verify selected school member
            DataRow targetMember =
                FindSchoolMember(
                    newPrimarySchoolMemberId);

            if (targetMember == null)
            {
                ShowMessage(
                    "The selected member is unavailable.",
                    false);

                return;
            }

            // Verify active membership
            if (!Convert.ToBoolean(
                targetMember["IsActive"]))
            {
                ShowMessage(
                    "Inactive members cannot become primary.",
                    false);

                return;
            }

            // Prevent transferring to existing primary
            if (Convert.ToBoolean(
                targetMember["IsPrimary"]))
            {
                ShowMessage(
                    "The selected member is already primary.",
                    false);

                return;
            }

            // Prevent self-transfer
            if (Convert.ToInt32(
                targetMember["UserID"]) ==
                SessionHelper.GetUserID())
            {
                ShowMessage(
                    "You cannot transfer primary membership " +
                    "to yourself.",
                    false);

                return;
            }

            string message;

            // Execute transactional transfer through BLL
            bool transferred =
                schoolBLL.TryTransferPrimaryMembership(
                    currentSchoolId,
                    newPrimarySchoolMemberId,
                    out message);

            // Clear editing state
            ResetEditMode();

            ClearMemberForm();

            // Remove previous management permissions
            canManageMembers = false;

            pnlAddMember.Visible = false;

            txtMemberEmail.Enabled = false;

            txtDesignation.Enabled = false;

            btnAddMember.Enabled = false;

            gvMembers.Columns[ActionsColumnIndex].Visible =
                false;

            // Retrieve latest membership permissions
            bool refreshed = LoadSchoolMembers();

            if (!refreshed)
            {
                ShowMessage(
                    transferred
                        ? "Primary membership transferred successfully. " +
                          "Please reload the page to view updated details."
                        : "Unable to verify the current primary " +
                          "representative. Please reload the page.",
                    false);

                return;
            }

            // Handle unsuccessful transfer
            if (!transferred)
            {
                ShowMessage(
                    string.IsNullOrWhiteSpace(message)
                        ? "Unable to transfer primary membership."
                        : message,
                    false);

                return;
            }

            // Verify newly assigned primary member
            DataRow newPrimaryMember =
                FindSchoolMember(
                    newPrimarySchoolMemberId);

            if (newPrimaryMember == null ||
                !Convert.ToBoolean(
                    newPrimaryMember["IsPrimary"]) ||
                !Convert.ToBoolean(
                    newPrimaryMember["IsActive"]) ||
                canManageMembers)
            {
                canManageMembers = false;

                pnlAddMember.Visible = false;

                txtMemberEmail.Enabled = false;

                txtDesignation.Enabled = false;

                btnAddMember.Enabled = false;

                ShowMessage(
                    "The transfer was processed, but the latest " +
                    "membership information could not be confirmed. " +
                    "Please reload the page.",
                    false);

                return;
            }

            // Display successful transfer notification
            ShowMessage(
                string.IsNullOrWhiteSpace(message)
                    ? "Primary membership transferred successfully. " +
                      "You are now a regular school member."
                    : message,
                true);
        }


        // =====================================================
        // RESET INLINE EDITING
        // =====================================================

        private void ResetEditMode()
        {
            gvMembers.EditIndex = -1;

            ViewState.Remove(
                "EditingSchoolMemberID");

            pendingDesignation = null;
        }


        // =====================================================
        // CLEAR ADD MEMBER FORM
        // =====================================================

        private void ClearMemberForm()
        {
            txtMemberEmail.Text = string.Empty;

            txtDesignation.Text = string.Empty;
        }


        // =====================================================
        // DISPLAY SUCCESS AND ERROR NOTIFICATIONS
        // =====================================================

        private void ShowMessage(
            string message,
            bool success)
        {
            lblMessage.Visible = true;

            lblMessage.Text =
                Server.HtmlEncode(message);

            lblMessage.CssClass = success
                ? "nx-members-message nx-members-success"
                : "nx-members-message";
        }


        // =====================================================
        // PREPARE GRIDVIEW BEFORE PAGE RENDERING
        // =====================================================

        protected override void OnPreRender(
            EventArgs e)
        {
            if (isAuthorized &&
                currentMembers != null &&
                pnlMembers.Visible)
            {
                object editingMemberId =
                    ViewState["EditingSchoolMemberID"];

                // Restore editing row using membership ID
                if (canManageMembers &&
                    editingMemberId is int)
                {
                    int memberIndex =
                        FindActiveMemberIndex(
                            (int)editingMemberId);

                    if (memberIndex >= 0)
                    {
                        gvMembers.EditIndex =
                            memberIndex;
                    }
                    else
                    {
                        ResetEditMode();

                        ShowMessage(
                            "The selected member is no longer available.",
                            false);
                    }
                }
                else
                {
                    ResetEditMode();
                }

                // Bind latest database information
                BindMembersGrid(currentMembers);

                // Restore designation after validation
                if (gvMembers.EditIndex >= 0 &&
                    gvMembers.EditIndex < gvMembers.Rows.Count)
                {
                    GridViewRow editingRow =
                        gvMembers.Rows[gvMembers.EditIndex];

                    TextBox txtEditDesignation =
                        editingRow.FindControl(
                            "txtEditDesignation") as TextBox;

                    if (txtEditDesignation != null)
                    {
                        if (pendingDesignation != null)
                        {
                            txtEditDesignation.Text =
                                pendingDesignation;
                        }

                        txtEditDesignation.Focus();
                    }
                }
            }

            base.OnPreRender(e);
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