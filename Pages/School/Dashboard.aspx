<%@ Page Title="School Dashboard" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs"
    Inherits="NirmaanX.Web.Pages.School.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<style>
.nxsd {max-width:1300px;margin:28px auto 55px;padding:0 18px;color:#102c42;font:16px/1.55 "Segoe UI",sans-serif}
.nxsd * {box-sizing:border-box}
.nxsd h1,.nxsd h2,.nxsd p {margin:0}
.nxsd h1,.nxsd h2 {font:700 23px/1.25 Georgia,serif;color:#102c42}
.nxsd a {color:#11557c;text-underline-offset:3px;font-weight:600}
.nxsd :focus-visible {outline:3px solid #e19c12;outline-offset:4px}
.nxsd .sd-row,.nxsd .sd-actions {display:flex;align-items:center;gap:14px;flex-wrap:wrap}
.nxsd .sd-row {justify-content:space-between}
.nxsd .sd-hero {padding:30px;background:#0e2a40;border-radius:16px;border-bottom:4px solid #eeaf32;color:white}
.nxsd .sd-hero h1 {color:white;font-size:clamp(25px,3vw,36px);margin:6px 0}
.nxsd .sd-hero small {color:#ffcf72;letter-spacing:1.4px;font-weight:700;font-size:12px}
.nxsd .sd-hero p {color:#d8e5ef}
.nxsd .sd-btn {display:inline-block;padding:11px 17px;border-radius:8px;border:1px solid #d6e1e9;color:#102c42;background:white;text-decoration:none;font-weight:700}
.nxsd .sd-gold {background:#ffbf47;border-color:#ffbf47}
.nxsd .sd-link {color:#11557c;border:0;background:transparent;text-decoration:underline;cursor:pointer;padding:5px;font-weight:600}
.nxsd .sd-top {margin-bottom:16px;font-size:15px}
.nxsd .sd-card,.nxsd .sd-stat {background:white;border:1px solid #dce4e9;border-radius:14px;padding:22px;min-width:0;box-shadow:0 4px 16px #0e2a4009}
.nxsd .sd-stats,.nxsd .sd-charts {display:grid;gap:14px;margin:20px 0}
.nxsd .sd-stats {grid-template-columns:repeat(5,minmax(0,1fr))}
.nxsd .sd-stat {border-top:4px solid #102c42;padding:16px;color:#465e70;font-size:14px;font-weight:600}
.nxsd .sd-stat:nth-child(2) {border-top-color:#198456}
.nxsd .sd-stat:nth-child(3) {border-top-color:#e3a122}
.nxsd .sd-stat:nth-child(4) {border-top-color:#396db4}
.nxsd .sd-stat:nth-child(5) {border-top-color:#bd4051}
.nxsd .sd-stat b {display:block;color:#102c42;font-size:32px;line-height:1.3;margin-top:6px}
.nxsd .sd-charts {grid-template-columns:1fr 1.2fr}
.nxsd .sd-chartbody {display:flex;align-items:center;justify-content:space-around;gap:18px;flex-wrap:wrap;min-height:210px}
.nxsd .sd-ring {width:156px;height:156px;border-radius:50%;background:#e7edf1;display:grid;place-items:center}
.nxsd .sd-ring div {width:114px;height:114px;border-radius:50%;background:white;display:grid;align-content:center;text-align:center;font-size:14px}
.nxsd .sd-ring b {font-size:29px}
.nxsd .sd-legend {list-style:none;padding:0;margin:0;min-width:175px;font-size:14px}
.nxsd .sd-legend li {display:flex;gap:8px;align-items:center;margin:9px 0}
.nxsd .sd-legend .sd-dot {display:inline-block;width:11px;height:11px;border-radius:50%}
.nxsd .sd-legend b {margin-left:auto}
.nxsd .sd-bars {display:flex;gap:10px;align-items:flex-end;margin:18px 0 0;height:177px}
.nxsd .sd-column {flex:1;min-width:0;text-align:center;font-size:13px}
.nxsd .sd-bar {background:#236387;max-width:48px;margin:5px auto;border-radius:5px 5px 0 0}
.nxsd .sd-column:last-child .sd-bar {background:#d89311}
.nxsd .sd-notice {display:block;background:#fff5dc;border-left:4px solid #da9613;color:#644608;padding:14px 18px;border-radius:8px;margin:16px 0}
.nxsd .sd-muted {color:#506779;font-size:14px;margin-top:6px}
.nxsd .sd-scroll {overflow-x:auto;margin-top:15px}
.nxsd table {border-collapse:collapse;width:100%;min-width:730px;font-size:15px}
.nxsd th,.nxsd td {padding:14px 10px;text-align:left;border-bottom:1px solid #e3e9ee}
.nxsd th {background:#f1f5f8;color:#364e60;font-size:14px}
.nxsd td:first-child {overflow-wrap:anywhere;max-width:300px}
.nxsd .sd-tag {display:inline-block;padding:4px 10px;border-radius:16px;font-size:13px;font-weight:600;background:#eef1f4}
.nxsd .pending {color:#744c00;background:#fff1c9}
.nxsd .approved {color:#146137;background:#e5f6eb}
.nxsd .rejected {color:#962637;background:#ffeaec}
.nxsd .changes {color:#174e92;background:#e4efff}
@media(max-width:950px){
 .nxsd .sd-charts {grid-template-columns:1fr}
 .nxsd .sd-stats {grid-template-columns:repeat(3,minmax(0,1fr))}
}
@media(max-width:560px){
 .nxsd {padding:0 10px}
 .nxsd .sd-hero,.nxsd .sd-card {padding:17px}
 .nxsd .sd-stats {grid-template-columns:repeat(2,minmax(0,1fr));gap:10px}
 .nxsd .sd-stat:first-child {grid-column:1/-1}
 .nxsd .sd-stat {padding:12px}
 .nxsd .sd-bars {gap:4px}
 .nxsd .sd-column {font-size:11px}
 .nxsd .sd-actions {gap:8px}
 .nxsd .sd-btn {font-size:14px;padding:10px 12px}
}
</style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<section class="nxsd">
    <div class="sd-row sd-top">
        <nav aria-label="Breadcrumb">
            <a runat="server" href="~/Default.aspx">Home</a> / School Dashboard
        </nav>
        <asp:Button ID="btnLogout" runat="server" Text="Log out" CssClass="sd-link"
            CausesValidation="false" OnClick="btnLogout_Click" />
    </div>
    <div role="alert">
        <asp:Label ID="lblMessage" runat="server" CssClass="sd-notice" Visible="false" />
    </div>
    <asp:Panel ID="pnlDashboard" runat="server" Visible="false" EnableViewState="false">
        <header class="sd-row sd-hero">
            <div>
                <small>SCHOOL REPRESENTATIVE</small>
                <h1>School Dashboard</h1>
                <p>Track registrations and manage your school teams.</p>
            </div>
            <div class="sd-actions">
                <a class="sd-btn" runat="server" href="~/Pages/School/MySchools.aspx">My Schools</a>
                <a class="sd-btn sd-gold" runat="server" href="~/Pages/School/SchoolRegistration.aspx">+ Register School</a>
            </div>
        </header>
        <div class="sd-stats">
            <div class="sd-stat">Total Schools<b><asp:Literal ID="litTotal" runat="server" /></b></div>
            <asp:Repeater ID="rptStats" runat="server">
                <ItemTemplate>
                    <div class="sd-stat">
                        <%#: Eval("Name") %><b><%#: Eval("Count") %></b>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
        <asp:Panel ID="pnlAlerts" runat="server" CssClass="sd-notice" Visible="false">
            <strong>Registration updates</strong>
            <p><asp:Literal ID="litAlerts" runat="server" Mode="Encode" /></p>
            <a runat="server" href="~/Pages/School/MySchools.aspx">Check school status</a>
        </asp:Panel>
        <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="sd-card">
            <h2>No schools linked yet</h2>
            <p>Register a school or ask its primary representative to add you as a member.</p>
        </asp:Panel>
        <asp:Panel ID="pnlRecords" runat="server" Visible="false">
            <div class="sd-charts">
                <section class="sd-card">
                    <h2>Verification status</h2>
                    <p class="sd-muted">Schools where you have an active membership</p>
                    <div class="sd-chartbody">
                        <div ID="statusRing" runat="server" class="sd-ring" aria-hidden="true">
                            <div><b><asp:Literal ID="litRate" runat="server" /></b>Approved</div>
                        </div>
                        <ul class="sd-legend">
                            <asp:Repeater ID="rptLegend" runat="server">
                                <ItemTemplate>
                                    <li><asp:Label runat="server" CssClass="sd-dot" BackColor='<%# System.Drawing.ColorTranslator.FromHtml((string)Eval("Color")) %>' />
                                        <%#: Eval("Name") %><b><%#: Eval("Count") %></b></li>
                                </ItemTemplate>
                            </asp:Repeater>
                        </ul>
                    </div>
                </section>
                <section class="sd-card">
                    <h2>School registrations</h2>
                    <p class="sd-muted">Last six months, including this month · IST</p>
                    <div class="sd-bars">
                        <asp:Repeater ID="rptMonths" runat="server">
                            <ItemTemplate>
                                <div class="sd-column" title='<%#: Eval("FullMonth") %>'>
                                    <b><%#: Eval("Count") %></b>
                                    <asp:Panel runat="server" CssClass="sd-bar" Height='<%# System.Web.UI.WebControls.Unit.Pixel((int)Eval("Height")) %>' />
                                    <%#: Eval("Month") %>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </section>
            </div>
            <section class="sd-card">
                <div class="sd-row">
                    <h2>Recent registrations</h2>
                    <a runat="server" href="~/Pages/School/MySchools.aspx">View all schools</a>
                </div>
                <p class="sd-muted">Five most recent schools · Members shows active memberships.</p>
                <div class="sd-scroll" tabindex="0" role="region" aria-label="Recent school registrations">
                    <table>
                        <thead><tr>
                            <th scope="col">School / UDISE</th><th scope="col">District</th>
                            <th scope="col">Registered</th><th scope="col">Status</th>
                            <th scope="col">Members</th><th scope="col">Profile</th>
                        </tr></thead>
                        <tbody>
                            <asp:Repeater ID="rptRecent" runat="server">
                                <ItemTemplate>
                                    <tr>
                                        <td><strong><%#: Eval("Name") %></strong><br /><%#: Eval("Code") %></td>
                                        <td><%#: Eval("District") %></td>
                                        <td><%#: Eval("Registered") %></td>
                                        <td><span class='sd-tag <%# Eval("Css") %>'><%#: Eval("Status") %></span></td>
                                        <td><asp:HyperLink runat="server" NavigateUrl='<%# Eval("MembersUrl") %>'
                                            Text='<%# Eval("Members") %>' /></td>
                                        <td><asp:HyperLink runat="server" NavigateUrl='<%# Eval("ProfileUrl") %>'
                                            Text="View profile" /></td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                </div>
            </section>
        </asp:Panel>
    </asp:Panel>
</section>
</asp:Content>