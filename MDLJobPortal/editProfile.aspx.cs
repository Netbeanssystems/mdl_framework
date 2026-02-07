using System;
using System.Data;
using System.Web.UI;
using Com.MDL.Services;
using ServiceProvider;

public partial class MDLJobPortal2016_editProfile : JobPortalUserSession
{
    jobportal objdal = new jobportal();
    IJob_Admin objJob = new Job_Admin();
    IValidate val = new Validate();
    IJob_User obj_JobUser = new Job_User();
    string succcess = "";
    string resume = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["Login_id"] != null)
            {

            }
            else
            {
                Response.Redirect("logout.aspx", false);
                return;
            }

            if (!IsPostBack)
            {
                if (Session["reg_id"] != null)
                {
                    BindUserData();
					
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected override void OnLoad(EventArgs e){
		Page.Title="Edit Profile :: Job Application :: MDL Job Portal :: Mazagon Dock Limited";
		base.OnLoad(e);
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

    public void BindUserData()
    {
        try
        {
            string reg_id = Session["reg_id"].ToString();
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

    protected void btn_Update_Click(object sender, EventArgs e)
    {
        try
        {

            if (txt_alternate_email.Text.ToString() == "" || txt_alternate_email.Text.ToString() != txt_primary_email.Text.ToString())
            {
                if (txt_alternate_mobile_no.Text.ToString() == "" || txt_alternate_mobile_no.Text.ToString() != txt_mobile_no.Text.ToString())
                {
                    updateUserData();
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
            //string cc = "mdlrec@mazagaondock.gov.in";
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

    private void updateUserData()
    {
        try
        {
            object[] Updatedata = new object[15];

            Updatedata[0] = ddl_salutation.SelectedItem.ToString();

            Updatedata[1] = val.OnlyValid(txt_first_name.Text.ToString());
            Updatedata[2] = val.OnlyValid(txt_middle_name.Text.ToString());
            Updatedata[3] = val.OnlyValid(txt_last_name.Text.ToString());

            Updatedata[4] = objdal.DateConvert(txt_date_of_birth.Text.ToString());
            Updatedata[5] = val.OnlyValid(ddl_gender.SelectedItem.ToString());

            Updatedata[6] = txt_primary_email.Text.ToString();
            Updatedata[7] = txt_alternate_email.Text.ToString();
            Updatedata[8] = txt_mobile_no.Text.ToString();
            Updatedata[9] = txt_alternate_mobile_no.Text.ToString();

            Updatedata[10] = val.OnlyValid(IpAddress());
            Updatedata[11] = val.OnlyValid(Session["reg_id"].ToString());
            Updatedata[12] = rbtnPhysicalDisable.SelectedValue.ToString();
            string succcess = obj_JobUser.Update_user_registration(Updatedata);

            if (succcess != null)
            {
                msg_alt_email.Visible = false;
                msg_alt_mob.Visible = false;

                ShowMsg.InnerHtml = "<i class=\"fa fa-check-circle\"></i>" + " " + "Success : Profile has been updated successfully. ";  //Added for IAAP 23.12.25
				ShowMsg.Attributes.Add("role","status"); //Added for IAAP 23.12.25
            }
            else
            {
                ShowMsg.InnerHtml = "<i class=\"fa fa-exclamation-circle\"></i>" + " " + "Error : Profile is not updated";  //Added for IAAP 23.12.25
				ShowMsg.Attributes.Add("style","color:red");  //Added for IAAP 23.12.25
				ShowMsg.Attributes.Add("role","alert"); //Added for IAAP 23.12.25
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
}