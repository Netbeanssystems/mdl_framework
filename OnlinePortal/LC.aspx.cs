using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using ServiceProvider;
using Microsoft.Security.Application;

public partial class OnlinePortal_Control_LC : OnlinePortalUserSession
{
    #region Object Declaration
    jobportal objdal = new jobportal();
    IOnline_AdminLogin objAdm = new Online_AdminLogin();
    #endregion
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

            if (Session["reg_id"] != null)
            {
                BindData();
            }
            else
            {
                Response.Redirect("login.aspx", false);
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
            if (!string.IsNullOrEmpty(Session["reg_id"].ToString()))
            {
                DataSet dsUserDetails = objAdm.Online_GetUpdateContactRequestUserList(Search());
                if (dsUserDetails.Tables[0].Rows.Count > 0)
                {
                    lblDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
                    lblEmployeeName.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Full_Name"].ToString());
                    lblEmployeeCode.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_Id"].ToString());
                    lblAddress.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["PermanentAddress"].ToString());
                    lblMobileNumber.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["mobile_no"].ToString());
                    lblDesignation.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Designation"].ToString());
                    string ticketno = CreateRandomNumber(8);
                    object[] insertdata = new object[4];
                    insertdata[0] = Session["reg_id"].ToString(); 
                    insertdata[1] = ticketno;
                    insertdata[2] = IpAddress();
                    string msg = objAdm.Online_InsertLCDetails(insertdata);
                    lblTicketNo.Text = msg.ToString();
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public string CreateRandomNumber(int passwordLength)
    {
        string allowedChars = "0123456789";
        char[] chars = new char[passwordLength];
        Random rd = new Random();

        for (int i = 0; i < passwordLength; i++)
        {
            chars[i] = allowedChars[rd.Next(0, allowedChars.Length)];
        }

        return new string(chars);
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
            if (!string.IsNullOrEmpty(Session["reg_id"].ToString()))
            {
                where += "  dbo_mdl.tbl_Online_user_registration.reg_Id like " + Session["reg_id"].ToString() + " AND ";
            }

            where += " dbo_mdl.tbl_Online_user_registration.Del_Sts='N' ";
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