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

public partial class control_GuestBookList : Session
{
    IGuestBook objGuestBook = new GuestBook();

    static Int64 min = 0; static Int64 max = 0;
    string where = "";

    #region Page Load

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                BindGrid();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #endregion

    #region BindData

    public void BindGrid()
    {
        try
        {
            string where = " Where ";
            where += " tbl_GuestBook.Del_Sts='N'";
            //DataSet ds = objGuestBook.GetGuestBook(where);
            //DataSet ds = objGuestBook.GetGuestBook(WhereClause());
			DataSet ds = objGuestBook.GetGuestBook();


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
            gvGuestBookList.DataSource = _PageDataSource;
            gvGuestBookList.DataBind();

            gvGuestBookList.Visible = true;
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

    protected void btnForm_Click(object sender, EventArgs e)
    {
        try
        {
            int id = Convert.ToInt32(((Button)sender).CommandArgument.ToString());
            string url = "GuestBookDetail.aspx?pkid=" + SecureQueryString.Encode(id.ToString());
            Response.Write("<script> window.open( '" + url + "','_blank' ); </script>");
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #region Search
    protected void search_go_Click(object sender, EventArgs e)
    {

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
            //CurrentPage += 1;
            CurrentPage += 1;//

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
            CurrentPage = 0;//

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

    public string WhereClause()
    {
        string where = "where";
        try
        {
            #region From & To Date

            if (!string.IsNullOrEmpty(txtFromDate.Text) && string.IsNullOrEmpty(txtToDate.Text))
            {
                where += " convert(datetime,convert(varchar(50),tbl_GuestBook.Added_On,103),103)=convert(datetime,convert(varchar(50),'" + txtFromDate.Text.ToString() + "',103),103) and ";
            }
            if (string.IsNullOrEmpty(txtFromDate.Text) && !string.IsNullOrEmpty(txtToDate.Text))
            {
                where += " convert(datetime,convert(varchar(50),tbl_GuestBook.Added_On,103),103)=convert(datetime,convert(varchar(50),'" + txtToDate.Text.ToString() + "',103),103) and ";
            }
            if (!string.IsNullOrEmpty(txtFromDate.Text) && !string.IsNullOrEmpty(txtToDate.Text))
            {
                where += " convert(datetime,convert(varchar(50),tbl_GuestBook.Added_On,103),103)>= convert(datetime,convert(varchar(50),'" + txtFromDate.Text.ToString() + "',103),103) and convert(datetime,convert(varchar(50),tbl_GuestBook.Added_On,103),103)<= convert(datetime,convert(varchar(50),'" + txtToDate.Text.ToString() + "',103),103) and ";
            }

            #endregion

            if (ddl_SearchIn.SelectedIndex > 0)
            {

                if (ddl_SearchIn.SelectedValue == "1" && !string.IsNullOrEmpty(reg_txt_search.Text.ToString()))
                {
                    where += " tbl_GuestBook.Guest_Name LIKE ('%" + reg_txt_search.Text.ToString() + "%') and ";
                }
                else if (ddl_SearchIn.SelectedValue == "2" && !string.IsNullOrEmpty(reg_txt_search.Text.ToString()))
                {
                    where += " tbl_GuestBook.Guest_Designation LIKE ('%" + reg_txt_search.Text.ToString() + "%') and ";
                }
                else if (ddl_SearchIn.SelectedValue == "3" && !string.IsNullOrEmpty(reg_txt_search.Text.ToString()))
                {
                    where += " tbl_GuestBook.Guest_Organization LIKE ('%" + reg_txt_search.Text.ToString() + "%') and ";
                }
                else if (ddl_SearchIn.SelectedValue == "4" && !string.IsNullOrEmpty(reg_txt_search.Text.ToString()))
                {
                    where += " tbl_GuestBook.Guest_EmailID LIKE ('%" + reg_txt_search.Text.ToString() + "%') and ";
                }

                //else if (ddl_SearchIn.SelectedValue == "5")
                //{
                //    where += " tbl_GuestBook.Status LIKE 'APP' and ";
                //}
                //else if (ddl_SearchIn.SelectedValue == "6")
                //{
                //    where += " tbl_GuestBook.Status LIKE 'BLK' and ";
                //}

            }
            where += " tbl_GuestBook.Del_Sts='N'  ";
        }
        catch (Exception ex)
        {

            Response.Write(ex.ToString());
        }
        return where;
    }

    protected void reg_search_go_Click(object sender, EventArgs e)
    {
        try
        {
            BindGrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
}