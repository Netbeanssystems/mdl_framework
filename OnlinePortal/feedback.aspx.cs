using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Com.MDL.Services;
using Microsoft.Security.Application;
using ServiceProvider;
using System.Configuration;
using System.Web.UI.HtmlControls;
using DataProvider;

public partial class OnlinePortal_feedback : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    IOnline_AdminLogin objJob = new Online_AdminLogin();
    IOnlinePortal_User objOnlinePortal = new OnlinePortal_User();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                BindData();
                FillCapctha();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }

    protected void ImgbtnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            FillCapctha();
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
            if (!Page.IsValid)
            {
                return;
            }
            #region Security
            if (Session["captcha"] != null)
            {
                if (Session["captcha"].ToString().Trim() != txtcapcode.Text.ToString().Trim())
                {
                    lbl_msg.Text = "Invalid Captcha!";
                    lbl_msg.Visible = true;
                    FillCapctha();
                    txtcapcode.Text = "";
                    return;
                }
            }
            else
            {
                return;
            }

            #endregion
            string grievance_id = "";
            bool hasKeys = Request.QueryString.HasKeys();
            if (hasKeys)
            {
                grievance_id = DAL.Decode(Request.QueryString["Grievance_Id"]).ToString();
            }
            else
            {
                grievance_id = "0";
            }
            object[] Insertdata = new object[10];
            Insertdata[0] = Session["reg_id"].ToString();
            Insertdata[1] = Convert.ToInt32(rbtnRating.SelectedValue.ToString());
            Insertdata[2] = txt_HighlySatisfied.Text.ToString();
            Insertdata[3] = txt_Dissatisfied.Text.ToString();
            Insertdata[4] = txtComments.Text.ToString();
            Insertdata[5] = IpAddress();
            Insertdata[6] = grievance_id.ToString();

            string str = objOnlinePortal.Online_InsertFeedback(Insertdata);
            int i = Convert.ToInt32(str);
            if (i > 0)
            {
                string where = " where tbl_Online_feedback.Feedback_Id=" + i + " ";
                DataSet ds = objOnlinePortal.Get_Online_Feedback_Form_WhereClause(where);
                SendFeedbackResponseMailAdmin(ds);
                SendFeedbackResponseMailEmployee(ds);
                ClearField();
                BindData();
                FillCapctha();
                lblSuccess.Text = "Feedback Submitted Successfully. Your Feedback is forwarded to hrsbc@mazdock.com.";
                div_Success.Visible = true;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        try
        {

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void imgrefress_Click(object sender, ImageClickEventArgs e)
    {
        FillCapctha();
    }

    public void FillCapctha()
    {
        try
        {
            Random res = new Random();
            String ran = "";
            string str = "abcdefghpqrstuvwxyzABCDEFGHIJKLMNOPXYZ1234567890@#$%$";
            int size = 6;
            for (int i = 0; i < size; i++)
            {
                int x = res.Next(str.Length);
                ran = ran + str[x];
            }
            string checkCode = ran;
            Session["captcha"] = ran;
            Image1.ImageUrl = "/app/control/GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }
    public void BindData()
    {
        try
        {
            DataSet dsUserDetails = objJob.Online_GetEmployeeDetailsByWhereClause(Search());
            if (dsUserDetails.Tables[0].Rows.Count > 0)
            {
                lblName.Text = dsUserDetails.Tables[0].Rows[0]["Full_Name"].ToString();
                lblEmailID.Text = dsUserDetails.Tables[0].Rows[0]["primary_email"].ToString();
            }

            DataSet dsFeedback = objOnlinePortal.Get_Online_Feedback_AvgRating_Responses(Search());
            if (dsFeedback.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(dsFeedback.Tables[0].Rows[0]["FeedbackAVG"].ToString()))
                {
                    lblFeedbackAVG.Text = dsFeedback.Tables[0].Rows[0]["FeedbackAVG"].ToString();
                }
                else
                {
                    lblFeedbackAVG.Text = "0";
                }
                if (!string.IsNullOrEmpty(dsFeedback.Tables[0].Rows[0]["FeedbackResponse"].ToString()))
                {
                    lblFeedbackResponse.Text = dsFeedback.Tables[0].Rows[0]["FeedbackResponse"].ToString();
                }
                else
                {
                    lblFeedbackResponse.Text = "0";
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }
    private string Search()
    {
        string where = "";
        try
        {
            if (Session["reg_id"] != null)
            {
                where += "  dbo_mdl.tbl_Online_user_registration.reg_Id like " + Session["reg_id"].ToString() + " AND ";
            }
            else
            {
                Response.Redirect("login.aspx", false);
            }

            where += " dbo_mdl.tbl_Online_user_registration.Del_Sts='N' ";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return where;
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

    private void SendFeedbackResponseMailAdmin(DataSet ds)
    {
        try
        {
       
            if (ds.Tables[0].Rows.Count > 0)
            {
                string strbody = "";
                //string from = ConfigurationManager.AppSettings["from_Online_Portal"].ToString();
                string from = ds.Tables[0].Rows[0]["primary_email"].ToString();
                string to = ConfigurationManager.AppSettings["from_Online_Portal"].ToString();
                string subject = "Online Portal- Retired Employees: Feedback";
                string name = ds.Tables[0].Rows[0]["salutation"].ToString() + " " + ds.Tables[0].Rows[0]["first_name"].ToString() + " " + ds.Tables[0].Rows[0]["middle_name"].ToString() + " " + ds.Tables[0].Rows[0]["last_name"].ToString();

                strbody += "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top'>";
                strbody += "<font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'> ";
                strbody += " To, <br />Online Portal- Retired Employees Administrator, <br />Mazagon Dock Shipbuilders Limited,<br>Mumbai-400010.<br /><br>Following Feedback is Received from " + name + " <br />";
                strbody += "<br /></td></tr><tr><td><br><br><table width='70%' cellspacing='0' cellpadding='2' style='border:solid 1px navy'>";

                strbody += "<tr style='border:solid 1px navy'><td align='left' valign='top' style='border:solid 1px navy'><font size='2' color='#00008A' face='Verdana'>";
                strbody += "<b>Name : </b></font></td><td align='left' valign='top' style='border:solid 1px navy'><font color='#00008A' size='2' face='Verdana'>";
                strbody += "<b>" + name + "</b></font></td></tr>";

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["primary_email"].ToString()))
                {
                    strbody += "<tr style='border:solid 1px navy'><td align='left' valign='top' style='border:solid 1px navy'><font size='2' color='#00008A' face='Verdana'>";
                    strbody += "<b>Email ID : </b></font></td><td align='left' valign='top' style='border:solid 1px navy'><font color='#00008A' size='2' face='Verdana'>";
                    strbody += "<b>" + ds.Tables[0].Rows[0]["primary_email"].ToString() + "</b></font></td></tr>";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Comments"].ToString()))
                {
                    strbody += "<tr style='border:solid 1px navy'><td align='left' valign='top' style='border:solid 1px navy'><font size='2' color='#00008A' face='Verdana'>";
                    strbody += "<b>Comments : </b></font></td><td align='left' valign='top' style='border:solid 1px navy'><font color='#00008A' size='2' face='Verdana'>";
                    strbody += "<b>" + ds.Tables[0].Rows[0]["Comments"].ToString() + "</b></font></td></tr>";
                }
                strbody += "</table><br/><br/>";
                
                strbody += "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top'>";

                strbody += "<tr style='border:solid 1px navy'><td align='left' valign='top' style='border:solid 1px navy'><font size='2' color='#00008A' face='Verdana'>";
                strbody += "<b>Parameter</b></font></td><td align='left' valign='top' style='border:solid 1px navy'><font color='#00008A' size='2' face='Verdana'>";
                strbody += "<b>Rating</b></font></td></tr>";

                if (ds.Tables[0].Rows[0]["Feedback_rating"].ToString() != "0")
                {
                    strbody += "<tr style='border:solid 1px navy'><td align='left' valign='top' style='border:solid 1px navy'><font size='2' color='#00008A' face='Verdana'>";
                    strbody += "<b>Online Portal for Retired Employees : </b></font></td><td align='left' valign='top' style='border:solid 1px navy'><font color='#00008A' size='2' face='Verdana'>";
                    strbody += "<b>" + ds.Tables[0].Rows[0]["Feedback_rating"].ToString() + "</b></font></td></tr>";
                }

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Satisfied_Desc"].ToString()))
                {
                    strbody += "<tr style='border:solid 1px navy'><td align='left' valign='top' style='border:solid 1px navy'><font size='2' color='#00008A' face='Verdana'>";
                    strbody += "<b>Where you were Highly Satisfied : </b></font></td><td align='left' valign='top' style='border:solid 1px navy'><font color='#00008A' size='2' face='Verdana'>";
                    strbody += "<b>" + ds.Tables[0].Rows[0]["Satisfied_Desc"].ToString() + "</b></font></td></tr>";
                }

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Dissatisfied_Desc"].ToString()))
                {
                    strbody += "<tr style='border:solid 1px navy'><td align='left' valign='top' style='border:solid 1px navy'><font size='2' color='#00008A' face='Verdana'>";
                    strbody += "<b>Where you were Dissatisfied : </b></font></td><td align='left' valign='top' style='border:solid 1px navy'><font color='#00008A' size='2' face='Verdana'>";
                    strbody += "<b>" + ds.Tables[0].Rows[0]["Dissatisfied_Desc"].ToString() + "</b></font></td></tr>";
                }
                strbody += "</table>";

                strbody += "</td></tr><tr><td><p><br>Kindly go through these details. <br /><br><br></p>";
                strbody += "<font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'><hr><br>";
                strbody += "Note: This is system generated mail please do not reply back.</font></td></tr>";
                strbody += "</table>";

                objdal.sendMail_Online(to, from, strbody, subject, "");
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void SendFeedbackResponseMailEmployee(DataSet ds)
    {
        if (ds.Tables[0].Rows.Count > 0)
        {
            string from = ConfigurationManager.AppSettings["from_Online_Portal"].ToString();
            string to = ds.Tables[0].Rows[0]["primary_email"].ToString();
            string subject = "Online Portal- Retired Employees: Feedback";
            string FullName = ds.Tables[0].Rows[0]["salutation"].ToString() + " " + ds.Tables[0].Rows[0]["first_name"].ToString() + " " + ds.Tables[0].Rows[0]["middle_name"].ToString() + " " + ds.Tables[0].Rows[0]["last_name"].ToString();
            StringBuilder Message = new StringBuilder();
            Message.Append("<font color='#00008A' size='3'><table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top'>");
            Message.Append("Dear " + FullName + ",<br/><br/>");
            //
            Message.Append("<strong> Your Feedback Rating: </strong>" + ds.Tables[0].Rows[0]["Feedback_rating"].ToString() + "<br/>");
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Satisfied_Desc"].ToString()))
            {
                Message.Append("<strong> Where you were Highly Satisfied :</strong> " + ds.Tables[0].Rows[0]["Satisfied_Desc"].ToString() + "<br/> ");
            }
            else
            {
                Message.Append("<strong> Where you were Highly Satisfied :</strong> NA <br/> ");
            }

            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Dissatisfied_Desc"].ToString()))
            {
                Message.Append("<strong>Where you were Dissatisfied : </strong>" + ds.Tables[0].Rows[0]["Dissatisfied_Desc"].ToString() + "<br/>");
            }
            else
            {
                Message.Append("<strong> Where you were Dissatisfied :</strong>NA<br/>");
            }
            Message.Append("<strong> Comments :</strong>" + ds.Tables[0].Rows[0]["Comments"].ToString() + "<br/>");
            //
            Message.Append("<br/>Thank you very much for sparing sometime from your busy schedule to give feedback.<br/>");
            Message.Append("We hereby acknowledge the receipt of your feedback.<br/>");
            Message.Append("We have noted your Observation/s in true spirit and definitely revert back with our action/s to serve you better.<br/>");
            Message.Append("Thanking you once again.<br/>");

            Message.Append("<br/><br/><br/>Thanks & Regards,<br>Mazagon Dock Shipbuilders Limited<br/>");
            Message.Append("<br/><br/><br/><strong><em>* This is system generated mail please do not reply back.</em></strong> </td></tr></table> </font>");

           objdal.sendMail_Online(to, from, Message.ToString(), subject, "");
           

        }
    }
    public void ClearField()
    {
        rbtnRating.ClearSelection();
        txtcapcode.Text = string.Empty;
        txtComments.Text = string.Empty;
        txt_Dissatisfied.Text = string.Empty;
        txt_HighlySatisfied.Text = string.Empty;
    }
}