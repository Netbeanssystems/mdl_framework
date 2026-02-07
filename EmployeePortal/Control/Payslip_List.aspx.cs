using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using ServiceProvider;
using System.Web.UI.HtmlControls;
using System.Configuration;
using Microsoft.Security.Application;
using System.IO;
using System.Web.UI.HtmlControls;
using Microsoft.Security.Application;
using System.Text;
using System.Collections.Generic;

public partial class EmployeePortal_Control_Payslip_List : EmployeePortalAdminSession
{
    #region Object Declaration
    jobportal objdal = new jobportal();
    IEmployee_AdminLogin objEmp = new Employee_Admin();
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
                if (Session["User_id"] != null || (Session["Login_cat"] != null))
                {
                    GetYearsList();
                    GetMonthList();
                    Bindgrid();
                }
                else
                {
                    Session.Clear();
                    Session.Abandon();
                    Response.Redirect("Logout.aspx", false);
                }
                Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");
                string strScript = "";
                strScript += "<script type='text/javascript'>";
                strScript += "{";
                strScript += "	var frm = document.aspnetForm;";
                strScript += "	var chkSts = checkAllBox.checked;";
                strScript += "	for(i=0;i<frm.length;i++)";
                strScript += "	{  ";
                strScript += "		e=frm.elements[i];";
                strScript += "		if(e.type=='checkbox' && e.name.indexOf('Id') != -1)";
                strScript += "		alert(e.type);";
                strScript += "			e.checked =  chkSts;";
                strScript += "	}";
                strScript += "}";
                strScript += "</script>";
                if (!this.IsClientScriptBlockRegistered("clientScriptCheckAll"))
                {
                    this.RegisterClientScriptBlock("clientScrieptCheckAll", strScript);
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    #endregion

    #region BindGrid and Search
    private void Bindgrid()
    {
        try
        {
            string Where = Search();
            DataSet ds = objEmp.GetEmployeePayslipDetailsListByWhereClause(Where);


            lbl_count.Text = "Total Search Count" + " : " + ds.Tables[0].Rows.Count.ToString();
            lbl_count.Visible = true;
            _PageDataSource.DataSource = ds.Tables[0].DefaultView;
            _PageDataSource.AllowPaging = true;
            _PageDataSource.PageSize = gd_Payslip_Uploaded_details_list.PageSize;
            _PageDataSource.CurrentPageIndex = CurrentPage;
            _PageDataSource.CurrentPageIndex = CurrentPage;
            ViewState["TotalPages"] = _PageDataSource.PageCount;
            this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
            this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
            this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
            this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
            this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
            gd_Payslip_Uploaded_details_list.DataSource = _PageDataSource;
            gd_Payslip_Uploaded_details_list.DataBind();
            gd_Payslip_Uploaded_details_list.Visible = true;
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

            if (!string.IsNullOrEmpty(txt_EmployeeID.Text.ToString()))
            {
                where += " dbo_mdl.tbl_Employee_Details.Emp_PNO like '%" + xssFilter(txt_EmployeeID.Text.ToString()).Trim() + "%' and  ";
            }
            if (!string.IsNullOrEmpty(txt_EmailId.Text.ToString()))
            {
                where += " dbo_mdl.tbl_Employee_Details.Emp_EmailID like '%" + xssFilter(txt_EmailId.Text.ToString()).Trim() + "%' and  ";
            }
            if (!string.IsNullOrEmpty(txt_FirstName.Text.ToString()))
            {
                where += " dbo_mdl.tbl_Employee_Details.Emp_Firstname like '%" + xssFilter(txt_FirstName.Text.ToString()).Trim() + "%' and  ";
            }
            if (!string.IsNullOrEmpty(txt_MiddleName.Text.ToString()))
            {
                where += " dbo_mdl.tbl_Employee_Details.Emp_Middlename like '%" + xssFilter(txt_MiddleName.Text.ToString()).Trim() + "%' and  ";
            }
            if (!string.IsNullOrEmpty(txt_LastName.Text.ToString()))
            {
                where += " dbo_mdl.tbl_Employee_Details.Emp_Lastname like '%" + xssFilter(txt_LastName.Text.ToString()).Trim() + "%' and  ";
            }            

            where += " dbo_mdl.tbl_Employee_Details.Emp_Del_sts='N' And dbo_mdl.tbl_Employee_Details.Emp_Status = 'APP' And dbo_mdl.tbl_Employee_Payslip_File_Details.[Month] = '" + xssFilter(ddlMonthList.SelectedItem.Text).Trim() + "' And dbo_mdl.tbl_Employee_Payslip_File_Details.[Year] = " + xssFilter(ddlYearList.SelectedItem.Text).Trim() + "";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return where;
    }
    #endregion

    #region Gridview Events

    protected void gd_Payslip_Uploaded_details_list_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
                  || e.Row.RowState == DataControlRowState.Normal
                  || e.Row.RowState == DataControlRowState.Selected))
            {
                Label lblPayslip_File_Name = (Label)e.Row.FindControl("lblPayslip_File_Name");
                Label lblYear = (Label)e.Row.FindControl("lblYear");
                Label lblMonth = (Label)e.Row.FindControl("lblMonth");
                HtmlAnchor hrefFile = (HtmlAnchor)e.Row.FindControl("hrefFile");

                if (lblPayslip_File_Name.Text != "")
                {
                    string filename= lblYear.Text + "/" + lblMonth.Text + "/" + lblPayslip_File_Name.Text;
                    hrefFile.Attributes.Add("data-file",  filename);
                    hrefFile.Attributes.Add("data-document","Payslip");
                    hrefFile.Attributes.Add("class", "document");
                    hrefFile.InnerText = lblPayslip_File_Name.Text.ToString();
                    hrefFile.Visible = true;
                }
                else
                {
                    lblPayslip_File_Name.Text = "File Not Uploaded";
                    lblPayslip_File_Name.Visible = true;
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

    private string strCheckBoxId(GridView gd_Payslip_Uploaded_details_list)
    {
        string id = "";
        try
        {
            int Count = gd_Payslip_Uploaded_details_list.Rows.Count;
            int ch = 0;
            foreach (GridViewRow gvrow in gd_Payslip_Uploaded_details_list.Rows)
            {
                CheckBox chk = (CheckBox)gvrow.FindControl("chk");
                if (chk.Checked)
                {
                    ch++;
                    if (id.Equals(""))
                    {
                        Label lbl_id = (Label)gvrow.FindControl("lblSalary_File_Id");
                        string p_id = lbl_id.Text;
                        id = "" + p_id + "";
                    }
                    else
                    {
                        Label lbl_id = (Label)gvrow.FindControl("lblSalary_File_Id");
                        string p_id = lbl_id.Text;

                        id = id + "," + p_id + "";
                    }
                    // Delete Files
                    Label lblYear = (Label)gvrow.FindControl("lblYear");
                    Label lblMonth = (Label)gvrow.FindControl("lblMonth");
                    Label lblPayslip_File_Name = (Label)gvrow.FindControl("lblPayslip_File_Name"); 
                    string filepath = Server.MapPath(ConfigurationManager.AppSettings["Employee_Payslip_Uploadfiles"].ToString()) + lblYear.Text + "\\" + lblMonth.Text + "\\" + lblPayslip_File_Name.Text;
                    FileInfo file = new FileInfo(filepath);
                    if (file.Exists)
                    {
                        file.Delete();
                    }
                }
            }
            if (ch == Count)
            {
                if (gd_Payslip_Uploaded_details_list.PageIndex != 0)
                {
                    gd_Payslip_Uploaded_details_list.PageIndex = gd_Payslip_Uploaded_details_list.PageIndex - 1;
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
            string ids = strCheckBoxId(gd_Payslip_Uploaded_details_list);
            if (ids != "")
            {
                object[] Data = new object[2];
                Data[0] = ids.ToString();
                Data[1] = "APP";
                string Success = objEmp.Employee_updatePostJob_AppBlkDelSts_ids(Data);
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
            Bindgrid();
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
            string ids = strCheckBoxId(gd_Payslip_Uploaded_details_list);
            if (ids != "")
            {
                object[] Data = new object[2];
                Data[0] = ids.ToString();
                Data[1] = "BLK";
                string Success = objEmp.Employee_updatePostJob_AppBlkDelSts_ids(Data);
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
            Bindgrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btn_Update_Click(object sender, EventArgs e)
    {
        try
        {
            string ids = strCheckBoxId(gd_Payslip_Uploaded_details_list);
            if (ids != "")
            {
                object[] Data = new object[2];
                Data[0] = ids.ToString();
                Data[1] = "Update";
                string Success = objEmp.Employee_updatePostJob_AppBlkDelSts_ids(Data);
                if (Success == "1")
                {

                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Record(s) Approved for Update Contact details request!";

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
            Bindgrid();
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
            string ids = strCheckBoxId(gd_Payslip_Uploaded_details_list);
            if (ids != "")
            {
                object[] Data = new object[2];
                Data[0] = ids.ToString();
                Data[1] = "Reject";
                string Success = objEmp.Employee_updatePostJob_AppBlkDelSts_ids(Data);
                if (Success == "1")
                {

                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Record(s) Rejected for Update Contact details request!";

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
            Bindgrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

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

    protected void btn_delete_Click(object sender, EventArgs e)
    {
        try
        {
            string ids = strCheckBoxId(gd_Payslip_Uploaded_details_list);
            if (ids != "")
            {
                string Success = objEmp.EmployeePayslipDelete(ids);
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
                    lblMessage.Text = " Records not Deleted.";
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "confirm('Please select check box to delete record');", true);
            }
            Bindgrid();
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

    private void GetYearsList()
    {
        int year = DateTime.Now.Year;
        for (int i = year; i >= year - 5; i--)
        {
            ListItem li = new ListItem(i.ToString());
            ddlYearList.Items.Add(li);
        }
        ddlYearList.Items.FindByText(year.ToString()).Selected = true;
    }

    private void GetMonthList()
    {
        List<string> dateList = new List<string>();
        DateTime dt = DateTime.Now;
        for (int i = 1; i <= 6; i++)
        {
            dt = dt.AddMonths(-1);
            var month = dt.ToString("MMMM");
            var year = dt.Year;
            dateList.Add(String.Format("{0}", month));
        }
        ddlMonthList.DataSource = dateList;
        ddlMonthList.DataBind();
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

    public string xssFilter(string str)
    {
        return Microsoft.Security.Application.Encoder.HtmlEncode(str);
    }
    private bool Check_SQL_Injection()
    {
        string query_str = Request.QueryString.ToString();
        bool sts = SecureQueryString.IsQueryStringSecure(query_str);
        return sts;
    }
    #endregion
}