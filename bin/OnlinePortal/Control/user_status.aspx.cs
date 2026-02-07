using Com.MDL.Services;
using ServiceProvider;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Microsoft.Security.Application;
using System.Data.OleDb;
 
public partial class OnlinePortal_Control_user_status : System.Web.UI.Page
{
    IOnline_AdminLogin obj = new Online_AdminLogin();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Bindgrid();
        }
    }
    public void Bindgrid()
    {
        try
        {
            DataSet ds = obj.Online_GetEmployee_User_Status_ByWhereClause(searchWhere());
            //if (ds.Tables[0].Rows.Count > 0)
            //{
                lbl_count.Text = "Total Search Count" + " : " + ds.Tables[0].Rows.Count.ToString();
                _PageDataSource.DataSource = ds.Tables[0].DefaultView;
                _PageDataSource.AllowPaging = true;
                _PageDataSource.PageSize = gv_employee.PageSize;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                ViewState["TotalPages"] = _PageDataSource.PageCount;
                this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
                this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
                this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
                gv_employee.DataSource = _PageDataSource;
                gv_employee.DataBind();
                gv_employee.Visible = true;
                doPaging();
                if (_PageDataSource.PageCount == 1)
                {
                    dlPaging.Visible = false;
                }
            //}
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void btn_submit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }

    public string searchWhere()
    {
        
        string where = " where dbo_mdl.tbl_Online_user_registration.Del_Sts='N' AND dbo_mdl.tbl_Online_user_registration.Status='APP' ";
        if (!string.IsNullOrEmpty(ddl_category.SelectedValue.ToString()))
        {
            where += " AND dbo_mdl.tbl_Online_user_registration.Category='" + ddl_category.SelectedValue.ToString() + "'  ";
        }
        if (!string.IsNullOrEmpty(ddl_User_Status.SelectedValue.ToString()))
        {
            where += " AND dbo_mdl.tbl_Online_login_user.flag='" + ddl_User_Status.SelectedValue.ToString() + "'  ";
        }
        if (!string.IsNullOrEmpty(txt_EmployeeID.Text.ToString()))
        {
            where += " AND dbo_mdl.tbl_Online_user_registration.Employee_Id='" + txt_EmployeeID.Text.ToString() + "'  ";
        }
        if (!string.IsNullOrEmpty(txt_DateOfRetirement.Text.ToString()))
        {
            where += " AND convert(varchar(20),dbo_mdl.tbl_Online_user_registration.DateOfRetirement,103) ='" + txt_DateOfRetirement.Text.ToString() + "'   ";
        }
        return where;
    }
    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    protected void lbtn_download_excel_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet dsEmployee_User = obj.Online_GetEmployee_User_Status_ByWhereClause(searchWhere());
            string path = Server.MapPath(ConfigurationManager.AppSettings["OnlinePortal_User_status"].ToString()) + "User_Status_List.xls";
            if (Directory.Exists(path))
            {
                foreach (string file in Directory.GetFiles(path))
                {
                    File.Delete(file);
                }
            }
            string str = DownloadToExcelData(path, "User Status List", "", dsEmployee_User);
            System.IO.StreamWriter oExcelWriter = System.IO.File.CreateText(Server.MapPath(ConfigurationManager.AppSettings["OnlinePortal_User_status"].ToString()) + "User_Status_List.xls");
            oExcelWriter.WriteLine(str);
            oExcelWriter.Close();
            Response.Redirect(ConfigurationManager.AppSettings["OnlinePortal_User_status"].ToString() + "User_Status_List.xls", false);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    //
    private string DownloadToExcelData(string StrFileName, string StrFileHeader, string p_3, DataSet ds_GetResponse)
    {
        try
        {
            string category = "All";
            string userstatus = "All";

            if (!string.IsNullOrEmpty(ddl_category.SelectedItem.Value.ToString()))
            {
                category = ddl_category.SelectedItem.Text.ToString();
            }
            if (!string.IsNullOrEmpty(ddl_User_Status.SelectedItem.Value.ToString()))
            {
                userstatus = ddl_User_Status.SelectedItem.Text.ToString();
            }

            int Index;
            string sTableStart = @"<HTML><BODY><br/><strong>User Status List </strong><br/>Category : "+ category + "<br/>User Status : " + userstatus + "<br/><table cellpadding='3' border='1' cellspacing='3' width='100%'>";
            string sTableEnd = @"</table></BODY></HTML>";
            string sTHead = "<TR>";
            StringBuilder sTableData = new StringBuilder();

            sTHead += @"<TH vAlign=middle align=center> Sr.No</TH>";
            sTHead += @"<TH vAlign=middle align=center>P.No.</TH>";
            sTHead += @"<TH vAlign=middle align=center>Employee Id</TH>";
            sTHead += @"<TH vAlign=middle align=center>Name</TH>";
            sTHead += @"<TH vAlign=middle align=center>Email ID</TH>";
            sTHead += @"<TH vAlign=middle align=center>Mobile No.</TH>";
            sTHead += @"<TH vAlign=middle align=center>Date Of Retirement</TH>";
            sTHead += @"</TR>";
            for (Index = 0; Index <= ds_GetResponse.Tables[0].Rows.Count - 1; Index++)
            {
                sTableData.Append(@"<TR style='background:#FFFFFF'>");
                sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + ds_GetResponse.Tables[0].Rows[Index]["Sr_No"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + ds_GetResponse.Tables[0].Rows[Index]["PensionID"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Employee_Id"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Full_Name"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["primary_email"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["mobile_no"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["DateOfRetirement"].ToString() + "</TD>");
                sTableData.Append(@"</TR>");
            }
            if (System.IO.File.Exists(StrFileName))
            {
                System.IO.File.Delete(StrFileName);
            }
            string sTable = sTableStart + sTHead + sTableData.ToString() + sTableEnd;
            return sTable;
        }
        catch (Exception ex)
        {
            return "0";
        }
    }
    //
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