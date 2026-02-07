using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using ServiceProvider;
using System.Web.UI.HtmlControls;
using Microsoft.Security.Application;

public partial class OnlinePortal_Control_OPD_Claims : System.Web.UI.Page
{
    #region Object Declaration
    jobportal objdal = new jobportal();
    IOnline_AdminLogin objAdmin = new Online_AdminLogin();
    #endregion

    #region Page Load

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
        Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");
        try
        {
            if (!IsPostBack)
            {
                Bindgrid();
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
            #region Sql Injection for Input Field
            if (SecureQueryString.IsQueryStringSecure(txt_search.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            #endregion
            string Where = Search();
            DataSet dsStates = objAdmin.Online_GetEmployeeOPDDetailsByWhereClause(Where);
            if (dsStates.Tables[0].Rows.Count > 0)
            {
                datetails.Visible = true;
                lbl_count.Text = "Total Search Count" + " : " + dsStates.Tables[0].Rows.Count.ToString();
                _PageDataSource.DataSource = dsStates.Tables[0].DefaultView;
                _PageDataSource.AllowPaging = true;
                _PageDataSource.PageSize = gd_job_details_list.PageSize;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                ViewState["TotalPages"] = _PageDataSource.PageCount;
                this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
                this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
                this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
                gd_job_details_list.DataSource = _PageDataSource;
                gd_job_details_list.DataBind();
                gd_job_details_list.Visible = true;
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

    private string Search()
    {
        string where = "";
        try
        {
            if (!string.IsNullOrEmpty(txt_search.Text.ToString()))
            {
                where += " dbo_mdl.tbl_Online_OPD_Claims.Employee_Mobile_Number like '%" + xssFilter(txt_search.Text.ToString()).Trim() + "%' OR ";
                where += "  dbo_mdl.tbl_Online_OPD_Claims.Employee_Email_ID like '%" + xssFilter(txt_search.Text.ToString()).Trim() + "%' OR ";
                where += "  dbo_mdl.tbl_Online_OPD_Claims.Employee_Id like '%" + xssFilter(txt_search.Text.ToString()).Trim() + "%' OR ";
                where += "  dbo_mdl.tbl_Online_OPD_Claims.Employee_Name like '%" + xssFilter(txt_search.Text.ToString()).Trim() + "%' AND ";
            }

            where += " dbo_mdl.tbl_Online_OPD_Claims.Del_Sts='N' Order By OPD_Id DESC ";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return where;
    }

    #endregion

    #region Button Click Events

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

    

    #endregion

    #region Gridview Events

    protected void gd_job_details_list_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            //if (e.CommandName.Equals("View"))
            //{
            //    int reg_Id = Convert.ToInt32(e.CommandArgument.ToString());
            //    Response.Redirect("OPD_Claim.aspx?pkid=" + objdal.Encode(reg_Id.ToString()), false);
            //}

            if (e.CommandName.Equals("download"))
            {
                int reg_Id = Convert.ToInt32(e.CommandArgument.ToString());
                Response.Redirect("LC.aspx?pkid=" + objdal.Encode(reg_Id.ToString()), false);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void gd_job_details_list_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //int pagesize;
                //pagesize = gd_job_details_list.PageSize;
                //e.Row.Cells[2].Text = ((CurrentPage * pagesize) + e.Row.RowIndex + 1).ToString();

                Label lblContactDetailsUpdate = (Label)e.Row.FindControl("lblContactDetailsUpdate");
                Label lblIsApproved = (Label)e.Row.FindControl("lblIsApproved");
                Label lblActionDate = (Label)e.Row.FindControl("lblActionDate");
                TextBox txtPaidOn = (TextBox)e.Row.FindControl("txtPaidOn");
                Button btnPaid = (Button)e.Row.FindControl("btnPaid");
                Button btnReject = (Button)e.Row.FindControl("btnReject");
                HtmlAnchor lbtnViewClaim = (HtmlAnchor)e.Row.FindControl("lbtnViewClaim");

                Label lblOPD_Id = (Label)e.Row.FindControl("lblOPD_Id");

                lbtnViewClaim.HRef = "OPD_Claim.aspx?pkid=" + objdal.Encode(lblOPD_Id.Text.ToString());


                if (lblIsApproved.Text == "Y")
                {
                    lblIsApproved.Text = "Paid On - " + objdal.DateConvert(lblActionDate.Text.ToString());
                    lblIsApproved.Visible = true;
                    txtPaidOn.Visible = false;
                    btnPaid.Visible = false;
                    btnReject.Visible = false;
                }
                else if (lblIsApproved.Text == "R")
                {
                    lblIsApproved.Text = "Rejected On - " + objdal.DateConvert(lblActionDate.Text.ToString());
                    lblIsApproved.Visible = true;
                    txtPaidOn.Visible = false;
                    btnPaid.Visible = false;
                    btnReject.Visible = false;
                }

                if (lblContactDetailsUpdate.Text == "Y")
                {
                    e.Row.Attributes.CssStyle.Value = "background-color: Yellow !important;";
                }
                else if (lblContactDetailsUpdate.Text == "R")
                {
                    e.Row.Attributes.CssStyle.Value = "background-color: Red !important;";
                }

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

    #endregion

    #region Approve/Block/Delete

    protected void btn_paid_Click(object sender, EventArgs e)
    {
        try
        {
            Button btnPaid = (Button)sender;
            GridViewRow currentRow = (GridViewRow)btnPaid.Parent.Parent;
            TextBox txtPaidOn = (TextBox)gd_job_details_list.Rows[currentRow.RowIndex].FindControl("txtPaidOn");
            Label lblOPD_Id = (Label)gd_job_details_list.Rows[currentRow.RowIndex].FindControl("lblOPD_Id");

            #region Sql Injection for Input Field
            if (SecureQueryString.IsQueryStringSecure(txtPaidOn.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            #endregion

            object[] updatedata = new object[4];
            updatedata[0] = lblOPD_Id.Text.ToString();
            updatedata[1] = Session["Id"].ToString();
            updatedata[2] = objdal.DateConvert(xssFilter(txtPaidOn.Text.ToString()));
            updatedata[3] = "Y";
            string str = objAdmin.Online_Approve_OPDClaim(updatedata);
            if (str == "1")
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('Paid successfully.');", true);
                Bindgrid();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btn_Reject_Click(object sender, EventArgs e)
    {
        try
        {
            Button btnPaid = (Button)sender;
            GridViewRow currentRow = (GridViewRow)btnPaid.Parent.Parent;
            TextBox txtPaidOn = (TextBox)gd_job_details_list.Rows[currentRow.RowIndex].FindControl("txtPaidOn");
            Label lblOPD_Id = (Label)gd_job_details_list.Rows[currentRow.RowIndex].FindControl("lblOPD_Id");


            object[] updatedata = new object[4];
            updatedata[0] = lblOPD_Id.Text.ToString();
            updatedata[1] = Session["Id"].ToString();
            updatedata[2] = DBNull.Value;
            updatedata[3] = "R";
            string str = objAdmin.Online_Approve_OPDClaim(updatedata);
            if (str == "1")
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('Claim rejected successfully.');", true);
                Bindgrid();
            }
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

    #endregion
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