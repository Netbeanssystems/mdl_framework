using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using System.Web.UI.HtmlControls;
using System.Web;

public partial class MDLJobPortal2016_control_CandidateList : JobPortalAdminSession
{
    jobportal objdal = new jobportal();

    Job_Admin objAdmin = new Job_Admin();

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

        #region check sql injection
        string pageurl = HttpContext.Current.Request.Url.AbsoluteUri;
        bool pageurlsts = SecureQueryString.IsQueryStringSecure(pageurl);
        //if (pageurlsts == false)
        //{
        //    HttpContext.Current.Response.Redirect("~/Error.aspx", false);
        //    return;
        //}
        //if (Request.QueryString != null)
        //{
        //    bool sts = SecureQueryString.IsQueryStringSecure(Request.QueryString.ToString());
        //    if (sts == false)
        //    {
        //        HttpContext.Current.Response.Redirect("~/Error.aspx", false);
        //        return;
        //    }
        //}
        #endregion
        string strScript = "";
        try
        {
            if (!IsPostBack)
            {
                if (Session["User_id"] != null)
                {
                    Bindgrid();

                    if (Session["IsExecutive"].ToString().Trim() == "ADMINEXE")
                    {
                        gv_CandidateList.Columns[7].Visible = false; // exe
                    }
                    else if (Session["IsExecutive"].ToString().Trim() == "ADMINNE")
                    {
                        gv_CandidateList.Columns[6].Visible = false; // NE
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
            //DataSet ds = objAdmin.GetAssignJobList();

            bool IsInoutSecure = SecureQueryString.IsQueryStringSecure(txt_search.Text.ToString());
            if (IsInoutSecure == false)
            {
                HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                return;
            }

            DataSet ds = objAdmin.GetCandidateListDetail(WhereClause());
            if (ds.Tables[0].Rows.Count > 0)
            {
                lblMessage.Visible = false;

                //btn_approve.Visible = true;
                //btn_approve1.Visible = true;
                //btn_block.Visible = true;
                //btn_block1.Visible = true;
                //btn_delete.Visible = true;
                //btn_delete1.Visible = true;

                datetails.Visible = true;
                tblpaging.Visible = true;
                lbl_count.Text = "Total Search Count" + " : " + ds.Tables[0].Rows.Count.ToString();
                _PageDataSource.DataSource = ds.Tables[0].DefaultView;
                _PageDataSource.AllowPaging = true;
                _PageDataSource.PageSize = gv_CandidateList.PageSize;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                ViewState["TotalPages"] = _PageDataSource.PageCount;

                this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
                this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
                this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
                gv_CandidateList.DataSource = _PageDataSource;
                gv_CandidateList.DataBind();
                gv_CandidateList.Visible = true;
                doPaging();
                if (_PageDataSource.PageCount == 1)
                {
                    dlPaging.Visible = false;
                }
            }
            else
            {
                gv_CandidateList.DataSource = null;
                gv_CandidateList.DataBind();

                tblpaging.Visible = false;
                //btn_approve.Visible = false;
                btn_approve1.Visible = false;
                //btn_block.Visible = false;
                btn_block1.Visible = false;
                //btn_delete.Visible = false;
                btn_delete1.Visible = false;
                //datetails.Visible = false;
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

    private string strCheckBoxId(GridView gv_CandidateList)
    {
        string id = "";
        try
        {
            int Count = gv_CandidateList.Rows.Count;
            int ch = 0;
            foreach (GridViewRow gvrow in gv_CandidateList.Rows)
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
                if (gv_CandidateList.PageIndex != 0)
                {
                    gv_CandidateList.PageIndex = gv_CandidateList.PageIndex - 1;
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
            string ids = strCheckBoxId(gv_CandidateList);
            if (ids != "")
            {

                //string Success = objAdmin.App_Assign_Job(ids);
                string Success = objAdmin.App_Candidate(ids);
                if (Success == "1")
                {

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
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "confirm('Please Select Check Box For Approve Record');", true);
            }
            Bindgrid();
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
            string ids = strCheckBoxId(gv_CandidateList);
            if (ids != "")
            {
                //string Success = objAdmin.BLK_Assign_Job(ids);
                string Success = objAdmin.Block_Candidate(ids);

                if (Success == "1")
                {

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
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "confirm('Please Select Check Box For Block Record');", true);
            }
            Bindgrid();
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
            string ids = strCheckBoxId(gv_CandidateList);

            if (ids != "")
            {
                //string Success = objAdmin.delete_Assign_Job(ids);
                string Success = objAdmin.Delete_Candidate(ids);
                if (Success == "1")
                {

                    lbl_count.Visible = false;
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Record(s) Deleted Successfully!";
                }
                else
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Records not Deleted.";
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "confirm('Please Select Check Box For Delete Record');", true);
            }
            Bindgrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }

    protected void gv_CandidateList_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            //if (e.CommandName.Equals("Modify"))
            //{
            //    int Id = Convert.ToInt32(e.CommandArgument.ToString());
            //    string pagetitle = "Technical Panal";
            //    Response.Redirect("Assign_Job.aspx?id=" + objdal.Encode(Id.ToString()) + "&title=" + objdal.Encode(pagetitle.ToString()), false);
            //}

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void gv_CandidateList_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblid = (Label)e.Row.FindControl("lblid");
                Label lbl_ExeJobCount = (Label)e.Row.FindControl("lbl_ExeJobCount");
                Label lbl_NEJobCount = (Label)e.Row.FindControl("lbl_NEJobCount");
                Label lbl_NEmsg = (Label)e.Row.FindControl("lbl_NEmsg");
                Label lbl_Exemsg = (Label)e.Row.FindControl("lbl_Exemsg");

                HtmlAnchor hrefViewExeJob = (HtmlAnchor)e.Row.FindControl("hrefViewExeJob");
                HtmlAnchor hrefViewNEJob = (HtmlAnchor)e.Row.FindControl("hrefViewNEJob");

                if (lbl_ExeJobCount.Text!="0")
                {
                    hrefViewExeJob.HRef = "AppliedJob.aspx?reg_id=" + objdal.Encode(lblid.Text.ToString()) + "&IsExe=Y";
                }
                else
                {
                    hrefViewExeJob.Visible = false;
                    lbl_Exemsg.Text = "No Response Yet";
                }

                if (lbl_NEJobCount.Text != "0")
                {
                    hrefViewNEJob.HRef = "AppliedJob.aspx?reg_id=" + objdal.Encode(lblid.Text.ToString()) + "&IsExe=N";
                }
                else
                {
                    hrefViewNEJob.Visible = false;
                    lbl_NEmsg.Text = "No Response Yet";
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
            Response.Redirect("response_details.aspx?id=" + objdal.Encode(id.ToString()) + "&title=" + objdal.Encode(title.ToString()), false);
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
            //DataSet ds = objAdmin.GetCandidateListDetail(WhereClause());
            Bindgrid();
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

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public string WhereClause()
    {
        string where = "where";
        try
        {
            if (ddlSearch.SelectedIndex > 0)
            {
                if (ddlSearch.SelectedValue == "1" && !string.IsNullOrEmpty(txt_search.Text.ToString()))
                {
                    where += " dbo.tbl_user_registration.first_name LIKE ('%" + txt_search.Text.ToString().Trim() + "%') and ";
                }
                else if (ddlSearch.SelectedValue == "2" && !string.IsNullOrEmpty(txt_search.Text.ToString()))
                {
                    where += " dbo.tbl_user_registration.last_name LIKE ('%" + txt_search.Text.ToString().Trim() + "%') and ";
                }
                else if (ddlSearch.SelectedValue == "3" && !string.IsNullOrEmpty(txt_search.Text.ToString()))
                {
                    where += " dbo_mdl.tbl_login_user.Unique_Reg_Id LIKE ('%" + txt_search.Text.ToString().Trim() + "%') and ";
                }
                else if (ddlSearch.SelectedValue == "4" && !string.IsNullOrEmpty(txt_search.Text.ToString()))
                {
                    where += " dbo.tbl_user_registration.primary_email LIKE ('%" + txt_search.Text.ToString().Trim() + "%') and ";
                }
                else if (ddlSearch.SelectedValue == "5" && !string.IsNullOrEmpty(txt_search.Text.ToString().Trim()))
                {
                    where += " dbo.tbl_user_registration.reg_Id in (select reg_Id from dbo_mdl.tbl_Job_Applicants where Job_reg_No = '" + txt_search.Text.ToString().Trim()+"') and ";
                }
                //else if (ddl_SearchIn.SelectedValue == "10")
                //{
                //    where += " tbl_lc_Subjects.Status LIKE 'APP' and ";
                //}
                //else if (ddl_SearchIn.SelectedValue == "11")
                //{
                //    where += " tbl_lc_Subjects.Status LIKE 'BLK' and ";
                //}
                //else if (ddl_SearchIn.SelectedValue == "12" && !string.IsNullOrEmpty(reg_txt_search.Text.ToString()))
                //{
                //    where += " tbl_lc_Subjects.faculty_Name LIKE ('%" + reg_txt_search.Text.ToString() + "%') and ";
                //}
            }
            where += "   dbo.tbl_user_registration.Del_Sts='N'  ";
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
        return where;
    }
}