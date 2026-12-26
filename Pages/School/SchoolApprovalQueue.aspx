<%@ Page Title="School Approval Queue"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="SchoolApprovalQueue.aspx.cs"
    Inherits="NirmaanX.Web.Pages.School.SchoolApprovalQueue" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="HeadContent"
    runat="server">

    <style>

        /* =========================================
           SCHOOL APPROVAL QUEUE
           ========================================= */

        .nx-aq-page {
            background: #FCFBF9;
            padding: 40px 20px 65px;
        }

        .nx-aq-page * {
            box-sizing: border-box;
        }

        .nx-aq-page [hidden] {
            display: none !important;
        }

        .nx-aq-wrapper {
            max-width: 1400px;
            margin: 0 auto;
        }

        /* =========================================
           BREADCRUMB
           ========================================= */

        .nx-aq-breadcrumb {
            display: flex;
            align-items: center;
            flex-wrap: wrap;
            gap: 10px;
            margin-bottom: 24px;
            color: #596A7A;
            font-size: 15px;
        }

        .nx-aq-breadcrumb a {
            color: #0D2942;
            text-decoration: none;
            font-weight: 600;
        }

        .nx-aq-breadcrumb a:hover {
            text-decoration: underline;
        }

        /* =========================================
           PAGE HEADER
           ========================================= */

        .nx-aq-header {
            position: relative;
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 24px;
            background: linear-gradient(
                120deg,
                #0D2942 0%,
                #173F60 100%
            );
            border-radius: 14px;
            border-bottom: 4px solid #DF9000;
            padding: 34px;
            margin-bottom: 28px;
            overflow: hidden;
        }

        .nx-aq-header-content {
            display: flex;
            align-items: center;
            gap: 22px;
            flex: 1;
            min-width: 0;
        }

        .nx-aq-header-icon {
            display: flex;
            align-items: center;
            justify-content: center;
            width: 80px;
            height: 80px;
            min-width: 80px;
            background: rgba(255, 255, 255, 0.12);
            border: 1px solid rgba(255, 255, 255, 0.18);
            border-radius: 16px;
            color: #FFBD45;
            font-size: 34px;
        }

        .nx-aq-header-text {
            min-width: 0;
        }

        .nx-aq-header-text h1 {
            margin: 0 0 10px;
            color: #FFFFFF;
            font-family: Georgia, serif;
            font-size: 32px;
            font-weight: 700;
        }

        .nx-aq-header-text p {
            margin: 0;
            color: #DCE8F2;
            font-size: 16px;
            line-height: 1.7;
        }

        .nx-aq-access-badge {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 9px;
            padding: 11px 18px;
            border-radius: 30px;
            background: rgba(255, 255, 255, 0.12);
            border: 1px solid rgba(255, 255, 255, 0.25);
            color: #FFFFFF;
            font-size: 14px;
            font-weight: 600;
        }

        .nx-aq-access-badge i {
            color: #FFBD45;
        }

        /* =========================================
           STATISTICS CARDS
           ========================================= */

        .nx-aq-stats {
            display: grid;
            grid-template-columns: repeat(5, minmax(0, 1fr));
            gap: 18px;
            margin-bottom: 28px;
        }

        .nx-aq-stat {
            background: #FFFFFF;
            padding: 22px;
            border: 1px solid #DFE4E8;
            border-radius: 12px;
            box-shadow: 0 4px 15px rgba(13, 41, 66, 0.05);
            transition: box-shadow 0.2s ease;
        }

        .nx-aq-stat:hover {
            box-shadow: 0 7px 22px rgba(13, 41, 66, 0.09);
        }

        .nx-aq-stat-top {
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 10px;
            margin-bottom: 18px;
        }

        .nx-aq-stat-title {
            color: #596A7A;
            font-size: 14px;
            font-weight: 600;
            line-height: 1.5;
        }

        .nx-aq-stat-value {
            display: block;
            font-size: 34px;
            color: #0D2942;
            font-weight: 700;
            line-height: 1.2;
        }

        .nx-aq-stat-icon {
            display: flex;
            align-items: center;
            justify-content: center;
            width: 46px;
            height: 46px;
            min-width: 46px;
            border-radius: 12px;
            font-size: 20px;
        }

        .nx-aq-stat-total {
            background: #E8EFF8;
            color: #164C80;
        }

        .nx-aq-stat-pending {
            background: #FFF3CD;
            color: #805400;
        }

        .nx-aq-stat-approved {
            background: #DCFCE7;
            color: #166534;
        }

        .nx-aq-stat-rejected {
            background: #FEE2E2;
            color: #B91C1C;
        }

        .nx-aq-stat-changes {
            background: #F3EEFF;
            color: #59359A;
        }

        /* =========================================
           REVIEW INFORMATION
           ========================================= */

        .nx-aq-notice {
            display: flex;
            align-items: flex-start;
            gap: 14px;
            background: #FFF8E8;
            border-left: 4px solid #DF9000;
            padding: 18px 20px;
            margin-bottom: 26px;
            border-radius: 7px;
            color: #654700;
            font-size: 15px;
            line-height: 1.7;
        }

        .nx-aq-notice i {
            margin-top: 4px;
            font-size: 19px;
            color: #996000;
        }

        /* =========================================
           QUEUE CARD
           ========================================= */

        .nx-aq-card {
            background: #FFFFFF;
            border: 1px solid #DFE4E8;
            border-radius: 12px;
            overflow: hidden;
            box-shadow: 0 4px 16px rgba(13, 41, 66, 0.04);
        }

        .nx-aq-card-header {
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 16px;
            padding: 22px 26px;
            background: #F5F8FB;
            border-bottom: 1px solid #DFE4E8;
        }

        .nx-aq-card-heading {
            display: flex;
            align-items: center;
            gap: 12px;
        }

        .nx-aq-card-heading h2 {
            font-family: Georgia, serif;
            font-size: 23px;
            font-weight: 700;
            color: #0D2942;
            margin: 0;
        }

        .nx-aq-card-heading i {
            color: #996000;
            font-size: 22px;
        }

        .nx-aq-card-body {
            padding: 26px;
        }

        /* =========================================
           SEARCH AND FILTERS
           ========================================= */

        .nx-aq-toolbar {
            display: grid;
            grid-template-columns:
                minmax(220px, 1.5fr)
                minmax(160px, 1fr)
                minmax(180px, 1fr)
                auto;
            align-items: end;
            gap: 16px;
            padding-bottom: 24px;
            margin-bottom: 22px;
            border-bottom: 1px solid #E3E8ED;
        }

        .nx-aq-field {
            min-width: 0;
        }

        .nx-aq-field label {
            display: block;
            color: #0D2942;
            font-size: 14px;
            font-weight: 600;
            margin-bottom: 8px;
        }

        .nx-aq-search-box {
            position: relative;
        }

        .nx-aq-search-box i {
            position: absolute;
            left: 16px;
            top: 50%;
            transform: translateY(-50%);
            color: #64748B;
            pointer-events: none;
        }

        .nx-aq-input,
        .nx-aq-select {
            display: block;
            width: 100%;
            max-width: none;
            min-height: 48px;
            padding: 12px 15px;
            background: #FFFFFF;
            color: #0D2942;
            border: 1px solid #B4C0CB;
            border-radius: 7px;
            font-size: 15px;
        }

        .nx-aq-input {
            padding-left: 44px;
        }

        .nx-aq-input:focus,
        .nx-aq-select:focus {
            outline: none;
            border-color: #DF9000;
            box-shadow: 0 0 0 3px rgba(223, 144, 0, 0.15);
        }

        .nx-aq-reset-btn {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 8px;
            min-height: 48px;
            padding: 12px 20px;
            background: #FFFFFF;
            border: 1px solid #0D2942;
            border-radius: 7px;
            color: #0D2942;
            font-size: 15px;
            font-weight: 600;
            cursor: pointer;
            transition: background 0.2s ease;
        }

        .nx-aq-reset-btn:hover {
            background: #F0F4F8;
        }

        /* =========================================
           TABLE INFORMATION
           ========================================= */

        .nx-aq-table-info {
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 14px;
            margin-bottom: 18px;
        }

        .nx-aq-result-count {
            color: #596A7A;
            font-size: 14px;
        }

        .nx-aq-page-size {
            display: flex;
            align-items: center;
            gap: 10px;
            color: #596A7A;
            font-size: 14px;
        }

        .nx-aq-page-size select {
            min-height: 38px;
            padding: 7px 12px;
            border: 1px solid #B4C0CB;
            border-radius: 6px;
            background: #FFFFFF;
            color: #0D2942;
        }

        /* =========================================
           SCHOOL APPROVAL TABLE
           ========================================= */

        .nx-aq-table-wrapper {
            width: 100%;
            overflow-x: auto;
            border: 1px solid #DFE4E8;
            border-radius: 9px;
        }

        .nx-aq-table {
            width: 100%;
            min-width: 1100px;
            border-collapse: collapse;
            margin: 0;
        }

        .nx-aq-table th {
            background: #0D2942;
            color: #FFFFFF;
            font-size: 14px;
            font-weight: 600;
            padding: 18px 16px;
            text-align: left;
            vertical-align: middle;
            white-space: nowrap;
        }

        .nx-aq-table td {
            padding: 18px 16px;
            border-bottom: 1px solid #E4E9EF;
            color: #0D2942;
            font-size: 14px;
            vertical-align: middle;
            text-align: left;
            overflow-wrap: anywhere;
        }

        .nx-aq-table tbody tr:nth-child(even) {
            background: #F8FAFC;
        }

        .nx-aq-table tbody tr:hover {
            background: #F1F5F9;
        }

        .nx-aq-table tbody tr:last-child td {
            border-bottom: none;
        }

        .nx-aq-school-name {
            display: block;
            font-size: 15px;
            font-weight: 700;
            color: #0D2942;
            margin-bottom: 6px;
            line-height: 1.5;
            min-width: 180px;
        }

        .nx-aq-school-type {
            display: block;
            color: #64748B;
            font-size: 13px;
            line-height: 1.5;
        }

        .nx-aq-udise {
            font-weight: 600;
            white-space: nowrap;
        }

        .nx-aq-location {
            display: block;
            font-weight: 600;
            margin-bottom: 5px;
        }

        .nx-aq-location-sub {
            display: block;
            font-size: 13px;
            color: #64748B;
        }

        .nx-aq-representative {
            display: block;
            font-weight: 600;
            margin-bottom: 5px;
        }

        .nx-aq-designation {
            display: block;
            color: #64748B;
            font-size: 13px;
        }

        .nx-aq-date {
            white-space: nowrap;
        }

        /* =========================================
           VERIFICATION STATUS BADGES
           ========================================= */

        .nx-aq-badge {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            border-radius: 24px;
            padding: 7px 13px;
            font-size: 13px;
            font-weight: 600;
            white-space: nowrap;
        }

        .nx-aq-pending {
            background: #FFF3CD;
            color: #805400;
        }

        .nx-aq-approved {
            background: #DCFCE7;
            color: #166534;
        }

        .nx-aq-rejected {
            background: #FEE2E2;
            color: #B91C1C;
        }

        .nx-aq-changes {
            background: #F3EEFF;
            color: #59359A;
        }

        .nx-aq-unknown {
            background: #EDF1F5;
            color: #475569;
        }

        /* =========================================
           REVIEW SCHOOL BUTTON
           ========================================= */

        .nx-aq-review-btn {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 8px;
            padding: 10px 17px;
            border-radius: 6px;
            font-size: 14px;
            font-weight: 600;
            text-decoration: none;
            white-space: nowrap;
            background: #DF9000;
            color: #0D2942;
            border: 1px solid #DF9000;
            transition: all 0.2s ease;
        }

        .nx-aq-review-btn:hover {
            background: #FFB52E;
            border-color: #FFB52E;
            color: #0D2942;
            text-decoration: none;
        }

        .nx-aq-view-btn {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 8px;
            padding: 10px 17px;
            border-radius: 6px;
            font-size: 14px;
            font-weight: 600;
            text-decoration: none;
            white-space: nowrap;
            background: #FFFFFF;
            color: #0D2942;
            border: 1px solid #0D2942;
        }

        .nx-aq-view-btn:hover {
            background: #0D2942;
            color: #FFFFFF;
            text-decoration: none;
        }

        /* =========================================
           PAGINATION
           ========================================= */

        .nx-aq-pagination {
            display: flex;
            align-items: center;
            justify-content: flex-end;
            flex-wrap: wrap;
            gap: 14px;
            margin-top: 24px;
        }

        .nx-aq-page-btn {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 8px;
            padding: 10px 17px;
            min-height: 42px;
            border: 1px solid #C3CED9;
            background: #FFFFFF;
            color: #0D2942;
            border-radius: 6px;
            font-size: 14px;
            font-weight: 600;
            cursor: pointer;
        }

        .nx-aq-page-btn:hover:not(:disabled) {
            background: #0D2942;
            border-color: #0D2942;
            color: #FFFFFF;
        }

        .nx-aq-page-btn:disabled {
            opacity: 0.5;
            cursor: not-allowed;
        }

        .nx-aq-page-number {
            color: #0D2942;
            font-size: 14px;
            font-weight: 600;
        }

        /* =========================================
           EMPTY STATE
           ========================================= */

        .nx-aq-empty {
            padding: 55px 24px;
            background: #F8FAFC;
            border: 1px dashed #CBD5E1;
            border-radius: 10px;
            text-align: center;
        }

        .nx-aq-empty-icon {
            display: flex;
            align-items: center;
            justify-content: center;
            width: 80px;
            height: 80px;
            margin: 0 auto 20px;
            background: #E8EFF8;
            color: #0D2942;
            border-radius: 50%;
            font-size: 32px;
        }

        .nx-aq-empty h3 {
            margin: 0 0 12px;
            color: #0D2942;
            font-family: Georgia, serif;
            font-size: 23px;
            font-weight: 700;
        }

        .nx-aq-empty p {
            margin: 0;
            color: #596A7A;
            font-size: 15px;
            line-height: 1.7;
        }

        /* =========================================
           NOTIFICATION MESSAGES
           ========================================= */

        .nx-aq-message {
            display: block;
            background: #FEF2F2;
            border: 1px solid #FECACA;
            color: #B91C1C;
            border-radius: 8px;
            padding: 16px 20px;
            font-size: 15px;
            line-height: 1.6;
            margin-bottom: 24px;
        }

        .nx-aq-success {
            background: #F0FDF4;
            border-color: #BBF7D0;
            color: #166534;
        }

        /* =========================================
           FOOTER NAVIGATION
           ========================================= */

        .nx-aq-footer {
            display: flex;
            justify-content: flex-end;
            margin-top: 25px;
        }

        .nx-aq-back-btn {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 8px;
            padding: 12px 24px;
            min-height: 46px;
            background: #FFFFFF;
            border: 1px solid #0D2942;
            color: #0D2942;
            font-size: 15px;
            font-weight: 600;
            text-decoration: none;
            border-radius: 7px;
        }

        .nx-aq-back-btn:hover {
            background: #F1F5F9;
            color: #0D2942;
            text-decoration: none;
        }

        /* =========================================
           ACCESSIBILITY
           ========================================= */

        .nx-aq-page a:focus-visible,
        .nx-aq-page button:focus-visible,
        .nx-aq-page select:focus-visible {
            outline: 3px solid #DF9000;
            outline-offset: 3px;
        }

        /* =========================================
           TABLET RESPONSIVE DESIGN
           ========================================= */

        @media (max-width: 1150px) {

            .nx-aq-stats {
                grid-template-columns: repeat(3, minmax(0, 1fr));
            }

            .nx-aq-toolbar {
                grid-template-columns: repeat(2, minmax(0, 1fr));
            }
        }

        /* =========================================
           MOBILE RESPONSIVE DESIGN
           ========================================= */

        @media (max-width: 768px) {

            .nx-aq-page {
                padding: 25px 14px 45px;
            }

            .nx-aq-header {
                padding: 24px;
                flex-direction: column;
                align-items: flex-start;
            }

            .nx-aq-header-content {
                flex-direction: column;
                align-items: flex-start;
                gap: 15px;
            }

            .nx-aq-header-icon {
                width: 60px;
                height: 60px;
                min-width: 60px;
                font-size: 26px;
            }

            .nx-aq-header-text h1 {
                font-size: 26px;
            }

            .nx-aq-header-text p {
                font-size: 15px;
            }

            .nx-aq-stats {
                grid-template-columns: repeat(2, minmax(0, 1fr));
                gap: 12px;
            }

            .nx-aq-stat {
                padding: 16px;
            }

            .nx-aq-stat-title {
                font-size: 13px;
            }

            .nx-aq-stat-value {
                font-size: 27px;
            }

            .nx-aq-stat-icon {
                width: 35px;
                height: 35px;
                min-width: 35px;
                font-size: 16px;
            }

            .nx-aq-toolbar {
                grid-template-columns: 1fr;
            }

            .nx-aq-card-header {
                padding: 18px;
            }

            .nx-aq-card-heading h2 {
                font-size: 20px;
            }

            .nx-aq-card-body {
                padding: 16px;
            }

            .nx-aq-reset-btn,
            .nx-aq-back-btn {
                width: 100%;
            }

            .nx-aq-table-info {
                flex-direction: column;
                align-items: flex-start;
            }

            .nx-aq-pagination {
                justify-content: center;
                gap: 10px;
            }

            .nx-aq-page-btn {
                padding: 9px 12px;
                font-size: 13px;
            }
        }

        @media (max-width: 420px) {

            .nx-aq-stats {
                grid-template-columns: 1fr;
            }
        }

    </style>

</asp:Content>


<asp:Content ID="Content2"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <section class="nx-aq-page">

        <div class="nx-aq-wrapper">


            <%-- =========================================
                 BREADCRUMB
                 ========================================= --%>

            <nav class="nx-aq-breadcrumb"
                aria-label="Breadcrumb">

                <a href="~/Default.aspx"
                    runat="server">

                    Home

                </a>

                <span aria-hidden="true">/</span>

                <span>School Verification</span>

                <span aria-hidden="true">/</span>

                <strong aria-current="page">

                    School Approval Queue

                </strong>

            </nav>


            <%-- =========================================
                 NOTIFICATION MESSAGE
                 ========================================= --%>

            <div aria-live="polite">

                <asp:Label
                    ID="lblMessage"
                    runat="server"
                    CssClass="nx-aq-message"
                    Visible="false" />

            </div>


            <%-- =========================================
                 AUTHORIZED REVIEWER PANEL
                 ========================================= --%>

            <asp:Panel
                ID="pnlApprovalQueue"
                runat="server"
                Visible="false">


                <%-- PAGE HEADER --%>

                <div class="nx-aq-header">

                    <div class="nx-aq-header-content">

                        <div class="nx-aq-header-icon">

                            <i class="fa-solid fa-clipboard-check"
                                aria-hidden="true"></i>

                        </div>

                        <div class="nx-aq-header-text">

                            <h1>School Approval Queue</h1>

                            <p>
                                Review school registrations,
                                verify submitted information and
                                manage approval decisions.
                            </p>

                        </div>

                    </div>

                    <div class="nx-aq-access-badge">

                        <i class="fa-solid fa-shield-halved"
                            aria-hidden="true"></i>

                        <asp:Label
                            ID="lblReviewerRole"
                            runat="server"
                            Text="Authorized Reviewer" />

                    </div>

                </div>


                <%-- =========================================
                     DYNAMIC STATISTICS
                     ========================================= --%>

                <div class="nx-aq-stats">


                    <%-- TOTAL SCHOOLS --%>

                    <div class="nx-aq-stat">

                        <div class="nx-aq-stat-top">

                            <span class="nx-aq-stat-title">
                                Total Schools
                            </span>

                            <div class="nx-aq-stat-icon nx-aq-stat-total">

                                <i class="fa-solid fa-school"
                                    aria-hidden="true"></i>

                            </div>

                        </div>

                        <asp:Label
                            ID="lblTotalSchools"
                            runat="server"
                            CssClass="nx-aq-stat-value"
                            Text="0" />

                    </div>


                    <%-- PENDING SCHOOLS --%>

                    <div class="nx-aq-stat">

                        <div class="nx-aq-stat-top">

                            <span class="nx-aq-stat-title">
                                Pending Review
                            </span>

                            <div class="nx-aq-stat-icon nx-aq-stat-pending">

                                <i class="fa-solid fa-clock"
                                    aria-hidden="true"></i>

                            </div>

                        </div>

                        <asp:Label
                            ID="lblPendingSchools"
                            runat="server"
                            CssClass="nx-aq-stat-value"
                            Text="0" />

                    </div>


                    <%-- APPROVED SCHOOLS --%>

                    <div class="nx-aq-stat">

                        <div class="nx-aq-stat-top">

                            <span class="nx-aq-stat-title">
                                Approved
                            </span>

                            <div class="nx-aq-stat-icon nx-aq-stat-approved">

                                <i class="fa-solid fa-circle-check"
                                    aria-hidden="true"></i>

                            </div>

                        </div>

                        <asp:Label
                            ID="lblApprovedSchools"
                            runat="server"
                            CssClass="nx-aq-stat-value"
                            Text="0" />

                    </div>


                    <%-- REJECTED SCHOOLS --%>

                    <div class="nx-aq-stat">

                        <div class="nx-aq-stat-top">

                            <span class="nx-aq-stat-title">
                                Rejected
                            </span>

                            <div class="nx-aq-stat-icon nx-aq-stat-rejected">

                                <i class="fa-solid fa-circle-xmark"
                                    aria-hidden="true"></i>

                            </div>

                        </div>

                        <asp:Label
                            ID="lblRejectedSchools"
                            runat="server"
                            CssClass="nx-aq-stat-value"
                            Text="0" />

                    </div>


                    <%-- CHANGES REQUESTED --%>

                    <div class="nx-aq-stat">

                        <div class="nx-aq-stat-top">

                            <span class="nx-aq-stat-title">
                                Changes Requested
                            </span>

                            <div class="nx-aq-stat-icon nx-aq-stat-changes">

                                <i class="fa-solid fa-file-pen"
                                    aria-hidden="true"></i>

                            </div>

                        </div>

                        <asp:Label
                            ID="lblChangesRequestedSchools"
                            runat="server"
                            CssClass="nx-aq-stat-value"
                            Text="0" />

                    </div>

                </div>


                <%-- =========================================
                     REVIEW GUIDELINES
                     ========================================= --%>

                <div class="nx-aq-notice">

                    <i class="fa-solid fa-circle-info"
                        aria-hidden="true"></i>

                    <div>

                        <strong>Verification Guidelines</strong>

                        <br />

                        Verify the school name, UDISE code,
                        address and representative information
                        before making an approval decision.

                        Review remarks are mandatory when rejecting
                        a registration or requesting changes.

                    </div>

                </div>


                <%-- =========================================
                     SCHOOL APPROVAL DIRECTORY
                     ========================================= --%>

                <div class="nx-aq-card">

                    <div class="nx-aq-card-header">

                        <div class="nx-aq-card-heading">

                            <i class="fa-solid fa-list-check"
                                aria-hidden="true"></i>

                            <h2>School Registrations</h2>

                        </div>

                    </div>

                    <div class="nx-aq-card-body">


                        <%-- SCHOOL RECORDS PANEL --%>

                        <asp:Panel
                            ID="pnlSchoolRecords"
                            runat="server"
                            Visible="false">


                            <%-- =====================================
                                 SEARCH AND FILTERS
                                 ===================================== --%>

                            <div class="nx-aq-toolbar">


                                <%-- LIVE SEARCH --%>

                                <div class="nx-aq-field">

                                    <label for="nxApprovalSearch">
                                        Search Schools
                                    </label>

                                    <div class="nx-aq-search-box">

                                        <i class="fa-solid fa-magnifying-glass"
                                            aria-hidden="true"></i>

                                        <input
                                            type="search"
                                            id="nxApprovalSearch"
                                            class="nx-aq-input"
                                            placeholder="School name or UDISE code"
                                            maxlength="200"
                                            autocomplete="off" />

                                    </div>

                                </div>


                                <%-- DISTRICT FILTER --%>

                                <div class="nx-aq-field">

                                    <label for="nxApprovalDistrict">
                                        District
                                    </label>

                                    <select
                                        id="nxApprovalDistrict"
                                        class="nx-aq-select">

                                        <option value="">
                                            All Districts
                                        </option>

                                    </select>

                                </div>


                                <%-- VERIFICATION STATUS FILTER --%>

                                <div class="nx-aq-field">

                                    <label for="nxApprovalStatus">
                                        Verification Status
                                    </label>

                                    <select
                                        id="nxApprovalStatus"
                                        class="nx-aq-select">

                                        <option value="">
                                            All Statuses
                                        </option>

                                        <option value="Pending">
                                            Pending
                                        </option>

                                        <option value="Approved">
                                            Approved
                                        </option>

                                        <option value="Rejected">
                                            Rejected
                                        </option>

                                        <option value="ChangesRequested">
                                            Changes Requested
                                        </option>

                                    </select>

                                </div>


                                <%-- RESET FILTERS --%>

                                <button
                                    type="button"
                                    id="nxApprovalReset"
                                    class="nx-aq-reset-btn">

                                    <i class="fa-solid fa-rotate-left"
                                        aria-hidden="true"></i>

                                    Reset

                                </button>

                            </div>


                            <%-- =====================================
                                 TABLE INFORMATION
                                 ===================================== --%>

                            <div class="nx-aq-table-info">

                                <div
                                    id="nxApprovalResultCount"
                                    class="nx-aq-result-count"
                                    aria-live="polite">

                                </div>

                                <div class="nx-aq-page-size">

                                    <label for="nxApprovalPageSize">
                                        Rows per page
                                    </label>

                                    <select id="nxApprovalPageSize">

                                        <option value="5">5</option>

                                        <option value="10" selected="selected">
                                            10
                                        </option>

                                        <option value="25">25</option>

                                        <option value="50">50</option>

                                    </select>

                                </div>

                            </div>


                            <%-- =====================================
                                 DYNAMIC SCHOOL APPROVAL TABLE
                                 ===================================== --%>

                            <div class="nx-aq-table-wrapper"
                                id="nxApprovalTableWrapper">

                                <table class="nx-aq-table"
                                    aria-label="School approval queue">

                                    <thead>

                                        <tr>

                                            <th scope="col">
                                                School Name
                                            </th>

                                            <th scope="col">
                                                UDISE Code
                                            </th>

                                            <th scope="col">
                                                Location
                                            </th>

                                            <th scope="col">
                                                Representative
                                            </th>

                                            <th scope="col">
                                                Registered On
                                            </th>

                                            <th scope="col">
                                                Status
                                            </th>

                                            <th scope="col">
                                                Action
                                            </th>

                                        </tr>

                                    </thead>

                                    <tbody id="nxApprovalTableBody">

                                        <asp:Repeater
                                            ID="rptApprovalSchools"
                                            runat="server"
                                            EnableViewState="false">

                                            <ItemTemplate>

                                                <tr class="nx-aq-row"
                                                    data-status='<%#: Eval("VerificationStatus") %>'>


                                                    <%-- SCHOOL NAME --%>

                                                    <td>

                                                        <span class="nx-aq-school-name">

                                                            <%#: Eval("SchoolName") %>

                                                        </span>

                                                        <span class="nx-aq-school-type">

                                                            <%#:
                                                                string.IsNullOrWhiteSpace(
                                                                    Convert.ToString(Eval("SchoolType")))
                                                                ? "Not provided"
                                                                : Convert.ToString(Eval("SchoolType"))
                                                            %>

                                                        </span>

                                                    </td>


                                                    <%-- UDISE CODE --%>

                                                    <td>

                                                        <span class="nx-aq-udise">

                                                            <%#: Eval("UDISECode") %>

                                                        </span>

                                                    </td>


                                                    <%-- LOCATION --%>

                                                    <td>

                                                        <span class="nx-aq-location">

                                                            <%#: Eval("District") %>

                                                        </span>

                                                        <span class="nx-aq-location-sub">

                                                            <%#: Eval("Taluka") %>,
                                                            <%#: Eval("State") %>

                                                        </span>

                                                    </td>


                                                    <%-- PRIMARY REPRESENTATIVE --%>

                                                    <td>

                                                        <span class="nx-aq-representative">

                                                            <%#:
                                                                string.IsNullOrWhiteSpace(
                                                                    Convert.ToString(Eval("RepresentativeName")))
                                                                ? "Not available"
                                                                : Convert.ToString(Eval("RepresentativeName"))
                                                            %>

                                                        </span>

                                                        <span class="nx-aq-designation">

                                                            <%#:
                                                                string.IsNullOrWhiteSpace(
                                                                    Convert.ToString(Eval("Designation")))
                                                                ? "Not provided"
                                                                : Convert.ToString(Eval("Designation"))
                                                            %>

                                                        </span>

                                                    </td>


                                                    <%-- REGISTRATION DATE --%>

                                                    <td>

                                                        <span class="nx-aq-date">

                                                            <%#: Eval(
                                                                "CreatedAt",
                                                                "{0:dd MMM yyyy}") %>

                                                        </span>

                                                    </td>


                                                    <%-- VERIFICATION STATUS --%>

                                                    <td>

                                                        <asp:Label
                                                            ID="lblSchoolStatus"
                                                            runat="server"

                                                            Text='<%#
                                                                Convert.ToString(Eval("VerificationStatus")) == "Pending"
                                                                ? "Pending"
                                                                : Convert.ToString(Eval("VerificationStatus")) == "Approved"
                                                                ? "Approved"
                                                                : Convert.ToString(Eval("VerificationStatus")) == "Rejected"
                                                                ? "Rejected"
                                                                : Convert.ToString(Eval("VerificationStatus")) == "ChangesRequested"
                                                                ? "Changes Requested"
                                                                : "Unavailable"
                                                            %>'

                                                            CssClass='<%#
                                                                Convert.ToString(Eval("VerificationStatus")) == "Pending"
                                                                ? "nx-aq-badge nx-aq-pending"
                                                                : Convert.ToString(Eval("VerificationStatus")) == "Approved"
                                                                ? "nx-aq-badge nx-aq-approved"
                                                                : Convert.ToString(Eval("VerificationStatus")) == "Rejected"
                                                                ? "nx-aq-badge nx-aq-rejected"
                                                                : Convert.ToString(Eval("VerificationStatus")) == "ChangesRequested"
                                                                ? "nx-aq-badge nx-aq-changes"
                                                                : "nx-aq-badge nx-aq-unknown"
                                                            %>' />

                                                    </td>


                                                    <%-- DYNAMIC REVIEW BUTTON --%>

                                                    <td>

                                                        <asp:HyperLink
                                                            ID="lnkReviewSchool"
                                                            runat="server"

                                                            NavigateUrl='<%#
                                                                "~/Pages/School/SchoolApprovalDetails.aspx?SchoolID=" +
                                                                Convert.ToInt32(
                                                                    Eval("SchoolID")
                                                                ).ToString(
                                                                    System.Globalization.CultureInfo.InvariantCulture)
                                                            %>'

                                                            Text='<%#
                                                                Convert.ToString(Eval("VerificationStatus")) == "Pending"
                                                                ? "Review School"
                                                                : "View Details"
                                                            %>'

                                                            CssClass='<%#
                                                                Convert.ToString(Eval("VerificationStatus")) == "Pending"
                                                                ? "nx-aq-review-btn"
                                                                : "nx-aq-view-btn"
                                                            %>'

                                                            ToolTip="Open school verification details" />

                                                    </td>

                                                </tr>

                                            </ItemTemplate>

                                        </asp:Repeater>

                                    </tbody>

                                </table>

                            </div>


                            <%-- =====================================
                                 EMPTY SEARCH RESULTS
                                 ===================================== --%>

                            <div id="nxApprovalNoResults"
                                class="nx-aq-empty"
                                hidden>

                                <div class="nx-aq-empty-icon">

                                    <i class="fa-solid fa-magnifying-glass"
                                        aria-hidden="true"></i>

                                </div>

                                <h3>No Matching Schools</h3>

                                <p>
                                    Try another school name, UDISE code,
                                    district or verification status.
                                </p>

                            </div>


                            <%-- =====================================
                                 PAGINATION
                                 ===================================== --%>

                            <nav class="nx-aq-pagination"
                                id="nxApprovalPagination"
                                aria-label="School approval pagination">

                                <button
                                    type="button"
                                    id="nxApprovalPrevious"
                                    class="nx-aq-page-btn"
                                    disabled>

                                    <i class="fa-solid fa-chevron-left"
                                        aria-hidden="true"></i>

                                    Previous

                                </button>

                                <span
                                    id="nxApprovalPageNumber"
                                    class="nx-aq-page-number"
                                    aria-live="polite">

                                    Page 1 of 1

                                </span>

                                <button
                                    type="button"
                                    id="nxApprovalNext"
                                    class="nx-aq-page-btn"
                                    disabled>

                                    Next

                                    <i class="fa-solid fa-chevron-right"
                                        aria-hidden="true"></i>

                                </button>

                            </nav>

                        </asp:Panel>


                        <%-- =====================================
                             NO SCHOOL RECORDS
                             ===================================== --%>

                        <asp:Panel
                            ID="pnlEmptyQueue"
                            runat="server"
                            CssClass="nx-aq-empty"
                            Visible="false">

                            <div class="nx-aq-empty-icon">

                                <i class="fa-solid fa-clipboard-check"
                                    aria-hidden="true"></i>

                            </div>

                            <h3>No School Registrations Found</h3>

                            <p>
                                There are currently no school registrations
                                available for your review.
                            </p>

                        </asp:Panel>

                    </div>

                </div>

            </asp:Panel>


            <%-- =========================================
                 FOOTER NAVIGATION
                 ========================================= --%>

            <div class="nx-aq-footer">

                <a href="~/Default.aspx"
                    runat="server"
                    class="nx-aq-back-btn">

                    <i class="fa-solid fa-arrow-left"
                        aria-hidden="true"></i>

                    Back to Home

                </a>

            </div>

        </div>

    </section>


    <%-- =========================================
         LIVE SEARCH, FILTER AND PAGINATION
         ========================================= --%>

    <script>

(function () {

    "use strict";

    // Retrieve frontend controls

    const searchInput =
        document.getElementById("nxApprovalSearch");

    const districtFilter =
        document.getElementById("nxApprovalDistrict");

    const statusFilter =
        document.getElementById("nxApprovalStatus");

    const resetButton =
        document.getElementById("nxApprovalReset");

    const pageSizeControl =
        document.getElementById("nxApprovalPageSize");

    const previousButton =
        document.getElementById("nxApprovalPrevious");

    const nextButton =
        document.getElementById("nxApprovalNext");

    const pageNumber =
        document.getElementById("nxApprovalPageNumber");

    const resultCount =
        document.getElementById("nxApprovalResultCount");

    const tableBody =
        document.getElementById("nxApprovalTableBody");

    const tableWrapper =
        document.getElementById("nxApprovalTableWrapper");

    const noResults =
        document.getElementById("nxApprovalNoResults");

    const pagination =
        document.getElementById("nxApprovalPagination");


    // Verify HTML element types

    if (!(searchInput instanceof HTMLInputElement) ||
        !(districtFilter instanceof HTMLSelectElement) ||
        !(statusFilter instanceof HTMLSelectElement) ||
        !(pageSizeControl instanceof HTMLSelectElement) ||
        !(resetButton instanceof HTMLButtonElement) ||
        !(previousButton instanceof HTMLButtonElement) ||
        !(nextButton instanceof HTMLButtonElement) ||
        !pageNumber ||
        !resultCount ||
        !tableBody ||
        !tableWrapper ||
        !noResults ||
        !pagination) {

        return;
    }


    // Retrieve dynamically generated rows

    const rows =
        Array.from(
            tableBody.querySelectorAll(".nx-aq-row")
        );

    let currentPage = 1;


    // =========================================
    // DYNAMIC DISTRICT FILTER
    // =========================================

    const districts = new Set();

    rows.forEach(function (row) {

        const districtElement =
            row.querySelector(".nx-aq-location");

        if (districtElement) {

            const district =
                (districtElement.textContent || "").trim();

            if (district !== "") {
                districts.add(district);
            }
        }
    });

    Array.from(districts)
        .sort()
        .forEach(function (district) {

            const option =
                document.createElement("option");

            option.value = String(district);

            option.textContent = String(district);

            districtFilter.appendChild(option);
        });


    // =========================================
    // FILTER AND DISPLAY SCHOOL RECORDS
    // =========================================

    function renderApprovalQueue() {

        if (!(searchInput instanceof HTMLInputElement) ||
            !(districtFilter instanceof HTMLSelectElement) ||
            !(statusFilter instanceof HTMLSelectElement) ||
            !(pageSizeControl instanceof HTMLSelectElement) ||
            !(previousButton instanceof HTMLButtonElement) ||
            !(nextButton instanceof HTMLButtonElement) ||
            !pageNumber ||
            !resultCount ||
            !tableWrapper ||
            !noResults ||
            !pagination) {

            return;
        }

        const searchText =
            searchInput.value.trim().toLowerCase();

        const selectedDistrict =
            districtFilter.value.trim().toLowerCase();

        const selectedStatus =
            statusFilter.value.trim().toLowerCase();

        const pageSize =
            parseInt(pageSizeControl.value, 10) || 10;


        // Filter available school rows

        const filteredRows =
            rows.filter(function (row) {

                const nameElement =
                    row.querySelector(".nx-aq-school-name");

                const udiseElement =
                    row.querySelector(".nx-aq-udise");

                const districtElement =
                    row.querySelector(".nx-aq-location");

                const schoolName =
                    nameElement
                        ? (nameElement.textContent || "")
                            .trim().toLowerCase()
                        : "";

                const udiseCode =
                    udiseElement
                        ? (udiseElement.textContent || "")
                            .trim().toLowerCase()
                        : "";

                const district =
                    districtElement
                        ? (districtElement.textContent || "")
                            .trim().toLowerCase()
                        : "";

                const status =
                    (row.getAttribute("data-status") || "")
                        .trim().toLowerCase();

                const matchesSearch =
                    searchText === "" ||
                    schoolName.indexOf(searchText) !== -1 ||
                    udiseCode.indexOf(searchText) !== -1;

                const matchesDistrict =
                    selectedDistrict === "" ||
                    district === selectedDistrict;

                const matchesStatus =
                    selectedStatus === "" ||
                    status === selectedStatus;

                return matchesSearch &&
                    matchesDistrict &&
                    matchesStatus;
            });


        // Calculate pagination information

        const totalRecords = filteredRows.length;

        const totalPages =
            Math.max(
                1,
                Math.ceil(totalRecords / pageSize)
            );

        currentPage =
            Math.max(
                1,
                Math.min(currentPage, totalPages)
            );

        const startIndex =
            (currentPage - 1) * pageSize;

        const endIndex =
            Math.min(
                startIndex + pageSize,
                totalRecords
            );


        // Hide all records before displaying current page

        rows.forEach(function (row) {

            row.setAttribute("hidden", "");
        });


        // Display records of selected page

        filteredRows
            .slice(startIndex, endIndex)
            .forEach(function (row) {

                row.removeAttribute("hidden");
            });


        // Update result count

        if (totalRecords > 0) {

            resultCount.textContent =
                "Showing " +
                (startIndex + 1) +
                "–" +
                endIndex +
                " of " +
                totalRecords +
                " schools";

        } else {

            resultCount.textContent =
                "No matching schools found.";
        }


        // Update table visibility

        tableWrapper.hidden =
            totalRecords === 0;

        noResults.hidden =
            totalRecords !== 0;

        pagination.hidden =
            totalRecords === 0;


        // Update pagination buttons

        previousButton.disabled =
            currentPage <= 1;

        nextButton.disabled =
            currentPage >= totalPages;

        pageNumber.textContent =
            "Page " +
            currentPage +
            " of " +
            totalPages;
    }


    // =========================================
    // LIVE SEARCH
    // =========================================

    searchInput.addEventListener(
        "input",
        function () {

            currentPage = 1;

            renderApprovalQueue();
        }
    );


    // Prevent Enter from submitting master form

    searchInput.addEventListener(
        "keydown",
        function (event) {

            if (event.key === "Enter") {

                event.preventDefault();

                currentPage = 1;

                renderApprovalQueue();
            }
        }
    );


    // =========================================
    // DISTRICT FILTER
    // =========================================

    districtFilter.addEventListener(
        "change",
        function () {

            currentPage = 1;

            renderApprovalQueue();
        }
    );


    // =========================================
    // VERIFICATION STATUS FILTER
    // =========================================

    statusFilter.addEventListener(
        "change",
        function () {

            currentPage = 1;

            renderApprovalQueue();
        }
    );


    // =========================================
    // RESET FILTERS
    // =========================================

    resetButton.addEventListener(
        "click",
        function () {

            if (!(searchInput instanceof HTMLInputElement) ||
                !(districtFilter instanceof HTMLSelectElement) ||
                !(statusFilter instanceof HTMLSelectElement) ||
                !(pageSizeControl instanceof HTMLSelectElement)) {

                return;
            }

            searchInput.value = "";

            districtFilter.value = "";

            statusFilter.value = "";

            pageSizeControl.value = "10";

            currentPage = 1;

            renderApprovalQueue();

            searchInput.focus();
        }
    );


    // =========================================
    // CHANGE PAGE SIZE
    // =========================================

    pageSizeControl.addEventListener(
        "change",
        function () {

            currentPage = 1;

            renderApprovalQueue();
        }
    );


    // =========================================
    // PREVIOUS PAGE
    // =========================================

    previousButton.addEventListener(
        "click",
        function () {

            if (currentPage > 1) {

                currentPage--;

                renderApprovalQueue();
            }
        }
    );


    // =========================================
    // NEXT PAGE
    // =========================================

    nextButton.addEventListener(
        "click",
        function () {

            currentPage++;

            renderApprovalQueue();
        }
    );


    // Initial table rendering
    renderApprovalQueue();

})();

</script>

</asp:Content>