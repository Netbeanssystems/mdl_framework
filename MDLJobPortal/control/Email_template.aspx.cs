using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using System.Text.RegularExpressions;
using System.Net;

public partial class Email_template : JobPortalAdminSession
{

    biztbl_job_apply obj_job_apply = new biztbl_job_apply();
    biztbl_email_template obj_email_template = new biztbl_email_template();
    biztbl_Candidate_Audit_Trail obj_canaudit = new biztbl_Candidate_Audit_Trail();
    jobportal objdal = new jobportal();
    Job_Admin objAdmin = new Job_Admin();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
             
            Get_email_template();
        }
    }

    protected void btn_SendMail_Click(object sender, EventArgs e)
    {
        try
        {
            object[] InsertObj = new object[6];
            InsertObj[0] = ddlTemplate.SelectedValue;
            //
            //string title = (txt_EmailTemplate.Value).ToString();
            //string act_file = Regex.Replace(title, "<.*?>", String.Empty);

            string act_file = WebUtility.HtmlEncode((txt_EmailTemplate.Value).ToString());
            InsertObj[1] = act_file.ToString(); 
            //
            // InsertObj[1] = txt_EmailTemplate.Value; 
            InsertObj[2] =txt_Subject.Text.ToString();
            InsertObj[3] =txt_Subject.Text;
            if (chkyesno.Checked)
            {
                InsertObj[4] = "Y";
            }
            else
            {
                InsertObj[4] = "N";
            }
            InsertObj[5] = rbldefault.SelectedValue;
            string msg = objAdmin.UpdateEmailFormats(InsertObj);
            if (msg == "1")
            {
                lblMessage.Visible = true;
                lblMessage.Text = "Email Template Updated Successfully.";
                int a = Convert.ToInt32(ddlTemplate.SelectedValue);
                LoadEmailFormat(a);
                Get_email_template();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void btn_Show_Click(object sender, EventArgs e)
    {
        int a = Convert.ToInt32(ddlTemplate.SelectedValue);
        LoadEmailFormat(a);
    }
   
    private void Get_email_template()
    {
        try
        {
            obj_email_template.Searchtbl_email_template();
            ddlTemplate.DataSource = obj_email_template.Dstbl_email_template.Tables[0];
            ddlTemplate.DataTextField = "Email_title";
            ddlTemplate.DataValueField = "Id";
            ddlTemplate.DataBind();
            ddlTemplate.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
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

    private void LoadEmailFormat(Int32 Id)
    {
        try
        {
            DataSet dsemailformat = objAdmin.GetemailFormatByID(Id);
            if (dsemailformat.Tables[0].Rows.Count > 0)
            {
                ddlTemplate.SelectedValue = dsemailformat.Tables[0].Rows[0]["Id"].ToString();
                //  string act_file = WebUtility.HtmlDecode(dsemailformat.Tables[0].Rows[0]["Email_body"].ToString());
                txt_EmailTemplate.Value = WebUtility.HtmlDecode(dsemailformat.Tables[0].Rows[0]["Email_body"].ToString());
                //
                //  txt_EmailTemplate.Value = dsemailformat.Tables[0].Rows[0]["Email_body"].ToString();
                txt_Subject.Text = dsemailformat.Tables[0].Rows[0]["Email_subject"].ToString();
                if (dsemailformat.Tables[0].Rows[0]["Attach_link"].ToString() == "Y")
                {
                    chkyesno.Checked = true;
                }
                else
                {
                    chkyesno.Checked = false;
                }
                rbldefault.SelectedValue = dsemailformat.Tables[0].Rows[0]["Set_default"].ToString();
                divData.Visible = true;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

     
}