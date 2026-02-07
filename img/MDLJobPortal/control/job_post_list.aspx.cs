using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using ServiceProvider;
using System.Web.UI.HtmlControls;

public partial class control_job_post_list : JobPortalAdminSession
{
    jobportal objdal = new jobportal();
    biztbl_post_job obj_post_Post = new biztbl_post_job();
    biztbl_Job_Audit_Trail obj_jobaudit = new biztbl_Job_Audit_Trail();
    IJob_Admin objJob = new Job_Admin();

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
    protected void Page_Load(object sender, EventArgs e)
    {
        Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");

        if (Session["User_id"] == null || (Session["Login_cat"] == null))
        {
            Response.Redirect("login.aspx", false);
        }
        string strScript = "";
        try
        {
            if (!IsPostBack)
            {
                if (Session["User_id"] != null)
                {
                    if (Session["Login_cat"].ToString().Trim() == "ADMITS" || Session["Login_cat"].ToString().Trim() == "ADMHR")
                    {
                        BindgridTech();
                        gd_job_details_list.Columns[8].Visible = true;
                        gd_job_details_list.Columns[9].Visible = true;
                        gd_job_details_list.Columns[10].Visible = false;
                        gd_job_details_list.Columns[13].Visible = false;
                    }
                    else
                    {
                        Bindgrid();

                        if (Session["Login_cat"].ToString().Trim() == "ADMHR")
                        {
                            gd_job_details_list.Columns[10].Visible = false;
                            gd_job_details_list.Columns[13].Visible = false;

                            btn_approve.Visible = false;
                            btn_approve1.Visible = false;
                            btn_block.Visible = false;
                            btn_block1.Visible = false;
                            btn_delete.Visible = false;
                            btn_delete1.Visible = false;
                        }
                    }
                }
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
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void Bindgrid()
    {
        try
        {
            obj_post_Post.Searchtbl_post_job();
            if (obj_post_Post.Dstbl_post_job.Tables[0].Rows.Count > 0)
            {
                btn_approve.Visible = true;
                btn_approve1.Visible = true;
                btn_block.Visible = true;
                btn_block1.Visible = true;
                btn_delete.Visible = true;
                btn_delete1.Visible = true;
                datetails.Visible = true;
                lbl_count.Text = "Total Search Count" + " : " + obj_post_Post.Dstbl_post_job.Tables[0].Rows.Count.ToString();
                _PageDataSource.DataSource = obj_post_Post.Dstbl_post_job.Tables[0].DefaultView;
                _PageDataSource.AllowPaging = true;
                _PageDataSource.PageSize = gd_job_details_list.PageSize;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                ViewState["TotalPages"] = _PageDataSource.PageCount;

                this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
                this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
                this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
                gd_job_details_list.DataSource = _PageDataSource;
                gd_job_details_list.DataBind();
                gd_job_details_list.Visible = true;
                doPaging();
                if (_PageDataSource.PageCount == 1)
                {
                    dlPaging.Visible = false;
                }
            }
            else
            {
                btn_approve.Visible = false;
                btn_approve1.Visible = false;
                btn_block.Visible = false;
                btn_block1.Visible = false;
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

    public void showError(string error)
    {
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");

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
                        Label lbl_id = (Label)gvrow.FindControl("lblid");
                        string p_id = lbl_id.Text;
                        id = "" + p_id + "";
                    }
                    else
                    {
                        Label lbl_id = (Label)gvrow.FindControl("lblid");
                        string p_id = lbl_id.Text;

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

    protected void btn_approve_Click(object sender, EventArgs e)
    {
        try
        {
            string ids = strCheckBoxId(gd_job_details_list);
            if (ids != "")
            {
                obj_post_Post.ids = ids;
                obj_post_Post.Updatetbl_post_job_Approve_ids();
                if (obj_post_Post.Success == 1)
                {
                    //New code start 
                    string[] id = ids.Split(',');
                    for (int i = 0; i < id.Length; i++)
                    {
                        obj_jobaudit.Job_id = id[i];
                        obj_jobaudit.User_id = Session["User_id"].ToString();
                        obj_jobaudit.Action = "Approve Job";
                        obj_jobaudit.Inserttbl_Job_Audit_Trail();
                    }
                    //New code end

                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Record(s) Approved Successfully!";
                }
                else
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Records not Approved.";
                }
                Bindgrid();
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "confirm('Please Select Check Box For Approve Record');", true);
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
            string ids = strCheckBoxId(gd_job_details_list);
            if (ids != "")
            {
                obj_post_Post.ids = ids;
                obj_post_Post.Updatetbl_post_job_Block_ids();
                if (obj_post_Post.Success == 1)
                {
                    //New code start 
                    string[] id = ids.Split(',');
                    for (int i = 0; i < id.Length; i++)
                    {
                        obj_jobaudit.Job_id = id[i];
                        obj_jobaudit.User_id = Session["User_id"].ToString();
                        obj_jobaudit.Action = "Block Job";
                        obj_jobaudit.Inserttbl_Job_Audit_Trail();
                    }
                    //New code end

                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Record(s) Blocked Successfully!";

                }
                else
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Records not Blocked.";
                }
                Bindgrid();
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "confirm('Please Select Check Box For Block Record');", true);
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
            string ids = strCheckBoxId(gd_job_details_list);

            if (ids != "")
            {
                obj_post_Post.ids = ids;
                obj_post_Post.Updatetbl_post_job_delete_ids();
                if (obj_post_Post.Success == 1)
                {
                    //New code start 
                    string[] id = ids.Split(',');
                    for (int i = 0; i < id.Length; i++)
                    {
                        obj_jobaudit.Job_id = id[i];
                        obj_jobaudit.User_id = Session["User_id"].ToString();
                        obj_jobaudit.Action = "Delete Job";
                        obj_jobaudit.Inserttbl_Job_Audit_Trail();
                    }
                    //New code end
                    lbl_count.Visible = false;
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Record(s) Deleted Successfully!";
                }
                else if (obj_post_Post.Success == 2)
                {
                    lbl_count.Visible = false;
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Record(s) Deleted Successfully! jobs having response is not deleted";
                }
                else
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Records not Deleted.";
                }
                Bindgrid();
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "confirm('Please Select Check Box For Delete Record');", true);
            }
          
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }

    protected void gd_job_details_list_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {


            if (e.CommandName.Equals("Modify"))
            {
                int job_id = Convert.ToInt32(e.CommandArgument.ToString());
                string pagetitle = "jobpostlist";
                Response.Redirect("job_post.aspx?id=" + objdal.Encode(job_id.ToString()) + "&pagetitle=" + objdal.Encode(pagetitle.ToString()), false);
            }

            else if (e.CommandName.Equals("Action"))
            {
                int job_id = Convert.ToInt32(e.CommandArgument.ToString());
                Response.Redirect("upload_call_letter.aspx?id=" + objdal.Encode(job_id.ToString()), "_blank", "menubar = 0, scrollbars = 1, width = 600, height = 300, top = 10");
                this.Bindgrid();
            }
            else if (e.CommandName.Equals("EligibilityComments"))
            {
                int job_id = Convert.ToInt32(e.CommandArgument.ToString());
                string pagetitle = "Eligibility Comments";
                Response.Redirect("eligibilty_comments.aspx?id=" + objdal.Encode(job_id.ToString()) + "&title=" + objdal.Encode(pagetitle.ToString()), false);
            }
            else if (e.CommandName.Equals("InternalDocument"))
            {
                int job_id = Convert.ToInt32(e.CommandArgument.ToString());
                string pagetitle = "Internal Document";
                Response.Redirect("InternalDocuments.aspx?id=" + objdal.Encode(job_id.ToString()) + "&title=" + objdal.Encode(pagetitle.ToString()), false);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void gd_job_details_list_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (Session["Login_cat"].ToString().Trim() == "ADMITS")
                {
                    gd_job_details_list.Columns[8].Visible = false;
                }


                //
                Label lblid = (Label)e.Row.FindControl("lblid");
                HtmlAnchor hrefPayment = (HtmlAnchor)e.Row.FindControl("hrefPayment");
                Label lblResponse_Count = (Label)e.Row.FindControl("lblResponse_Count");
                Label lblPayment = (Label)e.Row.FindControl("lblPayment");
                Label lblUpload_file_name = (Label)e.Row.FindControl("lblUpload_file_name");
                HtmlAnchor hrefJobAdvertisement = (HtmlAnchor)e.Row.FindControl("hrefJobAdvertisement");
                hrefJobAdvertisement.HRef = "~/writereaddata/" + lblUpload_file_name.Text;

                if (lblResponse_Count.Text != "0")
                {
                    hrefPayment.HRef = "payment_status.aspx?id=" + objdal.Encode(lblid.Text.ToString());
                    hrefPayment.Visible = true;
                }
                else
                {
                    hrefPayment.Visible = false;
                    lblPayment.Visible = true;
                    lblPayment.Text = "Payment Entry not Available";
                }
                //
                int pagesize;
                pagesize = gd_job_details_list.PageSize;
                e.Row.Cells[2].Text = ((CurrentPage * pagesize) + e.Row.RowIndex + 1).ToString();
                //
                //New Code 
                LinkButton lbtn_response = (LinkButton)e.Row.FindControl("lbtn_response");
                if (Session["Login_cat"] != null)
                {
                    string role = Session["Login_cat"].ToString();
                    if (!Session["Login_cat"].ToString().Trim().Equals("ADMHR"))
                    {
                        lbtn_response.Enabled = true;
                    }
                }

                Label lbl_Instruction_File_name = (Label)e.Row.FindControl("lbl_Instruction_File_name");
                HtmlAnchor href_Instruction_File_name = (HtmlAnchor)e.Row.FindControl("href_Instruction_File_name");
                if (lbl_Instruction_File_name.Text!="")
                {
                    href_Instruction_File_name.Visible = true;
                    lbl_Instruction_File_name.Visible = false;
                    href_Instruction_File_name.HRef= "~/MDLJobPortal/writereaddata/Documents/" + lbl_Instruction_File_name.Text;
                }
                else
                {
                    href_Instruction_File_name.Visible = false;
                    lbl_Instruction_File_name.Visible = true;
                    lbl_Instruction_File_name.Text = "NA";
                }

                Label lbl_WT_Instruction_File_name = (Label)e.Row.FindControl("lbl_WT_Instruction_File_name");
                HtmlAnchor href_WT_Instruction_File_name = (HtmlAnchor)e.Row.FindControl("href_WT_Instruction_File_name");
                if (lbl_WT_Instruction_File_name.Text != "")
                {
                    href_WT_Instruction_File_name.Visible = true;
                    lbl_WT_Instruction_File_name.Visible = false;
                    href_WT_Instruction_File_name.HRef = "~/MDLJobPortal/writereaddata/Documents/" + lbl_WT_Instruction_File_name.Text;
                }
                else
                {
                    href_WT_Instruction_File_name.Visible = false;
                    lbl_WT_Instruction_File_name.Visible = true;
                    lbl_WT_Instruction_File_name.Text = "NA";
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void lbtn_response_Click(object sender, EventArgs e)
    {
        try
        {
            string id = ((LinkButton)sender).CommandArgument.ToString();
            string title = ((LinkButton)sender).CommandName.ToString();
            Response.Redirect("response_details.aspx?id=" + objdal.Encode(id.ToString()) + "&title=" + title.ToString(), false);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btn_search_Click(object sender, EventArgs e)
    {
        try
        {
            string searchText = txt_search.Text.ToString().Trim();

            if (searchText != "")
            {
                obj_post_Post.JobTitle1 = searchText;
                obj_post_Post.Search_JobTitle_by_Name();
                Bindgrid_By_JobTitle();


            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }


    private void Bindgrid_By_JobTitle()
    {
        try
        {
            if (obj_post_Post.GetSearchData.Tables[0].Rows.Count > 0)
            {
                btn_approve.Visible = true;
                btn_approve1.Visible = true;
                btn_block.Visible = true;
                btn_block1.Visible = true;
                btn_delete.Visible = true;
                btn_delete1.Visible = true;
                datetails.Visible = true;
                lbl_count.Text = "Total Search Count" + " : " + obj_post_Post.GetSearchData.Tables[0].Rows.Count.ToString();
                _PageDataSource.DataSource = obj_post_Post.GetSearchData.Tables[0].DefaultView;
                _PageDataSource.AllowPaging = true;
                _PageDataSource.PageSize = gd_job_details_list.PageSize;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                ViewState["TotalPages"] = _PageDataSource.PageCount;

                this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
                this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
                this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
                gd_job_details_list.DataSource = _PageDataSource;
                gd_job_details_list.DataBind();
                gd_job_details_list.Visible = true;
                doPaging();
                if (_PageDataSource.PageCount == 1)
                {
                    dlPaging.Visible = false;
                }
            }
            else
            {
                btn_approve.Visible = false;
                btn_approve1.Visible = false;
                btn_block.Visible = false;
                btn_block1.Visible = false;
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
    private void BindgridTech()
    {
        try
        {
            string tech_panal_Id = Session["Id"].ToString();
            DataSet Ds_technical_panal = objJob.GetJobPostData(tech_panal_Id);
            if (Ds_technical_panal.Tables.Count> 0)
            {
                if (Ds_technical_panal.Tables[0].Rows.Count > 0)
                {
                    btn_approve.Visible = false;
                    btn_approve1.Visible = false;
                    btn_block.Visible = false;
                    btn_block1.Visible = false;
                    btn_delete.Visible = false;
                    btn_delete1.Visible = false;
                    btn_search.Visible = false;
                    txt_search.Visible = false;



                    lbl_count.Text = "Total Search Count" + " : " + Ds_technical_panal.Tables[0].Rows.Count.ToString();
                    _PageDataSource.DataSource = Ds_technical_panal.Tables[0].DefaultView;
                    _PageDataSource.AllowPaging = true;
                    _PageDataSource.PageSize = gd_job_details_list.PageSize;
                    _PageDataSource.CurrentPageIndex = CurrentPage;
                    _PageDataSource.CurrentPageIndex = CurrentPage;
                    ViewState["TotalPages"] = _PageDataSource.PageCount;

                    this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
                    this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
                    this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
                    this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
                    this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
                    gd_job_details_list.DataSource = _PageDataSource;
                    gd_job_details_list.DataBind();
                    gd_job_details_list.Visible = true;
                    doPaging();
                    if (_PageDataSource.PageCount == 1)
                    {
                        dlPaging.Visible = false;
                    }
                }
                else
                {
                    btn_approve.Visible = false;
                    btn_approve1.Visible = false;
                    btn_block.Visible = false;
                    btn_block1.Visible = false;
                    btn_delete.Visible = false;
                    btn_delete1.Visible = false;
                    datetails.Visible = false;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = "No Record(s) Found.";
                    lblMessage.Visible = true;
                }
            }
            else
            {
                btn_approve.Visible = false;
                btn_approve1.Visible = false;
                btn_block.Visible = false;
                btn_block1.Visible = false;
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
}