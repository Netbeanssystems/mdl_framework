using Com.MDL.Services;
using ServiceProvider;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MDLJobPortal_control_Fill_Payment_Details : JobPortalAdminSession
{
    IJob_User obj_JobUser = new Job_User();
    jobportal objdal = new jobportal();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {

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
    protected void btn_search_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet ds = obj_JobUser.Get_Applicant_Job_Data(txt_Job_reg_No.Text.ToString());
            if (ds.Tables[0].Rows.Count > 0)
            {
                lblMsg.Visible = true;
                if (ds.Tables[0].Rows[0]["msg"].ToString() == "1")
                {
                    lblMsg.Visible = false;
                    lblMsg.Text = string.Empty;

                    DivFillpayment.Visible = true;

                    lblName.Text = ds.Tables[0].Rows[0]["salutation"].ToString() + " " + ds.Tables[0].Rows[0]["first_name"].ToString() + " " + ds.Tables[0].Rows[0]["last_name"].ToString();
                    lblJobTitle.Text = ds.Tables[0].Rows[0]["Job_title"].ToString();
                    lblJobRegiNumber.Text = ds.Tables[0].Rows[0]["Job_reg_No"].ToString();

                    hf_Job_reg_No.Value = ds.Tables[0].Rows[0]["Job_reg_No"].ToString();
                    hf_Id.Value = ds.Tables[0].Rows[0]["Id"].ToString();
                    hf_reg_id.Value = ds.Tables[0].Rows[0]["reg_id"].ToString();

                }
                else if (ds.Tables[0].Rows[0]["msg"].ToString() == "2")
                {
                    ClearAll();
                    DivFillpayment.Visible = false;
                    if (ds.Tables[0].Rows[0]["IsCompleted"].ToString() == "C")
                    {
                        lblMsg.Text = "Form Already completed";
                    }
                    else
                    {
                        lblMsg.Text = "Not Eligible for payment process, candidate need to complete form. ";
                    }
                }
                else
                {
                    ClearAll();
                    DivFillpayment.Visible = false;
                    lblMsg.Text = txt_Job_reg_No.Text.ToString() + "Job Registration Number not exists";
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
            bool IsInoutSecure = SecureQueryString.IsQueryStringSecure2(txt_Transaction_Amount.Text.ToString());
            if (IsInoutSecure == false)
            {
                HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                return;
            }
            IsInoutSecure = SecureQueryString.IsQueryStringSecure2(txt_payment_reference.Text.ToString());
            if (IsInoutSecure == false)
            {
                HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                return;
            }
            IsInoutSecure = SecureQueryString.IsQueryStringSecure2(txt_payment_type.Text.ToString());
            if (IsInoutSecure == false)
            {
                HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                return;
            }
            IsInoutSecure = SecureQueryString.IsQueryStringSecure2(txt_payment_detail.Text.ToString());
            if (IsInoutSecure == false)
            {
                HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                return;
            }
            IsInoutSecure = SecureQueryString.IsQueryStringSecure2(txt_card_bank_name.Text.ToString());
            if (IsInoutSecure == false)
            {
                HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                return;
            }
            IsInoutSecure = SecureQueryString.IsQueryStringSecure2(txt_card_type.Text.ToString());
            if (IsInoutSecure == false)
            {
                HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                return;
            }

            object[] data = new object[13];
            data[0] = hf_reg_id.Value.ToString();
            data[1] = hf_Id.Value.ToString();
            data[2] = hf_Job_reg_No.Value.ToString();
            data[3] = txt_Transaction_Amount.Text.ToString();
            data[4] = "Online"; //Payment_Mode
            data[5] = txt_payment_reference.Text.ToString();
            data[6] = txt_payment_type.Text.ToString();
            data[7] = txt_payment_detail.Text.ToString();
            data[8] = txt_card_bank_name.Text.ToString();
            data[9] = txt_card_type.Text.ToString();//Card Type
            data[10] = IpAddress();//IP Address
            data[11] = "ADM";
            data[12] = objdal.DateConvert(txt_DateOfRemitance.Text.ToString());
            string succcess = obj_JobUser.Insert_ProcessingFees_Online_AdminEnd(data);
            if (succcess=="1")
            {
                DivFillpayment.Visible = false;
                ClearAll();
                lblMsg.Text = "Payment Updated Successfully.";
                lblMsg.Visible = true;
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void ClearAll()
    {
        lblName.Text = string.Empty;
        lblJobTitle.Text = string.Empty;
        lblJobRegiNumber.Text = string.Empty;
        txt_payment_reference.Text = string.Empty;
        txt_Transaction_Amount.Text = string.Empty;
        txt_payment_type.Text = string.Empty;
        txt_payment_detail.Text = string.Empty;
        txt_card_bank_name.Text = string.Empty;
        txt_card_type.Text = string.Empty;
        hf_Job_reg_No.Value = string.Empty;
        hf_Id.Value = string.Empty;
        hf_reg_id.Value = string.Empty;
        txt_DateOfRemitance.Text = string.Empty;
    }

}