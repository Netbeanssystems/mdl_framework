using Com.MDL.Services;
using Microsoft.Security.Application;
using ServiceProvider;
using System;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class OnlinePortal_View_Claim : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    IOnline_AdminLogin objJob = new Online_AdminLogin();
    IOnlinePortal_User objOnlinePortal = new OnlinePortal_User();
    string succcess = "";
    string resume = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            #region check sql injection
            if (Check_SQL_Injection() == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            #endregion
            if (!IsPostBack)
            {
                if (!string.IsNullOrEmpty(SecureQueryString.PrimaryId.ToString()))
                {
                    BindData();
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
            DataSet dsUserDetails = objJob.Online_GetEmployeeOPDDetailsByWhereClause(Search());
            string reg_id = dsUserDetails.Tables[0].Rows[0]["reg_id"].ToString();
            if (Session["reg_id"] != null && Session["reg_id"].ToString() == reg_id)
            {
                if (dsUserDetails.Tables[0].Rows.Count > 0)
                {

                    txt_periodfrom.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["FromPeriod"].ToString());
                    txt_periodto.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["ToPeriod"].ToString());
                    txt_claimAmount.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Rs_English"].ToString());
                    txt_claimAmount_inwords.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Rs_Words"].ToString());
                    if (dsUserDetails.Tables[0].Rows[0]["Claiming_person"].ToString() == "0")
                    {
                        chk_selfstatus.Text = "Executive";
                    }
                    else
                    {
                        chk_selfstatus.Text = "Spouse";
                    }
                    txt_name.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_Name"].ToString());
                    txt_emp_id.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_Id"].ToString());
                    txt_dof_retirement.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Date_Of_Retirement"].ToString());
                    txt_dof_retirement1.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Date_Of_Retirement1"].ToString());

                    txt_Designation.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_Designation"].ToString());
                    txt_spouse_name.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_Spouse_name"].ToString());
                    txt_name_of_child.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_Name_of_child"].ToString());

                    txt_name1.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_Name1"].ToString());
                    txt_emp_id1.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_Id1"].ToString());
                    txt_dof_retirement1.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Date_Of_Retirement1"].ToString());
                    txt_Designation1.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_Designation1"].ToString());
                    txt_Rs_English.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Rs_English"].ToString());
                    txt_Rs_Words.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Rs_Words"].ToString());
                    txt_FromPeriod.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["FromPeriod"].ToString());
                    txt_ToPeriod.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["ToPeriod"].ToString());
                    txt_name2.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_Name2"].ToString());
                    txt_emp_id2.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_Id2"].ToString());
                    txt_dof_retirement2.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Date_Of_Retirement2"].ToString());
                    txt_Designation2.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_Designation2"].ToString());
                    txt_Rs_English1.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Rs_English1"].ToString());
                    txt_Rs_Words1.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Rs_Words1"].ToString());
                    txt_FromPeriod1.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["FromPeriod1"].ToString());
                    txt_ToPeriod1.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["ToPeriod1"].ToString());
                    if (dsUserDetails.Tables[0].Rows[0]["Claiming_person"].ToString() == "0")
                    {
                        lbl_spouse.Visible = false;
                        lbl_spouse1.Visible = false;
                        lbl_declare.Visible = false;
                        lbl_declare1.Visible = false;
                    }
                    else
                    {
                        lbl_spouse.Visible = true;
                        lbl_spouse1.Visible = true;
                        lbl_declare.Visible = true;
                        lbl_declare1.Visible = true;
                    }
                }

            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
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

    private string Search()
    {
        string where = "";
        try
        {
            if (!string.IsNullOrEmpty(SecureQueryString.PrimaryId.ToString()))
            {
                where += "  dbo_mdl.tbl_Online_OPD_Claims.OPD_Id like " + SecureQueryString.PrimaryId.ToString() + " AND ";
            }
            else
            {
                Response.Redirect("login.aspx", false);
            }

            where += " dbo_mdl.tbl_Online_OPD_Claims.Del_Sts='N' ";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return where;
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
    public void showError(string error)
    {
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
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