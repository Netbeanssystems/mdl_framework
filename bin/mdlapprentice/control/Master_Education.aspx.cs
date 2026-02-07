using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using ServiceProvider;
using System.Web;
using Microsoft.Security.Application;

public partial class MDLApprentice_control_Master_Education : ApprenticePortalAdminSession
{

    #region Object Initialization

    jobportal objdal = new jobportal();
    IApp_AdminMasters objMst = new App_AdminMasters();

    #endregion

    #region Page Load

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");

            if (Session["User_id"] == null)
            {
                Response.Redirect("Login.aspx", false);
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

            if (!IsPostBack)
            {
                GroupName();
                bindgrid();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void GroupName()
    {
        try
        {
            DataSet dsGroup = objMst.App_GetGroupNames();
            if (dsGroup.Tables[0].Rows.Count > 0)
            {
                ddl_GroupName.Items.Add(new ListItem("Select", "0"));
                foreach (DataRow dr in dsGroup.Tables[0].Rows)
                {
                    ddl_GroupName.Items.Add(new ListItem(dr["Group_Name"].ToString(), dr["Group_Id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void bindgrid()
    {
        try
        {
            DataSet dsEdu = objMst.App_SearchEducation();
            if (dsEdu.Tables[0].Rows.Count > 0)
            {
                datetails.Visible = true;
                lbl_count.Text = "Total Search Count" + " : " + dsEdu.Tables[0].Rows.Count.ToString();
                _PageDataSource.DataSource = dsEdu.Tables[0].DefaultView;
                _PageDataSource.AllowPaging = true;
                _PageDataSource.PageSize = gd_Education_list.PageSize;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                ViewState["TotalPages"] = _PageDataSource.PageCount;

                this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
                this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
                this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
                gd_Education_list.DataSource = _PageDataSource;
                gd_Education_list.DataBind();
                gd_Education_list.Visible = true;
                doPaging();
                if (_PageDataSource.PageCount == 1)
                {
                    dlPaging.Visible = false;
                }
            }
            else
            { 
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

    #endregion

    #region Button Click Event

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            bool IsInoutSecure = SecureQueryString.IsQueryStringSecure(txt_Education.Text.ToString());
            if (IsInoutSecure == false)
            {
                HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                return;
            }

            if (Page.IsValid)
            {
                string user = Session["User_id"].ToString();

                object[] InsertData = new object[5];
                InsertData[0] = ddl_GroupName.SelectedValue.ToString();
                InsertData[1] = txt_Education.Text.Trim();
                InsertData[2] = user.ToString();
                InsertData[3] = IpAddress();

                if (btn_submit.Text.Equals("Add"))
                {
                    string msg = objMst.App_AddEducation(InsertData);
                    if (msg == "1")
                    {
                        bindgrid();
                        lblMessage.Visible = true;
                        lblMessage.ForeColor = Color.Green;
                        lblMessage.Text = "Education Added Successfully!";
                    }
                    else if (msg == "2")
                    {
                        bindgrid();
                        lblMessage.Visible = true;
                        lblMessage.ForeColor = Color.Maroon;
                        lblMessage.Text = "Education Name Already Exists";
                    }
                    ddl_GroupName.ClearSelection();
                    txt_Education.Text = "";
                }
                else if (btn_submit.Text.Equals("Update"))
                {
                    InsertData[4] = hf_Edu_id.Value;
                    string msg = objMst.App_UpdateEducation(InsertData);
                    if (msg == "1")
                    {
                        bindgrid();
                        lblMessage.Visible = true;
                        lblMessage.ForeColor = Color.Green;
                        lblMessage.Text = "Education Updated Successfully!";
                    }
                    else if (msg == "2")
                    {
                        bindgrid();
                        lblMessage.Visible = true;
                        lblMessage.ForeColor = Color.Maroon;
                        lblMessage.Text = " Education Name Already Exists";
                    }
                    ddl_GroupName.ClearSelection();
                    txt_Education.Text = "";
                    btn_submit.Text = "Add";
                }

            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #endregion

    #region Gridview Events

    protected void gd_Education_list_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                int pagesize;
                pagesize = gd_Education_list.PageSize;
                e.Row.Cells[2].Text = ((CurrentPage * pagesize) + e.Row.RowIndex + 1).ToString();
                Label lbl_status = (Label)e.Row.FindControl("lbl_status");
                if (lbl_status.Text == "BLK")
                {
                    lbl_status.CssClass = "Block";
                }
                if (lbl_status.Text == "APP")
                {
                    lbl_status.CssClass = "Approve";
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void gd_Education_list_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.Equals("Modify"))
            {
                int Education_id = Convert.ToInt32(e.CommandArgument.ToString());
                GridViewRow row;
                row = (GridViewRow)((LinkButton)e.CommandSource).Parent.Parent;
                Label lbl_GroupId = (Label)gd_Education_list.Rows[row.RowIndex].FindControl("lbl_GroupId");
                ddl_GroupName.ClearSelection();
                ddl_GroupName.Items.FindByValue(lbl_GroupId.Text).Selected = true;
                Label lbl_Education_name = (Label)gd_Education_list.Rows[row.RowIndex].FindControl("lbl_Education_name");
                txt_Education.Text = lbl_Education_name.Text;
                Label lblid = (Label)gd_Education_list.Rows[row.RowIndex].FindControl("lblid");
                hf_Edu_id.Value = lblid.Text;
                bindgrid();
                btn_submit.Text = "Update";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #endregion

    #region Approve/Block/Delete

    private string strCheckBoxId(GridView gd_Education_list)
    {
        string id = "";
        try
        {
            int Count = gd_Education_list.Rows.Count;
            int ch = 0;
            foreach (GridViewRow gvrow in gd_Education_list.Rows)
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
                if (gd_Education_list.PageIndex != 0)
                {
                    gd_Education_list.PageIndex = gd_Education_list.PageIndex - 1;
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
            string ids = strCheckBoxId(gd_Education_list);
            if (ids != "")
            {
                object[] Data = new object[2];
                Data[0] = ids.ToString();
                Data[1] = "APP";
                string Success = objMst.App_updateEducations_AppBlkDelSts_ids(Data);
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
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('Please select atleast one record');", true);
            }
            bindgrid();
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
            string ids = strCheckBoxId(gd_Education_list);
            if (ids != "")
            {
                object[] Data = new object[2];
                Data[0] = ids.ToString();
                Data[1] = "BLK";
                string Success = objMst.App_updateEducations_AppBlkDelSts_ids(Data);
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
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('Please select atleast one record');", true);
            }
            bindgrid();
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
            string ids = strCheckBoxId(gd_Education_list);
            if (ids != "")
            {
                object[] Data = new object[2];
                Data[0] = ids.ToString();
                Data[1] = "DEL";
                string Success = objMst.App_updateEducations_AppBlkDelSts_ids(Data);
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
                    lblMessage.Text = " Records not deleted.";
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('Please select atleast one record');", true);
            }
            bindgrid();
            CurrentPage = CurrentPage - 1;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #endregion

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
            this.bindgrid();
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
            this.bindgrid();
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
            this.bindgrid();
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
            this.bindgrid();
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
                this.bindgrid();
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

    #region Common Functions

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

    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    public string xssFilter(string str)
    {
        return AntiXss.HtmlEncode(str);
    }

    #endregion

}