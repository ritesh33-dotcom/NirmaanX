<%@ Page Title="School Members"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="SchoolMembers.aspx.cs"
    Inherits="NirmaanX.Web.Pages.School.SchoolMembers_aspx" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="HeadContent"
    runat="server">

    <style>

        /* =========================================
           SCHOOL MEMBERS PAGE
           ========================================= */

        .nx-members-page {
            background: #FCFBF9;
            padding: 40px 20px 60px;
        }

        .nx-members-page * {
            box-sizing: border-box;
        }

        .nx-members-wrapper {
            max-width: 1350px;
            margin: 0 auto;
        }

        /* =========================================
           BREADCRUMB
           ========================================= */

        .nx-members-breadcrumb {
            display: flex;
            align-items: center;
            flex-wrap: wrap;
            gap: 10px;
            margin-bottom: 24px;
            font-size: 15px;
            color: #596A7A;
        }

        .nx-members-breadcrumb a {
            color: #0D2942;
            font-weight: 600;
            text-decoration: none;
        }

        .nx-members-breadcrumb a:hover {
            text-decoration: underline;
        }

        /* =========================================
           PAGE HEADER
           ========================================= */

        .nx-members-header {
            display: flex;
            align-items: center;
            gap: 22px;
            background: #0D2942;
            color: #FFFFFF;
            padding: 32px;
            border-radius: 12px;
            border-bottom: 4px solid #DF9000;
            margin-bottom: 28px;
        }

        .nx-members-icon {
            display: flex;
            align-items: center;
            justify-content: center;
            width: 76px;
            height: 76px;
            min-width: 76px;
            border-radius: 14px;
            background: #FFFFFF;
            color: #0D2942;
            font-size: 32px;
        }

        .nx-members-header h1 {
            margin: 0 0 10px;
            font-family: Georgia, serif;
            font-size: 31px;
            font-weight: 700;
            color: #FFFFFF;
        }

        .nx-members-header p {
            margin: 0;
            color: #E0EAF2;
            font-size: 17px;
            overflow-wrap: anywhere;
        }

        .nx-members-heading {
            min-width: 0;
        }

        /* =========================================
           STATISTICS CARDS
           ========================================= */

        .nx-members-stats {
            display: grid;
            grid-template-columns: repeat(4, minmax(0, 1fr));
            gap: 20px;
            margin-bottom: 28px;
        }

        .nx-member-stat {
            background: #FFFFFF;
            border: 1px solid #DFE4E8;
            border-radius: 12px;
            padding: 22px;
            box-shadow: 0 4px 16px rgba(13, 41, 66, 0.05);
            transition: box-shadow 0.2s ease;
        }

        .nx-member-stat:hover {
            box-shadow: 0 6px 20px rgba(13, 41, 66, 0.09);
        }

        .nx-member-stat-top {
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 12px;
            margin-bottom: 16px;
        }

        .nx-member-stat-title {
            color: #596A7A;
            font-size: 15px;
            font-weight: 600;
        }

        .nx-member-stat-value {
            display: block;
            color: #0D2942;
            font-size: 32px;
            font-weight: 700;
            line-height: 1.2;
        }

        .nx-member-stat-icon {
            display: flex;
            align-items: center;
            justify-content: center;
            width: 44px;
            height: 44px;
            min-width: 44px;
            font-size: 19px;
            border-radius: 10px;
        }

        .nx-stat-total {
            background: #E8EFF8;
            color: #164C80;
        }

        .nx-stat-active {
            background: #DCFCE7;
            color: #166534;
        }

        .nx-stat-inactive {
            background: #FEE2E2;
            color: #B91C1C;
        }

        .nx-stat-primary {
            background: #FFF3D6;
            color: #805400;
        }

        /* =========================================
           CONTENT CARDS
           ========================================= */

        .nx-members-card {
            background: #FFFFFF;
            border: 1px solid #DFE4E8;
            border-radius: 12px;
            margin-bottom: 26px;
            overflow: hidden;
            box-shadow: 0 4px 16px rgba(13, 41, 66, 0.04);
        }

        .nx-members-card-header {
            display: flex;
            align-items: center;
            gap: 12px;
            background: #F5F7FA;
            padding: 20px 26px;
            border-bottom: 1px solid #DFE4E8;
        }

        .nx-members-card-header h2 {
            margin: 0;
            font-family: Georgia, serif;
            font-size: 22px;
            font-weight: 700;
            color: #0D2942;
        }

        .nx-members-card-header i {
            color: #DF9000;
            font-size: 21px;
        }

        .nx-members-card-body {
            padding: 26px;
        }

        /* =========================================
           INFORMATION NOTICE
           ========================================= */

        .nx-members-notice {
            background: #FFF8E8;
            border-left: 4px solid #DF9000;
            border-radius: 6px;
            color: #674600;
            font-size: 15px;
            line-height: 1.6;
            padding: 16px 18px;
            margin-bottom: 24px;
        }

        /* =========================================
           ADD MEMBER FORM
           ========================================= */

        .nx-members-form-grid {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 24px;
        }

        .nx-members-group {
            display: flex;
            flex-direction: column;
            min-width: 0;
        }

        .nx-members-group label {
            display: block;
            color: #0D2942;
            font-size: 15px;
            font-weight: 600;
            margin-bottom: 9px;
        }

        .nx-members-required {
            color: #B42318;
        }

        .nx-members-input {
            width: 100%;
            max-width: none;
            min-height: 50px;
            padding: 12px 15px;
            border: 1px solid #AAB6C2;
            background: #FFFFFF;
            color: #0D2942;
            font-size: 16px;
            border-radius: 6px;
            transition: border-color 0.2s ease;
        }

        .nx-members-input:focus {
            outline: none;
            border-color: #DF9000;
            box-shadow: 0 0 0 3px rgba(223, 144, 0, 0.15);
        }

        .nx-members-input:disabled {
            background: #F1F5F9;
            color: #64748B;
            cursor: not-allowed;
        }

        /* =========================================
           MAIN ACTION BUTTONS
           ========================================= */

        .nx-members-actions {
            display: flex;
            justify-content: flex-end;
            align-items: center;
            flex-wrap: wrap;
            gap: 14px;
            margin-top: 24px;
        }

        .nx-members-button,
        .nx-members-back,
        .nx-members-profile-btn {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            min-height: 48px;
            padding: 12px 24px;
            border-radius: 7px;
            font-size: 15px;
            font-weight: 600;
            text-decoration: none;
            text-align: center;
            cursor: pointer;
            transition: all 0.2s ease;
        }

        .nx-members-button {
            background: #0D2942;
            color: #FFFFFF;
            border: 1px solid #0D2942;
        }

        .nx-members-button:hover:not(:disabled) {
            background: #173E60;
            color: #FFFFFF;
        }

        .nx-members-button:disabled {
            opacity: 0.6;
            cursor: not-allowed;
        }

        .nx-members-back {
            background: #FFFFFF;
            color: #0D2942;
            border: 1px solid #0D2942;
        }

        .nx-members-back:hover {
            background: #F1F5F9;
            color: #0D2942;
            text-decoration: none;
        }

        .nx-members-profile-btn {
            background: #DF9000;
            color: #0D2942;
            border: 1px solid #DF9000;
        }

        .nx-members-profile-btn:hover {
            background: #F2A900;
            border-color: #F2A900;
            color: #0D2942;
            text-decoration: none;
        }

        /* =========================================
           MEMBERS TABLE
           ========================================= */

        .nx-members-table-wrapper {
            width: 100%;
            overflow-x: auto;
            border: 1px solid #DFE4E8;
            border-radius: 8px;
        }

        .nx-members-table {
            width: 100%;
            min-width: 1050px;
            border-collapse: collapse;
            margin: 0;
        }

        .nx-members-table th {
            background: #0D2942;
            color: #FFFFFF;
            font-size: 14px;
            font-weight: 600;
            padding: 17px 16px;
            text-align: left;
            vertical-align: middle;
            white-space: nowrap;
        }

        .nx-members-table td {
            padding: 17px 16px;
            color: #0D2942;
            font-size: 15px;
            border-bottom: 1px solid #E4E9EF;
            text-align: left;
            vertical-align: middle;
            overflow-wrap: anywhere;
        }

        .nx-members-table tr:nth-child(even) {
            background: #F8FAFC;
        }

        .nx-members-table tr:hover {
            background: #F3F6FA;
        }

        .nx-members-table tr:last-child td {
            border-bottom: none;
        }

        .nx-members-table td:first-child {
            font-weight: 600;
            min-width: 150px;
        }

        /* =========================================
           MEMBERSHIP STATUS BADGES
           ========================================= */

        .nx-member-badge {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            padding: 6px 13px;
            border-radius: 20px;
            font-size: 13px;
            font-weight: 600;
            white-space: nowrap;
        }

        .nx-member-active {
            background: #DCFCE7;
            color: #166534;
        }

        .nx-member-inactive {
            background: #FEE2E2;
            color: #B91C1C;
        }

        .nx-member-primary {
            background: #FFF3CD;
            color: #805400;
        }

        .nx-member-regular {
            background: #E8EFF8;
            color: #164C80;
        }

        /* =========================================
           MEMBER MANAGEMENT BUTTONS
           ========================================= */

        .nx-member-actions {
            display: flex;
            align-items: center;
            flex-wrap: wrap;
            gap: 8px;
        }

        .nx-member-edit-btn,
        .nx-member-save-btn,
        .nx-member-cancel-btn,
        .nx-member-activate-btn,
        .nx-member-deactivate-btn,
        .nx-member-transfer-btn {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            padding: 9px 15px;
            border-radius: 6px;
            font-size: 14px;
            font-weight: 600;
            text-decoration: none;
            white-space: nowrap;
            cursor: pointer;
            transition: all 0.2s ease;
        }

        /* Edit Designation */

        .nx-member-edit-btn {
            background: #0D2942;
            color: #FFFFFF;
            border: 1px solid #0D2942;
        }

        .nx-member-edit-btn:hover {
            background: #163D5E;
            color: #FFFFFF;
            text-decoration: none;
        }

        /* Save Designation */

        .nx-member-save-btn {
            background: #DF9000;
            color: #0D2942;
            border: 1px solid #DF9000;
        }

        .nx-member-save-btn:hover {
            background: #F2A900;
            color: #0D2942;
            text-decoration: none;
        }

        /* Cancel Editing */

        .nx-member-cancel-btn {
            background: #FFFFFF;
            color: #0D2942;
            border: 1px solid #0D2942;
        }

        .nx-member-cancel-btn:hover {
            background: #F0F4F8;
            color: #0D2942;
            text-decoration: none;
        }

        /* Activate Member */

        .nx-member-activate-btn {
            background: #E8F7EF;
            color: #146C43;
            border: 1px solid #198754;
        }

        .nx-member-activate-btn:hover {
            background: #146C43;
            color: #FFFFFF;
            text-decoration: none;
        }

        /* Deactivate Member */

        .nx-member-deactivate-btn {
            background: #FFF1F1;
            color: #B42318;
            border: 1px solid #DC3545;
        }

        .nx-member-deactivate-btn:hover {
            background: #B42318;
            color: #FFFFFF;
            text-decoration: none;
        }

        /* Transfer Primary Membership */

        .nx-member-transfer-btn {
            background: #F3EEFF;
            color: #59359A;
            border: 1px solid #7952B3;
        }

        .nx-member-transfer-btn:hover {
            background: #59359A;
            color: #FFFFFF;
            text-decoration: none;
        }

        /* Protected Primary Membership */

        .nx-member-protected {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            padding: 7px 12px;
            background: #FFF4DA;
            color: #805400;
            border: 1px solid #E8C779;
            border-radius: 6px;
            font-size: 13px;
            font-weight: 600;
            white-space: nowrap;
        }

        /* =========================================
           INLINE DESIGNATION EDITING
           ========================================= */

        .nx-member-edit-input {
            width: 100%;
            min-width: 160px;
            max-width: 280px;
            padding: 10px 12px;
            border: 1px solid #AAB6C2;
            border-radius: 6px;
            background: #FFFFFF;
            color: #0D2942;
            font-size: 15px;
        }

        .nx-member-edit-input:focus {
            outline: none;
            border-color: #DF9000;
            box-shadow: 0 0 0 3px rgba(223, 144, 0, 0.15);
        }

        .nx-member-edit-row {
            background: #FFF8E8 !important;
        }

        .nx-member-edit-help {
            display: block;
            margin-top: 6px;
            color: #596A7A;
            font-size: 12px;
        }

        /* =========================================
           EMPTY MEMBERS STATE
           ========================================= */

        .nx-members-empty {
            padding: 40px 20px;
            background: #F8FAFC;
            border: 1px dashed #CBD5E1;
            border-radius: 8px;
            color: #596A7A;
            text-align: center;
            font-size: 16px;
        }

        .nx-members-empty i {
            display: block;
            font-size: 32px;
            color: #64748B;
            margin-bottom: 12px;
        }

        /* =========================================
           SUCCESS AND ERROR MESSAGES
           ========================================= */

        .nx-members-message {
            display: block;
            padding: 16px 20px;
            margin-bottom: 24px;
            background: #FEF2F2;
            border: 1px solid #FECACA;
            border-radius: 8px;
            color: #B91C1C;
            font-size: 15px;
            line-height: 1.6;
        }

        .nx-members-success {
            background: #F0FDF4;
            border-color: #BBF7D0;
            color: #166534;
        }

        /* =========================================
           ACCESSIBILITY
           ========================================= */

        .nx-members-page a:focus-visible,
        .nx-members-page input[type="submit"]:focus-visible {
            outline: 3px solid #DF9000;
            outline-offset: 3px;
        }

        /* =========================================
           RESPONSIVE TABLET DESIGN
           ========================================= */

        @media (max-width: 950px) {

            .nx-members-stats {
                grid-template-columns: repeat(2, minmax(0, 1fr));
            }
        }

        /* =========================================
           RESPONSIVE MOBILE DESIGN
           ========================================= */

        @media (max-width: 650px) {

            .nx-members-page {
                padding: 24px 14px 40px;
            }

            .nx-members-header {
                padding: 22px;
                gap: 15px;
                flex-direction: column;
                align-items: flex-start;
            }

            .nx-members-icon {
                width: 58px;
                height: 58px;
                min-width: 58px;
                font-size: 25px;
            }

            .nx-members-header h1 {
                font-size: 24px;
            }

            .nx-members-header p {
                font-size: 15px;
            }

            .nx-members-stats {
                gap: 12px;
            }

            .nx-member-stat {
                padding: 15px;
            }

            .nx-member-stat-title {
                font-size: 13px;
            }

            .nx-member-stat-value {
                font-size: 26px;
            }

            .nx-member-stat-icon {
                width: 34px;
                height: 34px;
                min-width: 34px;
                font-size: 16px;
            }

            .nx-members-card-header {
                padding: 17px 20px;
            }

            .nx-members-card-header h2 {
                font-size: 19px;
            }

            .nx-members-card-body {
                padding: 18px;
            }

            .nx-members-form-grid {
                grid-template-columns: 1fr;
                gap: 18px;
            }

            .nx-members-actions {
                flex-direction: column;
                align-items: stretch;
            }

            .nx-members-button,
            .nx-members-back,
            .nx-members-profile-btn {
                width: 100%;
            }

            .nx-member-actions {
                gap: 6px;
            }

            .nx-member-edit-btn,
            .nx-member-save-btn,
            .nx-member-cancel-btn,
            .nx-member-activate-btn,
            .nx-member-deactivate-btn,
            .nx-member-transfer-btn {
                padding: 8px 12px;
                font-size: 13px;
            }

            .nx-member-edit-input {
                min-width: 150px;
            }
        }

        @media (max-width: 380px) {

            .nx-members-stats {
                grid-template-columns: 1fr;
            }
        }

    </style>

</asp:Content>


<asp:Content ID="Content2"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <section class="nx-members-page">

        <div class="nx-members-wrapper">

            <%-- =====================================
                 BREADCRUMB
                 ===================================== --%>

            <nav class="nx-members-breadcrumb"
                aria-label="Breadcrumb">

                <a href="~/Default.aspx"
                    runat="server">

                    Home

                </a>

                <span aria-hidden="true">/</span>

                <span>School</span>

                <span aria-hidden="true">/</span>

                <strong aria-current="page">
                    School Members
                </strong>

            </nav>


            <%-- =====================================
                 NOTIFICATION MESSAGE
                 ===================================== --%>

            <div aria-live="polite">

                <asp:Label ID="lblMessage"
                    runat="server"
                    CssClass="nx-members-message"
                    Visible="false" />

            </div>


            <%-- =====================================
                 AUTHORIZED MEMBERS PANEL
                 ===================================== --%>

            <asp:Panel ID="pnlMembers"
                runat="server"
                Visible="false">


                <%-- PAGE HEADER --%>

                <div class="nx-members-header">

                    <div class="nx-members-icon">

                        <i class="fa-solid fa-users"
                            aria-hidden="true"></i>

                    </div>

                    <div class="nx-members-heading">

                        <h1>School Members</h1>

                        <p>

                            <asp:Label ID="lblSchoolName"
                                runat="server"
                                Text="School membership information" />

                        </p>

                    </div>

                </div>


                <%-- =====================================
                     DYNAMIC STATISTICS CARDS
                     ===================================== --%>

                <div class="nx-members-stats">


                    <%-- TOTAL MEMBERS --%>

                    <div class="nx-member-stat">

                        <div class="nx-member-stat-top">

                            <span class="nx-member-stat-title">
                                Total Members
                            </span>

                            <div class="nx-member-stat-icon nx-stat-total">

                                <i class="fa-solid fa-users"
                                    aria-hidden="true"></i>

                            </div>

                        </div>

                        <asp:Label ID="lblTotalMembers"
                            runat="server"
                            CssClass="nx-member-stat-value"
                            Text="0" />

                    </div>


                    <%-- ACTIVE MEMBERS --%>

                    <div class="nx-member-stat">

                        <div class="nx-member-stat-top">

                            <span class="nx-member-stat-title">
                                Active Members
                            </span>

                            <div class="nx-member-stat-icon nx-stat-active">

                                <i class="fa-solid fa-user-check"
                                    aria-hidden="true"></i>

                            </div>

                        </div>

                        <asp:Label ID="lblActiveMembers"
                            runat="server"
                            CssClass="nx-member-stat-value"
                            Text="0" />

                    </div>


                    <%-- INACTIVE MEMBERS --%>

                    <div class="nx-member-stat">

                        <div class="nx-member-stat-top">

                            <span class="nx-member-stat-title">
                                Inactive Members
                            </span>

                            <div class="nx-member-stat-icon nx-stat-inactive">

                                <i class="fa-solid fa-user-slash"
                                    aria-hidden="true"></i>

                            </div>

                        </div>

                        <asp:Label ID="lblInactiveMembers"
                            runat="server"
                            CssClass="nx-member-stat-value"
                            Text="0" />

                    </div>


                    <%-- PRIMARY MEMBERS --%>

                    <div class="nx-member-stat">

                        <div class="nx-member-stat-top">

                            <span class="nx-member-stat-title">
                                Primary Members
                            </span>

                            <div class="nx-member-stat-icon nx-stat-primary">

                                <i class="fa-solid fa-user-shield"
                                    aria-hidden="true"></i>

                            </div>

                        </div>

                        <asp:Label ID="lblPrimaryMembers"
                            runat="server"
                            CssClass="nx-member-stat-value"
                            Text="0" />

                    </div>

                </div>


                <%-- =====================================
                     ADD SCHOOL MEMBER
                     ===================================== --%>

                <asp:Panel ID="pnlAddMember"
                    runat="server"
                    CssClass="nx-members-card"
                    Visible="false">

                    <div class="nx-members-card-header">

                        <i class="fa-solid fa-user-plus"
                            aria-hidden="true"></i>

                        <h2>Add New Member</h2>

                    </div>

                    <div class="nx-members-card-body">

                        <div class="nx-members-notice">

                            <strong>Important:</strong>

                            Enter the registered email address of an
                            active NirmaanX user who has the
                            School Representative role.

                        </div>


                        <div class="nx-members-form-grid">

                            <%-- REGISTERED EMAIL ADDRESS --%>

                            <div class="nx-members-group">

                                <asp:Label runat="server"
                                    AssociatedControlID="txtMemberEmail">

                                    Registered Email Address

                                    <span class="nx-members-required">
                                        *
                                    </span>

                                </asp:Label>

                                <asp:TextBox ID="txtMemberEmail"
                                    runat="server"
                                    TextMode="Email"
                                    MaxLength="150"
                                    CssClass="nx-members-input"
                                    placeholder="Enter registered email address"
                                    aria-required="true"
                                    Enabled="false" />

                            </div>


                            <%-- MEMBER DESIGNATION --%>

                            <div class="nx-members-group">

                                <asp:Label runat="server"
                                    AssociatedControlID="txtDesignation"
                                    Text="Designation" />

                                <asp:TextBox ID="txtDesignation"
                                    runat="server"
                                    TextMode="SingleLine"
                                    MaxLength="100"
                                    CssClass="nx-members-input"
                                    placeholder="e.g. Teacher or Assistant Teacher"
                                    Enabled="false" />

                            </div>

                        </div>


                        <%-- ADD MEMBER BUTTON --%>

                        <div class="nx-members-actions">

                            <asp:Button ID="btnAddMember"
                                runat="server"
                                Text="Add Member"
                                CssClass="nx-members-button"
                                ValidationGroup="AddSchoolMember"
                                CausesValidation="true"
                                Enabled="false" />

                        </div>

                    </div>

                </asp:Panel>


                <%-- =====================================
                     SCHOOL MEMBERS LIST
                     ===================================== --%>

                <div class="nx-members-card">

                    <div class="nx-members-card-header">

                        <i class="fa-solid fa-list"
                            aria-hidden="true"></i>

                        <h2>School Members List</h2>

                    </div>

                    <div class="nx-members-card-body">

                        <div class="nx-members-table-wrapper">

                            <asp:GridView
                                ID="gvMembers"
                                runat="server"
                                AutoGenerateColumns="false"
                                CssClass="nx-members-table"
                                GridLines="None"
                                ShowHeaderWhenEmpty="true"
                                DataKeyNames="SchoolMemberID"
                                EnableViewState="true"
                                UseAccessibleHeader="true"
                                EmptyDataText="No members found.">

                                <EditRowStyle
                                    CssClass="nx-member-edit-row" />

                                <Columns>


                                    <%-- MEMBER NAME --%>

                                    <asp:BoundField
                                        DataField="FullName"
                                        HeaderText="Member Name"
                                        HtmlEncode="true"
                                        ReadOnly="true" />


                                    <%-- DESIGNATION --%>

                                    <asp:TemplateField
                                        HeaderText="Designation">

                                        <ItemTemplate>

                                            <%#:
                                                string.IsNullOrWhiteSpace(
                                                    Convert.ToString(
                                                        Eval("Designation"))
                                                )
                                                ? "Not provided"
                                                : Convert.ToString(
                                                    Eval("Designation"))
                                            %>

                                        </ItemTemplate>

                                        <EditItemTemplate>

                                            <asp:TextBox
                                                ID="txtEditDesignation"
                                                runat="server"
                                                CssClass="nx-member-edit-input"
                                                TextMode="SingleLine"
                                                MaxLength="100"
                                                Text='<%# Convert.ToString(Eval("Designation")) %>'
                                                placeholder="Enter designation"
                                                aria-label="Member designation"
                                                autocomplete="off" />

                                            <span class="nx-member-edit-help">
                                                Maximum 100 characters.
                                            </span>

                                        </EditItemTemplate>

                                    </asp:TemplateField>


                                    <%-- MEMBERSHIP TYPE --%>

                                    <asp:TemplateField
                                        HeaderText="Membership">

                                        <ItemTemplate>

                                            <asp:Label
                                                ID="lblMemberType"
                                                runat="server"
                                                Text='<%# Convert.ToBoolean(Eval("IsPrimary"))
                                                    ? "Primary"
                                                    : "Member" %>'
                                                CssClass='<%# Convert.ToBoolean(Eval("IsPrimary"))
                                                    ? "nx-member-badge nx-member-primary"
                                                    : "nx-member-badge nx-member-regular" %>' />

                                        </ItemTemplate>

                                    </asp:TemplateField>


                                    <%-- MEMBERSHIP STATUS --%>

                                    <asp:TemplateField
                                        HeaderText="Status">

                                        <ItemTemplate>

                                            <asp:Label
                                                ID="lblMemberStatus"
                                                runat="server"
                                                Text='<%# Convert.ToBoolean(Eval("IsActive"))
                                                    ? "Active"
                                                    : "Inactive" %>'
                                                CssClass='<%# Convert.ToBoolean(Eval("IsActive"))
                                                    ? "nx-member-badge nx-member-active"
                                                    : "nx-member-badge nx-member-inactive" %>' />

                                        </ItemTemplate>

                                    </asp:TemplateField>


                                    <%-- JOINED DATE --%>

                                    <asp:TemplateField
                                        HeaderText="Joined Date">

                                        <ItemTemplate>

                                            <%#: Eval(
                                                "JoinedAt",
                                                "{0:dd MMM yyyy}") %>

                                        </ItemTemplate>

                                    </asp:TemplateField>


                                    <%-- MEMBER MANAGEMENT ACTIONS --%>

                                    <asp:TemplateField
                                        HeaderText="Actions"
                                        Visible="false">

                                        <ItemTemplate>

                                            <div class="nx-member-actions">


                                                <%-- EDIT DESIGNATION --%>

                                                <asp:LinkButton
                                                    ID="btnEditDesignation"
                                                    runat="server"
                                                    Text="Edit Designation"
                                                    CssClass="nx-member-edit-btn"
                                                    CommandName="Edit"
                                                    CausesValidation="false"
                                                    Visible='<%# Convert.ToBoolean(Eval("IsActive")) %>'
                                                    ToolTip="Edit member designation" />


                                                <%-- DEACTIVATE MEMBER --%>

                                                <asp:LinkButton
                                                    ID="btnDeactivateMember"
                                                    runat="server"
                                                    Text="Deactivate"
                                                    CssClass="nx-member-deactivate-btn"
                                                    CommandName="DeactivateMember"
                                                    CommandArgument='<%# Eval("SchoolMemberID") %>'
                                                    CausesValidation="false"
                                                    Visible='<%# Convert.ToBoolean(Eval("IsActive"))
                                                        && !Convert.ToBoolean(Eval("IsPrimary")) %>'
                                                    OnClientClick="if (!confirm('Are you sure you want to deactivate this school member? This member will lose access to this school.')) return false;"
                                                    ToolTip="Deactivate school member" />


                                                <%-- ACTIVATE MEMBER --%>

                                                <asp:LinkButton
                                                    ID="btnActivateMember"
                                                    runat="server"
                                                    Text="Activate"
                                                    CssClass="nx-member-activate-btn"
                                                    CommandName="ActivateMember"
                                                    CommandArgument='<%# Eval("SchoolMemberID") %>'
                                                    CausesValidation="false"
                                                    Visible='<%# !Convert.ToBoolean(Eval("IsActive"))
                                                        && !Convert.ToBoolean(Eval("IsPrimary")) %>'
                                                    OnClientClick="if (!confirm('Are you sure you want to activate this school member and restore school access?')) return false;"
                                                    ToolTip="Activate school member" />


                                                <%-- TRANSFER PRIMARY MEMBERSHIP --%>

                                                <asp:LinkButton
                                                    ID="btnTransferPrimary"
                                                    runat="server"
                                                    Text="Transfer Primary"
                                                    CssClass="nx-member-transfer-btn"
                                                    CommandName="TransferPrimary"
                                                    CommandArgument='<%# Eval("SchoolMemberID") %>'
                                                    CausesValidation="false"
                                                    Visible='<%# Convert.ToBoolean(Eval("IsActive"))
                                                        && !Convert.ToBoolean(Eval("IsPrimary")) %>'
                                                    OnClientClick="if (!confirmPrimaryTransfer(this)) return false;"
                                                    ToolTip="Transfer primary membership to this member" />


                                                <%-- PROTECTED PRIMARY MEMBER --%>

                                                <asp:Label
                                                    ID="lblPrimaryProtected"
                                                    runat="server"
                                                    Text="Protected"
                                                    CssClass="nx-member-protected"
                                                    Visible='<%# Convert.ToBoolean(Eval("IsPrimary")) %>'
                                                    ToolTip="Primary membership cannot be deactivated." />

                                            </div>

                                        </ItemTemplate>


                                        <%-- INLINE EDITING ACTIONS --%>

                                        <EditItemTemplate>

                                            <div class="nx-member-actions">

                                                <%-- SAVE DESIGNATION --%>

                                                <asp:LinkButton
                                                    ID="btnSaveDesignation"
                                                    runat="server"
                                                    Text="Save"
                                                    CssClass="nx-member-save-btn"
                                                    CommandName="Update"
                                                    CausesValidation="false"
                                                    ToolTip="Save designation changes" />


                                                <%-- CANCEL EDITING --%>

                                                <asp:LinkButton
                                                    ID="btnCancelDesignation"
                                                    runat="server"
                                                    Text="Cancel"
                                                    CssClass="nx-member-cancel-btn"
                                                    CommandName="Cancel"
                                                    CausesValidation="false"
                                                    ToolTip="Cancel editing" />

                                            </div>

                                        </EditItemTemplate>

                                    </asp:TemplateField>

                                </Columns>

                            </asp:GridView>

                        </div>


                        <%-- EMPTY MEMBERS STATE --%>

                        <asp:Panel ID="pnlEmptyMembers"
                            runat="server"
                            CssClass="nx-members-empty"
                            Visible="false">

                            <i class="fa-solid fa-users"
                                aria-hidden="true"></i>

                            <asp:Label ID="lblEmptyMessage"
                                runat="server"
                                Text="No school members found." />

                        </asp:Panel>

                    </div>

                </div>


                <%-- =====================================
                     DYNAMIC NAVIGATION
                     ===================================== --%>

                <%-- =========================================
     SCHOOL MEMBERS NAVIGATION
     ========================================= --%>

<div class="nx-members-actions">

    <%-- BACK TO HOME --%>

    <a href="~/Default.aspx"
        runat="server"
        class="nx-members-back">

        <i class="fa-solid fa-house"
            aria-hidden="true"></i>

        Back to Home

    </a>


    <%-- BACK TO MY SCHOOLS --%>

    <a href="~/Pages/School/MySchools.aspx"
        runat="server"
        class="nx-members-back">

        <i class="fa-solid fa-arrow-left"
            aria-hidden="true"></i>

        Back to My Schools

    </a>


    <%-- DYNAMIC BACK TO SCHOOL PROFILE --%>

    <asp:HyperLink
        ID="lnkBackToProfile"
        runat="server"
        CssClass="nx-members-profile-btn"
        Visible="false"
        ToolTip="Return to school profile"
        Text="Back to School Profile" />

</div>

            </asp:Panel>

        </div>

    </section>


    <%-- =========================================
         TRANSFER PRIMARY CONFIRMATION
         ========================================= --%>

    <script>

function confirmPrimaryTransfer(
    button = document.createElement("a")
) {

    var row = button.closest("tr");

    if (!row) {
        return false;
    }

    var nameCell = row.querySelector("td");

    if (!nameCell) {
        return false;
    }

    var memberName =
        (nameCell.textContent || "").trim();

    if (!memberName) {
        memberName = "the selected member";
    }

    var confirmationMessage =
        "TRANSFER PRIMARY MEMBERSHIP\n\n" +

        "Selected Member: " + memberName + "\n\n" +

        "Are you sure you want to transfer " +
        "primary membership to this member?\n\n" +

        "After this transfer:\n\n" +

        "1. The selected member will become the " +
        "Primary School Representative.\n\n" +

        "2. You will become a regular school member.\n\n" +

        "3. You will lose primary membership " +
        "management permissions.\n\n" +

        "4. You cannot reverse this transfer yourself.\n\n" +

        "Do you want to continue?";

    return window.confirm(confirmationMessage);
}

</script>

</asp:Content>