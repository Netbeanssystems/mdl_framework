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

public partial class MDLJobPortal2016_control_eligibilty_comments : JobPortalAdminSession
{
    biztbl_job_apply obj_job_apply = new biztbl_job_apply();
    biztbl_email_template obj_email_template = new biztbl_email_template();
    biztbl_Candidate_Audit_Trail obj_canaudit = new biztbl_Candidate_Audit_Trail();
    jobportal objdal = new jobportal();
    Job_Admin objAdmin = new Job_Admin();

    private const string ASCENDING = " ASC";
    private const string DESCENDING = " DESC";
    string where = "";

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
                    string de_id = objdal.Decode(Request.QueryString["id"]);
                    string job_title = (Request.QueryString["title"].ToString());
                    string mess_title = objdal.Decode(Request.QueryString["title"].ToString());
                    //Bindgridapp_blk();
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
            btn_delete.Visible = true;
            if (Session["Login_cat"].ToString().Trim() == "ADMITS")
            {
                btn_delete.Visible = false;
                spn_downloadExcel.Visible = false;
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void Bindgridapp_blk()
    {
        DataTable dt;
        try
        {

            string de_id = objdal.Decode(Request.QueryString["id"]);
            DataSet ds_GetResponse = objAdmin.GetResponseDetailsByJobId(de_id);
            if (ds_GetResponse.Tables[0].Rows.Count > 0)
            {
                btn_delete.Visible = true;

                datetails.Visible = true;
                dt = ds_GetResponse.Tables[0];
                gd_job_response_list.DataSource = dt.DefaultView;
                gd_job_response_list.DataBind();
                gd_job_response_list.Visible = true;
            }
            else
            {
                btn_delete.Visible = false;
                datetails.Visible = false;
                lblMessage.ForeColor = Color.Maroon;
                lblMessage.Text = "No Record(s) Found.";
                lblMessage.Visible = true;
            }

            Get_Candidate_reapplying();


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

                Label lbl_IsCompleted = (Label)e.Row.FindControl("lbl_IsCompleted");
                Label lbl_full_name = (Label)e.Row.FindControl("lbl_full_name");
                Label lblid = (Label)e.Row.FindControl("lblid");
                Label lblregid = (Label)e.Row.FindControl("lblregid");
                HtmlAnchor hrefFile = (HtmlAnchor)e.Row.FindControl("hrefFile");
                hrefFile.InnerHtml = lbl_full_name.Text.ToString();
                Label lblstdComment_name = (Label)e.Row.FindControl("lblstdComment_name");
                Label lbltechComment = (Label)e.Row.FindControl("lbltechComment");
                Label lbltechStandard_comment = (Label)e.Row.FindControl("lbltechStandard_comment");
                Label lblTechStandardText = (Label)e.Row.FindControl("lblTechStandardText");
                if (lbltechStandard_comment.Text != "")
                {
                    DataSet ds = objAdmin.GetStd_Comment_ById(lbltechStandard_comment.Text.ToString());
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lbltechStandard_comment.Visible = false;
                        lblTechStandardText.Visible = true;
                        lblTechStandardText.Text = ds.Tables[0].Rows[0]["stdComment_name"].ToString();
                    }
                }
                else
                {
                    lbltechStandard_comment.Text = "NA";
                }
                if (lbltechComment.Text == "")
                {
                    lbltechComment.Text = "NA";
                }
                if (lblstdComment_name.Text == "")
                {
                    lblstdComment_name.Text = "NA";
                }

                Label lblHrScrutinyComments = (Label)e.Row.FindControl("lblHrScrutinyComments");
                Label lblTechnicalScrutinyComments = (Label)e.Row.FindControl("lblTechnicalScrutinyComments");
                if (lblHrScrutinyComments.Text == "")
                {
                    lblHrScrutinyComments.Text = "NA";
                }
                if (lblTechnicalScrutinyComments.Text == "")
                {
                    lblTechnicalScrutinyComments.Text = "NA";
                }
                //
                hrefFile.HRef = "preview.aspx?reg_id=" + objdal.Encode(lblregid.Text.ToString()) + "&id=" + objdal.Encode(lblid.Text.ToString()) + "&isCompleted=" + objdal.Encode(lbl_IsCompleted.Text.ToString());

                Label lbl_Final_reject_sts = (Label)e.Row.FindControl("lbl_Final_reject_sts");
                Label lbl_Final_reject_date = (Label)e.Row.FindControl("lbl_Final_reject_date");
                if (lbl_Final_reject_sts.Text == "Y")
                {
                    lbl_Final_reject_sts.Text = "Final Rejected";
                    lbl_Final_reject_date.Visible = true;
                }
                else
                {
                    lbl_Final_reject_sts.Text = "NA";
                }


            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btn_approve_Click(object sender, EventArgs e)
    {
        try
        {
            string reg_Ids = strCheckBoxId(gd_job_response_list);
            if (reg_Ids != "")
            {
                string success = objAdmin.Approve_User_Response(reg_Ids);
                //obj_job_apply.Updatetbl_post_apply_Approve_ids();
                if (success == "1")
                {
                    Bindgridapp_blk();
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Record(s) Approved Successfully!";

                }
                else
                {
                    Bindgridapp_blk();
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Records not Approved.";
                }
            }
            if (reg_Ids == "")
            {
                //Bindgridapp_blk();
                //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('Please select atleast one record');", true);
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

    protected void btn_block_Click(object sender, EventArgs e)
    {
        try
        {
            string reg_Ids = strCheckBoxId(gd_job_response_list);
            if (reg_Ids != "")
            {

                string success = objAdmin.Block_User_Response(reg_Ids);
                if (success == "1")
                {
                    Bindgridapp_blk();
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Record(s) Blocked Successfully!";
                }
                else
                {
                    Bindgridapp_blk();
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Records not Blocked.";
                }
            }
            if (reg_Ids == "")
            {
                //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('Please select atleast one record');", true);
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
                    Bindgridapp_blk();
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Record(s) Deleted Successfully!";
                }
                else
                {
                    Bindgridapp_blk();
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Records not Deleted.";
                }
            }
            if (reg_Ids == "")
            {
                //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('Please select atleast one record');", true);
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
            object[] Insertdata = new object[2];
            Insertdata[0] = Where.ToString();
            DataSet ds_GetResponse = objAdmin.GetFilterJobDetail(Insertdata);
            if (ds_GetResponse.Tables[0].Rows.Count > 0)
            {
                string path = Server.MapPath(ConfigurationManager.AppSettings["WtUserNamePwdFile"].ToString()) + "Eligible-Candidates.xls";

                if (Directory.Exists(path))
                {
                    foreach (string file in Directory.GetFiles(path))
                    {
                        File.Delete(file);
                    }
                }
                string str = DownloadToExcelData("Eligible-Candidates.xls", "List of Eligible Candidates", "", ds_GetResponse);
                System.IO.StreamWriter oExcelWriter = System.IO.File.CreateText(Server.MapPath(ConfigurationManager.AppSettings["WtUserNamePwdFile"].ToString()) + "Eligible-Candidates.xls");
                oExcelWriter.WriteLine(str);
                oExcelWriter.Close();
                Response.Redirect(ConfigurationManager.AppSettings["WtUserNamePwdFile"].ToString() + "Eligible-Candidates.xls", false);

            }

        }
        catch (Exception ex)
        {
			Response.Write("<script>alert('"+ Server.HtmlEncode(ex.Message) + "')</script>");
           // showError(ex.ToString());
        }
    }

    private void Get_Candidate_reapplying()
    {
        try
        {
            for (int i = 0; i < gd_job_response_list.Rows.Count; i++)
            {
                LinkButton lbl_full_name = (LinkButton)gd_job_response_list.Rows[i].FindControl("lbtn_full_name");
                Label lbl_dbo = (Label)gd_job_response_list.Rows[i].FindControl("lbldob");
                obj_job_apply.Candidate_full_name = lbl_full_name.Text;
                obj_job_apply.Candidate_DOB = lbl_dbo.Text;
                obj_job_apply.Search_tbljobapply_candidate_reapplying();
                if (obj_job_apply.Dstbl_job_apply.Tables[0].Rows.Count > 1)
                {
                    gd_job_response_list.Rows[i].BackColor = Color.FromName("#C69595");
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
            lblMessage.Visible = false;
            string Where = bind_Grid_search();
            BindGridFilterData(Where);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void gd_job_response_list_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "ActionN")
            {
                GridViewRow rowSelect = (GridViewRow)(((ImageButton)e.CommandSource).NamingContainer);
                int rowindex = rowSelect.RowIndex;

                Label lblregid = (Label)gd_job_response_list.Rows[rowindex].FindControl("lblregid");
                Label lblid = (Label)gd_job_response_list.Rows[rowindex].FindControl("lblid");
                ImageButton ImageButton1 = (ImageButton)gd_job_response_list.Rows[rowindex].FindControl("ImageButton1");
                ImageButton imgbtn_active = (ImageButton)gd_job_response_list.Rows[rowindex].FindControl("imgbtn_active");
                object[] insertdata = new object[5];
                insertdata[0] = lblregid.Text.ToString();
                insertdata[1] = lblid.Text.ToString();
                insertdata[2] = IpAddress();

                string success = objAdmin.Update_RejectedUserByAdmin(insertdata);
                if (success == "1")
                {
                    Bindgridapp_blk();
                    ImageButton1.Visible = false;
                    imgbtn_active.Visible = true;
                }
            }
            if (e.CommandName == "ActionY")
            {
                GridViewRow rowSelect = (GridViewRow)(((ImageButton)e.CommandSource).NamingContainer);
                int rowindex = rowSelect.RowIndex;

                Label lblregid = (Label)gd_job_response_list.Rows[rowindex].FindControl("lblregid");
                Label lblid = (Label)gd_job_response_list.Rows[rowindex].FindControl("lblid");
                ImageButton ImageButton1 = (ImageButton)gd_job_response_list.Rows[rowindex].FindControl("ImageButton1");
                ImageButton imgbtn_active = (ImageButton)gd_job_response_list.Rows[rowindex].FindControl("imgbtn_active");
                object[] insertdata = new object[5];
                insertdata[0] = lblregid.Text.ToString();
                insertdata[1] = lblid.Text.ToString();
                insertdata[2] = IpAddress();

                string success = objAdmin.Update_AcceptUserByAdmin(insertdata);
                if (success == "1")
                {
                    Bindgridapp_blk();
                    ImageButton1.Visible = true;
                    imgbtn_active.Visible = false;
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
    public void BindGridFilterData(string Where)
    {
        try
        {
            object[] Insertdata = new object[2];
            Insertdata[0] = Where.ToString();
            DataSet ds = objAdmin.GetFilterJobDetail(Insertdata);
            if (ds.Tables[0].Rows.Count > 0)
            {
                //gd_job_response_list.DataSource = ds.Tables[0];
                //gd_job_response_list.DataBind();

                //lblMessage.Visible = false;
                //datetails.Visible = true;



                tblPaging.Visible = true;
                _PageDataSource.DataSource = ds.Tables[0].DefaultView;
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

            }
            else
            {
                lblMessage.Visible = true;
                lblMessage.ForeColor = Color.Maroon;
                lblMessage.Text = "No Record(s) Found.";
                datetails.Visible = false;
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    public string bind_Grid_search()
    {
        where = " ";
        try
        {
            if (Request.QueryString["id"] != null)
            {
                where += "dbo_mdl.tbl_post_job.Id=" + objdal.Decode(Request.QueryString["id"]) + " and tbl_Job_Applicants.Status = 'APP' and tbl_Job_Applicants.Del_Sts = 'N' and tbl_Job_Applicants.IsCompleted='C' and ";
            }
            if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() != "0")
            {
                if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "1")
                {
                    where += "tbl_Job_Applicants.IsAccepted='N' and ";
                }
                else if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "2")
                {
                    where += "tbl_Job_Applicants.IsAccepted='Y' and ";

                }
                else if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "3")
                {
                    where += "tbl_Job_Applicants.sh_wt='Y' and ";
                }
                else if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "4")
                {
                    where += "tbl_Job_Applicants.sh_PI='Y' and ";
                }
                else if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "5")
                {
                    where += "tbl_user_registration.Person_With_Disability='Y' and ";
                }
                else if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "6")
                {
                    where += "tbl_user_registration.gender='Male' and ";
                }
                else if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "7")
                {
                    where += "tbl_user_registration.gender='Female' and ";
                }
            }
            if (ddlcategory.SelectedValue.ToString() != "Select")
            {
                where += "tbl_user_registration.Category='" + ddlcategory.SelectedItem.Text.ToString() + "' and ";
            }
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
            //  string sTableStart = @"<HTML><BODY><br/><br/><br/><table cellpadding='3' cellspacing='3' width='100%'  border='1' style='border-bottom: 1px solid #DDDDDD; padding: 7px; background: #fbfbfb;font-weight: normal;'>";
            string sTableStart = @"<HTML><BODY><br/><br/><br/><table cellpadding='3' cellspacing='3' width='100%'>";
            string sTableEnd = @"</table></BODY></HTML>";
            string sTHead = "<TR>";
            StringBuilder sTableData = new StringBuilder();

            sTHead += @"<TH vAlign=middle align=center> Sr.No</TH>";
            sTHead += @"<TH vAlign=middle align=center>Candidate Full Name</TH>";
            sTHead += @"<TH vAlign=middle align=center>Job Registration Number</TH>";
            sTHead += @"<TH vAlign=middle align=center>Gender</TH>";
            sTHead += @"<TH vAlign=middle align=center>Category</TH>";

            sTHead += @"<TH vAlign=middle align=center>HR Scrutiny Comments</TH>";
            sTHead += @"<TH vAlign=middle align=center>Technical Scrutiny Comments</TH>";
            //
            sTHead += @"<TH vAlign=middle align=center>Standard Comments By HR/Admin</TH>";
            sTHead += @"<TH vAlign=middle align=center>TechnicalScrutinyComments By Technical Panal</TH>";
            sTHead += @"<TH vAlign=middle align=center>Standard Comments By Tech Panal</TH>";
            sTHead += @"<TH vAlign=middle align=center>Reject Status</TH>";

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
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["gender"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Category"].ToString() + "</TD>");

                if (!string.IsNullOrEmpty(ds_GetResponse.Tables[0].Rows[Index]["comment"].ToString()))
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["comment"].ToString() + "</TD>");
                }
                else
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "NA" + "</TD>");
                }
                if (!string.IsNullOrEmpty(ds_GetResponse.Tables[0].Rows[Index]["technical_comment"].ToString()))
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["technical_comment"].ToString() + "</TD>");
                }
                else
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "NA" + "</TD>");
                }


                if (!string.IsNullOrEmpty(ds_GetResponse.Tables[0].Rows[Index]["stdComment_name"].ToString()))
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["stdComment_name"].ToString() + "</TD>");
                }
                else
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "NA" + "</TD>");
                }
                if (!string.IsNullOrEmpty(ds_GetResponse.Tables[0].Rows[Index]["techComment"].ToString()))
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["techComment"].ToString() + "</TD>");
                }
                else
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "NA" + "</TD>");
                }

                if (!string.IsNullOrEmpty(ds_GetResponse.Tables[0].Rows[Index]["techStandard_comment"].ToString()))
                {
                    DataSet ds = objAdmin.GetStd_Comment_ById(ds_GetResponse.Tables[0].Rows[Index]["techStandard_comment"].ToString());
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds.Tables[0].Rows[0]["stdComment_name"].ToString() + "</TD>");
                    }
                }
                else
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "NA" + "</TD>");
                }

                if (ds_GetResponse.Tables[0].Rows[Index]["Final_reject_sts"].ToString() == "Y")
                {
                    string Reject_status = "Final Rejected. Date : " + ds_GetResponse.Tables[0].Rows[Index]["Final_reject_date"].ToString();
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + Reject_status + "</TD>");
                }
                else
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "NA" + "</TD>");
                }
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
    protected void btn_rejectCandidate_Click(object sender, EventArgs e)
    {
        try
        {
            string reg_id = ((Button)sender).CommandArgument;
            object[] insertdata = new object[10];
            insertdata[0] = reg_id;
            insertdata[1] = objdal.Decode(Request.QueryString["id"]);
            insertdata[2] = IpAddress();
            string success = objAdmin.UpdateRejectStatus(insertdata);
            if (success == "1")
            {
                BindGridFilterData(bind_Grid_search());
                lblMessage.Visible = true;
                lblMessage.Text = "Rejected successfully";
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    //added by sagar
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

    protected void btn_Final_reject_Click(object sender, EventArgs e)
    {
        try
        {
            string reg_Ids = strCheckBoxId(gd_job_response_list);
            if (reg_Ids != "")
            {
                object[] insertdata = new object[4];
                insertdata[0] = reg_Ids;
                insertdata[1] = objdal.Decode(Request.QueryString["id"]);
                insertdata[2] = IpAddress();
                string success = objAdmin.UpdateFinal_RejectStatus_BY_reg_Ids(insertdata);
                if (success == "1")
                {
                    string Where = bind_Grid_search();
                    BindGridFilterData(Where);

                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Record(s) Rejected Successfully!";
                }
                else
                {
                    string Where = bind_Grid_search();
                    BindGridFilterData(Where);

                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Records not Rejected.";
                }
            }
            if (reg_Ids == "")
            {
                //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('Please select atleast one record');", true);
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
}