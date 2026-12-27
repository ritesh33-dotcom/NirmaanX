<%@ Page Title="School Approval History" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="SchoolApprovalHistory.aspx.cs"
    Inherits="NirmaanX.Web.Pages.School.SchoolApprovalHistory" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .nx-history {
            background:#fcfbf9; color:#102d46; padding:34px 20px 60px;
            font:16px/1.55 "Segoe UI",Arial,sans-serif;
        }
        .nx-history * {box-sizing:border-box}
        .nx-history h1,.nx-history h2,.nx-history h3,.nx-history p {margin:0}
        .nx-history h1,.nx-history h2 {font-family:Georgia,serif;font-weight:700}
        .nx-history a {color:#144c75;text-underline-offset:4px}
        .nx-history a:focus-visible {outline:3px solid #df9000;outline-offset:4px}
        .nh-wrap {max-width:1100px;margin:0 auto}
        .nh-nav,.nh-heading,.nh-school,.nh-event-head,.nh-section-heading {
            display:flex;align-items:center;justify-content:space-between;gap:14px;flex-wrap:wrap;
        }
        .nh-nav {font-size:14px;margin-bottom:20px}
        .nh-nav span {color:#526378}
        .nh-nav a {font-weight:600}
        .nh-heading {
            background:#0d2942;color:white;border-radius:14px;
            padding:32px 36px;border-bottom:5px solid #df9000;
        }
        .nh-heading h1 {font-size:34px;line-height:1.2;color:white;margin:6px 0 10px}
        .nh-heading p {color:#e3edf6}
        .nh-heading .nh-eyebrow {
            font-size:12px;letter-spacing:1.6px;text-transform:uppercase;
            color:#ffcf72;font-weight:700;
        }
        .nh-heading .nh-back {
            background:#ffc453;color:#0d2942;display:inline-block;padding:11px 18px;
            border-radius:7px;font-weight:700;text-decoration:none;text-align:center;
        }
        .nh-heading .nh-back:hover {background:#ffda8c}
        .nh-card,.nh-message {
            margin-top:22px;background:white;border:1px solid #dde4e9;border-radius:12px;
            box-shadow:0 4px 14px rgba(13,41,66,.04);padding:26px 30px;
        }
        .nh-message {background:#fff7e5;border-color:#ecd29b;color:#624300}
        .nh-school h2,.nh-section-heading h2 {font-size:24px;line-height:1.3;color:#0d2942}
        .nh-school h2,.nh-event h3,.nh-note,.nh-message {overflow-wrap:anywhere}
        .nh-school p,.nh-section-heading p,.nh-date,.nh-transition {color:#526378;font-size:14px}
        .nh-school p,.nh-section-heading p {margin-top:5px}
        .nh-current {display:flex;align-items:center;gap:10px;flex-wrap:wrap;font-size:14px}
        .nh-badge {
            display:inline-block;padding:5px 13px;border-radius:20px;font-size:14px;
            font-weight:700;background:#eaf0f5;color:#31485d;line-height:1.5;
        }
        .nh-badge[data-status="Pending"] {background:#fff0c3;color:#775000}
        .nh-badge[data-status="Approved"] {background:#dff5e9;color:#12613f}
        .nh-badge[data-status="Rejected"] {background:#ffe5e7;color:#982837}
        .nh-badge[data-status="ChangesRequested"] {background:#dfebff;color:#214c94}
        .nh-stats {
            display:grid;grid-template-columns:repeat(3,minmax(0,1fr));
            border-top:1px solid #e2e8ee;margin-top:22px;padding-top:20px;
        }
        .nh-stat {padding:0 22px;border-left:1px solid #e2e8ee}
        .nh-stat:first-child {padding-left:0;border:0}
        .nh-stat span {display:block;color:#526378;font-size:14px}
        .nh-stat strong {display:block;margin-top:4px;font-size:20px}
        .nh-section-heading {border-bottom:1px solid #e2e8ee;padding-bottom:18px}
        .nh-zone {color:#526378;font-size:13px;font-weight:600}
        .nh-list {list-style:none;padding:0;margin:24px 0 0}
        .nh-event {position:relative;padding:0 0 26px 48px;min-width:0}
        .nh-event:last-child {padding-bottom:0}
        .nh-event:not(:last-child)::before {
            content:"";position:absolute;left:15px;top:25px;bottom:-12px;
            width:2px;background:#d5dfe8;
        }
        .nh-marker {
            position:absolute;left:0;top:0;display:flex;align-items:center;justify-content:center;
            width:32px;height:32px;border-radius:50%;background:#eaf0f5;color:#31485d;
        }
        .nh-marker::after {content:"";display:block;width:12px;height:12px;border-radius:50%;background:currentColor}
        .nh-event[data-kind="Registered"] .nh-marker {background:#ffefbd;color:#926100}
        .nh-event[data-kind="Approved"] .nh-marker {background:#dff5e9;color:#168356}
        .nh-event[data-kind="Rejected"] .nh-marker {background:#ffe5e7;color:#b73146}
        .nh-event[data-kind="ChangesRequested"] .nh-marker {background:#fff0db;color:#b45906}
        .nh-event[data-kind="Resubmitted"] .nh-marker {background:#dfebff;color:#285eb1}
        .nh-event-head {min-height:32px;gap:5px 14px}
        .nh-event h3 {font-size:18px;line-height:1.4;color:#0d2942;font-weight:700}
        .nh-transition {margin-top:6px;display:flex;gap:8px;align-items:center;flex-wrap:wrap}
        .nh-note {background:#f6f8fb;border-left:3px solid #bfcedc;border-radius:4px;
            padding:12px 16px;margin-top:12px;color:#243d54}
        .nh-note strong {display:block;color:#465f74;font-size:13px;margin-bottom:4px}
        .nh-note p {white-space:pre-wrap}
        .nh-empty {padding:26px 0 6px;text-align:center;color:#526378}
        .nh-empty h3 {font-size:18px;color:#0d2942;margin-bottom:6px}
        @media(max-width:700px) {
            .nx-history {padding:22px 12px 40px;font-size:15px}
            .nh-card,.nh-message,.nh-heading {padding:19px 16px}
            .nh-heading h1 {font-size:27px}
            .nh-heading .nh-back {width:100%}
            .nh-stats {grid-template-columns:1fr;gap:12px}
            .nh-stat,.nh-stat:first-child {display:flex;align-items:center;justify-content:space-between;
                padding:0;border:0;gap:14px}
            .nh-stat strong {font-size:16px;margin:0;text-align:right}
            .nh-event {padding-left:40px}
            .nh-event-head {flex-direction:column;align-items:flex-start}
            .nh-note {padding:10px}
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <section class="nx-history" aria-labelledby="nh-title">
        <div class="nh-wrap">
            <nav class="nh-nav" aria-label="Breadcrumb">
                <div>
                    <a href="~/Default.aspx" runat="server">Home</a>
                    <span aria-hidden="true"> / </span>
                    <span aria-current="page">School Approval History</span>
                </div>
            </nav>

            <header class="nh-heading">
                <div>
                    <p class="nh-eyebrow">NirmaanX / School verification</p>
                    <h1 id="nh-title">School Approval History</h1>
                    <p>Track registration, requested corrections and review decisions.</p>
                </div>
                <%-- Set the link text and local URL after checking the user's access. --%>
                <asp:HyperLink ID="lnkBack" runat="server" CssClass="nh-back"
                    Text="Back to School Profile" Visible="false" EnableViewState="false" />
            </header>

            <asp:Panel ID="pnlMessage" runat="server" CssClass="nh-message" role="status"
                EnableViewState="false" Visible="false">
                <asp:Literal ID="litMessage" runat="server" Mode="Encode" />
            </asp:Panel>

            <%-- Keep school data hidden until authorized. Bind on every request. --%>
            <asp:Panel ID="pnlHistory" runat="server" Visible="false" EnableViewState="false">
                <section class="nh-card" aria-labelledby="nh-school-name">
                    <div class="nh-school">
                        <div>
                            <h2 id="nh-school-name"><asp:Literal ID="litSchoolName" runat="server" Mode="Encode" /></h2>
                            <p>UDISE Code: <asp:Literal ID="litUDISECode" runat="server" Mode="Encode" /></p>
                        </div>
                        <div class="nh-current">
                            Current status
                            <span ID="currentStatus" runat="server" class="nh-badge"></span>
                        </div>
                    </div>
                    <div class="nh-stats">
                        <div class="nh-stat">
                            <span>Registered on</span>
                            <strong><asp:Literal ID="litRegisteredAt" runat="server" Mode="Encode" /></strong>
                        </div>
                        <div class="nh-stat">
                            <span>Total reviews</span>
                            <strong><asp:Literal ID="litReviewCount" runat="server" Mode="Encode" /></strong>
                        </div>
                        <div class="nh-stat">
                            <span>Resubmissions</span>
                            <strong><asp:Literal ID="litResubmissionCount" runat="server" Mode="Encode" /></strong>
                        </div>
                    </div>
                </section>

                <section class="nh-card" aria-labelledby="nh-timeline-title">
                    <div class="nh-section-heading">
                        <div>
                            <h2 id="nh-timeline-title">Verification Timeline</h2>
                            <p>From registration to the latest update</p>
                        </div>
                        <span class="nh-zone">All times in IST</span>
                    </div>
                    <%-- Bind events oldest first. Kind: Registered, ChangesRequested,
                         Resubmitted, Approved or Rejected. StatusCode is the new database status.
                         Use plain text for all values. Do not pre-encode remarks.
                         Set currentStatus.InnerText and currentStatus.Attributes["data-status"] in C#.
                         Show pnlEmpty only when an authorized lookup returns no events. --%>
                    <asp:Panel ID="pnlTimeline" runat="server" Visible="false">
                        <ol class="nh-list" aria-label="School verification events">
                            <asp:Repeater ID="rptTimeline" runat="server">
                                <ItemTemplate>
                                    <li class="nh-event" data-kind='<%#: Eval("Kind") %>'>
                                        <span class="nh-marker" aria-hidden="true"></span>
                                        <div class="nh-event-head">
                                            <h3><%#: Eval("EventTitle") %></h3>
                                            <span class="nh-date"><%#: Eval("EventDateText") %></span>
                                        </div>
                                        <div class="nh-transition">
                                            <asp:PlaceHolder runat="server"
                                                Visible='<%# !System.String.IsNullOrWhiteSpace(System.Convert.ToString(Eval("OldStatusText"))) %>'>
                                                <span><%#: Eval("OldStatusText") %></span>
                                                <span aria-hidden="true">&#8594;</span>
                                            </asp:PlaceHolder>
                                            <span class="nh-badge" data-status='<%#: Eval("StatusCode") %>'><%#: Eval("NewStatusText") %></span>
                                        </div>
                                        <asp:Panel runat="server" CssClass="nh-note"
                                            Visible='<%# !System.String.IsNullOrWhiteSpace(System.Convert.ToString(Eval("ReviewRemarks"))) %>'>
                                            <strong>Reviewer remarks</strong>
                                            <p><%#: Eval("ReviewRemarks") %></p>
                                        </asp:Panel>
                                    </li>
                                </ItemTemplate>
                            </asp:Repeater>
                        </ol>
                    </asp:Panel>
                    <asp:Panel ID="pnlEmpty" runat="server" CssClass="nh-empty" Visible="false">
                        <h3>No history available</h3>
                        <p>No verification events were found for this school.</p>
                    </asp:Panel>
                </section>
            </asp:Panel>
        </div>
    </section>
</asp:Content>