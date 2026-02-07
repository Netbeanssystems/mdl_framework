using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI.HtmlControls;
using System.IO;
using ServiceProvider;

public partial class MDLJobPortal2016_control_payment_status : JobPortalAdminSession
{
    jobportal objdal = new jobportal();
    Job_Admin objAdmin = new Job_Admin();
    IJob_User objuser = new Job_User();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["User_id"] == null)
            {
                Response.Redirect("login.aspx", false);
            }
            string strScript = "";
            if (!IsPostBack)
            {
                if (objdal.Decode(Request.QueryString["id"]) != null)
                {
                    string de_id = objdal.Decode(Request.QueryString["id"]);
                    Bindgrid();
                }
                else
                {
                    Response.Redirect("", false);
                }
                strScript += "<script type='text/javascript'>";
                strScript += "{";
                strScript += "	var frm = document.aspnetForm;";
                strScript += "	var chkSts = checkAllBox.checked;";
                strScript += "	for(i=0;i<frm.length;i++)";
                strScript += "	{  ";
                strScript += "		e=frm.elements[i];";
                strScript += "		if(e.type=='checkbox' && e.name.indexOf('Id') != -1)";
                strScript += "		alert(e.type);";
                strScript += "			e.checked =  chkSts;";
                strScript += "	}";
                strScript += "}";
                strScript += "</script>";
                if (!this.IsClientScriptBlockRegistered("clientScriptCheckAll"))
                {
                    this.RegisterClientScriptBlock("clientScrieptCheckAll", strScript);
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void Bindgrid()
    {
        try
        {
            string de_id = objdal.Decode(Request.QueryString["id"]);
            string Where = "  Where  ";
            Where += " tbl_Job_Applicants.Status='APP' AND  ";
            Where += " tbl_Job_Applicants.Del_Sts='N'  AND ";
            Where += " tbl_Job_Applicants.Id='" + de_id + "' ";

            DataSet ds_GetResponse = objAdmin.GetApplicantFeesDetails(Where);
            if (ds_GetResponse.Tables[0].Rows.Count > 0)
            {

                gd_job_response_list.DataSource = ds_GetResponse;
                gd_job_response_list.DataBind();
                gd_job_response_list.Visible = true;
                datetails.Visible = true;
                lblMessage.Visible = false;
            }
            else
            {

                datetails.Visible = false;
                lblMessage.ForeColor = Color.Maroon;
                lblMessage.Text = "No Record(s) Found.";
                lblMessage.Visible = true;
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
    protected void gd_job_response_list_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                int pagesize;
                pagesize = gd_job_response_list.PageSize;
                //e.Row.Cells[2].Text = ((CurrentPage * pagesize) + e.Row.RowIndex + 1).ToString();

                Label lbl_IsCompleted = (Label)e.Row.FindControl("lbl_IsCompleted");
                Label lbl_full_name = (Label)e.Row.FindControl("lbl_full_name");
                Label lblid = (Label)e.Row.FindControl("lblid");
                Label lblregid = (Label)e.Row.FindControl("lblregid");

                Label lblPerson_With_Disability = (Label)e.Row.FindControl("lblPerson_With_Disability");
                Label lblDisability_Type = (Label)e.Row.FindControl("lblDisability_Type");
                Label lblPayementStatus = (Label)e.Row.FindControl("lblPayementStatus");
                Label lblTransaction_Amount = (Label)e.Row.FindControl("lblTransaction_Amount");
                LinkButton lbtnPaymentDetail = (LinkButton)e.Row.FindControl("lbtnPaymentDetail");
                HtmlAnchor hrefChalanFileName = (HtmlAnchor)e.Row.FindControl("hrefChalanFileName");
                Label lblChalanFileName = (Label)e.Row.FindControl("lblChalanFileName");
                Label lblpaymentReceiptmsg = (Label)e.Row.FindControl("lblpaymentReceiptmsg");
                Label lblPayment_Mode = (Label)e.Row.FindControl("lblPayment_Mode");


                string ISPaymentApplicable = Category_relaxationUser(lblid.Text.ToString(), lblregid.Text.ToString());
                if (lblPerson_With_Disability.Text == "Y")
                {
                    lblDisability_Type.Visible = true;
                }
                else
                {

                    lblDisability_Type.Visible = true;
                    lblDisability_Type.Text = "NA";
                }
                if (lbl_IsCompleted.Text == "C")
                {
                    if (lblPerson_With_Disability.Text == "Y" || ISPaymentApplicable == "N")
                    {
                        lblTransaction_Amount.Visible = true;
                        lblTransaction_Amount.Text = "Not Applicable";
                        lblPayementStatus.Text = "Not Applicable";
                        lblpaymentReceiptmsg.Text = "Not Applicable";
                        lblpaymentReceiptmsg.Visible = true;
                        lbtnPaymentDetail.Visible = false;
                    }
                    else
                    {
                        lblPayementStatus.Text = "Paid";
                        lbtnPaymentDetail.Visible = true;
                        lbtnPaymentDetail.Text = lblTransaction_Amount.Text;
                        if (lblPayment_Mode.Text == "Online")
                        {
                            lblPayment_Mode.Text = "Online";
                            hrefChalanFileName.Visible = false;
                            lblPayment_Mode.Visible = true;
                        }
                        else
                        {
                            hrefChalanFileName.Visible = true;
                            hrefChalanFileName.HRef = "~/MDLJobPortal/writereaddata/Chalan/" + lblChalanFileName.Text;
                            hrefChalanFileName.InnerHtml = "View Payment Receipt";
                        }
                    }
                }
                else
                {
                    if (lblPerson_With_Disability.Text == "Y" || ISPaymentApplicable == "N")
                    {
                        lblTransaction_Amount.Visible = true;
                        lblTransaction_Amount.Text = "Not Applicable";
                        lblPayementStatus.Text = "Not Applicable";
                        lblpaymentReceiptmsg.Text = "Not Applicable";
                        lblpaymentReceiptmsg.Visible = true;
                        lbtnPaymentDetail.Visible = false;

                    }
                    else
                    {
                        lblTransaction_Amount.Visible = true;
                        lblTransaction_Amount.Text = "Not Paid";
                        lblPayementStatus.Text = "Pending";
                        lbtnPaymentDetail.Visible = false;

                        lblpaymentReceiptmsg.Text = "Not Available";
                        lblpaymentReceiptmsg.Visible = true;

                    }
                }




            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet ds = objAdmin.GetApplicantFeesDetails(WhereClause());

            if (ds.Tables[0].Rows.Count > 0)
            {
                gd_job_response_list.DataSource = ds;
                gd_job_response_list.DataBind();
                gd_job_response_list.Visible = true;
                datetails.Visible = true;
                lblMessage.Visible = false;
            }
            else
            {

                datetails.Visible = false;
                lblMessage.ForeColor = Color.Maroon;
                lblMessage.Text = "No Record(s) Found.";
                lblMessage.Visible = true;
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

    public string WhereClause()
    {
        string where = " where ";
        try
        {
            if (Request.QueryString["id"] != null)
            {
                where += "  tbl_Job_Applicants.Id=" + objdal.Decode(Request.QueryString["id"]) + " and tbl_Job_Applicants.Status = 'APP' and tbl_Job_Applicants.Del_Sts = 'N' and ";
            }
            if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() != "0")
            {
                if (ddlsearchbyAcceptanceStatus.SelectedValue == "1" && !string.IsNullOrEmpty(txtSearch.Text.ToString()))
                {
                    where += " dbo.tbl_user_registration.first_name LIKE ('%" + txtSearch.Text.ToString().Trim() + "%') and ";
                }
                else if (ddlsearchbyAcceptanceStatus.SelectedValue == "2" && !string.IsNullOrEmpty(txtSearch.Text.ToString()))
                {
                    where += " dbo.tbl_user_registration.last_name LIKE ('%" + txtSearch.Text.ToString().Trim() + "%') and ";
                }
                else if (ddlsearchbyAcceptanceStatus.SelectedValue == "3" && !string.IsNullOrEmpty(txtSearch.Text.ToString()))
                {
                    where += " dbo_mdl.tbl_login_user.Unique_Reg_Id LIKE ('%" + txtSearch.Text.ToString().Trim() + "%') and ";
                }
                else if (ddlsearchbyAcceptanceStatus.SelectedValue == "4" && !string.IsNullOrEmpty(txtSearch.Text.ToString()))
                {
                    where += " dbo.tbl_user_registration.primary_email LIKE ('%" + txtSearch.Text.ToString().Trim() + "%') and ";
                }
                else if (ddlsearchbyAcceptanceStatus.SelectedValue == "5" && !string.IsNullOrEmpty(txtSearch.Text.ToString()))
                {
                    where += " dbo.tbl_user_registration.reg_Id in (select reg_Id from dbo_mdl.tbl_Job_Applicants where Job_reg_No = '" + txtSearch.Text.ToString().Trim() + "') and ";
                }
            }
            if (ddlcategory.SelectedValue.ToString() != "Select")
            {
                where += " dbo_mdl.tbl_Job_Applicants.Category='" + ddlcategory.SelectedItem.Text.ToString() + "' and ";
            }
            if (!where.Trim().Equals(""))
            {
                where = where.Substring(0, where.Length - 4);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return where;
    }
    protected void lbtnback_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("job_post_list.aspx", false);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void lbtnPaymentDetail_OnClick(object sender, EventArgs e)
    {
        try
        {
            string ProcessingFees_Id = ((LinkButton)sender).CommandArgument;

            ModalPopupExtender1.Show();

            string de_id = objdal.Decode(Request.QueryString["id"]);
            string Where = "  Where  ";
            Where += " tbl_Job_Applicants.Status='APP' AND  ";
            Where += " tbl_Job_Applicants.Del_Sts='N'  AND ";
            Where += " tbl_Job_Applicants.ProcessingFees_Id='" + ProcessingFees_Id + "' ";

            DataSet ds = objAdmin.GetApplicantFeesDetails(Where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["DateOfRemitance"].ToString()))
                {
                    lblFullName.Text = ds.Tables[0].Rows[0]["salutation"].ToString() + " " + ds.Tables[0].Rows[0]["first_name"].ToString() + " " + ds.Tables[0].Rows[0]["Father_First_Name"].ToString() + " " + ds.Tables[0].Rows[0]["last_name"].ToString();
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Job_title"].ToString()))
                {
                    lblJobTitle.Text = ds.Tables[0].Rows[0]["Job_title"].ToString();
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Job_reg_No"].ToString()))
                {
                    lblJobRegiNumber.Text = ds.Tables[0].Rows[0]["Job_reg_No"].ToString();
                }
                lbl_payment_mode.Text = ds.Tables[0].Rows[0]["Payment_Mode"].ToString();

                if (ds.Tables[0].Rows[0]["Payment_Mode"].ToString() == "Online")
                {
                    divOffline.Visible = false;
                    divOnline.Visible = true;
                    lbl_payment_typeOnline.Text = ds.Tables[0].Rows[0]["payment_type"].ToString();
                    lbl_payment_dateOnline.Text = ds.Tables[0].Rows[0]["payment_date"].ToString();
                    lbl_Transaction_AmountOnline.Text = ds.Tables[0].Rows[0]["Transaction_Amount"].ToString();
                    lbl_payment_detailOnline.Text = ds.Tables[0].Rows[0]["payment_detail"].ToString();
                    lbl_payment_referenceOnline.Text = ds.Tables[0].Rows[0]["payment_reference"].ToString();

                }
                else
                {
                    divOffline.Visible = true;
                    divOnline.Visible = false;
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["DateOfRemitance"].ToString()))
                    {
                        lblDateRemitance.Text = ds.Tables[0].Rows[0]["DateOfRemitance"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["BankCode"].ToString()))
                    {
                        lblBankCode.Text = ds.Tables[0].Rows[0]["BankCode"].ToString();
                    }

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["BankBranch"].ToString()))
                    {
                        lblBankBranch.Text = ds.Tables[0].Rows[0]["BankBranch"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Journal_number"].ToString()))
                    {
                        lblJournal_number.Text = ds.Tables[0].Rows[0]["Journal_number"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Transaction_Amount"].ToString()))
                    {
                        lblTransaction_Amount.Text = ds.Tables[0].Rows[0]["Transaction_Amount"].ToString();
                    }
                }
            }
            else
            {
                Clearpopup();
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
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

            #region MDL Empolyee

            if (ds_User.Tables[0].Rows[0]["Is_MDL_Employee"].ToString() == "Y")
            {
                if (ds_User.Tables[0].Rows[0]["Category"].ToString() == "General" || ds_User.Tables[0].Rows[0]["Category"].ToString() == "OBC" || ds_User.Tables[0].Rows[0]["Category"].ToString() == "SC" || ds_User.Tables[0].Rows[0]["Category"].ToString() == "ST")
                {

                    for (int i = 0; i < get_post_id.Length; i++)
                    {
                        if (get_post_id[i] == "mdl")
                        {
                            if (ds.Tables[0].Rows[0]["Mdl_fees"].ToString() == null || ds.Tables[0].Rows[0]["Mdl_fees"].ToString() == "" || ds.Tables[0].Rows[0]["Mdl_fees"].ToString() == "0")
                            {
                                FeesAmount = "N";
                            }
                            else
                            {
                                FeesAmount = ds.Tables[0].Rows[0]["Mdl_fees"].ToString();
                            }
                        }
                    }
                }
            }
            #endregion
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return FeesAmount;
    }



    public void Clearpopup()
    {
        lblTransaction_Amount.Text = string.Empty;
        lblJournal_number.Text = string.Empty;
        lblBankBranch.Text = string.Empty;
        lblBankCode.Text = string.Empty;
        lblDateRemitance.Text = string.Empty;
        lbl_payment_referenceOnline.Text = string.Empty;
        lbl_payment_detailOnline.Text = string.Empty;
        lbl_Transaction_AmountOnline.Text = string.Empty;
        lbl_payment_typeOnline.Text = string.Empty;
        lbl_payment_mode.Text = string.Empty;
        lblJobRegiNumber.Text = string.Empty;
        lblJobTitle.Text = string.Empty;
        lblFullName.Text = string.Empty;
    }
}