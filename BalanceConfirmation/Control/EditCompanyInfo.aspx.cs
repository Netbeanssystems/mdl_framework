using Com.MDL.Services;
using ServiceProvider;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using Microsoft.Security.Application;


public partial class BalanceConfirmation_Control_EditCompanyInfo : System.Web.UI.Page
{
    IOnline_BalanceConfirmation objBCS = new Online_BalanceConfirmation();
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
                BindCompanyInfo();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void BindCompanyInfo()
    {
        try
        {
            string WhereCompany = " where Id='1' and  Del_status='N' AND Status='APP'";
            DataSet dsCompany = objBCS.Online_BCS_Get_comapny_info(WhereCompany);
            if (dsCompany.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["Comapny_name"].ToString()))
                {
                    txt_Comapny_name.Text = dsCompany.Tables[0].Rows[0]["Comapny_name"].ToString();
                }
                if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["Designation"].ToString()))
                {
                    txt_Designation.Text = dsCompany.Tables[0].Rows[0]["Designation"].ToString();
                }
                if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["AddressLine1"].ToString()))
                {
                    txt_Address1.Text = dsCompany.Tables[0].Rows[0]["AddressLine1"].ToString();
                }
                if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["AddressLine2"].ToString()))
                {
                    txt_Address2.Text = dsCompany.Tables[0].Rows[0]["AddressLine2"].ToString();
                }
                if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["AddressLine3"].ToString()))
                {
                    txt_Address3.Text = dsCompany.Tables[0].Rows[0]["AddressLine3"].ToString();
                }
                if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["AddressLine4"].ToString()))
                {
                    txt_Address4.Text = dsCompany.Tables[0].Rows[0]["AddressLine4"].ToString();
                }
                if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["AddressLine5"].ToString()))
                {
                    txt_Address5.Text = dsCompany.Tables[0].Rows[0]["AddressLine5"].ToString();
                }
                if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["AddressLine6"].ToString()))
                {
                    txt_Address6.Text = dsCompany.Tables[0].Rows[0]["AddressLine6"].ToString();
                }
                if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["AddressLine7"].ToString()))
                {
                    txt_Address7.Text = dsCompany.Tables[0].Rows[0]["AddressLine7"].ToString();
                }
                if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["AddressLine8"].ToString()))
                {
                    txt_Address8.Text = dsCompany.Tables[0].Rows[0]["AddressLine8"].ToString();
                }
                if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["AddressLine9"].ToString()))
                {
                    txt_Address9.Text = dsCompany.Tables[0].Rows[0]["AddressLine9"].ToString();
                }
                if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["AddressLine10"].ToString()))
                {
                    txt_Address10.Text = dsCompany.Tables[0].Rows[0]["AddressLine10"].ToString();
                }
                if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["Email_ID"].ToString()))
                {
                    txt_Email_ID.Text = dsCompany.Tables[0].Rows[0]["Email_ID"].ToString();
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        #region SQL Injection Input
        if (SecureQueryString.IsQueryStringSecure(txt_Comapny_name.Text.ToString()) == false)
        {
            Response.Redirect("../Error.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }
        if (SecureQueryString.IsQueryStringSecure(txt_Designation.Text.ToString()) == false)
        {
            Response.Redirect("../Error.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }
        if (SecureQueryString.IsQueryStringSecure2(txt_Email_ID.Text.ToString()) == false)
        {
            Response.Redirect("../Error.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }

        if (SecureQueryString.IsQueryStringSecure(txt_Address1.Text.ToString()) == false)
        {
            Response.Redirect("../Error.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }
        if (SecureQueryString.IsQueryStringSecure(txt_Address2.Text.ToString()) == false)
        {
            Response.Redirect("../Error.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }
        if (SecureQueryString.IsQueryStringSecure(txt_Address3.Text.ToString()) == false)
        {
            Response.Redirect("../Error.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }
        if (SecureQueryString.IsQueryStringSecure(txt_Address4.Text.ToString()) == false)
        {
            Response.Redirect("../Error.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }
        if (SecureQueryString.IsQueryStringSecure(txt_Address5.Text.ToString()) == false)
        {
            Response.Redirect("../Error.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }
        if (SecureQueryString.IsQueryStringSecure(txt_Address6.Text.ToString()) == false)
        {
            Response.Redirect("../Error.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }
        if (SecureQueryString.IsQueryStringSecure(txt_Address7.Text.ToString()) == false)
        {
            Response.Redirect("../Error.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }
        if (SecureQueryString.IsQueryStringSecure(txt_Address8.Text.ToString()) == false)
        {
            Response.Redirect("../Error.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }
        if (SecureQueryString.IsQueryStringSecure(txt_Address9.Text.ToString()) == false)
        {
            Response.Redirect("../Error.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }
        if (SecureQueryString.IsQueryStringSecure(txt_Address10.Text.ToString()) == false)
        {
            Response.Redirect("../Error.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }

        #endregion

        object[] update = new object[15];

        update[0] = xssFilter(txt_Comapny_name.Text.ToString());
        update[1] = xssFilter(txt_Designation.Text.ToString());
        update[2] = xssFilter(txt_Email_ID.Text.ToString());
        update[3] = xssFilter(txt_Address1.Text.ToString());
        update[4] = xssFilter(txt_Address2.Text.ToString());
        update[5] = xssFilter(txt_Address3.Text.ToString());
        update[6] = xssFilter(txt_Address4.Text.ToString());
        update[7] = xssFilter(txt_Address5.Text.ToString());
        update[8] = xssFilter(txt_Address6.Text.ToString());
        update[9] = xssFilter(txt_Address7.Text.ToString());
        update[10] = xssFilter(txt_Address8.Text.ToString());
        update[11] = xssFilter(txt_Address9.Text.ToString());
        update[12] = xssFilter(txt_Address10.Text.ToString());
        update[13] = IpAddress();
        update[14] = "1";
        string str = objBCS.Online_BCS_UpdateCompanyInfo(update);
        if (str == "1")
        {
            Response.Redirect("CompanyInfo.aspx", false);
        }
        else
        {

        }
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