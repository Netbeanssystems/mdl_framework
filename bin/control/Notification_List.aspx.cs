using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ServiceProvider;
using System.Data;
using System.Configuration;
using System.Web.UI.HtmlControls;
using DataProvider;
using System.Text;

public partial class control_Notification_List : Session
{
    INotification objnotification = new Notification();
    static Int64 min = 0; static Int64 max = 0;
    string where = "";

    #region Page Load

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (!string.IsNullOrEmpty(SecureQueryString.PrimaryId.ToString()))
            {
                if (Request.QueryString["mode"] != null && Request.QueryString["mode"].ToString() == "archive")
                {
                    hdnfieldArch.Value = "archive";
                    where = bind_Grid_search(hdnfieldArch.Value);
                    BindGrid(1, 100000, where, "archive");
                    btn_Archive_change.Visible = true;
                    btnArchive.Visible = false;
                }
                else
                {
                    hdnfieldArch.Value = "current";
                    where = bind_Grid_search(hdnfieldArch.Value);
                    BindGrid(1, 100000, where, "current");
                    btn_Archive_change.Visible = false;
                    btnArchive.Visible = true;
                }
            }
        }
    }

    #endregion

    #region BindData

    public void BindGrid(Int64 min, Int64 max, string Where, string status)
    {
        try
        {
            DataSet ds = objnotification.GetNotificationList(Where.ToString());
            if (ds.Tables[0].Rows.Count > 0)
            {
                lblCategoryName.Text = ds.Tables[0].Rows[0]["Category_Name"].ToString();
            }
            else
            {
                lblCategoryName.Text = "No record found.";
            }
            pagging.Visible = true;
            if (status == "current")
            {
                _PageDataSource.DataSource = ds.Tables[0].DefaultView;
            }
            else
            {
                _PageDataSource.DataSource = ds.Tables[0].DefaultView;

            }

            _PageDataSource.AllowPaging = true;
            _PageDataSource.PageSize = 10;
            //_PageDataSource.PageSize = Convert.ToInt16(ConfigurationManager.AppSettings["pagesize"].ToString());
            _PageDataSource.CurrentPageIndex = CurrentPage;
            ViewState["TotalPages"] = _PageDataSource.PageCount;
            this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
            this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
            this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
            this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
            gvProgramtitleList.DataSource = _PageDataSource;
            gvProgramtitleList.DataBind();

            gvProgramtitleList.Visible = true;
            doPaging();
            fieldset_gddetails.Visible = true;
            if (_PageDataSource.PageCount == 1)
            {
                pagging.Visible = false;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #endregion

    #region gridview events
    protected void gvProgramtitleList_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                ((CheckBox)e.Row.FindControl("allchk")).Attributes.Add("onclick", "javascript:SelectAll('" + ((CheckBox)e.Row.FindControl("allchk")).ClientID + "')");
            }

            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
                || e.Row.RowState == DataControlRowState.Normal
                || e.Row.RowState == DataControlRowState.Selected))
            {



            }
        }
        catch (Exception ex)
        {

        }
    }
    #endregion

    protected void btnEdit_Click(object sender, EventArgs e)
    {
        int id = Convert.ToInt32(((Button)sender).CommandArgument.ToString());
        Response.Redirect("AddNotification.aspx?pkid=" + SecureQueryString.Encode(id.ToString()));
    }

    #region Search

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        where = bind_Grid_search(hdnfieldArch.Value);
        BindGrid(1, 100000, where, hdnfieldArch.Value);
    }

    public string bind_Grid_search(string status)
    {
        where = " ";
        try
        {
            if (status == "current")
            {
                if (!string.IsNullOrEmpty(txtTenderNo.Text.Trim()))
                {
                    where += "tbl_Notifications.Tender_No like '%" + txtTenderNo.Text.ToString().Trim() + "%' and ";
                }

                #region From & To Date

                if (!string.IsNullOrEmpty(txtTenderFrom.Text) && string.IsNullOrEmpty(txtTenderTo.Text))
                {
                    where += " convert(datetime,convert(varchar(50),tbl_Notifications.Tender_Date,103),103)=convert(datetime,convert(varchar(50),'" + txtTenderFrom.Text.ToString() + "',103),103) and ";
                }
                if (string.IsNullOrEmpty(txtTenderFrom.Text) && !string.IsNullOrEmpty(txtTenderTo.Text))
                {
                    where += " convert(datetime,convert(varchar(50),tbl_Notifications.Tender_Date,103),103)=convert(datetime,convert(varchar(50),'" + txtTenderTo.Text.ToString() + "',103),103) and ";
                }
                if (!string.IsNullOrEmpty(txtTenderFrom.Text) && !string.IsNullOrEmpty(txtTenderTo.Text))
                {
                    where += " convert(datetime,convert(varchar(50),tbl_Notifications.Tender_Date,103),103)>= convert(datetime,convert(varchar(50),'" + txtTenderFrom.Text.ToString() + "',103),103) and convert(datetime,convert(varchar(50),tbl_Notifications.Tender_Date,103),103)<= convert(datetime,convert(varchar(50),'" + txtTenderTo.Text.ToString() + "',103),103) and ";
                }

                #endregion

                where += " tbl_Notifications.Del_Sts='N' and tbl_Notifications.Category_id=" + SecureQueryString.PrimaryId.ToString() + " and  Tender_Date >= DATEADD(mm,-12,GETDATE()) ";
            }
            else
            {
                if (!string.IsNullOrEmpty(txtTenderNo.Text.Trim()))
                {
                    where += "tbl_Notifications.Tender_No like '%" + txtTenderNo.Text.ToString().Trim() + "%' and ";
                }

                #region From & To Date

                if (!string.IsNullOrEmpty(txtTenderFrom.Text) && string.IsNullOrEmpty(txtTenderTo.Text))
                {
                    where += " convert(datetime,convert(varchar(50),tbl_Notifications.Tender_Date,103),103)=convert(datetime,convert(varchar(50),'" + txtTenderFrom.Text.ToString() + "',103),103) and ";
                }
                if (string.IsNullOrEmpty(txtTenderFrom.Text) && !string.IsNullOrEmpty(txtTenderTo.Text))
                {
                    where += " convert(datetime,convert(varchar(50),tbl_Notifications.Tender_Date,103),103)=convert(datetime,convert(varchar(50),'" + txtTenderTo.Text.ToString() + "',103),103) and ";
                }
                if (!string.IsNullOrEmpty(txtTenderFrom.Text) && !string.IsNullOrEmpty(txtTenderTo.Text))
                {
                    where += " convert(datetime,convert(varchar(50),tbl_Notifications.Tender_Date,103),103)>= convert(datetime,convert(varchar(50),'" + txtTenderFrom.Text.ToString() + "',103),103) and convert(datetime,convert(varchar(50),tbl_Notifications.Tender_Date,103),103)<= convert(datetime,convert(varchar(50),'" + txtTenderTo.Text.ToString() + "',103),103) and ";
                }

                #endregion

                where += " tbl_Notifications.Del_Sts='N' and tbl_Notifications.Category_id=" + SecureQueryString.PrimaryId.ToString() + " and  Tender_Date <= DATEADD(mm,-6,GETDATE()) ";
            }
            //where += " Training_Program_Status='APP' and Training_Program_Delete_Status='N' and convert(datetime,convert(varchar(20),Training_Program_End_Date,101),101) >= convert(datetime,convert(varchar(20),getdate(),101),101) and ";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return where;
    }

    public void showError(string error)
    {
        //Response.Write(error.ToString());
        DAL.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    public void ClearControl()
    {
        //ddl_Type.SelectedValue = "0";
        //ddl_Type.SelectedValue = "0";
        //txt_search.Text = "";
    }

    #endregion

    #region Grid Paging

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
        }
    }


    protected void lbtnLast_Click(object sender, EventArgs e)
    {
        try
        {
            CurrentPage = (Convert.ToInt32(ViewState["TotalPages"]) - 1);
            where = bind_Grid_search(hdnfieldArch.Value);
            BindGrid(1, 100000, where, hdnfieldArch.Value);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void lbtnNext_Click(object sender, EventArgs e)
    {
        try
        {
            //CurrentPage += 1;
            CurrentPage += 1;//
            where = bind_Grid_search(hdnfieldArch.Value);
            BindGrid(1, 100000, where, hdnfieldArch.Value);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void lbtnPrevious_Click(object sender, EventArgs e)
    {
        try
        {
            CurrentPage -= 1;
            where = bind_Grid_search(hdnfieldArch.Value);
            BindGrid(1, 100000, where, hdnfieldArch.Value);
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
            where = bind_Grid_search(hdnfieldArch.Value);
            BindGrid(1, 100000, where, hdnfieldArch.Value);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btnArchive_Click(object sender, EventArgs e)
    {
        CurrentPage = 0;//
        hdnfieldArch.Value = "archive";
        where = bind_Grid_search(hdnfieldArch.Value);
        this.BindGrid(1, 100000, where, "archive");
        //this.BindGrid("archive");
        btn_Archive_change.Visible = true;
        btnArchive.Visible = false;

    }
    protected void btn_Archive_change_Click(object sender, EventArgs e)
    {
        CurrentPage = 0;//
        hdnfieldArch.Value = "current";
        where = bind_Grid_search(hdnfieldArch.Value);
        this.BindGrid(1, 100000, where, "current");
        // this.Binddata("current");
        btn_Archive_change.Visible = false;
        btnArchive.Visible = true;
    }


    protected void dlPaging_ItemCommand(object source, DataListCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.Equals("Paging"))
            {
                CurrentPage = Convert.ToInt16(e.CommandArgument.ToString());
                where = bind_Grid_search(hdnfieldArch.Value);
                BindGrid(1, 100000, where, hdnfieldArch.Value);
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
                lnkbtnPage.CssClass = "pagging active";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #endregion

    #region strCheckBoxId
    private string strCheckBoxId(GridView dgName)
    {
        string id = "";
        try
        {
            int Count = dgName.Rows.Count;
            int ch = 0;
            foreach (GridViewRow dg in dgName.Rows)
            {
                CheckBox chk = (CheckBox)dg.FindControl("selectchk");
                if (chk.Checked)
                {
                    ch++;
                    if (id.Equals(""))
                    {
                        Label lbl_id = (Label)dg.FindControl("lblTender_id");
                        string p_id = lbl_id.Text;
                        id = "" + p_id + "";
                    }
                    else
                    {
                        Label lbl_id = (Label)dg.FindControl("lblTender_id");
                        string p_id = lbl_id.Text;
                        id = id + "," + p_id + "";
                    }
                }
            }

            return id;
        }
        catch (Exception ex)
        {
            return id;
        }
    }
    #endregion

    protected void btnApprove_Click(object sender, EventArgs e)
    {
        try
        {            
            string strId = strCheckBoxId(gvProgramtitleList);
            if (!string.IsNullOrEmpty(strId.ToString()))
            {
                string Status = "APP";
                string Tender_id = strId.TrimEnd(',').ToString();

                string str = objnotification.UpdateNotificationStatusByTender_ID(Status.ToString(), strId.ToString());

                if (str == "1")
                {
                    success.Visible = true;
                    lbl_success.Text = "Records Approved Successfully";
                }
                else
                {
                    error.Visible = true;
                    lbl_error.Text = "Records can not be Approved";
                }
                where = bind_Grid_search(hdnfieldArch.Value);
                BindGrid(1, 100000, where, hdnfieldArch.Value);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('Please select at least one checkbox');", true);
                return;
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btnBlock_Click(object sender, EventArgs e)
    {
        try
        {
            string strId = strCheckBoxId(gvProgramtitleList);
            if (!string.IsNullOrEmpty(strId.ToString()))
            {
                string Status = "BLK";
                string Tender_id = strId.TrimEnd(',').ToString();

                string str = objnotification.UpdateNotificationStatusByTender_ID(Status.ToString(), strId.ToString());

                if (str == "1")
                {
                    success.Visible = true;
                    lbl_success.Text = "Records Block Successfully";
                }
                else
                {
                    error.Visible = true;
                    lbl_error.Text = "Records can not be Block";
                }
                where = bind_Grid_search(hdnfieldArch.Value);
                BindGrid(1, 100000, where, hdnfieldArch.Value);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('Please select at least one checkbox');", true);
                return;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btnDelete_Click(object sender, EventArgs e)
    {
        try
        {
            string strId = strCheckBoxId(gvProgramtitleList);
            if (!string.IsNullOrEmpty(strId.ToString()))
            {
                string Tender_id = strId.TrimEnd(',').ToString();

                string str = objnotification.DeleteNotificationByTender_ID(Tender_id.ToString());

                if (str == "1")
                {
                    success.Visible = true;
                    lbl_success.Text = "Records Deleted Successfully";
                }
                else
                {
                    error.Visible = true;
                    lbl_error.Text = "Records can not be Deleted";
                }
                where = bind_Grid_search(hdnfieldArch.Value);
                BindGrid(1, 100000, where, hdnfieldArch.Value);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('Please select at least one checkbox');", true);
                return;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }


}