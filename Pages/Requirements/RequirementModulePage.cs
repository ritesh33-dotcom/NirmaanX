using System;
using System.Web;
using System.Web.UI.WebControls;
using NirmaanX.Web.BLL;
using NirmaanX.Web.Helpers;

namespace NirmaanX.Web.Pages.Requirements
{
    public abstract class RequirementModulePage : ProtectedPage
    {
        protected readonly InfrastructureRequirementsBLL Service = new InfrastructureRequirementsBLL();
        protected bool Authorized { get; private set; }
        protected bool SuppressPageRender { get; set; }
        protected int Actor { get { return SessionHelper.GetUserID(); } }
        protected override string[] AllowedRoles { get { return new[] {"School Representative"}; } }
        protected override void OnInit(EventArgs e)
        {
            if(SessionHelper.IsLoggedIn()) ViewStateUserKey=Session.SessionID+":"+Actor;
            base.OnInit(e);
            Authorized=SessionHelper.IsLoggedIn()&&SessionHelper.HasRole("School Representative")&&Actor>0;
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
        }
        protected bool Guard()
        {return !SuppressPageRender&&Authorized&&SessionHelper.IsLoggedIn()&&SessionHelper.HasRole("School Representative")&&Actor>0;}
        protected override void Render(System.Web.UI.HtmlTextWriter writer)
        {if(Authorized&&!SuppressPageRender)base.Render(writer);}
        protected void Notice(Label label,string message,bool success)
        {label.Visible=true;label.Text=Server.HtmlEncode(message);label.CssClass=success?"alert alert-success":"alert alert-danger";}
        protected void Failure(Label label,Exception ex)
        {
            if(ex is RequirementValidationException)Notice(label,ex.Message,false);
            else{System.Diagnostics.Trace.TraceError("Requirements module operation failed: {0}",ex.GetType().Name);Notice(label,"Unable to complete the operation. Please try again.",false);}
        }
        protected int Selected(DropDownList list)
        {int id;return int.TryParse(list.SelectedValue,out id)?id:0;}
        protected void FillSchools(DropDownList list,bool writeOnly)
        {
            var schools=Service.GetSchools(Actor);
            list.Items.Clear();list.Items.Add(new ListItem("Select school",""));
            foreach(var school in schools)
                if(!writeOnly||school.CanWrite)list.Items.Add(new ListItem(school.SchoolName,school.SchoolID.ToString()));
        }
        protected void RedirectTo(string url)
        {Response.Redirect(url,false);Context.ApplicationInstance.CompleteRequest();SuppressPageRender=true;}
    }
}
