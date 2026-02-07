using System;
using System.Web.UI;
using Com.MDL.Services;

public partial class control_Validate_attempt : JobPortalAdminSession
{
	jobportal objdal = new jobportal();
    biztbl_login obj_login = new biztbl_login();
   
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            string de_id_code = Request.QueryString["id"];
            string id_code = objdal.Decode(de_id_code);
            string de_email_code = Request.QueryString["email"];
            string email_code = objdal.Decode(de_email_code);

            if (id_code != null && email_code != null)
            {
                obj_login.Id = id_code;
                obj_login.Searchtbl_loginByID();
                if (obj_login.Dstbl_login.Tables[0].Rows.Count > 0)
                {
                    Session["Attempt_count_User"] = "0";
                    obj_login.Id = Convert.ToInt32(obj_login.Dstbl_login.Tables[0].Rows[0]["Id"].ToString());
                    obj_login.Last_Attempt = DateTime.Now.ToString();
                    obj_login.Attempt_Count = "0";
                    obj_login.Updatetbl_login_attempt();
                    Response.Redirect("login.aspx",false);
                }
                else
                {
                    lbl_message.Text = "Invalid Link. Kindly Check your Link and try again.";
                }                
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

    public void showError(string error)
    {
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
}
