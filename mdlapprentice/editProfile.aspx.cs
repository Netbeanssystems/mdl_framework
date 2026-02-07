using System;
using System.Data;
using System.Web.UI;
using Com.MDL.Services;
using ServiceProvider;

public partial class MDLJobPortal2016_editProfile : ApprenticePortalUserSession
{
    jobportal objdal = new jobportal(); 
    IApp_User objApp = new App_User(); 
    IValidate objval = new Validate();
    string succcess = ""; 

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
		Page.Title="Edit Profile :: Job Application :: MDL Apprentice Portal :: Mazagon Dock Limited";
		base.OnLoad(e);
	}

    public void BindUserData()
    {
        try
        {
            string reg_id = Session["reg_id"].ToString();
            DataSet ds = objApp.App_User_GetUserData(reg_id);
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
                txt_date_of_birth.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["date_of_birth"].ToString()).ToString("dd/MM/yyyy");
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

    private void updateUserData()
    {
        try
        {
            object[] Updatedata = new object[8]; 
            Updatedata[0] = objval.OnlyValid(txt_first_name.Text.ToString());
            Updatedata[1] = objval.OnlyValid(txt_middle_name.Text.ToString());
            Updatedata[2] = objval.OnlyValid(txt_last_name.Text.ToString());  
            Updatedata[3] = objval.OnlyValid(txt_alternate_email.Text.ToString());
            Updatedata[4] = objval.OnlyValid(txt_mobile_no.Text.ToString());
            Updatedata[5] = objval.OnlyValid(txt_alternate_mobile_no.Text.ToString()); 
            Updatedata[6] = IpAddress();
            Updatedata[7] = Session["reg_id"].ToString();
            string succcess = objApp.App_Update_UserRegistration(Updatedata); 
            if (succcess != null)
            {
                msg_alt_email.Visible = false;
                msg_alt_mob.Visible = false;
                ShowMsg.InnerHtml = "<i class=\"fa fa-check-circle\"></i>" + " " + "Success : Profile has been updated successfully. ";
				ShowMsg.Attributes.Add("role","status"); //Added for IAAP 23.12.25
            }
            else
            {
                ShowMsg.InnerHtml = "<i class=\"fa fa-exclamation-circle\"></i>" + " " + "Error : Profile is not updated";
				ShowMsg.Attributes.Add("style","color:red");  //Added for IAAP 23.12.25
				ShowMsg.Attributes.Add("role","alert"); //Added for IAAP 23.12.25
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
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

}