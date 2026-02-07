using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using ServiceProvider;
using System.Web.UI.HtmlControls;
using Microsoft.Security.Application;

public partial class EmployeePortal_Change_Password : System.Web.UI.Page
{
    #region Object Initialization
    jobportal objdal = new jobportal();
    IEmployeePortal_User objEmp = new EmployeePortal_User();
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            clear();
        }
    }

    #region Button Click Events
    //protected void btn_submit_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        object[] UpdatePassword = new object[5];
    //        UpdatePassword[0] = Session["Id"].ToString();
    //        UpdatePassword[1] = txt_old_pass.Text.ToString();
    //        UpdatePassword[2] = txt_new_pass.Text.ToString();
    //        UpdatePassword[3] = IpAddress();
    //        string Success = objEmp.Employee_UpdateUserLogin_ChagePassword(UpdatePassword);
    //        if (Success == "1")
    //        {
    //            clear();
    //            lbl_message.Text = "Password Changed Successfully";
    //            lbl_message.ForeColor = Color.Maroon;
    //            lbl_message.Visible = true;
    //        }
    //        else if (Success == "2")
    //        {
    //            lbl_message.Text = "Old Password Incorrect. please try again.";
    //            lbl_message.ForeColor = Color.Maroon;
    //            lbl_message.Visible = true;
    //        }
    //        else
    //        {
    //            lbl_message.Text = "Password must be different than last five password";
    //            lbl_message.ForeColor = Color.Maroon;
    //            lbl_message.Visible = true;
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        showError(ex.ToString());
    //    }
    //}
    #endregion

    #region Clear Data
    private void clear()
    {
        try
        {
            txt_old_pass.Text = string.Empty;
            txt_new_pass.Text = string.Empty;
            txt_con_pass.Text = string.Empty;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }
    #endregion

    #region Common Functions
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
    #endregion


    protected void btn_change_Click(object sender, EventArgs e)
    {
        try
        {
            if (!String.IsNullOrEmpty(txt_new_pass.Text))
            {
                object[] UpdatePassword = new object[5];
                UpdatePassword[0] = Session["Employee_Id"].ToString();
                UpdatePassword[1] = txt_old_pass.Text.ToString();
                UpdatePassword[2] = txt_new_pass.Text.ToString();
                UpdatePassword[3] = IpAddress();
                string Success = objEmp.Employee_UpdateUserLogin_ChagePassword(UpdatePassword);
                if (Success == "1")
                {
                    //lbl_message.Visible = true;
                    //lbl_message.Text = "Password Changed Successfully";
                    //lbl_message.ForeColor = Color.Maroon;                    
                    Response.Redirect("Dashboard.aspx", false);                  
                }
                else if (Success == "2")
                {
                    lbl_message.Text = "Old Password Incorrect. please try again.";
                    lbl_message.ForeColor = Color.Maroon;
                    lbl_message.Visible = true;
                }
                else
                {
                    lbl_message.Text = "Password must be different than last five password";
                    lbl_message.ForeColor = Color.Maroon;
                    lbl_message.Visible = true;
                }
                clear();
            }
            else
            {

            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
}