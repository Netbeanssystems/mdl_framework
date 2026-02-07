using Com.MDL.Services;
using ServiceProvider;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class EmployeePortal_LeaveBalance : EmployeePortalUserSession
{
    #region Object Declaration
    IEmployee_AdminLogin objEmp = new Employee_Admin();
    jobportal objDal = new jobportal();    
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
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
            DataSet ds = new DataSet();
            ds = objEmp.GetEmployeeLeaveBalanceByWhereClause(Search());
            if (ds.Tables[0].Rows.Count > 0)
            {            
                lblCasual_fromDate.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Casual_FromDate"].ToString());
                lblCasual_todate.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Casual_ToDate"].ToString());
                lblCasual_entitle.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Casual_Entitle"].ToString());
                lblCasual_remainder.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Casual_Remainder"].ToString());
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["HalfPay_FromDate"].ToString()))
                {
                    string[] date = ds.Tables[0].Rows[0]["HalfPay_FromDate"].ToString().Split('/');
                    if (date[2].ToString() == "1900")
                    {
                        lblHalf_fromDate.Text = "NA";
                    }
                    else
                    {
                        lblHalf_fromDate.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["HalfPay_FromDate"].ToString());
                    }
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["HalfPay_ToDate"].ToString()))
                {
                    string[] date = ds.Tables[0].Rows[0]["HalfPay_ToDate"].ToString().Split('/');
                    if (date[2].ToString() == "1900")
                    {
                        lblHalf_todate.Text = "NA";
                    }
                    else
                    {
                        lblHalf_todate.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["HalfPay_ToDate"].ToString());
                    }
                }
                lblHalf_entitle.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["HalfPay_Entitle"].ToString());
                lblHalf_remainder.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["HalfPay_Remainder"].ToString());
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Sick_FromDate"].ToString()))
                {
                    string[] date = ds.Tables[0].Rows[0]["Sick_FromDate"].ToString().Split('/');
                    if (date[2].ToString() == "1900")
                    {
                        lblSick_fromDate.Text = "NA";
                    }
                    else
                    {
                        lblSick_fromDate.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Sick_FromDate"].ToString());
                    }
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Sick_ToDate"].ToString()))
                {
                    string[] date = ds.Tables[0].Rows[0]["Sick_ToDate"].ToString().Split('/');
                    if (date[2].ToString() == "1900")
                    {
                        lblSick_todate.Text = "NA";
                    }
                    else
                    {
                        lblSick_todate.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Sick_ToDate"].ToString());
                    }
                }
                lblSick_entitle.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Sick_Entitle"].ToString());
                lblSick_remainder.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Sick_Remainder"].ToString());
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Privelege_FromDate"].ToString()))
                {
                    string[] date = ds.Tables[0].Rows[0]["Privelege_FromDate"].ToString().Split('/');
                    if (date[2].ToString() == "1900")
                    {
                        lblPriv_fromDate.Text = "NA";
                    }
                    else
                    {
                        lblPriv_fromDate.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Privelege_FromDate"].ToString());
                    }
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Privelege_ToDate"].ToString()))
                {
                    string[] date = ds.Tables[0].Rows[0]["Privelege_ToDate"].ToString().Split('/');
                    if (date[2].ToString() == "1900")
                    {
                        lblPriv_todate.Text = "NA";
                    }
                    else
                    {
                        lblPriv_todate.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Privelege_ToDate"].ToString());
                    }
                }
                lblPriv_entitle.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Privelege_Entitle"].ToString());
                lblPriv_remainder.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Privelege_Remainder"].ToString());
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Optional_FromDate"].ToString()))
                {
                    string[] date = ds.Tables[0].Rows[0]["Optional_FromDate"].ToString().Split('/');
                    if (date[2].ToString() == "1900")
                    {
                        lblOpt_fromDate.Text = "NA";
                    }
                    else
                    {
                        lblOpt_fromDate.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Optional_FromDate"].ToString());
                    }
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Optional_ToDate"].ToString()))
                {
                    string[] date = ds.Tables[0].Rows[0]["Optional_ToDate"].ToString().Split('/');
                    if (date[2].ToString() == "1900")
                    {
                        lblOpt_todate.Text = "NA";
                    }
                    else
                    {
                        lblOpt_todate.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Optional_ToDate"].ToString());
                    }
                }
                lblOpt_entitle.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Optional_Entitle"].ToString());
                lblOpt_remainder.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Optional_Remainder"].ToString());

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
                where += "  dbo_mdl.tbl_Employee_LeaveBalance.Emp_PNO = " + Session["Employee_Id"].ToString() + " AND ";
            }
            where += " dbo_mdl.tbl_Employee_LeaveBalance.Del_Sts='N' ";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return where;
    }
    #endregion

    #region Common Functions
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
    private void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");

    }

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
    #endregion
}