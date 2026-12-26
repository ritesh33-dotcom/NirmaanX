<%@ Page Title="School Profile"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="SchoolProfile.aspx.cs"
    Inherits="NirmaanX.Web.Pages.School.SchoolProfile" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="HeadContent"
    runat="server">

    <style>

        /* =========================================
           SCHOOL PROFILE PAGE
           ========================================= */

        .nx-profile-page {
            background: #FCFBF9;
            padding: 40px 20px 60px;
        }

        .nx-profile-page * {
            box-sizing: border-box;
        }

        .nx-profile-wrapper {
            max-width: 1180px;
            margin: 0 auto;
        }

        /* Breadcrumb */

        .nx-profile-breadcrumb {
            display: flex;
            align-items: center;
            flex-wrap: wrap;
            gap: 10px;
            margin-bottom: 24px;
            color: #596A7A;
            font-size: 15px;
        }

        .nx-profile-breadcrumb a {
            color: #0D2942;
            text-decoration: none;
            font-weight: 600;
        }

        .nx-profile-breadcrumb a:hover {
            text-decoration: underline;
        }

        /* Profile Header */

        .nx-profile-header {
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 24px;
            padding: 32px;
            background: #FFFFFF;
            border: 1px solid #DFE4E8;
            border-top: 4px solid #DF9000;
            border-radius: 12px;
            margin-bottom: 24px;
            box-shadow: 0 4px 18px rgba(13, 41, 66, 0.05);
        }

        .nx-profile-identity {
            display: flex;
            align-items: center;
            gap: 20px;
            min-width: 0;
            flex: 1;
        }

        .nx-profile-icon {
            width: 76px;
            height: 76px;
            min-width: 76px;
            display: flex;
            align-items: center;
            justify-content: center;
            background: #FFF2D8;
            color: #0D2942;
            border-radius: 14px;
            font-size: 32px;
        }

        .nx-profile-title {
            min-width: 0;
        }

        .nx-profile-title h1 {
            color: #0D2942;
            font-family: Georgia, serif;
            font-size: 30px;
            font-weight: 700;
            margin: 0 0 10px;
            overflow-wrap: anywhere;
        }

        .nx-profile-title p {
            color: #596A7A;
            font-size: 16px;
            margin: 0;
            overflow-wrap: anywhere;
        }

        /* Verification Status */

        .nx-profile-status {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            padding: 9px 18px;
            border-radius: 30px;
            font-size: 14px;
            font-weight: 600;
            background: #EDF1F5;
            color: #374B60;
        }

        .nx-profile-pending {
            background: #FFF3CD;
            color: #805400;
            border: 1px solid #F0D48A;
        }

        .nx-profile-approved {
            background: #E8F7EF;
            color: #146C43;
            border: 1px solid #A3D9BA;
        }

        .nx-profile-rejected {
            background: #FDECEC;
            color: #B42318;
            border: 1px solid #EAB4B4;
        }

        /* Information Cards */

        .nx-profile-card {
            background: #FFFFFF;
            border: 1px solid #DFE4E8;
            border-radius: 12px;
            overflow: hidden;
            margin-bottom: 24px;
            box-shadow: 0 4px 18px rgba(13, 41, 66, 0.04);
        }

        .nx-profile-card-header {
            display: flex;
            align-items: center;
            gap: 12px;
            padding: 20px 28px;
            background: #F5F8FB;
            border-bottom: 1px solid #DFE4E8;
        }

        .nx-profile-card-header h2 {
            margin: 0;
            color: #0D2942;
            font-family: Georgia, serif;
            font-size: 22px;
            font-weight: 700;
        }

        .nx-profile-card-header i {
            color: #DF9000;
            font-size: 21px;
        }

        .nx-profile-card-body {
            padding: 28px;
        }

        /* Profile Information Grid */

        .nx-profile-grid {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 26px 36px;
            margin: 0;
        }

        .nx-profile-item {
            min-width: 0;
            padding-bottom: 15px;
            border-bottom: 1px solid #EDF0F3;
        }

        .nx-profile-full {
            grid-column: 1 / -1;
        }

        .nx-profile-label {
            color: #596A7A;
            font-size: 14px;
            font-weight: 600;
            margin-bottom: 8px;
        }

        .nx-profile-value {
            color: #0D2942;
            font-size: 17px;
            font-weight: 600;
            line-height: 1.6;
            overflow-wrap: anywhere;
        }

        .nx-profile-address {
            white-space: pre-line;
        }

        /* Representative Membership */

        .nx-profile-membership {
            display: inline-flex;
            padding: 6px 14px;
            border-radius: 20px;
            font-size: 14px;
            font-weight: 600;
        }

        .nx-profile-primary {
            background: #FFF1D6;
            color: #805400;
        }

        .nx-profile-regular {
            background: #E8F0FA;
            color: #164C80;
        }

        /* Action Buttons */

        .nx-profile-actions {
            display: flex;
            align-items: center;
            justify-content: flex-end;
            flex-wrap: wrap;
            gap: 14px;
            margin-top: 28px;
        }

        .nx-profile-edit,
        .nx-profile-back,
        .nx-profile-members-btn {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 8px;
            min-height: 48px;
            padding: 12px 24px;
            border-radius: 7px;
            font-size: 15px;
            font-weight: 600;
            text-decoration: none;
            cursor: pointer;
            transition: all 0.2s ease;
        }

        /* Edit Profile */

        .nx-profile-edit {
            background: #DF9000;
            color: #0D2942;
            border: 1px solid #DF9000;
        }

        .nx-profile-edit:hover:not(:disabled) {
            background: #F2A900;
            color: #0D2942;
        }

        .nx-profile-edit:disabled {
            background: #E3E8ED;
            border-color: #E3E8ED;
            color: #617282;
            cursor: not-allowed;
        }

        /* School Members */

        .nx-profile-members-btn {
            background: #0D2942;
            color: #FFFFFF;
            border: 1px solid #0D2942;
        }

        .nx-profile-members-btn:hover {
            background: #163D5E;
            color: #FFFFFF;
            text-decoration: none;
        }

        /* Back Button */

        .nx-profile-back {
            background: #FFFFFF;
            color: #0D2942;
            border: 1px solid #0D2942;
        }

        .nx-profile-back:hover {
            background: #F0F4F8;
            color: #0D2942;
            text-decoration: none;
        }

        /* Accessibility */

        .nx-profile-edit:focus-visible,
        .nx-profile-back:focus-visible,
        .nx-profile-members-btn:focus-visible {
            outline: 3px solid #DF9000;
            outline-offset: 3px;
        }

        /* Notifications */

        .nx-profile-message {
            display: block;
            padding: 16px 20px;
            margin-bottom: 24px;
            border-radius: 8px;
            background: #FFF1F1;
            color: #B42318;
            border: 1px solid #EAB4B4;
            font-size: 15px;
        }

        .nx-profile-success {
            background: #E8F7EF;
            color: #146C43;
            border-color: #A3D9BA;
        }

        /* Responsive Design */

        @media (max-width: 768px) {

            .nx-profile-page {
                padding: 24px 14px 40px;
            }

            .nx-profile-header {
                align-items: flex-start;
                flex-direction: column;
                padding: 22px;
            }

            .nx-profile-identity {
                width: 100%;
                gap: 14px;
            }

            .nx-profile-icon {
                width: 58px;
                height: 58px;
                min-width: 58px;
                font-size: 25px;
            }

            .nx-profile-title h1 {
                font-size: 23px;
            }

            .nx-profile-title p {
                font-size: 14px;
            }

            .nx-profile-grid {
                grid-template-columns: 1fr;
                gap: 20px;
            }

            .nx-profile-card-header {
                padding: 17px 20px;
            }

            .nx-profile-card-header h2 {
                font-size: 19px;
            }

            .nx-profile-card-body {
                padding: 20px;
            }

            .nx-profile-value {
                font-size: 16px;
            }

            .nx-profile-actions {
                flex-direction: column;
                align-items: stretch;
            }

            .nx-profile-edit,
            .nx-profile-back,
            .nx-profile-members-btn {
                width: 100%;
            }
        }

    </style>

</asp:Content>


<asp:Content ID="Content2"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <section class="nx-profile-page">

        <div class="nx-profile-wrapper">

            <%-- BREADCRUMB --%>

            <nav class="nx-profile-breadcrumb"
                aria-label="Breadcrumb">

                <a href="~/Default.aspx"
                    runat="server">
                    Home
                </a>

                <span aria-hidden="true">/</span>

                <span>School</span>

                <span aria-hidden="true">/</span>

                <strong aria-current="page">
                    School Profile
                </strong>

            </nav>


            <%-- NOTIFICATION MESSAGE --%>

            <asp:Label ID="lblMessage"
                runat="server"
                CssClass="nx-profile-message"
                Visible="false"
                role="alert" />


            <%-- SCHOOL PROFILE PANEL --%>

            <asp:Panel ID="pnlProfile"
                runat="server"
                Visible="false">


                <%-- SCHOOL PROFILE HEADER --%>

                <div class="nx-profile-header">

                    <div class="nx-profile-identity">

                        <div class="nx-profile-icon">

                            <i class="fa-solid fa-school"
                                aria-hidden="true"></i>

                        </div>

                        <div class="nx-profile-title">

                            <h1>

                                <asp:Label ID="lblSchoolName"
                                    runat="server"
                                    Text="School Profile" />

                            </h1>

                            <p>

                                UDISE Code:

                                <asp:Label ID="lblUDISECode"
                                    runat="server"
                                    Text="—" />

                            </p>

                        </div>

                    </div>

                    <asp:Label ID="lblVerificationStatus"
                        runat="server"
                        CssClass="nx-profile-status"
                        Text="Status unavailable" />

                </div>


                <%-- SCHOOL INFORMATION --%>

                <div class="nx-profile-card">

                    <div class="nx-profile-card-header">

                        <i class="fa-solid fa-building-columns"
                            aria-hidden="true"></i>

                        <h2>School Information</h2>

                    </div>

                    <div class="nx-profile-card-body">

                        <div class="nx-profile-grid">

                            <div class="nx-profile-item">

                                <div class="nx-profile-label">
                                    School Type
                                </div>

                                <div class="nx-profile-value">

                                    <asp:Label ID="lblSchoolType"
                                        runat="server"
                                        Text="—" />

                                </div>

                            </div>


                            <div class="nx-profile-item">

                                <div class="nx-profile-label">
                                    Contact Number
                                </div>

                                <div class="nx-profile-value">

                                    <asp:Label ID="lblContactNumber"
                                        runat="server"
                                        Text="—" />

                                </div>

                            </div>


                            <div class="nx-profile-item">

                                <div class="nx-profile-label">
                                    Registration Date
                                </div>

                                <div class="nx-profile-value">

                                    <asp:Label ID="lblCreatedAt"
                                        runat="server"
                                        Text="—" />

                                </div>

                            </div>


                            <div class="nx-profile-item">

                                <div class="nx-profile-label">
                                    Last Updated
                                </div>

                                <div class="nx-profile-value">

                                    <asp:Label ID="lblUpdatedAt"
                                        runat="server"
                                        Text="—" />

                                </div>

                            </div>

                        </div>

                    </div>

                </div>


                <%-- ADDRESS DETAILS --%>

                <div class="nx-profile-card">

                    <div class="nx-profile-card-header">

                        <i class="fa-solid fa-location-dot"
                            aria-hidden="true"></i>

                        <h2>Address Details</h2>

                    </div>

                    <div class="nx-profile-card-body">

                        <div class="nx-profile-grid">


                            <div class="nx-profile-item nx-profile-full">

                                <div class="nx-profile-label">
                                    School Address
                                </div>

                                <div class="nx-profile-value nx-profile-address"><asp:Label
                                    ID="lblAddress"
                                    runat="server"
                                    Text="—" /></div>

                            </div>


                            <div class="nx-profile-item">

                                <div class="nx-profile-label">
                                    Village / City
                                </div>

                                <div class="nx-profile-value">

                                    <asp:Label ID="lblVillageOrCity"
                                        runat="server"
                                        Text="—" />

                                </div>

                            </div>


                            <div class="nx-profile-item">

                                <div class="nx-profile-label">
                                    Taluka
                                </div>

                                <div class="nx-profile-value">

                                    <asp:Label ID="lblTaluka"
                                        runat="server"
                                        Text="—" />

                                </div>

                            </div>


                            <div class="nx-profile-item">

                                <div class="nx-profile-label">
                                    District
                                </div>

                                <div class="nx-profile-value">

                                    <asp:Label ID="lblDistrict"
                                        runat="server"
                                        Text="—" />

                                </div>

                            </div>


                            <div class="nx-profile-item">

                                <div class="nx-profile-label">
                                    State
                                </div>

                                <div class="nx-profile-value">

                                    <asp:Label ID="lblState"
                                        runat="server"
                                        Text="—" />

                                </div>

                            </div>


                            <div class="nx-profile-item">

                                <div class="nx-profile-label">
                                    Pincode
                                </div>

                                <div class="nx-profile-value">

                                    <asp:Label ID="lblPincode"
                                        runat="server"
                                        Text="—" />

                                </div>

                            </div>

                        </div>

                    </div>

                </div>


                <%-- SCHOOL REPRESENTATIVE DETAILS --%>

                <div class="nx-profile-card">

                    <div class="nx-profile-card-header">

                        <i class="fa-solid fa-user-tie"
                            aria-hidden="true"></i>

                        <h2>School Representative</h2>

                    </div>

                    <div class="nx-profile-card-body">

                        <div class="nx-profile-grid">

                            <div class="nx-profile-item">

                                <div class="nx-profile-label">
                                    Representative Name
                                </div>

                                <div class="nx-profile-value">

                                    <asp:Label ID="lblRepresentativeName"
                                        runat="server"
                                        Text="—" />

                                </div>

                            </div>


                            <div class="nx-profile-item">

                                <div class="nx-profile-label">
                                    Designation
                                </div>

                                <div class="nx-profile-value">

                                    <asp:Label ID="lblDesignation"
                                        runat="server"
                                        Text="—" />

                                </div>

                            </div>


                            <div class="nx-profile-item">

                                <div class="nx-profile-label">
                                    Membership Type
                                </div>

                                <div class="nx-profile-value">

                                    <asp:Label ID="lblMembershipType"
                                        runat="server"
                                        Text="—" />

                                </div>

                            </div>


                            <div class="nx-profile-item">

                                <div class="nx-profile-label">
                                    Membership Joined Date
                                </div>

                                <div class="nx-profile-value">

                                    <asp:Label ID="lblJoinedAt"
                                        runat="server"
                                        Text="—" />

                                </div>

                            </div>

                        </div>

                    </div>

                </div>


                <%-- ACTION BUTTONS --%>

                <%-- =========================================
     SCHOOL PROFILE NAVIGATION
     ========================================= --%>

<div class="nx-profile-actions">

    <%-- BACK TO HOME --%>

    <a href="~/Default.aspx"
        runat="server"
        class="nx-profile-back">

        <i class="fa-solid fa-house"
            aria-hidden="true"></i>

        Back to Home

    </a>


    <%-- BACK TO MY SCHOOLS --%>

    <a href="~/Pages/School/MySchools.aspx"
        runat="server"
        class="nx-profile-back">

        <i class="fa-solid fa-arrow-left"
            aria-hidden="true"></i>

        Back to My Schools

    </a>


    <%-- DYNAMIC SCHOOL MEMBERS NAVIGATION --%>

    <asp:HyperLink
        ID="lnkSchoolMembers"
        runat="server"
        CssClass="nx-profile-members-btn"
        Visible="false"
        Text="School Members"
        ToolTip="View school members" />


    <%-- EDIT SCHOOL PROFILE --%>

    <asp:Button
        ID="btnEditProfile"
        runat="server"
        Text="Edit Profile"
        CssClass="nx-profile-edit"
        CausesValidation="false"
        Enabled="false"
        Visible="false"
        OnClick="btnEditProfile_Click" />

</div>

            </asp:Panel>

        </div>

    </section>

</asp:Content>