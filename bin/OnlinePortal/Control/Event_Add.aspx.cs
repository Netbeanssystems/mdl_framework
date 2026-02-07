using Com.MDL.Services;
using Microsoft.Security.Application;
using ServiceProvider;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class OnlinePortal_Control_Event_Add : OnlinePortalAdminSession
{
    IOnline_AdminLogin objAdmin = new Online_AdminLogin();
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
                    lbl_pagename1.Text = lbl_pagename.Text = "Update Event";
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
            #region Sql Injection for Input Field
            if (SecureQueryString.IsQueryStringSecure(txt_Employee_Id.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_Event_Name.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_Event_Date.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_Event_Time.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            #endregion

            object[] Data = new object[10];
            Data[0] = txt_Employee_Id.Text.ToString();
            Data[1] = txt_Event_Name.Text.ToString();
            Data[2] = objdal.DateConvert(txt_Event_Date.Text.ToString()); 
            Data[3] = txt_Event_Time.Text.ToString();
            Data[4] = IpAddress();
            if (Request.QueryString["ID"] != null)
            {
                Data[5] = objdal.Decode(Request.QueryString["ID"].ToString());
            }
            else
            {
                Data[5] = DBNull.Value;
            }
            string str = objAdmin.Online_InsertUpdate_Event(Data);
            if (str == "1")
            {
                ClearAll();
                lblMessage.Text = "Event Inserted Successfully";
                lblMessage.Visible = true;
            }
            else if (str == "2")
            {
                Response.Redirect("Event_List.aspx", false);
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
        try
        {
            if (Request.QueryString["ID"] != null)
            {
                string Where = " where Event_Id='" + objdal.Decode(Request.QueryString["ID"].ToString()) + "'";
                DataSet ds = objAdmin.Online_Get_Event(Where);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    txt_Employee_Id.Text = ds.Tables[0].Rows[0]["Employee_Id"].ToString();
                    txt_Event_Name.Text = ds.Tables[0].Rows[0]["Event_Name"].ToString();
                    txt_Event_Date.Text = ds.Tables[0].Rows[0]["Event_Date"].ToString();
                    txt_Event_Time.Text = ds.Tables[0].Rows[0]["Event_Time"].ToString();
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void ClearAll()
    {
        try
        {
            txt_Employee_Id.Text = string.Empty;
            txt_Event_Name.Text = string.Empty;
            txt_Event_Date.Text = string.Empty;
            txt_Event_Time.Text = string.Empty;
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