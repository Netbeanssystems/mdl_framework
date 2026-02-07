using System;
using System.Data;
using System.Web.UI;
using Com.MDL.Services;
using System.IO;
using System.Web;
using ServiceProvider;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Drawing;
using Microsoft.Security.Application;
public partial class EmployeePortal_Control_NoticeBoard_List : EmployeePortalAdminSession
{
    jobportal objdal = new jobportal();

    IEmployee_AdminLogin objEmp = new Employee_Admin();
    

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

    #region Paging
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
    #endregion

    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");

        #region check sql injection
        if (Check_SQL_Injection() == false)
        {
            Response.Redirect("../Error.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }
        #endregion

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
    #endregion

    #region BindGrid
    private void Bindgrid()
    {
        try
        {
            //DataSet ds = objAdmin.GetUploadNotice();
            DataSet ds = objEmp.GetNoticeBoardDetails(WhereClause());
            if (ds.Tables[0].Rows.Count > 0)
            {
               
                btn_delete.Visible = true;
                //btn_delete1.Visible = true;
                lbl_count.Text = "Total Search Count" + " : " + ds.Tables[0].Rows.Count.ToString();
                _PageDataSource.DataSource = ds.Tables[0].DefaultView;
                _PageDataSource.AllowPaging = true;
                _PageDataSource.PageSize = gv_Technical_panal_List.PageSize;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                ViewState["TotalPages"] = _PageDataSource.PageCount;

                this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
                this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
                this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
                gv_Technical_panal_List.DataSource = _PageDataSource;
                gv_Technical_panal_List.DataBind();
                gv_Technical_panal_List.Visible = true;
                doPaging();
                
            }
            else
            {
                //this.tblPaging.Visible = false;
                btn_delete.Visible = false;
                btn_delete1.Visible = false;
                gv_Technical_panal_List.DataSource = null;
                gv_Technical_panal_List.DataBind();
                gv_Technical_panal_List.Visible = true;
                lblMessage.Text = "No Records Found";
                lblMessage.Visible = true;
                lblMessage.ForeColor = Color.Maroon;
                tblPagination.Visible = false;
            }
            if (_PageDataSource.PageCount == 1)
            {
                dlPaging.Visible = false;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    #endregion

    #region Paging First Button Click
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
    #endregion

    #region Paging Next Button Click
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
    #endregion

    #region Paging Last Button Click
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
    #endregion

    #region Show Error
    public void showError(string error)
    {
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");

    }
    #endregion

    #region Paging Previous Button Click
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

    #region Paging ItemCommand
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
    #endregion

    #region Paging Item Data Bound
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

    #region CheckBox validation
    private string strCheckBoxId(GridView gv_Technical_panal_List)
    {
        string id = "";
        try
        {
            int Count = gv_Technical_panal_List.Rows.Count;
            int ch = 0;
            foreach (GridViewRow gvrow in gv_Technical_panal_List.Rows)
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
                if (gv_Technical_panal_List.PageIndex != 0)
                {
                    gv_Technical_panal_List.PageIndex = gv_Technical_panal_List.PageIndex - 1;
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

    #region Delete Button Click
    protected void btn_delete_Click(object sender, EventArgs e)
    {
        try
        {
            string ids = strCheckBoxId(gv_Technical_panal_List);
            if (ids != "")
            {
                string Status = "DEL";
                string Success = objEmp.NoticeBoard_Status(ids, Status);
                if (Success == "1")
                {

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
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "confirm('Please select check box to delete record');", true);
            }
            Bindgrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }
    #endregion

    #region Gridview Row Command
    protected void gv_Technical_panal_List_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.Equals("Modify"))
            {
                int Id = Convert.ToInt32(e.CommandArgument.ToString());
                string pagetitle = "Upload Notice Board";
                //Response.Redirect("Notice_Add.aspx?id=" + objdal.Encode(Id.ToString()) + "&title=" + objdal.Encode(pagetitle.ToString()), false);
                Response.Redirect("NoticeBoard_Add.aspx?id=" + objdal.Encode(Id.ToString()) + "&title=" + objdal.Encode(pagetitle.ToString()), false);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    #endregion

    #region Gridview RowDataBound
    protected void gv_Technical_panal_List_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
           
            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
                  || e.Row.RowState == DataControlRowState.Normal
                  || e.Row.RowState == DataControlRowState.Selected))
            {
                Label lblFileName = (Label)e.Row.FindControl("lblFileName");
                HtmlAnchor hrefFile = (HtmlAnchor)e.Row.FindControl("hrefFile");
                
                if (lblFileName.Text != "")
                {
                    string filename = lblFileName.Text;
                    hrefFile.Attributes.Add("data-file", filename);
                    hrefFile.Attributes.Add("data-document", "Noticeboard");
                    hrefFile.Attributes.Add("class", "document");
                    hrefFile.InnerText = lblFileName.Text.ToString();
                    hrefFile.Visible = true;
                }
                else
                {
                    lblFileName.Text = "File Not Uploaded";
                    lblFileName.Visible = true;
                }


            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    #endregion

    #region Search Button click
    protected void btn_search_Click(object sender, EventArgs e)
    {


        try
        {
            //string searchText = txt_search.Text.ToString();

            //if (searchText != "")
            //{
            //    obj_post_Post.JobTitle1 = searchText;

            //    obj_post_Post.Search_JobTitle_by_Name();


            //    Bindgrid_By_JobTitle();


            //}
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }
    #endregion

    #region WhereClause
    public string WhereClause()
    {
        string where = " WHERE ";
        try
        {
            where += "  tbl_Employee_NoticeBoard_File_Details.Del_sts='N' ";
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
        return where;
    }
    #endregion

    #region xssFilter
    public string xssFilter(string str)
    {
        return Encoder.HtmlEncode(str);
    }
    #endregion

    #region Check_SQL_Injection
    private bool Check_SQL_Injection()
    {
        string query_str = Request.QueryString.ToString();
        bool sts = SecureQueryString.IsQueryStringSecure(query_str);
        return sts;
    }
    #endregion
}