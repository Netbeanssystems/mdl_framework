using System;
using System.Data;
using System.Web.UI;
using Com.MDL.Services;
using System.IO;
using System.Web;
using ServiceProvider;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Drawing;
using Microsoft.Security.Application;
public partial class EmployeePortal_Procedures : EmployeePortalUserSession
{
    jobportal objdal = new jobportal();

    IEmployee_AdminLogin objEmp = new Employee_Admin();

    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");

        #region check sql injection
        if (Check_SQL_Injection() == false)
        {
            Response.Redirect("../Error.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }
        #endregion

        string strScript = "";
        try
        {
            if (!IsPostBack)
            {
                if (Session["Employee_Id"] != null)
                {
                    Bindgrid();
                }
            }

            strScript += "<script type='text/javascript'>";
            strScript += "{";
            strScript += "	var frm = document.aspnetForm;";
            strScript += "	var chkSts = checkAllBox.checked;";
            strScript += "	for(i=0;i<frm.length;i++)";
            strScript += "	{  ";
            strScript += "		e=frm.elements[i];";
            strScript += "		if(e.type=='checkbox' && e.name.indexOf('Id') != -1)";
            strScript += "		alert(e.type);";
            strScript += "			e.checked =  chkSts;";
            strScript += "	}";
            strScript += "}";
            strScript += "</script>";
            if (!this.IsClientScriptBlockRegistered("clientScriptCheckAll"))
            {
                this.RegisterClientScriptBlock("clientScrieptCheckAll", strScript);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    #endregion

    #region BindGrid
    private void Bindgrid()
    {
        try
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append("<ul class='data-table'>");
            DataSet ds = objEmp.GetProcedureDetails(WhereClause());
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string fileName = ds.Tables[0].Rows[i]["FileName"].ToString();
                    string filePath = fileName;
                    string hrefValue = ds.Tables[0].Rows[i]["ProcedureContent"].ToString().Trim();
                  sb.Append("<li class='dataInfo'>");
sb.Append("<div class='circularInfo'>"); 
sb.Append("<a href='" + filePath + "' target='_blank' class='document' style='cursor:pointer' aria-label='" + hrefValue + " (Opens in a new tab)'>");
sb.Append("<img src='images/pdf-icon.png' alt='PDF icon'> ");  
sb.Append("<span>" + hrefValue + "</span>");
sb.Append("<span class='visually-hidden'> (Opens in a new tab)</span>");
sb.Append("</a>");

sb.Append("</div>");
sb.Append("</li>");

                }
            }
            else
            {
                lblMessage.Visible = true;
            }
            sb.Append("</ul>");
            divCircularList.InnerHtml = sb.ToString();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    #endregion

    #region show Error
    public void showError(string error)
    {
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");

    }
    #endregion

    #region WhereClause
    public string WhereClause()
    {
        string where = " WHERE ";
        try
        {
            where += "  tbl_Employee_Procedure_File_Details.Del_sts='N' And tbl_Employee_Procedure_File_Details.Status='APP'";
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
        return where;
    }
    #endregion

    #region xssFilter
    public string xssFilter(string str)
    {
        return Encoder.HtmlEncode(str);
    }
    #endregion

    #region Check_SQL_Injection
    private bool Check_SQL_Injection()
    {
        string query_str = Request.QueryString.ToString();
        bool sts = SecureQueryString.IsQueryStringSecure(query_str);
        return sts;
    }
    #endregion
}