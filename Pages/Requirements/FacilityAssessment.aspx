<%@ Page Title="Facility assessment" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="FacilityAssessment.aspx.cs" Inherits="NirmaanX.Web.Pages.Requirements.FacilityAssessment" %>
<asp:Content ID="RequirementsHead" ContentPlaceHolderID="HeadContent" runat="server">
<style>

    .nx-req { --req-navy:#0D2942; --req-gold:#DF9000; --req-ink:#17263a; background:#FCFBF9; padding:30px 0 54px; min-height:65vh; }
    .nx-req .nx-wrap { max-width:1200px; margin:0 auto; padding:0 22px; }
    .nx-req a { text-decoration:none; }
    .nx-req .nx-mode { display:flex; align-items:center; gap:7px; flex-wrap:wrap; margin:0 0 20px; padding:7px; background:#fff; border:1px solid #d9dee5; border-radius:12px; box-shadow:0 4px 15px rgba(13,41,66,.06); }
    .nx-req .nx-mode a { flex:1 1 210px; min-height:46px; display:flex; justify-content:center; align-items:center; gap:10px; padding:10px 16px; color:#0D2942; border-radius:8px; font-weight:700; background:#f1f5f8; border:1px solid transparent; text-align:center; }
    .nx-req .nx-mode a:hover { background:#e3ebf2; color:#0D2942; }
    .nx-req .nx-mode a[aria-current="page"] { background:#0D2942; color:#fff; border-color:#0D2942; }
    .nx-req .nx-mode .nx-icon { display:inline-flex; width:28px; height:28px; align-items:center; justify-content:center; border:1px solid currentColor; border-radius:7px; font-size:13px; }
    .nx-req .nx-head { position:relative; overflow:hidden; min-height:222px; padding:32px 34px; display:flex; flex-direction:column; align-items:flex-start; justify-content:center; background:#0D2942; color:#fff; border-radius:15px; border-bottom:5px solid #DF9000; margin:0 0 25px; box-shadow:0 14px 34px rgba(13,41,66,.16); }
    .nx-req .nx-head .nx-hero-photo { position:absolute; z-index:0; inset:0; width:100%; height:100%; object-fit:cover; object-position:center; opacity:.57; }
    .nx-req .nx-head::before { content:""; position:absolute; z-index:1; inset:0; background:linear-gradient(90deg, rgba(8,29,48,.98) 0%,rgba(13,41,66,.94) 42%,rgba(13,41,66,.37) 100%); }
    .nx-req .nx-head > :not(.nx-hero-photo) { position:relative; z-index:2; }
    .nx-req .nx-head .nx-eyebrow { color:#ffd58b; text-transform:uppercase; letter-spacing:.12em; font-size:12px; font-weight:800; margin-bottom:9px; }
    .nx-req .nx-head h1 { color:#fff !important; font-family:Georgia,"Times New Roman",serif; font-size:clamp(29px,4vw,43px); font-weight:700; line-height:1.15; margin:0 0 10px; letter-spacing:-.025em; }
    .nx-req .nx-head p { color:#f0f4f8; font-size:16px; line-height:1.55; max-width:560px; margin:0; }
    .nx-req .nx-card { background:#fff; border:1px solid #dfe5eb; border-radius:13px; padding:25px; margin:0 0 20px; box-shadow:0 7px 20px rgba(13,41,66,.06); overflow:hidden; }
    .nx-req .nx-card h2,.nx-req .nx-card h3 { color:#0D2942; font-family:Georgia,"Times New Roman",serif; font-size:23px; line-height:1.25; margin:0 0 15px; }
    .nx-req .nx-card .nx-section-hint { margin:-6px 0 18px; color:#526477; font-size:14px; }
    .nx-req label { display:block; font-size:13px; font-weight:750; color:#0D2942; margin:14px 0 6px; }
    .nx-req .form-control,.nx-req .form-select { width:100%; display:block; min-height:46px; max-width:100%; padding:12px 14px; border:1px solid #bdc9d5; border-radius:8px; margin:0 0 12px; background:#f9fbfd; color:#17263a; font:inherit; box-sizing:border-box; outline-offset:2px; }
    .nx-req textarea.form-control { min-height:100px; resize:vertical; }
    .nx-req input[type="file"].form-control { padding:9px; }
    .nx-req .form-control:focus,.nx-req .form-select:focus { outline:3px solid #DF9000; border-color:#0D2942; background:#fff; }
    .nx-req .nx-btn { display:inline-flex; justify-content:center; align-items:center; min-height:46px; background:#0D2942; color:#fff; border:2px solid #0D2942; border-radius:8px; padding:10px 22px; font-size:15px; font-weight:750; cursor:pointer; }
    .nx-req .nx-btn:hover { background:#17466a; border-color:#17466a; }
    .nx-req .nx-btn:focus-visible,.nx-req a:focus-visible { outline:3px solid #DF9000; outline-offset:3px; }
    .nx-req .nx-btn:disabled { background:#d9e2ea; border-color:#d9e2ea; color:#516376; cursor:not-allowed; opacity:1; }
    .nx-req .nx-btn-accent { color:#0D2942; background:#DF9000; border-color:#DF9000; }
    .nx-req .nx-btn-accent:hover { color:#0D2942; background:#f0a416; border-color:#f0a416; }
    .nx-req .nx-link { display:inline-flex; align-items:center; justify-content:center; min-height:36px; padding:6px 12px; border:1px solid #bacbdd; border-radius:6px; background:#eef4f8; color:#0D2942; font-weight:700; white-space:nowrap; }
    .nx-req .nx-link:hover { background:#0D2942; color:#fff; }
    .nx-req .nx-card .table-responsive { overflow-x:auto; border:1px solid #dfe5eb; border-radius:9px; }
    .nx-req .table { border-collapse:collapse; width:100%; margin:0; border:0; font-size:14px; color:#17263a; }
    .nx-req .table th { background:#0D2942; color:#fff; text-align:left; padding:12px; font-size:12px; letter-spacing:.025em; white-space:nowrap; border:0; }
    .nx-req .table td { border:0; border-bottom:1px solid #e5eaf0; padding:13px 12px; vertical-align:middle; overflow-wrap:anywhere; }
    .nx-req .table tr:nth-child(even) td { background:#f7f9fb; }
    .nx-req .table tr:hover td { background:#edf4f9; }
    .nx-req .table tr:last-child td { border-bottom:0; }
    .nx-req .nx-note { background:#fff8e7; color:#624500; padding:14px 17px; border:1px solid #f4dea8; border-left:4px solid #DF9000; border-radius:7px; margin:16px 0; }
    .nx-req .nx-actions { display:flex; align-items:center; gap:12px; flex-wrap:wrap; margin:16px 0 4px; }
    .nx-req .nx-flow { display:flex; gap:10px; flex-wrap:wrap; padding:0; margin:0 0 20px; list-style:none; }
    .nx-req .nx-flow li { flex:1 1 140px; display:flex; gap:9px; align-items:center; padding:11px 14px; border:1px solid #dfe5eb; border-radius:9px; background:#fff; color:#0D2942; font-size:13px; font-weight:700; }
    .nx-req .nx-flow b { display:inline-flex; align-items:center; justify-content:center; width:25px; height:25px; border-radius:50%; background:#fae9cc; color:#624500; }
    .nx-req .nx-summary { display:flex; gap:12px; flex-wrap:wrap; margin-bottom:22px; }
    .nx-req .nx-summary > div { flex:1 1 230px; border:1px solid #dee6eb; padding:12px 15px; border-radius:9px; background:#f6f8fb; }
    .nx-req .nx-summary small { display:block; font-size:12px; font-weight:700; color:#526477; margin-bottom:4px; }
    .nx-req .nx-summary strong { color:#0D2942; }
    .nx-req .alert { display:block; padding:12px 16px; border-radius:8px; margin-bottom:16px; font-weight:600; }
    .nx-req .alert-success { background:#e5f7ec; color:#135f32; border:1px solid #a9d8b9; }
    .nx-req .alert-danger { background:#fff0ef; color:#8d1f24; border:1px solid #f0b7b7; }
    .nx-req .row { display:flex; flex-wrap:wrap; gap:15px; }
    .nx-req .row > .col-md-4 { flex:1 1 180px; min-width:0; max-width:none; }
    @media(max-width:700px) {
        .nx-req { padding:18px 0 32px; }
        .nx-req .nx-wrap { padding:0 13px; }
        .nx-req .nx-head { min-height:192px; padding:24px 20px; border-radius:11px; }
        .nx-req .nx-head::before { background:linear-gradient(90deg, rgba(8,29,48,.97),rgba(13,41,66,.80)); }
        .nx-req .nx-card { padding:19px 15px; }
        .nx-req .nx-actions > .nx-btn { width:100%; }
        .nx-req .nx-mode a { flex-basis:100%; }
    }
</style>
</asp:Content>
<asp:Content ID="RequirementsMain" ContentPlaceHolderID="MainContent" runat="server">
<section class="nx-req"><div class="nx-wrap">
<nav aria-label="Requirements navigation" class="nx-mode">
<a href='<%= ResolveUrl("~/Pages/Requirements/MyRequirements.aspx") %>'><span class="nx-icon" aria-hidden="true">01</span> My Requirements</a>
<a href='<%= ResolveUrl("~/Pages/Requirements/FacilityAssessment.aspx") %>' aria-current="page"><span class="nx-icon" aria-hidden="true">02</span> Facility Assessments</a>
</nav>
<header class="nx-head">
<img class="nx-hero-photo" src='<%= ResolveUrl("~/Assets/Images/Banners/banner-03.jpg") %>' alt="" />
<span class="nx-eyebrow">School services / Facility workspace</span>
<h1>Facility assessment</h1><p>Record school facility conditions, identify areas that need attention and review your assessment history.</p></header>
<ol class="nx-flow" aria-label="Workflow"><li><b>1</b>Select your school</li><li><b>2</b>Assess facility condition</li><li><b>3</b>Review history</li></ol>
<div aria-live="polite"><asp:Label ID="lblMessage" runat="server" Visible="false" /></div>
<div class="nx-card"><h2>Select your school</h2><p class="nx-section-hint">Choose an authorized school to view past assessments or add a new one.</p><asp:Label runat="server" AssociatedControlID="ddlSchool" Text="School" /><asp:DropDownList runat="server" ID="ddlSchool" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="SchoolChanged" /></div><asp:Panel ID="pnlEdit" runat="server" CssClass="nx-card" Visible="false"><h2>Add facility assessment</h2><p class="nx-section-hint">Provide the facility name, actual condition and any relevant remarks.</p><asp:Label runat="server" AssociatedControlID="txtFacility" Text="Facility name" /><asp:TextBox runat="server" ID="txtFacility" CssClass="form-control" MaxLength="150" /><asp:Label runat="server" AssociatedControlID="txtDescription" Text="Condition description" /><asp:TextBox runat="server" ID="txtDescription" CssClass="form-control" TextMode="MultiLine" Rows="4" MaxLength="1000" /><asp:Label runat="server" AssociatedControlID="ddlCondition" Text="Condition" /><asp:DropDownList runat="server" ID="ddlCondition" CssClass="form-select"  /><asp:Label runat="server" AssociatedControlID="txtRemarks" Text="Remarks (optional)" /><asp:TextBox runat="server" ID="txtRemarks" CssClass="form-control" TextMode="MultiLine" Rows="3" MaxLength="500" /><div class="nx-actions"><asp:Button runat="server" ID="btnSave" Text="Save assessment" OnClick="SaveAssessment" CssClass="nx-btn nx-btn-accent"  /></div></asp:Panel><div class="nx-card"><h2>Assessment history</h2><p class="nx-section-hint">Previous observations for your selected school, newest first.</p><div class="table-responsive"><asp:GridView runat="server" ID="gridAssessments" AutoGenerateColumns="False" CssClass="table table-bordered table-hover mb-0" EmptyDataText="No facility assessments found for the selected school."><Columns><asp:BoundField DataField="FacilityName" HeaderText="Facility" HtmlEncode="true" /><asp:BoundField DataField="ConditionStatus" HeaderText="Condition" HtmlEncode="true" /><asp:BoundField DataField="ConditionDescription" HeaderText="Description" HtmlEncode="true" /><asp:BoundField DataField="AssessmentDate" HeaderText="Date (UTC)" DataFormatString="{0:dd MMM yyyy HH:mm}" HtmlEncode="true" /><asp:BoundField DataField="Remarks" HeaderText="Remarks" HtmlEncode="true" /></Columns></asp:GridView></div></div>
</div></section>
</asp:Content>