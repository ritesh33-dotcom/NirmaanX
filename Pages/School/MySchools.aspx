<%@ Page Title="My Schools"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="MySchools.aspx.cs"
    Inherits="NirmaanX.Web.Pages.School.MySchools" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="HeadContent"
    runat="server">

    <style>

        /* =========================================
           MY SCHOOLS PAGE
           ========================================= */

        .nx-ms-page {
            background: #FCFBF9;
            padding: 40px 20px 65px;
        }

        .nx-ms-page * {
            box-sizing: border-box;
        }

        .nx-ms-wrapper {
            max-width: 1280px;
            margin: 0 auto;
        }

        .nx-ms-page [hidden] {
            display: none !important;
        }

        /* =========================================
           BREADCRUMB
           ========================================= */

        .nx-ms-breadcrumb {
            display: flex;
            align-items: center;
            flex-wrap: wrap;
            gap: 10px;
            margin-bottom: 24px;
            color: #596A7A;
            font-size: 15px;
        }

        .nx-ms-breadcrumb a {
            color: #0D2942;
            font-weight: 600;
            text-decoration: none;
        }

        .nx-ms-breadcrumb a:hover {
            text-decoration: underline;
        }

        /* =========================================
           PAGE HEADER
           ========================================= */

        .nx-ms-header {
            position: relative;
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 24px;
            padding: 35px;
            background: linear-gradient(
                120deg,
                #0D2942 0%,
                #163D5E 100%
            );
            border-radius: 14px;
            border-bottom: 4px solid #DF9000;
            margin-bottom: 28px;
            overflow: hidden;
        }

        .nx-ms-header-content {
            display: flex;
            align-items: center;
            gap: 20px;
            flex: 1;
            min-width: 0;
        }

        .nx-ms-header-icon {
            display: flex;
            justify-content: center;
            align-items: center;
            width: 78px;
            height: 78px;
            min-width: 78px;
            border-radius: 16px;
            background: rgba(255, 255, 255, 0.12);
            border: 1px solid rgba(255, 255, 255, 0.18);
            color: #FFBC42;
            font-size: 34px;
        }

        .nx-ms-header-text {
            min-width: 0;
        }

        .nx-ms-header-text h1 {
            margin: 0 0 10px;
            color: #FFFFFF;
            font-family: Georgia, serif;
            font-size: 34px;
            font-weight: 700;
        }

        .nx-ms-header-text p {
            margin: 0;
            color: #DCE8F2;
            font-size: 16px;
            line-height: 1.7;
        }

        /* =========================================
           REGISTER SCHOOL BUTTON
           ========================================= */

        .nx-ms-register-btn {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 10px;
            padding: 14px 24px;
            min-height: 50px;
            background: #DF9000;
            border: 1px solid #DF9000;
            color: #0D2942;
            border-radius: 7px;
            font-size: 15px;
            font-weight: 700;
            text-decoration: none;
            white-space: nowrap;
            transition: all 0.2s ease;
        }

        .nx-ms-register-btn:hover {
            background: #FFB52E;
            border-color: #FFB52E;
            color: #0D2942;
            text-decoration: none;
        }

        /* =========================================
           STATISTICS CARDS
           ========================================= */

        .nx-ms-stats {
            display: grid;
            grid-template-columns: repeat(4, minmax(0, 1fr));
            gap: 20px;
            margin-bottom: 30px;
        }

        .nx-ms-stat-card {
            background: #FFFFFF;
            border: 1px solid #DFE4E8;
            border-radius: 12px;
            padding: 22px;
            box-shadow: 0 4px 16px rgba(13, 41, 66, 0.05);
            transition: box-shadow 0.2s ease;
        }

        .nx-ms-stat-card:hover {
            box-shadow: 0 6px 22px rgba(13, 41, 66, 0.09);
        }

        .nx-ms-stat-top {
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 12px;
            margin-bottom: 18px;
        }

        .nx-ms-stat-title {
            color: #596A7A;
            font-size: 15px;
            font-weight: 600;
        }

        .nx-ms-stat-value {
            display: block;
            color: #0D2942;
            font-size: 34px;
            font-weight: 700;
            line-height: 1.2;
        }

        .nx-ms-stat-icon {
            display: flex;
            align-items: center;
            justify-content: center;
            width: 48px;
            height: 48px;
            min-width: 48px;
            border-radius: 12px;
            font-size: 21px;
        }

        .nx-ms-stat-total {
            background: #E8EFF8;
            color: #164C80;
        }

        .nx-ms-stat-approved {
            background: #DCFCE7;
            color: #166534;
        }

        .nx-ms-stat-pending {
            background: #FFF3CD;
            color: #805400;
        }

        .nx-ms-stat-changes {
            background: #F3EEFF;
            color: #59359A;
        }

        /* =========================================
           SCHOOL DIRECTORY
           ========================================= */

        .nx-ms-directory {
            background: #FFFFFF;
            border: 1px solid #DFE4E8;
            border-radius: 12px;
            padding: 26px;
            box-shadow: 0 4px 16px rgba(13, 41, 66, 0.04);
        }

        .nx-ms-directory-heading {
            display: flex;
            align-items: center;
            gap: 12px;
            margin-bottom: 22px;
        }

        .nx-ms-directory-heading h2 {
            margin: 0;
            color: #0D2942;
            font-family: Georgia, serif;
            font-size: 24px;
            font-weight: 700;
        }

        .nx-ms-directory-heading i {
            color: #DF9000;
            font-size: 22px;
        }

        /* =========================================
           SEARCH AND FILTER
           ========================================= */

        .nx-ms-toolbar {
            display: grid;
            grid-template-columns: minmax(0, 1fr) 230px auto;
            gap: 15px;
            align-items: end;
            margin-bottom: 24px;
            padding-bottom: 24px;
            border-bottom: 1px solid #E3E8ED;
        }

        .nx-ms-field {
            min-width: 0;
        }

        .nx-ms-field label {
            display: block;
            margin-bottom: 8px;
            color: #0D2942;
            font-size: 14px;
            font-weight: 600;
        }

        .nx-ms-search-box {
            position: relative;
        }

        .nx-ms-search-box i {
            position: absolute;
            top: 50%;
            left: 16px;
            transform: translateY(-50%);
            color: #64748B;
            pointer-events: none;
        }

        .nx-ms-search-input,
        .nx-ms-filter {
            width: 100%;
            max-width: none;
            min-height: 48px;
            border: 1px solid #B4C0CB;
            border-radius: 7px;
            background: #FFFFFF;
            color: #0D2942;
            padding: 12px 15px;
            font-size: 15px;
        }

        .nx-ms-search-input {
            padding-left: 45px;
        }

        .nx-ms-search-input:focus,
        .nx-ms-filter:focus {
            outline: none;
            border-color: #DF9000;
            box-shadow: 0 0 0 3px rgba(223, 144, 0, 0.15);
        }

        .nx-ms-reset-btn {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 8px;
            min-height: 48px;
            padding: 12px 20px;
            background: #FFFFFF;
            border: 1px solid #0D2942;
            color: #0D2942;
            font-size: 15px;
            font-weight: 600;
            border-radius: 7px;
            cursor: pointer;
            transition: all 0.2s ease;
        }

        .nx-ms-reset-btn:hover {
            background: #F0F4F8;
        }

        .nx-ms-result-count {
            color: #596A7A;
            font-size: 14px;
            margin-bottom: 20px;
        }

        /* =========================================
           SCHOOL CARDS GRID
           ========================================= */

        .nx-ms-school-grid {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 24px;
        }

        .nx-ms-school-card {
            display: flex;
            flex-direction: column;
            min-width: 0;
            background: #FFFFFF;
            border: 1px solid #DCE3E9;
            border-radius: 12px;
            overflow: hidden;
            box-shadow: 0 3px 12px rgba(13, 41, 66, 0.04);
            transition: all 0.2s ease;
        }

        .nx-ms-school-card:hover {
            border-color: #AABAC9;
            box-shadow: 0 8px 22px rgba(13, 41, 66, 0.09);
        }

        /* =========================================
           SCHOOL CARD HEADER
           ========================================= */

        .nx-ms-card-header {
            display: flex;
            align-items: flex-start;
            gap: 15px;
            padding: 22px;
            background: #F5F8FB;
            border-bottom: 1px solid #E1E7ED;
        }

        .nx-ms-school-icon {
            display: flex;
            align-items: center;
            justify-content: center;
            min-width: 54px;
            width: 54px;
            height: 54px;
            background: #FFF0D1;
            color: #0D2942;
            border-radius: 12px;
            font-size: 24px;
        }

        .nx-ms-school-identity {
            flex: 1;
            min-width: 0;
        }

        .nx-ms-school-name {
            margin: 0 0 8px;
            color: #0D2942;
            font-family: Georgia, serif;
            font-weight: 700;
            font-size: 20px;
            line-height: 1.4;
            overflow-wrap: anywhere;
        }

        .nx-ms-udise {
            margin: 0;
            color: #596A7A;
            font-size: 14px;
            overflow-wrap: anywhere;
        }

        /* =========================================
           SCHOOL CARD BODY
           ========================================= */

        .nx-ms-card-body {
            padding: 22px;
            flex: 1;
        }

        .nx-ms-badges {
            display: flex;
            align-items: center;
            flex-wrap: wrap;
            gap: 10px;
            margin-bottom: 22px;
        }

        .nx-ms-badge {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 6px;
            border-radius: 24px;
            padding: 7px 13px;
            font-size: 13px;
            font-weight: 600;
        }

        /* Verification Status */

        .nx-ms-status-approved {
            background: #DCFCE7;
            color: #166534;
        }

        .nx-ms-status-pending {
            background: #FFF3CD;
            color: #805400;
        }

        .nx-ms-status-rejected {
            background: #FEE2E2;
            color: #B91C1C;
        }

        .nx-ms-status-changesrequested {
            background: #F3EEFF;
            color: #59359A;
        }

        .nx-ms-status-unknown {
            background: #EDF1F5;
            color: #475569;
        }

        /* Membership Type */

        .nx-ms-primary {
            background: #E8EFF8;
            color: #164C80;
        }

        .nx-ms-regular {
            background: #EDF1F5;
            color: #475569;
        }

        /* =========================================
           SCHOOL INFORMATION
           ========================================= */

        .nx-ms-details {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 20px;
        }

        .nx-ms-detail {
            min-width: 0;
        }

        .nx-ms-detail-label {
            display: flex;
            align-items: center;
            gap: 7px;
            color: #64748B;
            font-size: 13px;
            font-weight: 600;
            margin-bottom: 7px;
        }

        .nx-ms-detail-label i {
            color: #997000;
            width: 15px;
        }

        .nx-ms-detail-value {
            color: #0D2942;
            font-size: 15px;
            font-weight: 600;
            line-height: 1.5;
            overflow-wrap: anywhere;
        }

        /* =========================================
           CARD ACTION BUTTONS
           ========================================= */

        .nx-ms-card-actions {
            display: flex;
            flex-wrap: wrap;
            gap: 12px;
            padding: 18px 22px;
            border-top: 1px solid #E3E8ED;
            background: #FCFDFE;
        }

        .nx-ms-view-btn,
        .nx-ms-members-btn {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 8px;
            flex: 1;
            min-height: 44px;
            padding: 11px 15px;
            font-size: 14px;
            font-weight: 600;
            text-decoration: none;
            white-space: nowrap;
            border-radius: 7px;
            transition: all 0.2s ease;
        }

        .nx-ms-view-btn {
            background: #0D2942;
            color: #FFFFFF;
            border: 1px solid #0D2942;
        }

        .nx-ms-view-btn:hover {
            background: #163D5E;
            color: #FFFFFF;
            text-decoration: none;
        }

        .nx-ms-members-btn {
            background: #FFFFFF;
            color: #0D2942;
            border: 1px solid #0D2942;
        }

        .nx-ms-members-btn:hover {
            background: #F0F4F8;
            color: #0D2942;
            text-decoration: none;
        }

        /* =========================================
           EMPTY SCHOOL STATE
           ========================================= */

        .nx-ms-empty {
            display: flex;
            align-items: center;
            justify-content: center;
            flex-direction: column;
            padding: 55px 25px;
            background: #F8FAFC;
            border: 1px dashed #CBD5E1;
            border-radius: 12px;
            text-align: center;
        }

        .nx-ms-empty-icon {
            display: flex;
            align-items: center;
            justify-content: center;
            width: 86px;
            height: 86px;
            border-radius: 50%;
            background: #E8EFF8;
            color: #0D2942;
            font-size: 34px;
            margin-bottom: 20px;
        }

        .nx-ms-empty h3 {
            margin: 0 0 12px;
            color: #0D2942;
            font-size: 23px;
            font-family: Georgia, serif;
            font-weight: 700;
        }

        .nx-ms-empty p {
            margin: 0 0 22px;
            max-width: 520px;
            color: #596A7A;
            font-size: 15px;
            line-height: 1.7;
        }

        /* =========================================
           NOTIFICATION MESSAGES
           ========================================= */

        .nx-ms-message {
            display: block;
            padding: 16px 20px;
            background: #FEF2F2;
            border: 1px solid #FECACA;
            color: #B91C1C;
            border-radius: 8px;
            font-size: 15px;
            line-height: 1.6;
            margin-bottom: 24px;
        }

        .nx-ms-success {
            background: #F0FDF4;
            color: #166534;
            border-color: #BBF7D0;
        }

        /* =========================================
           FOOTER NAVIGATION
           ========================================= */

        .nx-ms-footer {
            display: flex;
            justify-content: flex-end;
            margin-top: 25px;
        }

        .nx-ms-back-btn {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 8px;
            padding: 12px 24px;
            min-height: 46px;
            background: #FFFFFF;
            color: #0D2942;
            border: 1px solid #0D2942;
            border-radius: 7px;
            text-decoration: none;
            font-size: 15px;
            font-weight: 600;
        }

        .nx-ms-back-btn:hover {
            color: #0D2942;
            background: #F1F5F9;
            text-decoration: none;
        }

        /* =========================================
           ACCESSIBILITY
           ========================================= */

        .nx-ms-page a:focus-visible,
        .nx-ms-page button:focus-visible {
            outline: 3px solid #DF9000;
            outline-offset: 3px;
        }

        /* =========================================
           TABLET RESPONSIVE DESIGN
           ========================================= */

        @media (max-width: 1000px) {

            .nx-ms-stats {
                grid-template-columns: repeat(2, minmax(0, 1fr));
            }

            .nx-ms-school-grid {
                grid-template-columns: 1fr;
            }
        }

        /* =========================================
           MOBILE RESPONSIVE DESIGN
           ========================================= */

        @media (max-width: 768px) {

            .nx-ms-page {
                padding: 25px 14px 45px;
            }

            .nx-ms-header {
                padding: 24px;
                flex-direction: column;
                align-items: stretch;
            }

            .nx-ms-header-content {
                align-items: flex-start;
                flex-direction: column;
                gap: 15px;
            }

            .nx-ms-header-icon {
                width: 60px;
                height: 60px;
                min-width: 60px;
                font-size: 26px;
            }

            .nx-ms-header-text h1 {
                font-size: 27px;
            }

            .nx-ms-header-text p {
                font-size: 15px;
            }

            .nx-ms-register-btn {
                width: 100%;
            }

            .nx-ms-directory {
                padding: 18px;
            }

            .nx-ms-toolbar {
                grid-template-columns: 1fr;
            }

            .nx-ms-reset-btn {
                width: 100%;
            }

            .nx-ms-stat-card {
                padding: 16px;
            }

            .nx-ms-stat-title {
                font-size: 13px;
            }

            .nx-ms-stat-value {
                font-size: 28px;
            }

            .nx-ms-stat-icon {
                width: 36px;
                height: 36px;
                min-width: 36px;
                font-size: 16px;
            }

            .nx-ms-stats {
                gap: 12px;
            }

            .nx-ms-card-header {
                padding: 18px;
            }

            .nx-ms-school-name {
                font-size: 18px;
            }

            .nx-ms-card-body {
                padding: 18px;
            }

            .nx-ms-card-actions {
                padding: 16px;
                flex-direction: column;
            }

            .nx-ms-view-btn,
            .nx-ms-members-btn,
            .nx-ms-back-btn {
                width: 100%;
            }

            .nx-ms-empty {
                padding: 35px 18px;
            }
        }

        @media (max-width: 420px) {

            .nx-ms-stats {
                grid-template-columns: 1fr;
            }

            .nx-ms-details {
                grid-template-columns: 1fr;
            }

            .nx-ms-card-header {
                flex-direction: column;
            }
        }

    </style>

</asp:Content>


<asp:Content ID="Content2"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <section class="nx-ms-page">

        <div class="nx-ms-wrapper">


            <%-- =====================================
                 BREADCRUMB
                 ===================================== --%>

            <nav class="nx-ms-breadcrumb"
                aria-label="Breadcrumb">

                <a href="~/Default.aspx"
                    runat="server">

                    Home

                </a>

                <span aria-hidden="true">/</span>

                <span>School Services</span>

                <span aria-hidden="true">/</span>

                <strong aria-current="page">
                    My Schools
                </strong>

            </nav>


            <%-- =====================================
                 NOTIFICATION MESSAGE
                 ===================================== --%>

            <div aria-live="polite">

                <asp:Label ID="lblMessage"
                    runat="server"
                    CssClass="nx-ms-message"
                    Visible="false" />

            </div>


            <%-- =====================================
                 AUTHORIZED SCHOOLS PANEL
                 ===================================== --%>

            <asp:Panel ID="pnlMySchools"
                runat="server"
                Visible="false">


                <%-- PAGE HEADER --%>

                <div class="nx-ms-header">

                    <div class="nx-ms-header-content">

                        <div class="nx-ms-header-icon">

                            <i class="fa-solid fa-school"
                                aria-hidden="true"></i>

                        </div>

                        <div class="nx-ms-header-text">

                            <h1>My Schools</h1>

                            <p>
                                View your registered schools,
                                manage memberships and track
                                school verification status.
                            </p>

                        </div>

                    </div>


                    <%-- REGISTER NEW SCHOOL --%>

                    <a href="~/Pages/School/SchoolRegistration.aspx"
                        runat="server"
                        class="nx-ms-register-btn">

                        <i class="fa-solid fa-plus"
                            aria-hidden="true"></i>

                        Register New School

                    </a>

                </div>


                <%-- =====================================
                     DYNAMIC STATISTICS
                     ===================================== --%>

                <div class="nx-ms-stats">


                    <%-- TOTAL SCHOOLS --%>

                    <div class="nx-ms-stat-card">

                        <div class="nx-ms-stat-top">

                            <span class="nx-ms-stat-title">
                                Total Schools
                            </span>

                            <div class="nx-ms-stat-icon nx-ms-stat-total">

                                <i class="fa-solid fa-school"
                                    aria-hidden="true"></i>

                            </div>

                        </div>

                        <asp:Label
                            ID="lblTotalSchools"
                            runat="server"
                            CssClass="nx-ms-stat-value"
                            Text="0" />

                    </div>


                    <%-- APPROVED SCHOOLS --%>

                    <div class="nx-ms-stat-card">

                        <div class="nx-ms-stat-top">

                            <span class="nx-ms-stat-title">
                                Approved Schools
                            </span>

                            <div class="nx-ms-stat-icon nx-ms-stat-approved">

                                <i class="fa-solid fa-circle-check"
                                    aria-hidden="true"></i>

                            </div>

                        </div>

                        <asp:Label
                            ID="lblApprovedSchools"
                            runat="server"
                            CssClass="nx-ms-stat-value"
                            Text="0" />

                    </div>


                    <%-- PENDING SCHOOLS --%>

                    <div class="nx-ms-stat-card">

                        <div class="nx-ms-stat-top">

                            <span class="nx-ms-stat-title">
                                Pending Verification
                            </span>

                            <div class="nx-ms-stat-icon nx-ms-stat-pending">

                                <i class="fa-solid fa-clock"
                                    aria-hidden="true"></i>

                            </div>

                        </div>

                        <asp:Label
                            ID="lblPendingSchools"
                            runat="server"
                            CssClass="nx-ms-stat-value"
                            Text="0" />

                    </div>


                    <%-- CHANGES REQUESTED --%>

                    <div class="nx-ms-stat-card">

                        <div class="nx-ms-stat-top">

                            <span class="nx-ms-stat-title">
                                Changes Requested
                            </span>

                            <div class="nx-ms-stat-icon nx-ms-stat-changes">

                                <i class="fa-solid fa-file-pen"
                                    aria-hidden="true"></i>

                            </div>

                        </div>

                        <asp:Label
                            ID="lblChangesRequestedSchools"
                            runat="server"
                            CssClass="nx-ms-stat-value"
                            Text="0" />

                    </div>

                </div>


                <%-- =====================================
                     SCHOOL DIRECTORY
                     ===================================== --%>

                <div class="nx-ms-directory">

                    <div class="nx-ms-directory-heading">

                        <i class="fa-solid fa-building-columns"
                            aria-hidden="true"></i>

                        <h2>Your Schools</h2>

                    </div>


                    <%-- SCHOOL LIST PANEL --%>

                    <asp:Panel ID="pnlSchoolList"
                        runat="server"
                        Visible="false">


                        <%-- SEARCH AND FILTER --%>

                        <div class="nx-ms-toolbar">


                            <%-- LIVE SEARCH --%>

                            <div class="nx-ms-field">

                                <label for="nxSchoolSearch">
                                    Search Schools
                                </label>

                                <div class="nx-ms-search-box">

                                    <i class="fa-solid fa-magnifying-glass"
                                        aria-hidden="true"></i>

                                    <input
                                        type="search"
                                        id="nxSchoolSearch"
                                        class="nx-ms-search-input"
                                        placeholder="Search by school name, UDISE or district"
                                        maxlength="200"
                                        autocomplete="off" />

                                </div>

                            </div>


                            <%-- VERIFICATION STATUS FILTER --%>

                            <div class="nx-ms-field">

                                <label for="nxStatusFilter">
                                    Verification Status
                                </label>

                                <select id="nxStatusFilter"
                                    class="nx-ms-filter">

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
                                id="nxResetFilter"
                                class="nx-ms-reset-btn">

                                <i class="fa-solid fa-rotate-left"
                                    aria-hidden="true"></i>

                                Reset

                            </button>

                        </div>


                        <%-- SEARCH RESULT COUNT --%>

                        <div id="nxSchoolResultCount"
                            class="nx-ms-result-count"
                            aria-live="polite">

                        </div>


                        <%-- =====================================
                             DYNAMIC SCHOOL CARDS
                             ===================================== --%>

                        <div class="nx-ms-school-grid"
                            id="nxSchoolGrid">

                            <asp:Repeater
                                ID="rptSchools"
                                runat="server"
                                EnableViewState="false">

                                <ItemTemplate>

                                    <article
                                        class="nx-ms-school-card"
                                        data-status='<%#: Eval("VerificationStatus") %>'>


                                        <%-- SCHOOL CARD HEADER --%>

                                        <div class="nx-ms-card-header">

                                            <div class="nx-ms-school-icon">

                                                <i class="fa-solid fa-school"
                                                    aria-hidden="true"></i>

                                            </div>

                                            <div class="nx-ms-school-identity">

                                                <h3 class="nx-ms-school-name">

                                                    <%#: Eval("SchoolName") %>

                                                </h3>

                                                <p class="nx-ms-udise">

                                                    UDISE Code:

                                                    <strong>
                                                        <%#: Eval("UDISECode") %>
                                                    </strong>

                                                </p>

                                            </div>

                                        </div>


                                        <%-- SCHOOL CARD BODY --%>

                                        <div class="nx-ms-card-body">


                                            <%-- VERIFICATION AND MEMBERSHIP --%>

                                            <div class="nx-ms-badges">


                                                <%-- VERIFICATION STATUS --%>

                                                <asp:Label
                                                    ID="lblSchoolStatus"
                                                    runat="server"

                                                    Text='<%#
                                                        Convert.ToString(Eval("VerificationStatus")) == "Approved"
                                                        ? "Approved"
                                                        : Convert.ToString(Eval("VerificationStatus")) == "Pending"
                                                        ? "Pending Verification"
                                                        : Convert.ToString(Eval("VerificationStatus")) == "Rejected"
                                                        ? "Rejected"
                                                        : Convert.ToString(Eval("VerificationStatus")) == "ChangesRequested"
                                                        ? "Changes Requested"
                                                        : "Status unavailable"
                                                    %>'

                                                    CssClass='<%#
                                                        Convert.ToString(Eval("VerificationStatus")) == "Approved"
                                                        ? "nx-ms-badge nx-ms-status-approved"
                                                        : Convert.ToString(Eval("VerificationStatus")) == "Pending"
                                                        ? "nx-ms-badge nx-ms-status-pending"
                                                        : Convert.ToString(Eval("VerificationStatus")) == "Rejected"
                                                        ? "nx-ms-badge nx-ms-status-rejected"
                                                        : Convert.ToString(Eval("VerificationStatus")) == "ChangesRequested"
                                                        ? "nx-ms-badge nx-ms-status-changesrequested"
                                                        : "nx-ms-badge nx-ms-status-unknown"
                                                    %>' />


                                                <%-- MEMBERSHIP TYPE --%>

                                                <asp:Label
                                                    ID="lblMembershipType"
                                                    runat="server"

                                                    Text='<%#
                                                        Convert.ToBoolean(Eval("IsPrimary"))
                                                        ? "Primary Representative"
                                                        : "Regular Member"
                                                    %>'

                                                    CssClass='<%#
                                                        Convert.ToBoolean(Eval("IsPrimary"))
                                                        ? "nx-ms-badge nx-ms-primary"
                                                        : "nx-ms-badge nx-ms-regular"
                                                    %>' />

                                            </div>


                                            <%-- SCHOOL INFORMATION --%>

                                            <div class="nx-ms-details">


                                                <%-- SCHOOL TYPE --%>

                                                <div class="nx-ms-detail">

                                                    <div class="nx-ms-detail-label">

                                                        <i class="fa-solid fa-building"
                                                            aria-hidden="true"></i>

                                                        School Type

                                                    </div>

                                                    <div class="nx-ms-detail-value">

                                                        <%#:
                                                            string.IsNullOrWhiteSpace(
                                                                Convert.ToString(Eval("SchoolType")))
                                                            ? "Not provided"
                                                            : Convert.ToString(Eval("SchoolType"))
                                                        %>

                                                    </div>

                                                </div>


                                                <%-- DISTRICT --%>

                                                <div class="nx-ms-detail">

                                                    <div class="nx-ms-detail-label">

                                                        <i class="fa-solid fa-location-dot"
                                                            aria-hidden="true"></i>

                                                        District

                                                    </div>

                                                    <div class="nx-ms-detail-value nx-ms-district">

                                                        <%#: Eval("District") %>

                                                    </div>

                                                </div>


                                                <%-- TALUKA --%>

                                                <div class="nx-ms-detail">

                                                    <div class="nx-ms-detail-label">

                                                        <i class="fa-solid fa-map-pin"
                                                            aria-hidden="true"></i>

                                                        Taluka

                                                    </div>

                                                    <div class="nx-ms-detail-value">

                                                        <%#: Eval("Taluka") %>

                                                    </div>

                                                </div>


                                                <%-- STATE --%>

                                                <div class="nx-ms-detail">

                                                    <div class="nx-ms-detail-label">

                                                        <i class="fa-solid fa-map"
                                                            aria-hidden="true"></i>

                                                        State

                                                    </div>

                                                    <div class="nx-ms-detail-value">

                                                        <%#: Eval("State") %>

                                                    </div>

                                                </div>


                                                <%-- DESIGNATION --%>

                                                <div class="nx-ms-detail">

                                                    <div class="nx-ms-detail-label">

                                                        <i class="fa-solid fa-user-tie"
                                                            aria-hidden="true"></i>

                                                        Your Designation

                                                    </div>

                                                    <div class="nx-ms-detail-value">

                                                        <%#:
                                                            string.IsNullOrWhiteSpace(
                                                                Convert.ToString(Eval("Designation")))
                                                            ? "Not provided"
                                                            : Convert.ToString(Eval("Designation"))
                                                        %>

                                                    </div>

                                                </div>


                                                <%-- MEMBERSHIP JOINING DATE --%>

                                                <div class="nx-ms-detail">

                                                    <div class="nx-ms-detail-label">

                                                        <i class="fa-solid fa-calendar-days"
                                                            aria-hidden="true"></i>

                                                        Member Since

                                                    </div>

                                                    <div class="nx-ms-detail-value">

                                                        <%#: Eval(
                                                            "JoinedAt",
                                                            "{0:dd MMM yyyy}") %>

                                                    </div>

                                                </div>

                                            </div>

                                        </div>


                                        <%-- DYNAMIC SCHOOL NAVIGATION --%>

                                        <div class="nx-ms-card-actions">


                                            <%-- VIEW SCHOOL PROFILE --%>

                                            <asp:HyperLink
                                                ID="lnkViewProfile"
                                                runat="server"
                                                CssClass="nx-ms-view-btn"
                                                NavigateUrl='<%#
                                                    "~/Pages/School/SchoolProfile.aspx?SchoolID=" +
                                                    Convert.ToInt32(Eval("SchoolID")).ToString(
                                                        System.Globalization.CultureInfo.InvariantCulture)
                                                %>'
                                                ToolTip="View school profile">

                                                <i class="fa-solid fa-eye"
                                                    aria-hidden="true"></i>

                                                View Profile

                                            </asp:HyperLink>


                                            <%-- SCHOOL MEMBERS --%>

                                            <asp:HyperLink
                                                ID="lnkSchoolMembers"
                                                runat="server"
                                                CssClass="nx-ms-members-btn"
                                                NavigateUrl='<%#
                                                    "~/Pages/School/SchoolMembers.aspx?SchoolID=" +
                                                    Convert.ToInt32(Eval("SchoolID")).ToString(
                                                        System.Globalization.CultureInfo.InvariantCulture)
                                                %>'
                                                ToolTip="View school members">

                                                <i class="fa-solid fa-users"
                                                    aria-hidden="true"></i>

                                                School Members

                                            </asp:HyperLink>

                                        </div>

                                    </article>

                                </ItemTemplate>

                            </asp:Repeater>

                        </div>


                        <%-- NO SEARCH RESULTS --%>

                        <div id="nxNoSearchResults"
                            class="nx-ms-empty"
                            hidden>

                            <div class="nx-ms-empty-icon">

                                <i class="fa-solid fa-magnifying-glass"
                                    aria-hidden="true"></i>

                            </div>

                            <h3>No Matching Schools</h3>

                            <p>
                                Try another school name, UDISE code,
                                district or verification status.
                            </p>

                        </div>

                    </asp:Panel>


                    <%-- =====================================
                         NO REGISTERED SCHOOLS
                         ===================================== --%>

                    <asp:Panel ID="pnlEmptySchools"
                        runat="server"
                        CssClass="nx-ms-empty"
                        Visible="false">

                        <div class="nx-ms-empty-icon">

                            <i class="fa-solid fa-school"
                                aria-hidden="true"></i>

                        </div>

                        <h3>No Schools Found</h3>

                        <p>
                            You do not have any active school memberships.
                            Register a new school or ask an existing
                            primary representative to add you.
                        </p>

                        <a href="~/Pages/School/SchoolRegistration.aspx"
                            runat="server"
                            class="nx-ms-register-btn">

                            <i class="fa-solid fa-plus"
                                aria-hidden="true"></i>

                            Register New School

                        </a>

                    </asp:Panel>

                </div>

            </asp:Panel>


            <%-- =====================================
                 BACK TO HOME NAVIGATION
                 ===================================== --%>

            <div class="nx-ms-footer">

                <a href="~/Default.aspx"
                    runat="server"
                    class="nx-ms-back-btn">

                    <i class="fa-solid fa-arrow-left"
                        aria-hidden="true"></i>

                    Back to Home

                </a>

            </div>

        </div>

    </section>


    <%-- =========================================
         DYNAMIC SEARCH AND STATUS FILTER
         ========================================= --%>

    <script>

(function () {

    "use strict";

    var searchInput =
        document.getElementById("nxSchoolSearch");

    var statusFilter =
        document.getElementById("nxStatusFilter");

    var resetButton =
        document.getElementById("nxResetFilter");

    var schoolGrid =
        document.getElementById("nxSchoolGrid");

    var resultCount =
        document.getElementById("nxSchoolResultCount");

    var noResults =
        document.getElementById("nxNoSearchResults");

    // Stop when the school list is unavailable
    if (!(searchInput instanceof HTMLInputElement) ||
        !(statusFilter instanceof HTMLSelectElement) ||
        !resetButton ||
        !schoolGrid ||
        !resultCount ||
        !noResults) {

        return;
    }

    // Retrieve dynamically generated school cards
    var schoolCards =
        schoolGrid.querySelectorAll(
            ".nx-ms-school-card"
        );


    // =========================================
    // FILTER SCHOOL CARDS
    // =========================================

    function filterSchools() {

        if (!(searchInput instanceof HTMLInputElement) ||
            !(statusFilter instanceof HTMLSelectElement) ||
            !resultCount ||
            !noResults) {

            return;
        }

        var searchText =
            searchInput.value.trim().toLowerCase();

        var selectedStatus =
            statusFilter.value.trim().toLowerCase();

        var visibleCount = 0;

        schoolCards.forEach(function (card) {

            var schoolNameElement =
                card.querySelector(
                    ".nx-ms-school-name"
                );

            var udiseElement =
                card.querySelector(
                    ".nx-ms-udise"
                );

            var districtElement =
                card.querySelector(
                    ".nx-ms-district"
                );

            var schoolName =
                schoolNameElement
                    ? (schoolNameElement.textContent || "")
                        .trim().toLowerCase()
                    : "";

            var udiseCode =
                udiseElement
                    ? (udiseElement.textContent || "")
                        .trim().toLowerCase()
                    : "";

            var district =
                districtElement
                    ? (districtElement.textContent || "")
                        .trim().toLowerCase()
                    : "";

            var verificationStatus =
                (card.getAttribute("data-status") || "")
                    .trim().toLowerCase();

            // Match search text
            var matchesSearch =
                searchText === "" ||
                schoolName.indexOf(searchText) !== -1 ||
                udiseCode.indexOf(searchText) !== -1 ||
                district.indexOf(searchText) !== -1;

            // Match verification status
            var matchesStatus =
                selectedStatus === "" ||
                verificationStatus === selectedStatus;

            // Show or hide school card
            if (matchesSearch && matchesStatus) {

                card.removeAttribute("hidden");

                visibleCount++;

            } else {

                card.setAttribute("hidden", "");
            }

        });

        // Update filtered results count
        resultCount.textContent =
            "Showing " +
            visibleCount +
            " of " +
            schoolCards.length +
            " schools";

        // Display no-results message
        noResults.hidden = visibleCount !== 0;
    }


    // =========================================
    // LIVE SEARCH EVENT
    // =========================================

    searchInput.addEventListener(
        "input",
        filterSchools
    );


    // Prevent Enter from submitting master form
    searchInput.addEventListener(
        "keydown",
        function (event) {

            if (event.key === "Enter") {

                event.preventDefault();

                filterSchools();
            }
        }
    );


    // =========================================
    // STATUS FILTER EVENT
    // =========================================

    statusFilter.addEventListener(
        "change",
        filterSchools
    );


    // =========================================
    // RESET SEARCH AND FILTERS
    // =========================================

    resetButton.addEventListener(
        "click",
        function () {

            if (!(searchInput instanceof HTMLInputElement) ||
                !(statusFilter instanceof HTMLSelectElement)) {

                return;
            }

            searchInput.value = "";

            statusFilter.value = "";

            filterSchools();

            searchInput.focus();
        }
    );


    // Initial result count
    filterSchools();

})();

</script>

</asp:Content>