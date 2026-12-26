<%@ Page Title="School Registration"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="SchoolRegistration.aspx.cs"
    Inherits="NirmaanX.Web.Pages.School.SchoolRegistration_aspx" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="HeadContent"
    runat="server">

    <style>

        /* =========================================
           SCHOOL REGISTRATION PAGE
           ========================================= */

        .nx-school-page {
            background: #FCFBF9;
            padding: 40px 20px 60px;
        }

        .nx-school-page * {
            box-sizing: border-box;
        }

        .nx-school-wrapper {
            max-width: 1050px;
            margin: 0 auto;
        }

        /* =========================================
           BREADCRUMB
           ========================================= */

        .nx-school-breadcrumb {
            display: flex;
            align-items: center;
            flex-wrap: wrap;
            gap: 10px;
            font-size: 14px;
            margin-bottom: 22px;
            color: #64748B;
        }

        .nx-school-breadcrumb a {
            color: #0D2942;
            text-decoration: none;
            font-weight: 600;
        }

        .nx-school-breadcrumb a:hover {
            text-decoration: underline;
        }

        /* =========================================
           REGISTRATION CARD
           ========================================= */

        .nx-school-card {
            background: #FFFFFF;
            border: 1px solid #D9DEE5;
            border-radius: 12px;
            overflow: hidden;
            box-shadow: 0 4px 18px rgba(13, 41, 66, 0.08);
        }

        .nx-school-header {
            background: #0D2942;
            padding: 30px 35px;
            border-bottom: 4px solid #DF9000;
        }

        .nx-school-header h1 {
            color: #FFFFFF;
            font-family: Georgia, serif;
            font-size: 30px;
            font-weight: 700;
            margin: 0 0 8px;
        }

        .nx-school-header p {
            color: #DCE6EF;
            font-size: 15px;
            line-height: 1.7;
            margin: 0;
        }

        .nx-school-body {
            padding: 35px;
        }

        /* =========================================
           INFORMATION NOTICE
           ========================================= */

        .nx-school-notice {
            background: #FFF8E8;
            border-left: 4px solid #DF9000;
            padding: 15px 18px;
            margin-bottom: 28px;
            border-radius: 5px;
            color: #654700;
            font-size: 14px;
            line-height: 1.7;
        }

        /* =========================================
           FORM SECTIONS
           ========================================= */

        .nx-school-section {
            margin-bottom: 32px;
        }

        .nx-school-section h2 {
            font-size: 21px;
            font-family: Georgia, serif;
            font-weight: 700;
            color: #0D2942;
            margin: 0 0 22px;
            padding-bottom: 12px;
            border-bottom: 1px solid #D9DEE5;
        }

        .nx-school-section h2 i {
            color: #996000;
            margin-right: 9px;
            font-size: 18px;
        }

        /* =========================================
           FORM GRID
           ========================================= */

        .nx-school-grid {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 22px 25px;
        }

        .nx-school-full {
            grid-column: 1 / -1;
        }

        .nx-school-group {
            display: flex;
            flex-direction: column;
            gap: 7px;
            min-width: 0;
        }

        .nx-school-group label {
            font-size: 14px;
            font-weight: 600;
            color: #17263A;
        }

        .nx-school-required {
            color: #B42318;
        }

        /* =========================================
           INPUT FIELDS
           ========================================= */

        .nx-school-input {
            width: 100%;
            max-width: none;
            min-height: 46px;
            padding: 11px 14px;
            border: 1px solid #AAB6C3;
            border-radius: 6px;
            background: #FFFFFF;
            color: #17263A;
            font-family: "Segoe UI", Arial, sans-serif;
            font-size: 15px;
            transition: border-color 0.2s,
                        box-shadow 0.2s;
        }

        .nx-school-input:focus {
            outline: 2px solid #0D2942;
            outline-offset: 2px;
            border-color: #0D2942;
            box-shadow: 0 0 0 4px rgba(13, 41, 66, 0.08);
        }

        .nx-school-input::placeholder {
            color: #64748B;
        }

        .nx-school-address {
            min-height: 100px;
            resize: vertical;
        }

        .nx-school-help {
            font-size: 12px;
            color: #586779;
        }

        /* =========================================
           ACTION BUTTONS
           ========================================= */

        .nx-school-actions {
            display: flex;
            align-items: center;
            justify-content: flex-end;
            flex-wrap: wrap;
            gap: 15px;
            border-top: 1px solid #D9DEE5;
            padding-top: 25px;
        }

        .nx-school-submit {
            background: #0D2942;
            color: #FFFFFF;
            border: 2px solid #0D2942;
            border-radius: 6px;
            padding: 13px 28px;
            font-size: 15px;
            font-weight: 600;
            cursor: pointer;
            transition: background 0.2s;
        }

        .nx-school-submit:hover:not(:disabled) {
            background: #173E60;
            border-color: #173E60;
        }

        .nx-school-submit:disabled {
            opacity: 0.7;
            cursor: not-allowed;
        }

        .nx-school-reset {
            background: #FFFFFF;
            color: #0D2942;
            border: 1px solid #0D2942;
            border-radius: 6px;
            padding: 13px 25px;
            font-size: 15px;
            font-weight: 600;
            cursor: pointer;
            transition: background 0.2s;
        }

        .nx-school-reset:hover {
            background: #F1F5F9;
        }

        /* =========================================
           BACK TO MY SCHOOLS BUTTON
           ========================================= */

        .nx-school-back {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 8px;
            padding: 13px 22px;
            background: #FFFFFF;
            color: #0D2942;
            border: 1px solid #0D2942;
            border-radius: 6px;
            font-size: 15px;
            font-weight: 600;
            text-decoration: none;
            transition: background 0.2s;
        }

        .nx-school-back:hover {
            background: #F1F5F9;
            color: #0D2942;
            text-decoration: none;
        }

        /* =========================================
           NOTIFICATION MESSAGES
           ========================================= */

        .nx-school-message {
            display: block;
            margin-bottom: 20px;
            padding: 14px;
            border-radius: 6px;
            font-size: 14px;
            color: #991B1B;
            background: #FEF2F2;
            border: 1px solid #FECACA;
        }

        .nx-school-success {
            color: #166534;
            background: #F0FDF4;
            border: 1px solid #BBF7D0;
        }

        /* =========================================
           ACCESSIBILITY
           ========================================= */

        .nx-school-submit:focus-visible,
        .nx-school-reset:focus-visible,
        .nx-school-back:focus-visible {
            outline: 3px solid #DF9000;
            outline-offset: 3px;
        }

        /* =========================================
           RESPONSIVE MOBILE DESIGN
           ========================================= */

        @media (max-width: 768px) {

            .nx-school-page {
                padding: 25px 12px 40px;
            }

            .nx-school-header {
                padding: 24px 20px;
            }

            .nx-school-header h1 {
                font-size: 25px;
            }

            .nx-school-body {
                padding: 22px 18px;
            }

            .nx-school-grid {
                grid-template-columns: 1fr;
                gap: 18px;
            }

            .nx-school-section h2 {
                font-size: 19px;
            }

            .nx-school-actions {
                flex-direction: column-reverse;
                align-items: stretch;
            }

            .nx-school-submit,
            .nx-school-reset,
            .nx-school-back {
                width: 100%;
            }
        }

    </style>

</asp:Content>


<asp:Content ID="Content2"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <section class="nx-school-page">

        <div class="nx-school-wrapper">


            <%-- =====================================
                 BREADCRUMB
                 ===================================== --%>

            <nav class="nx-school-breadcrumb"
                aria-label="Breadcrumb">

                <a href="~/Default.aspx"
                    runat="server">

                    Home

                </a>

                <span aria-hidden="true">/</span>

                <a href="~/Pages/School/MySchools.aspx"
                    runat="server">

                    My Schools

                </a>

                <span aria-hidden="true">/</span>

                <span aria-current="page">

                    School Registration

                </span>

            </nav>


            <%-- =====================================
                 REGISTRATION CARD
                 ===================================== --%>

            <div class="nx-school-card">


                <%-- PAGE HEADER --%>

                <div class="nx-school-header">

                    <h1>School Registration</h1>

                    <p>
                        Register your school to report infrastructure
                        needs and request support through NirmaanX.
                    </p>

                </div>


                <div class="nx-school-body">


                    <%-- IMPORTANT NOTICE --%>

                    <div class="nx-school-notice">

                        <strong>Important</strong>

                        <br />

                        Enter school details as per official records.
                        Registration is subject to verification.

                        <br />

                        Fields marked with

                        <span class="nx-school-required">*</span>

                        are mandatory.

                    </div>


                    <%-- NOTIFICATION MESSAGE --%>

                    <div aria-live="polite">

                        <asp:Label ID="lblMessage"
                            runat="server"
                            Visible="false"
                            CssClass="nx-school-message" />

                    </div>


                    <%-- =====================================
                         SCHOOL INFORMATION
                         ===================================== --%>

                    <div class="nx-school-section">

                        <h2>

                            <i class="fa-solid fa-school"
                                aria-hidden="true"></i>

                            School Information

                        </h2>

                        <div class="nx-school-grid">


                            <%-- UDISE CODE --%>

                            <div class="nx-school-group">

                                <asp:Label runat="server"
                                    AssociatedControlID="txtUDISECode">

                                    UDISE Code

                                    <span class="nx-school-required">
                                        *
                                    </span>

                                </asp:Label>

                                <asp:TextBox
                                    ID="txtUDISECode"
                                    runat="server"
                                    CssClass="nx-school-input"
                                    MaxLength="11"
                                    inputmode="numeric"
                                    pattern="[0-9]{11}"
                                    aria-required="true"
                                    placeholder="Enter 11-digit UDISE code" />

                                <span class="nx-school-help">

                                    Enter the official 11-digit school code.

                                </span>

                            </div>


                            <%-- SCHOOL TYPE --%>

                            <div class="nx-school-group">

                                <asp:Label runat="server"
                                    AssociatedControlID="txtSchoolType">

                                    School Type

                                    <span class="nx-school-required">
                                        *
                                    </span>

                                </asp:Label>

                                <asp:TextBox
                                    ID="txtSchoolType"
                                    runat="server"
                                    CssClass="nx-school-input"
                                    MaxLength="60"
                                    aria-required="true"
                                    placeholder="e.g. Government Primary School" />

                            </div>


                            <%-- SCHOOL NAME --%>

                            <div class="nx-school-group nx-school-full">

                                <asp:Label runat="server"
                                    AssociatedControlID="txtSchoolName">

                                    School Name

                                    <span class="nx-school-required">
                                        *
                                    </span>

                                </asp:Label>

                                <asp:TextBox
                                    ID="txtSchoolName"
                                    runat="server"
                                    CssClass="nx-school-input"
                                    MaxLength="200"
                                    aria-required="true"
                                    placeholder="Enter official school name" />

                            </div>

                        </div>

                    </div>


                    <%-- =====================================
                         ADDRESS DETAILS
                         ===================================== --%>

                    <div class="nx-school-section">

                        <h2>

                            <i class="fa-solid fa-location-dot"
                                aria-hidden="true"></i>

                            Address Details

                        </h2>

                        <div class="nx-school-grid">


                            <%-- SCHOOL ADDRESS --%>

                            <div class="nx-school-group nx-school-full">

                                <asp:Label runat="server"
                                    AssociatedControlID="txtAddress">

                                    School Address

                                    <span class="nx-school-required">
                                        *
                                    </span>

                                </asp:Label>

                                <asp:TextBox
                                    ID="txtAddress"
                                    runat="server"
                                    TextMode="MultiLine"
                                    Rows="3"
                                    CssClass="nx-school-input nx-school-address"
                                    aria-required="true"
                                    placeholder="Enter complete school address" />

                                <span class="nx-school-help">

                                    Maximum 300 characters.

                                </span>

                            </div>


                            <%-- VILLAGE OR CITY --%>

                            <div class="nx-school-group">

                                <asp:Label runat="server"
                                    AssociatedControlID="txtVillageOrCity"
                                    Text="Village / City" />

                                <asp:TextBox
                                    ID="txtVillageOrCity"
                                    runat="server"
                                    CssClass="nx-school-input"
                                    MaxLength="100"
                                    placeholder="Enter village or city" />

                            </div>


                            <%-- TALUKA --%>

                            <div class="nx-school-group">

                                <asp:Label runat="server"
                                    AssociatedControlID="txtTaluka">

                                    Taluka

                                    <span class="nx-school-required">
                                        *
                                    </span>

                                </asp:Label>

                                <asp:TextBox
                                    ID="txtTaluka"
                                    runat="server"
                                    CssClass="nx-school-input"
                                    MaxLength="100"
                                    aria-required="true"
                                    placeholder="Enter taluka" />

                            </div>


                            <%-- DISTRICT --%>

                            <div class="nx-school-group">

                                <asp:Label runat="server"
                                    AssociatedControlID="txtDistrict">

                                    District

                                    <span class="nx-school-required">
                                        *
                                    </span>

                                </asp:Label>

                                <asp:TextBox
                                    ID="txtDistrict"
                                    runat="server"
                                    CssClass="nx-school-input"
                                    MaxLength="100"
                                    aria-required="true"
                                    placeholder="Enter district" />

                            </div>


                            <%-- STATE --%>

                            <div class="nx-school-group">

                                <asp:Label runat="server"
                                    AssociatedControlID="txtState">

                                    State

                                    <span class="nx-school-required">
                                        *
                                    </span>

                                </asp:Label>

                                <asp:TextBox
                                    ID="txtState"
                                    runat="server"
                                    CssClass="nx-school-input"
                                    MaxLength="100"
                                    aria-required="true"
                                    placeholder="Enter state" />

                            </div>


                            <%-- PINCODE --%>

                            <div class="nx-school-group">

                                <asp:Label runat="server"
                                    AssociatedControlID="txtPincode"
                                    Text="Pincode" />

                                <asp:TextBox
                                    ID="txtPincode"
                                    runat="server"
                                    CssClass="nx-school-input"
                                    MaxLength="6"
                                    inputmode="numeric"
                                    pattern="[0-9]{6}"
                                    placeholder="Enter 6-digit pincode" />

                            </div>

                        </div>

                    </div>


                    <%-- =====================================
                         CONTACT AND REPRESENTATIVE DETAILS
                         ===================================== --%>

                    <div class="nx-school-section">

                        <h2>

                            <i class="fa-solid fa-address-card"
                                aria-hidden="true"></i>

                            Contact &amp; Representative Details

                        </h2>

                        <div class="nx-school-grid">


                            <%-- SCHOOL CONTACT NUMBER --%>

                            <div class="nx-school-group">

                                <asp:Label runat="server"
                                    AssociatedControlID="txtContactNumber"
                                    Text="School Contact Number" />

                                <asp:TextBox
                                    ID="txtContactNumber"
                                    runat="server"
                                    CssClass="nx-school-input"
                                    TextMode="Phone"
                                    MaxLength="15"
                                    inputmode="tel"
                                    placeholder="Enter contact number" />

                            </div>


                            <%-- REPRESENTATIVE DESIGNATION --%>

                            <div class="nx-school-group">

                                <asp:Label runat="server"
                                    AssociatedControlID="txtDesignation"
                                    Text="Your Designation" />

                                <asp:TextBox
                                    ID="txtDesignation"
                                    runat="server"
                                    CssClass="nx-school-input"
                                    MaxLength="100"
                                    placeholder="e.g. Headmaster or Teacher" />

                            </div>

                        </div>

                    </div>


                    <%-- =====================================
                         ACTION BUTTONS
                         ===================================== --%>

                    <div class="nx-school-actions">


                        <%-- BACK TO MY SCHOOLS --%>

                        <a href="~/Pages/School/MySchools.aspx"
                            runat="server"
                            class="nx-school-back">

                            <i class="fa-solid fa-arrow-left"
                                aria-hidden="true"></i>

                            Back to My Schools

                        </a>


                        <%-- CLEAR REGISTRATION FORM --%>

                        <button type="button"
                            class="nx-school-reset"
                            onclick="clearSchoolFields()">

                            Clear Form

                        </button>


                        <%-- REGISTER SCHOOL --%>

                        <asp:Button
                            ID="btnRegister"
                            runat="server"
                            Text="Register School"
                            CssClass="nx-school-submit"
                            Enabled="false" />

                    </div>

                </div>

            </div>

        </div>

    </section>


    <%-- =========================================
         CORRECTED JAVASCRIPT
         ========================================= --%>

    <script>

// =========================================
// CLEAR REGISTRATION FORM
// =========================================

function clearSchoolFields() {

    var fields = document.querySelectorAll(
        ".nx-school-page .nx-school-input"
    );

    // Clear registration input fields
    for (var i = 0; i < fields.length; i++) {

        var field = fields[i];

        // Verify actual HTML element type
        if (field instanceof HTMLInputElement ||
            field instanceof HTMLTextAreaElement) {

            field.value = "";
        }
    }

    // Return focus to the UDISE field
    var first = fields[0];

    if (first instanceof HTMLInputElement) {

        first.focus();
    }
}


// =========================================
// SCHOOL ADDRESS CHARACTER LIMIT
// =========================================

(function () {

    var address = document.querySelector(
        ".nx-school-page .nx-school-address"
    );

    // Verify textarea element before applying limit
    if (address instanceof HTMLTextAreaElement) {

        address.maxLength = 300;
    }

})();

</script>

</asp:Content>