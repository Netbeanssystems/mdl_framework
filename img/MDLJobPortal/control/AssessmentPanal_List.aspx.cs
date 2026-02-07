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
using System.Web;
using System.Globalization;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Linq;

public partial class MDLJobPortal_control_AssessmentPanal_List : JobPortalAdminSession
{
    jobportal objdal = new jobportal();
    Job_Admin objAdmin = new Job_Admin();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Session["User_id"] != null)
                {
                    Bindgrid();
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
            bool IsInoutSecure = SecureQueryString.IsQueryStringSecure(txt_search.Text.ToString());
            if (IsInoutSecure == false)
            {
                HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                return;
            }
            DataSet ds = objAdmin.Get_Job_Detail_Where_Clause(WhereClause());
            lbl_count.Text = "Total Search Count" + " : " + ds.Tables[0].Rows.Count.ToString();
            _PageDataSource.DataSource = ds.Tables[0].DefaultView;
            _PageDataSource.AllowPaging = true;
            _PageDataSource.PageSize = gv_Assign_Job_List.PageSize;
            _PageDataSource.CurrentPageIndex = CurrentPage;
            _PageDataSource.CurrentPageIndex = CurrentPage;
            ViewState["TotalPages"] = _PageDataSource.PageCount;

            this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
            this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
            this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
            this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
            this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
            gv_Assign_Job_List.DataSource = _PageDataSource;
            gv_Assign_Job_List.DataBind();
            gv_Assign_Job_List.Visible = true;
            doPaging();
            if (_PageDataSource.PageCount == 1)
            {
                dlPaging.Visible = false;
            }
            lblMessage.Visible = false;
            if (ds.Tables[0].Rows.Count > 0)
            {

            }
            else
            {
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

    #region  Pagination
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
    protected void gv_Assign_Job_List_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.Equals("Modify"))
            {
                Response.Redirect("Add_AssessmentPanal.aspx?id=" + objdal.Encode(e.CommandArgument.ToString()), false);
            }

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
            Bindgrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }
    public string WhereClause()
    {
        string where = " where";
        try
        {
            if (!string.IsNullOrEmpty(txt_search.Text))
            {
                where += " dbo_mdl.tbl_post_job.Job_title LIKE ('%" + txt_search.Text.ToString().Trim() + "%') and ";
            }
            where += " dbo_mdl.tbl_post_job.Job_del_sts = 'N' AND dbo_mdl.tbl_post_job.Job_sts='APP' and dbo_mdl.tbl_post_job.AssessmentPanal_Id is not null order by Id desc";
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
        return where;
    }
    public void showError(string error)
    {
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");

    }
}


