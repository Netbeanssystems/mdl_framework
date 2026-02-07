using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using ServiceProvider;
using DataProvider;
using MdlVendor;
using System.Web.UI.HtmlControls;
using System.Configuration;
using System.IO;
using System.Text;
using System.Web;

public partial class Publish_MDL_E_Vendor_control_ViewDiscrepancy : System.Web.UI.Page
{
    DataSet ds = new DataSet();
    IUserModel objuser = new UserModel();
    IAdmin objadmin = new AdminModel();
    IMethods objmethod = new Methods_Model();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                Check_SQL_Injection();
                if (Request.QueryString["id"] != null)
                {
                    Bindgrid();
                }
            }
        }
        catch (Exception ex)

        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    private void Check_SQL_Injection()
    {
        try
        {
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
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    private void Bindgrid()
    {
        try
        {

            ds = objadmin.Get_Vendor_Discrepancy_Details(bind_Grid_search());
            if (ds.Tables[0].Rows.Count > 0)
            {
                //               
                //

                lbl_login_vendor_company_name.Text = ds.Tables[0].Rows[0]["login_vendor_company_name"].ToString();
                lbl_login_user_name.Text = ds.Tables[0].Rows[0]["login_user_name"].ToString();
                lbl_vendor_code.Text = ds.Tables[0].Rows[0]["vendor_code"].ToString();
                divRecordFind.Visible = true;
                divRecordFind.InnerText = ds.Tables[0].Rows.Count + " Record Found.";
            }
            else
            {
                divRecordFind.Visible = false;
            }
            tblPaging.Visible = true;
            _PageDataSource.DataSource = ds.Tables[0].DefaultView;
            _PageDataSource.AllowPaging = true;
            _PageDataSource.PageSize = Gd_vendor_details.PageSize;
            _PageDataSource.CurrentPageIndex = CurrentPage;
            _PageDataSource.CurrentPageIndex = CurrentPage;
            ViewState["TotalPages"] = _PageDataSource.PageCount;

            this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
            this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
            this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
            this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
            this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
            Gd_vendor_details.DataSource = _PageDataSource;
            Gd_vendor_details.DataBind();
            Gd_vendor_details.Visible = true;
            doPaging();
            if (_PageDataSource.PageCount == 1)
            {
                dlPaging.Visible = false;
            }

        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void Gd_vendor_details_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowIndex < 0)
                return;

            Label lbl_Discrepancy_Status = (Label)e.Row.FindControl("lbl_Discrepancy_Status");
            if (lbl_Discrepancy_Status.Text=="Y")
            {
                lbl_Discrepancy_Status.Text = "Raise";
            }
            else if (lbl_Discrepancy_Status.Text == "R")
            {
                lbl_Discrepancy_Status.Text = "Replied";
            }
            else if (lbl_Discrepancy_Status.Text == "N")
            {
                lbl_Discrepancy_Status.Text = "Close";
            }
            else
            {
                lbl_Discrepancy_Status.Text = "NA";
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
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
            vendor.ErrorLog(ex.Message, ex.StackTrace);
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
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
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
            vendor.ErrorLog(ex.Message, ex.StackTrace);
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
            vendor.ErrorLog(ex.Message, ex.StackTrace);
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
            vendor.ErrorLog(ex.Message, ex.StackTrace);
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
            vendor.ErrorLog(ex.Message, ex.StackTrace);
            return;
        }
        finally
        {

        }
    }
    #endregion
    public string bind_Grid_search()
    {
        string where = " Where ";
        try
        {
            where += " tbl_Discrepancies.login_vendor_id='" +  vendor.Decode(Request.QueryString["id"].ToString())+ "'" ;
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
        return where;
    }
}