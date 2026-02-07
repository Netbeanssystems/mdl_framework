using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;


public partial class control_Search : JobPortalAdminSession
{
    biztbl_job_apply obj_job_apply = new biztbl_job_apply();
    biztbl_email_template obj_email_template = new biztbl_email_template();
    jobportal objdal = new jobportal();
    private const string ASCENDING = " ASC";
    private const string DESCENDING = " DESC";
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
        try
        {
            //Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");
            if (Session["User_id"] == null || Session["Login_cat"] == null)
            {
                Response.Redirect("login.aspx", false);
            }
            
            //New code start
            if (Session["Login_cat"] != null)
            {
                if (!Session["Login_cat"].ToString().Trim().Equals("ADMHR"))
                {
                    Response.Redirect("job_post.aspx", false);
                }
            }
            //New code end


                if (!IsPostBack)
                {
                   
                    panel2.Visible = false;
                }
                else
                {
                   // Response.Redirect("", false);
                }
                            
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    

    
        }

    private void Bindgrid()
    {
        DataTable dt;
        try
        {

            if (ddlsearchby.SelectedValue == "Applicant Name")
            {
                obj_job_apply.Candidate_full_name = txt_search.Text;
                obj_job_apply.Job_apply_id = "";
                obj_job_apply.Com_email = "";
                obj_job_apply.Candidate_category = "";
                obj_job_apply.Search_candidate_by_emailid_regno_name();
            }
            if (ddlsearchby.SelectedValue == "Registration Number")
            {
                obj_job_apply.Candidate_full_name = "null";
                obj_job_apply.Job_apply_id = txt_search.Text;
                obj_job_apply.Com_email = "";
                obj_job_apply.Candidate_category = "";
                obj_job_apply.Search_candidate_by_emailid_regno_name();
            } 
            if (ddlsearchby.SelectedValue == "Email-Id")
            {
                obj_job_apply.Candidate_full_name = "null";
                obj_job_apply.Job_apply_id = "";
                obj_job_apply.Com_email = txt_search.Text;
                obj_job_apply.Candidate_category = "";
                obj_job_apply.Search_candidate_by_emailid_regno_name();
            }
            if (ddlsearchby.SelectedValue == "Candidate Category")
            {
                obj_job_apply.Candidate_full_name = "null";
                obj_job_apply.Job_apply_id = "";
                obj_job_apply.Com_email = "";
                obj_job_apply.Candidate_category = txt_search.Text;
                obj_job_apply.Search_candidate_by_emailid_regno_name();
            }
            if (obj_job_apply.Dstbl_job_apply.Tables[0].Rows.Count > 0)
            {
                
                dt = obj_job_apply.Dstbl_job_apply.Tables[0];
                _PageDataSource.DataSource = dt.DefaultView;
                _PageDataSource.AllowPaging = true;
                _PageDataSource.PageSize = gd_search_list.PageSize;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                ViewState["TotalPages"] = _PageDataSource.PageCount;
                this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
                this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
                this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
                gd_search_list.DataSource = _PageDataSource;
                gd_search_list.DataBind();
                gd_search_list.Visible = true;
                panel2.Visible = true;
                doPaging();
                if (_PageDataSource.PageCount == 1)
                {
                    dlPaging.Visible = false;
                }
                lblMessage.Visible = false;
                Get_Candidate_reapplying();
            }
            else
            {
                panel2.Visible = false;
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
    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            Get_email_template();
            Bindgrid();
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

    public SortDirection GridViewSortDirection
    {
        get
        {
            if (ViewState["sortDirection"] == null)
                ViewState["sortDirection"] = SortDirection.Ascending;

            return (SortDirection)ViewState["sortDirection"];
        }
        set { ViewState["sortDirection"] = value; }
    }

    private void SortGridView(string sortExpression, string direction)
    {
        try
        {
            DataView dv = new DataView();
            if (ddlsearchby.SelectedValue == "Applicant Name")
            {
                obj_job_apply.Candidate_full_name = txt_search.Text;
                obj_job_apply.Job_apply_id = "";
                obj_job_apply.Com_email = "";
                obj_job_apply.Search_candidate_by_emailid_regno_name();
            }
            if (ddlsearchby.SelectedValue == "Registration Number")
            {
                obj_job_apply.Candidate_full_name = "null";
                obj_job_apply.Job_apply_id = txt_search.Text;
                obj_job_apply.Com_email = "";
                obj_job_apply.Search_candidate_by_emailid_regno_name();
            }
            if (ddlsearchby.SelectedValue == "Email-Id")
            {
                obj_job_apply.Candidate_full_name = "null";
                obj_job_apply.Job_apply_id = "";
                obj_job_apply.Com_email = txt_search.Text;
                obj_job_apply.Search_candidate_by_emailid_regno_name();
            }
            if (obj_job_apply.Dstbl_job_apply.Tables[0].Rows.Count > 0)
            {
                dv = obj_job_apply.Dstbl_job_apply.Tables[0].DefaultView;
                dv.Sort = sortExpression + direction;
                _PageDataSource.DataSource = dv;
                _PageDataSource.AllowPaging = true;
                _PageDataSource.PageSize = gd_search_list.PageSize;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                ViewState["TotalPages"] = _PageDataSource.PageCount;
                this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
                this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
                this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
                gd_search_list.DataSource = _PageDataSource;
                gd_search_list.DataBind();
                gd_search_list.Visible = true;
                panel2.Visible = true;
                doPaging();
                if (_PageDataSource.PageCount == 1)
                {
                    dlPaging.Visible = false;
                }
                lblMessage.Visible = false;
            }
            
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void gd_search_list_Sorting(object sender, GridViewSortEventArgs e)
    {
        try
        {
            string sortExpression = e.SortExpression;
            if (GridViewSortDirection == SortDirection.Ascending)
            {
                GridViewSortDirection = SortDirection.Descending;
                SortGridView(sortExpression, DESCENDING);
            }
            else
            {
                GridViewSortDirection = SortDirection.Ascending;
                SortGridView(sortExpression, ASCENDING);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void gd_search_list_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {

            if (e.CommandName.Equals("View"))
            {
                Get_Candidate_reapplying();
                int id = Convert.ToInt32(e.CommandArgument.ToString());
                Response.Redirect("Application_print.aspx?id=" + objdal.Encode(id.ToString()),"_blank","menubar = 0, scrollbars = 1 ");
                
            }
            if (e.CommandName.Equals("Action"))
            {
                Get_Candidate_reapplying();
                hf_id.Value = e.CommandArgument.ToString();
                string id = hf_id.Value.ToString();
                Response.Redirect("reject_remark.aspx?id=" + objdal.Encode(id.ToString()) + " ", "_blank", "menubar = 0, scrollbars = 1, width = 820, height = 360, top = 10");
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void gd_search_list_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                int pagesize;
                pagesize = gd_search_list.PageSize;
                e.Row.Cells[2].Text = ((CurrentPage * pagesize) + e.Row.RowIndex + 1).ToString();
                
                Label lbl_reject_sts = (Label)e.Row.FindControl("lbl_reject_sts");
                ImageButton ImageButton1 = (ImageButton)e.Row.FindControl("ImageButton1");
                if (lbl_reject_sts.Text == "Y")
                {
                    e.Row.BackColor = System.Drawing.Color.FromName("#EFDAEB");
                    ImageButton1.ImageUrl = "../images/icon_active.png";
                    ImageButton1.ToolTip = "Click to Accept";
                }
                else
                {
                    ImageButton1.ToolTip = "Click to Reject";
                }
                Label lbl_validate = (Label)e.Row.FindControl("lbl_Validate");
                if (lbl_validate.Text.ToString() == "N")
                {
                    lbl_validate.Text = "NO";
                    lbl_validate.CssClass = "Block";
                }
                if (lbl_validate.Text.ToString() == "Y")
                {
                    lbl_validate.Text = "YES";
                    lbl_validate.CssClass = "Approve";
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
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");

    }
   
    protected void btn_pdf_Click(object sender, EventArgs e)
    {
        string ids = strCheckBoxId(gd_search_list);
        if (ids != "")
        {
            Response.Redirect("Application_print_pdf.aspx?id=" + ids);

            Bindgrid();
        }

        if (ids == "")
        {
            Get_Candidate_reapplying();
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('Please select atleast one record');", true);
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
    protected void btn_email_template_Click(object sender, EventArgs e)
    {
        string template_id = "";
        string to = "";
        string subject = "";
        string strbody1 = "";
        string strcc = ConfigurationManager.AppSettings["cc"].ToString();
        string strfrm = "";
        string ids = strCheckBoxId(gd_search_list);
        template_id = ddl_email_template.SelectedValue;
        obj_email_template.Id = template_id;
        obj_email_template.Searchtbl_email_templateByID();
        if (!string.IsNullOrEmpty(obj_email_template.Dstbl_email_template.Tables[0].Rows[0]["EMAIL_SUBJECT"].ToString()))
        {
            subject = obj_email_template.Dstbl_email_template.Tables[0].Rows[0]["EMAIL_SUBJECT"].ToString();
        }
        if (!string.IsNullOrEmpty(obj_email_template.Dstbl_email_template.Tables[0].Rows[0]["EMAIL_BODY"].ToString()))
        {
            strbody1 = obj_email_template.Dstbl_email_template.Tables[0].Rows[0]["EMAIL_BODY"].ToString();
        }

        strfrm = ConfigurationManager.AppSettings["from"].ToString();
        if (ids != "")
        {
            String[] id = ids.Split(',');
            foreach (string s in id)
            {
                string candidate_name = "";
                string strbody = "";
                string strjobtitle = "";
                string stradvtno = "";
                obj_job_apply.Id = s;
                obj_job_apply.Searchtbl_job_applyByID();
                if (!string.IsNullOrEmpty(obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Job_title"].ToString()))
                {
                    strjobtitle = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Job_title"].ToString();
                }
                if (!string.IsNullOrEmpty(obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Job_apply_id"].ToString()))
                {
                    stradvtno = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Job_apply_id"].ToString();
                }
                if (!string.IsNullOrEmpty(obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["CANDIDATE_FULL_NAME"].ToString()))
                {
                    candidate_name = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["CANDIDATE_FULL_NAME"].ToString();
                }
                if (!string.IsNullOrEmpty(obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["COM_EMAIL"].ToString()))
                {
                    to = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["COM_EMAIL"].ToString().Trim();
                }
                if (!string.IsNullOrEmpty(obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Com_alternate_email"].ToString()))
                {
                    strcc = strcc +";" +obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Com_alternate_email"].ToString().Trim();
                }

                subject = subject + " with reference to Registration no. " + stradvtno + " applied for " + strjobtitle + " post.";
                strcc = strcc.Trim(';');
                strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td align='left' valign='top'>";
                strbody += "<div align='justify'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
                strbody += "<br/><br/>Dear " + candidate_name + ",<br/><br/>";
                strbody += strbody1;
                strbody += "<br/><br/><br/>Thanks & Regards,<br/><br/>MAZAGON DOCK LIMITED. <br/></div></td></tr></table>";
                //objdal.MailSend(to, strfrm, strbody, subject, strcc);
                objdal.sendMail(to, strfrm, strbody, subject, strcc);

            }
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('Mail Sent Successfully');", true);
            this.Bindgrid();
            Get_email_template();
        }

        if (ids == "")
        {
            Get_Candidate_reapplying();
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('Please select atleast one record');", true);
        }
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

    private void Get_Candidate_reapplying()
    {
        for (int i = 0; i < gd_search_list.Rows.Count; i++)
        {
            LinkButton lbl_full_name = (LinkButton)gd_search_list.Rows[i].FindControl("lbl_search_name");
            Label lbl_dbo = (Label)gd_search_list.Rows[i].FindControl("lbldob");
            obj_job_apply.Candidate_full_name = lbl_full_name.Text;
            obj_job_apply.Candidate_DOB = lbl_dbo.Text;
            obj_job_apply.Search_tbljobapply_candidate_reapplying();
            if (obj_job_apply.Dstbl_job_apply.Tables[0].Rows.Count > 1)
            {
                gd_search_list.Rows[i].BackColor = Color.FromName("#C69595");
            }
        }
    }

}