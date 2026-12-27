<%@ Page Title="School Approval Details"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="SchoolApprovalDetails.aspx.cs"
    Inherits="NirmaanX.Web.Pages.School.SchoolApprovalDetails" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="HeadContent"
    runat="server">

    <style>

        /* =========================================
           PAGE LAYOUT
           ========================================= */

        .nx-ad-page {
            background: #fcfbf9;
            padding: 32px 0 60px;
            color: #102b40;
        }

        .nx-ad-page *,
        .nx-ad-page *::before,
        .nx-ad-page *::after {
            box-sizing: border-box;
        }

        .nx-ad-container {
            width: 94%;
            max-width: 1320px;
            margin: 0 auto;
        }

        /* =========================================
           BREADCRUMB
           ========================================= */

        .nx-ad-breadcrumb {
            display: flex;
            align-items: center;
            flex-wrap: wrap;
            gap: 10px;
            margin-bottom: 24px;
            font-size: 15px;
        }

        .nx-ad-breadcrumb a {
            color: #102b40;
            text-decoration: none;
        }

        .nx-ad-breadcrumb a:hover {
            text-decoration: underline;
        }

        .nx-ad-separator {
            color: #798692;
        }

        .nx-ad-current {
            color: #596b79;
            font-weight: 600;
        }

        /* =========================================
           PAGE HEADER
           ========================================= */

        .nx-ad-header {
            background: #0e2a40;
            border-radius: 14px;
            padding: 32px;
            margin-bottom: 26px;
            border-bottom: 4px solid #e4a11b;
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 24px;
        }

        .nx-ad-header-left {
            display: flex;
            align-items: center;
            gap: 20px;
        }

        .nx-ad-header-icon {
            width: 68px;
            height: 68px;
            min-width: 68px;
            border-radius: 14px;
            background: #fff0cf;
            color: #0e2a40;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 30px;
        }

        .nx-ad-header h1 {
            margin: 0 0 8px;
            font-family: Georgia, serif;
            font-size: 30px;
            font-weight: 700;
            color: #ffffff;
        }

        .nx-ad-header p {
            margin: 0;
            color: #dce6ed;
            font-size: 16px;
            line-height: 1.6;
        }

        .nx-ad-reviewer {
            background: rgba(255,255,255,0.10);
            border: 1px solid rgba(255,255,255,0.22);
            padding: 14px 20px;
            border-radius: 10px;
            color: #ffffff;
        }

        .nx-ad-reviewer-title {
            display: block;
            font-size: 13px;
            color: #dce6ed;
            margin-bottom: 5px;
        }

        .nx-ad-reviewer-role {
            display: block;
            font-size: 17px;
            font-weight: 700;
            color: #ffcb62;
        }

        /* =========================================
           MESSAGES
           ========================================= */

        .nx-ad-message {
            display: block;
            padding: 16px 20px;
            border-radius: 8px;
            margin-bottom: 24px;
            font-size: 15px;
            line-height: 1.6;
        }

        .nx-ad-error {
            background: #fff1f1;
            border: 1px solid #efbaba;
            color: #a51d2b;
        }

        .nx-ad-success {
            background: #eaf8ef;
            border: 1px solid #a8ddbb;
            color: #176638;
        }

        .nx-ad-warning {
            background: #fff7df;
            border: 1px solid #ead18d;
            color: #795400;
        }

        /* =========================================
           SCHOOL SUMMARY
           ========================================= */

        .nx-ad-summary {
            background: #ffffff;
            border: 1px solid #dce3e8;
            border-radius: 14px;
            padding: 28px;
            margin-bottom: 24px;
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 24px;
            box-shadow: 0 4px 16px rgba(14,42,64,0.05);
        }

        .nx-ad-school-info {
            display: flex;
            align-items: center;
            gap: 20px;
            min-width: 0;
        }

        .nx-ad-school-icon {
            width: 74px;
            height: 74px;
            min-width: 74px;
            border-radius: 14px;
            background: #fff2d6;
            color: #0e2a40;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 32px;
        }

        .nx-ad-school-name {
            font-family: Georgia, serif;
            font-size: 25px;
            font-weight: 700;
            color: #0e2a40;
            margin: 0 0 8px;
            overflow-wrap: anywhere;
        }

        .nx-ad-school-code {
            font-size: 15px;
            color: #526674;
        }

        /* =========================================
           VERIFICATION STATUS
           ========================================= */

        .nx-ad-status-area {
            text-align: right;
        }

        .nx-ad-status-title {
            display: block;
            font-size: 14px;
            color: #647684;
            margin-bottom: 10px;
        }

        .nx-ad-status {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            padding: 9px 18px;
            border-radius: 30px;
            font-size: 14px;
            font-weight: 700;
            background: #edf1f4;
            color: #465966;
        }

        .nx-ad-pending {
            background: #fff1ca;
            color: #795300;
            border: 1px solid #efcf78;
        }

        .nx-ad-approved {
            background: #e6f7ec;
            color: #176638;
            border: 1px solid #a9dfba;
        }

        .nx-ad-rejected {
            background: #ffeded;
            color: #a6202c;
            border: 1px solid #efb4b4;
        }

        .nx-ad-changes {
            background: #e6f2ff;
            color: #174d87;
            border: 1px solid #b7d5f5;
        }

        /* =========================================
           INFORMATION CARD
           ========================================= */

        .nx-ad-card {
            background: #ffffff;
            border-radius: 14px;
            border: 1px solid #dce3e8;
            margin-bottom: 24px;
            overflow: hidden;
            box-shadow: 0 4px 16px rgba(14,42,64,0.045);
        }

        .nx-ad-card-header {
            display: flex;
            align-items: center;
            gap: 14px;
            padding: 22px 28px;
            border-bottom: 1px solid #e4e9ed;
            background: #ffffff;
        }

        .nx-ad-card-icon {
            width: 44px;
            height: 44px;
            min-width: 44px;
            border-radius: 10px;
            background: #fff0cf;
            color: #0e2a40;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 19px;
        }

        .nx-ad-card-header h2 {
            margin: 0;
            color: #0e2a40;
            font-family: Georgia, serif;
            font-size: 22px;
            font-weight: 700;
        }

        .nx-ad-card-body {
            padding: 28px;
        }

        /* =========================================
           INFORMATION GRID
           ========================================= */

        .nx-ad-grid {
            display: grid;
            grid-template-columns: repeat(3, minmax(0, 1fr));
            gap: 20px;
        }

        .nx-ad-item {
            padding: 18px;
            background: #f8fafb;
            border: 1px solid #e5eaee;
            border-radius: 10px;
            min-width: 0;
        }

        .nx-ad-full {
            grid-column: 1 / -1;
        }

        .nx-ad-label {
            font-size: 14px;
            font-weight: 600;
            color: #5d7080;
            margin-bottom: 9px;
        }

        .nx-ad-value {
            font-size: 16px;
            font-weight: 600;
            line-height: 1.6;
            color: #102b40;
            overflow-wrap: anywhere;
        }

        .nx-ad-address {
            white-space: pre-line;
        }

        /* =========================================
           REVIEWER REMARKS
           ========================================= */

        .nx-ad-remarks-label {
            display: block;
            font-size: 16px;
            font-weight: 600;
            color: #0e2a40;
            margin-bottom: 10px;
        }

        .nx-ad-textarea {
            width: 100%;
            max-width: 100%;
            min-height: 155px;
            border: 1px solid #bdc9d2;
            border-radius: 8px;
            background: #ffffff;
            color: #102b40;
            padding: 15px;
            font-size: 16px;
            line-height: 1.6;
            resize: vertical;
            outline: none;
        }

        .nx-ad-textarea:focus {
            border-color: #0e2a40;
            box-shadow: 0 0 0 3px rgba(14,42,64,0.10);
        }

        .nx-ad-remarks-footer {
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 10px;
            margin-top: 10px;
        }

        .nx-ad-help {
            font-size: 14px;
            color: #5d7080;
        }

        .nx-ad-counter {
            font-size: 14px;
            font-weight: 600;
            color: #526674;
        }

        .nx-ad-validation {
            color: #b42318;
            font-size: 14px;
            margin-top: 10px;
        }

        /* =========================================
           REVIEW NOTICE
           ========================================= */

        .nx-ad-notice {
            display: flex;
            align-items: flex-start;
            gap: 14px;
            background: #fff8e8;
            border: 1px solid #ebd69e;
            border-left: 4px solid #d79914;
            border-radius: 8px;
            padding: 18px;
            margin-bottom: 24px;
            color: #684b0c;
            line-height: 1.7;
        }

        .nx-ad-notice i {
            font-size: 19px;
            margin-top: 4px;
        }

        .nx-ad-notice p {
            margin: 0;
            font-size: 15px;
        }

        /* =========================================
           ACTION BUTTONS
           ========================================= */

        .nx-ad-actions {
            border-top: 1px solid #e1e7eb;
            margin-top: 28px;
            padding-top: 24px;
            display: flex;
            align-items: center;
            justify-content: flex-end;
            flex-wrap: wrap;
            gap: 14px;
        }

        .nx-ad-btn {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            text-decoration: none;
            border-radius: 8px;
            padding: 14px 24px;
            min-height: 50px;
            font-size: 15px;
            font-weight: 600;
            cursor: pointer;
            border: 1px solid transparent;
            transition: background-color 0.2s ease;
        }

        .nx-ad-btn:focus-visible {
            outline: 3px solid #d99a19;
            outline-offset: 3px;
        }

        .nx-ad-btn-approve {
            background: #187541;
            color: #ffffff;
        }

        .nx-ad-btn-approve:hover {
            background: #105a30;
            color: #ffffff;
        }

        .nx-ad-btn-reject {
            background: #b4232e;
            color: #ffffff;
        }

        .nx-ad-btn-reject:hover {
            background: #921b24;
            color: #ffffff;
        }

        .nx-ad-btn-changes {
            background: #e4a11b;
            color: #102b40;
        }

        .nx-ad-btn-changes:hover {
            background: #cc8e10;
            color: #102b40;
        }

        .nx-ad-btn-back {
            background: #ffffff;
            color: #0e2a40;
            border: 1px solid #0e2a40;
            gap: 10px;
        }

        .nx-ad-btn-back:hover {
            background: #0e2a40;
            color: #ffffff;
        }

        .nx-ad-btn:disabled {
            opacity: 0.55;
            cursor: not-allowed;
        }

        /* =========================================
           READ ONLY REVIEW INFORMATION
           ========================================= */

        .nx-ad-readonly {
            background: #edf5fc;
            border: 1px solid #c8dff3;
            color: #174970;
            padding: 20px;
            border-radius: 10px;
            margin-bottom: 24px;
            line-height: 1.7;
        }

        /* =========================================
           FOOTER NAVIGATION
           ========================================= */

        .nx-ad-footer {
            display: flex;
            align-items: center;
            justify-content: flex-start;
            margin-top: 26px;
        }

        /* =========================================
           RESPONSIVE TABLET
           ========================================= */

        @media (max-width: 992px) {

            .nx-ad-grid {
                grid-template-columns:
                    repeat(2, minmax(0, 1fr));
            }

            .nx-ad-header {
                padding: 26px;
            }

            .nx-ad-header h1 {
                font-size: 26px;
            }
        }

        /* =========================================
           RESPONSIVE MOBILE
           ========================================= */

        @media (max-width: 640px) {

            .nx-ad-page {
                padding: 20px 0 40px;
            }

            .nx-ad-container {
                width: 92%;
            }

            .nx-ad-grid {
                grid-template-columns: 1fr;
                gap: 14px;
            }

            .nx-ad-header {
                padding: 22px;
                align-items: flex-start;
            }

            .nx-ad-header-left {
                align-items: flex-start;
            }

            .nx-ad-header-icon {
                width: 48px;
                height: 48px;
                min-width: 48px;
                font-size: 22px;
            }

            .nx-ad-header h1 {
                font-size: 23px;
            }

            .nx-ad-header p {
                font-size: 14px;
            }

            .nx-ad-reviewer {
                width: 100%;
            }

            .nx-ad-summary {
                padding: 20px;
            }

            .nx-ad-school-info {
                align-items: flex-start;
            }

            .nx-ad-school-icon {
                width: 50px;
                height: 50px;
                min-width: 50px;
                font-size: 23px;
            }

            .nx-ad-school-name {
                font-size: 21px;
            }

            .nx-ad-status-area {
                text-align: left;
            }

            .nx-ad-card-header {
                padding: 18px;
            }

            .nx-ad-card-header h2 {
                font-size: 19px;
            }

            .nx-ad-card-body {
                padding: 18px;
            }

            .nx-ad-actions {
                flex-direction: column;
                align-items: stretch;
            }

            .nx-ad-btn {
                width: 100%;
            }

            .nx-ad-footer {
                display: block;
            }
        }

        .nx-ad-history { margin-top: 12px; }
        .nx-ad-history a.nx-ad-history-link {
            background: #0d2942; color: #fff; padding: 10px 18px;
            min-height: 44px; text-align: center; max-width: 100%;
        }
        .nx-ad-history a.nx-ad-history-link:hover { background: #174669; }
    </style>

</asp:Content>


<asp:Content ID="Content2"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <section class="nx-ad-page">

        <div class="nx-ad-container">

            <%-- =====================================
                 BREADCRUMB
                 ===================================== --%>

            <nav class="nx-ad-breadcrumb"
                aria-label="Breadcrumb">

                <a href="~/Default.aspx"
                    runat="server">
                    Home
                </a>

                <span class="nx-ad-separator">/</span>

                <a href="~/Pages/School/SchoolApprovalQueue.aspx"
                    runat="server">
                    School Approval Queue
                </a>

                <span class="nx-ad-separator">/</span>

                <span class="nx-ad-current"
                    aria-current="page">
                    School Approval Details
                </span>

            </nav>


            <%-- =====================================
                 SERVER MESSAGE
                 ===================================== --%>

            <div role="alert" aria-live="polite">

                <asp:Label
                    ID="lblMessage"
                    runat="server"
                    CssClass="nx-ad-message nx-ad-error"
                    Visible="false" />

            </div>


            <%-- =====================================
                 AUTHORIZED SCHOOL DETAILS
                 ===================================== --%>

            <asp:Panel
                ID="pnlApprovalDetails"
                runat="server"
                Visible="false">


                <%-- PAGE HEADER --%>

                <div class="nx-ad-header">

                    <div class="nx-ad-header-left">

                        <div class="nx-ad-header-icon">

                            <i class="fa-solid fa-clipboard-check"
                                aria-hidden="true"></i>

                        </div>

                        <div>

                            <h1>School Approval Details</h1>

                            <p>
                                Review school registration information
                                and verification details.
                            </p>

                        </div>

                    </div>

                    <div class="nx-ad-reviewer">

                        <span class="nx-ad-reviewer-title">
                            Reviewing As
                        </span>

                        <asp:Label
                            ID="lblReviewerRole"
                            runat="server"
                            CssClass="nx-ad-reviewer-role"
                            Text="—" />

                    </div>

                </div>


                <%-- =================================
                     SCHOOL SUMMARY
                     ================================= --%>

                <div class="nx-ad-summary">

                    <div class="nx-ad-school-info">

                        <div class="nx-ad-school-icon">

                            <i class="fa-solid fa-school"
                                aria-hidden="true"></i>

                        </div>

                        <div>

                            <h2 class="nx-ad-school-name">

                                <asp:Label
                                    ID="lblSchoolName"
                                    runat="server"
                                    Text="—" />

                            </h2>

                            <div class="nx-ad-school-code">

                                UDISE Code &nbsp;

                                <asp:Label
                                    ID="lblUDISECode"
                                    runat="server"
                                    Text="—" />

                            </div>

                        </div>

                    </div>

                    <div class="nx-ad-status-area">

                        <span class="nx-ad-status-title">
                            Verification Status
                        </span>

                        <asp:Label
                            ID="lblVerificationStatus"
                            runat="server"
                            CssClass="nx-ad-status"
                            Text="—" />

                        <div class="nx-ad-history">
                            <asp:HyperLink ID="lnkApprovalHistory" runat="server"
                                Text="View Approval History" CssClass="nx-ad-btn nx-ad-history-link"
                                EnableViewState="false" Visible="false" />
                        </div>

                    </div>

                </div>


                <%-- =================================
                     BASIC SCHOOL INFORMATION
                     ================================= --%>

                <div class="nx-ad-card">

                    <div class="nx-ad-card-header">

                        <div class="nx-ad-card-icon">

                            <i class="fa-solid fa-building-columns"
                                aria-hidden="true"></i>

                        </div>

                        <h2>School Information</h2>

                    </div>

                    <div class="nx-ad-card-body">

                        <div class="nx-ad-grid">

                            <div class="nx-ad-item">

                                <div class="nx-ad-label">
                                    School Type
                                </div>

                                <div class="nx-ad-value">

                                    <asp:Label
                                        ID="lblSchoolType"
                                        runat="server"
                                        Text="—" />

                                </div>

                            </div>

                            <div class="nx-ad-item">

                                <div class="nx-ad-label">
                                    School Contact Number
                                </div>

                                <div class="nx-ad-value">

                                    <asp:Label
                                        ID="lblContactNumber"
                                        runat="server"
                                        Text="—" />

                                </div>

                            </div>

                            <div class="nx-ad-item">

                                <div class="nx-ad-label">
                                    Registration Date
                                </div>

                                <div class="nx-ad-value">

                                    <asp:Label
                                        ID="lblCreatedAt"
                                        runat="server"
                                        Text="—" />

                                </div>

                            </div>

                            <div class="nx-ad-item">

                                <div class="nx-ad-label">
                                    Last Updated
                                </div>

                                <div class="nx-ad-value">

                                    <asp:Label
                                        ID="lblUpdatedAt"
                                        runat="server"
                                        Text="—" />

                                </div>

                            </div>

                        </div>

                    </div>

                </div>


                <%-- =================================
                     ADDRESS INFORMATION
                     ================================= --%>

                <div class="nx-ad-card">

                    <div class="nx-ad-card-header">

                        <div class="nx-ad-card-icon">

                            <i class="fa-solid fa-location-dot"
                                aria-hidden="true"></i>

                        </div>

                        <h2>School Address</h2>

                    </div>

                    <div class="nx-ad-card-body">

                        <div class="nx-ad-grid">

                            <div class="nx-ad-item nx-ad-full">

                                <div class="nx-ad-label">
                                    Complete Address
                                </div>

                                <div class="nx-ad-value nx-ad-address"><asp:Label
                                    ID="lblAddress"
                                    runat="server"
                                    Text="—" /></div>

                            </div>

                            <div class="nx-ad-item">

                                <div class="nx-ad-label">
                                    Village / City
                                </div>

                                <div class="nx-ad-value">

                                    <asp:Label
                                        ID="lblVillageOrCity"
                                        runat="server"
                                        Text="—" />

                                </div>

                            </div>

                            <div class="nx-ad-item">

                                <div class="nx-ad-label">
                                    Taluka
                                </div>

                                <div class="nx-ad-value">

                                    <asp:Label
                                        ID="lblTaluka"
                                        runat="server"
                                        Text="—" />

                                </div>

                            </div>

                            <div class="nx-ad-item">

                                <div class="nx-ad-label">
                                    District
                                </div>

                                <div class="nx-ad-value">

                                    <asp:Label
                                        ID="lblDistrict"
                                        runat="server"
                                        Text="—" />

                                </div>

                            </div>

                            <div class="nx-ad-item">

                                <div class="nx-ad-label">
                                    State
                                </div>

                                <div class="nx-ad-value">

                                    <asp:Label
                                        ID="lblState"
                                        runat="server"
                                        Text="—" />

                                </div>

                            </div>

                            <div class="nx-ad-item">

                                <div class="nx-ad-label">
                                    Pincode
                                </div>

                                <div class="nx-ad-value">

                                    <asp:Label
                                        ID="lblPincode"
                                        runat="server"
                                        Text="—" />

                                </div>

                            </div>

                        </div>

                    </div>

                </div>


                <%-- =================================
                     PRIMARY REPRESENTATIVE
                     ================================= --%>

                <div class="nx-ad-card">

                    <div class="nx-ad-card-header">

                        <div class="nx-ad-card-icon">

                            <i class="fa-solid fa-user-tie"
                                aria-hidden="true"></i>

                        </div>

                        <h2>Primary Representative Details</h2>

                    </div>

                    <div class="nx-ad-card-body">

                        <div class="nx-ad-grid">

                            <div class="nx-ad-item">

                                <div class="nx-ad-label">
                                    Representative Name
                                </div>

                                <div class="nx-ad-value">

                                    <asp:Label
                                        ID="lblRepresentativeName"
                                        runat="server"
                                        Text="—" />

                                </div>

                            </div>

                            <div class="nx-ad-item">

                                <div class="nx-ad-label">
                                    Designation
                                </div>

                                <div class="nx-ad-value">

                                    <asp:Label
                                        ID="lblDesignation"
                                        runat="server"
                                        Text="—" />

                                </div>

                            </div>

                            <div class="nx-ad-item">

                                <div class="nx-ad-label">
                                    Membership Date
                                </div>

                                <div class="nx-ad-value">

                                    <asp:Label
                                        ID="lblRepresentativeJoinedAt"
                                        runat="server"
                                        Text="—" />

                                </div>

                            </div>

                        </div>

                    </div>

                </div>


                <%-- =================================
                     READ ONLY STATUS MESSAGE
                     ================================= --%>

                <asp:Panel
                    ID="pnlReadOnly"
                    runat="server"
                    Visible="false"
                    CssClass="nx-ad-readonly">

                    <i class="fa-solid fa-circle-info"
                        aria-hidden="true"></i>

                    <asp:Label
                        ID="lblReadOnlyMessage"
                        runat="server" />

                </asp:Panel>


                <%-- =================================
                     REVIEW DECISION PANEL
                     ================================= --%>

                <asp:Panel
                    ID="pnlReviewActions"
                    runat="server"
                    Visible="false">

                    <div class="nx-ad-card">

                        <div class="nx-ad-card-header">

                            <div class="nx-ad-card-icon">

                                <i class="fa-solid fa-file-signature"
                                    aria-hidden="true"></i>

                            </div>

                            <h2>Review Decision</h2>

                        </div>

                        <div class="nx-ad-card-body">

                            <div class="nx-ad-notice">

                                <i class="fa-solid fa-circle-exclamation"
                                    aria-hidden="true"></i>

                                <p>
                                    Please verify the school information
                                    carefully before submitting your decision.
                                    Remarks are required when rejecting a school
                                    or requesting changes.
                                </p>

                            </div>


                            <%-- REVIEWER REMARKS --%>

                            <asp:Label
                                ID="lblRemarksTitle"
                                runat="server"
                                AssociatedControlID="txtReviewRemarks"
                                CssClass="nx-ad-remarks-label"
                                Text="Reviewer Remarks" />


                            <asp:TextBox
                                ID="txtReviewRemarks"
                                runat="server"
                                ClientIDMode="Static"
                                TextMode="MultiLine"
                                Rows="6"
                                CssClass="nx-ad-textarea"
                                placeholder="Enter your review remarks..."
                                aria-describedby="remarksHelp remarksCounter" />


                            <div class="nx-ad-remarks-footer">

                                <span id="remarksHelp"
                                    class="nx-ad-help">

                                    Maximum 500 characters.

                                </span>

                                <span id="remarksCounter"
                                    class="nx-ad-counter">

                                    0 / 500

                                </span>

                            </div>


                            <div id="remarksValidation"
                                class="nx-ad-validation"
                                role="alert"
                                aria-live="polite">
                            </div>


                            <%-- REVIEW ACTION BUTTONS --%>

                            <div class="nx-ad-actions">

                                <asp:Button
                                    ID="btnRequestChanges"
                                    runat="server"
                                    Text="Request Changes"
                                    CssClass="nx-ad-btn nx-ad-btn-changes"
                                    CausesValidation="false"
                                    Enabled="false"
                                    OnClick="btnRequestChanges_Click"
                                    OnClientClick="return nxConfirmChanges();" />


                                <asp:Button
                                    ID="btnReject"
                                    runat="server"
                                    Text="Reject School"
                                    CssClass="nx-ad-btn nx-ad-btn-reject"
                                    CausesValidation="false"
                                    Enabled="false"
                                    OnClick="btnReject_Click"
                                    OnClientClick="return nxConfirmReject();" />


                                <asp:Button
                                    ID="btnApprove"
                                    runat="server"
                                    Text="Approve School"
                                    CssClass="nx-ad-btn nx-ad-btn-approve"
                                    CausesValidation="false"
                                    Enabled="false"
                                    OnClick="btnApprove_Click"
                                    OnClientClick="return nxConfirmApprove();" />

                            </div>

                        </div>

                    </div>

                </asp:Panel>

            </asp:Panel>


            <%-- =====================================
                 BACK TO APPROVAL QUEUE
                 ===================================== --%>

            <div class="nx-ad-footer">

                <asp:HyperLink
                    ID="lnkBackToQueue"
                    runat="server"
                    NavigateUrl="~/Pages/School/SchoolApprovalQueue.aspx"
                    CssClass="nx-ad-btn nx-ad-btn-back">

                    <i class="fa-solid fa-arrow-left"
                        aria-hidden="true"></i>

                    Back to Approval Queue

                </asp:HyperLink>

            </div>

        </div>

    </section>


    <%-- =============================================
         REVIEW VALIDATION AND CONFIRMATION
         ============================================= --%>

    <script>

// =========================================
// REVIEW REMARKS CHARACTER COUNTER
// =========================================

function nxUpdateRemarksCounter() {

    var remarks =
        document.getElementById("txtReviewRemarks");

    var counter =
        document.getElementById("remarksCounter");

    if (!(remarks instanceof HTMLTextAreaElement)) {
        return;
    }

    if (!counter) {
        return;
    }

    remarks.maxLength = 500;

    counter.textContent =
        remarks.value.length + " / 500";
}


// =========================================
// CLEAR CLIENT VALIDATION MESSAGE
// =========================================

function nxClearRemarksValidation() {

    var validation =
        document.getElementById("remarksValidation");

    if (validation) {
        validation.textContent = "";
    }
}


// =========================================
// VALIDATE REQUIRED REMARKS
// =========================================

function nxValidateRemarks() {

    var remarks =
        document.getElementById("txtReviewRemarks");

    var validation =
        document.getElementById("remarksValidation");

    if (!(remarks instanceof HTMLTextAreaElement)) {
        return false;
    }

    nxClearRemarksValidation();

    if (remarks.value.trim().length === 0) {

        if (validation) {

            validation.textContent =
                "Please enter reviewer remarks.";
        }

        remarks.focus();

        return false;
    }

    if (remarks.value.length > 500) {

        if (validation) {

            validation.textContent =
                "Remarks cannot exceed 500 characters.";
        }

        remarks.focus();

        return false;
    }

    return true;
}


// =========================================
// APPROVE SCHOOL CONFIRMATION
// =========================================

function nxConfirmApprove() {

    nxClearRemarksValidation();

    var remarks =
        document.getElementById("txtReviewRemarks");

    if (!(remarks instanceof HTMLTextAreaElement)) {
        return false;
    }

    if (remarks.value.length > 500) {

        window.alert(
            "Remarks cannot exceed 500 characters.");

        return false;
    }

    return window.confirm(
        "Are you sure you want to approve this school registration?"
    );
}


// =========================================
// REJECT SCHOOL CONFIRMATION
// =========================================

function nxConfirmReject() {

    if (!nxValidateRemarks()) {
        return false;
    }

    return window.confirm(
        "Are you sure you want to reject this school registration?"
    );
}


// =========================================
// REQUEST CHANGES CONFIRMATION
// =========================================

function nxConfirmChanges() {

    if (!nxValidateRemarks()) {
        return false;
    }

    return window.confirm(
        "Are you sure you want to request changes to this school registration?"
    );
}


// =========================================
// INITIALIZE REMARKS INPUT
// =========================================

(function () {

    var remarks =
        document.getElementById("txtReviewRemarks");

    if (remarks instanceof HTMLTextAreaElement) {

        remarks.maxLength = 500;

        remarks.addEventListener(
            "input",
            nxUpdateRemarksCounter
        );

        remarks.addEventListener(
            "input",
            nxClearRemarksValidation
        );

        nxUpdateRemarksCounter();
    }

})();

</script>

</asp:Content>