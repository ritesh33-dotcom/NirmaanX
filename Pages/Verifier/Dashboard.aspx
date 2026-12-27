<%@ Page Title="Verifier Dashboard" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs"
    Inherits="NirmaanX.Web.Pages.Verifier.Dashboard" %>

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
 .nxsd .vd-search {display:flex;gap:10px;flex-wrap:wrap;align-items:center;margin:16px 0}
.nxsd .vd-search input[type=text],.nxsd .vd-search select {font:inherit;padding:10px;border:1px solid #97adbb;border-radius:8px;max-width:100%;background:white;color:#102c42}
.nxsd .vd-search input[type=text] {flex:1 1 240px;min-width:0;max-width:none}
.nxsd .vd-history {margin-top:20px}
.nxsd .sd-hero p {overflow-wrap:anywhere}
.nxsd .sd-notice {margin-bottom:20px}
.nxsd .vd-page {padding-top:15px;display:flex;flex-wrap:wrap;gap:10px;align-items:center}
.nxsd .vd-page input:disabled {opacity:.55}
</style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<section class="nxsd">
    <div class="sd-row sd-top">
        <nav aria-label="Breadcrumb"><a runat="server" href="~/Default.aspx">Home</a> / Verifier Dashboard</nav>
        <asp:Button ID="btnLogout" runat="server" Text="Log out" CssClass="sd-link"
            CausesValidation="false" OnClick="btnLogout_Click" />
    </div>
    <div role="alert"><asp:Label ID="lblMessage" runat="server" CssClass="sd-notice" Visible="false" /></div>
    <asp:Panel ID="pnlDashboard" runat="server" Visible="false">
        <header class="sd-row sd-hero">
            <div>
                <small>NIRMAANX / SCHOOL VERIFICATION</small>
                <h1>Verifier Dashboard</h1>
                <p>Signed in as <asp:Literal ID="litReviewer" runat="server" Mode="Encode" /> · Verifier</p>
            </div>
            <div class="sd-actions">
                <a href="#myReviews" class="sd-btn">My reviews</a>
                <a runat="server" href="~/Pages/School/SchoolApprovalQueue.aspx" class="sd-btn sd-gold">Open approval queue</a>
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
        <asp:Panel ID="pnlAlerts" runat="server" CssClass="sd-notice">
            <asp:Literal ID="litAlerts" runat="server" Mode="Encode" />
            <asp:HyperLink ID="lnkNext" runat="server" Text="Review oldest request" />
        </asp:Panel>
            <div class="sd-charts">
                <section class="sd-card">
                    <h2>Verification status</h2>
                    <p class="sd-muted">All schools in your queue, including reviewed schools</p>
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
                <h2>School requests</h2>
                <a href="~/Pages/Verifier/Dashboard.aspx" runat="server">Reset filters</a>
            </div>
            <asp:Panel ID="pnlSearch" runat="server" CssClass="vd-search" DefaultButton="btnSearch">
                <asp:TextBox ID="txtSearch" runat="server" MaxLength="100" aria-label="Find a school"
                    placeholder="School name, UDISE code or district" />
                <asp:DropDownList ID="ddlStatus" runat="server" aria-label="Verification status">
                    <asp:ListItem Text="Pending" Value="Pending" />
                    <asp:ListItem Text="All statuses" Value="All" />
                    <asp:ListItem Text="Approved" Value="Approved" />
                    <asp:ListItem Text="Changes requested" Value="Changes Requested" />
                    <asp:ListItem Text="Rejected" Value="Rejected" />
                </asp:DropDownList>
                <asp:Button ID="btnSearch" runat="server" CausesValidation="false" Text="Search"
                    OnClick="btnSearch_Click" CssClass="sd-btn sd-gold" />
            </asp:Panel>
            <p class="sd-muted" role="status"><asp:Literal ID="litResult" runat="server" Mode="Encode" /></p>
            <asp:Panel ID="pnlResults" runat="server" CssClass="sd-scroll" role="region" aria-label="School results" tabindex="0">
                <table>
                    <thead><tr><th>School / UDISE</th><th>District</th><th>Registered</th><th>Status</th><th>Action</th></tr></thead>
                    <tbody>
                        <asp:Repeater ID="rptRequests" runat="server" EnableViewState="false">
                            <ItemTemplate>
                                <tr>
                                    <td><strong><%#: Eval("Name") %></strong><br /><%#: Eval("Code") %></td>
                                    <td><%#: Eval("District") %></td>
                                    <td><%#: Eval("Registered") %></td>
                                    <td><span class='sd-tag <%# Eval("Css") %>'><%#: Eval("Status") %></span></td>
                                    <td><asp:HyperLink runat="server" NavigateUrl='<%# Eval("Url") %>' Text='<%# Eval("Action") %>' /></td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </asp:Panel>
            <div class="vd-page">
                <asp:Button ID="btnPrev" runat="server" Text="Previous" CssClass="sd-btn" CausesValidation="false" OnClick="btnPrev_Click" />
                <asp:Button ID="btnNext" runat="server" Text="Next" CssClass="sd-btn" CausesValidation="false" OnClick="btnNext_Click" />
            </div>
        </section>
        <section id="myReviews" class="sd-card vd-history">
            <h2>My recent reviews</h2>
            <p class="sd-muted"><asp:Literal ID="litHistory" runat="server" Mode="Encode" /></p>
            <asp:Panel ID="pnlHistory" runat="server" CssClass="sd-scroll" role="region" aria-label="My recent decisions" tabindex="0">
                <table>
                    <thead><tr><th>School</th><th>Previous status</th><th>Decision</th><th>Reviewed (IST)</th></tr></thead>
                    <tbody>
                        <asp:Repeater ID="rptHistory" runat="server" EnableViewState="false">
                            <ItemTemplate>
                                <tr>
                                    <td><a href='<%#: Eval("Url") %>'><%#: Eval("Name") %></a></td>
                                    <td><%#: Eval("Old") %></td><td><%#: Eval("New") %></td><td><%#: Eval("Date") %></td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </asp:Panel>
        </section>
    </asp:Panel>
</section>
</asp:Content>