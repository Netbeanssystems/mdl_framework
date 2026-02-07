using Com.MDL.Services;
using ServiceProvider;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Security.Application;
using System.Data;

public partial class EmployeePortal_Form16 : EmployeePortalUserSession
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

    #region Bindgrid
    private void Bindgrid()
    {
        try
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append("<ul class='data-table'>");

            DataSet ds = objEmp.Get_Employee_Form16_List(WhereClause());
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string fileName = ds.Tables[0].Rows[i]["File_Name"].ToString();
                    string FinancialYear = ds.Tables[0].Rows[i]["Financial_Year_Folder_Name"].ToString();
                        string filePath = FinancialYear+"/" + fileName;

              //      string filePath = ResolveUrl(FinancialYear + "/" + fileName);

                    string hrefValue = "";
                    if (ds.Tables[0].Rows[i]["PartType"].ToString().Contains("Form 12BA"))
                    {
                        hrefValue = ds.Tables[0].Rows[i]["Financial_Year_Folder_Name"].ToString()+" "+ ds.Tables[0].Rows[i]["PartType"].ToString().Trim();
                    }
                  else  if (ds.Tables[0].Rows[i]["PartType"].ToString().Contains("Salary Breakup"))
                    {
                        hrefValue = ds.Tables[0].Rows[i]["Financial_Year_Folder_Name"].ToString() + " " + ds.Tables[0].Rows[i]["PartType"].ToString().Trim();
                    }
                    else
                    {
                         hrefValue = ds.Tables[0].Rows[i]["Financial_Year_Folder_Name"].ToString()+ " Part " + ds.Tables[0].Rows[i]["PartType"].ToString().Trim();
                    }
					
					
               sb.Append("<li class='dataInfo'>");
                sb.Append("<div class='circularInfo'>");
                    //sb.Append("<a href='" + filePath + "' target='_blank' class='document' style='cursor:pointer' aria-label='" + hrefValue + " (Opens in a new tab)'>");
                    sb.Append("<a href='#' class='document' data-file='" + filePath + "' data-document='FORM16'>");

                    sb.Append("<img src='images/pdf-icon.png' alt='PDF icon'> "); // descriptive alt
                sb.Append("<span>" + hrefValue + "</span>");
                sb.Append("<span class='visually-hidden'> (Opens in a new tab)</span>");
                sb.Append("</a>");

                sb.Append("</div>");
                sb.Append("</li>");

                    

                    //Modified for IAAP Audit 23.04.25
                    // sb.Append("<div class='dataInfo'>");
                    //     //sb.Append("<div>");
                    //     sb.Append("<a target='_blank' style='cursor:pointer' class='document' data-file='" + filePath + "' data-document='FORM16' >");
                    //     // alt tag added - iaap
                    //     sb.Append("<img src='images/pdf-icon.png' alt='PDF file' >");
                    //     //sb.Append("</div>");
                    //     sb.Append("<div class='circularInfo'>");
                    //     sb.Append("<a target='_blank' style='cursor:pointer' class='document' data-file='" + filePath + "' data-document='FORM16' >" + hrefValue + "</a>");
                    //     sb.Append("</div></a>");
                    //     sb.Append("</div>");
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
      string where = " ";
        try
        {
            where += " dbo_mdl.tbl_Employee_Form_16_File_Details.Employee_id = '"+ xssFilter(Session["Employee_Id"].ToString())+ "' AND  tbl_Employee_Form_16_File_Details.Del_sts='N' And tbl_Employee_Form_16_File_Details.Status='APP'  order by Employee_id,Sequence ";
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
