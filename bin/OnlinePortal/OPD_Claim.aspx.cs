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
public partial class OnlinePortal_OPD_Claim : OnlinePortalUserSession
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
                if (Session["reg_id"] != null)
                {
                    BindData();
                }
                else
                {
                    Response.Redirect("login.aspx", false);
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
            DataSet dsUserDetails = objJob.Online_GetEmployeeDetailsByWhereClause(Search());
            if (dsUserDetails.Tables[0].Rows.Count > 0)
            {
                txt_name.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Full_Name"].ToString());
                txt_name1.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Full_Name"].ToString());
                txt_name2.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Full_Name"].ToString());
                txt_emp_id.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_Id"].ToString());
                txt_emp_id1.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_Id"].ToString());
                txt_emp_id2.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_Id"].ToString());

                txt_Designation.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Designation"].ToString());
                txt_Designation1.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Designation"].ToString());
                txt_Designation2.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Designation"].ToString());

                txt_dof_retirement.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["DateOfRetirement"].ToString());
                txt_dof_retirement1.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["DateOfRetirement"].ToString());
                txt_dof_retirement2.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["DateOfRetirement"].ToString());
                txt_mobile_no.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["mobile_no"].ToString());
                txt_alt_mobile_no.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["alternate_mobile_no"].ToString());
                txt_email_id.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["primary_email"].ToString());
                txt_alternate_email_id.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["alternate_email"].ToString());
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

    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        try
        {
            #region sql injection for Input field
            if (SecureQueryString.IsQueryStringSecure(txt_Designation.Text.ToString()) == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_spouse_name.Text.ToString()) == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_name_of_child.Text.ToString()) == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_claim_period.Text.ToString()) == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_mobile_no.Text.ToString()) == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_alt_mobile_no.Text.ToString()) == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure2(txt_email_id.Text.ToString()) == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure2(txt_alternate_email_id.Text.ToString()) == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_bankname_n_address.Text.ToString()) == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_account_no.Text.ToString()) == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_ifsc_code.Text.ToString()) == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_micr_code.Text.ToString()) == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_bankname_n_address1.Text.ToString()) == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_account_no1.Text.ToString()) == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_ifsc_code1.Text.ToString()) == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_micr_code1.Text.ToString()) == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_Designation1.Text.ToString()) == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_Rs_English.Text.ToString()) == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_Rs_Words.Text.ToString()) == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_FromPeriod.Text.ToString()) == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_ToPeriod.Text.ToString()) == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_Designation2.Text.ToString()) == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_Rs_English1.Text.ToString()) == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_Rs_Words1.Text.ToString()) == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_FromPeriod1.Text.ToString()) == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_ToPeriod1.Text.ToString()) == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            #endregion

            object[] insertdata = new object[38];

            insertdata[0] = xssFilter(txt_name.Text.ToString());
            insertdata[1] = xssFilter(txt_emp_id.Text.ToString());
            insertdata[2] = objdal.DateConvert(xssFilter(txt_dof_retirement.Text.ToString()));
            insertdata[3] = xssFilter(txt_Designation.Text.ToString());

            if (!string.IsNullOrEmpty(txt_spouse_name.Text))
            {
                insertdata[4] = xssFilter(txt_spouse_name.Text.ToString());
            }
            else
            {
                insertdata[4] = "NA";
            }

            if (!string.IsNullOrEmpty(txt_name_of_child.Text))
            {
                insertdata[5] = xssFilter(txt_name_of_child.Text.ToString());
            }
            else
            {
                insertdata[5] = "NA";
            }

            insertdata[6] = xssFilter(txt_claim_period.Text.ToString());

            insertdata[7] = xssFilter(txt_mobile_no.Text.ToString());
            insertdata[8] = xssFilter(txt_alt_mobile_no.Text.ToString());
            insertdata[9] = xssFilter(txt_email_id.Text.ToString());

            insertdata[10] = xssFilter(txt_alternate_email_id.Text.ToString());
            insertdata[11] = xssFilter(txt_bankname_n_address.Text.ToString());
            insertdata[12] = xssFilter(txt_account_no.Text.ToString());

            insertdata[13] = xssFilter(txt_ifsc_code.Text.ToString());
            if (!string.IsNullOrEmpty(txt_micr_code.Text))
            {
                insertdata[14] = xssFilter(txt_micr_code.Text.ToString());
            }
            else
            {
                insertdata[14] = DBNull.Value;
            }

            if (!string.IsNullOrEmpty(txt_bankname_n_address1.Text))
            {
                insertdata[15] = xssFilter(txt_bankname_n_address1.Text.ToString());
            }
            else
            {
                insertdata[15] = DBNull.Value;
            }

            insertdata[16] = xssFilter(txt_account_no1.Text.ToString());

            if (!string.IsNullOrEmpty(txt_ifsc_code1.Text))
            {
                insertdata[17] = xssFilter(txt_ifsc_code1.Text.ToString());
            }
            else
            {
                insertdata[17] = DBNull.Value;
            }

            insertdata[18] = xssFilter(txt_micr_code1.Text.ToString());

            if (!string.IsNullOrEmpty(txt_name1.Text))
            {
                insertdata[19] = xssFilter(txt_name1.Text.ToString());
            }
            else
            {
                insertdata[19] = DBNull.Value;
            }

            if (!string.IsNullOrEmpty(txt_emp_id1.Text))
            {
                insertdata[20] = xssFilter(txt_emp_id1.Text.ToString());
            }
            else
            {
                insertdata[20] = DBNull.Value;
            }

            insertdata[21] = objdal.DateConvert(txt_dof_retirement1.Text.ToString());
            insertdata[22] = xssFilter(txt_Designation1.Text.ToString());
            insertdata[23] = xssFilter(txt_Rs_English.Text.ToString());
            insertdata[24] = xssFilter(txt_Rs_Words.Text.ToString());
            insertdata[25] = objdal.DateConvert(xssFilter(txt_FromPeriod.Text.ToString()));
            insertdata[26] = objdal.DateConvert(xssFilter(txt_ToPeriod.Text.ToString()));
            insertdata[27] = xssFilter(txt_name2.Text.ToString());
            insertdata[28] = xssFilter(txt_emp_id2.Text.ToString());
            insertdata[29] = objdal.DateConvert(xssFilter(txt_dof_retirement2.Text.ToString()));
            insertdata[30] = xssFilter(txt_Designation2.Text.ToString());
            insertdata[31] = xssFilter(txt_Rs_English1.Text.ToString());
            insertdata[32] = xssFilter(txt_Rs_Words1.Text.ToString());
            insertdata[33] = objdal.DateConvert(xssFilter(txt_FromPeriod1.Text.ToString()));
            insertdata[34] = objdal.DateConvert(xssFilter(txt_ToPeriod1.Text.ToString()));
            insertdata[35] = InsertFile();
            insertdata[36] = IpAddress();

            if (Session["reg_id"] != null)
            {
                insertdata[37] = Session["reg_id"].ToString();
            }
            else
            {
                Response.Redirect("login.aspx", false);
            }

            succcess = objOnlinePortal.Online_Insert_OPD_Claims(insertdata);
            if (succcess == "1")
            {
                ShowMsg.InnerHtml = "OPD Claim is sent to the admin for the approval.";
                cleardata();
            }
            else
            {
                ShowMsg.InnerHtml = "There should be at least 6 months gap between previous and current OPD Claim.";
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('There should be at least 6 months gap between previous and current OPD Claim.');", true);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void cleardata()
    {
        txt_name.Text = string.Empty;
        txt_emp_id.Text= string.Empty;
        txt_dof_retirement.Text.ToString();
        txt_Designation.Text= string.Empty;
        txt_spouse_name.Text= string.Empty;
        txt_name_of_child.Text= string.Empty;
        txt_claim_period.Text= string.Empty;
        txt_mobile_no.Text= string.Empty;
        txt_alt_mobile_no.Text= string.Empty;
        txt_email_id.Text= string.Empty;

        txt_alternate_email_id.Text= string.Empty;
        txt_bankname_n_address.Text= string.Empty;
        txt_account_no.Text= string.Empty;

        txt_ifsc_code.Text= string.Empty;
        txt_micr_code.Text= string.Empty;
        txt_bankname_n_address1.Text= string.Empty;
        txt_account_no1.Text= string.Empty;
        txt_ifsc_code1.Text= string.Empty;
        txt_micr_code1.Text= string.Empty;
        txt_name1.Text= string.Empty;
        txt_emp_id1.Text= string.Empty;

        txt_dof_retirement1.Text.ToString();
        txt_Designation1.Text= string.Empty;
        txt_Rs_English.Text= string.Empty;
        txt_Rs_Words.Text= string.Empty;
        txt_FromPeriod.Text = string.Empty;
        txt_ToPeriod.Text = string.Empty;
        txt_name2.Text= string.Empty;
        txt_emp_id2.Text= string.Empty;
        txt_dof_retirement2.Text = string.Empty;
        txt_Designation2.Text= string.Empty;
        txt_Rs_English1.Text= string.Empty;
        txt_Rs_Words1.Text = string.Empty;
        txt_FromPeriod1.Text = string.Empty;
        txt_ToPeriod1.Text = string.Empty;

        
    }

    public string InsertFile()
    {
        string FileName = "";
        try
        {
            if (!string.IsNullOrEmpty(fu_emp_sign.FileName))
            {
                string filepath = Server.MapPath(ConfigurationManager.AppSettings["RetiredExecutiveOPD_Signature"].ToString());
                HttpFileCollection UploadFiles = Request.Files;

                for (int i = 0; i < UploadFiles.Count; i++)
                {
                    if (UploadFiles.GetKey(i).Contains("fu_emp_sign"))
                    {
                        HttpPostedFile UserPostedFile = UploadFiles[i];
                        string Extension = Path.GetExtension(UserPostedFile.FileName);

                        if (Extension == ".JPG" || Extension == ".jpg" || Extension == ".JPEG" || Extension == ".jpeg" || Extension == ".png" || Extension == ".PNG")
                        {
                            DateTime dt = DateTime.Now;
                            string date = dt.ToString();
                            date = date.ToString().Replace("/", "");
                            date = date.ToString().Replace(":", "");
                            date = date.ToString().Replace(" ", "");
                            FileName = date + "_" + System.IO.Path.GetFileName(UserPostedFile.FileName.ToString().Replace(" ", ""));
                            UserPostedFile.SaveAs(filepath + "\\" + FileName.ToString());
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('Enter Valid file.');", true);
                        }

                    }
                }
            }
            else
            {
                FileName = string.Empty;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return FileName;
    }

    private string Search()
    {
        string where = "";
        try
        {
            if (Session["reg_id"] != null)
            {
                where += "  dbo_mdl.tbl_Online_user_registration.reg_Id like " + Session["reg_id"].ToString() + " AND ";
            }
            else
            {
                Response.Redirect("login.aspx", false);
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