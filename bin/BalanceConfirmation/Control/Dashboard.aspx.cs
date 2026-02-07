using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Com.MDL.Services;
using System.Data;
using ServiceProvider;
using System.Web.UI.HtmlControls;
using Microsoft.Security.Application;
public partial class BalanceConfirmation_Control_Dashboard : Online_BCSAdminSession
{
    IOnline_BalanceConfirmation objBCS = new Online_BalanceConfirmation();
    jobportal objdal = new jobportal();
    protected void Page_Load(object sender, EventArgs e)
    {
        #region check sql injection
        if (Check_SQL_Injection() == false)
        {
            Response.Redirect("../Error.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }
        #endregion

        if (!IsPostBack)
        {
            div_grid.Visible = false;
        }
    }
    private void Bindgrid()
    {
        try
        {
            if (SecureQueryString.IsQueryStringSecure(txt_Vendor_Code.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx",false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            string where = Search();
            DataSet ds = objBCS.Online_BCS_Balance_ConfirmationList(where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                BindVendorData();
                div_empty.Visible = false;
                div_grid.Visible = true;
              

                lbl_count.Text = ds.Tables[0].Rows.Count.ToString();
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
                div_grid.Visible = false;
                div_empty.Visible = true;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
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
    protected void btnSearch_Click(object sender, EventArgs e)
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
    public string Search()
    {
        string Where = " Where  Del_Sts='N' ";
        if (!string.IsNullOrEmpty(txt_Vendor_Code.Text.ToString()))
        {
            Where += " AND  Vendor_Code ='" + xssFilter(txt_Vendor_Code.Text.ToString().Trim()) + "' and Del_Sts='N' ";
        }
        return Where;
    }

    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
    private void BindVendorData()
    {
        try
        {
            string where = " Where Vendor_Code='" + txt_Vendor_Code.Text.ToString() + "'   and Del_Sts='N' ";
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
                    lbl_Mdl_VendorEmailID.Text = ds.Tables[0].Rows[0]["Mdl_VendorEmailID"].ToString();
                }
                else
                {
                    lbl_Mdl_VendorEmailID.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["EmailID"].ToString()))
                {
                    lbl_VendorEmailId.Text = ds.Tables[0].Rows[0]["EmailID"].ToString();
                }
                else
                {
                    lbl_VendorEmailId.Text = "NA";
                }
            }
            else
            {
                lbl_Vendor_Code.Text = "NA";
                lbl_Vendor_Name.Text = "NA";
                lbl_PAN_No.Text = "NA";
                lbl_VendorEmailId.Text = "NA";
                lbl_Mdl_VendorEmailID.Text = "NA";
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
                Label lbl_status = (Label)e.Row.FindControl("lbl_status");
                HtmlAnchor hrefViewE = (HtmlAnchor)e.Row.FindControl("hrefViewE");
                HtmlAnchor hrefViewH = (HtmlAnchor)e.Row.FindControl("hrefViewH");
                hrefViewE.HRef = "Vendor_Balance_confirmationEn.aspx?ID=" + objdal.Encode(lbl_Balance_Id.Text.ToString());
                hrefViewH.HRef = "Vendor_Balance_confirmationHn.aspx?ID=" + objdal.Encode(lbl_Balance_Id.Text.ToString());

                Label lbl_EnableDisableSts = (Label)e.Row.FindControl("lbl_EnableDisableSts");
                CheckBox chk_on_off = (CheckBox)e.Row.FindControl("chk_on_off");
                if (lbl_EnableDisableSts.Text == "Y")
                {
                    chk_on_off.Checked = true;
                }
                else
                {
                    chk_on_off.Checked = false;
                }

                if (lbl_status.Text.ToString() == "BLK")
                {
                    lbl_status.CssClass = "Block";
                }
                if (lbl_status.Text.ToString() == "APP")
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
    protected void chk_on_off_CheckedChanged(object sender, EventArgs e)
    {

        int selRowIndex = ((GridViewRow)(((CheckBox)sender).Parent.Parent)).RowIndex;
        CheckBox chk_on_off = (CheckBox)gv_list.Rows[selRowIndex].FindControl("chk_on_off");
        Label lbl_Balance_Id = (Label)gv_list.Rows[selRowIndex].FindControl("lbl_Balance_Id");
        object[] data = new object[5];
        data[0] = lbl_Balance_Id.Text.ToString();
        if (chk_on_off.Checked)
        {
            data[1] = "Y";
        }
        else
        {
            data[1] = "N";
        }
        data[2] = IpAddress();
        string str = objBCS.Online_BCS_UpdateEnableDisableStatus(data);
        if (str == "1")
        {
            Bindgrid();
        }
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