using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Com.MDL.Services;
using System.Web;
public partial class MDLJobPortal2016_control_technical_panal : JobPortalAdminSession
{
    jobportal objdal = new jobportal();
    Job_Admin objAdmin = new Job_Admin();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["User_id"] == null)
            {
                Response.Redirect("logout.aspx", false);
            }

            #region check sql injection
            string pageurl = HttpContext.Current.Request.Url.AbsoluteUri;
            bool pageurlsts = SecureQueryString.IsQueryStringSecure(pageurl);
                  //if (pageurlsts == false)
            //{
            //    HttpContext.Current.Response.Redirect("~/Error.aspx", false);
            //    return;
            //}
            //if (Request.QueryString != null)
            //{
            //    bool sts = SecureQueryString.IsQueryStringSecure(Request.QueryString.ToString());
            //    if (sts == false)
            //    {
            //        HttpContext.Current.Response.Redirect("~/Error.aspx", false);
            //        return;
            //    }
            //}
            #endregion

            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                {
                    string de_id = objdal.Decode(Request.QueryString["id"]);
                    string job_title = (Request.QueryString["title"].ToString());
                    string mess_title = objdal.Decode(Request.QueryString["title"].ToString());

                    BindDropdown();
                    Bind_Technical_Panal_Info_By_Id();
                }
                else
                {
                    txt_userName.Text = string.Empty;
                    txt_Password.Text = string.Empty;
                    BindDropdown();
                }
                FillCaptcha();
                //txt_login_verify_code.Text = CreateRandomtext(4);
               // Session["captcha"] = txt_login_verify_code.Text;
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

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            #region Security

            if (Session["captcha"].ToString() != txt_login_verify.Text)
            {
                lblMessage.Text = "Invalid Captcha!";
                lblMessage.Visible = true;
                FillCaptcha();
                //txt_login_verify_code.Text = CreateRandomtext(4);
                //Session["captcha"] = txt_login_verify_code.Text;
                return;
            }
            #endregion

            bool IsInoutSecure1 = SecureQueryString.IsQueryStringSecure2(txt_name.Text.ToString());
            if (IsInoutSecure1 == false)
            {
                HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                return;
            }
            bool IsInoutSecure2 = SecureQueryString.IsQueryStringSecure2(txt_employeeId.Text.ToString());
            if (IsInoutSecure2 == false)
            {
                HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                return;
            }
            bool IsInoutSecure3 = SecureQueryString.IsQueryStringSecure2(txt_userName.Text.ToString());
            if (IsInoutSecure3 == false)
            {
                HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                return;
            }

            object[] insertdata = new object[14];

            if (!string.IsNullOrEmpty(txt_name.Text.ToString()))
            {
                insertdata[0] = txt_name.Text.ToString();
            }
            else
            {
                insertdata[0] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_employeeId.Text.ToString()))
            {
                insertdata[1] = txt_employeeId.Text.ToString().Trim();
            }
            else
            {
                insertdata[1] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_emailId.Text.ToString()))
            {
                insertdata[2] = txt_emailId.Text.ToString().Trim();
            }
            else
            {
                insertdata[2] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_userName.Text.ToString()))
            {
                insertdata[3] = txt_userName.Text.ToString().Trim();
            }
            else
            {
                insertdata[3] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_Password.Text.ToString()))
            {
                insertdata[4] = txt_Password.Text.ToString();
            }
            else
            {
                insertdata[4] = DBNull.Value;
            }
            insertdata[5] = IpAddress().ToString();

            if (ddlLoginCategary.SelectedValue.ToString() != "0")
            {
                insertdata[6] = ddlLoginCategary.SelectedValue.ToString();
            }
            else
            {
                insertdata[6] = DBNull.Value;
            }
            if (Request.QueryString["id"] != null)
            {
                insertdata[7] = objdal.Decode(Request.QueryString["id"].ToString());
            }
            else
            {
                insertdata[7] = DBNull.Value;
            }

            insertdata[8] = rbtnExecutive.SelectedValue.ToString();
            insertdata[9] = txt_name_hindi.Text.ToString();
            insertdata[10] = txt_Designation.Text.ToString();
            insertdata[11] = txt_Designation_hindi.Text.ToString();
            insertdata[12] = txt_Details.Text.ToString();
            insertdata[13] = txt_Details_hindi.Text.ToString();

            string succcess = objAdmin.InsetTechnicalPanalInfo(insertdata);
            if (succcess != "0")
            {
                if (Request.QueryString["id"] != null)
                {
                    clear();
                    lblMessage.Visible = true;
                    if (chk_sendMail.Checked)
                    {
                        generate_mail(succcess);
                    }
                    lblMessage.Text = "Updated Successfully";
                  
                }
                else
                {
                    clear();
                    lblMessage.Visible = true;
                    if (chk_sendMail.Checked)
                    {
                        generate_mail(succcess);
                    }
                    lblMessage.Text = "Inserted Successfully";
                   
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void clear()
    {
        try
        {
            ddlLoginCategary.ClearSelection();
            txt_name.Text = string.Empty;
            txt_employeeId.Text = string.Empty;
            txt_emailId.Text = string.Empty;
            txt_userName.Text = string.Empty;
            string pass = "";
            txt_Password.Attributes["value"] = pass.ToString();
            txt_ConfirmPassword.Attributes["value"] = pass.ToString();
            txt_login_verify.Text = string.Empty;
            txt_name_hindi.Text = string.Empty;
            txt_Designation.Text = string.Empty;
            txt_Designation_hindi.Text = string.Empty;
            txt_Details.Text = string.Empty;
            txt_Details_hindi.Text = string.Empty;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void checkMemberSession()
    {
        try
        {
            if (Session["User_id"] == null)
            {
                Response.Redirect("logout.aspx", false);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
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

    private void Bind_Technical_Panal_Info_By_Id()
    {
        try
        {
            txt_employeeId.Enabled = false;
            txt_emailId.Enabled = false;
            txt_userName.Enabled = false;

            string id = objdal.Decode(Request.QueryString["id"].ToString());
            DataSet Ds_TechnicalPanalInfo = objAdmin.GetTechnical_Panal_Info_By_Id(objdal.Decode(Request.QueryString["id"].ToString()));

            if (!string.IsNullOrEmpty(Ds_TechnicalPanalInfo.Tables[0].Rows[0]["Employee_name"].ToString()))
            {
                txt_name.Text = Ds_TechnicalPanalInfo.Tables[0].Rows[0]["Employee_name"].ToString();
            }
            if (!string.IsNullOrEmpty(Ds_TechnicalPanalInfo.Tables[0].Rows[0]["Login_cat"].ToString()))
            {
                ddlLoginCategary.Items.FindByValue(Ds_TechnicalPanalInfo.Tables[0].Rows[0]["Login_cat"].ToString()).Selected = true;
            }
            if (!string.IsNullOrEmpty(Ds_TechnicalPanalInfo.Tables[0].Rows[0]["Employee_Id"].ToString()))
            {
                txt_employeeId.Text = Ds_TechnicalPanalInfo.Tables[0].Rows[0]["Employee_Id"].ToString();
            }
            if (!string.IsNullOrEmpty(Ds_TechnicalPanalInfo.Tables[0].Rows[0]["Email_Id"].ToString()))
            {
                txt_emailId.Text = Ds_TechnicalPanalInfo.Tables[0].Rows[0]["Email_Id"].ToString();
            }
            if (!string.IsNullOrEmpty(Ds_TechnicalPanalInfo.Tables[0].Rows[0]["Username"].ToString()))
            {
                txt_userName.Text = Ds_TechnicalPanalInfo.Tables[0].Rows[0]["Username"].ToString();
            }
            if (!string.IsNullOrEmpty(Ds_TechnicalPanalInfo.Tables[0].Rows[0]["Password_login"].ToString()))
            {
                string pass = Ds_TechnicalPanalInfo.Tables[0].Rows[0]["Password_login"].ToString();
                txt_Password.Attributes["value"] = pass.ToString();
                txt_ConfirmPassword.Attributes["value"] = pass.ToString();
            }
            if (!string.IsNullOrEmpty(Ds_TechnicalPanalInfo.Tables[0].Rows[0]["IsExecutive"].ToString()))
            {
                rbtnExecutive.Items.FindByValue(Ds_TechnicalPanalInfo.Tables[0].Rows[0]["IsExecutive"].ToString()).Selected = true;
            }
            if (!string.IsNullOrEmpty(Ds_TechnicalPanalInfo.Tables[0].Rows[0]["Employee_name_hindi"].ToString()))
            {
                txt_name_hindi.Text = Ds_TechnicalPanalInfo.Tables[0].Rows[0]["Employee_name_hindi"].ToString();
            }
            if (!string.IsNullOrEmpty(Ds_TechnicalPanalInfo.Tables[0].Rows[0]["Designation"].ToString()))
            {
                txt_Designation.Text = Ds_TechnicalPanalInfo.Tables[0].Rows[0]["Designation"].ToString();
            }
            if (!string.IsNullOrEmpty(Ds_TechnicalPanalInfo.Tables[0].Rows[0]["Designation_hindi"].ToString()))
            {
                txt_Designation_hindi.Text = Ds_TechnicalPanalInfo.Tables[0].Rows[0]["Designation_hindi"].ToString();
            }
            if (!string.IsNullOrEmpty(Ds_TechnicalPanalInfo.Tables[0].Rows[0]["Employee_Details"].ToString()))
            {
                txt_Details.Text = Ds_TechnicalPanalInfo.Tables[0].Rows[0]["Employee_Details"].ToString();
            }
            if (!string.IsNullOrEmpty(Ds_TechnicalPanalInfo.Tables[0].Rows[0]["Employee_Details_hindi"].ToString()))
            {
                txt_Details_hindi.Text = Ds_TechnicalPanalInfo.Tables[0].Rows[0]["Employee_Details_hindi"].ToString();
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void generate_mail(string id)
    {
        try
        {
            string strbody = "";
            string To = txt_emailId.Text.ToString().Trim();
            string cc = ConfigurationManager.AppSettings["CC"].ToString();
            string from = ConfigurationManager.AppSettings["from"].ToString();
            string subject = "MAZAGON DOCK SHIPBUILDERS LIMITED - Technical Panel";
            strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
            strbody += "<b>Dear " + txt_name.Text.ToString() + "</b></font> <br /><br />";
            strbody += "We create your technical panel credentials are as follow : ";
            strbody += "<br><br><b> User Name : </b>" + txt_userName.Text.ToString() + " <br /><br /><b> Password : </b>" + txt_Password.Text.ToString() + "<br /></td></tr><tr><td><br><font color='#00008A' size='2' face='Verdana'>";
            strbody += "<br>Warm regards,<br><b>MAZAGON DOCK SHIPBUILDERS LIMITED</b><br /><br />";
            strbody += "<br /><strong><em>* This is system generated mail please do not reply back.</em></strong> </div></p><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'><hr>";
            strbody += "<br>Site Crafted & Cared by <a href='http://ikf.co.in' target='_blank'><font color='#990000'>ikf.co.in</a>";
            strbody += "</font>. For any technical problems please contact <a href='mailto:project@ikf.co.in'><font color='#990000'>IKF Web Master</font></font></a></td></tr></table>";
            objdal.sendMail(To, from, strbody, subject, cc);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindDropdown()
    {
        try
        {
            ddlLoginCategary.Items.Clear();
            DataSet ds = objAdmin.GetLoginCategary();
            ddlLoginCategary.Items.Add(new ListItem("Select", "0"));
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    ddlLoginCategary.Items.Add(new ListItem(dr["Login_cat"].ToString(), dr["Login_cat"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void txt_employeeId_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (Request.QueryString["id"] == null)
            {
                string employeeId = txt_employeeId.Text.ToString().Trim();
                DataSet dsTechnicalPanal = objAdmin.GetTechnicalPanalDetailByEmpId(employeeId);
                if (dsTechnicalPanal.Tables[0].Rows.Count > 0)
                {
                    txt_employeeId.Text = "";
                    lblMessage.Visible = true;
                    lblMessage.Text = "Employee ID=" + employeeId + " Already Registered";
                }
                else
                {
                    lblMessage.Visible = false;
                }
            }
            else
            {
                string TechPanalID = objdal.Decode(Request.QueryString["id"].ToString());

                if (!string.IsNullOrEmpty(txt_employeeId.Text.ToString()))
                {
                    string employeeId = txt_employeeId.Text.ToString().Trim();
                    DataSet dsTechnicalPanal = objAdmin.GetTechnicalPanalDetailByEmpId(employeeId);
                    if (dsTechnicalPanal.Tables[0].Rows.Count > 0)
                    {
                        if (TechPanalID != dsTechnicalPanal.Tables[0].Rows[0]["Id"].ToString())
                        {
                            txt_employeeId.Text = "";
                            lblMessage.Visible = true;
                            lblMessage.Text = "Employee ID=" + employeeId + " Already Registered";
                        }
                        else
                        {
                            lblMessage.Visible = false;
                        }
                    }
                    else
                    {
                        lblMessage.Visible = false;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void txt_userName_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (Request.QueryString["id"] == null)
            {
                string userName = txt_userName.Text.ToString().Trim();
                string Where = " Where ";
                Where += " Username='" + userName + "' AND ";
                Where += " Login_sts='APP' AND ";
                Where += " Login_del_sts='N' ";
                DataSet dsuserName = objAdmin.Get_mst_loginDetails(Where);
                if (dsuserName.Tables[0].Rows.Count > 0)
                {
                    //txt_userName.Text = "";
                    lblMessage.Visible = true;
                    lblMessage.Text = "User Name=" + userName + " Already available Select different User Name";
                }
                else
                {
                    lblMessage.Visible = false;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void txt_emailId_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (Request.QueryString["id"] == null)
            {
                string EmailID = txt_emailId.Text.ToString().Trim();
                string Where = " Where ";
                Where += " Email_Id='" + EmailID + "' AND ";
                Where += " Login_sts='APP' AND ";
                Where += " Login_del_sts='N' ";
                DataSet dsuserName = objAdmin.Get_mst_loginDetails(Where);
                if (dsuserName.Tables[0].Rows.Count > 0)
                {
                    txt_emailId.Text = "";
                    lblMessage.Visible = true;
                    lblMessage.Text = " Email ID =" + EmailID + " Already available Select different Email ID ";
                }
                else
                {
                    lblMessage.Visible = false;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public void FillCaptcha()
    {
        txt_login_verify.Text = "";
        Random res = new Random();
        String ran = "";
        string str = "abcdefghpqrstuvwxyzABCDEFGHIJKLMNOPXYZ1234567890@#$%$";
        int size = 6;
        for (int i = 0; i < size; i++)
        {
            int x = res.Next(str.Length);
            ran = ran + str[x];
        }
        string checkCode = ran;
        Session["captcha"] = ran;
        Image1.ImageUrl = "../GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();
    }

    public string CreateRandomtext(int passwordLength)
    {
        string allowedChars = "0123456789abcdefghijkmnopqrstuvwxyzABCDEFGHJKLMNOPQRSTUVWXYZ";
        char[] chars = new char[passwordLength];
        Random rd = new Random();

        for (int i = 0; i < passwordLength; i++)
        {
            chars[i] = allowedChars[rd.Next(0, allowedChars.Length)];
        }

        return new string(chars);
    }

}