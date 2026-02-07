using Com.MDL.Services;
using DataProvider;
using Microsoft.Security.Application;
using ServiceProvider;
using System;
using System.Data;
using System.Web.UI;

public partial class BalanceConfirmation_Control_Add_balance_confirmation : Online_BCSAdminSession
{
    IOnline_BalanceConfirmation objBCS = new Online_BalanceConfirmation();
    jobportal objdal = new jobportal();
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
                if (Request.QueryString["ID"] != null)
                {
                    BindData();
                    btnSubmit.Text = "Update";
                    lbl_pagename1.Text = lbl_pagename.Text = "Update Balance Confirmation";
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
       
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            #region Sql injection input
            if (SecureQueryString.IsQueryStringSecure(txt_Vendor_Code.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_As_On_Date.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_Balance_Amount.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_Credit_Debit.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_Run_Date.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_Address01.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_Address02.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_Address03.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_Address04.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_Address05.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_Address06.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_Address07.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_Address08.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_Address09.Text.ToString()) == false)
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

            object[] insertdata = new object[20];

            insertdata[0] = xssFilter(txt_Vendor_Code.Text.ToString());
            insertdata[1] = xssFilter(txt_As_On_Date.Text.ToString().Replace("/","."));
            insertdata[2] = xssFilter(txt_Balance_Amount.Text.ToString());
            insertdata[3] = xssFilter(txt_Credit_Debit.Text.ToString());
            insertdata[4] = xssFilter(txt_Run_Date.Text.ToString().Replace("/", "."));
            insertdata[5] = xssFilter(txt_Address01.Text.ToString());
            insertdata[6] = xssFilter(txt_Address02.Text.ToString());
            insertdata[7] = xssFilter(txt_Address03.Text.ToString());
            insertdata[8] = xssFilter(txt_Address04.Text.ToString());
            insertdata[9] = xssFilter(txt_Address05.Text.ToString());
            insertdata[10] = xssFilter(txt_Address06.Text.ToString());
            insertdata[11] = xssFilter(txt_Address07.Text.ToString());
            insertdata[12] = xssFilter(txt_Address08.Text.ToString());
            insertdata[13] = xssFilter(txt_Address09.Text.ToString());
            insertdata[14] = xssFilter(txt_Address10.Text.ToString());
            insertdata[15] = IpAddress();
            insertdata[16] = Session["Id"].ToString();
            if (Request.QueryString["ID"] != null)
            {
                insertdata[17] = objdal.Decode(Request.QueryString["ID"].ToString());
            }
            else
            {
                insertdata[17] = DBNull.Value;
            }

            string str = objBCS.Online_BCS_InsertBalance_Confirmation(insertdata);
            if (str == "1")
            {
                ClearAll();
                lblMessage.Text = "Balance Confirmation Inserted Successfully";
                lblMessage.Visible = true;
            }
            else if (str == "2")
            {
                Response.Redirect("balance_confirmation_List.aspx", false);
            }
            else
            {
                lblMessage.Text = "Invalid request";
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
    private void BindData()
    {
        if (Request.QueryString["ID"] != null)
        {
            string Where = " where Balance_Id='" + objdal.Decode(Request.QueryString["ID"].ToString()) + "'";
            DataSet ds = objBCS.Online_BCS_Balance_ConfirmationList(Where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                txt_Vendor_Code.Text = ds.Tables[0].Rows[0]["Vendor_Code"].ToString();

                txt_As_On_Date.Text = ds.Tables[0].Rows[0]["As_On_Date"].ToString().Replace('.', '/');
                txt_Run_Date.Text = ds.Tables[0].Rows[0]["Run_Date"].ToString().Replace('.', '/');
                txt_Balance_Amount.Text = ds.Tables[0].Rows[0]["Balance_Amount"].ToString();
                txt_Credit_Debit.Text = ds.Tables[0].Rows[0]["Credit_Debit"].ToString();
                txt_Credit_Debit.Text = ds.Tables[0].Rows[0]["Credit_Debit"].ToString();

                txt_Address01.Text = ds.Tables[0].Rows[0]["Address01"].ToString();
                txt_Address02.Text = ds.Tables[0].Rows[0]["Address02"].ToString();
                txt_Address03.Text = ds.Tables[0].Rows[0]["Address03"].ToString();
                txt_Address04.Text = ds.Tables[0].Rows[0]["Address04"].ToString();
                txt_Address05.Text = ds.Tables[0].Rows[0]["Address05"].ToString();
                txt_Address06.Text = ds.Tables[0].Rows[0]["Address06"].ToString();
                txt_Address07.Text = ds.Tables[0].Rows[0]["Address07"].ToString();
                txt_Address08.Text = ds.Tables[0].Rows[0]["Address08"].ToString();
                txt_Address09.Text = ds.Tables[0].Rows[0]["Address09"].ToString();
                txt_Address10.Text = ds.Tables[0].Rows[0]["Address10"].ToString();

            }

        }
    }
    private void ClearAll()
    {
        try
        {
            txt_Vendor_Code.Text = string.Empty;
            txt_As_On_Date.Text = string.Empty;
            txt_Run_Date.Text = string.Empty;
            txt_Balance_Amount.Text = string.Empty;
            txt_Credit_Debit.Text = string.Empty;
            txt_Credit_Debit.Text = string.Empty;

            txt_Address01.Text = string.Empty;
            txt_Address02.Text = string.Empty;
            txt_Address03.Text = string.Empty;
            txt_Address04.Text = string.Empty;
            txt_Address05.Text = string.Empty;
            txt_Address06.Text = string.Empty;
            txt_Address07.Text = string.Empty;
            txt_Address08.Text = string.Empty;
            txt_Address09.Text = string.Empty;
            txt_Address10.Text = string.Empty;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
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