using System;
using System.Web;
using System.Web.UI.WebControls;
using NirmaanX.Web.Models;
using NirmaanX.Web.BLL;
namespace NirmaanX.Web.Pages.Requirements
{
    public partial class RequirementDetails : RequirementModulePage
    {
        private int RequirementID {get{int n;return int.TryParse(Request.QueryString["id"],out n)?n:0;}}
        private int SchoolID {get{object value=ViewState["SchoolID"];return value is int?(int)value:0;}}
        private byte[] RowVersion {get{return ViewState["RowVersion"] as byte[];}}
        protected void Page_Load(object sender,EventArgs e)
        {
            if(!Guard())return;
            try{if(IsPostBack)
            {
                int boundId=ViewState["BoundRequirementID"] is int?(int)ViewState["BoundRequirementID"]:0;
                if(boundId!=RequirementID||SchoolID<=0||!Service.CanRead(Actor,SchoolID)){SuppressPageRender=true;Response.StatusCode=403;return;}
            }}catch(Exception ex){SuppressPageRender=true;Response.StatusCode=500;System.Diagnostics.Trace.TraceError("Requirements access check failed: {0}",ex.GetType().Name);return;}
            if(!IsPostBack)try{Initial();}catch(Exception ex){pnlDetails.Visible=false;Failure(lblMessage,ex);}
        }
        private void Initial()
        {
            ddlSeverity.DataSource=InfrastructureRequirementsBLL.Severities;ddlSeverity.DataBind();
            ddlUrgency.DataSource=InfrastructureRequirementsBLL.Urgencies;ddlUrgency.DataBind();
            ddlCategory.DataSource=Service.GetCategories(Actor);ddlCategory.DataTextField="CategoryName";ddlCategory.DataValueField="CategoryID";ddlCategory.DataBind();
            ddlCategory.Items.Insert(0,new ListItem("Select category",""));
            if(RequirementID>0){LoadExisting();return;}
            int school;
            if(!int.TryParse(Request.QueryString["schoolId"],out school)||school<=0||!Service.CanWrite(Actor,school))
            {pnlDetails.Visible=false;Notice(lblMessage,"Choose an approved school you are authorized to manage.",false);return;}
            ViewState["SchoolID"]=school;ViewState["BoundRequirementID"]=0;
            foreach(var option in Service.GetSchools(Actor))if(option.SchoolID==school){lblSchool.Text=Server.HtmlEncode(option.SchoolName);break;}
            lblStatus.Text="New draft";pnlDetails.Visible=true;pnlEvidence.Visible=false;pnlHistory.Visible=false;btnSubmit.Visible=false;
        }
        private void LoadExisting()
        {
            var m=Service.GetRequirement(Actor,RequirementID);
            if(m==null){pnlDetails.Visible=false;Notice(lblMessage,"Requirement not available.",false);return;}
            pnlDetails.Visible=true;ViewState["SchoolID"]=m.SchoolID;ViewState["BoundRequirementID"]=m.RequirementID;ViewState["RowVersion"]=m.RowVersion;
            lblStatus.Text=Server.HtmlEncode(m.RequirementStatus);lblSchool.Text=Server.HtmlEncode(m.SchoolName);
            txtTitle.Text=m.Title;txtDescription.Text=m.Description;txtBeneficiaries.Text=m.BeneficiaryCount.ToString();
            if(ddlCategory.Items.FindByValue(m.CategoryID.ToString())==null)ddlCategory.Items.Add(new ListItem(m.CategoryName+" (inactive)",m.CategoryID.ToString()));
            ddlCategory.SelectedValue=m.CategoryID.ToString();ddlSeverity.SelectedValue=m.Severity;ddlUrgency.SelectedValue=m.Urgency;
            bool write=m.RequirementStatus=="Draft"&&Service.CanWrite(Actor,m.SchoolID);
            txtTitle.ReadOnly=txtDescription.ReadOnly=txtBeneficiaries.ReadOnly=!write;ddlCategory.Enabled=ddlSeverity.Enabled=ddlUrgency.Enabled=write;
            btnSave.Visible=btnSubmit.Visible=pnlUpload.Visible=write;
            pnlEvidence.Visible=pnlHistory.Visible=true;
            gridEvidence.DataSource=Service.GetEvidence(Actor,m.RequirementID);gridEvidence.DataBind();
            gridHistory.DataSource=Service.GetHistory(Actor,m.RequirementID);gridHistory.DataBind();
        }
        private InfrastructureRequirementModel ReadForm()
        {
            int beneficiaries;if(!int.TryParse(txtBeneficiaries.Text,out beneficiaries))beneficiaries=0;
            return new InfrastructureRequirementModel{RequirementID=RequirementID,SchoolID=SchoolID,CategoryID=Selected(ddlCategory),
                Title=txtTitle.Text,Description=txtDescription.Text,Severity=ddlSeverity.SelectedValue,Urgency=ddlUrgency.SelectedValue,
                BeneficiaryCount=beneficiaries,RowVersion=RowVersion};
        }
        protected void SaveDraft(object sender,EventArgs e)
        {
            if(!Guard()||SuppressPageRender)return;
            try{
                var m=ReadForm();
                if(RequirementID<=0){int id=Service.CreateDraft(Actor,m);if(id>0)RedirectTo("RequirementDetails.aspx?id="+id);else Notice(lblMessage,"Unable to save draft. Check school access and category.",false);return;}
                if(!Service.UpdateDraft(Actor,m)){Notice(lblMessage,"Draft changed or is no longer editable. Reload the page.",false);return;}
                LoadExisting();Notice(lblMessage,"Draft saved.",true);
            }catch(Exception ex){Failure(lblMessage,ex);}
        }
        protected void SubmitDraft(object sender,EventArgs e)
        {
            if(!Guard()||SuppressPageRender)return;
            try{
                var saved=Service.GetRequirement(Actor,RequirementID);
                var input=ReadForm();
                if(saved==null||saved.Title!=(input.Title??"").Trim()||saved.Description!=(input.Description??"").Trim()||
                   saved.CategoryID!=input.CategoryID||saved.Severity!=input.Severity||saved.Urgency!=input.Urgency||saved.BeneficiaryCount!=input.BeneficiaryCount)
                {Notice(lblMessage,"Save the edited draft before submitting.",false);return;}
                if(!Service.SubmitDraft(Actor,RequirementID,RowVersion)){Notice(lblMessage,"Draft changed or is no longer eligible. Reload the page.",false);return;}
                LoadExisting();Notice(lblMessage,"Saved draft submitted for review.",true);
            }catch(Exception ex){Failure(lblMessage,ex);}
        }
        protected void UploadEvidence(object sender,EventArgs e)
        {
            if(!Guard()||SuppressPageRender)return;
            try{
                int id=Service.UploadEvidence(Actor,RequirementID,fileEvidence.PostedFile,txtEvidenceDescription.Text,Server.MapPath("~/App_Data/RequirementEvidence"));
                if(id<=0){Notice(lblMessage,"Draft changed or evidence could not be saved.",false);return;}
                txtEvidenceDescription.Text="";LoadExisting();Notice(lblMessage,"Evidence uploaded.",true);
            }catch(Exception ex){Failure(lblMessage,ex);}
        }
        protected void DownloadEvidence(object sender,GridViewCommandEventArgs e)
        {
            if(!Guard()||SuppressPageRender||e.CommandName!="DownloadEvidence")return;
            try{
                int id;if(!int.TryParse(Convert.ToString(e.CommandArgument),out id))return;
                RequirementEvidenceModel evidence;
                string path=Service.GetAuthorizedEvidencePath(Actor,id,Server.MapPath("~/App_Data/RequirementEvidence"),out evidence);
                if(path==null||evidence.RequirementID!=RequirementID){Notice(lblMessage,"Evidence not available.",false);return;}
                Response.Clear();Response.ContentType="application/octet-stream";Response.AddHeader("X-Content-Type-Options","nosniff");
                Response.AddHeader("Content-Disposition","attachment; filename=\""+System.IO.Path.GetFileName(path)+"\"");
                Response.TransmitFile(path);SuppressPageRender=true;Context.ApplicationInstance.CompleteRequest();
            }catch(Exception ex){Failure(lblMessage,ex);}
        }
    }
}
