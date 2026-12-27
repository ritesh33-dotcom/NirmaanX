
<%@ Page Title="Login" Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Login.aspx.cs"
    Inherits="NirmaanX.Web.Pages.Account.Login" %>

<asp:Content ID="LoginContent"
    ContentPlaceHolderID="MainContent"
    runat="server">
    
    <link rel="stylesheet"
        href='<%= ResolveUrl("~/Content/CSS/login.css") %>' />

    <section class="nx-login-page">

        <div class="nx-login-container">

            <div class="nx-login-breadcrumb">
                <a href='<%= ResolveUrl("~/Default.aspx") %>'>
                    Home
                </a>
                <span>/</span>
                <span>Account</span>
                <span>/</span>
                <strong>Login</strong>
            </div>

            <div class="nx-login-card">

                <!-- Left Section -->
                <div class="nx-login-left">

                    <img
                        src='<%= ResolveUrl("~/Assets/Images/Banners/banner-01.jpg") %>'
                        alt="School infrastructure"
                        class="nx-login-image" />

                    <div class="nx-login-information">

                        <h2>Building Better Schools</h2>

                        <p>
                            Better school infrastructure
                            for brighter learning.
                        </p>

                        <ul>
                            <li>
                                <i class="fa-solid fa-circle-check"></i>
                                Report school infrastructure needs
                            </li>

                            <li>
                                <i class="fa-solid fa-circle-check"></i>
                                Track requirement progress
                            </li>

                            <li>
                                <i class="fa-solid fa-circle-check"></i>
                                Coordinate meaningful support
                            </li>

                            <li>
                                <i class="fa-solid fa-circle-check"></i>
                                Improve learning environments
                            </li>
                        </ul>

                    </div>
                </div>

                <!-- Right Section -->
                <div class="nx-login-right">

                    <div class="nx-login-icon">
                        <i class="fa-solid fa-shield-halved"></i>
                    </div>

                    <h1>Welcome to NirmaanX</h1>

                    <p class="nx-login-subtitle">
                        Sign in to access your account.
                    </p>

                    <asp:Label ID="lblMessage"
                        runat="server"
                        CssClass="nx-login-message"
                        role="alert"
                        Visible="false" />

                    <!-- Email -->
                    <div class="nx-login-group">

                        <asp:Label runat="server"
                            AssociatedControlID="txtEmail"
                            Text="Email Address" />

                        <div class="nx-login-input">

                            <i class="fa-regular fa-envelope"></i>

                            <asp:TextBox ID="txtEmail"
                                runat="server"
                                TextMode="Email"
                                MaxLength="150"
                                autocomplete="username"
                                placeholder="Enter your email"
                                CssClass="nx-login-control" />

                        </div>
                    </div>

                    <!-- Password -->
                    <div class="nx-login-group">

                        <asp:Label runat="server"
                            AssociatedControlID="txtPassword"
                            Text="Password" />

                        <div class="nx-login-input">

                            <i class="fa-solid fa-lock"></i>

                            <asp:TextBox ID="txtPassword"
                                runat="server"
                                ClientIDMode="Static"
                                TextMode="Password"
                                MaxLength="128"
                                autocomplete="current-password"
                                placeholder="Enter your password"
                                CssClass="nx-login-control" />

                            <button type="button"
                                id="nxTogglePassword"
                                class="nx-password-toggle"
                                aria-label="Show password"
                                aria-pressed="false">

                                <i class="fa-regular fa-eye"></i>

                            </button>

                        </div>
                    </div>

                    



    <asp:Button ID="btnLogin"
    runat="server"
    Text="Sign In"
    OnClick="btnLogin_Click"
    CssClass="nx-login-button" />


                    <div class="nx-login-security">

                        <i class="fa-solid fa-circle-info"></i>

                        Sign in using your registered email and password.

                    </div>

                    <div class="nx-login-bottom">

                        <p>Need help accessing your account?</p>

                        <a href='<%= ResolveUrl("~/Contact.aspx") %>'>
                            Contact Support
                        </a>

                    </div>

                </div>
            </div>
        </div>

    </section>

    <script>
(function () {
    const password =
        document.getElementById('txtPassword');

    const toggle =
        document.getElementById('nxTogglePassword');

    if (!(password instanceof HTMLInputElement)
        || !toggle) {
        return;
    }

    toggle.addEventListener('click', function () {

        const show = password.type === 'password';

        password.type = show ? 'text' : 'password';

        toggle.setAttribute(
            'aria-pressed', String(show));

        toggle.setAttribute(
            'aria-label',
            show ? 'Hide password' : 'Show password');

        const icon = toggle.querySelector('i');

        if (icon) {
            icon.className = show
                ? 'fa-regular fa-eye-slash'
                : 'fa-regular fa-eye';
        }
    });
})();
</script>

</asp:Content>
