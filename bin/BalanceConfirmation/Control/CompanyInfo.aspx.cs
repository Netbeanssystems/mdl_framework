using Com.MDL.Services;
using ServiceProvider;
using System;
using System.Data;
using System.Web.UI;
using Microsoft.Security.Application;

public partial class BalanceConfirmation_Control_CompanyInfo : Online_BCSAdminSession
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
                    lbl_Comapny_name.Text =dsCompany.Tables[0].Rows[0]["Comapny_name"].ToString();
                }
                else
                {
                    lbl_Comapny_name.Text = "NA";
                }
                if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["Designation"].ToString()))
                {
                    lbl_Designation.Text = dsCompany.Tables[0].Rows[0]["Designation"].ToString();
                }
                else
                {
                    lbl_Designation.Text = "NA";
                }

                if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["AddressLine1"].ToString()))
                {
                    lbl_Address1.Text = dsCompany.Tables[0].Rows[0]["AddressLine1"].ToString();
                }
                else
                {
                    lbl_Address1.Text = "NA";
                }
                if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["AddressLine2"].ToString()))
                {
                    lbl_Address2.Text = dsCompany.Tables[0].Rows[0]["AddressLine2"].ToString();
                }
                else
                {
                    lbl_Address2.Text = "NA";
                }
                if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["AddressLine3"].ToString()))
                {
                    lbl_Address3.Text = dsCompany.Tables[0].Rows[0]["AddressLine3"].ToString();
                }
                else
                {
                    lbl_Address3.Text = "NA";
                }
                if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["AddressLine4"].ToString()))
                {
                    lbl_Address4.Text = dsCompany.Tables[0].Rows[0]["AddressLine4"].ToString();
                }
                else
                {
                    lbl_Address4.Text = "NA";
                }
                if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["AddressLine5"].ToString()))
                {
                    lbl_Address5.Text = dsCompany.Tables[0].Rows[0]["AddressLine5"].ToString();
                }
                else
                {
                    lbl_Address5.Text = "NA";
                }
                if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["AddressLine6"].ToString()))
                {
                    lbl_Address6.Text = dsCompany.Tables[0].Rows[0]["AddressLine6"].ToString();
                }
                else
                {
                    lbl_Address6.Text = "NA";
                }
                if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["AddressLine7"].ToString()))
                {
                    lbl_Address7.Text = dsCompany.Tables[0].Rows[0]["AddressLine7"].ToString();
                }
                else
                {
                    lbl_Address7.Text = "NA";
                }
                if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["AddressLine8"].ToString()))
                {
                    lbl_Address8.Text = dsCompany.Tables[0].Rows[0]["AddressLine8"].ToString();
                }
                else
                {
                    lbl_Address8.Text = "NA";
                }
                if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["AddressLine9"].ToString()))
                {
                    lbl_Address9.Text = dsCompany.Tables[0].Rows[0]["AddressLine9"].ToString();
                }
                else
                {
                    lbl_Address9.Text = "NA";
                }
                if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["AddressLine10"].ToString()))
                {
                    lbl_Address10.Text = dsCompany.Tables[0].Rows[0]["AddressLine10"].ToString();
                }
                else
                {
                    lbl_Address10.Text = "NA";
                }
                if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["Email_ID"].ToString()))
                {
                    lbl_Email_ID.Text = dsCompany.Tables[0].Rows[0]["Email_ID"].ToString();
                }
                else
                {
                    lbl_Email_ID.Text = "NA";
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