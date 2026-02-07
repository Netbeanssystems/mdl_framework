using Com.MDL.Services;
using ServiceProvider;
using System;
using System.Data;
using System.Net;
using System.Web.UI;
using Microsoft.Security.Application;

public partial class BalanceConfirmation_Control_Template : System.Web.UI.Page
{
    IOnline_BalanceConfirmation objBCS = new Online_BalanceConfirmation();
    jobportal objdal = new jobportal();
    protected void Page_Load(object sender, EventArgs e)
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

        }
    }
    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        try
        {
            #region Sql injection input
            if (SecureQueryString.IsQueryStringSecure4_Template(txt_TemplateBody.Value.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            #endregion

            object[] Update = new object[6];
            Update[0] = ddlTemplateType.SelectedValue;
            Update[1] = WebUtility.HtmlEncode((txt_TemplateBody.Value).ToString());
            Update[2] = IpAddress();
            string str = objBCS.Online_BCS_UpdateTemplate(Update);
            if (str == "1")
            {
                lblMessage.Visible = true;
                lblMessage.Text = "Template Updated Successfully.";
                ClearAll();
            }
            else
            {
                lblMessage.Visible = true;
                lblMessage.Text = "Template Not Updated.";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void ddlTemplateType_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            lblMessage.Visible = false;
            if (ddlTemplateType.SelectedValue.ToString()!="0")
            {
                string Where = " where TemplateType='" + ddlTemplateType.SelectedValue.ToString() + "' and Status='APP' AND Del_sts='N'";
                DataSet ds = objBCS.Online_BCS_mst_Template_WhereClause(Where);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    ddlTemplateType.SelectedValue = ds.Tables[0].Rows[0]["TemplateType"].ToString();
                    txt_TemplateBody.Value = WebUtility.HtmlDecode(ds.Tables[0].Rows[0]["TemplateBody"].ToString());
                }
                else
                {
                    ddlTemplateType.SelectedValue = ds.Tables[0].Rows[0]["TemplateType"].ToString();
                    txt_TemplateBody.Value = WebUtility.HtmlDecode(string.Empty);
                }
            }
            else
            {
                ddlTemplateType.ClearSelection();
                txt_TemplateBody.Value = string.Empty;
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
    private void ClearAll()
    {
        ddlTemplateType.ClearSelection();
        txt_TemplateBody.Value = WebUtility.HtmlDecode(string.Empty);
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