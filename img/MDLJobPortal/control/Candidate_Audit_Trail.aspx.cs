using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using ServiceProvider;
using System.Web;

public partial class control_Candidate_Audit_Trail : JobPortalAdminSession
{
    jobportal objdal = new jobportal();
    biztbl_Candidate_Audit_Trail obj_canaudit = new biztbl_Candidate_Audit_Trail();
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

        if (Session["User_id"] == null || Session["Login_cat"] == null)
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
                    Bindgrid();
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
            bool IsInoutSecure = SecureQueryString.IsQueryStringSecure(txt_search.Text.ToString());
            if (IsInoutSecure == false)
            {
                HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                return;
            }


            DataSet ds = objJob.Searchtbl_Candidate_Audit_Trail_Detail(WhereClasue());

            //obj_canaudit.Searchtbl_Candidate_Audit_Trail_loadgrid();
            if (ds.Tables[0].Rows.Count > 0)
            {
                datetails.Visible = true;
                lbl_count.Text = "Total Search Count" + " : " + ds.Tables[0].Rows.Count.ToString();
                _PageDataSource.DataSource = ds.Tables[0].DefaultView;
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
                lblMessage.Visible = false;
            }
            else
            {
                lbtnFirst.Visible = false;
                lbtnPrevious.Visible = false;
                lbtnNext.Visible = false;
                lbtnLast.Visible = false;
                dlPaging.Visible = false;
                gd_job_details_list.DataSource = null;
                gd_job_details_list.DataBind();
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
    public void showError(string error)
    {
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");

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

    protected void gd_job_details_list_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        //try
        //{
        //    if (e.CommandName.Equals("Delete1"))
        //    {
        //        int id = Convert.ToInt32(e.CommandArgument.ToString());
        //        obj_jobaudit.Id = id;
        //        obj_jobaudit.Updatetbl_tbl_job_apply_duplicate_deleteById();
        //        Bindgrid();
        //    }

        //    if (e.CommandName.Equals("View"))
        //    {
        //        int id = Convert.ToInt32(e.CommandArgument.ToString());
        //        Response.Redirect("Application_print.aspx?id=" + objdal.Encode(id.ToString()), "_blank", "menubar = 0, scrollbars = 1 ");
        //        this.Bindgrid();
        //    }
        //}
        //catch (Exception ex)
        //{
        //    showError(ex.ToString());
        //}
    }

    protected void gd_job_details_list_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //try
        //{
        //    if (e.Row.RowType == DataControlRowType.DataRow)
        //    {
        //        int pagesize;
        //        pagesize = gd_job_details_list.PageSize;
        //        e.Row.Cells[1].Text = ((CurrentPage * pagesize) + e.Row.RowIndex + 1).ToString();
        //        Label lblid = (Label)e.Row.FindControl("lblid");
        //        string id = lblid.Text;
        //        Label lbl_status = (Label)e.Row.FindControl("lbl_status");
        //        if (lbl_status.Text == "BLK")
        //        {
        //            lbl_status.CssClass = "Block";
        //        }
        //        if (lbl_status.Text == "APP")
        //        {
        //            lbl_status.CssClass = "Approve";
        //        }
        //    }
        //}
        //catch (Exception ex)
        //{
        //    showError(ex.ToString());
        //}
    }


    protected void btn_search_Click(object sender, EventArgs e)
    {
        try
        {
            Bindgrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private string WhereClasue()
    {
        string Where = " Where dbo_mdl.tbl_Job_Applicants.Del_Sts='N' ";
        try
        {

            if (ddlsearchbyShortlist_Reject.SelectedValue.ToString() != "0")
            {
                Where += " and tbl_Candidate_Audit_Trail.action='" + ddlsearchbyShortlist_Reject.SelectedItem.Text.ToString() + "' ";
            }
            if (ddlSearch.SelectedValue.ToString() != "0")
            {
                if (ddlSearch.SelectedValue.ToString() == "1")
                {
                    Where += " and dbo_mdl.tbl_post_job.Job_title LIKE ('%" + txt_search.Text.ToString().Trim() + "%') ";
                }
                else if (ddlSearch.SelectedValue.ToString() == "2")
                {
                    Where += " and tbl_Candidate_Audit_Trail.can_id LIKE ('%" + txt_search.Text.ToString().Trim() + "%') ";
                }
                else if (ddlSearch.SelectedValue.ToString() == "3")
                {
                    Where += " and tbl_user_registration.first_name LIKE ('%" + txt_search.Text.ToString().Trim() + "%')  ";
                }
                else if (ddlSearch.SelectedValue.ToString() == "4")
                {
                    Where += " and tbl_user_registration.last_name LIKE ('%" + txt_search.Text.ToString().Trim() + "%')   ";
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return Where;
    }

}
