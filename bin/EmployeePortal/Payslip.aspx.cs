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
using System.Text;
using System.Collections.Generic;

public partial class EmployeePortal_Payslip : EmployeePortalUserSession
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
            DataSet ds = objEmp.GetEmployeePayslipDetailsListByWhereClause(Where);
            string str = "";
            str +="<div class='data-table'>";
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string fileName = ds.Tables[0].Rows[i]["Payslip_File_Name"].ToString();
                    string month = ds.Tables[0].Rows[i]["Month"].ToString();
                    string year = ds.Tables[0].Rows[i]["Year"].ToString();
                    string filePath =  year + "/" + month + "/" + fileName;
                    string hrefValue = "Payslip - " + month + " " + year;
                    str += "<div class='dataInfo'>";
                    str +="<div>";
                    str +="<a href='#.'>";
                    str +="<img src='images/pdf-icon.png'></a>";
                    str +="</div>";
                    str +="<div class='circularInfo'>";                    
                    str +="<a target='_blank'  class='document' style='cursor:pointer' data-file='" + filePath + "' data-document='Payslip'>" + hrefValue + "</a>";
                    str +="</div>";
                    str +="</div>";
                }
            }
            else
            {
                lblMessage.Visible = true;
            }
            str +="</div>";
            divCircularList.InnerHtml = str.ToString();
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
            List<string> MonthList = new List<string>();
            List<string> YearList = new List<string>();
            DateTime dt = DateTime.Now;
            for (int i = 1; i <= 6; i++)
            {
                dt = dt.AddMonths(-1);
                var month = dt.ToString("MMMM");
                MonthList.Add(String.Format("{0}", "'" + xssFilter(month) + "'"));
                if (YearList.Contains(dt.Year.ToString()) == false)
                {
                    YearList.Add(xssFilter(dt.Year.ToString()));
                }
            }
            string months = string.Join(",", MonthList);
            string years = string.Join(",", YearList);
            where += " dbo_mdl.tbl_Employee_Details.Emp_Del_sts='N' And dbo_mdl.tbl_Employee_Details.Emp_Status = 'APP' And dbo_mdl.tbl_Employee_Payslip_File_Details.Emp_PNO = '"+ Session["Employee_Id"].ToString() + "' And dbo_mdl.tbl_Employee_Payslip_File_Details.[Month] in (" + months + ") And dbo_mdl.tbl_Employee_Payslip_File_Details.[Year] in (" + years + ")";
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