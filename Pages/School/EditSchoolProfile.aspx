<%@ Page Title="Edit School Profile" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="EditSchoolProfile.aspx.cs" Inherits="NirmaanX.Web.Pages.School.EditSchoolProfile" %>
<asp:Content ID="Content1"
    ContentPlaceHolderID="HeadContent"
    runat="server">

    <style>
        .nx-edit-page {
            background: #FCFBF9;
            padding: 40px 20px 60px;
        }

        .nx-edit-page * {
            box-sizing: border-box;
        }

        .nx-edit-wrapper {
            max-width: 1050px;
            margin: 0 auto;
        }

        .nx-edit-breadcrumb {
            font-size: 14px;
            color: #64748B;
            margin-bottom: 22px;
        }

        .nx-edit-breadcrumb a {
            color: #0D2942;
            text-decoration: none;
        }

        .nx-edit-breadcrumb a:hover {
            text-decoration: underline;
        }

        .nx-edit-card {
            background: #FFFFFF;
            border: 1px solid #D9DEE5;
            border-radius: 12px;
            overflow: hidden;
            box-shadow: 0 4px 18px rgba(13,41,66,0.08);
        }

        .nx-edit-header {
            background: #0D2942;
            border-bottom: 4px solid #DF9000;
            padding: 30px 35px;
            display: flex;
            align-items: center;
            gap: 20px;
        }

        .nx-edit-icon {
            width: 65px;
            height: 65px;
            background: #FFFFFF;
            color: #0D2942;
            border-radius: 10px;
            font-size: 28px;
            display: flex;
            align-items: center;
            justify-content: center;
            flex-shrink: 0;
        }

        .nx-edit-header h1 {
            font-family: Georgia, serif;
            font-size: 29px;
            color: #FFFFFF;
            margin: 0 0 7px;
        }

        .nx-edit-header p {
            color: #DCE6EF;
            font-size: 15px;
            margin: 0;
            line-height: 1.6;
        }

        .nx-edit-body {
            padding: 35px;
        }

        .nx-edit-notice {
            background: #FFF8E8;
            color: #654700;
            border-left: 4px solid #DF9000;
            padding: 16px 18px;
            border-radius: 5px;
            font-size: 14px;
            line-height: 1.7;
            margin-bottom: 28px;
        }

        .nx-edit-notice i {
            margin-right: 6px;
        }

        .nx-edit-section {
            margin-bottom: 32px;
        }

        .nx-edit-section h2 {
            font-family: Georgia, serif;
            color: #0D2942;
            font-size: 21px;
            padding-bottom: 12px;
            border-bottom: 1px solid #D9DEE5;
            margin: 0 0 22px;
        }

        .nx-edit-section h2 i {
            color: #996000;
            font-size: 18px;
            margin-right: 9px;
        }

        .nx-edit-grid {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 22px 25px;
        }

        .nx-edit-full {
            grid-column: 1 / -1;
        }

        .nx-edit-group {
            display: flex;
            flex-direction: column;
            gap: 7px;
            min-width: 0;
        }

        .nx-edit-group label {
            font-size: 14px;
            font-weight: 600;
            color: #17263A;
        }

        .nx-edit-required {
            color: #B42318;
        }

        .nx-edit-input {
            width: 100%;
            min-height: 46px;
            padding: 11px 14px;
            background: #FFFFFF;
            border: 1px solid #AAB6C3;
            border-radius: 6px;
            color: #17263A;
            font-family: "Segoe UI", Arial, sans-serif;
            font-size: 15px;
            transition: border-color 0.2s,
                        box-shadow 0.2s;
        }

        .nx-edit-input:focus {
            border-color: #0D2942;
            outline: 2px solid #0D2942;
            outline-offset: 2px;
            box-shadow: 0 0 0 4px rgba(13,41,66,0.08);
        }

        .nx-edit-input::placeholder {
            color: #64748B;
        }

        .nx-edit-readonly {
            background: #F1F5F9;
            color: #475569;
            border-color: #CBD5E1;
            cursor: default;
        }

        .nx-edit-address {
            min-height: 105px;
            resize: vertical;
        }

        .nx-edit-help {
            color: #586779;
            font-size: 12px;
            line-height: 1.5;
        }

        .nx-edit-lock {
            color: #64748B;
            margin-left: 5px;
            font-size: 12px;
        }

        .nx-edit-actions {
            display: flex;
            justify-content: flex-end;
            align-items: center;
            flex-wrap: wrap;
            gap: 15px;
            border-top: 1px solid #D9DEE5;
            padding-top: 25px;
        }

        .nx-edit-save {
            padding: 13px 28px;
            background: #0D2942;
            color: #FFFFFF;
            border: 2px solid #0D2942;
            border-radius: 6px;
            font-size: 15px;
            font-weight: 600;
            cursor: pointer;
            transition: background 0.2s;
        }

        .nx-edit-save:hover:not(:disabled) {
            background: #173E60;
        }

        .nx-edit-cancel {
            padding: 13px 28px;
            background: #FFFFFF;
            color: #0D2942;
            border: 1px solid #0D2942;
            border-radius: 6px;
            font-weight: 600;
            font-size: 15px;
            cursor: pointer;
        }

        .nx-edit-cancel:hover:not(:disabled) {
            background: #F1F5F9;
        }

        .nx-edit-save:disabled,
        .nx-edit-cancel:disabled {
            opacity: 0.7;
            cursor: not-allowed;
        }

        .nx-edit-message {
            display: block;
            background: #FEF2F2;
            color: #991B1B;
            border: 1px solid #FECACA;
            border-radius: 6px;
            padding: 15px 18px;
            font-size: 14px;
            margin-bottom: 25px;
        }

        .nx-edit-success {
            background: #F0FDF4;
            border-color: #BBF7D0;
            color: #166534;
        }

        .nx-edit-warning {
            background: #FFF8E8;
            border-color: #F5D58B;
            color: #654700;
        }

        @media (max-width: 768px) {
            .nx-edit-page {
                padding: 25px 12px 40px;
            }

            .nx-edit-header {
                padding: 24px 20px;
                align-items: flex-start;
                flex-direction: column;
                gap: 15px;
            }

            .nx-edit-icon {
                width: 55px;
                height: 55px;
                font-size: 23px;
            }

            .nx-edit-header h1 {
                font-size: 25px;
            }

            .nx-edit-body {
                padding: 22px 18px;
            }

            .nx-edit-grid {
                grid-template-columns: 1fr;
                gap: 18px;
            }

            .nx-edit-section h2 {
                font-size: 19px;
            }

            .nx-edit-actions {
                flex-direction: column-reverse;
            }

            .nx-edit-save,
            .nx-edit-cancel {
                width: 100%;
            }
        }
    </style>

</asp:Content>

<asp:Content ID="Content2"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <section class="nx-edit-page">

        <div class="nx-edit-wrapper">

            <!-- Breadcrumb -->

            <nav class="nx-edit-breadcrumb"
                aria-label="Breadcrumb">

                <a href="~/Default.aspx" runat="server">
                    Home
                </a>

                &nbsp; / &nbsp;

                <asp:HyperLink ID="lnkProfile" runat="server" Text="School Profile" />

                &nbsp; / &nbsp;

                <span aria-current="page">
                    Edit School Profile
                </span>

            </nav>

            <!-- Main Card -->

            <div class="nx-edit-card">

                <div class="nx-edit-header">

                    <div class="nx-edit-icon">

                        <i class="fa-solid fa-pen-to-square"
                            aria-hidden="true"></i>

                    </div>

                    <div>

                        <h1>Edit School Profile</h1>

                        <p>
                            Update your school's information
                            and contact details.
                        </p>

                    </div>

                </div>

                <div class="nx-edit-body">

                    <!-- Notification Message -->

                    <div aria-live="polite">

                        <asp:Label ID="lblMessage"
                            runat="server"
                            CssClass="nx-edit-message"
                            Visible="false" />

                    </div>

                    <asp:Panel ID="pnlEditProfile"
                        runat="server">

                        <asp:Panel ID="pnlCorrection" runat="server" Visible="false" CssClass="nx-edit-notice">
                            <h2>Correction Required</h2>
                            <strong>Reviewer Remarks</strong>
                            <p style="white-space:pre-wrap;overflow-wrap:anywhere"><asp:Literal ID="litRemarks" runat="server" Mode="Encode" /></p>
                            Correct the requested details below. Resubmitting sends this school back to the verification queue as Pending.
                        </asp:Panel>

                        <!-- Important Notice -->

                        <div class="nx-edit-notice">

                            <i class="fa-solid fa-circle-info"
                                aria-hidden="true"></i>

                            <strong>Important:</strong>

                            Please ensure all updated information
                            matches your official school records.

                            <br />

                            UDISE code and verification status are read-only.

                            <br />

                            Fields marked with
                            <span class="nx-edit-required">*</span>
                            are mandatory.

                        </div>

                        <!-- School Identification -->

                        <div class="nx-edit-section">

                            <h2>

                                <i class="fa-solid fa-id-card"
                                    aria-hidden="true"></i>

                                School Identification

                            </h2>

                            <div class="nx-edit-grid">

                                <div class="nx-edit-group">

                                    <asp:Label runat="server"
                                        AssociatedControlID="txtUDISECode">

                                        UDISE Code

                                        <i class="fa-solid fa-lock nx-edit-lock"
                                            aria-hidden="true"></i>

                                    </asp:Label>

                                    <asp:TextBox ID="txtUDISECode"
                                        runat="server"
                                        ReadOnly="true"
                                        CssClass="nx-edit-input nx-edit-readonly"
                                        placeholder="UDISE Code" />

                                    <span class="nx-edit-help">
                                        Unique school identification code.
                                    </span>

                                </div>

                                <div class="nx-edit-group">

                                    <asp:Label runat="server"
                                        AssociatedControlID="txtVerificationStatus">

                                        Verification Status

                                        <i class="fa-solid fa-lock nx-edit-lock"
                                            aria-hidden="true"></i>

                                    </asp:Label>

                                    <asp:TextBox ID="txtVerificationStatus"
                                        runat="server"
                                        ReadOnly="true"
                                        CssClass="nx-edit-input nx-edit-readonly"
                                        placeholder="Verification status" />

                                    <span class="nx-edit-help">
                                        Managed by authorized reviewers.
                                    </span>

                                </div>

                            </div>

                        </div>

                        <!-- School Information -->

                        <div class="nx-edit-section">

                            <h2>

                                <i class="fa-solid fa-school"
                                    aria-hidden="true"></i>

                                School Information

                            </h2>

                            <div class="nx-edit-grid">

                                <div class="nx-edit-group">

                                    <asp:Label runat="server"
                                        AssociatedControlID="txtSchoolName">

                                        School Name

                                        <span class="nx-edit-required">
                                            *
                                        </span>

                                    </asp:Label>

                                    <asp:TextBox ID="txtSchoolName"
                                        runat="server"
                                        CssClass="nx-edit-input"
                                        MaxLength="200"
                                        aria-required="true"
                                        placeholder="Enter school name" />

                                </div>

                                <div class="nx-edit-group">

                                    <asp:Label runat="server"
                                        AssociatedControlID="txtSchoolType">

                                        School Type

                                        <span class="nx-edit-required">
                                            *
                                        </span>

                                    </asp:Label>

                                    <asp:TextBox ID="txtSchoolType"
                                        runat="server"
                                        CssClass="nx-edit-input"
                                        MaxLength="60"
                                        aria-required="true"
                                        placeholder="Enter school type" />

                                </div>

                            </div>

                        </div>

                        <!-- Address Details -->

                        <div class="nx-edit-section">

                            <h2>

                                <i class="fa-solid fa-location-dot"
                                    aria-hidden="true"></i>

                                Address Details

                            </h2>

                            <div class="nx-edit-grid">

                                <div class="nx-edit-group nx-edit-full">

                                    <asp:Label runat="server"
                                        AssociatedControlID="txtAddress">

                                        School Address

                                        <span class="nx-edit-required">
                                            *
                                        </span>

                                    </asp:Label>

                                    <asp:TextBox ID="txtAddress"
                                        runat="server"
                                        TextMode="MultiLine"
                                        Rows="3"
                                        CssClass="nx-edit-input nx-edit-address"
                                        aria-required="true"
                                        placeholder="Enter complete school address" />

                                    <span class="nx-edit-help">
                                        Maximum 300 characters.
                                    </span>

                                </div>

                                <div class="nx-edit-group">

                                    <asp:Label runat="server"
                                        AssociatedControlID="txtVillageOrCity"
                                        Text="Village / City" />

                                    <asp:TextBox ID="txtVillageOrCity"
                                        runat="server"
                                        CssClass="nx-edit-input"
                                        MaxLength="100"
                                        placeholder="Enter village or city" />

                                </div>

                                <div class="nx-edit-group">

                                    <asp:Label runat="server"
                                        AssociatedControlID="txtTaluka">

                                        Taluka

                                        <span class="nx-edit-required">
                                            *
                                        </span>

                                    </asp:Label>

                                    <asp:TextBox ID="txtTaluka"
                                        runat="server"
                                        CssClass="nx-edit-input"
                                        MaxLength="100"
                                        aria-required="true"
                                        placeholder="Enter taluka" />

                                </div>

                                <div class="nx-edit-group">

                                    <asp:Label runat="server"
                                        AssociatedControlID="txtDistrict">

                                        District

                                        <span class="nx-edit-required">
                                            *
                                        </span>

                                    </asp:Label>

                                    <asp:TextBox ID="txtDistrict"
                                        runat="server"
                                        CssClass="nx-edit-input"
                                        MaxLength="100"
                                        aria-required="true"
                                        placeholder="Enter district" />

                                </div>

                                <div class="nx-edit-group">

                                    <asp:Label runat="server"
                                        AssociatedControlID="txtState">

                                        State

                                        <span class="nx-edit-required">
                                            *
                                        </span>

                                    </asp:Label>

                                    <asp:TextBox ID="txtState"
                                        runat="server"
                                        CssClass="nx-edit-input"
                                        MaxLength="100"
                                        aria-required="true"
                                        placeholder="Enter state" />

                                </div>

                                <div class="nx-edit-group">

                                    <asp:Label runat="server"
                                        AssociatedControlID="txtPincode"
                                        Text="Pincode" />

                                    <asp:TextBox ID="txtPincode"
                                        runat="server"
                                        CssClass="nx-edit-input"
                                        MaxLength="6"
                                        inputmode="numeric"
                                        pattern="[0-9]{6}"
                                        placeholder="Enter 6-digit pincode" />

                                </div>

                            </div>

                        </div>

                        <!-- Contact Information -->

                        <div class="nx-edit-section">

                            <h2>

                                <i class="fa-solid fa-phone"
                                    aria-hidden="true"></i>

                                Contact Information

                            </h2>

                            <div class="nx-edit-grid">

                                <div class="nx-edit-group">

                                    <asp:Label runat="server"
                                        AssociatedControlID="txtContactNumber"
                                        Text="School Contact Number" />

                                    <asp:TextBox ID="txtContactNumber"
                                        runat="server"
                                        TextMode="Phone"
                                        CssClass="nx-edit-input"
                                        MaxLength="15"
                                        placeholder="Enter school contact number" />

                                    <span class="nx-edit-help">
                                        Enter a valid school contact number.
                                    </span>

                                </div>

                            </div>

                        </div>

                        <!-- Action Buttons -->

                        <div class="nx-edit-actions">

                            <asp:Button ID="btnCancel"
                                runat="server"
                                Text="Cancel"
                                CausesValidation="false"
                                CssClass="nx-edit-cancel"
                                OnClick="btnCancel_Click" />

                            <asp:Button ID="btnSaveChanges"
                                runat="server"
                                Text="Save Changes"
                                CssClass="nx-edit-save"
                                OnClick="btnSaveChanges_Click" CausesValidation="false" />

                        </div>

                    </asp:Panel>

                </div>

            </div>

        </div>

    </section>

    <script>
var editSchoolAddress = document.getElementById(
            '<%= txtAddress.ClientID %>'
        );

if (editSchoolAddress) {
    editSchoolAddress.setAttribute("maxlength", "300");
}
    </script>
</asp:Content>