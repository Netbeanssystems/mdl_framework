using System;
using System.Data;
using System.Web.UI;
using Com.MDL.Services;
using ServiceProvider;

public partial class MDLJobPortal2016_control_editProfile : JobPortalAdminSession
{
    jobportal objdal = new jobportal();
    IJob_Admin objJob = new Job_Admin();

    IJob_User obj_JobUser = new Job_User();
    string succcess = "";
    string resume = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["reg_id1"] != null)
                {
                    BindUserDataAdminSide();

                }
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
    public void showError(string error)
    {
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    protected void btn_Update_Click(object sender, EventArgs e)
    {
        try
        {

            if (txt_alternate_email.Text.ToString() == "" || txt_alternate_email.Text.ToString() != txt_primary_email.Text.ToString())
            {
                if (txt_alternate_mobile_no.Text.ToString() == "" || txt_alternate_mobile_no.Text.ToString() != txt_mobile_no.Text.ToString())
                {

                    if (Request.QueryString["reg_id1"] != null)
                    {

                        if (txt_alternate_email.Text.ToString() == "" || txt_alternate_email.Text.ToString() != txt_primary_email.Text.ToString())
                        {
                            if (txt_alternate_mobile_no.Text.ToString() == "" || txt_alternate_mobile_no.Text.ToString() != txt_mobile_no.Text.ToString())
                            {
                                updateUserDatabyAdmin();
                                Response.Redirect("Registrations.aspx", false);
                            }
                            else
                            {

                                ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Alternate Mobile No must be different than primary Mobile No');", true);
                                return;


                            }
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Alternate Email Id must be different than primary Email Id');", true);
                            return;
                        }
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Alternate Mobile No must be different than primary Mobile No');", true);
                    return;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Alternate Email Id must be different than primary Email Id');", true);
                return;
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
            string cc = "vikas.dabade@ikf.co.in";
            string from = "mdlrec@mazagaondock.gov.in";
            string subject = "MAZAGON DOCK SHIPBUILDERS LIMITED Registration Mail";
            string validation = "http://development.ikf.in/mdl2016/MDLJobPortal2016/ValidationLink.aspx?id=" + objdal.Encode(id);
            strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
            strbody += "<b>Dear " + txt_first_name.Text.ToString() + " " + txt_last_name.Text.ToString() + "</b><br><br> Please <a href='" + validation + "' target='_blank'><font color='#990000'>Click here</a></font> to validate the email.<br /></td></tr><tr><td><br><font color='#00008A' size='2' face='Verdana'>";
            strbody += "<br>Warm regards,<br><b>MAZAGON DOCK SHIPBUILDERS LIMITED</b><br /><br />";
            strbody += "<br /><br /><strong><em>* This is system generated mail please do not reply back.</em></strong> </div></p><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'><hr>";
            strbody += "<br>Site Crafted & Cared by <a href='http://ikf.co.in' target='_blank'><font color='#990000'>ikf.co.in</a>";
            strbody += "</font>. For any technical problems please contact <a href='mailto:project@ikf.co.in'><font color='#990000'>IKF Web Master</font></font></a></td></tr></table>";

            // string str = objdal.Decode(id);

            objdal.sendMail(txt_primary_email.Text.ToString(), from, strbody, subject, cc);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    public void BindUserDataAdminSide()
    {
        try
        {
            string reg_id = objdal.Decode(Request.QueryString["reg_id1"]);
            DataSet ds = obj_JobUser.GetUserData(reg_id);
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["salutation"].ToString()))
                {
                    ddl_salutation.Items.FindByValue(ds.Tables[0].Rows[0]["salutation"].ToString()).Selected = true;
                }

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["gender"].ToString()))
                {

                    ddl_gender.Items.FindByValue(ds.Tables[0].Rows[0]["gender"].ToString()).Selected = true;
                }


                txt_first_name.Text = ds.Tables[0].Rows[0]["first_name"].ToString();
                txt_middle_name.Text = ds.Tables[0].Rows[0]["middle_name"].ToString();
                txt_last_name.Text = ds.Tables[0].Rows[0]["last_name"].ToString();

                txt_date_of_birth.Text = ds.Tables[0].Rows[0]["date_of_birth"].ToString();

                txt_primary_email.Text = ds.Tables[0].Rows[0]["primary_email"].ToString();
                txt_alternate_email.Text = ds.Tables[0].Rows[0]["alternate_email"].ToString();
                txt_mobile_no.Text = ds.Tables[0].Rows[0]["mobile_no"].ToString();
                txt_alternate_mobile_no.Text = ds.Tables[0].Rows[0]["alternate_mobile_no"].ToString();
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Person_With_Disability"].ToString()))
                {
                    rbtnPhysicalDisable.Items.FindByValue(ds.Tables[0].Rows[0]["Person_With_Disability"].ToString()).Selected = true;
                }

            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void updateUserDatabyAdmin()
    {
        try
        {
            object[] Updatedata = new object[50];

            Updatedata[0] = ddl_salutation.SelectedItem.ToString();
            Updatedata[1] = txt_first_name.Text.ToString();
            Updatedata[2] = txt_middle_name.Text.ToString();
            Updatedata[3] = txt_last_name.Text.ToString();

            Updatedata[4] = objdal.DateConvert(txt_date_of_birth.Text.ToString());
            Updatedata[5] = ddl_gender.SelectedItem.ToString();

            Updatedata[6] = txt_primary_email.Text.ToString();

            if (txt_alternate_email.Text.ToString() == "" || txt_alternate_email.Text.ToString() != txt_primary_email.Text.ToString())
            {
                if (txt_alternate_mobile_no.Text.ToString() == "" || txt_alternate_mobile_no.Text.ToString() != txt_mobile_no.Text.ToString())
                {
                    Updatedata[7] = txt_alternate_email.Text.ToString();
                    Updatedata[8] = txt_mobile_no.Text.ToString();
                    Updatedata[9] = txt_alternate_mobile_no.Text.ToString();
                    Updatedata[10] = IpAddress();
                    string reg_id = objdal.Decode(Request.QueryString["reg_id1"].ToString());
                    Updatedata[11] = reg_id;
                    Updatedata[12] = rbtnPhysicalDisable.SelectedValue.ToString();

                    string succcess = obj_JobUser.Update_user_registration(Updatedata);

                    if (succcess != null)
                    {

                        msg_alt_email.Visible = false;
                        msg_alt_mob.Visible = false;

                        ShowMsg.InnerHtml = "Updated Successfull. ";
                    }
                    else
                    {
                        ShowMsg.InnerHtml = "Not Updated";
                    }
                }
                else
                {
                    msg_alt_mob.InnerHtml = "Alternate Mobile No must be different than primary Mobile No";
                    msg_alt_email.Visible = false;
                }

            }
            else
            {
                msg_alt_email.InnerHtml = "Alternate Email Id must be different than primary Email Id";
            }
        }
        catch (Exception ex)
        {

            showError(ex.ToString());
        }
    }
}