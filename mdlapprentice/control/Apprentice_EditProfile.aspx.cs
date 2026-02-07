using System;
using System.Data;
using System.Web.UI;
using Com.MDL.Services;
using ServiceProvider;

public partial class MDLApprentice_control_Apprentice_EditProfile : ApprenticePortalAdminSession
{
    jobportal objdal = new jobportal();
    IApp_User obj_JobUser = new App_User();
    //IJob_User obj_JobUser = new Job_User();
    string succcess = "";
    string resume = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["reg_id"] != null)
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

                    if (Request.QueryString["reg_id"] != null)
                    {

                        if (txt_alternate_email.Text.ToString() == "" || txt_alternate_email.Text.ToString() != txt_primary_email.Text.ToString())
                        {
                            if (txt_alternate_mobile_no.Text.ToString() == "" || txt_alternate_mobile_no.Text.ToString() != txt_mobile_no.Text.ToString())
                            {
                                updateUserDatabyAdmin();
                                Response.Redirect("Apprentice_CandidateList.aspx", false);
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

    public void BindUserDataAdminSide()
    {
        try
        {
            string reg_id = objdal.Decode(Request.QueryString["reg_id"]);
            DataSet ds = obj_JobUser.App_User_GetUserData(reg_id);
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
                    string reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString());
                    Updatedata[11] = reg_id;
                    Updatedata[12] = rbtnPhysicalDisable.SelectedValue.ToString();

                    string succcess = obj_JobUser.App_Update_user_registration(Updatedata);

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