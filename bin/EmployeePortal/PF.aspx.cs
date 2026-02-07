using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using ServiceProvider;
using System.Web.UI.HtmlControls;
using System.Configuration;
using Microsoft.Security.Application;
using System.IO;
using System.Web.UI.HtmlControls;
using Microsoft.Security.Application;
using System.Text;
using System.Collections.Generic;

public partial class EmployeePortal_PF : EmployeePortalUserSession
{
    #region Object Declaration
    jobportal objdal = new jobportal();
    IEmployee_AdminLogin objEmp = new Employee_Admin();
    #endregion

    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        #region check sql injection
        if (Check_SQL_Injection() == false)
        {
            Response.Redirect("../Error.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }
        #endregion

        if (Session["Employee_Id"] == null)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Logout.aspx", false);
        }
        try
        {
            if (!IsPostBack)
            {
                if (Session["Employee_Id"] != null)
                {
                    Bindgrid();
                }
                else
                {
                    Session.Clear();
                    Session.Abandon();
                    Response.Redirect("Logout.aspx", false);
                }
                Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");
                string strScript = "";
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
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    #endregion

    #region BindGrid and Search
    private void Bindgrid()
    {
        try
        {
            string Where = Search();
            DataSet ds = objEmp.GetEmployeePFDetailsListByWhereClause(Where);
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append("<div class='data-table'>");
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string fileName = ds.Tables[0].Rows[i]["PF_File_Name"].ToString();
                    string year = ds.Tables[0].Rows[i]["Year"].ToString();
                    string filePath = year + "/" + fileName;
                    string hrefValue = "PF Details - " + year;
                    sb.Append("<div class='dataInfo'>");
                    sb.Append("<div>");
                    sb.Append("<a href='#.'>");
                    sb.Append("<img src='images/pdf-icon.png'></a>");
                    sb.Append("</div>");
                    sb.Append("<div class='circularInfo'>");
                    //sb.Append("<h3>heading text here</h3>");
                    sb.Append("<a target='_blank' style='cursor:pointer' class='document' data-file='"+ filePath + "' data-document='PF' >" + hrefValue + "</a>");
                    sb.Append("</div>");
                    sb.Append("</div>");
                }
            }
            else
            {
                lblMessage.Visible = true;
            }
            sb.Append("</div>");
            divCircularList.InnerHtml = sb.ToString();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private string Search()
    {
        string where = "";
        try
        {
            List<string> YearList = new List<string>();
            int currentYear = DateTime.Today.Year;
            for (int i = 0; i <= 1; i++)
            {
                int fy = currentYear - i;
                int fy1 = fy + 1;
                if (DateTime.Now.Date > Convert.ToDateTime(fy + "-03-31").Date)
                {
                    YearList.Add("'" + fy.ToString() + "-" + fy1.ToString() + "'");
                }
            }
            string years = string.Join(",", YearList);
            where += " dbo_mdl.tbl_Employee_Details.Emp_Del_sts='N' And dbo_mdl.tbl_Employee_Details.Emp_Status = 'APP' And dbo_mdl.tbl_Employee_PF_File_Details.Emp_PNO = '" + Session["Employee_Id"].ToString() + "' And dbo_mdl.tbl_Employee_PF_File_Details.[Year] in (" + years + ")";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return where;
    }
    #endregion

    #region Common Functions

    public string IpAddress()
    {
        string strIpAddress;
        strIpAddress = Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
        if (strIpAddress == null)
        {
            strIpAddress = Request.ServerVariables["REMOTE_ADDR"];

        }
        return strIpAddress;
    }

    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }   

    public string xssFilter(string str)
    {
        return Microsoft.Security.Application.Encoder.HtmlEncode(str);
    }
    private bool Check_SQL_Injection()
    {
        string query_str = Request.QueryString.ToString();
        bool sts = SecureQueryString.IsQueryStringSecure(query_str);
        return sts;
    }
    #endregion
}