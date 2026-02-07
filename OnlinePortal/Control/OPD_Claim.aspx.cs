using Com.MDL.Services;
using ServiceProvider;
using System;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;


public partial class OnlinePortal_Control_OPD_Claim : OnlinePortalAdminSession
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
            if (dsUserDetails.Tables[0].Rows.Count > 0)
            {
                txt_name.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_Name"].ToString());
                txt_emp_id.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_Id"].ToString());
                txt_dof_retirement.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Date_Of_Retirement"].ToString());
                txt_dof_retirement1.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Date_Of_Retirement1"].ToString());
                txt_mobile_no.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_Mobile_Number"].ToString());
                txt_alt_mobile_no.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_Alternate_Mobile_Number"].ToString());
                txt_email_id.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_Email_ID"].ToString());
                txt_alternate_email_id.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_Alternate_Email_ID"].ToString());

                txt_Designation.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_Designation"].ToString());
                txt_spouse_name.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_Spouse_name"].ToString());
                txt_name_of_child.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_Name_of_child"].ToString());
                txt_claim_period.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_Claim_period"].ToString());
                txt_bankname_n_address.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_bankname_n_address"].ToString());
                txt_account_no.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_account_no"].ToString());
                txt_ifsc_code.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_ifsc_code"].ToString());
                txt_micr_code.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_micr_code"].ToString());
                txt_bankname_n_address1.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_bankname_n_address1"].ToString());
                txt_account_no1.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_account_no1"].ToString());
                txt_ifsc_code1.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_ifsc_code1"].ToString());
                txt_micr_code1.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_micr_code1"].ToString());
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

                string filepath = Server.MapPath(ConfigurationManager.AppSettings["RetiredExecutiveOPD_Signature"].ToString()) + dsUserDetails.Tables[0].Rows[0]["Employee_Signature"].ToString();
                if (File.Exists(filepath))
                {
                   // img_emp_sign.ImageUrl = ConfigurationManager.AppSettings["RetiredExecutiveOPD_No_Signature"].ToString();
                   img_emp_sign.ImageUrl = ConfigurationManager.AppSettings["RetiredExecutiveOPD_Signature"].ToString() + dsUserDetails.Tables[0].Rows[0]["Employee_Signature"].ToString();
                }
                else
                {
                    img_emp_sign.ImageUrl = ConfigurationManager.AppSettings["RetiredExecutiveOPD_No_Signature"].ToString();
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
}