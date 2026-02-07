using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using System.Text;
using System.Web.UI.HtmlControls;
using System.IO;
using System.Net;
using ServiceProvider;
using System.Data.SqlClient;
using System.Configuration;
public partial class control_response_details : JobPortalAdminSession
{
    #region Object Initialization
    biztbl_job_apply obj_job_apply = new biztbl_job_apply();
    biztbl_email_template obj_email_template = new biztbl_email_template();
    biztbl_Candidate_Audit_Trail obj_canaudit = new biztbl_Candidate_Audit_Trail();
    jobportal objdal = new jobportal();
    Job_Admin objAdmin = new Job_Admin();
    IJob_User objuser = new Job_User();
    #endregion
    string where = "";
	
	public static string connect = ConfigurationManager.ConnectionStrings["MDLVendorconnect"].ConnectionString;

    #region Page Load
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
                if (objdal.Decode(Request.QueryString["id"]) != null && (Request.QueryString["title"]) != null)
                {
                    JobScheduleData();
                    string de_id = objdal.Decode(Request.QueryString["id"]);
                    string job_title = (Request.QueryString["title"].ToString());
                    string mess_title = Request.QueryString["title"].ToString();
                    lbl_title.Text = mess_title;

                    //string loginCat = (Session["Login_cat"].ToString()).Trim();
                    //if (loginCat == "ADMITS" || loginCat == "ADMHR")
                    //{
                    ddlsearchbyAcceptanceStatus.Items.FindByValue("8").Selected = true;
                    //}

                    string Where = bind_Grid_search();
                    BindGridFilterData(Where);
                    Get_email_template();
                    BindDropDownTechnical();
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
            btn_delete.Visible = true;

            if (Session["Login_cat"].ToString().Trim() == "ADMITS")
            {
                trEmailTemplate.Visible = false;
                btn_delete.Visible = false;
                btn_delete1.Visible = false;
                spn_downloadExcel.Visible = false;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void JobScheduleData()
    {
        try
        {
            DataSet ds = objAdmin.GetResponseDetailsByJobId(objdal.Decode(Request.QueryString["id"].ToString()));
            if (ds.Tables[0].Rows.Count > 0)
            {

                ViewState["Jobnumber"] = ds.Tables[0].Rows[0]["Job_reg_No"].ToString();
                string Last_date_apply = ds.Tables[0].Rows[0]["Last_date_apply"].ToString();
                DateTime myDate = DateTime.ParseExact(Last_date_apply, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                if (myDate >= DateTime.Today)
                {
                    lblJobsts.Text = "OPEN";
                    divWtSchedule.Visible = false;
                    piSchedule.Visible = false;
                    lbljoblastdate.Text = Last_date_apply;
                }
                else
                {
                    lblJobsts.Text = "Closed on ";
                    lbljoblastdate.Text = Last_date_apply;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public void BindGridFilterData(string Where)
    {
        try
        {
            DataSet ds_GetResponse = objAdmin.GetApplicantFeesDetails(Where);
            if (ds_GetResponse.Tables[0].Rows.Count > 0)
            {
                //hfISExecutive.Value = ds_GetResponse.Tables[0].Rows[0]["IsExecutive"].ToString();
                //gd_job_response_list.DataSource = ds_GetResponse.Tables[0];
                //gd_job_response_list.DataBind();
                //datetails.Visible = true;
                //lblMessage.Visible = false;
                //btn_delete.Visible = true;

                hfISExecutive.Value = ds_GetResponse.Tables[0].Rows[0]["IsExecutive"].ToString();
                tblPaging.Visible = true;
                _PageDataSource.DataSource = ds_GetResponse.Tables[0].DefaultView;
                _PageDataSource.AllowPaging = true;
                _PageDataSource.PageSize = gd_job_response_list.PageSize;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                ViewState["TotalPages"] = _PageDataSource.PageCount;

                this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
                this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
                this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
                gd_job_response_list.DataSource = _PageDataSource;
                gd_job_response_list.DataBind();
                gd_job_response_list.Visible = true;
                doPaging();
                if (_PageDataSource.PageCount == 1)
                {
                    dlPaging.Visible = false;
                }

                datetails.Visible = true;
                lblMessage.Visible = false;
                btn_delete.Visible = true;


            }
            else
            {
                btn_delete.Visible = false;
                btn_delete1.Visible = false;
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

    public string bind_Grid_search()
    {
        where = " Where ";
        try
        {
            if (Request.QueryString["id"] != null)
            {
                where +=" dbo_mdl.tbl_post_job.Id=" + objdal.Decode(Request.QueryString["id"]) + " and tbl_Job_Applicants.Status = 'APP' and tbl_Job_Applicants.Del_Sts = 'N' and ";
            }
            if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() != "0")
            {
                if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "1")
                {
                    where += " tbl_Job_Applicants.IsAccepted='N' and ";
                }
                else if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "2")
                {
                    where += " tbl_Job_Applicants.IsAccepted='Y' and ";

                }
                else if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "3")
                {
                    where += " tbl_Job_Applicants.sh_wt='Y' and tbl_Job_Applicants.sh_PI='N' and tbl_Job_Applicants.PEME_SH_Sts='H' and  tbl_Job_Applicants.sh_final='N' and ";
                }
                else if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "4")
                {
                    where += " tbl_Job_Applicants.sh_wt='Y'  and  tbl_Job_Applicants.sh_PI='Y'  and tbl_Job_Applicants.PEME_SH_Sts='H' and  tbl_Job_Applicants.sh_final='N' and ";
                }
                else if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "10")
                {
                    where += " tbl_Job_Applicants.sh_wt='Y'  and  tbl_Job_Applicants.sh_PI='Y'  and tbl_Job_Applicants.PEME_SH_Sts='H' and  tbl_Job_Applicants.sh_final='Y' and ";
                }
                else if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "11")
                {
                    where += " tbl_Job_Applicants.sh_wt='Y'  and  tbl_Job_Applicants.sh_PI='Y'  and tbl_Job_Applicants.PEME_SH_Sts='F' and  tbl_Job_Applicants.sh_final='Y' and ";
                }
                else if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "5")
                {
                    where += " tbl_user_registration.Person_With_Disability='Y' and ";
                }
                else if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "6")
                {
                    where += " tbl_user_registration.gender='Male' and ";
                }
                else if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "7")
                {
                    where += " tbl_user_registration.gender='Female' and ";
                }
                //
                else if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "8")
                {
                    where += " tbl_Job_Applicants.IsCompleted='C' and ";
                }
                else if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "9")
                {
                    where += " (tbl_Job_Applicants.IsCompleted='I' OR tbl_Job_Applicants.IsCompleted='P') and ";
                }
            }
            if (ddlcategory.SelectedValue.ToString() != "Select")
            {
                where += " tbl_Job_Applicants.Category='" + ddlcategory.SelectedItem.Text.ToString() + "' and ";
            }

            //Search

            if (!string.IsNullOrEmpty(txt_job_reg_no.Text.ToString()))
            {
                where += " tbl_Job_Applicants.Job_reg_No like '%" + txt_job_reg_no.Text.ToString() + "%' and ";
            }
            if (!string.IsNullOrEmpty(txt_FirstName.Text.ToString()))
            {
                where += " tbl_user_registration.first_name like '%" + txt_FirstName.Text.ToString() + "%' and ";
            }
            if (!string.IsNullOrEmpty(txt_MiddleName.Text.ToString()))
            {
                where += " tbl_user_registration.middle_name like '%" + txt_MiddleName.Text.ToString() + "%' and ";
            }
            if (!string.IsNullOrEmpty(txt_LastName.Text.ToString()))
            {
                where += " tbl_user_registration.last_name like '%" + txt_LastName.Text.ToString() + "%' and ";
            }
            //

            #region From & To Date

            if (!string.IsNullOrEmpty(txtFrom_date.Text) && string.IsNullOrEmpty(txtTo_date.Text))
            {
                where += " convert(datetime,convert(varchar(50),tbl_user_registration.Added_On,103),103)=convert(datetime,convert(varchar(50),'" + txtFrom_date.Text.ToString() + "',103),103) and ";
            }
            if (string.IsNullOrEmpty(txtFrom_date.Text) && !string.IsNullOrEmpty(txtTo_date.Text))
            {
                where += " convert(datetime,convert(varchar(50),tbl_user_registration.Added_On,103),103)=convert(datetime,convert(varchar(50),'" + txtTo_date.Text.ToString() + "',103),103) and ";
            }
            if (!string.IsNullOrEmpty(txtFrom_date.Text) && !string.IsNullOrEmpty(txtTo_date.Text))
            {
                where += " convert(datetime,convert(varchar(50),tbl_user_registration.Added_On,103),103)>= convert(datetime,convert(varchar(50),'" + txtFrom_date.Text.ToString() + "',103),103) and convert(datetime,convert(varchar(50),tbl_user_registration.Added_On,103),103)<= convert(datetime,convert(varchar(50),'" + txtTo_date.Text.ToString() + "',103),103) and ";
            }
            #endregion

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

    private void Get_email_template()
    {
        try
        {
            obj_email_template.Searchtbl_email_template();
            ddl_email_template.DataSource = obj_email_template.Dstbl_email_template.Tables[0];
            ddl_email_template.DataTextField = "Email_title";
            ddl_email_template.DataValueField = "Id";
            ddl_email_template.DataBind();
            ddl_email_template.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindDropDownTechnical()
    {
        try
        {
            ddlStdComments.Items.Clear();
            DataSet ds = objAdmin.Get_AppropvedStandardComments();
            if (ds.Tables[0].Rows.Count > 0)
            {
                ddlStdComments.Items.Add(new ListItem("Select", "0"));
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    ddlStdComments.Items.Add(new ListItem(dr["stdComment_name"].ToString(), dr["stdComment_Id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    #endregion

    #region GridView Events
    protected void gd_job_response_list_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lbl_status = (Label)e.Row.FindControl("lbl_status");
                Label lbl_IsCompleted = (Label)e.Row.FindControl("lbl_IsCompleted");
                Label lblid = (Label)e.Row.FindControl("lblid");
                Label lblregid = (Label)e.Row.FindControl("lblregid");
                Label lblPerson_With_Disability = (Label)e.Row.FindControl("lblPerson_With_Disability");
                Label lbl_pd = (Label)e.Row.FindControl("lbl_pd");
                if (lblPerson_With_Disability.Text.ToString() == "N")
                {
                    lbl_pd.Text = "NA";
                }
                else
                {
                    lbl_pd.ForeColor = System.Drawing.Color.Red;
                }

                HtmlAnchor hrefFile = (HtmlAnchor)e.Row.FindControl("hrefFile");
                Label lbl_IsAccepted = (Label)e.Row.FindControl("lbl_IsAccepted");
                Label lbl_IsAccepted_Status = (Label)e.Row.FindControl("lbl_IsAccepted_Status");
                ImageButton ImageButton1 = (ImageButton)e.Row.FindControl("ImageButton1");
                ImageButton imgbtn_active = (ImageButton)e.Row.FindControl("imgbtn_active");
                Label lblApp_statuswt = (Label)e.Row.FindControl("lblApp_statuswt");
                Label lblApp_statusPI = (Label)e.Row.FindControl("lblApp_statusPI");
                Label lblAppStatus = (Label)e.Row.FindControl("lblAppStatus");
                Label lblIsExecutive = (Label)e.Row.FindControl("lblIsExecutive");
                Label lblcommment = (Label)e.Row.FindControl("lblcommment");
                Label lblPEME_SH_Sts = (Label)e.Row.FindControl("lblPEME_SH_Sts");
                Label lblsh_final = (Label)e.Row.FindControl("lblsh_final");
                Label lbl_roll_no = (Label)e.Row.FindControl("lbl_roll_no");
                Label lbl_login_id = (Label)e.Row.FindControl("lbl_login_id");
                Label lbl_password = (Label)e.Row.FindControl("lbl_password");
                Label lblwt_date = (Label)e.Row.FindControl("lblwt_date");
                Label lblPI_date = (Label)e.Row.FindControl("lblPI_date");

                string roll_no = lbl_roll_no.Text.ToString();
                string login_id = lbl_login_id.Text.ToString();
                string password = lbl_password.Text.ToString();

                Label lblPI_City = (Label)e.Row.FindControl("lblPI_City");
                Label lblPI_venue = (Label)e.Row.FindControl("lblPI_venue");
                Label lblPI_street1 = (Label)e.Row.FindControl("lblPI_street1");
                Label lblLast_date_apply = (Label)e.Row.FindControl("lblLast_date_apply");
                Label lblPI_Attendance = (Label)e.Row.FindControl("lblPI_Attendance");
                Label lblwt_Attendance = (Label)e.Row.FindControl("lblwt_Attendance");
                Label lbl_Allow_PI = (Label)e.Row.FindControl("lbl_Allow_PI");

                Label lbl_AddedComment_By = (Label)e.Row.FindControl("lbl_AddedComment_By");
                Label lbl_AddedTechCommentBy = (Label)e.Row.FindControl("lbl_AddedTechCommentBy");


                //
                if (lblIsExecutive.Text == "Y")
                {
                    hrefFile.HRef = "preview.aspx?reg_id=" + objdal.Encode(lblregid.Text.ToString()) + "&id=" + objdal.Encode(lblid.Text.ToString()) + "&isCompleted=" + objdal.Encode(lbl_IsCompleted.Text.ToString());
                }
                else
                {
                    hrefFile.HRef = "PreviewNE.aspx?reg_id=" + objdal.Encode(lblregid.Text.ToString()) + "&id=" + objdal.Encode(lblid.Text.ToString()) + "&isCompleted=" + objdal.Encode(lbl_IsCompleted.Text.ToString());
                }
                if (lbl_status.Text.ToString() == "C")
                {
                    DateTime myDate = DateTime.ParseExact(lblLast_date_apply.Text.ToString(), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    lbl_IsCompleted.Text = "Submitted <br/> Successfully";
                    lbl_IsCompleted.CssClass = "Approve";
                    //lbl_IsCompleted.ForeColor = System.Drawing.Color.Blue;
                    if (lbl_IsAccepted.Text == "Y")
                    {
                        if (myDate <= DateTime.Today)
                        {
                            #region Application Status

                            if (lblPEME_SH_Sts.Text.ToString() == "F")
                            {
                                lblAppStatus.Text = "Medically Fit";
                                lblAppStatus.Visible = true;
                            }
                            else if (lblPEME_SH_Sts.Text.ToString() == "U")
                            {
                                lblAppStatus.Text = "Rejected Because PEME Exam Not Qualify";
                                lblAppStatus.Visible = true;
                            }
                            else if (lblsh_final.Text.ToString() == "Y")
                            {
                                lblAppStatus.Text = "Provisionally Selected";
                                lblAppStatus.Visible = true;
                            }
                            else if (lblsh_final.Text.ToString() == "R")
                            {
                                lblAppStatus.Text = "Rejected For PEME Exam";
                                lblAppStatus.Visible = true;
                            }
                            //15 01 18 Directly Allow for PI Step (Shortlist Logic)
                            else if (lbl_Allow_PI.Text.ToString() == "Y" && lblApp_statuswt.Text.ToString() == "Y" && lblApp_statusPI.Text.ToString() == "Y" && roll_no == "" && login_id == "" && password == "" && lblwt_date.Text.ToString() == "" && lblPI_City.Text != "" && lblPI_venue.Text != "" && lblPI_street1.Text != "" && lblPI_date.Text != "")
                            {
                                lblAppStatus.Text = "Shortlisted For PI";
                                lblAppStatus.Visible = true;
                            }
                            //15 01 18 Directly Allow for PI Step (Reject Logic)
                            else if (lbl_Allow_PI.Text.ToString() == "Y" && lblApp_statuswt.Text.ToString() == "Y" && lblApp_statusPI.Text.ToString() == "R" && roll_no == "" && login_id == "" && password == "" && lblwt_date.Text.ToString() == "")
                            {
                                lblAppStatus.Text = "Rejected for PI";
                                lblAppStatus.Visible = true;
                            }

                            //
                            else if (lblApp_statuswt.Text.ToString() == "Y" && lblApp_statusPI.Text.ToString() == "Y" && roll_no != "" && login_id != "" && password != "" && lblwt_date.Text.ToString() != "")
                            {
                                if (lblPI_date.Text.ToString() != "" && lblPI_City.Text != "" && lblPI_venue.Text != "" && lblPI_street1.Text != "")
                                {
                                    lblAppStatus.Text = "Shortlisted For PI";
                                    lblAppStatus.Visible = true;
                                }
                                else
                                {
                                    lblAppStatus.Text = "Shortlisted For WT";
                                    lblAppStatus.Visible = true;
                                }

                            }
                            else if (lblApp_statuswt.Text.ToString() == "Y" && lblApp_statusPI.Text.ToString() == "R" && roll_no != "" && login_id != "" && password != "" && lblwt_date.Text.ToString() != "")
                            {
                                string Where = "  Where  ";
                                Where += " dbo_mdl.tbl_Job_Applicants.sh_PI='Y' AND dbo_mdl.tbl_Job_Applicants.PI_date!='' AND dbo_mdl.tbl_Job_Applicants.id='" + lblid.Text.ToString() + "' order by tbl_Job_Applicants.PI_date desc ";
                                DataSet ds = objAdmin.GetApplicantFeesDetails(Where);
                                if (ds.Tables[0].Rows.Count > 0)
                                {
                                    lblAppStatus.Text = "Rejected for Personal Interview";
                                    lblAppStatus.Visible = true;
                                }
                                else
                                {
                                    lblAppStatus.Text = "Shortlisted For WT";
                                    lblAppStatus.Visible = true;
                                }
                            }
                            //
                            else if (lblApp_statuswt.Text.ToString() == "Y" && lblApp_statusPI.Text.ToString() == "N" && lblwt_Attendance.Text.ToString() == "N" && roll_no != "" && login_id != "" && password != "" && lblwt_date.Text.ToString() != "" && (lblPI_City.Text == "" && lblPI_venue.Text == "" && lblPI_street1.Text == ""))
                            {
                                string Where = "  Where  ";
                                Where += " dbo_mdl.tbl_Job_Applicants.sh_PI='Y' AND dbo_mdl.tbl_Job_Applicants.PI_date!='' AND dbo_mdl.tbl_Job_Applicants.id='" + lblid.Text.ToString() + "' order by tbl_Job_Applicants.PI_date desc ";
                                DataSet ds = objAdmin.GetApplicantFeesDetails(Where);
                                if (ds.Tables[0].Rows.Count > 0)
                                {
                                    lblAppStatus.Text = "Rejected for Personal Interview Because Written Test Absent";
                                    lblAppStatus.Visible = true;
                                }
                                else
                                {
                                    lblAppStatus.Text = "Shortlisted For WT";
                                    lblAppStatus.Visible = true;
                                }
                            }
                            //
                            else if (lblApp_statuswt.Text.ToString() == "Y" && lblApp_statusPI.Text.ToString() == "N" && roll_no == "" && login_id == "" && password == "" && lblwt_date.Text.ToString() == "")
                            {
                                lblAppStatus.Text = "Shortlisted For WT";
                                lblAppStatus.Visible = true;
                            }
                            else if (lblApp_statuswt.Text.ToString() == "N" && roll_no == "" && login_id == "" && password == "")
                            {
                                string Where = "  Where  ";
                                Where += " dbo_mdl.tbl_Job_Applicants.sh_wt='Y' AND dbo_mdl.tbl_Job_Applicants.wt_date!='' AND dbo_mdl.tbl_Job_Applicants.id='" + lblid.Text.ToString() + "' order by tbl_Job_Applicants.wt_date desc ";
                                DataSet ds = objAdmin.GetApplicantFeesDetails(Where);
                                if (ds.Tables[0].Rows.Count > 0)
                                {
                                    lblAppStatus.Text = "Rejected for Written Test";
                                    lblAppStatus.Visible = true;
                                }
                            }
                            else
                            {
                                lblAppStatus.Text = "NA";
                                lblAppStatus.Visible = true;
                            }

                            #endregion
                        }
                        else
                        {
                            lblAppStatus.Text = "NA";
                            lblAppStatus.Visible = true;
                        }
                    }
                    else
                    {
                        if (myDate <= DateTime.Today && lblApp_statuswt.Text.ToString() == "N" && roll_no == "" && login_id == "" && password == "")
                        {
                            string Where = "  Where  ";
                            Where += " dbo_mdl.tbl_Job_Applicants.sh_wt='Y' AND dbo_mdl.tbl_Job_Applicants.wt_date!='' AND dbo_mdl.tbl_Job_Applicants.id='" + lblid.Text.ToString() + "' order by tbl_Job_Applicants.wt_date desc ";
                            DataSet ds = objAdmin.GetApplicantFeesDetails(Where);
                            if (ds.Tables[0].Rows.Count > 0)
                            {
                                lblAppStatus.Text = "Rejected for Written Test";
                                lblAppStatus.Visible = true;
                            }
                            else
                            {
                                lblAppStatus.Text = "NA";
                                lblAppStatus.Visible = true;
                            }
                        }
                        else
                        {
                            lblAppStatus.Text = "NA";
                            lblAppStatus.Visible = true;
                        }
                    }
                }
                else
                {
                    lblAppStatus.Text = "NA";
                    lblAppStatus.Visible = true;
                    lbl_IsCompleted.Text = "Incomplete";
                }
                if (lbl_status.Text.ToString() == "BLK")
                {
                    lbl_status.CssClass = "Block";
                }
                if (lbl_status.Text.ToString() == "APP")
                {
                    lbl_status.CssClass = "Approve";
                }
                Label lbl_reject_sts = (Label)e.Row.FindControl("lbl_reject_sts");

                Label lblPayementStatus = (Label)e.Row.FindControl("lblPayementStatus");
                Label lblTransaction_Amount = (Label)e.Row.FindControl("lblTransaction_Amount");
                LinkButton lbtnPaymentDetail = (LinkButton)e.Row.FindControl("lbtnPaymentDetail");
                //HtmlAnchor hrefChalanFileName = (HtmlAnchor)e.Row.FindControl("hrefChalanFileName");
                LinkButton hrefChalanFileName = (LinkButton)e.Row.FindControl("hrefChalanFileName");
                Label lblChalanFileName = (Label)e.Row.FindControl("lblChalanFileName");
                Label lblpaymentReceiptmsg = (Label)e.Row.FindControl("lblpaymentReceiptmsg");
                Label lbl_IsCompleted1 = (Label)e.Row.FindControl("lbl_IsCompleted1");
                Label lblPayment_Mode = (Label)e.Row.FindControl("lblPayment_Mode");

                string ISPaymentApplicable = Category_relaxationUser(lblid.Text.ToString(), lblregid.Text.ToString());

                if (lbl_IsCompleted1.Text == "C")
                {
                    if (lblPerson_With_Disability.Text == "Y" || ISPaymentApplicable == "N")
                    {
                        lblTransaction_Amount.Visible = true;
                        lblTransaction_Amount.Text = "Not Applicable";
                        lblpaymentReceiptmsg.Text = "Not Applicable";
                        lblpaymentReceiptmsg.Visible = true;
                        lbtnPaymentDetail.Visible = false;
                    }
                    else
                    {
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
                            //hrefChalanFileName.HRef = "~/MDLJobPortal/writereaddata/Chalan/" + lblChalanFileName.Text;
                            //hrefChalanFileName.InnerHtml = "View Payment Receipt";
                            hrefChalanFileName.Text = "View Payment Receipt";
                        }
                    }
                }
                else
                {
                    if (lblPerson_With_Disability.Text == "Y" || ISPaymentApplicable == "N")
                    {
                        lblTransaction_Amount.Visible = true;
                        lblTransaction_Amount.Text = "Not Applicable";
                        lblpaymentReceiptmsg.Text = "Not Applicable";
                        lblpaymentReceiptmsg.Visible = true;
                        lbtnPaymentDetail.Visible = false;
                    }
                    else
                    {
                        lblTransaction_Amount.Visible = false;
                        lblPayementStatus.Text = "Pending";
                        lbtnPaymentDetail.Visible = false;

                        lblpaymentReceiptmsg.Text = "Not Available";
                        lblpaymentReceiptmsg.Visible = true;
                    }
                }

                //
                Label lblFinal_reject_sts = (Label)e.Row.FindControl("lblFinal_reject_sts");
                Label lblFinal_reject_date = (Label)e.Row.FindControl("lblFinal_reject_date");
                DateTime Last_date_Job_apply = DateTime.ParseExact(lblLast_date_apply.Text.ToString(), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                //Added by sagar
                if (Last_date_Job_apply <= DateTime.Today && lblFinal_reject_sts.Text == "Y")
                {
                    lblAppStatus.Text = "Final Rejected <br/> " + lblFinal_reject_date.Text;
                    lblAppStatus.Visible = true;
                }
                //
                if (!string.IsNullOrEmpty(lbl_AddedComment_By.Text) || !string.IsNullOrEmpty(lbl_AddedTechCommentBy.Text))
                {
                    if (lbl_IsAccepted.Text.ToString() == "Y")
                    {
                        lbl_IsAccepted_Status.Text = "Accepted";
                        ImageButton1.Visible = true;
                        //e.Row.BackColor = System.Drawing.Color.FromName("#333");
                        e.Row.Attributes.Add("name", "accept");
                    }
                    else if (lbl_IsAccepted.Text.ToString() == "N")
                    {
                        lbl_IsAccepted_Status.Text = "Rejected";
                        imgbtn_active.Visible = true;
                        //e.Row.BackColor = System.Drawing.Color.FromName("#f7d6dc");
                        e.Row.Attributes.Add("name", "reject");
                    }
                }
                else if (lblFinal_reject_sts.Text.ToString() == "Y")
                {
                    lbl_IsAccepted_Status.Text = "Rejected";
                    imgbtn_active.Visible = true;
                    e.Row.Attributes.Add("name", "reject");
                }
                else
                {
                    lbl_IsAccepted_Status.Text = "NA";
                    imgbtn_active.Visible = true;
                    e.Row.Attributes.Add("name", "noaction");
                }
                //
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void gd_job_response_list_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            gd_job_response_list.PageIndex = e.NewPageIndex;
            string Where = bind_Grid_search();
            BindGridFilterData(Where);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    #endregion

    protected void btn_delete_Click(object sender, EventArgs e)
    {
        try
        {
            string reg_Ids = strCheckBoxId(gd_job_response_list);
            if (reg_Ids != "")
            {
                string success = objAdmin.Delete_User_Response(reg_Ids);
                if (success == "1")
                {
                    string Where = bind_Grid_search();
                    BindGridFilterData(Where);
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Record(s) Deleted Successfully!";
                }
                else
                {
                    string Where = bind_Grid_search();
                    BindGridFilterData(Where);
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Records not Deleted.";
                }
            }

            if (reg_Ids == "")
            {
                lblMessage.Visible = true;
                lblMessage.ForeColor = Color.Maroon;
                lblMessage.Text = " Please select atleast one record ";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private string strCheckBoxId(GridView gd_job_details_list)
    {
        string id = "";
        try
        {
            int Count = gd_job_details_list.Rows.Count;
            int ch = 0;
            foreach (GridViewRow gvrow in gd_job_details_list.Rows)
            {
                CheckBox chk = (CheckBox)gvrow.FindControl("chk");
                if (chk.Checked)
                {
                    ch++;
                    if (id.Equals(""))
                    {
                        Label lblregid = (Label)gvrow.FindControl("lblregid");
                        string p_id = lblregid.Text;
                        id = "" + p_id + "";
                    }
                    else
                    {
                        Label lblregid = (Label)gvrow.FindControl("lblregid");
                        string p_id = lblregid.Text;

                        id = id + "," + p_id + "";
                    }
                }
            }
            if (ch == Count)
            {
                if (gd_job_details_list.PageIndex != 0)
                {
                    gd_job_details_list.PageIndex = gd_job_details_list.PageIndex - 1;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return id;
    }
    private string strGetSelectedReg_id(GridView gd_job_details_list)
    {
        string reg_id = "";
        foreach (GridViewRow gvrow in gd_job_details_list.Rows)
        {
            CheckBox chk = (CheckBox)gvrow.FindControl("chk");
            Label lblregid = (Label)gvrow.FindControl("lblregid");
            if (chk.Checked)
            {
                reg_id += lblregid.Text.ToString() + ",";
            }
        }
        reg_id = reg_id.TrimEnd(',');
        return reg_id;
    }
    protected void lbtn_download_excel_Click(object sender, EventArgs e)
    {
        try
        {
            checkMemberSession();
            string Where = bind_Grid_search();
            DataSet ds_GetResponse = objAdmin.GetApplicantFeesDetails(Where);
            string path = Server.MapPath(ConfigurationManager.AppSettings["WtUserNamePwdFile"].ToString()) + "CandidateList.xls";

            if (Directory.Exists(path))
            {
                foreach (string file in Directory.GetFiles(path))
                {
                    File.Delete(file);
                }
            }
            string str = DownloadToExcelData("CandidateList.xls", "List of Candidate", "", ds_GetResponse);
            System.IO.StreamWriter oExcelWriter = System.IO.File.CreateText(Server.MapPath(ConfigurationManager.AppSettings["WtUserNamePwdFile"].ToString()) + "CandidateList.xls");
            oExcelWriter.WriteLine(str);
            oExcelWriter.Close();
            Response.Redirect(ConfigurationManager.AppSettings["WtUserNamePwdFile"].ToString() + "CandidateList.xls", false);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void checkMemberSession()
    {
        try
        {
            if (Session["User_id"] == null)
            {
                Response.Redirect("logout.aspx", false);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private string DownloadToExcelData(string StrFileName, string StrFileHeader, string p_3, DataSet ds_GetResponse)
    {
        try
        {
            int Index;
            int colspan = ds_GetResponse.Tables[0].Rows.Count;
            string sTableStart = @"<HTML><BODY><br/><strong>Job Title - </strong>" + ds_GetResponse.Tables[0].Rows[0]["Job_title"] + "<br/><strong>Job Advertisement No -</strong>" + ds_GetResponse.Tables[0].Rows[0]["Advertisement_no"] + "<br/><br/><table cellpadding='3' border='1' cellspacing='3' width='100%'>";
            string sTableEnd = @"</table></BODY></HTML>";
            string sTHead = "<TR>";
            StringBuilder sTableData = new StringBuilder();

            sTHead += @"<TH vAlign=middle align=center> Sr.No</TH>";
            sTHead += @"<TH vAlign=middle align=center>Candidate Full Name</TH>";
            sTHead += @"<TH vAlign=middle align=center>Job Registration Number</TH>";
            sTHead += @"<TH vAlign=middle align=center>Online Tranning </TH>";
			sTHead += @"<TH vAlign=middle align=center>Online Exam Tranning </TH>";
            sTHead += @"<TH vAlign=middle align=center>User ID</TH>";
           // sTHead += @"<TH vAlign=middle align=center>Password</TH>";
            sTHead += @"<TH vAlign=middle align=center>Gender</TH>";
            sTHead += @"<TH vAlign=middle align=center>Category</TH>";
            sTHead += @"<TH vAlign=middle align=center>Form Status</TH>";
            sTHead += @"<TH vAlign=middle align=center>Amount Paid</TH>";
            sTHead += @"<TH vAlign=middle align=center>Shortlisted Status</TH>";
            sTHead += @"<TH vAlign=middle align=center>Accept Status</TH>";
            sTHead += @"<TH vAlign=middle align=center>Father Full Name</TH>";
            sTHead += @"<TH vAlign=middle align=center>Candidate Marital Status</TH>";
            sTHead += @"<TH vAlign=middle align=center>Candidate Husband Name</TH>";
            sTHead += @"<TH vAlign=middle align=center>Candidate Nationality</TH>";
            sTHead += @"<TH vAlign=middle align=center>State of Domicile</TH>";
            sTHead += @"<TH vAlign=middle align=center>Employment Exchange No</TH>";
            sTHead += @"<TH vAlign=middle align=center>Candidate DOB</TH>";
            sTHead += @"<TH vAlign=middle align=center>Age As On</TH>";
            if (hfISExecutive.Value.ToString() == "N")
            {
                sTHead += @"<TH vAlign=middle align=center>Driving License</TH>";
                sTHead += @"<TH vAlign=middle align=center>Driving License Type / Number</TH>";
            }

            sTHead += @"<TH vAlign=middle align=center>Candidate Religion</TH>";

            sTHead += @"<TH vAlign=middle align=center>Physical Disability</TH>";
            sTHead += @"<TH vAlign=middle align=center>Physical Disability Percent</TH>";

            sTHead += @"<TH vAlign=middle align=center>Do you require Scribe</TH>";

            sTHead += @"<TH vAlign=middle align=center>Ex-Serviceman Experience</TH>";
            if (hfISExecutive.Value.ToString() == "Y")
            {
                sTHead += @"<TH vAlign=middle align=center>GATE Registration No.</TH>";
            }

            sTHead += @"<TH vAlign=middle align=center>Have you worked in Shipbuilding Industry </TH>";

            sTHead += @"<TH vAlign=middle align=center>Employee Of MDL</TH>";
            sTHead += @"<TH vAlign=middle align=center>MDL Employee No</TH>";
            sTHead += @"<TH vAlign=middle align=center>Age Relaxation Sought</TH>";
            sTHead += @"<TH vAlign=middle align=center>Test Center</TH>";

            sTHead += @"<TH vAlign=middle align=center>Correspond Address</TH>";
            sTHead += @"<TH vAlign=middle align=center>City</TH>";
            sTHead += @"<TH vAlign=middle align=center>State</TH>";
            sTHead += @"<TH vAlign=middle align=center>Pin Code</TH>";
            sTHead += @"<TH vAlign=middle align=center>Mobile No</TH>";
            sTHead += @"<TH vAlign=middle align=center>Alternate Mobile Number</TH>";
            sTHead += @"<TH vAlign=middle align=center>Personal Email</TH>";
            sTHead += @"<TH vAlign=middle align=center>Alternate Email</TH>";

            #region Education

            if (hfISExecutive.Value.ToString() == "Y")
            {
                sTHead += @"<TH vAlign=middle align=center>SSC Institute Name</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC/10th Date of Passing</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC/10th Course Duration</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC/10th Type of Course</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC/10th Grade</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC/10th Percentage</TH>";
                sTHead += @"<TH vAlign=middle align=center>HSC/12th Institute Name</TH>";
                sTHead += @"<TH vAlign=middle align=center>HSC/12th Date of Passing</TH>";
                sTHead += @"<TH vAlign=middle align=center>HSC/12thh Course Duration</TH>";
                sTHead += @"<TH vAlign=middle align=center>HSC/12th Type of Course</TH>";
                sTHead += @"<TH vAlign=middle align=center>HSC/12th Grade</TH>";
                sTHead += @"<TH vAlign=middle align=center>HSC/12th Percentage</TH>";
                sTHead += @"<TH vAlign=middle align=center>Degree Institute Name</TH>";
                sTHead += @"<TH vAlign=middle align=center>Degree Name</TH>";
                sTHead += @"<TH vAlign=middle align=center>Degree Specialization</TH>";
                sTHead += @"<TH vAlign=middle align=center>Degree Date of Passing</TH>";
                sTHead += @"<TH vAlign=middle align=center>Degree Course Duration</TH>";
                sTHead += @"<TH vAlign=middle align=center>Degree Type of Course</TH>";
                sTHead += @"<TH vAlign=middle align=center>Degree Grade</TH>";
                sTHead += @"<TH vAlign=middle align=center>Degree Percentage</TH>";
                sTHead += @"<TH vAlign=middle align=center>Post Graduation Institute Name</TH>";
                sTHead += @"<TH vAlign=middle align=center>Post Graduation Name</TH>";
                sTHead += @"<TH vAlign=middle align=center>Post Graduation Specialization</TH>";
                sTHead += @"<TH vAlign=middle align=center>Post Graduation Date of Passing</TH>";
                sTHead += @"<TH vAlign=middle align=center>Post Graduation Course Duration</TH>";
                sTHead += @"<TH vAlign=middle align=center>Post Graduation Type of Course</TH>";
                sTHead += @"<TH vAlign=middle align=center>Post Graduation Grade</TH>";
                sTHead += @"<TH vAlign=middle align=center>Post Graduation Percentage</TH>";
                sTHead += @"<TH vAlign=middle align=center>Diploma Institute Name</TH>";
                sTHead += @"<TH vAlign=middle align=center>Diploma Name</TH>";
                sTHead += @"<TH vAlign=middle align=center>Diploma Date of Passing</TH>";
                sTHead += @"<TH vAlign=middle align=center>Diploma Course Duration</TH>";
                sTHead += @"<TH vAlign=middle align=center>Diploma Type of Course</TH>";
                sTHead += @"<TH vAlign=middle align=center>Diploma Grade</TH>";
                sTHead += @"<TH vAlign=middle align=center>Diploma Percentage</TH>";
                sTHead += @"<TH vAlign=middle align=center>Other Course Name</TH>";
                sTHead += @"<TH vAlign=middle align=center>Other Institute Name</TH>";
                sTHead += @"<TH vAlign=middle align=center>Other Degree Name</TH>";
                sTHead += @"<TH vAlign=middle align=center>Other Specialization Name</TH>";
                sTHead += @"<TH vAlign=middle align=center>Other Date of Passing</TH>";
                sTHead += @"<TH vAlign=middle align=center>Other Course Duration</TH>";
                sTHead += @"<TH vAlign=middle align=center>Other Type of Course</TH>";
                sTHead += @"<TH vAlign=middle align=center>Other Grade</TH>";
                sTHead += @"<TH vAlign=middle align=center>Other Percentage</TH>";
                sTHead += @"<TH vAlign=middle align=center>Other Information</TH>";
            }
            else
            {
                sTHead += @"<TH vAlign=middle align=center>VIII/ SSC/Army Class I or equivalent /SSC Course Name</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC Name of Institute</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC Year of Passing</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC Subject</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC Percentage of marks</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC  Medium of passing</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC Class/Div</TH>";

                sTHead += @"<TH vAlign=middle align=center>HSC/12th Course Name</TH>";
                sTHead += @"<TH vAlign=middle align=center>HSC Name of Institute</TH>";
                sTHead += @"<TH vAlign=middle align=center>HSC Year of Passing</TH>";
                sTHead += @"<TH vAlign=middle align=center>HSC Subject</TH>";
                sTHead += @"<TH vAlign=middle align=center>HSC Percentage of marks</TH>";
                sTHead += @"<TH vAlign=middle align=center>HSC Medium of passing</TH>";
                sTHead += @"<TH vAlign=middle align=center>HSC Class/Div</TH>";

                sTHead += @"<TH vAlign=middle align=center>ITI Course Name</TH>";
                sTHead += @"<TH vAlign=middle align=center>ITI Name of Institute</TH>";
                sTHead += @"<TH vAlign=middle align=center>ITI Year of Passing</TH>";
                sTHead += @"<TH vAlign=middle align=center>ITI Subject</TH>";
                sTHead += @"<TH vAlign=middle align=center>ITI Percentage of marks</TH>";
                sTHead += @"<TH vAlign=middle align=center>ITI Medium of passing</TH>";
                sTHead += @"<TH vAlign=middle align=center>ITI Class/Div</TH>";

                sTHead += @"<TH vAlign=middle align=center>Apprenticeship-NAC Course Name</TH>";
                sTHead += @"<TH vAlign=middle align=center>Apprenticeship-NAC of Institute</TH>";
                sTHead += @"<TH vAlign=middle align=center>Apprenticeship-NAC Year of Passing</TH>";
                sTHead += @"<TH vAlign=middle align=center>Apprenticeship-NAC Subject</TH>";
                sTHead += @"<TH vAlign=middle align=center>Apprenticeship-NAC Percentage of marks</TH>";
                sTHead += @"<TH vAlign=middle align=center>Apprenticeship-NAC Medium of passing</TH>";
                sTHead += @"<TH vAlign=middle align=center>Apprenticeship-NAC Class/Div</TH>";

                sTHead += @"<TH vAlign=middle align=center>Other Course Name</TH>";
                sTHead += @"<TH vAlign=middle align=center>Other of Institute</TH>";
                sTHead += @"<TH vAlign=middle align=center>Other Year of Passing</TH>";
                sTHead += @"<TH vAlign=middle align=center>Other Subject</TH>";
                sTHead += @"<TH vAlign=middle align=center>Other Percentage of marks</TH>";
                sTHead += @"<TH vAlign=middle align=center>Other Medium of passing</TH>";
                sTHead += @"<TH vAlign=middle align=center>Other Class/Div</TH>";

                //For Diploma Logic
                sTHead += @"<TH vAlign=middle align=center>Diploma Course Name</TH>";
                sTHead += @"<TH vAlign=middle align=center>Diploma  Institute Name</TH>";
                sTHead += @"<TH vAlign=middle align=center>Diploma  Year of Passing</TH>";
                sTHead += @"<TH vAlign=middle align=center>Diploma  Aggregate Percentage</TH>";
                sTHead += @"<TH vAlign=middle align=center>Diploma  Medium Of Passing</TH>";
                sTHead += @"<TH vAlign=middle align=center>Diploma  Class/Div</TH>";

                //for (int i = 1; i <= 8; i++)
                //{
                //    sTHead += @"<TH vAlign=middle align=center>Diploma Semester " + i + "  Obtained Marks</TH>";
                //    sTHead += @"<TH vAlign=middle align=center>Diploma Semester " + i + " Out of Marks </TH>";
                //    sTHead += @"<TH vAlign=middle align=center>Diploma Semester " + i + " Percentage</TH>";
                //}

                //For Degree Logic

                sTHead += @"<TH vAlign=middle align=center>Degree Course Name</TH>";
                sTHead += @"<TH vAlign=middle align=center>Degree Specialization Name</TH>";
                sTHead += @"<TH vAlign=middle align=center>Degree Institute Name</TH>";
                sTHead += @"<TH vAlign=middle align=center>Degree Year of Passing</TH>";
                sTHead += @"<TH vAlign=middle align=center>Degree Aggregate Percentage</TH>";
                sTHead += @"<TH vAlign=middle align=center>Degree Medium Of Passing</TH>";
                sTHead += @"<TH vAlign=middle align=center>Degree Class/Div</TH>";

                //for (int i = 1; i <= 8; i++)
                //{
                //    sTHead += @"<TH vAlign=middle align=center>Degree Semester " + i + "  Obtained Marks</TH>";
                //    sTHead += @"<TH vAlign=middle align=center>Degree Semester " + i + " Out of Marks </TH>";
                //    sTHead += @"<TH vAlign=middle align=center>Degree Semester " + i + " Percentage</TH>";
                //}
                //
                ////sTHead += @"<TH vAlign=middle align=center>Diploma</TH>";
                ////sTHead += @"<TH vAlign=middle align=center>Degree</TH>";
                sTHead += @"<TH vAlign=middle align=center>Academic related other information</TH>";
            }
            #endregion

            #region Work Experince

            if (hfISExecutive.Value.ToString() == "Y")
            {
                sTHead += @"<TH vAlign=middle align=center>Work Experince</TH>";
                sTHead += @"<TH vAlign=middle align=center>Total Work Experince</TH>";
            }
            else
            {
               
               

                sTHead += @"<TH vAlign=middle align=center>Total Work Experince (MDL)</TH>";
                for (int i = 1; i <= 7; i++)
                {
                    sTHead += @"<TH vAlign=middle align=center>Employee ID	 " + i + "</TH>";
                    sTHead += @"<TH vAlign=middle align=center>Organisation Name " + i + "</TH>";
                    sTHead += @"<TH vAlign=middle align=center>Post Held " + i + "</TH>";
                    sTHead += @"<TH vAlign=middle align=center>Working From" + i + "</TH>";
                    sTHead += @"<TH vAlign=middle align=center>Working Till	" + i + "</TH>";
                    sTHead += @"<TH vAlign=middle align=center> Duration " + i + "</TH>";
                }

                sTHead += @"<TH vAlign=middle align=center>Total Work Experince (Non MDL)</TH>";
                for (int i = 1; i <= 6; i++)
                {
                    sTHead += @"<TH vAlign=middle align=center>Name of Organization " + i + "</TH>";
                    sTHead += @"<TH vAlign=middle align=center>Post Held " + i + "</TH>";
                    sTHead += @"<TH vAlign=middle align=center>Working From	" + i + "</TH>";
                    sTHead += @"<TH vAlign=middle align=center>Working Till	" + i + "</TH>";
                    sTHead += @"<TH vAlign=middle align=center>Duration " + i + "</TH>";
                }

            }

            #endregion

            sTHead += @"<TH vAlign=middle align=center>Bank Code</TH>";
            sTHead += @"<TH vAlign=middle align=center>Branch Name</TH>";
            sTHead += @"<TH vAlign=middle align=center>Journal_number</TH>";
            sTHead += @"<TH vAlign=middle align=center>Date Of Remitance</TH>";
            sTHead += @"<TH vAlign=middle align=center>Transaction Amount</TH>";
            sTHead += @"<TH vAlign=middle align=center>Why Accept</TH>";
            sTHead += @"<TH vAlign=middle align=center>Why Reject</TH>";
            sTHead += @"<TH vAlign=middle align=center>Email Validation</TH>";
            sTHead += @"<TH vAlign=middle align=center>Previous Job apply Id</TH>";
            sTHead += @"<TH vAlign=middle align=center>Previous Job applied title</TH>";
            sTHead += @"<TH vAlign=middle align=center>Date of written test Call letter (dd / mm / yyyy)</TH>";
            sTHead += @"<TH vAlign=middle align=center>Date of written test(dd / mm / yyyy)</TH>";
            sTHead += @"<TH vAlign=middle align=center>Reporting Time for written test (HH:MM(AM / PM))</TH>";
            sTHead += @"<TH vAlign=middle align=center>Roll No</TH>";
            sTHead += @"<TH vAlign=middle align=center>Venue address line 1 for written test</TH>";
            sTHead += @"<TH vAlign=middle align=center>Venue address line 2 for written test</TH>";
            sTHead += @"<TH vAlign=middle align=center>Venue address line 3 for written test</TH>";
            sTHead += @"<TH vAlign=middle align=center>Venue address line 4 for written test</TH>";
            sTHead += @"<TH vAlign=middle align=center>Date of Personal interview Call letter(dd / mm / yyyy)</TH>";
            sTHead += @"<TH vAlign=middle align=center>Date of Personal interview (dd/mm/yyyy)</TH>";
            sTHead += @"<TH vAlign=middle align=center>Reporting time for personal interview (HH:MM(AM/PM))</TH>";
            sTHead += @"<TH vAlign=middle align=center>Venue for personal interview</TH>";
            sTHead += @"<TH vAlign=middle align=center>Address line 1 for personal interview</TH>";
            sTHead += @"<TH vAlign=middle align=center>Address line 2 for personal interview</TH>";
            sTHead += @"<TH vAlign=middle align=center>Address line 3 for personal interview</TH>";
            sTHead += @"<TH vAlign=middle align=center>Address line 4 for personal interview</TH>";
            sTHead += @"<TH vAlign=middle align=center>City for personal interview</TH>";
            sTHead += @"<TH vAlign=middle align=center>Eligibility for Travel</TH>";


            //Dynamic Field 
            DataSet dsDynamicField = objuser.GetDynamicFieldsByJobId(objdal.Decode(Request.QueryString["id"].ToString()));
            if (dsDynamicField.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < dsDynamicField.Tables[0].Rows.Count; i++)
                {
                    sTHead += @"<TH vAlign=middle align=center>" + dsDynamicField.Tables[0].Rows[i]["Dynamic_English"].ToString() + " / " + dsDynamicField.Tables[0].Rows[i]["Dynamic_Hindi"].ToString() + "</TH>";
                }
                if (dsDynamicField.Tables[0].Rows.Count < 5)
                {
                    int dynamicFieldRemain = dsDynamicField.Tables[0].Rows.Count + 1;
                    for (int i = dynamicFieldRemain; i <= 5; i++)
                    {
                        sTHead += @"<TH vAlign=middle align=center>Field " + i + "</TH>";
                    }
                }
            }
            else
            {
                for (int i = 1; i <= 5; i++)
                {
                    sTHead += @"<TH vAlign=middle align=center> Field " + i + "</TH>";
                }
            }
            //

            sTHead += @"</TR>";
            for (Index = 0; Index <= ds_GetResponse.Tables[0].Rows.Count - 1; Index++)
            {
                int Index1 = Index + 1;
                string FullName = ds_GetResponse.Tables[0].Rows[Index]["salutation"].ToString() + " " + ds_GetResponse.Tables[0].Rows[Index]["first_name"].ToString() + " " + ds_GetResponse.Tables[0].Rows[Index]["middle_name"].ToString() + " " + ds_GetResponse.Tables[0].Rows[Index]["last_name"].ToString();
                sTableData.Append(@"<TR style='background:#FFFFFF'>");
                sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + Index1 + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + FullName + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Job_reg_No"].ToString() + "</TD>");
                if (ds_GetResponse.Tables[0].Rows[Index]["OnlineExamTraining"].ToString()=="0")
				{
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "NO" + "</TD>");
                }
                else
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "YES" + "</TD>");
                }
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["OnlineExamTraining"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Unique_Reg_Id"].ToString() + "</TD>");
             //   sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["pwd"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["gender"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Category"].ToString() + "</TD>");
                string IsCompleted = ds_GetResponse.Tables[0].Rows[Index]["IsCompleted"].ToString();
                if (IsCompleted == "C")
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Submitted Successfully" + "</TD>");
                }
                else
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Incomplete" + "</TD>");
                }
                string Person_With_Disability = ds_GetResponse.Tables[0].Rows[Index]["Person_With_Disability"].ToString();
                string ISPaymentApplicable = Category_relaxationUser(ds_GetResponse.Tables[0].Rows[Index]["Id"].ToString(), ds_GetResponse.Tables[0].Rows[Index]["reg_Id"].ToString());

                if (!string.IsNullOrEmpty(ds_GetResponse.Tables[0].Rows[Index]["Transaction_Amount"].ToString()))
                {
                    if (Person_With_Disability == "Y" || ISPaymentApplicable == "N")
                    {
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Not Applicable" + "</TD>");
                    }
                    else
                    {
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Transaction_Amount"].ToString() + "</TD>");
                    }
                }
                else
                {
                    if (Person_With_Disability == "Y" || ISPaymentApplicable == "N")
                    {
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Not Applicable" + "</TD>");
                    }
                    else
                    {
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Pending" + "</TD>");
                    }
                }

                #region Logic for Shortlist Status
                //
                if (IsCompleted == "C")
                {
                    string IsAccepted = ds_GetResponse.Tables[0].Rows[Index]["IsAccepted"].ToString();
                    string PEME_SH_Sts = ds_GetResponse.Tables[0].Rows[Index]["PEME_SH_Sts"].ToString();
                    string sh_final = ds_GetResponse.Tables[0].Rows[Index]["sh_final"].ToString();

                    string sh_wt = ds_GetResponse.Tables[0].Rows[Index]["sh_wt"].ToString();
                    string sh_PI = ds_GetResponse.Tables[0].Rows[Index]["sh_PI"].ToString();
                    string PI_date = ds_GetResponse.Tables[0].Rows[Index]["PI_date"].ToString();
                    string PI_City = ds_GetResponse.Tables[0].Rows[Index]["PI_City"].ToString();
                    string PI_venue = ds_GetResponse.Tables[0].Rows[Index]["PI_venue"].ToString();

                    string PI_street1 = ds_GetResponse.Tables[0].Rows[Index]["PI_street1"].ToString();
                    string roll_no = ds_GetResponse.Tables[0].Rows[Index]["roll_no"].ToString();
                    string login_id = ds_GetResponse.Tables[0].Rows[Index]["login_id"].ToString();
                    string password = ds_GetResponse.Tables[0].Rows[Index]["password"].ToString();
                    string wt_date = ds_GetResponse.Tables[0].Rows[Index]["wt_date"].ToString();
                    string id = ds_GetResponse.Tables[0].Rows[Index]["id"].ToString();

                    string wt_Attendance = ds_GetResponse.Tables[0].Rows[Index]["wt_Attendance"].ToString();
                    string PI_Attendance = ds_GetResponse.Tables[0].Rows[Index]["PI_Attendance"].ToString();


                    string PEME_Exam_Attendance = ds_GetResponse.Tables[0].Rows[Index]["PEME_Exam_Attendance"].ToString();

                    string Last_date_apply1 = ds_GetResponse.Tables[0].Rows[Index]["Last_date_apply1"].ToString();
                    string Allow_PI = ds_GetResponse.Tables[0].Rows[Index]["Allow_PI"].ToString();

                    if (IsAccepted == "Y")
                    {

                        DateTime myDate = DateTime.ParseExact(Last_date_apply1, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                        if (myDate <= DateTime.Today)
                        {
                            #region Application Status

                            if (PEME_SH_Sts == "F" && PEME_Exam_Attendance == "Y")
                            {
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Medically Fit" + "</TD>");
                            }
                            else if (PEME_SH_Sts == "U" && PEME_Exam_Attendance == "Y")
                            {
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Rejected Because PEME Exam Not Qualify" + "</TD>");
                            }
                            else if (sh_final == "Y")
                            {
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Provisionally Selected" + "</TD>");
                            }
                            else if (sh_final == "R")
                            {
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Rejected For PEME Exam" + "</TD>");
                            }
                            // Directaly Allow for PI (Shorlist Logic)
                            else if (sh_wt == "Y" && sh_PI == "Y" && Allow_PI == "Y" && roll_no == "" && login_id == "" && password == "" && wt_date == "" && PI_date != "" && PI_City != "" && PI_venue != "" && PI_street1 != "")
                            {
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Shortlisted For PI" + "</TD>");
                            }
                            // Directaly Allow for PI (Reject Logic)
                            else if (sh_wt == "Y" && sh_PI == "R" && Allow_PI == "Y" && roll_no == "" && login_id == "" && password == "" && wt_date == "")
                            {
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Rejected For PI" + "</TD>");
                            }
                            //
                            else if (sh_wt == "Y" && sh_PI == "Y" && roll_no != "" && login_id != "" && password != "" && wt_date != "")
                            {

                                if (PI_date != "" && PI_City != "" && PI_venue != "" && PI_street1 != "")
                                {
                                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Shortlisted For PI" + "</TD>");
                                }
                                else
                                {
                                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Shortlisted For WT" + "</TD>");
                                }
                            }
                            else if (sh_wt == "Y" && sh_PI == "R" && roll_no != "" && login_id != "" && password != "" && wt_date != "")
                            {
                                string Where = "  Where  ";
                                Where += " dbo_mdl.tbl_Job_Applicants.sh_PI='Y' AND dbo_mdl.tbl_Job_Applicants.PI_date !='' AND dbo_mdl.tbl_Job_Applicants.id='" + id + "' order by tbl_Job_Applicants.PI_date desc ";
                                DataSet ds = objAdmin.GetApplicantFeesDetails(Where);
                                if (ds.Tables[0].Rows.Count > 0)
                                {
                                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Rejected for Personal Interview" + "</TD>");
                                }
                                else
                                {
                                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Shortlisted For WT" + "</TD>");
                                }
                            }
                            else if (sh_wt == "Y" && sh_PI == "N" && wt_Attendance == "N" && roll_no != "" && login_id != "" && password != "" && wt_date != "")
                            {
                                string Where = "  Where  ";
                                Where += " dbo_mdl.tbl_Job_Applicants.sh_PI='Y' AND dbo_mdl.tbl_Job_Applicants.PI_date !='' AND dbo_mdl.tbl_Job_Applicants.id='" + id + "' order by tbl_Job_Applicants.PI_date desc ";
                                DataSet ds = objAdmin.GetApplicantFeesDetails(Where);
                                if (ds.Tables[0].Rows.Count > 0)
                                {
                                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Rejected for Personal Interview Because Written Test Absent" + "</TD>");
                                }
                                else
                                {
                                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Shortlisted For WT" + "</TD>");
                                }
                            }
                            else if (sh_wt == "Y" && sh_PI == "N" && roll_no != "" && login_id != "" && password != "" && wt_date != "")
                            {
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Shortlisted For WT" + "</TD>");
                            }

                            else if (sh_wt == "N" && roll_no == "" && login_id == "" && password == "")
                            {
                                string Where = "  Where  ";
                                Where += " dbo_mdl.tbl_Job_Applicants.sh_wt='Y' AND dbo_mdl.tbl_Job_Applicants.wt_date!='' AND dbo_mdl.tbl_Job_Applicants.id='" + id + "' order by tbl_Job_Applicants.wt_date desc ";
                                DataSet ds = objAdmin.GetApplicantFeesDetails(Where);
                                if (ds.Tables[0].Rows.Count > 0)
                                {
                                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Rejected for Written Test" + "</TD>");
                                }
                                else
                                {
                                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "NA" + "</TD>");
                                }
                            }
                            else
                            {
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "NA" + "</TD>");
                            }
                            #endregion
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "NA" + "</TD>");
                        }
                    }
                    else
                    {

                        if (ds_GetResponse.Tables[0].Rows[Index]["Final_reject_sts"].ToString() == "Y")
                        {
                            string Reject_status = "Final Rejected. Date : " + ds_GetResponse.Tables[0].Rows[Index]["Final_reject_date"].ToString();
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + Reject_status + "</TD>");
                        }
                        else if (sh_wt == "N" && roll_no == "" && login_id == "" && password == "")
                        {
                            string Where = "  Where  ";
                            Where += " dbo_mdl.tbl_Job_Applicants.sh_wt='Y' AND dbo_mdl.tbl_Job_Applicants.wt_date!='' AND dbo_mdl.tbl_Job_Applicants.id='" + id + "' order by tbl_Job_Applicants.wt_date desc ";
                            DataSet ds = objAdmin.GetApplicantFeesDetails(Where);
                            if (ds.Tables[0].Rows.Count > 0)
                            {
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Rejected for Written Test" + "</TD>");
                            }
                            else
                            {
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "NA" + "</TD>");
                            }
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "NA" + "</TD>");
                        }
                    }
                }
                else
                {
                    if (ds_GetResponse.Tables[0].Rows[Index]["Final_reject_sts"].ToString() == "Y")
                    {
                        string Reject_status = "Final Rejected. Date : " + ds_GetResponse.Tables[0].Rows[Index]["Final_reject_date"].ToString();
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + Reject_status + "</TD>");
                    }
                    else
                    {
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "NA" + "</TD>");
                    }
                }
                #endregion

                if (!string.IsNullOrEmpty(ds_GetResponse.Tables[0].Rows[Index]["AddedComment_By"].ToString()) || !string.IsNullOrEmpty(ds_GetResponse.Tables[0].Rows[Index]["AddedTechCommentBy"].ToString()))
                {
                    if (ds_GetResponse.Tables[0].Rows[Index]["IsAccepted"].ToString() == "Y")
                    {
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Accepted" + "</TD>");
                    }
                    else
                    {
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Rejected" + "</TD>");
                    }
                }
                else if (ds_GetResponse.Tables[0].Rows[Index]["Final_reject_sts"].ToString() == "Y")
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Rejected" + "</TD>");
                }
                else
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "NA" + "</TD>");
                }


                string FatherName = ds_GetResponse.Tables[0].Rows[Index]["Father_salutation"].ToString() + " " + ds_GetResponse.Tables[0].Rows[Index]["Father_First_Name"].ToString() + " " + ds_GetResponse.Tables[0].Rows[Index]["Father_Middle_Name"].ToString() + " " + ds_GetResponse.Tables[0].Rows[Index]["Father_Last_Name"].ToString();
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + FatherName + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Marital_Status"].ToString() + "</TD>");
                string Husband_Name = "";
                if (ds_GetResponse.Tables[0].Rows[Index]["Husband_First_Name"].ToString() != "")
                {
                    Husband_Name = ds_GetResponse.Tables[0].Rows[Index]["Husband_Salutation"].ToString() + " " + ds_GetResponse.Tables[0].Rows[Index]["Husband_First_Name"].ToString() + " " + ds_GetResponse.Tables[0].Rows[Index]["Husband_Middle_Name"].ToString() + " " + ds_GetResponse.Tables[0].Rows[Index]["Husband_Last_Name"].ToString();
                }

                if (ds_GetResponse.Tables[0].Rows[Index]["gender"].ToString() == "Male")
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                }
                else
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + Husband_Name + "</TD>");
                }
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Nationality"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["State_of_Domicile"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Emp_Exchange_No"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["date_of_birth"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Age_As_On"].ToString() + "</TD>");

                if (hfISExecutive.Value == "N")
                {
                    if (ds_GetResponse.Tables[0].Rows[Index]["is_Driving_Lincense"].ToString() == "Y")
                    {
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>Yes</TD>");
                        if (ds_GetResponse.Tables[0].Rows[Index]["Driving_License"].ToString() != "Select")
                        {
                            string DrivingLincence = ds_GetResponse.Tables[0].Rows[Index]["Driving_License"].ToString();
                            if (!string.IsNullOrEmpty(ds_GetResponse.Tables[0].Rows[Index]["Driving_License_Number"].ToString()))
                            {
                                DrivingLincence += "/ " + ds_GetResponse.Tables[0].Rows[Index]["Driving_License_Number"].ToString();
                            }

                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + DrivingLincence + "</TD>");
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'></TD>");
                        }
                    }
                    else
                    {
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>No</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                    }
                }


                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Religion"].ToString() + "</TD>");
                if (!string.IsNullOrEmpty(ds_GetResponse.Tables[0].Rows[Index]["Disability_Type"].ToString()))
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Disability_Type"].ToString() + "</TD>");
                }
                else
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "NA" + "</TD>");
                }
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Disability_Percentage"].ToString() + "</TD>");

                if (!string.IsNullOrEmpty(ds_GetResponse.Tables[0].Rows[Index]["Scribe_sts"].ToString()))
                {
                    if (ds_GetResponse.Tables[0].Rows[Index]["Scribe_sts"].ToString()=="Y")
                    {
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>Yes</TD>");
                    }
                    else
                    {
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>No</TD>");
                    }
                }
                else
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                }


                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["ex_Servicemen_Years"].ToString() + "</TD>");
                if (hfISExecutive.Value.ToString() == "Y")
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["GATE_Reg_No"].ToString() + "</TD>");
                }
                if (!string.IsNullOrEmpty(ds_GetResponse.Tables[0].Rows[Index]["Is_work_in_shipbuilding_industry"].ToString()))
                {
                    if (ds_GetResponse.Tables[0].Rows[Index]["Is_work_in_shipbuilding_industry"].ToString() == "Y")
                    {
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>Yes</TD>");
                    }
                    else
                    {
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>No</TD>");
                    }
                }
                else
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>No</TD>");
                }
                

                if (ds_GetResponse.Tables[0].Rows[Index]["Is_MDL_Employee"].ToString() == "Y")
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Is_MDL_Employee"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["MDL_Employee_No"].ToString() + "</TD>");
                }
                else
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Is_MDL_Employee"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'></TD>");
                }

                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Age_relaxation_sought1"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["city_name"].ToString() + "</TD>");

                string UserAddress = ds_GetResponse.Tables[0].Rows[Index]["Line1"].ToString() + " " + ds_GetResponse.Tables[0].Rows[Index]["Line2"].ToString() + " " + ds_GetResponse.Tables[0].Rows[Index]["Line3"].ToString();

                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + UserAddress + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["City"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["State"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Pin_Code"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["mobile_no"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["alternate_mobile_no"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["primary_email"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["alternate_email"].ToString() + "</TD>");

                #region Bind Education
                object[] insertdata = new object[3];
                insertdata[0] = ds_GetResponse.Tables[0].Rows[Index]["reg_Id"].ToString();
                insertdata[1] = ds_GetResponse.Tables[0].Rows[Index]["Id"].ToString();
                if (hfISExecutive.Value == "Y")
                {
                    DataSet ds_jobApply = objuser.GetUserData_by_Regid_AND_JobId(insertdata);
                    if (ds_jobApply.Tables[0].Rows.Count > 0)
                    {
                        #region 10th
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["SSC_InstituteName"].ToString() + "</TD>");

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["ssc_pass_date"].ToString()))
                        {
                            string[] date = ds_jobApply.Tables[0].Rows[0]["ssc_pass_date"].ToString().Split('/');
                            if (date[2].ToString() == "1900")
                            {
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'></TD>");
                            }
                            else
                            {
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["SSC_InstituteName"].ToString() + "</TD>");
                            }
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'></TD>");
                        }

                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>1</TD>");
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["sscEducation_Type"].ToString()))
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["sscEducation_Type"].ToString() + "</TD>");
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'></TD>");
                        }
                        //
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["ssc_gradeName"].ToString()))
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["ssc_gradeName"].ToString() + "</TD>");
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                        }

                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["ssc_perc"].ToString() + "</TD>");

                        #endregion

                        #region 12th

                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["HSC_InstituteName"].ToString() + "</TD>");


                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["hsc_pass_date"].ToString()))
                        {
                            string[] date = ds_jobApply.Tables[0].Rows[0]["hsc_pass_date"].ToString().Split('/');
                            if (date[2].ToString() == "1900")
                            {
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'></TD>");
                            }
                            else
                            {
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["hsc_pass_date"].ToString() + "</TD>");
                            }
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'></TD>");
                        }

                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>1</TD>");

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["hscEducation_Type"].ToString()))
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["hscEducation_Type"].ToString() + "</TD>");
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'></TD>");
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["hsc_gradeName"].ToString()))
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["hsc_gradeName"].ToString() + "</TD>");
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                        }

                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["hsc_perc"].ToString() + "</TD>");

                        #endregion

                        #region Degree

                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["UG_InstituteName"].ToString() + "</TD>");

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["ug_name"].ToString()))
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["ug_name"].ToString() + "</TD>");
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'></TD>");
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["ug_Spe_name"].ToString()))
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["ug_Spe_name"].ToString() + "</TD>");
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'></TD>");
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["graduation_pass_date"].ToString()))
                        {
                            string[] date = ds_jobApply.Tables[0].Rows[0]["graduation_pass_date"].ToString().Split('/');
                            if (date[2].ToString() == "1900")
                            {
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'> </TD>");
                            }
                            else
                            {
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["graduation_pass_date"].ToString() + "</TD>");
                            }
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'> </TD>");
                        }

                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["graduation_Duration"].ToString() + "</TD>");

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["graduationEducation_Type"].ToString()))
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["graduationEducation_Type"].ToString() + "</TD>");
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'></TD>");
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["graduation_gradeName"].ToString()))
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["graduation_gradeName"].ToString() + "</TD>");
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                        }

                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["graduation_perc"].ToString() + "</TD>");

                        #endregion

                        #region Post Graduation

                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["PG_InstituteName"].ToString() + "</TD>");
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["pg_name"].ToString()))
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["pg_name"].ToString() + "</TD>");
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'></TD>");
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["pg_Spe_name"].ToString()))
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["pg_Spe_name"].ToString() + "</TD>");
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'></TD>");
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["post_graduation_pass_date"].ToString()))
                        {
                            string[] date = ds_jobApply.Tables[0].Rows[0]["post_graduation_pass_date"].ToString().Split('/');
                            if (date[2].ToString() == "1900")
                            {
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'> </TD>");
                            }
                            else
                            {
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["post_graduation_pass_date"].ToString() + " </TD>");
                            }
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'> </TD>");
                        }

                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["post_graduation_duration"].ToString() + " </TD>");

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["post_graduationEducation_Type"].ToString()))
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["post_graduationEducation_Type"].ToString() + "</TD>");
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'></TD>");
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["post_graduation_gradeName"].ToString()))
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["post_graduation_gradeName"].ToString() + "</TD>");
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                        }

                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["post_graduation_perc"].ToString() + " </TD>");
                        #endregion

                        #region Diploma

                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["Diploma_InstituteName"].ToString() + "</TD>");

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Diploma_name"].ToString()))
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["Diploma_name"].ToString() + "</TD>");
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'> </TD>");
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["diploma_pass_date"].ToString()))
                        {
                            string[] date = ds_jobApply.Tables[0].Rows[0]["diploma_pass_date"].ToString().Split('/');
                            if (date[2].ToString() == "1900")
                            {
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'> </TD>");
                            }
                            else
                            {
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'> " + ds_jobApply.Tables[0].Rows[0]["diploma_pass_date"].ToString() + "</TD>");
                            }

                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'> </TD>");
                        }
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'> " + ds_jobApply.Tables[0].Rows[0]["Diploma_Duration"].ToString() + "</TD>");
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["diplomaEducation_Type"].ToString()))
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["diplomaEducation_Type"].ToString() + "</TD>");
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'></TD>");
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["diploma_gradeName"].ToString()))
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["diploma_gradeName"].ToString() + "</TD>");
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                        }

                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'> " + ds_jobApply.Tables[0].Rows[0]["diploma_perc"].ToString() + "</TD>");
                        #endregion

                        #region Other

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["other_cource_name"].ToString()))
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["other_cource_name"].ToString() + "</TD>");
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'></TD>");
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Other_InstituteName"].ToString()))
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["Other_InstituteName"].ToString() + "</TD>");
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'></TD>");
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["other_degree_name"].ToString()))
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["other_degree_name"].ToString() + "</TD>");
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'></TD>");
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["other_specialization_name"].ToString()))
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["other_specialization_name"].ToString() + "</TD>");
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'></TD>");
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["other_pass_date"].ToString()))
                        {
                            string[] date = ds_jobApply.Tables[0].Rows[0]["other_pass_date"].ToString().Split('/');
                            if (date[2].ToString() == "1900")
                            {
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'></TD>");
                            }
                            else
                            {
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["other_pass_date"].ToString() + "</TD>");
                            }
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'></TD>");
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["other_cource_duration"].ToString()))
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["other_cource_duration"].ToString() + "</TD>");
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'></TD>");
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["otherEducation_Type"].ToString()))
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["otherEducation_Type"].ToString() + "</TD>");
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'></TD>");
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["other_gradeName"].ToString()))
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["other_gradeName"].ToString() + "</TD>");
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["other_perc"].ToString()))
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["other_perc"].ToString() + "</TD>");
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'></TD>");
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["academic_info"].ToString()))
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply.Tables[0].Rows[0]["academic_info"].ToString() + "</TD>");
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'></TD>");
                        }
                        #endregion

                    }
                }
                else
                {
                    DataSet ds_jobApply_NE = objuser.GetNEUserData_by_Regid_AND_JobId(insertdata);
                    if (ds_jobApply_NE.Tables[0].Rows.Count > 0)
                    {
                        #region SSC NE
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["SSC_Course"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["SSC_InstituteName"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["SSC_YearPassing"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["SSC_Subject"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["SSC_Percentage"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["SSCMediumOfPassing"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["SSC_Grade"].ToString() + "</TD>");

                        #endregion

                        #region HSC NE
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["HSC_Course"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["HSC_InstituteName"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["HSC_YearPassing"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["HSC_Subject"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["HSC_Percentage"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["HSC_MediumOfPassing"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["HSC_Grade"].ToString() + "</TD>");

                        #endregion

                        #region ITI NE
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["ITI_Course"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["ITI_InstituteName"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["ITI_YearPassing"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["ITI_Subject"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["ITI_Percentage"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["ITI_MediumOfPassing"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["ITI_Grade"].ToString() + "</TD>");
                        #endregion

                        #region Apprentice_Course NE

                        if (!string.IsNullOrEmpty(ds_jobApply_NE.Tables[0].Rows[0]["Apprentice_Trade_Name"].ToString()))
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["Apprentice_Trade_Name"].ToString() + "</TD>");
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["Apprentice_Course"].ToString() + "</TD>");
                        }
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["Apprentice_InstituteName"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["Apprentice_YearPassing"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["Apprentice_Subject"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["Apprentice_Percentage"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["ApprenticeMediumOfPassing"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["Apprentice_Grade"].ToString() + "</TD>");

                        #endregion

                        #region Other Course NE

                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["Other_Course"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["Other_InstituteName"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["Other_YearPassing"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["Other_Subject"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["Other_Percentage"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["Other_MediumOfPassing"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["Other_Grade"].ToString() + "</TD>");

                        #endregion

                        #region Diploma
                        if (ds_GetResponse.Tables[0].Rows[Index]["isDiploma"].ToString() == "Y")
                        {

                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["Diploma_Course"].ToString() + "</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["Diploma_InstituteName"].ToString() + "</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["Diploma_YearPassing"].ToString() + "</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["Diploma_Percentage"].ToString() + "</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["Diploma_MediumOfPassing"].ToString() + "</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["Diploma_Grade"].ToString() + "</TD>");

                            #region Bind Diploma Semester
                            //DataSet dsDiplomaMarks = objuser.Get_User_DiplomaMarks_NE(ds_GetResponse.Tables[0].Rows[Index]["reg_Id"].ToString());
                            //if (dsDiplomaMarks.Tables[0].Rows.Count > 0)
                            //{
                            //    for (int i = 0; i < dsDiplomaMarks.Tables[0].Rows.Count; i++)
                            //    {
                            //        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsDiplomaMarks.Tables[0].Rows[i]["Diploma_obtained_Marks"].ToString() + "</TD>");
                            //        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsDiplomaMarks.Tables[0].Rows[i]["Diploma_OutOfMarks"].ToString() + "</TD>");
                            //        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsDiplomaMarks.Tables[0].Rows[i]["Diploma_Percentage"].ToString() + "</TD>");
                            //    }

                            //    if (dsDiplomaMarks.Tables[0].Rows.Count < 8)
                            //    {
                            //        int diplomaCountRemain = dsDiplomaMarks.Tables[0].Rows.Count + 1;
                            //        for (int i = diplomaCountRemain; i <= 8; i++)
                            //        {
                            //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            //        }
                            //    }
                            //}
                            //else
                            //{
                            //    for (int i = 0; i < dsDiplomaMarks.Tables[0].Rows.Count; i++)
                            //    {
                            //        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            //        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            //        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            //    }
                            //}
                            #endregion

                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");

                            //for (int i = 0; i < 8; i++)
                            //{
                            //    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            //    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            //    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            //}
                        }
                        #endregion

                        #region Degree
                        if (ds_GetResponse.Tables[0].Rows[Index]["isGraduation"].ToString() == "Y")
                        {

                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["Degree_Name"].ToString() + "</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["Degree_Specialization_Name"].ToString() + "</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["Degree_InstituteName"].ToString() + "</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["Degree_YearPassing"].ToString() + "</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["Degree_Percentage"].ToString() + "</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["Degree_MediumOfPassing"].ToString() + "</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["Degree_Grade"].ToString() + "</TD>");

                            #region Bind Degree Semester
                            //DataSet dsDegreeMarks = objuser.Get_User_DegreeMarks_NE(ds_GetResponse.Tables[0].Rows[Index]["reg_Id"].ToString());
                            //if (dsDegreeMarks.Tables[0].Rows.Count > 0)
                            //{
                            //    for (int i = 0; i < dsDegreeMarks.Tables[0].Rows.Count; i++)
                            //    {
                            //        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsDegreeMarks.Tables[0].Rows[i]["Degree_obtained_Marks"].ToString() + "</TD>");
                            //        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsDegreeMarks.Tables[0].Rows[i]["Degree_OutOfMarks"].ToString() + "</TD>");
                            //        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsDegreeMarks.Tables[0].Rows[i]["Degree_Percentage"].ToString() + "</TD>");
                            //    }

                            //    if (dsDegreeMarks.Tables[0].Rows.Count < 8)
                            //    {
                            //        int DegreeCountRemain = dsDegreeMarks.Tables[0].Rows.Count + 1;
                            //        for (int i = DegreeCountRemain; i <= 8; i++)
                            //        {
                            //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            //        }
                            //    }
                            //}
                            //else
                            //{
                            //    for (int i = 0; i < 8; i++)
                            //    {
                            //        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            //        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            //        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            //    }
                            //}
                            #endregion
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");

                            //for (int i = 0; i < 8; i++)
                            //{
                            //    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            //    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            //    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            //}
                        }
                        #endregion

                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_jobApply_NE.Tables[0].Rows[0]["Other_academic_info"].ToString() + "</TD>");
                    }
                }

                #endregion

                #region Bind Work Experince
                if (hfISExecutive.Value.ToString() == "Y")
                {
                    #region Work Experince Executive
                    DataSet ds_WorkExperinceData = objuser.GetWorkExperinceDataByReg_id(ds_GetResponse.Tables[0].Rows[Index]["reg_Id"].ToString());
                    if (ds_WorkExperinceData.Tables[0].Rows.Count > 0)
                    {
                        StringBuilder strWorkExp = new StringBuilder();
                        strWorkExp.Append(@" <table cellpadding='3' border='1' cellspacing='3' width='100%'> <tr>");
                        strWorkExp.Append(@"<th> Company Name </th><th> Company Address </th><th> Type of Company </th><th> Designation </th><th> Working From </th><th> Working Till </th><th> Duration</th><th> Job Profile</th><th> Turnover </th>  </tr>");

                        for (int i = 0; i < ds_WorkExperinceData.Tables[0].Rows.Count; i++)
                        {
                            strWorkExp.Append(@"<tr><td vAlign=middle align=left width='8%'>" + ds_WorkExperinceData.Tables[0].Rows[i]["Company_Name"].ToString() + "</td><td vAlign=middle align=left width='8%'>" + ds_WorkExperinceData.Tables[0].Rows[i]["Company_Address"].ToString() + "</td><td vAlign=middle align=left width='8%'>" + ds_WorkExperinceData.Tables[0].Rows[i]["company_Type"].ToString() + "</td><td vAlign=middle align=left width='8%'>" + ds_WorkExperinceData.Tables[0].Rows[i]["Designation"].ToString() + "</td><td vAlign=middle align=left width='8%'>" + ds_WorkExperinceData.Tables[0].Rows[i]["Working_From"].ToString() + "</td><td vAlign=middle align=left width='8%'>" + ds_WorkExperinceData.Tables[0].Rows[i]["Working_till"].ToString() + "</td><td vAlign=middle align=left width='8%'>" + ds_WorkExperinceData.Tables[0].Rows[i]["Duration"].ToString() + "</td><td vAlign=middle align=left width='8%'>" + ds_WorkExperinceData.Tables[0].Rows[i]["Job_Profile"].ToString() + "</td><td vAlign=middle align=left width='8%'>" + ds_WorkExperinceData.Tables[0].Rows[i]["Turn_Over"].ToString() + "</td></tr>");
                        }
                        strWorkExp.Append(@" </table>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + strWorkExp + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_WorkExperinceData.Tables[0].Rows[0]["Total_Duration"].ToString() + "</TD>");
                    }
                    else
                    {
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'> </TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'> </TD>");
                    }
                    #endregion
                }
                else
                {
                    #region MDL Experince
                    if (ds_GetResponse.Tables[0].Rows[Index]["Is_work_in_shipbuilding_industry"].ToString()=="Y")
                    {
                        #region MDL Experince
                        DataSet dsMDLExp = objuser.GetMDL_EmployeeData(ds_GetResponse.Tables[0].Rows[Index]["reg_Id"].ToString());
                        if (dsMDLExp.Tables[0].Rows.Count > 0)
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsMDLExp.Tables[0].Rows[0]["Total_Duration"].ToString() + "</TD>");
                            for (int i = 0; i < dsMDLExp.Tables[0].Rows.Count; i++)
                            {
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsMDLExp.Tables[0].Rows[i]["MDL_EmployeeID"].ToString() + "</TD>");
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsMDLExp.Tables[0].Rows[i]["Trade"].ToString() + "</TD>");
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsMDLExp.Tables[0].Rows[i]["Post_Held"].ToString() + "</TD>");
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsMDLExp.Tables[0].Rows[i]["Fromdate"].ToString() + "</TD>");
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsMDLExp.Tables[0].Rows[i]["Todate"].ToString() + "</TD>");
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsMDLExp.Tables[0].Rows[i]["Duration"].ToString() + "</TD>");
                            }
                            if (dsMDLExp.Tables[0].Rows.Count < 7)
                            {
                                int row_FillRemain = dsMDLExp.Tables[0].Rows.Count + 1;
                                for (int i = row_FillRemain; i <= 7; i++)
                                {
                                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                                }
                            }
                        }
                        else
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'> </TD>");
                            for (int i = 1; i <= 7; i++)
                            {
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            }
                        }

                        #endregion
                    }
                    else
                    {
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'> </TD>");
                        for (int i = 1; i <= 7; i++)
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                        }
                    }
                    #endregion

                    #region Non MDL Experience

                    DataSet ds_WorkExperinceData = objuser.GetNE_User_Work_ExperienceData_by_Regid(ds_GetResponse.Tables[0].Rows[Index]["reg_Id"].ToString());
                    if (ds_WorkExperinceData.Tables[0].Rows.Count > 0)
                    {
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_WorkExperinceData.Tables[0].Rows[0]["Total_Duration"].ToString() + "</TD>");
                        for (int i = 0; i < ds_WorkExperinceData.Tables[0].Rows.Count; i++)
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_WorkExperinceData.Tables[0].Rows[i]["Company_Name"].ToString() + "</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_WorkExperinceData.Tables[0].Rows[i]["Designation"].ToString() + "</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_WorkExperinceData.Tables[0].Rows[i]["Working_From"].ToString() + "</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_WorkExperinceData.Tables[0].Rows[i]["Working_till"].ToString() + "</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_WorkExperinceData.Tables[0].Rows[i]["Duration"].ToString() + "</TD>");
                        }
                        if (ds_WorkExperinceData.Tables[0].Rows.Count < 6)
                        {
                            int row_FillRemain = ds_WorkExperinceData.Tables[0].Rows.Count + 1;
                            for (int i = row_FillRemain; i <= 6; i++)
                            {
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            }
                        }
                    }
                    else
                    {
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'> </TD>");
                        for (int i = 1; i <= 6; i++)
                        {
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>NA</TD>");
                        }

                    }
                    #endregion


                }
                #endregion


                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["BankCode"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["BankBranch"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Journal_number"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["DateOfRemitance"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Transaction_Amount"].ToString() + "</TD>");

                if (ds_GetResponse.Tables[0].Rows[Index]["IsAccepted"].ToString() == "Y")
                {
                    if (!string.IsNullOrEmpty(ds_GetResponse.Tables[0].Rows[Index]["stdComment_name"].ToString()))
                    {
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["stdComment_name"].ToString() + "</TD>");
                    }
                    else
                    {
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Tech_StandardComments"].ToString() + "</TD>");
                    }
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'> </TD>");
                }
                else
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'> </TD>");
                    if (!string.IsNullOrEmpty(ds_GetResponse.Tables[0].Rows[Index]["stdComment_name"].ToString()))
                    {
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["stdComment_name"].ToString() + "</TD>");
                    }
                    else
                    {
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Tech_StandardComments"].ToString() + "</TD>");
                    }
                }


                if (ds_GetResponse.Tables[0].Rows[Index]["IsValidate"].ToString() == "Y")
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'> Yes</TD>");
                }
                else
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'> No</TD>");
                }
              //  string wherePrevious = " where dbo_mdl.tbl_Job_Applicants.reg_Id='" + ds_GetResponse.Tables[0].Rows[Index]["reg_Id"].ToString() + "' and dbo_mdl.tbl_Job_Applicants.IsCompleted = 'C' AND dbo_mdl.tbl_post_job.Job_post_date<'" + ds_GetResponse.Tables[0].Rows[Index]["Job_post_date"].ToString() + "' ORDER BY dbo_mdl.tbl_post_job.Job_post_date DESC ";
                string wherePrevious = " where dbo_mdl.tbl_Job_Applicants.reg_Id='" + ds_GetResponse.Tables[0].Rows[Index]["reg_Id"].ToString() + "' and dbo_mdl.tbl_Job_Applicants.IsCompleted = 'C' ";
                DataSet ds1 = objAdmin.Get_Previous_Job_Detail(wherePrevious);
                if (ds1.Tables[0].Rows.Count > 0)
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds1.Tables[0].Rows[0]["Job_reg_No"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds1.Tables[0].Rows[0]["Job_title"].ToString() + "</TD>");
                }
                else
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'> </TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'> </TD>");
                }

                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["wt_Call_Letter_Issue_date"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["wt_date"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["wt_time"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["roll_no"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["wt_street1"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["wt_street2"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["wt_street3"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["wt_street4"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["PI_Call_Letter_Issue_Date"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["PI_date"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["PI_time"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["PI_venue"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["PI_street1"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["PI_street2"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["PI_street3"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["PI_street4"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["PI_City"].ToString() + "</TD>");

                if (ds_GetResponse.Tables[0].Rows[Index]["TAStatus"].ToString() == "N")
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'></TD>");
                }
                else
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["TAStatus"].ToString() + "</TD>");
                }


                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["ExtraField1"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["ExtraField2"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["ExtraField3"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["ExtraField4"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["ExtraField5"].ToString() + "</TD>");

                sTableData.Append(@"</TR>");
            }
            if (System.IO.File.Exists(StrFileName))
            {
                System.IO.File.Delete(StrFileName);
            }
            string sTable = sTableStart + sTHead + sTableData.ToString() + sTableEnd;
            return sTable;
        }
        catch (Exception ex)
        {
            return "0";
        }
    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            lblMessage.Visible = false;
            string Where = bind_Grid_search();
            BindGridFilterData(Where);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void lnkAcceptReject_Click1(object sender, EventArgs e)
    {
        try
        {
            string IsAccepted = ((ImageButton)sender).CommandArgument;
            hdreg_id.Value = IsAccepted;
            if (IsAccepted.ToString() == "Y")
            {
                rbYes.Checked = true;
            }
            if (IsAccepted.ToString() == "N")
            {
                rbNo.Checked = true;
            }
            txt_Comment.Text = "";

            string loginCat = (Session["Login_cat"].ToString()).Trim();
            if (loginCat == "ADMIN" || loginCat == "ADMHR")
            {
                ModalPopupExtender1.Show();
            }
            else if (loginCat == "ADMITS")
            {
                lblhr.Visible = false;
                txt_Comment.Visible = false;
                ModalPopupExtender1.Show();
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
            if (Session["User_id"] != null)
            {

                if (rbYes.Checked || rbNo.Checked)
                {
                    if (Session["Login_cat"].ToString().Trim() == "ADMITS")
                    {
                        #region Update status By Tech Panal

                        object[] insertdata = new object[10];
                        insertdata[0] = hdreg_id.Value;
                        insertdata[1] = objdal.Decode(Request.QueryString["id"]);
                        insertdata[2] = IpAddress();
                        if (rbYes.Checked)
                        {
                            insertdata[3] = "Y";
                            insertdata[4] = "Y";
                            obj_canaudit.Action = "Accepted for written test";
                        }
                        else if (rbNo.Checked)
                        {
                            insertdata[3] = "N";
                            insertdata[4] = "N";
                            obj_canaudit.Action = "Rejected for written test";
                        }
                        if (!string.IsNullOrEmpty(txt_technical_comment.Text.ToString()))
                        {
                            insertdata[5] = txt_technical_comment.Text.ToString();
                        }
                        else
                        {
                            insertdata[5] = DBNull.Value;
                        }

                        if (ddlStdComments.SelectedValue.ToString() != "0")
                        {
                            insertdata[6] = ddlStdComments.SelectedValue.ToString();
                        }
                        else
                        {
                            insertdata[6] = DBNull.Value;
                        }

                        insertdata[7] = Session["User_id"].ToString();

                        string success = objAdmin.Job_UpdateISAcceptStatusByTechPanal(insertdata);
                        if (success == "1")
                        {
                            string JobId = objdal.Decode(Request.QueryString["id"]);
                            obj_canaudit.JobId = JobId;
                            obj_canaudit.Can_id = objdal.ExecScal(" SELECT TOP 1 Job_reg_No FROM dbo_mdl.tbl_Job_Applicants  where reg_Id ='" + hdreg_id.Value.ToString() + "' and Id='" + JobId + "'");

                            obj_canaudit.User_id = Session["User_id"].ToString();
                            obj_canaudit.Inserttbl_Candidate_Audit_Trail();
                            txt_Comment.Text = "";
                            string Where = bind_Grid_search();
                            BindGridFilterData(Where);
                            lblMessage.Text = "Status updated Succesfully";
                            lblMessage.Visible = true;
                        }
                        else
                        {
                            txt_Comment.Text = "";
                            string Where = bind_Grid_search();
                            BindGridFilterData(Where);
                            lblMessage.Text = "Status not updated. Candidate Form Incomplete";
                            lblMessage.Visible = true;
                        }

                        #endregion
                    }
                    else
                    {
                        #region Update status By Admin and Hr

                        if (rbYes.Checked == true)
                        {
                            object[] insertdata = new object[10];
                            insertdata[0] = hdreg_id.Value;
                            insertdata[1] = objdal.Decode(Request.QueryString["id"]);
                            insertdata[2] = IpAddress();

                            if (!string.IsNullOrEmpty(txt_Comment.Text.ToString()))
                            {
                                insertdata[3] = txt_Comment.Text.ToString();
                            }
                            else
                            {
                                insertdata[3] = DBNull.Value;
                            }
                            insertdata[4] = Session["User_id"].ToString();
                            if (!string.IsNullOrEmpty(txt_technical_comment.Text.ToString()))
                            {
                                insertdata[5] = txt_technical_comment.Text.ToString();
                            }
                            else
                            {
                                insertdata[5] = DBNull.Value;
                            }
                            insertdata[6] = "Y";
                            insertdata[7] = ddlStdComments.SelectedValue.ToString();
                            //
                            string success = objAdmin.Update_AcceptUserByAdmin(insertdata);
                            if (success == "1")
                            {
                                txt_Comment.Text = "";
                                string Where = bind_Grid_search();
                                BindGridFilterData(Where);
                                lblMessage.Text = "Status updated Succesfully";
                                lblMessage.Visible = true;
                                string JobId = objdal.Decode(Request.QueryString["id"]);
                                obj_canaudit.JobId = JobId;
                                obj_canaudit.Can_id = objdal.ExecScal(" SELECT TOP 1 Job_reg_No FROM dbo_mdl.tbl_Job_Applicants  where reg_Id ='" + hdreg_id.Value.ToString() + "' and Id='" + JobId + "'");
                                obj_canaudit.User_id = Session["User_id"].ToString();
                                obj_canaudit.Action = "Accepted for written test";
                                obj_canaudit.Inserttbl_Candidate_Audit_Trail();

                            }
                            else
                            {
                                txt_Comment.Text = "";
                                string Where = bind_Grid_search();
                                BindGridFilterData(Where);
                                lblMessage.Text = "Status not updated. Candidate Form Incomplete";
                                lblMessage.Visible = true;
                            }
                        }
                        else if (rbNo.Checked == true)
                        {

                            object[] insertdata = new object[10];
                            insertdata[0] = hdreg_id.Value;
                            insertdata[1] = objdal.Decode(Request.QueryString["id"]);
                            insertdata[2] = IpAddress();

                            if (!string.IsNullOrEmpty(txt_Comment.Text.ToString()))
                            {
                                insertdata[3] = txt_Comment.Text.ToString();
                            }
                            else
                            {
                                insertdata[3] = DBNull.Value;
                            }

                            insertdata[4] = Session["User_id"].ToString();
                            if (!string.IsNullOrEmpty(txt_technical_comment.Text.ToString()))
                            {
                                insertdata[5] = txt_technical_comment.Text.ToString();
                            }
                            else
                            {
                                insertdata[5] = DBNull.Value;
                            }
                            insertdata[6] = "N";
                            insertdata[7] = ddlStdComments.SelectedValue.ToString();
                            string success = objAdmin.Update_RejectedUserByAdmin(insertdata);
                            if (success == "1")
                            {
                                txt_Comment.Text = "";
                                string Where = bind_Grid_search();
                                BindGridFilterData(Where);
                                lblMessage.Text = "Status updated Succesfully";
                                string JobId = objdal.Decode(Request.QueryString["id"]);
                                obj_canaudit.JobId = JobId;
                                obj_canaudit.Can_id = objdal.ExecScal(" SELECT TOP 1 Job_reg_No FROM dbo_mdl.tbl_Job_Applicants  where reg_Id ='" + hdreg_id.Value.ToString() + "' and Id='" + JobId + "'");
                                obj_canaudit.User_id = Session["User_id"].ToString();
                                obj_canaudit.Action = "Rejected for written test";
                                obj_canaudit.Inserttbl_Candidate_Audit_Trail();
                                lblMessage.Visible = true;
                            }
                        }
                        #endregion
                    }
                }
                else
                {
                    div1.InnerHtml = "Select Accept or rejects Status";
                    txt_Comment.Text = "";
                    div1.Visible = true;
                    ModalPopupExtender1.Show();
                }
            }

            ClearAll();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void btn_email_template_Click(object sender, EventArgs e)
    {
        try
        {
            if (ddl_email_template.SelectedValue.ToString() != "0")
            {
                string reg_ids = strGetSelectedReg_id(gd_job_response_list);
                if (reg_ids != "")
                {
                    int template_id = Convert.ToInt32(ddl_email_template.SelectedValue.ToString());
                    DataSet dsEmailData = objAdmin.GetemailFormatByID(template_id);
                    where = WhereEmailTemplate(objdal.Decode(Request.QueryString["id"].ToString()));
                    DataSet ds_GetSelectedRecords = objAdmin.SendEmail_Template_Detail(reg_ids, where);
                    if (ds_GetSelectedRecords.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds_GetSelectedRecords.Tables[0].Rows.Count; i++)
                        {
                            #region Mail Logic
                            string strfrm = ConfigurationManager.AppSettings["sendusername"].ToString();
                            string subject = "NA";
                            string to = "NA";
                            string candidate_name = "NA";
                            string strjobtitle = "NA";
                            string strjobtitleHindi = "NA";
                            string Unique_Reg_Id = "NA";
                            string Advertisement_no = "NA";
                            string wt_date = "NA";
                            string wt_venue = "NA";
                            string wt_City = "NA";
                            string wt_street1 = "NA";
                            string wt_street2 = "NA";
                            string wt_street3 = "NA";
                            string wt_street4 = "NA";
                            string PI_venue = "NA";
                            string PI_City = "NA";
                            string PI_street1 = "NA";
                            string PI_street2 = "NA";
                            string PI_street3 = "NA";
                            string PI_street4 = "NA";
                            string wt_time = "NA";
                            string wt_paper1_marks = "NA";
                            string wt_paper2_marks = "NA";
                            string wt_gross_total = "NA";
                            string PI_date = "NA";
                            string PI_time = "NA";
                            string PI_marks = "NA";
                            string roll_no = "NA";
                            string login_id = "NA";
                            string password = "NA";
                            string Category = "NA";
                            string date_of_birth = "NA";
                            string graduation_name = "NA";
                            string graduation_pass_date = "NA";
                            string UG_InstituteName = "NA";
                            string CANDIDATEADDRESS = "NA";
                            string Job_reg_No = "NA";

                            string strcc = ConfigurationManager.AppSettings["cc"].ToString();

                            string body = WebUtility.HtmlDecode(dsEmailData.Tables[0].Rows[0]["Email_body"].ToString());
                            subject = dsEmailData.Tables[0].Rows[0]["Email_subject"].ToString();
                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["Job_title"].ToString()))
                            {
                                strjobtitle = ds_GetSelectedRecords.Tables[0].Rows[i]["Job_title"].ToString();
                            }
                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["Job_title_Hindi"].ToString()))
                            {
                                strjobtitleHindi = ds_GetSelectedRecords.Tables[0].Rows[i]["Job_title_Hindi"].ToString();
                            }
                            else
                            {
                                strjobtitleHindi = ds_GetSelectedRecords.Tables[0].Rows[i]["Job_title"].ToString();
                            }
                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["Unique_Reg_Id"].ToString()))
                            {
                                Unique_Reg_Id = ds_GetSelectedRecords.Tables[0].Rows[i]["Unique_Reg_Id"].ToString();
                            }
                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["Advertisement_no"].ToString()))
                            {
                                Advertisement_no = ds_GetSelectedRecords.Tables[0].Rows[i]["Advertisement_no"].ToString();
                            }
                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["first_name"].ToString()))
                            {
                                candidate_name = ds_GetSelectedRecords.Tables[0].Rows[i]["salutation"].ToString() + " " + ds_GetSelectedRecords.Tables[0].Rows[i]["first_name"].ToString() + " " + ds_GetSelectedRecords.Tables[0].Rows[i]["middle_name"].ToString() + " " + ds_GetSelectedRecords.Tables[0].Rows[i]["last_name"].ToString();
                            }

                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["primary_email"].ToString()))
                            {
                                to = ds_GetSelectedRecords.Tables[0].Rows[i]["primary_email"].ToString().Trim();
                            }
                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["alternate_email"].ToString()))
                            {
                                strcc = strcc + ";" + ds_GetSelectedRecords.Tables[0].Rows[i]["alternate_email"].ToString().Trim();
                            }
                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["wt_date"].ToString()))
                            {
                                wt_date = ds_GetSelectedRecords.Tables[0].Rows[i]["wt_date"].ToString();
                            }

                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["wt_time"].ToString()))
                            {
                                wt_time = ds_GetSelectedRecords.Tables[0].Rows[i]["wt_time"].ToString();
                            }
                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["wt_paper1_marks"].ToString()))
                            {
                                wt_paper1_marks = ds_GetSelectedRecords.Tables[0].Rows[i]["wt_paper1_marks"].ToString();
                            }
                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["wt_paper2_marks"].ToString()))
                            {
                                wt_paper2_marks = ds_GetSelectedRecords.Tables[0].Rows[i]["wt_paper2_marks"].ToString();
                            }
                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["wt_gross_total"].ToString()))
                            {
                                wt_gross_total = ds_GetSelectedRecords.Tables[0].Rows[i]["wt_gross_total"].ToString();
                            }
                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["PI_date"].ToString()))
                            {
                                PI_date = ds_GetSelectedRecords.Tables[0].Rows[i]["PI_date"].ToString();
                            }

                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["PI_time"].ToString()))
                            {
                                PI_time = ds_GetSelectedRecords.Tables[0].Rows[i]["PI_time"].ToString();
                            }
                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["PI_marks"].ToString()))
                            {
                                PI_marks = ds_GetSelectedRecords.Tables[0].Rows[i]["PI_marks"].ToString();
                            }

                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["roll_no"].ToString()))
                            {
                                roll_no = ds_GetSelectedRecords.Tables[0].Rows[i]["roll_no"].ToString();
                            }
                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["login_id"].ToString()))
                            {
                                login_id = ds_GetSelectedRecords.Tables[0].Rows[i]["login_id"].ToString();
                            }
                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["password"].ToString()))
                            {
                                password = ds_GetSelectedRecords.Tables[0].Rows[i]["password"].ToString();
                            }
                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["Category"].ToString()))
                            {
                                Category = ds_GetSelectedRecords.Tables[0].Rows[i]["Category"].ToString();
                            }
                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["date_of_birth"].ToString()))
                            {
                                date_of_birth = ds_GetSelectedRecords.Tables[0].Rows[i]["date_of_birth"].ToString();
                            }

                            //Venue for Wt

                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["wt_venue"].ToString()))
                            {
                                wt_venue = ds_GetSelectedRecords.Tables[0].Rows[i]["wt_venue"].ToString();
                            }
                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["wt_City"].ToString()))
                            {
                                wt_City = ds_GetSelectedRecords.Tables[0].Rows[i]["wt_City"].ToString();
                            }
                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["wt_street1"].ToString()))
                            {
                                wt_street1 = ds_GetSelectedRecords.Tables[0].Rows[i]["wt_street1"].ToString();
                            }
                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["wt_street2"].ToString()))
                            {
                                wt_street2 = ds_GetSelectedRecords.Tables[0].Rows[i]["wt_street2"].ToString();
                            }
                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["wt_street3"].ToString()))
                            {
                                wt_street3 = ds_GetSelectedRecords.Tables[0].Rows[i]["wt_street3"].ToString();
                            }
                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["wt_street4"].ToString()))
                            {
                                wt_street4 = ds_GetSelectedRecords.Tables[0].Rows[i]["wt_street4"].ToString();
                            }
                            //

                            //Venue for PI
                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["PI_venue"].ToString()))
                            {
                                PI_venue = ds_GetSelectedRecords.Tables[0].Rows[i]["PI_venue"].ToString();
                            }
                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["PI_City"].ToString()))
                            {
                                PI_City = ds_GetSelectedRecords.Tables[0].Rows[i]["PI_City"].ToString();
                            }
                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["PI_street1"].ToString()))
                            {
                                PI_street1 = ds_GetSelectedRecords.Tables[0].Rows[i]["PI_street1"].ToString();
                            }
                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["PI_street2"].ToString()))
                            {
                                PI_street2 = ds_GetSelectedRecords.Tables[0].Rows[i]["PI_street2"].ToString();
                            }
                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["PI_street3"].ToString()))
                            {
                                PI_street3 = ds_GetSelectedRecords.Tables[0].Rows[i]["PI_street3"].ToString();
                            }
                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["PI_street4"].ToString()))
                            {
                                PI_street4 = ds_GetSelectedRecords.Tables[0].Rows[i]["PI_street4"].ToString();
                            }

                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["graduation_name"].ToString()))
                            {
                                string degreeid = ds_GetSelectedRecords.Tables[0].Rows[i]["graduation_name"].ToString();
                                DataSet ds_DegreeName = objuser.GetDegreeName(degreeid);
                                if (ds_DegreeName.Tables[0].Rows.Count > 0)
                                {
                                    if (!string.IsNullOrEmpty(ds_DegreeName.Tables[0].Rows[0]["Degree_name"].ToString()))
                                    {
                                        graduation_name = ds_DegreeName.Tables[0].Rows[0]["Degree_name"].ToString();
                                    }
                                    else
                                    {
                                        graduation_name = "NA";
                                    }
                                }
                            }
                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["graduation_pass_date"].ToString()))
                            {
                                graduation_pass_date = ds_GetSelectedRecords.Tables[0].Rows[i]["graduation_pass_date"].ToString();
                            }
                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["UG_InstituteName"].ToString()))
                            {
                                UG_InstituteName = ds_GetSelectedRecords.Tables[0].Rows[i]["UG_InstituteName"].ToString();
                            }

                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["Line1"].ToString()))
                            {
                                string Address = ds_GetSelectedRecords.Tables[0].Rows[i]["Line1"].ToString() + "    <br />";
                                Address += ds_GetSelectedRecords.Tables[0].Rows[i]["Line2"].ToString() + "   <br />";

                                if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["Line3"].ToString()))
                                {
                                    Address += ds_GetSelectedRecords.Tables[0].Rows[i]["Line3"].ToString() + "   <br />";
                                }
                                if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["City"].ToString()))
                                {
                                    Address += "City :" + ds_GetSelectedRecords.Tables[0].Rows[i]["City"].ToString() + "   <br />";
                                }
                                if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["State"].ToString()))
                                {
                                    Address += "State :" + ds_GetSelectedRecords.Tables[0].Rows[i]["State"].ToString() + "  <br />";
                                }
                                if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["Pin_Code"].ToString()))
                                {
                                    Address += "Pin Code :" + ds_GetSelectedRecords.Tables[0].Rows[i]["Pin_Code"].ToString();
                                }

                                CANDIDATEADDRESS = Address;
                            }

                            if (!string.IsNullOrEmpty(ds_GetSelectedRecords.Tables[0].Rows[i]["Job_reg_No"].ToString()))
                            {
                                Job_reg_No = ds_GetSelectedRecords.Tables[0].Rows[i]["Job_reg_No"].ToString();
                            }
                            string Todaysdate = (DateTime.Now).ToString();
                            Todaysdate = objdal.DateConcatenate(Todaysdate);

                            body = body.Replace("@JOBTITLE@", strjobtitle);
                            body = body.Replace("@JOBTITLE_HINDI@", strjobtitleHindi);

                            body = body.Replace("@REGINOCOMESHERE@", Unique_Reg_Id);
                            body = body.Replace("@ADVERTISEMENTNO@", Advertisement_no);
                            body = body.Replace("@USERNAMECOMESHERE@", candidate_name);
                            body = body.Replace("@DATEWT@", wt_date);
                            //WTVenue

                            body = body.Replace("@WTCITY@", wt_City);
                            body = body.Replace("@VENUEWT@", wt_venue);
                            body = body.Replace("@WTSTREET1@", wt_street1);
                            body = body.Replace("@WTSTREET2@", wt_street2);
                            body = body.Replace("@WTSTREET3@", wt_street3);
                            body = body.Replace("@WTSTREET4@", wt_street4);

                            //PIVenue

                            body = body.Replace("@PI_CITY@", PI_City);
                            body = body.Replace("@VENUEPI@", PI_venue);
                            body = body.Replace("@PI_STREET1@", PI_street1);
                            body = body.Replace("@PI_STREET2@", PI_street2);
                            body = body.Replace("@PI_STREET3@", PI_street3);
                            body = body.Replace("@PI_STREET4@", PI_street4);
                            body = body.Replace("@REPORTING_TIMEWT@", wt_time);

                            body = body.Replace("@wt_paper1_marks@", wt_paper1_marks);
                            body = body.Replace("@wt_paper2_marks@", wt_paper2_marks);
                            body = body.Replace("@wt_gross_total@", wt_gross_total);

                            body = body.Replace("@DATEPI@", PI_date);
                            body = body.Replace("@VENUEPI@", PI_venue);
                            body = body.Replace("@REPORTING_TIMEPI@", PI_time);
                            body = body.Replace("@PIMARKS@", PI_marks);
                            body = body.Replace("@ROLLNO@", roll_no);
                            body = body.Replace("@LOGINID@", login_id);
                            body = body.Replace("@PASSWORD@", password);
                            body = body.Replace("@TODAYDATE@", Todaysdate);
                            body = body.Replace("@CANDIDATEADDRESS@", CANDIDATEADDRESS);
                            body = body.Replace("@Job_reg_No@", Job_reg_No);
                            body = body.Replace("@CATEGARY@", Category);
                            objdal.sendMail(to, strfrm, body, subject, strcc);

                            #endregion
                        }
                        string Where = bind_Grid_search();
                        BindGridFilterData(Where);
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('Mail Sent Successfully.');", true);
                    }
                    else
                    {
                        string Where = bind_Grid_search();
                        BindGridFilterData(Where);

                        string Msg = "";
                        if (ddl_email_template.SelectedValue == "1")
                        {
                            Msg = " Written Test ";
                        }
                        else if (ddl_email_template.SelectedValue == "2")
                        {
                            Msg = " Personal Interview";
                        }
                        else if (ddl_email_template.SelectedValue == "3")
                        {
                            Msg = " Final Shortlist ";
                        }
                        ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Mail not sent because candidate not Eligible for " + Msg + ".');", true);
                        return;
                    }
                }
                else
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Please select atleast one record";
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Select Email Template');", true);
                return;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void lbtnback_Click(object sender, EventArgs e)
    {
        try
        {
            if (hfISExecutive.Value.ToString() == "Y")
            {
                Response.Redirect("job_post_list.aspx", false);
            }
            else
            {
                Response.Redirect("NE-Job_post_list.aspx", false);
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void ClearAll()
    {
        try
        {
            txt_technical_comment.Text = "";
            txt_Comment.Text = "";
            ddlStdComments.ClearSelection();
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
            ModalPopupExtender3.Show();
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
                            if (ds_User.Tables[0].Rows[0]["Person_With_Disability"].ToString() == "Y" && (ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "HH" || ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "OH" || ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "VH" || ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "IA" || ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "MD"))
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
                            if (ds_User.Tables[0].Rows[0]["Person_With_Disability"].ToString() == "Y" && (ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "HH" || ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "OH" || ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "VH" || ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "IA" || ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "MD"))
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
    public string WhereEmailTemplate(string JobID)
    {
        string where = " ";
        try
        {
            if (ddl_email_template.SelectedValue.ToString() != "0")
            {
                where += "  tbl_Job_Applicants.Id='" + JobID + "'  and  ";

                if (ddl_email_template.SelectedValue == "1")
                {
                    //Email Template Wt call Letter
                    where += " tbl_Job_Applicants.IsCompleted='C' AND tbl_Job_Applicants.IsAccepted='Y' AND tbl_Job_Applicants.sh_wt='Y' AND tbl_Job_Applicants.wt_date !='' AND tbl_Job_Applicants.wt_City !='' AND tbl_Job_Applicants.wt_venue !='' AND tbl_Job_Applicants.wt_street1 !='' ";
                }
                else if (ddl_email_template.SelectedValue == "2")
                {
                    //Email Template Personal Interview call Letter
                    where += " tbl_Job_Applicants.IsCompleted='C' AND tbl_Job_Applicants.IsAccepted='Y' AND tbl_Job_Applicants.sh_wt='Y' AND  tbl_Job_Applicants.sh_PI='Y' AND  tbl_Job_Applicants.PI_date !='' AND tbl_Job_Applicants.PI_City !='' AND tbl_Job_Applicants.PI_venue !='' AND tbl_Job_Applicants.PI_street1 !='' ";
                }
                else if (ddl_email_template.SelectedValue == "3")
                {
                    //Email Template Personal Appointment Letter
                    where += " tbl_Job_Applicants.IsCompleted='C' AND tbl_Job_Applicants.IsAccepted='Y' AND tbl_Job_Applicants.sh_wt='Y' AND  tbl_Job_Applicants.sh_PI='Y'  AND tbl_Job_Applicants.PEME_SH_Sts='F'  ";
                }
            }

        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
        return where;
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

    #region Pagination

    #region Private Properties
    private int CurrentPage
    {
        get
        {
            object objPage = ViewState["_CurrentPage"];
            int _CurrentPage = 0;
            if (objPage == null)
            {
                _CurrentPage = 0;
            }
            else
            {
                _CurrentPage = (int)objPage;
            }
            return _CurrentPage;
        }
        set { ViewState["_CurrentPage"] = value; }
    }
    private int fistIndex
    {
        get
        {

            int _FirstIndex = 0;
            if (ViewState["_FirstIndex"] == null)
            {
                _FirstIndex = 0;
            }
            else
            {
                _FirstIndex = Convert.ToInt32(ViewState["_FirstIndex"]);
            }
            return _FirstIndex;
        }
        set { ViewState["_FirstIndex"] = value; }
    }
    private int lastIndex
    {
        get
        {

            int _LastIndex = 0;
            if (ViewState["_LastIndex"] == null)
            {
                _LastIndex = 0;
            }
            else
            {
                _LastIndex = Convert.ToInt32(ViewState["_LastIndex"]);
            }
            return _LastIndex;
        }
        set { ViewState["_LastIndex"] = value; }
    }
    #endregion

    #region PagedDataSource
    PagedDataSource _PageDataSource = new PagedDataSource();
    #endregion
    protected void dlPaging_ItemCommand(object source, DataListCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.Equals("Paging"))
            {
                CurrentPage = Convert.ToInt16(e.CommandArgument.ToString());
                this.Bindgrid();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void dlPaging_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        try
        {
            LinkButton lnkbtnPage = (LinkButton)e.Item.FindControl("lnkbtnPaging");
            if (lnkbtnPage.CommandArgument.ToString() == CurrentPage.ToString())
            {
                lnkbtnPage.Enabled = false;
                lnkbtnPage.Style.Add("fone-size", "25px");
                lnkbtnPage.Style.Add("fone-color", "Red");
                lnkbtnPage.ForeColor = System.Drawing.Color.Red;
                lnkbtnPage.Font.Bold = true;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void doPaging()
    {

        DataTable dt = new DataTable();
        try
        {
            dt.Columns.Add("PageIndex");
            dt.Columns.Add("PageText");

            fistIndex = CurrentPage - 5;


            if (CurrentPage > 5)
            {
                lastIndex = CurrentPage + 5;
            }
            else
            {
                lastIndex = 10;
            }
            if (lastIndex > Convert.ToInt32(ViewState["TotalPages"]))
            {
                lastIndex = Convert.ToInt32(ViewState["TotalPages"]);
                fistIndex = lastIndex - 10;
            }

            if (fistIndex < 0)
            {
                fistIndex = 0;
            }

            for (int i = fistIndex; i < lastIndex; i++)
            {
                DataRow dr = dt.NewRow();
                dr[0] = i;
                dr[1] = i + 1;
                dt.Rows.Add(dr);
            }

            this.dlPaging.DataSource = dt;
            this.dlPaging.DataBind();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
            return;
        }
        finally
        {

        }
    }
    protected void lbtnFirst_Click(object sender, EventArgs e)
    {
        try
        {
            CurrentPage = 0;//
            this.Bindgrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
            return;
        }
        finally
        {

        }
    }
    protected void lbtnNext_Click(object sender, EventArgs e)
    {
        try
        {
            //CurrentPage += 1;
            CurrentPage += 1;//
            this.Bindgrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
            return;
        }
        finally
        {

        }
    }
    protected void lbtnLast_Click(object sender, EventArgs e)
    {
        try
        {
            CurrentPage = (Convert.ToInt32(ViewState["TotalPages"]) - 1);
            this.Bindgrid();
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
            return;
        }
        finally
        {

        }
    }
    protected void lbtnPrevious_Click(object sender, EventArgs e)
    {
        try
        {
            //CurrentPage -= 1;
            CurrentPage -= 1;//
            this.Bindgrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
            return;
        }
        finally
        {

        }
    }
    #endregion

    private void Bindgrid()
    {
        try
        {
            string Where = bind_Grid_search();
            BindGridFilterData(Where);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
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
	
	// Roshan

    public void Bindslipdata(string id, string regId, string jobRegNo)
    {
        using (SqlConnection con = new SqlConnection(connect))
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("dbo_mdl.usp_App_GetUserDatabyApplicationNumber", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Job_Id", id);
            cmd.Parameters.AddWithValue("@Reg_Id", regId);
            cmd.Parameters.AddWithValue("@Job_Reg_No", jobRegNo);
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                lbltransactionid.Text = dt.Rows[0]["PaymentId"].ToString();
                lbltrandate.Text = dt.Rows[0]["paymentdate"].ToString();
                lblbankrefrence.Text = dt.Rows[0]["TransactionId"].ToString();
                lblamount1.Text = dt.Rows[0]["Amount"].ToString();
                lbladvertisementnumber.Text = dt.Rows[0]["Advertisement_no"].ToString();
                lblapplicantname.Text = dt.Rows[0]["first_name"].ToString() + " " + dt.Rows[0]["middle_name"].ToString() + " " + dt.Rows[0]["last_name"].ToString();
                lblpostappiedfor.Text = dt.Rows[0]["Job_title"].ToString();
                lbljobregisnum.Text = dt.Rows[0]["Job_reg_No"].ToString();
                lblcategory.Text = dt.Rows[0]["Category"].ToString();
                lbldateofbirth.Text = dt.Rows[0]["date_of_birth"].ToString();
                lblapplicationsubmissiondate.Text = dt.Rows[0]["Added_On"].ToString();
                lblmobile.Text = dt.Rows[0]["mobile_no"].ToString();
                lblemailid.Text = dt.Rows[0]["primary_email"].ToString();

            }
            con.Close();
        }
    }

    protected void ProcessingFees_Click(object sender, CommandEventArgs e)
    {
		// Get the CommandArgument
		string[] commandArgs = e.CommandArgument.ToString().Split(',');

		// Extract the individual values
		string id = commandArgs[0];
		string regId = commandArgs[1];
		string jobRegNo = commandArgs[2];
        //string Job_Id = e.CommandArgument.ToString();
        Bindslipdata(id, regId, jobRegNo);
		//lbltransactionid.Text = id + ", Reg: " + regId + " Job Number: " + jobRegNo;
        // Register the startup script to call the JavaScript function
        string script = "CallPrint('ContentPlaceHolder1_divApplicantData');";
        ClientScript.RegisterStartupScript(this.GetType(), "PrintOperation", script, true);
    }
}
