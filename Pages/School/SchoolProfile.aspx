<%@ Page Title="School Profile" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SchoolProfile.aspx.cs" Inherits="NirmaanX.Web.Pages.School.SchoolProfile" %>
<asp:Content ID="Content1"
    ContentPlaceHolderID="HeadContent"
    runat="server">

    <style>
        .nx-profile-page {
            background: #FCFBF9;
            padding: 40px 20px 60px;
        }

        .nx-profile-page * {
            box-sizing: border-box;
        }

        .nx-profile-wrapper {
            max-width: 1100px;
            margin: 0 auto;
        }

        .nx-profile-breadcrumb {
            font-size: 14px;
            margin-bottom: 22px;
            color: #64748B;
        }

        .nx-profile-breadcrumb a {
            color: #0D2942;
            text-decoration: none;
        }

        .nx-profile-header {
            background: #0D2942;
            border-radius: 12px;
            border-bottom: 5px solid #DF9000;
            padding: 32px;
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 25px;
            flex-wrap: wrap;
            margin-bottom: 25px;
        }

        .nx-profile-identity {
            display: flex;
            align-items: center;
            gap: 22px;
            flex: 1;
            min-width: 0;
        }

        .nx-profile-icon {
            width: 80px;
            height: 80px;
            background: #FFFFFF;
            color: #0D2942;
            border-radius: 12px;
            display: flex;
            justify-content: center;
            align-items: center;
            font-size: 35px;
            flex-shrink: 0;
        }

        .nx-profile-title {
            min-width: 0;
        }

        .nx-profile-title h1 {
            color: #FFFFFF;
            font-family: Georgia, serif;
            font-size: 28px;
            margin: 0 0 10px;
            overflow-wrap: anywhere;
        }

        .nx-profile-title p {
            color: #DCE6EF;
            font-size: 15px;
            margin: 0;
        }

        .nx-profile-status {
            display: inline-block;
            padding: 8px 17px;
            border-radius: 20px;
            font-size: 14px;
            font-weight: 600;
            background: #E2E8F0;
            color: #334155;
        }

        .nx-status-pending {
            background: #FFF3CD;
            color: #795500;
        }

        .nx-status-approved {
            background: #DCFCE7;
            color: #166534;
        }

        .nx-status-rejected {
            background: #FEE2E2;
            color: #991B1B;
        }

        .nx-status-changes {
            background: #DBEAFE;
            color: #1E40AF;
        }

        .nx-profile-card {
            background: #FFFFFF;
            border: 1px solid #D9DEE5;
            border-radius: 10px;
            overflow: hidden;
            margin-bottom: 24px;
            box-shadow: 0 4px 14px rgba(13,41,66,0.06);
        }

        .nx-profile-card-header {
            background: #F5F7FA;
            padding: 19px 25px;
            border-bottom: 1px solid #D9DEE5;
            display: flex;
            align-items: center;
            gap: 12px;
        }

        .nx-profile-card-header h2 {
            font-family: Georgia, serif;
            color: #0D2942;
            font-size: 21px;
            margin: 0;
        }

        .nx-profile-card-header i {
            color: #996000;
            font-size: 19px;
        }

        .nx-profile-card-body {
            padding: 26px;
        }

        .nx-profile-grid {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 25px 35px;
            margin: 0;
        }

        .nx-profile-item {
            min-width: 0;
            padding-bottom: 15px;
            border-bottom: 1px solid #E8EDF2;
        }

        .nx-profile-full {
            grid-column: 1 / -1;
        }

        .nx-profile-label {
            color: #64748B;
            font-size: 14px;
            font-weight: 500;
            margin-bottom: 6px;
        }

        .nx-profile-value {
            color: #17263A;
            font-size: 16px;
            font-weight: 600;
            margin: 0;
            overflow-wrap: anywhere;
        }

        .nx-profile-actions {
            display: flex;
            justify-content: flex-end;
            gap: 15px;
            flex-wrap: wrap;
        }

        .nx-profile-edit {
            background: #0D2942;
            color: #FFFFFF;
            border: 2px solid #0D2942;
            border-radius: 6px;
            padding: 13px 28px;
            font-weight: 600;
            font-size: 15px;
            cursor: pointer;
        }

        .nx-profile-edit:hover:not(:disabled) {
            background: #173E60;
        }

        .nx-profile-edit:disabled {
            opacity: 0.7;
            cursor: not-allowed;
        }

        .nx-profile-back {
            padding: 13px 25px;
            background: #FFFFFF;
            color: #0D2942;
            border: 1px solid #0D2942;
            border-radius: 6px;
            text-decoration: none;
            font-size: 15px;
            font-weight: 600;
            text-align: center;
        }

        .nx-profile-back:hover {
            background: #F1F5F9;
        }

        .nx-profile-message {
            display: block;
            background: #FFF8E8;
            color: #654700;
            border-left: 4px solid #DF9000;
            padding: 16px 20px;
            border-radius: 5px;
            margin-bottom: 25px;
        }

        @media (max-width: 768px) {
            .nx-profile-page {
                padding: 25px 12px 40px;
            }

            .nx-profile-header {
                padding: 22px;
                flex-direction: column;
                align-items: flex-start;
            }

            .nx-profile-identity {
                flex-direction: column;
                align-items: flex-start;
            }

            .nx-profile-icon {
                width: 65px;
                height: 65px;
                font-size: 28px;
            }

            .nx-profile-title h1 {
                font-size: 23px;
            }

            .nx-profile-grid {
                grid-template-columns: 1fr;
                gap: 18px;
            }

            .nx-profile-card-header {
                padding: 16px;
            }

            .nx-profile-card-body {
                padding: 18px;
            }

            .nx-profile-actions {
                flex-direction: column-reverse;
            }

            .nx-profile-edit,
            .nx-profile-back {
                width: 100%;
            }
        }
        .nx-profile-page a.nx-profile-edit {display:inline-block;color:white;text-decoration:none;text-align:center}
        .nx-profile-page a:focus-visible {outline:3px solid #136bb3;outline-offset:4px}
        .nx-correction {border:1px solid #edcf8a;border-left:5px solid #d68b00;
            padding:22px;margin:22px 0;border-radius:10px;background:#fffaee;color:#483516}
        .nx-correction h2 {font:700 23px Georgia,serif;color:#553600;margin:0 0 10px}
        .nx-correction p {margin:8px 0 14px}
        .nx-correction .nx-review-text {white-space:pre-wrap;overflow-wrap:anywhere;
            background:white;border:1px solid #eedebc;padding:14px;border-radius:6px;color:#142d42}
        .nx-correction .nx-review-time {font-size:14px;color:#654700}
        .nx-profile-title {min-width:0;overflow-wrap:anywhere}
    </style>

</asp:Content>

<asp:Content ID="Content2"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <section class="nx-profile-page">

        <div class="nx-profile-wrapper">

            <!-- Breadcrumb -->

            <nav class="nx-profile-breadcrumb"
                aria-label="Breadcrumb">

                <a href="~/Default.aspx" runat="server">
                    Home
                </a>

                &nbsp; / &nbsp;

                <span aria-current="page">
                    School Profile
                </span>

            </nav>

            <!-- Notification Message -->

            <div aria-live="polite">

                <asp:Label ID="lblMessage"
                    runat="server"
                    CssClass="nx-profile-message"
                    Visible="false" />

            </div>

            <asp:Panel ID="pnlProfile" runat="server" Visible="false" EnableViewState="false">

                <!-- School Header -->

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

                <asp:Panel ID="pnlCorrection" runat="server" Visible="false" CssClass="nx-correction">
                    <h2>Correction Required</h2>
                    <asp:Literal ID="litNotice" runat="server" Mode="Encode" />
                    <asp:Panel ID="pnlRemarks" runat="server" Visible="false">
                        <p class="nx-review-time">Reviewed on <asp:Literal ID="litReviewDate" runat="server" Mode="Encode" /></p>
                        <strong>Reviewer Remarks</strong>
                        <p class="nx-review-text"><asp:Literal ID="litRemarks" runat="server" Mode="Encode" /></p>
                        <asp:HyperLink ID="lnkCorrection" runat="server" CssClass="nx-profile-edit"
                            Text="Edit &amp; Resubmit" />
                    </asp:Panel>
                </asp:Panel>

                <!-- Basic Information -->

                <div class="nx-profile-card">

                    <div class="nx-profile-card-header">

                        <i class="fa-solid fa-building-columns"
                            aria-hidden="true"></i>

                        <h2>School Information</h2>

                    </div>

                    <div class="nx-profile-card-body">

                        <div class="nx-profile-grid">

                            <div class="nx-profile-item">

                                <div class="nx-profile-label">School Type</div>

                                <div class="nx-profile-value">
                                    <asp:Label ID="lblSchoolType"
                                        runat="server"
                                        Text="—" />
                                </div>

                            </div>

                            <div class="nx-profile-item">

                                <div class="nx-profile-label">Contact Number</div>

                                <div class="nx-profile-value">
                                    <asp:Label ID="lblContactNumber"
                                        runat="server"
                                        Text="—" />
                                </div>

                            </div>

                            <div class="nx-profile-item">

                                <div class="nx-profile-label">Registration Date</div>

                                <div class="nx-profile-value">
                                    <asp:Label ID="lblCreatedAt"
                                        runat="server"
                                        Text="—" />
                                </div>

                            </div>

                            <div class="nx-profile-item">

                                <div class="nx-profile-label">Last Updated</div>

                                <div class="nx-profile-value">
                                    <asp:Label ID="lblUpdatedAt"
                                        runat="server"
                                        Text="—" />
                                </div>

                            </div>

                        </div>

                    </div>

                </div>

                <!-- Address Information -->

                <div class="nx-profile-card">

                    <div class="nx-profile-card-header">

                        <i class="fa-solid fa-location-dot"
                            aria-hidden="true"></i>

                        <h2>Address Details</h2>

                    </div>

                    <div class="nx-profile-card-body">

                        <div class="nx-profile-grid">

                            <div class="nx-profile-item nx-profile-full">

                                <div class="nx-profile-label">School Address</div>

                                <div class="nx-profile-value">
                                    <asp:Label ID="lblAddress"
                                        runat="server"
                                        Text="—" />
                                </div>

                            </div>

                            <div class="nx-profile-item">

                                <div class="nx-profile-label">Village / City</div>

                                <div class="nx-profile-value">
                                    <asp:Label ID="lblVillageOrCity"
                                        runat="server"
                                        Text="—" />
                                </div>

                            </div>

                            <div class="nx-profile-item">

                                <div class="nx-profile-label">Taluka</div>

                                <div class="nx-profile-value">
                                    <asp:Label ID="lblTaluka"
                                        runat="server"
                                        Text="—" />
                                </div>

                            </div>

                            <div class="nx-profile-item">

                                <div class="nx-profile-label">District</div>

                                <div class="nx-profile-value">
                                    <asp:Label ID="lblDistrict"
                                        runat="server"
                                        Text="—" />
                                </div>

                            </div>

                            <div class="nx-profile-item">

                                <div class="nx-profile-label">State</div>

                                <div class="nx-profile-value">
                                    <asp:Label ID="lblState"
                                        runat="server"
                                        Text="—" />
                                </div>

                            </div>

                            <div class="nx-profile-item">

                                <div class="nx-profile-label">Pincode</div>

                                <div class="nx-profile-value">
                                    <asp:Label ID="lblPincode"
                                        runat="server"
                                        Text="—" />
                                </div>

                            </div>

                        </div>

                    </div>

                </div>

                <!-- Representative Details -->

                <div class="nx-profile-card">

                    <div class="nx-profile-card-header">

                        <i class="fa-solid fa-user-tie"
                            aria-hidden="true"></i>

                        <h2>School Representative</h2>

                    </div>

                    <div class="nx-profile-card-body">

                        <div class="nx-profile-grid">

                            <div class="nx-profile-item">

                                <div class="nx-profile-label">Representative Name</div>

                                <div class="nx-profile-value">
                                    <asp:Label ID="lblRepresentativeName"
                                        runat="server"
                                        Text="—" />
                                </div>

                            </div>

                            <div class="nx-profile-item">

                                <div class="nx-profile-label">Designation</div>

                                <div class="nx-profile-value">
                                    <asp:Label ID="lblDesignation"
                                        runat="server"
                                        Text="—" />
                                </div>

                            </div>

                            <div class="nx-profile-item">

                                <div class="nx-profile-label">Membership Type</div>

                                <div class="nx-profile-value">
                                    <asp:Label ID="lblMembershipType"
                                        runat="server"
                                        Text="—" />
                                </div>

                            </div>

                            <div class="nx-profile-item">

                                <div class="nx-profile-label">Member Since</div>

                                <div class="nx-profile-value">
                                    <asp:Label ID="lblJoinedAt"
                                        runat="server"
                                        Text="—" />
                                </div>

                            </div>

                        </div>

                    </div>

                </div>

                <div class="nx-profile-actions">
                    <a href="~/Pages/School/MySchools.aspx" runat="server" class="nx-profile-back">Back to My Schools</a>
                    <asp:HyperLink ID="lnkMembers" runat="server" CssClass="nx-profile-back" Text="School Members" />
                    <asp:HyperLink ID="lnkApprovalHistory" runat="server"
                        CssClass="nx-profile-edit" Text="View Approval History"
                        Visible="false" EnableViewState="false" />
                    <asp:HyperLink ID="lnkEdit" runat="server" CssClass="nx-profile-edit" Text="Edit Profile" Visible="false" />
                </div>
            </asp:Panel>
        </div>
    </section>
</asp:Content>