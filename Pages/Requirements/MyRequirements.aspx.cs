using System;
using System.Web.UI.WebControls;
using NirmaanX.Web.Models;
using NirmaanX.Web.BLL;
namespace NirmaanX.Web.Pages.Requirements
{
    public partial class MyRequirements : RequirementModulePage
    {
        protected void Page_Load(object sender,EventArgs e)
        {
            if(!Guard())return;
            try{if(IsPostBack&&Selected(ddlSchool)>0&&!Service.CanRead(Actor,Selected(ddlSchool))){SuppressPageRender=true;Response.StatusCode=403;return;}}
            catch(Exception ex){SuppressPageRender=true;Response.StatusCode=500;System.Diagnostics.Trace.TraceError("Requirements access check failed: {0}",ex.GetType().Name);return;}
            if(!IsPostBack)try{FillSchools(ddlSchool,false);Refresh();}catch(Exception ex){Failure(lblMessage,ex);}
        }
        protected void SchoolChanged(object sender,EventArgs e)
        {if(!Guard()||SuppressPageRender)return;try{Refresh();}catch(Exception ex){Failure(lblMessage,ex);}}
        private void Refresh()
        {
            int id=Selected(ddlSchool);btnNew.Enabled=id>0&&Service.CanWrite(Actor,id);
            gridRequirements.DataSource=id>0?Service.GetRequirements(Actor,id):new System.Collections.Generic.List<InfrastructureRequirementModel>();gridRequirements.DataBind();
        }
        protected void NewDraft(object sender,EventArgs e)
        {
            if(!Guard()||SuppressPageRender)return;
            try{int id=Selected(ddlSchool);if(id>0&&Service.CanWrite(Actor,id))RedirectTo("RequirementDetails.aspx?schoolId="+id);else Notice(lblMessage,"You cannot create a draft for this school.",false);}
            catch(Exception ex){Failure(lblMessage,ex);}
        }
        protected void OpenRequirement(object sender,GridViewCommandEventArgs e)
        {
            if(!Guard()||SuppressPageRender||e.CommandName!="OpenRequirement")return;
            int id;if(int.TryParse(Convert.ToString(e.CommandArgument),out id)&&id>0)
                try{if(Service.GetRequirement(Actor,id)!=null)RedirectTo("RequirementDetails.aspx?id="+id);else Notice(lblMessage,"Requirement not available.",false);}
                catch(Exception ex){Failure(lblMessage,ex);}
        }
    }
}
