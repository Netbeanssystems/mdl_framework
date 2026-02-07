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

public partial class MDLJobPortal_PayNow : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    Job_Admin objAdmin = new Job_Admin();
    IJob_User objuser = new Job_User();
   
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["reg_id"] != null && Request.QueryString["id"] != null)
            {
                //List<String> ids = new List<string>() { "id1", "id2" };
                //templateRequest request = new templateRequest();
                //request.registration_ids = ids.ToArray();
                //request.data = new templateRequest.Data("Your message", "Your ticker", "Your content");

                //string json = new JavaScriptSerializer().Serialize(request);
            }
            else
            {
                Response.Redirect("logout.aspx", false);
                return;
            }
            if (!IsPostBack)
            {

                string Where = "  Where  ";
                Where += " tbl_Job_Applicants.Status='APP' AND  ";
                Where += " tbl_Job_Applicants.Del_Sts='N'  AND ";
                Where += " tbl_Job_Applicants.Id='" + objdal.Decode(Request.QueryString["id"].ToString()) + "' AND ";
                Where += " tbl_Job_Applicants.reg_Id='" + Session["reg_id"].ToString() + "' and  tbl_Job_Applicants.IsCompleted='P' ";
                DataSet ds = objAdmin.GetApplicantFeesDetails(Where);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    lbl_JobTitle.Text = lbl_JobTitle1.Text = ds.Tables[0].Rows[0]["Job_title"].ToString();
                    lbl_JobTitleHindi.Text = lbl_JobTitleHindi1.Text = ds.Tables[0].Rows[0]["Job_title_Hindi"].ToString();
                    lbl_Amount.Text = lbl_Amount1.Text = lbl_Amount2.Text =Category_relaxationUser(objdal.Decode(Request.QueryString["id"].ToString()), Session["reg_id"].ToString());
                    hf_Job_reg_No.Value = ds.Tables[0].Rows[0]["Job_reg_No"].ToString();
                    hf_primary_email.Value = ds.Tables[0].Rows[0]["primary_email"].ToString();
                    hf_mobile_no.Value = ds.Tables[0].Rows[0]["mobile_no"].ToString();

                    divOnline.Visible = true;
                    divOffline.Visible = false;
                }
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

    protected void rbtnPaymentMode_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (rbtnPaymentMode.SelectedItem.Value == "Offline")
            {
                divOffline.Visible = true;
                divOnline.Visible = false;
                href_downloadchallan1.HRef= href_downloadchallan.HRef = "Download_Challan.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + Request.QueryString["id"];
            }
            else if (rbtnPaymentMode.SelectedItem.Value == "Online")
            {
                divOnline.Visible = true;
                divOffline.Visible = false;

                //lbl_JobTitle1.Text = JobTitle;
                //lbl_Amount1.Text = Amount;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    
    #region IS Payment Applicable
    public string Category_relaxationUser(string JobID, string reg_id)
    {
        string FeesAmount = "N";
        try
        {
            DataSet ds = objuser.GetjobpostdatabyId(JobID);
            //DataSet ds_User = objuser.GetUserInfo_byRegId(reg_id);

            object[] data = new object[2];
            data[0] = reg_id;
            data[1] = JobID;
            DataSet ds_User = objuser.GetUserData_by_Regid_AND_JobId(data);

            string[] get_post_id;
            get_post_id = (ds.Tables[0].Rows[0]["post_only_for"].ToString()).Split(',');


            #region general
            if (ds_User.Tables[0].Rows[0]["Category"].ToString() == "General")
            {
                for (int i = 0; i < get_post_id.Length; i++)
                {
                    if (get_post_id[i] == "general")
                    {
                        if (ds.Tables[0].Rows[0]["General_fees"].ToString() == null || ds.Tables[0].Rows[0]["General_fees"].ToString() == "" || ds.Tables[0].Rows[0]["General_fees"].ToString() == "0")
                        {
                            FeesAmount = "N";
                        }
                        else
                        {
                            if (ds_User.Tables[0].Rows[0]["Person_With_Disability"].ToString() == "Y" && (ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "HH" || ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "OH" || ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "VH"))
                            {
                                FeesAmount = "N";
                            }
                            else
                            {
                                FeesAmount = ds.Tables[0].Rows[0]["General_fees"].ToString();
                            }
                        }
                    }
                }
            }
            #endregion

            #region OBC
            if (ds_User.Tables[0].Rows[0]["Category"].ToString() == "OBC")
            {
                for (int i = 0; i < get_post_id.Length; i++)
                {
                    if (get_post_id[i] == "obc")
                    {
                        if (ds.Tables[0].Rows[0]["Obc_fees"].ToString() == null || ds.Tables[0].Rows[0]["Obc_fees"].ToString() == "" || ds.Tables[0].Rows[0]["Obc_fees"].ToString() == "0")
                        {
                            FeesAmount = "N";
                        }
                        else
                        {
                            if (ds_User.Tables[0].Rows[0]["Person_With_Disability"].ToString() == "Y" && (ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "HH" || ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "OH" || ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "VH"))
                            {
                                FeesAmount = "N";
                            }
                            else
                            {
                                FeesAmount = ds.Tables[0].Rows[0]["Obc_fees"].ToString();
                            }
                        }
                    }

                }
            }
            #endregion

            #region SC
            if (ds_User.Tables[0].Rows[0]["Category"].ToString() == "SC")
            {
                for (int i = 0; i < get_post_id.Length; i++)
                {
                    if (get_post_id[i] == "sc")
                    {
                        if (ds.Tables[0].Rows[0]["Sc_fees"].ToString() == null || ds.Tables[0].Rows[0]["Sc_fees"].ToString() == "" || ds.Tables[0].Rows[0]["Sc_fees"].ToString() == "0")
                        {
                            FeesAmount = "N";
                        }
                        else
                        {
                            FeesAmount = ds.Tables[0].Rows[0]["Sc_fees"].ToString();
                        }
                    }

                }
            }
            #endregion

            #region ST
            if (ds_User.Tables[0].Rows[0]["Category"].ToString() == "ST")
            {
                for (int i = 0; i < get_post_id.Length; i++)
                {
                    if (get_post_id[i] == "st")
                    {
                        if (ds.Tables[0].Rows[0]["St_fees"].ToString() == null || ds.Tables[0].Rows[0]["St_fees"].ToString() == "" || ds.Tables[0].Rows[0]["St_fees"].ToString() == "0")
                        {
                            FeesAmount = "N";
                        }
                        else
                        {
                            FeesAmount = ds.Tables[0].Rows[0]["St_fees"].ToString();
                        }
                    }

                }
            }
            #endregion

            //
            #region EWS
            if (ds_User.Tables[0].Rows[0]["Category"].ToString() == "EWS")
            {
                for (int i = 0; i < get_post_id.Length; i++)
                {
                    if (get_post_id[i] == "ews")
                    {
                        if (ds.Tables[0].Rows[0]["EWS_Category_fees"].ToString() == null || ds.Tables[0].Rows[0]["EWS_Category_fees"].ToString() == "" || ds.Tables[0].Rows[0]["EWS_Category_fees"].ToString() == "0")
                        {
                            FeesAmount = "N";
                        }
                        else
                        {
                            FeesAmount = ds.Tables[0].Rows[0]["EWS_Category_fees"].ToString();
                        }
                    }

                }
            }
            #endregion
            //

            #region Exserviceman

            if (ds_User.Tables[0].Rows[0]["ex_Servicemen"].ToString() == "Y")
            {
                if (ds_User.Tables[0].Rows[0]["Category"].ToString() == "General" || ds_User.Tables[0].Rows[0]["Category"].ToString() == "OBC" || ds_User.Tables[0].Rows[0]["Category"].ToString() == "SC" || ds_User.Tables[0].Rows[0]["Category"].ToString() == "ST")
                {

                    for (int i = 0; i < get_post_id.Length; i++)
                    {
                        if (get_post_id[i] == "Ex-serviceman")
                        {
                            if (ds.Tables[0].Rows[0]["Ex_serviceman_fees"].ToString() == null || ds.Tables[0].Rows[0]["Ex_serviceman_fees"].ToString() == "" || ds.Tables[0].Rows[0]["Ex_serviceman_fees"].ToString() == "0")
                            {
                                FeesAmount = "N";
                            }
                            else
                            {
                                FeesAmount = ds.Tables[0].Rows[0]["Ex_serviceman_fees"].ToString();
                            }
                        }
                    }
                }
            }

            #endregion

            //#region MDL Empolyee

            //if (ds_User.Tables[0].Rows[0]["Is_MDL_Employee"].ToString() == "Y")
            //{
            //    if (ds_User.Tables[0].Rows[0]["Category"].ToString() == "General" || ds_User.Tables[0].Rows[0]["Category"].ToString() == "OBC" || ds_User.Tables[0].Rows[0]["Category"].ToString() == "SC" || ds_User.Tables[0].Rows[0]["Category"].ToString() == "ST")
            //    {

            //        for (int i = 0; i < get_post_id.Length; i++)
            //        {
            //            if (get_post_id[i] == "mdl")
            //            {
            //                if (ds.Tables[0].Rows[0]["Mdl_fees"].ToString() == null || ds.Tables[0].Rows[0]["Mdl_fees"].ToString() == "" || ds.Tables[0].Rows[0]["Mdl_fees"].ToString() == "0")
            //                {
            //                    FeesAmount = "N";
            //                }
            //                else
            //                {
            //                    FeesAmount = ds.Tables[0].Rows[0]["Mdl_fees"].ToString();
            //                }
            //            }
            //        }
            //    }
            //}
            //#endregion

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return FeesAmount;
    }
    #endregion

    protected void btn_pay_Now_Click(object sender, EventArgs e)
    {
        
        try
        {
            Response.Redirect("https://onlinesbi.com/sbicollect/icollecthome.htm?corpID=15695");
            string Url = "mdljobportal_payrequest.aspx";
            string Method = "post";
            string FormName = "form1";

            Dictionary<string, object> FormFields = new Dictionary<string, object>();
             
            //FormFields.Add("invoice", DAL.CreateRandomtext(6));
            FormFields.Add("invoice", GetInvoiseNumber());
            FormFields.Add("invoice_amt", lbl_Amount1.Text);
            FormFields.Add("mobile_no", hf_mobile_no.Value.ToString());
            FormFields.Add("email", hf_primary_email.Value.ToString());
            FormFields.Add("note", "Online Mode");

            var Add_details = "{\"order_name\":\"MDL\",\"Job_reg_No\":\"" + hf_Job_reg_No.Value.ToString() + "\",\"reg_id\":\"" + Session["reg_id"].ToString() + "\",\"Job_Id\":\"" + objdal.Decode(Request.QueryString["id"].ToString()) + "\"}";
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

    //protected void btn_pay_Now_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        string Url = "fonepaisa.aspx";
    //        string Method = "post";
    //        string FormName = "form1";

    //        // NameValueCollection FormFields = new NameValueCollection();

    //        Dictionary<string, object> FormFields = new Dictionary<string, object>();

    //        FormFields.Add("invoice", DAL.CreateRandomtext(6));
    //        FormFields.Add("invoice_amt", lbl_Amount1.Text);
    //        FormFields.Add("mobile_no", hf_mobile_no.Value.ToString());
    //        FormFields.Add("email", hf_primary_email.Value.ToString());
    //        FormFields.Add("note", "Online Mode");

    //        //var Add_details = "{\"order_name\":\"MDL\",\"order_id\":\""+ hf_Job_reg_No.Value.ToString() + "\"}";

    //        var Add_details = "{\"order_name\":\"MDL\",\"Job_reg_No\":\"" + hf_Job_reg_No.Value.ToString() + "\",\"reg_id\":\"" + Session["reg_id"].ToString() + "\",\"Job_Id\":\"" + objdal.Decode(Request.QueryString["id"].ToString()) + "\"}";
    //        JObject json = JObject.Parse(Add_details);
    //        FormFields.Add("addnl_detail", json);
    //        Response.Clear();
    //        StringBuilder sb = new StringBuilder();
    //        sb.Append("<html><head>");
    //        sb.Append(string.Format("</head><body onload=\"document.{0}.submit()\">", FormName));
    //        sb.Append(string.Format("<form name=\"{0}\" method=\"{1}\" action=\"{2}\" >", FormName, Method, Url));
    //        List<string> keyList = new List<string>(FormFields.Keys); 
    //        for (int i = 0; i <  keyList.Count; i++)
    //        {
    //            sb.Append(string.Format("<input name=\"{0}\" type=\"hidden\" value='{1}'/>", keyList[i], FormFields[keyList[i]]));
    //        }
    //        sb.Append("</form>");
    //        sb.Append("</body></html>");
    //        Response.Write(sb.ToString());
    //        Response.End();
    //    }
    //    catch (Exception ex)
    //    {
    //        showError(ex.ToString());
    //    }
    //}

    public static string ToJson<T>(/* this */ T value, Encoding encoding)
    {
        var serializer = new DataContractJsonSerializer(typeof(T));

        using (var stream = new MemoryStream())
        {
            using (var writer = JsonReaderWriterFactory.CreateJsonWriter(stream, encoding))
            {
                serializer.WriteObject(writer, value);
            }

            return encoding.GetString(stream.ToArray());
        }
    }
       
    public string GetInvoiseNumber()
    {
        string fname = "";
        try
        { 
            string act_file = hf_Job_reg_No.Value.ToString();
            DateTime dt = DateTime.Now;  
            fname = dt.ToString("yyyyMMddHHmmssffff").Replace("/", "");
            fname = fname.ToString().Replace(":", "");
            fname = fname.ToString().Replace(" ", "");
            fname = fname + act_file.Replace(" ", ""); 
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return fname;
    }
    protected void btnsubmit_Click(object sender, EventArgs e)
    {
        string constring = ConfigurationManager.ConnectionStrings["mdlcconnect"].ConnectionString;
        using (SqlConnection con = new SqlConnection(constring))

        {
            con.Open();
            //   string query = "Update dbo_mdl.tbl_App_Shipment SET Order_id=@TransactionNumber,Remitance_Date=@TransactionDate, Payment_Mode=@Payment_Mode, amount=@amount , ispaid=@ispaid where Reg_id=@Reg_id and Job_id=@jobid";
            // SqlCommand cmd = new SqlCommand(query, con);
            SqlCommand cmd = new SqlCommand("Usp_transactionNonexecutive", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@payment_reference", txttransactionnumber.Text);
            cmd.Parameters.AddWithValue("@TransactionDate", Convert.ToDateTime(txttransactiondate.Text, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat));
            cmd.Parameters.AddWithValue("@Payment_Mode", "ONLINE");
            cmd.Parameters.AddWithValue("@Transaction_Amount", lbl_Amount1.Text);
           // cmd.Parameters.AddWithValue("@ispaid", "Y");
            cmd.Parameters.AddWithValue("@Reg_id", Session["reg_id"].ToString());
            cmd.Parameters.AddWithValue("@Job_reg_No", hf_Job_reg_No.Value.ToString());  
            cmd.ExecuteNonQuery();
            con.Close();
            Response.Write("<script language='javascript' type='text/javascript'>alert('Data Saved successfully');window.location.href='Dashboard.aspx'</script>");
            txttransactiondate.Text = "";
            txttransactionnumber.Text = "";
        }
    }
 }