using System;
using System.Data;
using System.Web.UI;
using Com.MDL.Services;
using ServiceProvider;

public partial class MDLJobPortal2016_editProfile : OnlinePortalUserSession
{
    jobportal objdal = new jobportal();
    IJob_Admin objJob = new Job_Admin();

    IOnlinePortal_User objOnlinePortal = new OnlinePortal_User();
    string succcess = "";
    string resume = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            //if (Session["Login_id"] != null)
            //{

            //}
            //else
            //{
            //    Response.Redirect("logout.aspx", false);
            //    return;
            //}

            //if (Session["reg_id"] == null && Session["Employee_Id"] == null)
            //{
            //    Response.Redirect("Logout.aspx", false);
            //    Context.ApplicationInstance.CompleteRequest();
            //    return;
            //}

            if (!IsPostBack)
            {
                if (Session["Employee_Id"] != null)
                {
                    BindUserData();
                }
                else
                {
                    Response.Redirect("logout.aspx", false);
                    return;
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
    public void BindUserData()
    {
        try
        {
            string reg_id = Session["reg_id"].ToString();
            DataSet ds = objOnlinePortal.GetUserData(reg_id);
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
                
                txt_mobile_no.Text = ds.Tables[0].Rows[0]["mobile_no"].ToString();
                txt_alternate_mobile_no.Text = ds.Tables[0].Rows[0]["alternate_mobile_no"].ToString();
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Person_With_Disability"].ToString()))
                {
                    rbtnPhysicalDisable.Items.FindByValue(ds.Tables[0].Rows[0]["Person_With_Disability"].ToString()).Selected = true;
                }

                txtPAddress.Text = ds.Tables[0].Rows[0]["PermanentAddress"].ToString();

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["CorrespondenceAddress"].ToString()))
                {
                    txtCAddress.Text = ds.Tables[0].Rows[0]["CorrespondenceAddress"].ToString();
                }
                else
                {
                    txtCAddress.Text = "NA";
                }

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["alternate_email"].ToString()))
                {
                    txt_alternate_email.Text = ds.Tables[0].Rows[0]["alternate_email"].ToString();
                }
                else
                {
                    txt_alternate_email.Text = "NA";
                }

                txtLandlineNo.Text = ds.Tables[0].Rows[0]["LandlineNo"].ToString();
                txtDateOfRetirement.Text = ds.Tables[0].Rows[0]["DateOfRetirement"].ToString();
                txtPensionID.Text = ds.Tables[0].Rows[0]["PensionID"].ToString();
                txtAnnuityAmount.Text = ds.Tables[0].Rows[0]["AnnuityAmount"].ToString();
                txtCurrentRateOfInterest.Text = ds.Tables[0].Rows[0]["CurrentRateOfInterest"].ToString();
                txtCorpusAmount.Text = ds.Tables[0].Rows[0]["CorpusAmount"].ToString();

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Category"].ToString()))
                {
                    rbtnCategory.Items.FindByValue(ds.Tables[0].Rows[0]["Category"].ToString()).Selected = true;
                }

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["FamillyMembers"].ToString()))
                {
                    txtFamillyMembers.Text = ds.Tables[0].Rows[0]["FamillyMembers"].ToString();
                }
                else
                {
                    txtFamillyMembers.Text = "NA";
                }

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["UpdateRequest"].ToString()))
                {
                    if (ds.Tables[0].Rows[0]["UpdateRequest"].ToString() == "A")
                    {
                        ddl_salutation.Enabled = true;
                        ddl_gender.Enabled = true;
                        txt_first_name.Enabled = true;
                        txt_middle_name.Enabled = true;
                        txt_last_name.Enabled = true;
                        txt_date_of_birth.Enabled = true;
                        txt_primary_email.Enabled = true;
                        txt_mobile_no.Enabled = true;
                        txt_alternate_mobile_no.Enabled = true;
                        rbtnPhysicalDisable.Enabled = true;
                        txtPAddress.Enabled = true;
                        txtCAddress.Enabled = true;
                        txt_alternate_email.Enabled = true;
                        txtLandlineNo.Enabled = true;
                        txtDateOfRetirement.Enabled = true;
                        txtPensionID.Enabled = false;
                        txtAnnuityAmount.Enabled = true;
                        txtCurrentRateOfInterest.Enabled = true;
                        txtCorpusAmount.Enabled = true;
                        rbtnCategory.Enabled = true;
                        txtFamillyMembers.Enabled = true;
                        btn_update.Text = "Update Details";
                        hf_UpdateContactRequest.Value = "N";
                    }
                    else
                    {
                        if (ds.Tables[0].Rows[0]["UpdateRequest"].ToString() == "Y")
                        {
                            ShowMsg.InnerHtml = "Update Contact Details Request is Pending.";
                            div_Profile.Visible = false;
                        }
                        else
                        {
                            btn_update.Text = "Send Update Details Request";
                            hf_UpdateContactRequest.Value = "Y";
                        }
                    }
                }
                else
                {
                    btn_update.Text = "Send Update Details Request";
                    hf_UpdateContactRequest.Value = "Y";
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
            object[] Updatedata = new object[24];

            Updatedata[0] = ddl_salutation.SelectedItem.ToString();

            Updatedata[1] = txt_first_name.Text.ToString();
            Updatedata[2] = txt_middle_name.Text.ToString();
            Updatedata[3] = txt_last_name.Text.ToString();

            Updatedata[4] = objdal.DateConvert(txt_date_of_birth.Text.ToString());
            Updatedata[5] = ddl_gender.SelectedItem.ToString();

            Updatedata[6] = txt_primary_email.Text.ToString();
            Updatedata[7] = txt_alternate_email.Text.ToString();
            Updatedata[8] = txt_mobile_no.Text.ToString();
            Updatedata[9] = txt_alternate_mobile_no.Text.ToString();

            Updatedata[10] = IpAddress();
            Updatedata[11] = Session["reg_id"].ToString();
            Updatedata[12] = rbtnPhysicalDisable.SelectedValue.ToString();

            Updatedata[13] = txtPAddress.Text.ToString();

            if (!string.IsNullOrEmpty(txtCAddress.Text))
            {
                Updatedata[14] = txtCAddress.Text.ToString();
            }
            else
            {
                Updatedata[14] = DBNull.Value;
            }

            if (!string.IsNullOrEmpty(txtLandlineNo.Text))
            {
                Updatedata[15] = txtLandlineNo.Text.ToString();
            }
            else
            {
                Updatedata[15] = DBNull.Value;
            }

            Updatedata[16] = objdal.DateConvert(txtDateOfRetirement.Text.ToString());

            if (!string.IsNullOrEmpty(txtFamillyMembers.Text))
            {
                Updatedata[17] = txtFamillyMembers.Text.ToString();
            }
            else
            {
                Updatedata[17] = DBNull.Value;
            }

            Updatedata[18] = txtPensionID.Text.ToString();

            if (!string.IsNullOrEmpty(txtCorpusAmount.Text))
            {
                Updatedata[19] = txtCorpusAmount.Text.ToString();
            }
            else
            {
                Updatedata[19] = DBNull.Value;
            }

            if (!string.IsNullOrEmpty(txtAnnuityAmount.Text))
            {
                Updatedata[20] = txtAnnuityAmount.Text.ToString();
            }
            else
            {
                Updatedata[20] = DBNull.Value;
            }

            if (!string.IsNullOrEmpty(txtCurrentRateOfInterest.Text))
            {
                Updatedata[21] = txtCurrentRateOfInterest.Text.ToString();
            }
            else
            {
                Updatedata[21] = DBNull.Value;
            }

            Updatedata[22] = rbtnCategory.SelectedValue.ToString();
            Updatedata[23] = hf_UpdateContactRequest.Value.ToString();

            string succcess = objOnlinePortal.Update_user_registration(Updatedata);

            if (succcess != null)
            {
                if (hf_UpdateContactRequest.Value == "Y")
                {
                    ShowMsg.InnerHtml = "Update Request sent successfully. ";
                    div_Profile.Visible = false;
                }
                else
                {
                    ShowMsg.InnerHtml = "Profile Updated successfully. ";
                    div_Profile.Visible = false;
                }
            }
            else
            {
                ShowMsg.InnerHtml = "Profile Not Updated";
            }


        }
        catch (Exception ex)
        {

            showError(ex.ToString());
        }
    }

}