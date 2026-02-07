using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Com.MDL.Services;
using System.Data;
using System.Drawing;

public partial class control_job_statistics : JobPortalAdminSession
{
    jobportal objdal = new jobportal();
    Job_Admin objAdmin = new Job_Admin();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["User_id"] == null)
            {
                Response.Redirect("login.aspx", false);
            }

            if (!IsPostBack)
            {
                Bindgrid();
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
            string Where = bind_Grid_search();

            DataSet ds = objAdmin.Get_jobstatistics(Where);

            if (ds.Tables[0].Rows.Count > 0)
            {
                Panel1.Visible = true;
                _PageDataSource.DataSource = ds.Tables[0].DefaultView;
                _PageDataSource.AllowPaging = true;
                _PageDataSource.PageSize = gd_job_statistics.PageSize;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                ViewState["TotalPages"] = _PageDataSource.PageCount;
                this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
                this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
                this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
                gd_job_statistics.DataSource = _PageDataSource;
                gd_job_statistics.DataBind();
                gd_job_statistics.Visible = true;
                doPaging();
                if (_PageDataSource.PageCount == 1)
                {
                    dlPaging.Visible = false;
                }
            }
            else
            {
                Panel1.Visible = false;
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
        string where = "";
        try
        {

            if (ddlCategory.SelectedValue.ToString() != "0")
            {
                where += " tbl_post_job.IsExecutive='" + ddlCategory.SelectedValue.ToString() + "' and ";
            }

            #region From & To Date

            if (!string.IsNullOrEmpty(txt_From_date.Text) && string.IsNullOrEmpty(txt_To_date.Text))
            {
                where += " convert(datetime,convert(varchar(50),tbl_post_job.Job_post_date,103),103)=convert(datetime,convert(varchar(50),'" + txt_From_date.Text.ToString() + "',103),103) and ";
            }
            if (string.IsNullOrEmpty(txt_From_date.Text) && !string.IsNullOrEmpty(txt_To_date.Text))
            {
                where += " convert(datetime,convert(varchar(50),tbl_post_job.Job_post_date,103),103)=convert(datetime,convert(varchar(50),'" + txt_To_date.Text.ToString() + "',103),103) and ";
            }
            if (!string.IsNullOrEmpty(txt_From_date.Text) && !string.IsNullOrEmpty(txt_To_date.Text))
            {
                where += " convert(datetime,convert(varchar(50),tbl_post_job.Job_post_date,103),103)>= convert(datetime,convert(varchar(50),'" + txt_From_date.Text.ToString() + "',103),103) and convert(datetime,convert(varchar(50),tbl_post_job.Job_post_date,103),103)<= convert(datetime,convert(varchar(50),'" + txt_To_date.Text.ToString() + "',103),103) and ";
            }
            #endregion

            where += " tbl_post_job.Job_del_sts='N' ";

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return where;
    }

    protected void btn_Display_statistics_Click(object sender, EventArgs e)
    {
        try
        {
            Bindgrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
            return;
        }
    }

    protected void lbtn_response_Click(object sender, EventArgs e)
    {
        try
        {
            string id = ((LinkButton)sender).CommandArgument.ToString();
            Response.Redirect("Candidate_details.aspx?id=" + objdal.Encode(id.ToString()) + "&status=0", false);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    protected void lbtn_eligible_candidate_Click(object sender, EventArgs e)
    {
        try
        {
            string id = ((LinkButton)sender).CommandArgument.ToString();
            string mtitle = ((LinkButton)sender).CommandName.ToString();
            Response.Redirect("Candidate_details.aspx?id=" + objdal.Encode(id.ToString()) + "&status=1", false);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    protected void lbtn_rejected_cand_Click(object sender, EventArgs e)
    {
        try
        {
            string id = ((LinkButton)sender).CommandArgument.ToString();
            string mtitle = ((LinkButton)sender).CommandName.ToString();
            Response.Redirect("Candidate_details.aspx?id=" + objdal.Encode(id.ToString()) + "&status=2", false);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    protected void gd_job_statistics_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
                    || e.Row.RowState == DataControlRowState.Normal
                    || e.Row.RowState == DataControlRowState.Selected))
            {
                Label lbl_Job_Category = (Label)e.Row.FindControl("lbl_Job_Category");
                if (lbl_Job_Category.Text.ToString().Trim() == "Y")
                {
                    lbl_Job_Category.Text = "EXECUTIVE";
                }
                else
                {
                    lbl_Job_Category.Text = "NON-EXECUTIVE";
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
            Response.Write(ex.Message);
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
            Bindgrid();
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
            Bindgrid();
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
            Bindgrid();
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
            Bindgrid();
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
                Bindgrid();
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

    #endregion End Pagination
    
}