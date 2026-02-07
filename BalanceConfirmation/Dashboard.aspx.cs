using Com.MDL.Services;
using Microsoft.Security.Application;
using ServiceProvider;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
public partial class BalanceConfirmation_Dashboard : System.Web.UI.Page
{
    IOnline_BalanceConfirmation objBCS = new Online_BalanceConfirmation();
    jobportal objdal = new jobportal();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            #region check sql injection
            if (Check_SQL_Injection() == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            #endregion

            if (Session["Vendor_Id"] == null)
            {
                Response.Redirect("Logout.aspx");
                return;
            }
            if (!IsPostBack)
            {
                BindVendorData();
                Bindgrid();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }
    private void BindVendorData()
    {
        try
        {
            string where = " Where Vendor_Id='" + Session["Vendor_Id"].ToString() + "' and Status='APP' AND Del_Sts='N'";
            DataSet ds = objBCS.Online_BCS_Get_VendorDetail(where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Vendor_Code"].ToString()))
                {
                    lbl_Vendor_Code.Text = ds.Tables[0].Rows[0]["Vendor_Code"].ToString();
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Vendor_Name"].ToString()))
                {
                    lbl_Vendor_Name.Text = ds.Tables[0].Rows[0]["Vendor_Name"].ToString();
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["PAN_No"].ToString()))
                {
                    lbl_PAN_No.Text = ds.Tables[0].Rows[0]["PAN_No"].ToString();
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Mdl_VendorEmailID"].ToString()))
                {
                    lbl_VendorEmailId.Text = ds.Tables[0].Rows[0]["Mdl_VendorEmailID"].ToString();
                }
                else
                {
                    lbl_VendorEmailId.Text = "NA";
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
       
    }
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
    private void Bindgrid()
    {
        try
        {
            string where = Search();
            DataSet ds = objBCS.Online_BCS_Balance_ConfirmationList(where);

            if (ds.Tables[0].Rows.Count > 0)
            {
                div_Pagination.Visible = true;
                //lbl_count.Text = "Total Search Count" + " : " + ds.Tables[0].Rows.Count.ToString();
                _PageDataSource.DataSource = ds.Tables[0].DefaultView;
                _PageDataSource.AllowPaging = true;
                _PageDataSource.PageSize = gv_list.PageSize;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                ViewState["TotalPages"] = _PageDataSource.PageCount;

                this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
                this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
                this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
                gv_list.DataSource = _PageDataSource;
                gv_list.DataBind();
                gv_list.Visible = true;
                doPaging();
                if (_PageDataSource.PageCount == 1)
                {
                    dlPaging.Visible = false;
                }
            }
            else
            {
                div_Pagination.Visible = false  ;
                DataTable dt = new DataTable();
                gv_list.DataSource = dt;
                gv_list.DataBind();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void gv_list_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                Label lbl_Balance_Id = (Label)e.Row.FindControl("lbl_Balance_Id");
                Label lbl_EnableDisableSts = (Label)e.Row.FindControl("lbl_EnableDisableSts");
                Label lbl_EnableDisable_E_sts = (Label)e.Row.FindControl("lbl_EnableDisable_E_sts");
                Label lbl_EnableDisable_H_sts = (Label)e.Row.FindControl("lbl_EnableDisable_H_sts");
                HtmlAnchor hrefViewE = (HtmlAnchor)e.Row.FindControl("hrefViewE");
                HtmlAnchor hrefViewH = (HtmlAnchor)e.Row.FindControl("hrefViewH");

                if (lbl_EnableDisableSts.Text=="Y")
                {
                  
                    hrefViewE.HRef = "Vendor_Balance_confirmationEn.aspx?ID=" + objdal.Encode(lbl_Balance_Id.Text.ToString());
                    hrefViewH.HRef = "Vendor_Balance_confirmationHn.aspx?ID=" + objdal.Encode(lbl_Balance_Id.Text.ToString());
                }
                else
                {
                    hrefViewE.Visible = false;
                    hrefViewH.Visible = false;
                    lbl_EnableDisable_E_sts.Visible = true;
                    lbl_EnableDisable_H_sts.Visible = true;

                }
             
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    public string Search()
    {
        string Where = " Where Status='APP' AND Del_Sts='N' ";
        if (Session["Vendor_Code"] !=null)
        {
            Where += " AND  Vendor_Code ='" + Session["Vendor_Code"].ToString()+ "' ";
        }
        return Where;
    }

    public string xssFilter(string str)
    {
        return Encoder.HtmlEncode(str);
    }
    private bool Check_SQL_Injection()
    {
        string query_str = Request.QueryString.ToString();
        bool sts = SecureQueryString.IsQueryStringSecure(query_str);
        return sts;
    }

}