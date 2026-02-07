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
using System.IO;

public partial class control_ListJobs : Session
{
    ICareer objCareer = new Career();
    static Int64 min = 0; static Int64 max = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                hdnfieldArch.Value = "Current";
                LoadCareerCategory();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void LoadCareerCategory()
    {
        try
        {
            DataSet ds = objCareer.GetCareerCategory();
            if (ds.Tables[0].Rows.Count > 0)
            {
                ddl_Category.Items.Clear();
                ddl_Category.Items.Add(new ListItem("Select", "0"));
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    ddl_Category.Items.Add(new ListItem(dr["Career_Cat_Name"].ToString(), dr["Career_Cat_id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void ddl_Category_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BindGrid();
            if (hdnfieldArch.Value == "Current")
            {
                btn_Archive_change.Visible = true;
                btnArchive.Visible = false;
            }
            else if (hdnfieldArch.Value == "Archive")
            {
                btn_Archive_change.Visible = false;
                btnArchive.Visible = true;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindGrid()
    {

        string where = "";

        if (hdnfieldArch.Value == "Current")
        {
            btn_Archive_change.Visible = true;
            btnArchive.Visible = false;
            where += " tbl_Career_Jobs.Career_Cat_ID='"+ddl_Category.SelectedValue.ToString()+"' AND tbl_Career_Jobs.Del_Sts='N' ";
            //where += " AND DATEPART(YYYY,CONVERT(DATETIME,tbl_Career_Jobs.Date_of_Posting,103)) >= year(getdate()) ";
            where += " AND tbl_Career_Jobs.Added_on >= DATEADD(mm, -12, GETDATE())  ";
        }
        else if (hdnfieldArch.Value == "Archive")
        {
            btn_Archive_change.Visible = false;
            btnArchive.Visible = true;
            where += " tbl_Career_Jobs.Career_Cat_ID='" + ddl_Category.SelectedValue.ToString() + "' AND tbl_Career_Jobs.Del_Sts='N' ";
            //where += " AND DATEPART(YYYY,CONVERT(DATETIME,tbl_Career_Jobs.Date_of_Posting,103)) < YEAR(GETDATE()) ";
            where += " AND tbl_Career_Jobs.Added_on < DATEADD(mm, -12, GETDATE()) ";
        }

        DataSet ds = objCareer.GetCareerJobDetailsByCareer_Cat_id(where);

        if (ds.Tables.Count > 0)
        {
            if (ds.Tables[0].Rows.Count > 0)
            {
                pagging.Visible = true;
                _PageDataSource.DataSource = ds.Tables[0].DefaultView;
                _PageDataSource.AllowPaging = true;
                _PageDataSource.PageSize = 10;
                //_PageDataSource.PageSize = Convert.ToInt16(ConfigurationManager.AppSettings["pagesize"].ToString());
                _PageDataSource.CurrentPageIndex = CurrentPage;
                ViewState["TotalPages"] = _PageDataSource.PageCount;
                this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
                this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
                gvJobList.DataSource = _PageDataSource;
                gvJobList.DataBind();

                gvJobList.Visible = true;
                doPaging();
                //fieldset_gddetails.Visible = true;
                if (_PageDataSource.PageCount == 1)
                {
                    pagging.Visible = false;
                }

                if (ddl_Category.SelectedValue.ToString() == "2" || ddl_Category.SelectedValue.ToString() == "3")
                {
                    gvJobList.Columns[5].Visible = false;
                    gvJobList.Columns[6].Visible = false;
                }
                btnApprove.Visible = true;
                btnBlock.Visible = true;
                btnDelete.Visible = true;
            }
            else
            {
                btnApprove.Visible = false;
                btnBlock.Visible = false;
                btnDelete.Visible = false;
                gvJobList.DataBind();
            }
        }
        else
        {

        }
    }

    #region gridview events
    protected void gvJobList_RowDataBound(object sender, GridViewRowEventArgs e)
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
                HtmlAnchor hrefFile = (HtmlAnchor)e.Row.FindControl("hrefFile");
                LinkButton lnkbtnLink = (LinkButton)e.Row.FindControl("lnkbtnLink");
                Label lbllink = (Label)e.Row.FindControl("lbllink");

                if (!string.IsNullOrEmpty(lnkbtnLink.Text))
                {
                    hrefFile.HRef = "../writereaddata/career/" + lnkbtnLink.Text;
                }
                else
                {
                    hrefFile.HRef = lbllink.Text;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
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
            BindGrid();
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
            CurrentPage += 1;
            BindGrid();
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
            BindGrid();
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
            CurrentPage = 0;
            BindGrid();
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
                BindGrid();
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
                        Label lbl_id = (Label)dg.FindControl("lblCareer_Job_ID");
                        string p_id = lbl_id.Text;
                        id = "" + p_id + "";
                    }
                    else
                    {
                        Label lbl_id = (Label)dg.FindControl("lblCareer_Job_ID");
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

    protected void lnkEdit_Click(object sender, EventArgs e)
    {
        try
        {
            int Career_Job_ID = Convert.ToInt32(((LinkButton)sender).CommandArgument.ToString());
            Response.Redirect("AddJobs.aspx?pkid=" + SecureQueryString.Encode(Career_Job_ID.ToString()), false);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void lnkDelete_Click(object sender, EventArgs e)
    {
        try
        {
            int Career_Job_ID = Convert.ToInt32(((LinkButton)sender).CommandArgument.ToString());
            string str = objCareer.DeleteCareerJobRecords(Career_Job_ID.ToString());
            if (str == "1")
            {
                divSuccess.Visible = true;
                divSuccess.InnerText = "Job detail Deleted successfully.";
            }
            else
            {
                divError.Visible = true;
                divError.InnerText = "Job detail can not be Deleted.";
            }
            BindGrid();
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
            string strId = strCheckBoxId(gvJobList);
            if (!string.IsNullOrEmpty(strId.ToString()))
            {
                string DeleteId = strId.TrimEnd(',').ToString();
                string str = objCareer.DeleteCareerJobRecords(DeleteId.ToString());

                if (str == "1")
                {
                    divSuccess.Visible = true;
                    divSuccess.InnerText = "Job details Deleted successfully.";
                }
                else
                {
                    divError.Visible = true;
                    divError.InnerText = "Job details can not be Deleted.";
                }
                BindGrid();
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

    protected void btnApprove_Click(object sender, EventArgs e)
    {
        try
        {
            string strId = strCheckBoxId(gvJobList);
            if (!string.IsNullOrEmpty(strId.ToString()))
            {
                string Status = "APP";
                string Career_Job_ID = strId.TrimEnd(',').ToString();
                string str = objCareer.UpdateJobDetailsStatusByCareer_Job_ID(Status.ToString(), Career_Job_ID.ToString());

                if (str == "1")
                {
                    divSuccess.Visible = true;
                    divSuccess.InnerText = "Job details Approved successfully.";
                }
                else
                {
                    divError.Visible = true;
                    divError.InnerText = "Job details can not be Approved.";
                }
                BindGrid();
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
            string strId = strCheckBoxId(gvJobList);
            if (!string.IsNullOrEmpty(strId.ToString()))
            {
                string Status = "BLK";
                string Career_Job_ID = strId.TrimEnd(',').ToString();
                string str = objCareer.UpdateJobDetailsStatusByCareer_Job_ID(Status.ToString(), Career_Job_ID.ToString());

                if (str == "1")
                {
                    divSuccess.Visible = true;
                    divSuccess.InnerText = "Job details Approved successfully.";
                }
                else
                {
                    divError.Visible = true;
                    divError.InnerText = "Job details can not be Approved.";
                }
                BindGrid();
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

    protected void btnArchive_Click(object sender, EventArgs e)
    {
        try
        {
            hdnfieldArch.Value = "Current";
            btn_Archive_change.Visible = true;
            btnArchive.Visible = false;
            BindGrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btn_Archive_change_Click(object sender, EventArgs e)
    {
        try
        {
            hdnfieldArch.Value = "Archive";
            btn_Archive_change.Visible = false;
            btnArchive.Visible = true;
            BindGrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    } 

    public void showError(string error)
    {
        DAL.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
}