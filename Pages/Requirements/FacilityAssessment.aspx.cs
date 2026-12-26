using System;
using NirmaanX.Web.Models;
using NirmaanX.Web.BLL;
namespace NirmaanX.Web.Pages.Requirements
{
    public partial class FacilityAssessment : RequirementModulePage
    {
        protected void Page_Load(object sender,EventArgs e)
        {
            if(!Guard())return;
            try{if(IsPostBack&&Selected(ddlSchool)>0&&!Service.CanRead(Actor,Selected(ddlSchool))){SuppressPageRender=true;Response.StatusCode=403;return;}}
            catch(Exception ex){SuppressPageRender=true;Response.StatusCode=500;System.Diagnostics.Trace.TraceError("Requirements access check failed: {0}",ex.GetType().Name);return;}
            if(!IsPostBack)try{FillSchools(ddlSchool,false);ddlCondition.DataSource=InfrastructureRequirementsBLL.Conditions;ddlCondition.DataBind();Refresh();}catch(Exception ex){Failure(lblMessage,ex);}
        }
        protected void SchoolChanged(object sender,EventArgs e)
        {if(!Guard()||SuppressPageRender)return;try{Refresh();}catch(Exception ex){Failure(lblMessage,ex);}}
        private void Refresh()
        {
            int id=Selected(ddlSchool);pnlEdit.Visible=id>0&&Service.CanWrite(Actor,id);
            gridAssessments.DataSource=id>0?Service.GetAssessments(Actor,id):new System.Collections.Generic.List<FacilityAssessmentModel>();
            gridAssessments.DataBind();
        }
        protected void SaveAssessment(object sender,EventArgs e)
        {
            if(!Guard()||SuppressPageRender)return;
            try{
                int id=Service.AddAssessment(Actor,new FacilityAssessmentModel{SchoolID=Selected(ddlSchool),FacilityName=txtFacility.Text,
                    ConditionDescription=txtDescription.Text,ConditionStatus=ddlCondition.SelectedValue,Remarks=txtRemarks.Text});
                if(id<=0){Notice(lblMessage,"School access changed or assessment could not be saved.",false);return;}
                txtFacility.Text=txtDescription.Text=txtRemarks.Text="";Refresh();Notice(lblMessage,"Facility assessment saved.",true);
            }catch(Exception ex){Failure(lblMessage,ex);}
        }
    }
}
