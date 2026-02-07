using System;
using System.Data;
using System.Web.UI;
using Com.MDL.Services;
using ServiceProvider;
using System.Configuration;
using System.Web.UI.WebControls;
using System.Web;
using System.Web.UI.HtmlControls;
using Microsoft.Security.Application;
using System.Text;

public partial class EmployeePortal_Profile : EmployeePortalUserSession
{
    #region Object Declaration
    jobportal objdal = new jobportal();
    IEmployee_AdminLogin objEmp = new Employee_Admin();
    IOnlinePortal_User objOnlinePortal = new OnlinePortal_User();   
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            #region check sql injection
            if (Check_SQL_Injection() == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            #endregion
            if (!IsPostBack)
            {
                BindData();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #region BindData
    private void BindData()
    {
        try
        {
            DataSet dsUserDetails = objEmp.GetEmployeeDetailsByWhereClause(Search());
            if (dsUserDetails.Tables[0].Rows.Count > 0)
            {
                lbl_employee.Text= CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Emp_PNO"].ToString()); ;
                lblName.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Full_Name"].ToString());                
                lbl_mobile.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Emp_Mobile_no"].ToString());
                lbl_altmobile.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Emp_AltMobile_no"].ToString());
                lbl_email.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Emp_EmailID"].ToString());
                lbl_altemail.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Emp_AltEmailID"].ToString());

                if (!string.IsNullOrEmpty(dsUserDetails.Tables[0].Rows[0]["Emp_DOB"].ToString()))
                {
                    string[] date = dsUserDetails.Tables[0].Rows[0]["Emp_DOB"].ToString().Split('/');
                    if (date[2].ToString() == "1900")
                    {
                        lbl_birth.Text = string.Empty;
                    }
                    else
                    {
                        lbl_birth.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Emp_DOB"].ToString());
                    }
                }
                else
                {
                    lbl_birth.Text = string.Empty;
                }

                lbl_retirement.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Emp_DORetirement"].ToString());         
            }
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
            if (!string.IsNullOrEmpty(Session["Employee_Id"].ToString()))
            {
                where += "  dbo_mdl.tbl_Employee_Details.Emp_PNO = " + Session["Employee_Id"].ToString() + " AND ";
            }

            where += " dbo_mdl.tbl_Employee_Details.Emp_Del_Sts='N' ";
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

    public string CheckTStringIsNullOrEmptyFunction(string value)
    {
        if (!string.IsNullOrEmpty(value.ToString()))
        {
            return CommonModel.Strings.HtmlDecode(value.ToString());
        }
        else
        {
            return DBNull.Value.ToString();
        }
    }
    #endregion
}