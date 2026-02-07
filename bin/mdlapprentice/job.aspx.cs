using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;

public partial class job : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    biztbl_post_job obj_post_Post = new biztbl_post_job();
    biztbl_job_apply obj_jobapply = new biztbl_job_apply();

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
            Bindgrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
            return;
        }
    }

    private void Bindgrid()
    {
        try
        {
            obj_post_Post.Searchtbl_post_job_user();
            if (obj_post_Post.Dstbl_post_job.Tables[0].Rows.Count > 0)
            {
                //lbl_count.Text = "Total Search Count" + " : " + obj_post_Post.Dstbl_post_job.Tables[0].Rows.Count.ToString();

                _PageDataSource.DataSource = obj_post_Post.Dstbl_post_job.Tables[0].DefaultView;
                _PageDataSource.AllowPaging = true;
                _PageDataSource.PageSize = gd_viewjob_list.PageSize;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                ViewState["TotalPages"] = _PageDataSource.PageCount;
                
                this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
                this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
                this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
                gd_viewjob_list.DataSource = _PageDataSource;
                gd_viewjob_list.DataBind();
                gd_viewjob_list.Visible = true;
                doPaging();
                if (_PageDataSource.PageCount == 1)
                {
                    dlPaging.Visible = false;
                }
            }
            else
            {
                paging.Visible = false;
                details_job.Visible = false;
                lblMessage.ForeColor = Color.Maroon;
                lblMessage.Text = "No Record(s) Found.";
                lblMessage.Visible = true;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
            return;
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

    public void showError(string error)
    {
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");

    }

    protected void gd_viewjob_list_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.Equals("Apply"))
            {
                //Added new Session Object 'Job_id' in order to save value and pass it to Job_application.aspx
                //Added By Umang Patel in order to resolve issue no.(Q)
                int Job_id = Convert.ToInt32(e.CommandArgument.ToString());

                Session["Job_id"] = objdal.Encode(Job_id.ToString());
                GridViewRow row;
                row = (GridViewRow)((LinkButton)e.CommandSource).Parent.Parent;
               
                Label Advid1 = (Label)gd_viewjob_list.Rows[row.RowIndex].FindControl("Advid");
                Session["Advid"] = Advid1.Text.ToString();
                Label Jobtitle1 = (Label)gd_viewjob_list.Rows[row.RowIndex].FindControl("Jobtitle");
                Session["Jobtitle"] = Jobtitle1.Text.ToString();
                Session["ref_no"] = "";
                Session["isupdate"] = "";
                Session["App_id"] = "";
                Session["Email"] = "";
                Session["Id_status"] = "";
                Session["photo"] = "";
                Session["photo_sign"] = "";
                //Commented below line so that Candidate shouldn't directly land on Job_application.aspx.
                //Added By Umang Patel in order to resolve issue no.(Q)
                //Response.Redirect("job_application.aspx?Job_id=" + objdal.Encode(Job_id.ToString()) + "", false);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    // protected void btn_submit_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        string reg_no = txt_ref_no.Text.ToString();
    //        obj_jobapply.Job_apply_id = reg_no;
    //        obj_jobapply.Searchtbl_job_applyByRefID();
    //        if (obj_jobapply.Dstbl_job_apply.Tables[0].Rows.Count>0)
    //        {
    //            lblMessage.Visible = true;
    //            lblMessage.ForeColor = Color.Maroon;
    //            //lblMessage.Text = "Available";
    //        }
    //        else
    //        {

    //            lblMessage.Visible = true;
    //            lblMessage.ForeColor = Color.Maroon;
    //            lblMessage.Text = "Reference number does not exist. Please try again.";
    //        }

    //    }
    //    catch (Exception ex)
    //    {
    //        showError(ex.ToString());
    //    }
    //}
    protected void gd_viewjob_list_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lbl_file = (Label)e.Row.FindControl("lbl_file_name");
                HtmlAnchor href_file = (HtmlAnchor)e.Row.FindControl("href_file");
                string file = "writereaddata/" + lbl_file.Text.ToString();
                href_file.HRef = file.ToString();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
     
}
