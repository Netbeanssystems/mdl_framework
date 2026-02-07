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

public partial class MDLJobPortal2016_control_Assign_Job_List : JobPortalAdminSession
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


            //DataSet ds = objAdmin.GetAssignJobList();
            DataSet ds = objAdmin.GetAssignJobListDetails(WhereClause());

            if (ds.Tables[0].Rows.Count > 0)
            {
                btn_approve.Visible = true;
                btn_approve1.Visible = true;
                btn_block.Visible = true;
                btn_block1.Visible = true;
                btn_delete.Visible = true;
                btn_delete1.Visible = true;
                datetails.Visible = true;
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

    private string strCheckBoxId(GridView gv_Assign_Job_List)
    {
        string id = "";
        try
        {
            int Count = gv_Assign_Job_List.Rows.Count;
            int ch = 0;
            foreach (GridViewRow gvrow in gv_Assign_Job_List.Rows)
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
                if (gv_Assign_Job_List.PageIndex != 0)
                {
                    gv_Assign_Job_List.PageIndex = gv_Assign_Job_List.PageIndex - 1;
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
            string ids = strCheckBoxId(gv_Assign_Job_List);
            if (ids != "")
            {

                string Success = objAdmin.App_Assign_Job(ids);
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
            string ids = strCheckBoxId(gv_Assign_Job_List);
            if (ids != "")
            {
                string Success = objAdmin.BLK_Assign_Job(ids);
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
            string ids = strCheckBoxId(gv_Assign_Job_List);

            if (ids != "")
            {
                string Success = objAdmin.delete_Assign_Job(ids);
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

    protected void gv_Assign_Job_List_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.Equals("Modify"))
            {
                int Id = Convert.ToInt32(e.CommandArgument.ToString());
               
                Response.Redirect("Assign_Job.aspx?id=" + objdal.Encode(Id.ToString()), false);
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void gv_Assign_Job_List_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblTechPanelId = (Label)e.Row.FindControl("lblTechPanelId");
                DataSet ds = objAdmin.GetJobTitleByTech_panal_Id(lblTechPanelId.Text.ToString());
                ListBox lst_Job_list = (ListBox)e.Row.FindControl("lst_Job_list");
                Label lbl_Job_Titel = (Label)e.Row.FindControl("lbl_Job_Titel");
               
                string Job_Titel = "";

                if (ds.Tables[0].Rows.Count > 0)
                {

                    lst_Job_list.DataSource = ds.Tables[0];
                    lst_Job_list.DataTextField = "Job_title";
                    lst_Job_list.DataValueField = "Id";
                    lst_Job_list.DataBind();

                }

                Label lbl_Job_list = (Label)e.Row.FindControl("lbl_Job_list");

                string[] Job_list = lbl_Job_list.Text.ToString().Split(',');
                for (int i = 0; i < Job_list.Length; i++)
                {
                    lst_Job_list.Items.FindByValue(Job_list[i]).Selected = true;

                }


                string message = "";
                foreach (ListItem item in lst_Job_list.Items)
                {
                    if (item.Selected)
                    {
                        message += item.Text.ToString() + ",";
                    }
                }
                message = message.TrimEnd(',');

                lbl_Job_Titel.Text = message;

                //Job_Titel = lst_Job_list.SelectedItem.Text.ToString();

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
            //if (obj_post_Post.GetSearchData.Tables[0].Rows.Count > 0)
            //{
            //    btn_approve.Visible = true;
            //    btn_approve1.Visible = true;
            //    btn_block.Visible = true;
            //    btn_block1.Visible = true;
            //    btn_delete.Visible = true;
            //    btn_delete1.Visible = true;
            //    datetails.Visible = true;
            //    lbl_count.Text = "Total Search Count" + " : " + obj_post_Post.GetSearchData.Tables[0].Rows.Count.ToString();
            //    _PageDataSource.DataSource = obj_post_Post.GetSearchData.Tables[0].DefaultView;
            //    _PageDataSource.AllowPaging = true;
            //    _PageDataSource.PageSize = gv_Technical_panal_List.PageSize;
            //    _PageDataSource.CurrentPageIndex = CurrentPage;
            //    _PageDataSource.CurrentPageIndex = CurrentPage;
            //    ViewState["TotalPages"] = _PageDataSource.PageCount;

            //    this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
            //    this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
            //    this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
            //    this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
            //    this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
            //    gv_Technical_panal_List.DataSource = _PageDataSource;
            //    gv_Technical_panal_List.DataBind();
            //    gv_Technical_panal_List.Visible = true;
            //    doPaging();
            //    if (_PageDataSource.PageCount == 1)
            //    {
            //        dlPaging.Visible = false;
            //    }
            //}
            //else
            //{
            //    btn_approve.Visible = false;
            //    btn_approve1.Visible = false;
            //    btn_block.Visible = false;
            //    btn_block1.Visible = false;
            //    btn_delete.Visible = false;
            //    btn_delete1.Visible = false;
            //    datetails.Visible = false;
            //    lblMessage.ForeColor = Color.Maroon;
            //    lblMessage.Text = "No Record(s) Found.";
            //    lblMessage.Visible = true;
            //}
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
            if (!string.IsNullOrEmpty(txt_search.Text) )
            {
                where += " dbo_mdl.tbl_mst_login.Employee_name LIKE ('%" + txt_search.Text.ToString().Trim() + "%') and ";
            }
          
            where += " dbo_mdl.tbl_Assigned_Jobs.del_sts = 'N' AND Login_sts='APP' and Login_del_sts='N'";
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
        return where;
    }


}