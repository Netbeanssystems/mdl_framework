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
using System.Web;
public partial class OnlinePortal_Last_month_salary : System.Web.UI.Page
{
    #region Object Declaration
    jobportal objdal = new jobportal();
    IOnline_AdminLogin objJob = new Online_AdminLogin();
    #endregion

    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        #region check sql injection
        if (Check_SQL_Injection() == false)
        {
            Response.Redirect("Error.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }
        #endregion

        try
        {
            if (!IsPostBack)
            {
                if (Session["Employee_Id"] != null)
                {
                    BindData();
                }
                else
                {
                    Session.Clear();
                    Session.Abandon();
                    Response.Redirect("Logout.aspx", false);
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void BindData()
    {
        try
        {
            DataSet ds = objJob.Get_Online_Last_Month_Salary_File_Details_List(Search());
            if (ds.Tables[0].Rows.Count > 0)
            {
                href_last_month_salary.HRef = ConfigurationManager.AppSettings["Last_Month_Salary"].ToString() + ds.Tables[0].Rows[0]["Salary_File_Name"].ToString();
                spn_last_month_salary.Visible = true;
            }
            else
            {
                spn_doc_not_available.Visible = true;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private string Search()
    {
        string where = " WHERE Del_sts='N' AND  Status='APP' ";
        try
        {
            if (!string.IsNullOrEmpty(Session["Employee_Id"].ToString()))
            {
                where += "  AND Employee_id LIKE '%" + xssFilter(Session["Employee_Id"].ToString()).Trim() + "%'  ";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return where;
    }

    #endregion

    #region Common Functions
    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    #endregion
    public string xssFilter(string str)
    {
        return Encoder.HtmlEncode(str);
    }
    private bool Check_SQL_Injection()
    {
        string query_str = Request.QueryString.ToString();
        bool sts = SecureQueryString.IsQueryStringSecure(query_str);
        return sts;
    }
}