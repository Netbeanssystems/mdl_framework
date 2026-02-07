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
using System.IO;
using System.Data.OleDb;
using System.Drawing;
using System.Text;

public partial class EmployeePortal_PensionDetails : EmployeePortalUserSession
{
    #region Object Declaration
    IEmployee_AdminLogin objEmp = new Employee_Admin();
    IEmployeePortal_User objUser = new EmployeePortal_User();
    jobportal objDal = new jobportal();

    string succcess = "";
    string resume = "";
    public static string connString = string.Empty;
    string query = string.Empty;
    string flagXls = "";
    string fileName = "";
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                BindYearLabel();
                BindDropdownAgency();
                if (!string.IsNullOrEmpty(ddl_Agency.SelectedItem.Text))
                {
                    BindData();
                }                
            }
        }
        catch (Exception Ex)
        {
            showError(Ex.ToString());
        }
    }

    #region BindDropdownData
    private void BindYearLabel()
    {
        int Year = DateTime.Now.Year;
        ddlYear.Text = (Year - 1).ToString() + "-" + Year.ToString();
    }

    private void BindDropdownAgency()
    {
        DataSet ds = new DataSet();
        string ID = Session["Employee_Id"].ToString();
        ds = objUser.Employee_Bind_UserPensionAgencyList(ID);
        ddl_Agency.Items.Clear();        
        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
        {
            ddl_Agency.Items.Add(new ListItem(ds.Tables[0].Rows[i]["Agency_name"].ToString(), (i).ToString()));
        }
    }
    #endregion

    #region BindData
    private void BindData()
    {
        try
        {
            DataSet ds = new DataSet();
            ds = objEmp.GetEmployeePensionDetailsByWhereClause(Search());
            if (ds.Tables[0].Rows.Count > 0)
            {                        
                lbl_Policy.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Policy_number"].ToString());
                lbl_customer.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["CustromerId"].ToString());
                lbl_opening_balance.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["OpeningBalance"].ToString());
                lbl_Contribution.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Contribution"].ToString());
                lbl_Interest.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Interest"].ToString());
                lbl_claims.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Claims_Adj"].ToString());
                lbl_fmcharges.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["FMCharges"].ToString());
                lbl_GST.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["GST"].ToString());
                lbl_Closingbalance.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["ClosingBalance"].ToString());
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["JoiningDate"].ToString()))
                {
                    string[] date = ds.Tables[0].Rows[0]["JoiningDate"].ToString().Split('/');
                    if (date[2].ToString() == "1900")
                    {
                        lbl_joiningdt.Text = string.Empty;
                    }
                    else
                    {
                        lbl_joiningdt.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["JoiningDate"].ToString());
                    }
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Agency_Name"].ToString()))
                {
                    ddl_Agency.Items.FindByText(ds.Tables[0].Rows[0]["Agency_Name"].ToString()).Selected = true;                    
                }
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
            if (!string.IsNullOrEmpty(ddl_Agency.SelectedItem.Text))
            {
                if (!string.IsNullOrEmpty(ddl_Agency.SelectedItem.Text))
                {
                    where += "  dbo_mdl.tbl_Employee_PensionDetails.Agency_Name like '%" + ddl_Agency.SelectedItem.Text.ToString() + "%' AND ";
                }
                if (!string.IsNullOrEmpty(Session["Employee_Id"].ToString()))
                {
                    where += "  dbo_mdl.tbl_Employee_PensionDetails.Emp_PNO = " + Session["Employee_Id"].ToString() + " AND ";
                }
                where += " dbo_mdl.tbl_Employee_PensionDetails.Del_Sts='N' ";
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


    protected void ddl_Agency_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(ddl_Agency.SelectedItem.Text))
        {
            BindData();
        }
    }
}