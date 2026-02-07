using Com.MDL.Services;
using ServiceProvider;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
public partial class MDLJobPortal_JoiningForm : JobPortalUserSession
{
    jobportal objdal = new jobportal();
    IJob_User obj_JobUser = new Job_User();
    IJob_Admin objJob = new Job_Admin();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {

                if (Request.QueryString["reg_id"] != null && Request.QueryString["id"] != null)
                {
                    string Where = "  Where  ";
                    Where += "  dbo_mdl.tbl_Job_Applicants.Id='" + objdal.Decode(Request.QueryString["id"]) + "'  and ";
                    Where += "  dbo_mdl.tbl_Job_Applicants.reg_Id='" + objdal.Decode(Request.QueryString["reg_Id"]) + "' ";
                    Where += "  and  dbo_mdl.tbl_Job_Applicants.Status='APP' and  dbo_mdl.tbl_Job_Applicants.Del_Sts='N'  ";
                    DataSet ds = objJob.GetApplicantFeesDetails(Where);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        if (ds.Tables[0].Rows[0]["UserJoiningForm_UploadStatus"].ToString() == "Y")
                        {
                            Response.Redirect("dashboard.aspx", false);
                            return;
                        }

                        hfApplicant_Id.Value = ds.Tables[0].Rows[0]["Applicant_Id"].ToString();
                        lblJob_reg_No.Text = ds.Tables[0].Rows[0]["Job_reg_No"].ToString();
                        lblJobTitle.Text = ds.Tables[0].Rows[0]["Job_title"].ToString();
                        string middle_name = "";
                        string last_name = "";
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["middle_name"].ToString()))
                        {
                            middle_name = ds.Tables[0].Rows[0]["middle_name"].ToString().Trim();
                        }
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["last_name"].ToString()))
                        {
                            last_name = ds.Tables[0].Rows[0]["last_name"].ToString().Trim();
                        }

                        lblName.Text = ds.Tables[0].Rows[0]["salutation"].ToString() + " " + ds.Tables[0].Rows[0]["first_name"].ToString() + " " + middle_name + " " + last_name;

                        Binddata();
                    }
                    else
                    {
                        Response.Redirect("Dashboard.aspx", false);
                        return;
                    }


                }
                else
                {
                    Response.Redirect("Dashboard.aspx", false);
                    return;
                }
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            object[] data = new object[20];

            data[0] = txtAppointment_letter_number.Text.ToString();
            data[1] = objdal.DateConvert(txtAppointment_letter_date.Text.ToString());
            data[2] = objdal.DateConvert(txtReported_Joining_date.Text.ToString());
            data[3] = rbtnDOB_Certificate_doc.SelectedValue.ToString();
            data[4] = rbtnGraduation_Certificate_doc.SelectedValue.ToString();
            data[5] = rbtnPost_Graduation_Certificate_doc.SelectedValue.ToString();
            data[6] = rbtnExperience_certificate_doc.SelectedValue.ToString();
            data[7] = rbtnTurnover_doc.SelectedValue.ToString();
            data[8] = rbtnCategory_certificate_doc.SelectedValue.ToString();
            data[9] = rbtnFive_HundredBond_doc.SelectedValue.ToString();
            data[10] = rbtnPVR_doc.SelectedValue.ToString();
            data[11] = rbtnMedical_doc.SelectedValue.ToString();
            data[12] = rbtnPan_doc.SelectedValue.ToString();
            data[13] = rbtnAadhar_doc.SelectedValue.ToString();
            if (Request.QueryString["reg_id"] != null)
            {
                data[14] = objdal.Decode(Request.QueryString["reg_id"].ToString());
            }
            else
            {
                data[14] = string.Empty;
            }
            if (Request.QueryString["id"] != null)
            {
                data[15] = objdal.Decode(Request.QueryString["id"].ToString());
            }
            else
            {
                data[15] = string.Empty;
            }
            if (!string.IsNullOrEmpty(hfApplicant_Id.Value.ToString()))
            {
                data[16] = hfApplicant_Id.Value.ToString();
            }
            else
            {
                data[16] = 0;
            }
            if (!string.IsNullOrEmpty(hfJoining_Id.Value.ToString()))
            {
                data[17] = hfJoining_Id.Value.ToString();
            }
            else
            {
                data[17] = 0;
            }
            data[18] = IpAddress();
            string succcess = obj_JobUser.Insert_Update_JoiningFormDetails(data);
            if (succcess!="0")
            {
                Response.Redirect("JoiningFormStep2.aspx?JId=" + objdal.Encode(succcess)+"&Id="+Request.QueryString["Id"].ToString(), false);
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

    public void Binddata()
    {
        try
        {
            string whereClause = " where reg_Id=" + objdal.Decode(Request.QueryString["reg_id"].ToString()) + " and  Job_Id=" + objdal.Decode(Request.QueryString["id"].ToString()) + " and Del_sts='N' and Status='APP'";
            DataSet ds = obj_JobUser.GetJoining_FormDetailWhereClause(whereClause);
            if (ds.Tables[0].Rows.Count > 0)
            {
                txtAppointment_letter_number.Text = ds.Tables[0].Rows[0]["Appointment_letter_number"].ToString();
                txtAppointment_letter_date.Text = ds.Tables[0].Rows[0]["Appointment_letter_date"].ToString();
                txtReported_Joining_date.Text = ds.Tables[0].Rows[0]["Reported_Joining_date"].ToString();
                rbtnDOB_Certificate_doc.SelectedValue = ds.Tables[0].Rows[0]["DOB_Certificate_doc"].ToString();
                rbtnGraduation_Certificate_doc.SelectedValue = ds.Tables[0].Rows[0]["Graduation_Certificate_doc"].ToString();
                rbtnPost_Graduation_Certificate_doc.SelectedValue = ds.Tables[0].Rows[0]["Post_Graduation_Certificate_doc"].ToString();
                rbtnExperience_certificate_doc.SelectedValue = ds.Tables[0].Rows[0]["Experience_certificate_doc"].ToString();
                rbtnTurnover_doc.SelectedValue = ds.Tables[0].Rows[0]["Turnover_doc"].ToString();
                rbtnCategory_certificate_doc.SelectedValue = ds.Tables[0].Rows[0]["Category_certificate_doc"].ToString();
                rbtnFive_HundredBond_doc.SelectedValue = ds.Tables[0].Rows[0]["Five_HundredBond_doc"].ToString();
                rbtnPVR_doc.SelectedValue = ds.Tables[0].Rows[0]["PVR_doc"].ToString();
                rbtnMedical_doc.SelectedValue = ds.Tables[0].Rows[0]["Medical_doc"].ToString();
                rbtnPan_doc.SelectedValue = ds.Tables[0].Rows[0]["Pan_doc"].ToString();
                rbtnAadhar_doc.SelectedValue = ds.Tables[0].Rows[0]["Aadhar_doc"].ToString();
                hfJoining_Id.Value = ds.Tables[0].Rows[0]["Joining_Id"].ToString();

            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
}
 