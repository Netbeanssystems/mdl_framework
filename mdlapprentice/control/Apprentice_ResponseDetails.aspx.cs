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
public partial class MDLApprentice_control_Apprentice_ResponseDetails : ApprenticePortalAdminSession
{
    #region Object Declaration
    jobportal objdal = new jobportal();
    IApprentice_Admin objAdmin = new Apprentice_Admin();
    IApp_AdminMasters objMst = new App_AdminMasters();
    IApp_User objApp = new App_User();
    #endregion

    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                Bindgrid();
                BindDropDownTechnical();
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
            string Where = Search();
            DataSet dsDetails = objApp.App_GetApplicantFeesDetails(Where);
            if (dsDetails.Tables[0].Rows.Count > 0)
            {
                datetails.Visible = true;
                lblMessage.Visible = false;
                lbl_count.Text = "Total Search Count" + " : " + dsDetails.Tables[0].Rows.Count.ToString();
                lbl_title.Text = dsDetails.Tables[0].Rows[0]["Job_title"].ToString();
                _PageDataSource.DataSource = dsDetails.Tables[0].DefaultView;
                _PageDataSource.AllowPaging = true;
                _PageDataSource.PageSize = gd_job_response_list.PageSize;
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
                    tblPaging.Visible = false;
                }
                else
                {
                    tblPaging.Visible = true;
                }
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

    private void BindDropDownTechnical()
    {
        try
        {
            ddlStdComments.Items.Clear();
            DataSet ds = objMst.App_GetComments();
            if (ds.Tables[0].Rows.Count > 0)
            {
                DataTable dt = ds.Tables[0];
                dt.DefaultView.RowFilter = "Status='APP'";
                ddlStdComments.Items.Add(new ListItem("Select", "0"));
                foreach (DataRow dr in dt.DefaultView.ToTable().Rows)
                {
                    ddlStdComments.Items.Add(new ListItem(dr["Comment_Name"].ToString(), dr["Comment_Id"].ToString()));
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
        string where = " Where ";
        try
        {
            if (Request.QueryString["id"] != null)
            {
                where += " dbo_mdl.tbl_App_post_job.Id=" + objdal.Decode(Request.QueryString["id"]) + " AND tbl_App_Job_Applicants.Status = 'APP' AND tbl_App_Job_Applicants.Del_Sts = 'N' AND ";
            }
            if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() != "0")
            {
                if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "1")
                {
                    where += " tbl_App_Job_Applicants.IsAccepted='R' and ";
                }
                else if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "2")
                {
                    where += " tbl_App_Job_Applicants.IsAccepted='Y' and ";
                }
                else if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "3")
                {
                    where += " tbl_App_Job_Applicants.sh_wt='Y' and tbl_App_Job_Applicants.sh_PI='N' and tbl_App_Job_Applicants.PEME_SH_Sts='H' and  tbl_App_Job_Applicants.sh_final='N' and ";
                }
                else if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "4")
                {
                    where += " tbl_App_Job_Applicants.sh_wt='Y'  and  tbl_App_Job_Applicants.sh_PI='Y'  and tbl_App_Job_Applicants.PEME_SH_Sts='H' and  tbl_App_Job_Applicants.sh_final='N' and ";
                }
                else if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "10")
                {
                    where += " tbl_App_Job_Applicants.sh_wt='Y'  and  tbl_App_Job_Applicants.sh_PI='Y'  and tbl_App_Job_Applicants.PEME_SH_Sts='H' and  tbl_App_Job_Applicants.sh_final='Y' and ";
                }
                else if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "11")
                {
                    where += " tbl_App_Job_Applicants.sh_wt='Y'  and  tbl_App_Job_Applicants.sh_PI='Y'  and tbl_App_Job_Applicants.PEME_SH_Sts='F' and  tbl_App_Job_Applicants.sh_final='Y' and ";
                }
                else if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "5")
                {
                    where += " tbl_App_user_registration.Person_With_Disability='Y' and ";
                }
                else if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "6")
                {
                    where += " tbl_App_user_registration.gender='Male' and ";
                }
                else if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "7")
                {
                    where += " tbl_App_user_registration.gender='Female' and ";
                }
                //
                else if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "8")
                {
                    where += " tbl_App_Job_Applicants.IsCompleted='C' and ";
                }
                else if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "9")
                {
                    where += " (tbl_App_Job_Applicants.IsCompleted='I' OR tbl_App_Job_Applicants.IsCompleted='P') and ";
                }
            }


            //Search

            if (!string.IsNullOrEmpty(txt_job_reg_no.Text.ToString()))
            {
                where += " tbl_App_Job_Applicants.Job_reg_No like '%" + txt_job_reg_no.Text.ToString() + "%' and ";
            }
            if (!string.IsNullOrEmpty(txt_FirstName.Text.ToString()))
            {
                where += " tbl_App_user_registration.first_name like '%" + txt_FirstName.Text.ToString() + "%' and ";
            }
            if (!string.IsNullOrEmpty(txt_MiddleName.Text.ToString()))
            {
                where += " tbl_App_user_registration.middle_name like '%" + txt_MiddleName.Text.ToString() + "%' and ";
            }
            if (!string.IsNullOrEmpty(txt_LastName.Text.ToString()))
            {
                where += " tbl_App_user_registration.last_name like '%" + txt_LastName.Text.ToString() + "%' and ";
            }
            //


            if (ddlcategory.SelectedValue.ToString() != "Select")
            {
                where += " tbl_App_user_registration.Category='" + ddlcategory.SelectedItem.Text.ToString() + "' and ";
            }

            #region From & To Date

            if (!string.IsNullOrEmpty(txtFrom_date.Text) && string.IsNullOrEmpty(txtTo_date.Text))
            {
                where += " convert(datetime,convert(varchar(50),tbl_App_user_registration.Added_On,103),103)=convert(datetime,convert(varchar(50),'" + txtFrom_date.Text.ToString() + "',103),103) and ";
            }
            if (string.IsNullOrEmpty(txtFrom_date.Text) && !string.IsNullOrEmpty(txtTo_date.Text))
            {
                where += " convert(datetime,convert(varchar(50),tbl_App_user_registration.Added_On,103),103)=convert(datetime,convert(varchar(50),'" + txtTo_date.Text.ToString() + "',103),103) and ";
            }
            if (!string.IsNullOrEmpty(txtFrom_date.Text) && !string.IsNullOrEmpty(txtTo_date.Text))
            {
                where += " convert(datetime,convert(varchar(50),tbl_App_user_registration.Added_On,103),103)>= convert(datetime,convert(varchar(50),'" + txtFrom_date.Text.ToString() + "',103),103) and convert(datetime,convert(varchar(50),tbl_App_user_registration.Added_On,103),103)<= convert(datetime,convert(varchar(50),'" + txtTo_date.Text.ToString() + "',103),103) and ";
            }
			
			//where += " (Allpaymentdetails.job_id <> '' and Allpaymentdetails.Status <> 'FAIL') and ";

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

    #endregion

    #region GridView Events
    protected void gd_job_response_list_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lbl_status = (Label)e.Row.FindControl("lbl_status");
                Label lblid = (Label)e.Row.FindControl("lblid");
                Label lblregid = (Label)e.Row.FindControl("lblregid");
                Label lblPerson_With_Disability = (Label)e.Row.FindControl("lblPerson_With_Disability");
                Label lbl_pd = (Label)e.Row.FindControl("lbl_pd");
                HtmlAnchor hrefFile = (HtmlAnchor)e.Row.FindControl("hrefFile");
                Label lbl_IsAccepted = (Label)e.Row.FindControl("lbl_IsAccepted");
                Label lbl_IsAccepted_Status = (Label)e.Row.FindControl("lbl_IsAccepted_Status");
                ImageButton ImageButton1 = (ImageButton)e.Row.FindControl("ImageButton1");
                ImageButton imgbtn_active = (ImageButton)e.Row.FindControl("imgbtn_active");
                Label lblApp_statuswt = (Label)e.Row.FindControl("lblApp_statuswt");
                Label lblApp_statusPI = (Label)e.Row.FindControl("lblApp_statusPI");
                Label lblAppStatus = (Label)e.Row.FindControl("lblAppStatus");
                Label lblcommment = (Label)e.Row.FindControl("lblcommment");
                Label lblPEME_SH_Sts = (Label)e.Row.FindControl("lblPEME_SH_Sts");
                Label lblsh_final = (Label)e.Row.FindControl("lblsh_final");
                Label lbl_roll_no = (Label)e.Row.FindControl("lbl_roll_no");
                Label lbl_login_id = (Label)e.Row.FindControl("lbl_login_id");
                Label lbl_password = (Label)e.Row.FindControl("lbl_password");
                Label lblwt_date = (Label)e.Row.FindControl("lblwt_date");
                Label lblPI_date = (Label)e.Row.FindControl("lblPI_date");
                Label lblPI_City = (Label)e.Row.FindControl("lblPI_City");
                Label lblPI_venue = (Label)e.Row.FindControl("lblPI_venue");
                Label lblPI_street1 = (Label)e.Row.FindControl("lblPI_street1");
                Label lblLast_date_apply = (Label)e.Row.FindControl("lblLast_date_apply");
                Label lblPI_Attendance = (Label)e.Row.FindControl("lblPI_Attendance");
                Label lblwt_Attendance = (Label)e.Row.FindControl("lblwt_Attendance");
                Label lbl_Allow_PI = (Label)e.Row.FindControl("lbl_Allow_PI");

                Label lblAmount = (Label)e.Row.FindControl("lblAmount");
                Label lblTransaction = (Label)e.Row.FindControl("transactionId");
                Label lblIsPaid = (Label)e.Row.FindControl("lblIsPaid");
                Label lblRemitance_Date = (Label)e.Row.FindControl("lblRemitance_Date");
                LinkButton lnkbtnPaymentSts = (LinkButton)e.Row.FindControl("lnkbtnPaymentSts");

                Label lblWt_File_Upload_Sts = (Label)e.Row.FindControl("lblWt_File_Upload_Sts");
                Label lblPI_File_Upload_Sts = (Label)e.Row.FindControl("lblPI_File_Upload_Sts");

                Label lbl_ME_Shortlist_Sts = (Label)e.Row.FindControl("lbl_ME_Shortlist_Sts");
                Label lbl_ME_Date = (Label)e.Row.FindControl("lbl_ME_Date");

                Label lbl_Trade_File_Upload_Sts = (Label)e.Row.FindControl("lbl_Trade_File_Upload_Sts");
                Label lbl_Trade_sts = (Label)e.Row.FindControl("lbl_Trade_sts");
                Label lbl_TradeName = (Label)e.Row.FindControl("lbl_TradeName");
                Label lbl_Trade_Added_on = (Label)e.Row.FindControl("lbl_Trade_Added_on");
                Label lbl_Document_Verification_sts = (Label)e.Row.FindControl("lbl_Document_Verification_sts");
                Label lbl_MedicalExamSts = (Label)e.Row.FindControl("lbl_MedicalExamSts");

                string roll_no = lbl_roll_no.Text.ToString();
                string login_id = lbl_login_id.Text.ToString();
                string password = lbl_password.Text.ToString();
                if (lblPerson_With_Disability.Text.ToString() == "N")
                {
                    lbl_pd.Text = "NA";
                }
                else
                {
                    lbl_pd.ForeColor = System.Drawing.Color.Red;
                }
                if (lbl_IsAccepted.Text.ToString() == "Y")
                {
                    lbl_IsAccepted_Status.Text = "Accepted";
                    ImageButton1.Visible = true;
                    e.Row.Attributes.Add("name", "accept");

                }
                else if (lbl_IsAccepted.Text.ToString() == "R")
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
                hrefFile.HRef = "Apprentice_Preview.aspx?reg_id=" + objdal.Encode(lblregid.Text.ToString()) + "&id=" + objdal.Encode(lblid.Text.ToString());
                
				// if (request.querystring["id"] != null && request.querystring["reg_id"] != null)
				// {
					// dataset ds = objapp.app_getshipmentdetails(objdal.decode(request.querystring["id"]), objdal.decode(request.querystring["reg_id"].tostring()));
					// if (ds.tables[0].rows.count > 0)
					// {
						// #region payment status
						// if (ds.tables[0].rows[0]["transactionid"].tostring() != "" && ds.tables[0].rows[0]["transactionid"].tostring() != null)
						// {
							// lblremitance_date.visible = false;
							// if (lblamount.text != "0")
							// {
								// //lblispaid.text = "paid <br/> " + lblremitance_date.text.tostring() + "";
								// lblispaid.text = "completed";
							// }
							// else
							// {
								// lblispaid.text = "not applicable";
								// lnkbtnpaymentsts.visible = false;
								// lblamount.visible = false;
							// }
						// }
						// else
						// {
							// lblispaid.text = "na";
							// lblamount.visible = false;
							// lblremitance_date.visible = false;
							// lnkbtnpaymentsts.visible = false;
						// }
						// #endregion
					// }
				// }
				
                #region Payment Status
                //if (lblIsPaid.Text.ToString() == "SUCCESS")
				if (lblIsPaid.Text.ToString() == "Y")
                {
                    lblRemitance_Date.Visible = false;
                    if (lblAmount.Text != "0")
                    {
                        lblIsPaid.Text = "Completed <br/> " + lblRemitance_Date.Text.ToString() + "";
                        //lblIsPaid.Text = "Completed";
                    }
                    else
                    {
                        lblIsPaid.Text = "Not Applicable";
                        lnkbtnPaymentSts.Visible = false;
                        lblAmount.Visible = false;
                    }
                }
                else
                {
                    lblIsPaid.Text = "NA";
                    lblAmount.Visible = false;
                    lblRemitance_Date.Visible = false;
                    lnkbtnPaymentSts.Visible = false;
                }
                #endregion


                if (lbl_status.Text.ToString() == "C")
                {
                    DateTime myDate = DateTime.ParseExact(lblLast_date_apply.Text.ToString(), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    lbl_status.Text = "Submitted <br/> Successfully";
                    if (lbl_IsAccepted.Text == "Y")
                    {
                        if (myDate <= DateTime.Today)
                        {
                            #region Application Status

                            if (lbl_Trade_File_Upload_Sts.Text == "Y" && lblsh_final.Text.ToString() == "R")
                            {
                                lblAppStatus.Text = "Final Rejected";
                                lblAppStatus.Visible = true;
                            }
                            else if (lbl_Trade_File_Upload_Sts.Text == "Y" && lblsh_final.Text.ToString() != "R" && lbl_Trade_sts.Text.ToString() == "Y" && lbl_Document_Verification_sts.Text.ToUpper() == "Y" && lbl_MedicalExamSts.Text.ToUpper() == "F")
                            {
                                lblAppStatus.Text = "Final Shortlisted <br> Trade Allocated:" + lbl_TradeName.Text.ToString();
                                lblAppStatus.Visible = true;
                            }
                            else if (lbl_Trade_File_Upload_Sts.Text == "Y" && lblsh_final.Text.ToString() != "R" && lbl_ME_Shortlist_Sts.Text.ToString() == "Y" && (lbl_Document_Verification_sts.Text.ToUpper() != "Y" || lbl_MedicalExamSts.Text.ToUpper() != "F"))
                            {
                                lblAppStatus.Text = "Not Shortlisted ";
                                lblAppStatus.Visible = true;
                            }
                            else if (lbl_ME_Shortlist_Sts.Text.ToString() == "Y")
                            {
                                lblAppStatus.Text = "Shortlist For Medical Examination </br> Date :"+ lbl_ME_Date.Text;
                                lblAppStatus.Visible = true;
                            }
                            else if (lbl_ME_Shortlist_Sts.Text.ToString() == "N")
                            {
                                lblAppStatus.Text = "Rejected For Medical Examination";
                                lblAppStatus.Visible = true;
                            }
                            else if (lblApp_statuswt.Text.ToString() == "Y" &&  lblWt_File_Upload_Sts.Text == "Y" && roll_no != "" && login_id != "" && password != "" && lblwt_date.Text.ToString() != "")
                            {
                                lblAppStatus.Text = "Shortlisted For WT";
                                lblAppStatus.Visible = true;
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
                    else if (lbl_IsAccepted.Text == "R")
                    {
                        if (myDate <= DateTime.Today && lblApp_statuswt.Text.ToString() == "N" && lblWt_File_Upload_Sts.Text == "Y")
                        {
                            lblAppStatus.Text = "Rejected for Wt";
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
                else
                {
                    lblAppStatus.Text = "NA";
                    lblAppStatus.Visible = true;
                    lbl_status.Text = "Incomplete";
                }

                Label lblFinal_reject_sts = (Label)e.Row.FindControl("lblFinal_reject_sts");
                Label lblFinal_reject_date = (Label)e.Row.FindControl("lblFinal_reject_date");
                DateTime Last_date_Job_apply = DateTime.ParseExact(lblLast_date_apply.Text.ToString(), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                if (Last_date_Job_apply <= DateTime.Today && lblFinal_reject_sts.Text == "Y")
                {
                    lblAppStatus.Text = "Final Rejected <br/> " + lblFinal_reject_date.Text;
                    lblAppStatus.Visible = true;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #endregion

    #region Button Click Events

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            CurrentPage = 0;
            Bindgrid();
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
            Response.Redirect("Apprentice_JobList.aspx", false);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void lnkAcceptReject_Click(object sender, EventArgs e)
    {
        try
        {
            string Reg_ID = ((ImageButton)sender).CommandArgument;
            hdreg_id.Value = Reg_ID;
            int JobId = Convert.ToInt32(objdal.Decode(Request.QueryString["id"]));
            int RegId = Convert.ToInt32(hdreg_id.Value);
            if (Session["Login_cat"].ToString().Trim() == "ADMIN")
            {
                liHRComment.Visible = true;
                liTechComment.Visible = true;
            }
            else if (Session["Login_cat"].ToString().Trim() == "HR")
            {
                liHRComment.Visible = true;
            }
            else if (Session["Login_cat"].ToString().Trim() == "TECH")
            {
                liTechComment.Visible = true;
            }
            else
            {
                Response.Redirect("Logout.aspx", false);
            }

            #region Bind Accept and Reject Data

            DataSet ds = objdal.ExecDataSet("SELECT * FROM [dbo_mdl].[tbl_App_Job_Applicants] WHERE Id=" + JobId + " AND reg_Id=" + RegId + " and IsCompleted='C' ");
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["IsAccepted"].ToString()))
                {
                    if (ds.Tables[0].Rows[0]["IsAccepted"].ToString()=="Y")
                    {
                        rbtnlstAccept.ClearSelection();
                        rbtnlstAccept.Items.FindByValue(ds.Tables[0].Rows[0]["IsAccepted"].ToString()).Selected = true;
                    }
                    else if (ds.Tables[0].Rows[0]["IsAccepted"].ToString() == "R")
                    {
                        rbtnlstAccept.ClearSelection();
                        rbtnlstAccept.Items.FindByValue(ds.Tables[0].Rows[0]["IsAccepted"].ToString()).Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["technical_comment"].ToString()))
                {
                    txt_Comment.Text = ds.Tables[0].Rows[0]["technical_comment"].ToString().Trim();
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["techComment"].ToString()))
                {
                    txt_technical_comment.Text = ds.Tables[0].Rows[0]["techComment"].ToString().Trim();
                }
                if (Session["Login_cat"].ToString().Trim() == "ADMIN" || Session["Login_cat"].ToString().Trim() == "HR")
                {
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Standard_comment"].ToString()))
                    {
                        ddlStdComments.ClearSelection();
                        ddlStdComments.Items.FindByValue(ds.Tables[0].Rows[0]["Standard_comment"].ToString()).Selected = true;
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["techStandard_comment"].ToString()))
                    {
                        ddlStdComments.ClearSelection();
                        ddlStdComments.Items.FindByValue(ds.Tables[0].Rows[0]["techStandard_comment"].ToString()).Selected = true;
                    }
                }

                ModalPopupExtender1.Show();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('Candidate Form Incomplete ');", true);
                return;
            }

            #endregion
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
            if (Request.QueryString["id"] != null)
            {
                int JobId = Convert.ToInt32(objdal.Decode(Request.QueryString["id"]));
                int RegId = Convert.ToInt32(hdreg_id.Value);
                object[] Data = new object[9];
                Data[0] = JobId;
                Data[1] = RegId;
                Data[2] = Session["Id"].ToString().Trim();
                Data[3] = Session["Login_cat"].ToString().Trim();
                Data[4] = rbtnlstAccept.SelectedValue.ToString().Trim();
                Data[5] = txt_Comment.Text.ToString().Trim();
                Data[6] = txt_technical_comment.Text.ToString().Trim();
                Data[7] = ddlStdComments.SelectedValue.ToString();
                if (rbtnlstAccept.SelectedValue.ToString().Trim() == "Y")
                {
                    Data[8] = "Y";
                }
                else
                {
                    Data[8] = "N";
                }

                string success = objAdmin.App_UpdateApplicantISAcceptStatus(Data);
                if (success == "1")
                {
                    hdreg_id.Value = "";
                    rbtnlstAccept.ClearSelection();
                    txt_Comment.Text = "";
                    txt_technical_comment.Text = "";
                    ddlStdComments.ClearSelection();
                    Bindgrid();
                    lblMessage.Text = "Status updated Succesfully";
                    lblMessage.Visible = true;
                }
                else
                {
                    Bindgrid();
                    lblMessage.Text = "Status not updated. Candidate Form Incomplete";
                    lblMessage.Visible = true;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btn_delete_Click(object sender, EventArgs e)
    {
        try
        {
            if (Request.QueryString["id"] != null)
            {
                string JobId = objdal.Decode(Request.QueryString["id"]);
                string reg_Ids = strCheckBoxId(gd_job_response_list);
                if (!string.IsNullOrEmpty(reg_Ids.ToString()))
                {
                    string success = objAdmin.App_DeleteUserResponse(JobId, reg_Ids);
                    if (success == "1")
                    {
                        Bindgrid();
                        lblMessage.Visible = true;
                        lblMessage.ForeColor = Color.Maroon;
                        lblMessage.Text = " Record Deleted Successfully!";
                    }
                    else
                    {
                        Bindgrid();
                        lblMessage.Visible = true;
                        lblMessage.ForeColor = Color.Maroon;
                        lblMessage.Text = " Records Not Deleted.";
                    }
                }
                else
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Please select atleast one record ";
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void lnkbtnPaymentSts_Click(object sender, EventArgs e)
    {
        try
        {
            string Reg_ID = ((LinkButton)sender).CommandArgument;
            hdreg_id.Value = Reg_ID;
            int JobId = Convert.ToInt32(objdal.Decode(Request.QueryString["id"]));
            int RegId = Convert.ToInt32(hdreg_id.Value);

            #region Bind Shipment Data

            // DataSet ds = objdal.ExecDataSet("SELECT *, CONVERT(VARCHAR(50),Remitance_Date,103)AS RemitanceDate FROM [dbo_mdl].[tbl_App_Shipment] WHERE Job_id=" + JobId + " AND Reg_id=" + RegId + " ");
            DataSet ds = objdal.ExecDataSet("SELECT PaymentId, Amount, FORMAT(CONVERT(DATETIME, Paymentdate), 'dd/MM/yyyy') AS RemitanceDate FROM Allpaymentdetails WHERE [Status] = 'SUCCESS' AND Job_id=" + JobId + " AND Reg_id=" + RegId + " ");
            if (ds.Tables[0].Rows.Count > 0)
            {
                // if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Payment_Mode"].ToString()))
                // {
                    // lblPaymentMode.Text = ds.Tables[0].Rows[0]["Payment_Mode"].ToString();
                    // if (lblPaymentMode.Text.ToString().Trim() == "ONLINE")
                    // {
                        // trOrderID.Visible = true;

                        // trBankBranch.Visible = false;
                        // trBankCode.Visible = false;
                        // trJournal_number.Visible = false;
                        // trChallan.Visible = false;
                    // }
                    // else
                    // {

                        // trBankBranch.Visible = true;
                        // trBankCode.Visible = true;
                        // trJournal_number.Visible = true;
                        // trChallan.Visible = true;
                        // trOrderID.Visible = false;
                    // }
                // }
				
				trOrderID.Visible = true;
				trBankBranch.Visible = false;
				trBankCode.Visible = false;
				trJournal_number.Visible = false;
				trChallan.Visible = false;
				
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Amount"].ToString()))
                {
                    lblTransaction_Amount.Text = ds.Tables[0].Rows[0]["Amount"].ToString();
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["RemitanceDate"].ToString()))
                {
                    lblDateRemitance.Text = ds.Tables[0].Rows[0]["RemitanceDate"].ToString();
                }
				
				lblPaymentSts.Text = "SUCCESS";
				lblPaymentMode.Text = "ONLINE";
				
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["PaymentId"].ToString()))
                {
                    lblOrderId.Text = ds.Tables[0].Rows[0]["PaymentId"].ToString();
                }
                // if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Bank_Branch"].ToString()))
                // {
                    // lblBankBranch.Text = ds.Tables[0].Rows[0]["Bank_Branch"].ToString();
                // }
                // if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Bank_Code"].ToString()))
                // {
                    // lblBankCode.Text = ds.Tables[0].Rows[0]["Bank_Code"].ToString();
                // }
                // if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Journal_Number"].ToString()))
                // {
                    // lblJournal_number.Text = ds.Tables[0].Rows[0]["Journal_Number"].ToString();
                // }
                // if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Upload_Challan"].ToString()))
                // {
                    // hyperChallan.Text = ds.Tables[0].Rows[0]["Upload_Challan"].ToString();
                    // hyperChallan.NavigateUrl = "~/MDLApprentice/writereaddata/Chalan/" + hyperChallan.Text;
                    // hyperChallan.Target = "_blank";
                // }
                // if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["IsPaid"].ToString()))
                // {
                    // if (ds.Tables[0].Rows[0]["IsPaid"].ToString() == "Y")
                    // {
                        // lblPaymentSts.Text = "SUCCESS";
                    // }
                    // else
                    // {
                        // lblPaymentSts.Text = "FAIL";
                    // }
                // }
            }

            #endregion 

            ModalPopupExtender2.Show();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void lbtndownload_excel_Click(object sender, EventArgs e)
    {
        try
        {
            checkMemberSession();
            string Where = Search();
            DataSet ds_GetResponse = objApp.App_GetApplicantFeesDetails(Where);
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

    #endregion

    #region Function

    private string strCheckBoxId(GridView gd_job_response_list)
    {
        string id = "";
        try
        {
            int Count = gd_job_response_list.Rows.Count;
            int ch = 0;
            foreach (GridViewRow gvrow in gd_job_response_list.Rows)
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
                if (gd_job_response_list.PageIndex != 0)
                {
                    gd_job_response_list.PageIndex = gd_job_response_list.PageIndex - 1;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return id;
    }

    #endregion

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

    #endregion

    #region Common Functions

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

    #endregion

    //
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

    //private string DownloadToExcelData(string StrFileName, string StrFileHeader, string p_3, DataSet ds_GetResponse)
    //{
    //    try
    //    {
    //        int Index;
    //        int colspan = ds_GetResponse.Tables[0].Rows.Count;
    //        string sTableStart = @"<HTML><BODY><br/><strong>Job Title - </strong>" + ds_GetResponse.Tables[0].Rows[0]["Job_title"] + "<br/><strong>Job Advertisement No -</strong>" + ds_GetResponse.Tables[0].Rows[0]["Advertisement_no"] + "<br/><br/><table cellpadding='3' border='1' cellspacing='3' width='100%'>";
    //        string sTableEnd = @"</table></BODY></HTML>";
    //        string sTHead = "<TR>";
    //        StringBuilder sTableData = new StringBuilder();

    //        sTHead += @"<TH vAlign=middle align=center> Sr.No</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Candidate Full Name</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Job Registration Number</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Gender</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Category</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Form Status</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Amount Paid</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Shortlisted Status</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Accept Status</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Father Full Name</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Candidate Marital Status</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Candidate Husband Name</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Candidate Nationality</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>State of Domicile</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Employment Exchange No</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Candidate DOB</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Age As On</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Candidate Religion</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Physical Disability</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Physical Disability Percent</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Correspond Address</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>City</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>State</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Pin Code</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Mobile No</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Alternate Mobile Number</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Personal Email</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Alternate Email</TH>";

    //        sTHead += @"<TH vAlign=middle align=center>Trade Name</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Test Center</TH>";

    //        #region Education Related Data

    //        if (ds_GetResponse.Tables[0].Rows[0]["GroupId"].ToString()=="1")
    //        {
    //            sTHead += @"<TH vAlign=middle align=center>SSC University/ Institute / Board</TH>";
    //            sTHead += @"<TH vAlign=middle align=center>SSC Year of Admission</TH>";
    //            sTHead += @"<TH vAlign=middle align=center>SSC Year of Passing</TH>";
    //            sTHead += @"<TH vAlign=middle align=center>SSC Percentage of Marks</TH>";
    //            sTHead += @"<TH vAlign=middle align=center>SSC Type of Course</TH>";
    //            sTHead += @"<TH vAlign=middle align=center>SSC Class / Div.</TH>";
    //            sTHead += @"<TH vAlign=middle align=center>SSC Whether Passed in first attempt.</TH>";
    //            sTHead += @"<TH vAlign=middle align=center>SSC Trade Applied For</TH>";
    //        }
    //        else if(ds_GetResponse.Tables[0].Rows[0]["GroupId"].ToString() == "2")
    //        {
    //            sTHead += @"<TH vAlign=middle align=center>ITI University/ Institute / Board</TH>";
    //            sTHead += @"<TH vAlign=middle align=center>ITI Year of Admission</TH>";
    //            sTHead += @"<TH vAlign=middle align=center>ITI Year of Passing</TH>";
    //            sTHead += @"<TH vAlign=middle align=center>ITI Percentage of Marks</TH>";
    //            sTHead += @"<TH vAlign=middle align=center>ITI Type of Course</TH>";
    //            sTHead += @"<TH vAlign=middle align=center>ITI Class / Div.</TH>";
    //            sTHead += @"<TH vAlign=middle align=center>ITI Whether Passed in first attempt.</TH>";
    //            sTHead += @"<TH vAlign=middle align=center>ITI Trade Applied For</TH>";
    //        }
    //        else if (ds_GetResponse.Tables[0].Rows[0]["GroupId"].ToString() == "3")
    //        {
    //            sTHead += @"<TH vAlign=middle align=center>VIII University/ Institute / Board</TH>";
    //            sTHead += @"<TH vAlign=middle align=center>VIII Year of Admission</TH>";
    //            sTHead += @"<TH vAlign=middle align=center>VIII Year of Passing</TH>";
    //            sTHead += @"<TH vAlign=middle align=center>VIII Percentage of Marks</TH>";
    //            sTHead += @"<TH vAlign=middle align=center>VIII Type of Course</TH>";
    //            sTHead += @"<TH vAlign=middle align=center>VIII Class / Div.</TH>";
    //            sTHead += @"<TH vAlign=middle align=center>VIII Whether Passed in first attempt.</TH>";
    //            sTHead += @"<TH vAlign=middle align=center>VIII Trade Applied For</TH>";
    //        }
    //        else
    //        {
    //            sTHead += @"<TH vAlign=middle align=center>University/ Institute / Board</TH>";
    //            sTHead += @"<TH vAlign=middle align=center>Year of Admission</TH>";
    //            sTHead += @"<TH vAlign=middle align=center>Year of Passing</TH>";
    //            sTHead += @"<TH vAlign=middle align=center>Percentage of Marks</TH>";
    //            sTHead += @"<TH vAlign=middle align=center>Type of Course</TH>";
    //            sTHead += @"<TH vAlign=middle align=center>Class / Div.</TH>";
    //            sTHead += @"<TH vAlign=middle align=center>Whether Passed in first attempt.</TH>";
    //            sTHead += @"<TH vAlign=middle align=center>Trade Applied For</TH>";
    //        }


    //        sTHead += @"<TH vAlign=middle align=center>Other Name of exam/ course 1</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Other University/ Institute/ Board 1</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Other Passing Date 1</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Other Percentage of Marks 1</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Other Type of Course 1</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Other Class / Div 1</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Other Subject / Trade 1</TH>";


    //        sTHead += @"<TH vAlign=middle align=center>Other Name of exam/ course 2</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Other University/ Institute/ Board 2</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Other Passing Date 2</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Other Percentage of Marks 2</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Other Type of Course 2</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Other Class / Div 2</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Other Subject / Trade 2</TH>";

    //        sTHead += @"<TH vAlign=middle align=center>Academic related other information</TH>";


    //        #endregion

    //        sTHead += @"<TH vAlign=middle align=center>Are you an AFC</TH>";

    //        sTHead += @"<TH vAlign=middle align=center>Date of written test Call letter (dd / mm / yyyy)</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Date of written test(dd / mm / yyyy)</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Reporting Time for written test (HH:MM(AM / PM))</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Roll No</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Venue address line 1 for written test</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Venue address line 2 for written test</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Venue address line 3 for written test</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Venue address line 4 for written test</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Date of Personal interview Call letter(dd / mm / yyyy)</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Date of Personal interview (dd/mm/yyyy)</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Reporting time for personal interview (HH:MM(AM/PM))</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Venue for personal interview</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Address line 1 for personal interview</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Address line 2 for personal interview</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Address line 3 for personal interview</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>Address line 4 for personal interview</TH>";
    //        sTHead += @"<TH vAlign=middle align=center>City for personal interview</TH>";

    //        sTHead += @"</TR>";
    //        for (Index = 0; Index <= ds_GetResponse.Tables[0].Rows.Count - 1; Index++)
    //        {
    //            int Index1 = Index + 1;
    //            string FullName = ds_GetResponse.Tables[0].Rows[Index]["salutation"].ToString() + " " + ds_GetResponse.Tables[0].Rows[Index]["first_name"].ToString() + " " + ds_GetResponse.Tables[0].Rows[Index]["middle_name"].ToString() + " " + ds_GetResponse.Tables[0].Rows[Index]["last_name"].ToString();
    //            sTableData.Append(@"<TR style='background:#FFFFFF'>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + Index1 + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + FullName + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Job_reg_No"].ToString() + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["gender"].ToString() + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Category"].ToString() + "</TD>");
    //            string IsCompleted = ds_GetResponse.Tables[0].Rows[Index]["IsCompleted"].ToString();
    //            if (IsCompleted == "C")
    //            {
    //                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Submitted Successfully" + "</TD>");
    //            }
    //            else
    //            {
    //                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Incomplete" + "</TD>");
    //            }

    //            #region Payment Status
    //            string Payment_status = "";
    //            if (ds_GetResponse.Tables[0].Rows[Index]["IsPaid"].ToString() == "Y")
    //            {
    //                if (ds_GetResponse.Tables[0].Rows[Index]["Exam_Fee"].ToString() != "0")
    //                {
    //                    Payment_status = "Rs "+ ds_GetResponse.Tables[0].Rows[Index]["Exam_Fee"].ToString() + " Paid on " + ds_GetResponse.Tables[0].Rows[Index]["Remitance_Date"].ToString() + "";
    //                }
    //                else
    //                {
    //                    Payment_status = "Not Applicable";
    //                }
    //            }
    //            else
    //            {
    //                Payment_status = "NA";
    //            }
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + Payment_status + "</TD>");
    //            #endregion
    //            //
    //            #region Logic for Shortlist Status
    //            //
    //            if (IsCompleted == "C")
    //            {
    //                string IsAccepted = ds_GetResponse.Tables[0].Rows[Index]["IsAccepted"].ToString();
    //                string PEME_SH_Sts = ds_GetResponse.Tables[0].Rows[Index]["PEME_SH_Sts"].ToString();
    //                string sh_final = ds_GetResponse.Tables[0].Rows[Index]["sh_final"].ToString();
    //                string sh_wt = ds_GetResponse.Tables[0].Rows[Index]["sh_wt"].ToString();
    //                string sh_PI = ds_GetResponse.Tables[0].Rows[Index]["sh_PI"].ToString();
    //                string PI_date = ds_GetResponse.Tables[0].Rows[Index]["PI_date"].ToString();
    //                string PI_City = ds_GetResponse.Tables[0].Rows[Index]["PI_City"].ToString();
    //                string PI_venue = ds_GetResponse.Tables[0].Rows[Index]["PI_venue"].ToString();
    //                string PI_street1 = ds_GetResponse.Tables[0].Rows[Index]["PI_street1"].ToString();
    //                string roll_no = ds_GetResponse.Tables[0].Rows[Index]["roll_no"].ToString();
    //                string login_id = ds_GetResponse.Tables[0].Rows[Index]["login_id"].ToString();
    //                string password = ds_GetResponse.Tables[0].Rows[Index]["password"].ToString();
    //                string wt_date = ds_GetResponse.Tables[0].Rows[Index]["wt_date"].ToString();
    //                string id = ds_GetResponse.Tables[0].Rows[Index]["id"].ToString();
    //                string wt_Attendance = ds_GetResponse.Tables[0].Rows[Index]["wt_Attendance"].ToString();
    //                string PI_Attendance = ds_GetResponse.Tables[0].Rows[Index]["PI_Attendance"].ToString();
    //                string PEME_Exam_Attendance = ds_GetResponse.Tables[0].Rows[Index]["PEME_Exam_Attendance"].ToString();
    //                string Last_date_apply1 = ds_GetResponse.Tables[0].Rows[Index]["Last_date_apply1"].ToString();
    //                string Allow_PI = ds_GetResponse.Tables[0].Rows[Index]["Allow_PI"].ToString();
    //                string Wt_File_Upload_Sts = ds_GetResponse.Tables[0].Rows[Index]["Wt_File_Upload_Sts"].ToString();
    //                string PI_File_Upload_Sts = ds_GetResponse.Tables[0].Rows[Index]["PI_File_Upload_Sts"].ToString();

    //                if (IsAccepted == "Y")
    //                {
    //                    DateTime myDate = DateTime.ParseExact(Last_date_apply1, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
    //                    if (myDate <= DateTime.Today)
    //                    {
    //                        #region Application Status

    //                       if (sh_final == "Y")
    //                        {
    //                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Final Shortlisted" + "</TD>");
    //                        }
    //                        else if (sh_final == "R")
    //                        {
    //                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Final Rejected" + "</TD>");
    //                        }
    //                        else if (sh_wt == "Y" && sh_PI == "Y" && PI_File_Upload_Sts == "Y" && PI_date != "" && PI_City != "" && PI_venue != "" && PI_street1 != "")
    //                        {
    //                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Shortlisted For PI" + "</TD>");
    //                        }
    //                        else if (sh_wt == "Y" && sh_PI == "R" && PI_File_Upload_Sts == "Y")
    //                        {
    //                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Rejected For PI" + "</TD>");
    //                        }
    //                        else if (sh_wt == "Y" && Wt_File_Upload_Sts == "Y" && roll_no != "" && login_id != "" && password != "" && wt_date != "")
    //                        {
    //                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Shortlisted For WT" + "</TD>");
    //                        }
    //                        else
    //                        {
    //                            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "NA" + "</TD>");
    //                        }
    //                        #endregion
    //                    }
    //                    else
    //                    {
    //                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "NA" + "</TD>");
    //                    }
    //                }
    //                else if (IsAccepted == "R")
    //                {
    //                    DateTime myDate = DateTime.ParseExact(Last_date_apply1, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
    //                    if (myDate <= DateTime.Today && sh_wt == "N" && Wt_File_Upload_Sts == "Y")
    //                    {
    //                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Rejected for Written Test" + "</TD>");
    //                    }
    //                    else
    //                    {
    //                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "NA" + "</TD>");
    //                    }
    //                }
    //                else
    //                {
    //                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "NA" + "</TD>");
    //                }
    //            }
    //            else
    //            {
    //                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "NA" + "</TD>");
    //            }
    //            #endregion

    //            if (ds_GetResponse.Tables[0].Rows[Index]["IsAccepted"].ToString() == "Y")
    //            {
    //                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Accepted" + "</TD>");
    //            }
    //            else if (ds_GetResponse.Tables[0].Rows[Index]["IsAccepted"].ToString() == "R")
    //            {
    //                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Rejected" + "</TD>");
    //            }
    //            else
    //            {
    //                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "NA" + "</TD>");
    //            }

    //            string FatherName = ds_GetResponse.Tables[0].Rows[Index]["Father_salutation"].ToString() + " " + ds_GetResponse.Tables[0].Rows[Index]["Father_First_Name"].ToString() + " " + ds_GetResponse.Tables[0].Rows[Index]["Father_Middle_Name"].ToString() + " " + ds_GetResponse.Tables[0].Rows[Index]["Father_Last_Name"].ToString();
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + FatherName + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Marital_Status"].ToString() + "</TD>");
    //            string Husband_Name = "";
    //            if (ds_GetResponse.Tables[0].Rows[Index]["Husband_First_Name"].ToString() != "")
    //            {
    //                Husband_Name = ds_GetResponse.Tables[0].Rows[Index]["Husband_Salutation"].ToString() + " " + ds_GetResponse.Tables[0].Rows[Index]["Husband_First_Name"].ToString() + " " + ds_GetResponse.Tables[0].Rows[Index]["Husband_Middle_Name"].ToString() + " " + ds_GetResponse.Tables[0].Rows[Index]["Husband_Last_Name"].ToString();
    //            }

    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + Husband_Name + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Nationality"].ToString() + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["State_of_Domicile"].ToString() + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Emp_Exchange_No"].ToString() + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["date_of_birth"].ToString() + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Age_As_On"].ToString() + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Religion"].ToString() + "</TD>");

    //            if (!string.IsNullOrEmpty(ds_GetResponse.Tables[0].Rows[Index]["Disability_Type"].ToString()))
    //            {
    //                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Disability_Type"].ToString() + "</TD>");
    //            }
    //            else
    //            {
    //                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "NA" + "</TD>");
    //            }
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Disability_Percentage"].ToString() + "</TD>");
    //            string UserAddress = ds_GetResponse.Tables[0].Rows[Index]["Line1"].ToString() + " " + ds_GetResponse.Tables[0].Rows[Index]["Line2"].ToString() + " " + ds_GetResponse.Tables[0].Rows[Index]["Line3"].ToString();
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + UserAddress + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["City"].ToString() + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["State"].ToString() + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Pin_Code"].ToString() + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["mobile_no"].ToString() + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["alternate_mobile_no"].ToString() + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["primary_email"].ToString() + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["alternate_email"].ToString() + "</TD>");
    //            //
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Trade_name1"].ToString() + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["TestCenter_Name"].ToString() + "</TD>");
    //            //
    //            #region Educational Data

    //            DataSet dsEdu_WorkExp = objApp.App_GET_EduacationalData(ds_GetResponse.Tables[0].Rows[Index]["ApplicantRegID"].ToString());
    //            if (dsEdu_WorkExp.Tables[0].Rows.Count>0)
    //            {
    //                if (ds_GetResponse.Tables[0].Rows[0]["GroupId"].ToString() == "1") // SSC
    //                {
    //                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>"  + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Institute"].ToString() + "</TD>");
    //                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>"  + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Admission1"].ToString() + "</TD>");
    //                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>"  + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Passing1"].ToString() + "</TD>");
    //                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>"  + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Marks"].ToString() + "</TD>");
    //                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>"  + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_TypeCourse"].ToString() + "</TD>");
    //                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>"  + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Class"].ToString() + "</TD>");
    //                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>"  + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_PassedAttempt"].ToString() + "</TD>");
    //                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>"  + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_TradeName"].ToString() + "</TD>");
    //                }
    //                else if (ds_GetResponse.Tables[0].Rows[0]["GroupId"].ToString() == "2") // ITI
    //                {
    //                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>"  + dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Institute"].ToString() + "</TD>");
    //                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>"  + dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Admission1"].ToString() + "</TD>");
    //                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>"  + dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Passing1"].ToString() + "</TD>");
    //                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>"  + dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Marks"].ToString() + "</TD>");
    //                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>"  + dsEdu_WorkExp.Tables[0].Rows[0]["ITI_TypeCourse"].ToString() + "</TD>");
    //                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>"  + dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Class"].ToString() + "</TD>");
    //                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>"  + dsEdu_WorkExp.Tables[0].Rows[0]["ITI_PassedAttempt"].ToString() + "</TD>");
    //                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>"  + dsEdu_WorkExp.Tables[0].Rows[0]["ITI_TradeName"].ToString() + "</TD>");
    //                }
    //                else if (ds_GetResponse.Tables[0].Rows[0]["GroupId"].ToString() == "3") // VIII
    //                {
    //                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>"  + dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Institute"].ToString() + "</TD>");
    //                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>"  + dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Admission1"].ToString() + "</TD>");
    //                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>"  + dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Passing1"].ToString() + "</TD>");
    //                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>"  + dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Marks"].ToString() + "</TD>");
    //                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>"  + dsEdu_WorkExp.Tables[0].Rows[0]["VIII_TypeCourse"].ToString() + "</TD>");
    //                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>"  + dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Class"].ToString() + "</TD>");
    //                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>"  + dsEdu_WorkExp.Tables[0].Rows[0]["VIII_PassedAttempt"].ToString() + "</TD>");
    //                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>"  + dsEdu_WorkExp.Tables[0].Rows[0]["VIII_TradeName"].ToString() + "</TD>");
    //                }

    //                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["AddExam"].ToString() + "</TD>");
    //                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["AddInstitute"].ToString() + "</TD>");
    //                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["AddPassing_1"].ToString() + "</TD>");
    //                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["AddMarks"].ToString() + "</TD>");
    //                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Add_TypeCourse"].ToString() + "</TD>");
    //                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["AddExam1_Class"].ToString() + "</TD>");
    //                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["AddTrade"].ToString() + "</TD>");


    //                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["AddExam2"].ToString() + "</TD>");
    //                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["AddInstitute2"].ToString() + "</TD>");
    //                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["AddPassing_2"].ToString() + "</TD>");
    //                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["AddMarks2"].ToString() + "</TD>");
    //                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Add_TypeCourse2"].ToString() + "</TD>");
    //                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["AddExam2_Class"].ToString() + "</TD>");
    //                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["AddTrade2"].ToString() + "</TD>");

    //                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Other_Information"].ToString() + "</TD>");
    //            }
    //            else
    //            {
    //                sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
    //                sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
    //                sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
    //                sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
    //                sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
    //                sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
    //                sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
    //                sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";

    //                sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
    //                sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
    //                sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
    //                sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
    //                sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
    //                sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
    //                sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
    //                sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
    //                sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
    //                sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
    //                sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
    //                sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
    //                sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
    //                sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
    //                sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
    //            }

    //            #endregion
    //            //
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["IsAFC"].ToString() + "</TD>");

    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["wt_Call_Letter_Issue_date"].ToString() + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["wt_date"].ToString() + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["wt_time"].ToString() + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["roll_no"].ToString() + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["wt_street1"].ToString() + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["wt_street2"].ToString() + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["wt_street3"].ToString() + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["wt_street4"].ToString() + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["PI_Call_Letter_Issue_Date"].ToString() + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["PI_date"].ToString() + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["PI_time"].ToString() + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["PI_venue"].ToString() + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["PI_street1"].ToString() + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["PI_street2"].ToString() + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["PI_street3"].ToString() + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["PI_street4"].ToString() + "</TD>");
    //            sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["PI_City"].ToString() + "</TD>");
    //            //
    //            sTableData.Append(@"</TR>");
    //        }
    //        if (System.IO.File.Exists(StrFileName))
    //        {
    //            System.IO.File.Delete(StrFileName);
    //        }
    //        string sTable = sTableStart + sTHead + sTableData.ToString() + sTableEnd;
    //        return sTable;
    //    }
    //    catch (Exception ex)
    //    {
    //        return "0";
    //    }
    //}

    private string DownloadToExcelData(string StrFileName, string StrFileHeader, string p_3, DataSet ds_GetResponse)
    {
        try
        {
            int Index;
            int colspan = ds_GetResponse.Tables[0].Rows.Count;
            //string sTableStart = @"<HTML><BODY><br/><strong>Job Title - </strong>" + ds_GetResponse.Tables[0].Rows[0]["Job_title"] + "<br/><strong>Job Advertisement No -</strong>" + ds_GetResponse.Tables[0].Rows[0]["Advertisement_no"] + "<br/><br/><table cellpadding='3' border='1' cellspacing='3' width='100%'>";
	    string sTableStart = @"<HTML><BODY><br/><strong>Job Title - </strong>" + ds_GetResponse.Tables[0].Rows[0]["Job_title"] +"("+ ds_GetResponse.Tables[0].Rows[0]["Id"] + ")<br/><strong>Job Advertisement No -</strong>" + ds_GetResponse.Tables[0].Rows[0]["Advertisement_no"] + "<br/><br/><table cellpadding='3' border='1' cellspacing='3' width='100%'>";
            string sTableEnd = @"</table></BODY></HTML>";
            string sTHead = "<TR>";
            StringBuilder sTableData = new StringBuilder();

            sTHead += @"<TH vAlign=middle align=center> Sr.No</TH>";
	    sTHead += @"<TH vAlign=middle align=center> Reg Id</TH>";
            sTHead += @"<TH vAlign=middle align=center>Candidate Full Name</TH>";
            sTHead += @"<TH vAlign=middle align=center>Job Registration Number</TH>";
            sTHead += @"<TH vAlign=middle align=center>NATS Portal Enrollment Id</TH>";
            sTHead += @"<TH vAlign=middle align=center>Transaction Id</TH>";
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
            sTHead += @"<TH vAlign=middle align=center>Candidate Religion</TH>";
            sTHead += @"<TH vAlign=middle align=center>Physical Disability</TH>";
            sTHead += @"<TH vAlign=middle align=center>Physical Disability Percent</TH>";
            sTHead += @"<TH vAlign=middle align=center>Correspond Address</TH>";
            sTHead += @"<TH vAlign=middle align=center>City</TH>";
            sTHead += @"<TH vAlign=middle align=center>State</TH>";
            sTHead += @"<TH vAlign=middle align=center>Pin Code</TH>";
            sTHead += @"<TH vAlign=middle align=center>Mobile No</TH>";
            sTHead += @"<TH vAlign=middle align=center>Alternate Mobile Number</TH>";
            sTHead += @"<TH vAlign=middle align=center>Personal Email</TH>";
            sTHead += @"<TH vAlign=middle align=center>Alternate Email</TH>";

            sTHead += @"<TH vAlign=middle align=center>Trade Name</TH>";
            sTHead += @"<TH vAlign=middle align=center>Test Center</TH>";

            #region Education Related Data

            if (ds_GetResponse.Tables[0].Rows[0]["GroupId"].ToString() == "1")
            {
                sTHead += @"<TH vAlign=middle align=center>SSC University/ Institute / Board</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC Year of Admission</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC Year of Passing</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC Percentage of Marks</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC Type of Course</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC Class / Div.</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC Whether Passed in first attempt.</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC Trade Applied For</TH>";
            }
            else if (ds_GetResponse.Tables[0].Rows[0]["GroupId"].ToString() == "2")
            {
                sTHead += @"<TH vAlign=middle align=center>ITI University/ Institute / Board</TH>";
                sTHead += @"<TH vAlign=middle align=center>ITI Year of Admission</TH>";
                sTHead += @"<TH vAlign=middle align=center>ITI Year of Passing</TH>";
                sTHead += @"<TH vAlign=middle align=center>ITI Percentage of Marks</TH>";
                sTHead += @"<TH vAlign=middle align=center>ITI Type of Course</TH>";
                sTHead += @"<TH vAlign=middle align=center>ITI Class / Div.</TH>";
                sTHead += @"<TH vAlign=middle align=center>ITI Whether Passed in first attempt.</TH>";
                sTHead += @"<TH vAlign=middle align=center>ITI Trade Applied For</TH>";
            }
            else if (ds_GetResponse.Tables[0].Rows[0]["GroupId"].ToString() == "3")
            {
                sTHead += @"<TH vAlign=middle align=center>VIII University/ Institute / Board</TH>";
                sTHead += @"<TH vAlign=middle align=center>VIII Year of Admission</TH>";
                sTHead += @"<TH vAlign=middle align=center>VIII Year of Passing</TH>";
                sTHead += @"<TH vAlign=middle align=center>VIII Percentage of Marks</TH>";
                sTHead += @"<TH vAlign=middle align=center>VIII Type of Course</TH>";
                sTHead += @"<TH vAlign=middle align=center>VIII Class / Div.</TH>";
                sTHead += @"<TH vAlign=middle align=center>VIII Whether Passed in first attempt.</TH>";
                sTHead += @"<TH vAlign=middle align=center>VIII Trade Applied For</TH>";
            }
            else if (ds_GetResponse.Tables[0].Rows[0]["GroupId"].ToString() == "4")
            {
                sTHead += @"<TH vAlign=middle align=center>SSC University/ Institute / Board</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC Year of Admission</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC Year of Passing</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC Percentage of Marks</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC Type of Course</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC Class / Div.</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC Whether Passed in first attempt.</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC Trade Applied For</TH>";
                sTHead += @"<TH vAlign=middle align=center>Graduation University/ Institute / Board</TH>";
                sTHead += @"<TH vAlign=middle align=center>Graduation Year of Admission</TH>";
                sTHead += @"<TH vAlign=middle align=center>Graduation Year of Passing</TH>";
                sTHead += @"<TH vAlign=middle align=center>Graduation Percentage of Marks</TH>";
                sTHead += @"<TH vAlign=middle align=center>Graduation Type of Course</TH>";
                sTHead += @"<TH vAlign=middle align=center>Graduation Class / Div.</TH>";
                sTHead += @"<TH vAlign=middle align=center>Graduation Whether Passed in first attempt.</TH>";
                sTHead += @"<TH vAlign=middle align=center>Graduation Trade Applied For</TH>";

                sTHead += @"<TH vAlign=middle align=center>Diploma University/ Institute / Board</TH>";
                sTHead += @"<TH vAlign=middle align=center>Diploma Year of Admission</TH>";
                sTHead += @"<TH vAlign=middle align=center>Diploma Year of Passing</TH>";
                sTHead += @"<TH vAlign=middle align=center>Diploma Percentage of Marks</TH>";
                sTHead += @"<TH vAlign=middle align=center>Diploma Type of Course</TH>";
                sTHead += @"<TH vAlign=middle align=center>Diploma Class / Div.</TH>";
                sTHead += @"<TH vAlign=middle align=center>Diploma Whether Passed in first attempt.</TH>";
                sTHead += @"<TH vAlign=middle align=center>Diploma Trade Applied For</TH>";
            }
            else if (ds_GetResponse.Tables[0].Rows[0]["GroupId"].ToString() == "5")
            {
                sTHead += @"<TH vAlign=middle align=center>SSC University/ Institute / Board</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC Year of Admission</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC Year of Passing</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC Percentage of Marks</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC Type of Course</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC Class / Div.</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC Whether Passed in first attempt.</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC Trade Applied For</TH>";
                sTHead += @"<TH vAlign=middle align=center>Instructor University/ Institute / Board</TH>";
                sTHead += @"<TH vAlign=middle align=center>Instructor Year of Admission</TH>";
                sTHead += @"<TH vAlign=middle align=center>Instructor Year of Passing</TH>";
                sTHead += @"<TH vAlign=middle align=center>Instructor Percentage of Marks</TH>";
                sTHead += @"<TH vAlign=middle align=center>Instructor Type of Course</TH>";
                sTHead += @"<TH vAlign=middle align=center>Instructor Class / Div.</TH>";
                sTHead += @"<TH vAlign=middle align=center>Instructor Whether Passed in first attempt.</TH>";
                sTHead += @"<TH vAlign=middle align=center>Instructor Trade Applied For</TH>";
            }
            else if (ds_GetResponse.Tables[0].Rows[0]["GroupId"].ToString() == "6")
            {
                sTHead += @"<TH vAlign=middle align=center>SSC University/ Institute / Board</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC Year of Admission</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC Year of Passing</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC Percentage of Marks</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC Type of Course</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC Class / Div.</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC Whether Passed in first attempt.</TH>";
                sTHead += @"<TH vAlign=middle align=center>SSC Trade Applied For</TH>";
                sTHead += @"<TH vAlign=middle align=center>Excellence University/ Institute / Board</TH>";
                sTHead += @"<TH vAlign=middle align=center>Excellence Year of Admission</TH>";
                sTHead += @"<TH vAlign=middle align=center>Excellence Year of Passing</TH>";
                sTHead += @"<TH vAlign=middle align=center>Excellence Percentage of Marks</TH>";
                sTHead += @"<TH vAlign=middle align=center>Excellence Type of Course</TH>";
                sTHead += @"<TH vAlign=middle align=center>Excellence Class / Div.</TH>";
                sTHead += @"<TH vAlign=middle align=center>Excellence Whether Passed in first attempt.</TH>";
                sTHead += @"<TH vAlign=middle align=center>Excellence Trade Applied For</TH>";
            }
            else
            {
                sTHead += @"<TH vAlign=middle align=center>University/ Institute / Board</TH>";
                sTHead += @"<TH vAlign=middle align=center>Year of Admission</TH>";
                sTHead += @"<TH vAlign=middle align=center>Year of Passing</TH>";
                sTHead += @"<TH vAlign=middle align=center>Percentage of Marks</TH>";
                sTHead += @"<TH vAlign=middle align=center>Type of Course</TH>";
                sTHead += @"<TH vAlign=middle align=center>Class / Div.</TH>";
                sTHead += @"<TH vAlign=middle align=center>Whether Passed in first attempt.</TH>";
                sTHead += @"<TH vAlign=middle align=center>Trade Applied For</TH>";
            }


            sTHead += @"<TH vAlign=middle align=center>Other Name of exam/ course 1</TH>";
            sTHead += @"<TH vAlign=middle align=center>Other University/ Institute/ Board 1</TH>";
            sTHead += @"<TH vAlign=middle align=center>Other Passing Date 1</TH>";
            sTHead += @"<TH vAlign=middle align=center>Other Percentage of Marks 1</TH>";
            sTHead += @"<TH vAlign=middle align=center>Other Type of Course 1</TH>";
            sTHead += @"<TH vAlign=middle align=center>Other Class / Div 1</TH>";
            sTHead += @"<TH vAlign=middle align=center>Other Subject / Trade 1</TH>";


            sTHead += @"<TH vAlign=middle align=center>Other Name of exam/ course 2</TH>";
            sTHead += @"<TH vAlign=middle align=center>Other University/ Institute/ Board 2</TH>";
            sTHead += @"<TH vAlign=middle align=center>Other Passing Date 2</TH>";
            sTHead += @"<TH vAlign=middle align=center>Other Percentage of Marks 2</TH>";
            sTHead += @"<TH vAlign=middle align=center>Other Type of Course 2</TH>";
            sTHead += @"<TH vAlign=middle align=center>Other Class / Div 2</TH>";
            sTHead += @"<TH vAlign=middle align=center>Other Subject / Trade 2</TH>";

            sTHead += @"<TH vAlign=middle align=center>Academic related other information</TH>";


            #endregion

            sTHead += @"<TH vAlign=middle align=center>Are you an AFC</TH>";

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

            sTHead += @"</TR>";
            for (Index = 0; Index <= ds_GetResponse.Tables[0].Rows.Count - 1; Index++)
            {
                int Index1 = Index + 1;
                string FullName = ds_GetResponse.Tables[0].Rows[Index]["salutation"].ToString() + " " + ds_GetResponse.Tables[0].Rows[Index]["first_name"].ToString() + " " + ds_GetResponse.Tables[0].Rows[Index]["middle_name"].ToString() + " " + ds_GetResponse.Tables[0].Rows[Index]["last_name"].ToString();
                sTableData.Append(@"<TR style='background:#FFFFFF'>");
                sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + Index1 + "</TD>");
		sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + ds_GetResponse.Tables[0].Rows[Index]["reg_Id"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + FullName + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Job_reg_No"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["NATS_Portal_Enrollment_id"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["transactionId"].ToString() + "</TD>");
               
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

                #region Payment Status
                string Payment_status = "";
                if (ds_GetResponse.Tables[0].Rows[Index]["IsPaid"].ToString() == "Y")
                {
                    if (ds_GetResponse.Tables[0].Rows[Index]["Exam_Fee"].ToString() != "0")
                    {
                        Payment_status = "Rs " + ds_GetResponse.Tables[0].Rows[Index]["Exam_Fee"].ToString() + " Paid on " + ds_GetResponse.Tables[0].Rows[Index]["Remitance_Date"].ToString() + "";
                    }
                    else
                    {
                        Payment_status = "Not Applicable";
                    }
                }
                else
                {
                    Payment_status = "NA";
                }
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + Payment_status + "</TD>");
                #endregion
                //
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
                    string Wt_File_Upload_Sts = ds_GetResponse.Tables[0].Rows[Index]["Wt_File_Upload_Sts"].ToString();
                    string PI_File_Upload_Sts = ds_GetResponse.Tables[0].Rows[Index]["PI_File_Upload_Sts"].ToString();

                    if (IsAccepted == "Y")
                    {
                        DateTime myDate = DateTime.ParseExact(Last_date_apply1, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                        if (myDate <= DateTime.Today)
                        {
                            #region Application Status

                            if (sh_final == "Y")
                            {
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Final Shortlisted" + "</TD>");
                            }
                            else if (sh_final == "R")
                            {
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Final Rejected" + "</TD>");
                            }
                            else if (sh_wt == "Y" && sh_PI == "Y" && PI_File_Upload_Sts == "Y" && PI_date != "" && PI_City != "" && PI_venue != "" && PI_street1 != "")
                            {
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Shortlisted For PI" + "</TD>");
                            }
                            else if (sh_wt == "Y" && sh_PI == "R" && PI_File_Upload_Sts == "Y")
                            {
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Rejected For PI" + "</TD>");
                            }
                            else if (sh_wt == "Y" && Wt_File_Upload_Sts == "Y" && roll_no != "" && login_id != "" && password != "" && wt_date != "")
                            {
                                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Shortlisted For WT" + "</TD>");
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
                    else if (IsAccepted == "R")
                    {
                        DateTime myDate = DateTime.ParseExact(Last_date_apply1, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                        if (myDate <= DateTime.Today && sh_wt == "N" && Wt_File_Upload_Sts == "Y")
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
                else
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "NA" + "</TD>");
                }
                #endregion

                if (ds_GetResponse.Tables[0].Rows[Index]["IsAccepted"].ToString() == "Y")
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "Accepted" + "</TD>");
                }
                else if (ds_GetResponse.Tables[0].Rows[Index]["IsAccepted"].ToString() == "R")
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

                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + Husband_Name + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Nationality"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["State_of_Domicile"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Emp_Exchange_No"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["date_of_birth"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Age_As_On"].ToString() + "</TD>");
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
                string UserAddress = ds_GetResponse.Tables[0].Rows[Index]["Line1"].ToString() + " " + ds_GetResponse.Tables[0].Rows[Index]["Line2"].ToString() + " " + ds_GetResponse.Tables[0].Rows[Index]["Line3"].ToString();
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + UserAddress + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["City"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["State"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Pin_Code"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["mobile_no"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["alternate_mobile_no"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["primary_email"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["alternate_email"].ToString() + "</TD>");
                //
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Trade_name1"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["TestCenter_Name"].ToString() + "</TD>");
                //
                #region Educational Data

                DataSet dsEdu_WorkExp = objApp.App_GET_EduacationalData(ds_GetResponse.Tables[0].Rows[Index]["ApplicantRegID"].ToString());
                if (dsEdu_WorkExp.Tables[0].Rows.Count > 0)
                {
                    if (ds_GetResponse.Tables[0].Rows[0]["GroupId"].ToString() == "1") // SSC
                    {
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Institute"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Admission1"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Passing1"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Marks"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_TypeCourse"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Class"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_PassedAttempt"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_TradeName"].ToString() + "</TD>");
                    }
                    else if (ds_GetResponse.Tables[0].Rows[0]["GroupId"].ToString() == "2") // ITI
                    {
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Institute"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Admission1"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Passing1"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Marks"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["ITI_TypeCourse"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Class"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["ITI_PassedAttempt"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["ITI_TradeName"].ToString() + "</TD>");
                    }
                    else if (ds_GetResponse.Tables[0].Rows[0]["GroupId"].ToString() == "3") // VIII
                    {
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Institute"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Admission1"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Passing1"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Marks"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["VIII_TypeCourse"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Class"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["VIII_PassedAttempt"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["VIII_TradeName"].ToString() + "</TD>");
                    }
                    else if (ds_GetResponse.Tables[0].Rows[0]["GroupId"].ToString() == "4")
                    {
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Institute"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Admission1"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Passing1"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Marks"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_TypeCourse"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Class"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_PassedAttempt"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_TradeName"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Institute"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Admission1"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Passing1"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Marks"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_TypeCourse"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Class"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_PassedAttempt"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_TradeName"].ToString() + "</TD>");

                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Institute"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Admission1"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Passing1"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Marks"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_TypeCourse"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Class"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_PassedAttempt"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_TradeName"].ToString() + "</TD>");
                    }
                    else if (ds_GetResponse.Tables[0].Rows[0]["GroupId"].ToString() == "5")
                    {
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Institute"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Admission1"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Passing1"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Marks"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_TypeCourse"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Class"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_PassedAttempt"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_TradeName"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Institute"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Admission1"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Passing1"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Marks"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_TypeCourse"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Class"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_PassedAttempt"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_TradeName"].ToString() + "</TD>");
                    }
                    else if (ds_GetResponse.Tables[0].Rows[0]["GroupId"].ToString() == "6")
                    {
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Institute"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Admission1"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Passing1"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Marks"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_TypeCourse"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Class"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_PassedAttempt"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["SSC_TradeName"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Excellence__Institute"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_Admission1"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_Passing1"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Excellecnce_Marks"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_TypeCourse"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_Class"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_PassedAttempt"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_TradeName"].ToString() + "</TD>");
                    }
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["AddExam"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["AddInstitute"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["AddPassing_1"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["AddMarks"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Add_TypeCourse"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["AddExam1_Class"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["AddTrade"].ToString() + "</TD>");


                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["AddExam2"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["AddInstitute2"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["AddPassing_2"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["AddMarks2"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Add_TypeCourse2"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["AddExam2_Class"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["AddTrade2"].ToString() + "</TD>");

                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsEdu_WorkExp.Tables[0].Rows[0]["Other_Information"].ToString() + "</TD>");
                }
                else
                {
                    sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
                    sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
                    sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
                    sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
                    sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
                    sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
                    sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
                    sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";

                    sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
                    sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
                    sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
                    sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
                    sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
                    sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
                    sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
                    sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
                    sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
                    sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
                    sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
                    sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
                    sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
                    sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
                    sTHead += @"<TD vAlign=middle align=left width='8%'> </TD>";
                }

                #endregion
                //
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["IsAFC"].ToString() + "</TD>");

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
                //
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
}