using System;
using System.Web.UI;
using Com.MDL.Services;


public partial class control_change_password : JobPortalUserSession
{
    biztbl_login obj_login = new biztbl_login();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");
    
            if (Session["User_id"] == null)
            {
                Response.Redirect("login.aspx",false);
                return;                
            }            
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
	
	protected override void OnLoad(EventArgs e){
		Page.Title="Change Password :: Job Application :: MDL Job Portal :: Mazagon Dock Limited";
		base.OnLoad(e);
	}

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            if (Page.IsValid)
            {
                obj_login.Id = Convert.ToInt32(Session["Id"].ToString());
                obj_login.Searchtbl_loginByID();
                if (obj_login.Dstbl_login.Tables[0].Rows.Count > 0)
                {
                    string password = obj_login.Dstbl_login.Tables[0].Rows[0]["Password_login"].ToString();
                    if (password == txt_old_pass.Text)
                    {
                        obj_login.Id = Convert.ToInt32(Session["Id"].ToString());
                        obj_login.Password_login = txt_new_pass.Text;
                        obj_login.Mod_on = DateTime.Now.ToString();
                        obj_login.Updatetbl_login_change_password();
                        if (obj_login.Success == 1)
                        {
                            lbl_message.Text = "Password Changed Successfully";
                        }
                        else
                        {
                            lbl_message.Text = "Password not Changed. please try again.";
                        }
                    }
                    else
                    {
                        lbl_message.Text = "Old password is not correct.";

                    }
                }

               
            }
            else
                return;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }

    public void showError(string error)
    {
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");

    }
}
