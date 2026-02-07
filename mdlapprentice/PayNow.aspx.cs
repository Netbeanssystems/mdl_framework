using System;
using System.Web.UI;
using Com.MDL.Services;
using System.Data;
using ServiceProvider;
using System.Collections.Specialized;
using System.Text;
using DataProvider;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Configuration;
using System.Data.SqlClient;

public partial class MDLJobPortal_PayNow : ApprenticePortalUserSession
{
    //SqlConnection con = new SqlConnection(ConfigurationManager.AppSettings["mdlcconnect"]);

    jobportal objdal = new jobportal();
    IApp_User objApp = new App_User();

    protected void Page_Load(object sender, EventArgs e)
    {

        try
        {
            if (Session["Login_id"] != null && Request.QueryString["id"] != null && Request.QueryString["reg_id"] != null)
            {

            }
            else
            {
                Response.Redirect("logout.aspx", false);
                return;
            }
            if (!IsPostBack)
            {

                string Where = "  Where  ";
                Where += " tbl_App_Job_Applicants.Id='" + objdal.Decode(Request.QueryString["id"].ToString()) + "' AND dbo_mdl.tbl_App_Shipment.IsPaid='N' AND ";
                Where += " tbl_App_Job_Applicants.reg_Id='" + objdal.Decode(Request.QueryString["reg_id"].ToString()) + "'  ";
                DataSet ds = objApp.App_GetApplicantFeesDetails(Where);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    Session["post_id"] = lbl_JobTitle1.Text = ds.Tables[0].Rows[0]["ApplicantJobID"].ToString();
                    lbl_JobTitle.Text = lbl_JobTitle1.Text = ds.Tables[0].Rows[0]["Job_title"].ToString();
                    lbl_Amount.Text = lbl_Amount1.Text = ds.Tables[0].Rows[0]["Exam_Fee"].ToString();
                    hf_Job_reg_No.Value = ds.Tables[0].Rows[0]["Job_reg_No"].ToString();
                    hf_primary_email.Value = ds.Tables[0].Rows[0]["primary_email"].ToString();
                    hf_mobile_no.Value = ds.Tables[0].Rows[0]["mobile_no"].ToString();
                    int Amount = Convert.ToInt32(lbl_Amount.Text.ToString());
                    if (Amount < 1)
                    {
                        btn_pay_Now.Visible = false;
                    }
                    else
                    {
                        divOnline.Visible = true;
                        divOffline.Visible = false;
                    }
                }
                else
                {
                    Response.Redirect("Dashboard.aspx", false);
                }
            }


        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void rbtnPaymentMode_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (rbtnPaymentMode.SelectedItem.Value == "Offline")
            {
                divOffline.Visible = true;
                divOnline.Visible = false;
                string job_id = objdal.Decode(Request.QueryString["id"].ToString());
                string reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString());
                href_downloadchallan.HRef = "Download_Challan.aspx?reg_id=" + objdal.Encode(reg_id.ToString()) + "&id=" + objdal.Encode(job_id.ToString());
            }
            else if (rbtnPaymentMode.SelectedItem.Value == "Online")
            {
                divOnline.Visible = true;
                divOffline.Visible = false;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btn_pay_Now_Click(object sender, EventArgs e)
    {
        try
        {
                               
            Response.Redirect("https://onlinesbi.sbi/sbicollect/icollecthome.htm?corpID=15695");
            string job_id = objdal.Decode(Request.QueryString["id"].ToString());
            string reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString());
            //string Url = "FonePaisa.aspx";
            string Url = "mdlapprentice_payrequest.aspx";
            string Method = "post";
            string FormName = "form1";
            Dictionary<string, object> FormFields = new Dictionary<string, object>();

            var Add_details = "{\"job_id\":\"" + job_id.ToString() + "\",\"reg_id\":\"" + reg_id.ToString() + "\"}";
            FormFields.Add("invoice", DAL.CreateRandomtext(6));
            FormFields.Add("invoice_amt", lbl_Amount1.Text);
            FormFields.Add("mobile_no", hf_mobile_no.Value.ToString());
            //FormFields.Add("mobile_no", "9503934064");
            FormFields.Add("email", hf_primary_email.Value.ToString());
            FormFields.Add("note", "ONLINE");
            JObject json = JObject.Parse(Add_details);
            FormFields.Add("addnl_detail", json);
            Response.Clear();
            StringBuilder sb = new StringBuilder();
            sb.Append("<html><head>");
            sb.Append(string.Format("</head><body onload=\"document.{0}.submit()\">", FormName));
            sb.Append(string.Format("<form name=\"{0}\" method=\"{1}\" action=\"{2}\" >", FormName, Method, Url));
            List<string> keyList = new List<string>(FormFields.Keys);
            for (int i = 0; i < keyList.Count; i++)
            {
                sb.Append(string.Format("<input name=\"{0}\" type=\"hidden\" value='{1}'/>", keyList[i], FormFields[keyList[i]]));
            }
            sb.Append("</form>");
            sb.Append("</body></html>");
            Response.Write(sb.ToString());
            Response.End();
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

    protected void btnsubmit_Click(object sender, EventArgs e)
    {
		if (txttransactionnumber.Text != "")
        {
		
        string constring = ConfigurationManager.ConnectionStrings["mdlcconnect"].ConnectionString;
        using (SqlConnection con = new SqlConnection(constring))

        {
            con.Open();
            //   string query = "Update dbo_mdl.tbl_App_Shipment SET Order_id=@TransactionNumber,Remitance_Date=@TransactionDate, Payment_Mode=@Payment_Mode, amount=@amount , ispaid=@ispaid where Reg_id=@Reg_id and Job_id=@jobid";
            // SqlCommand cmd = new SqlCommand(query, con);
            SqlCommand cmd = new SqlCommand("Usp_transaction", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TransactionNumber", txttransactionnumber.Text);
            cmd.Parameters.AddWithValue("@TransactionDate", Convert.ToDateTime(txttransactiondate.Text, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat));
            cmd.Parameters.AddWithValue("@Payment_Mode", "ONLINE");
            cmd.Parameters.AddWithValue("@amount", lbl_Amount.Text);
            cmd.Parameters.AddWithValue("@ispaid", "Y");
            cmd.Parameters.AddWithValue("@Reg_id", Session["reg_id"].ToString());
            cmd.Parameters.AddWithValue("@jobid", Session["post_id"].ToString());
            cmd.ExecuteNonQuery();
            con.Close();
            Response.Write("<script language='javascript' type='text/javascript'>alert('Data Saved successfully');window.location.href='Dashboard.aspx'</script>");
            txttransactiondate.Text = "";
            txttransactionnumber.Text = "";
        }
   
		}
		else
        {
            lblMessage.Visible = true;
            lblMessage.Text = "Please Fill Transaction Number";

        }
   }
	

}