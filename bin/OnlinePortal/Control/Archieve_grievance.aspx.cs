using Com.MDL.Services;
using DataProvider;
using ServiceProvider;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class OnlinePortal_Control_Archieve_grievance : OnlinePortalAdminSession
{
    #region Object Declaration
    jobportal objdal = new jobportal();
    IOnline_AdminLogin objJob = new Online_AdminLogin();
    IOnlinePortal_User obj_user = new OnlinePortal_User();
    #endregion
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

        if (Session["User_id"] == null || (Session["Login_cat"] == null))
        {
            div_All.Visible = false;
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Logout.aspx", false);
        }
        else
        {
            div_All.Visible = true;
        }
        try
        {
            if (!IsPostBack)
            {
                Bindgrid();  
            }
        }
        catch(Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void Bindgrid()
    {
        try
        {
            DataSet ds = new DataSet();
            object[] getData = new object[2];
            string where = " where Grievance_closed_sts='Y' and ";
            string orderby = " order by Grievance_closed_date desc";
            where += Search();
            getData[0] = where.ToString();
            getData[1] = orderby.ToString();
            ds = obj_user.GetGrievancebyWhere(getData);
            _PageDataSource.DataSource = ds.Tables[0].DefaultView;
            _PageDataSource.AllowPaging = true;
            _PageDataSource.PageSize = gd_employee_grievance_list.PageSize;
            _PageDataSource.CurrentPageIndex = CurrentPage;
            _PageDataSource.CurrentPageIndex = CurrentPage;
            ViewState["TotalPages"] = _PageDataSource.PageCount;
            this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
            this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
            this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
            this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
            this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
            gd_employee_grievance_list.DataSource = _PageDataSource;
            gd_employee_grievance_list.DataBind();
            gd_employee_grievance_list.Visible = true;
            doPaging();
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

    private string Search()
    {
        string where = "";
        try
        {

            if (!string.IsNullOrEmpty(txt_EmailId.Text.ToString()))
            {
                where += " dbo.tbl_Online_Grievance.user_email_id like '%" + xssFilter(txt_EmailId.Text.ToString()).Trim() + "%' and  ";
            }
            if (!string.IsNullOrEmpty(txt_MobileNo.Text.ToString()))
            {
                where += " dbo.tbl_Online_Grievance.user_mob_no like '%" + xssFilter(txt_MobileNo.Text.ToString()).Trim() + "%' and  ";
            }
            if (!string.IsNullOrEmpty(txt_DateOfGrievanceFrom.Text.ToString()))
            {
                where += " convert(varchar(20),dbo.tbl_Online_Grievance.Grievance_raised_date,103) >='" + xssFilter(txt_DateOfGrievanceFrom.Text.ToString()).Trim() + "' and  ";
            }
            if (!string.IsNullOrEmpty(txt_DateOfGrievanceTo.Text.ToString()))
            {
                where += " convert(varchar(20),dbo.tbl_Online_Grievance.Grievance_raised_date,103) <='" + xssFilter(txt_DateOfGrievanceTo.Text.ToString()).Trim() + "' and  ";
            }
            where += " dbo.tbl_Online_Grievance.Grievance_del_sts='N' ";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return where;
    }

    #region Common functions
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
    private void cleardata()
    {
        //txt_Reply.Text = string.Empty;
    }
    private bool Check_SQL_Injection()
    {
        string query_str = Request.QueryString.ToString();
        bool sts = SecureQueryString.IsQueryStringSecure(query_str);
        return sts;
    }
    #endregion

    protected void lnK_btn_View_Command(object sender, CommandEventArgs e)
    {
        ModalPopupExtender2.Show();
        string Grievance_id = e.CommandArgument.ToString();
        DataSet ds = new DataSet();
        object[] getData = new object[2];
        getData[0] = " where Grievance_Id = " + Grievance_id.ToString();
        getData[1] = " order by Grievance_closed_date desc";
        ds = obj_user.GetGrievancebyWhere(getData);
        lbl_subject.Text = ds.Tables[0].Rows[0]["Subject_Name"].ToString();
        lbl_mobileNo.Text = ds.Tables[0].Rows[0]["user_mob_no"].ToString();
        lbl_emailId.Text = ds.Tables[0].Rows[0]["user_email_id"].ToString();
        lbl_Details.Text = ds.Tables[0].Rows[0]["Grievance_Details"].ToString();
        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Grievance_filename"].ToString()))
        {
            lbl_FileUpload2.Visible = false;
            anc_FileUpload1.Visible = true;
            anc_FileUpload1.HRef = "../writereaddata/Grievance/" + ds.Tables[0].Rows[0]["Grievance_filename"].ToString() + "";
            //lbl_FileUpload1.Text = ds.Tables[0].Rows[0]["Grievance_filename"].ToString();
        }
        else
        {
            anc_FileUpload1.Visible = false;
            lbl_FileUpload2.Visible = true;
            lbl_FileUpload2.Text = "NA";
        }
        lbl_reply.Text = ds.Tables[0].Rows[0]["Grievance_reply"].ToString();
        lbl_replydate.Text = ds.Tables[0].Rows[0]["Grievance_closed_date"].ToString();
        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Grievance_reply_filename"].ToString()))
        {
            lbl_reply_filename1.Visible = false;
            anc_reply_filename.Visible = true;
            anc_reply_filename.HRef = "../writereaddata/Grievance/" + ds.Tables[0].Rows[0]["Grievance_reply_filename"].ToString() + "";
            //lbl_reply_filename.Text = ds.Tables[0].Rows[0]["Grievance_reply_filename"].ToString();
        }
        else
        {
            anc_reply_filename.Visible = false;
            lbl_reply_filename1.Visible = true;
            lbl_reply_filename1.Text = "NA";
        }
        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Grievance_additional_filename"].ToString()))
        {
            anc_additional_filename.Visible = true;
            lbl_additional_filename1.Visible = false;
            anc_additional_filename.HRef = "../writereaddata/Grievance/" + ds.Tables[0].Rows[0]["Grievance_additional_filename"].ToString() + "";
            //lbl_reply_filename.Text = ds.Tables[0].Rows[0]["Grievance_reply_filename"].ToString();
        }
        else
        {
            anc_additional_filename.Visible = false;
            lbl_additional_filename1.Visible = true;
            lbl_additional_filename1.Text = "NA";
        }
    }

    public string xssFilter(string str)
    {
        return Microsoft.Security.Application.Encoder.HtmlEncode(str);
    }
    protected void btn_search_Click(object sender, EventArgs e)
    {
        try
        {
            CurrentPage = 0;//
            Bindgrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }   

    protected void gd_employee_grievance_list_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowIndex < 0)
        {
            return;
        }
        else
        {
            Label lbl_closed_by = (Label)e.Row.FindControl("lbl_closed_by");
            Label lbl_close = (Label)e.Row.FindControl("lbl_close");
            if (!string.IsNullOrEmpty(lbl_closed_by.Text.ToString()))
            {
                if (lbl_closed_by.Text.ToString() == "U")
                {
                    lbl_close.Text = "Closed by User";
                }
                else
                {
                    lbl_close.Text = "Closed by Admin";
                }
            }
          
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
}