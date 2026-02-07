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
using System.Web;

public partial class OnlinePortal_Form16Details : System.Web.UI.Page
{
    #region Object Declaration
    jobportal objdal = new jobportal();
    IOnline_AdminLogin objJob = new Online_AdminLogin();
    #endregion

    #region Page Load

    protected void Page_Load(object sender, EventArgs e)
    {
        #region check sql injection
        if (Check_SQL_Injection() == false)
        {
            Response.Redirect("Error.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }
        #endregion


        try
        {
            if (!IsPostBack)
            {
                if (Session["reg_id"] != null)
                {
                    BindDropdownData();
                    // Bindgrid();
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

    private void Bindgrid()
    {
        try
        {
            if (ddl_FinancialYear.SelectedValue.ToString() != "0")
            {
                lbl_Financial_Year.Text ="Financial Year : "+ ddl_FinancialYear.SelectedItem.Text.ToString();
            }
            else
            {
                lbl_Financial_Year.Text = "";
            }
            string Where = Search();
            DataSet dsStates = objJob.Get_Online_Form16_List(Where);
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
            where += "  dbo_mdl.tbl_Online_Form_16_File_Details.Employee_id='" + Session["Employee_Id"].ToString() + "' AND ";
            where += "  dbo_mdl.tbl_Online_Form16.Form16_id = " + ddl_FinancialYear.SelectedValue + " AND ";
            where += "  dbo_mdl.tbl_Online_Form16.Status = 'APP' AND dbo_mdl.tbl_Online_Form16.Del_Sts = 'N' and dbo_mdl.tbl_Online_Form_16_File_Details.Status = 'APP' AND dbo_mdl.tbl_Online_Form_16_File_Details.Del_Sts = 'N'   order by Sequence ";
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

    private void BindDropdownData()
    {
        try
        {
            DataSet ds = objJob.Get_Online_Form16_Folder_Name();
            if (ds.Tables[0].Rows.Count > 0)
            {
                ddl_FinancialYear.Items.Clear();
                ddl_FinancialYear.Items.Add(new ListItem("Select Financial Year", "0"));
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    ddl_FinancialYear.Items.Add(new ListItem(dr["Financial_Year_Folder_Name"].ToString(), dr["Form16_id"].ToString()));
                }
            }
            else
            {
                ddl_FinancialYear.Items.Add(new ListItem("Select Financial Year", "0"));
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }


    #endregion

    #region Gridview Events

    protected void gd_job_details_list_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //int pagesize;
                //pagesize = gd_job_details_list.PageSize;
                //e.Row.Cells[2].Text = ((CurrentPage * pagesize) + e.Row.RowIndex + 1).ToString();
                HtmlAnchor a_LC = (HtmlAnchor)e.Row.FindControl("a_LC");
                Label lblFile_Name = (Label)e.Row.FindControl("lblFile_Name");
                Label Financial_Year_Folder_Name = (Label)e.Row.FindControl("lblFinancial_Year_Folder_Name");
                Label lblPartType = (Label)e.Row.FindControl("lblPartType");
                Label lbl_part = (Label)e.Row.FindControl("lbl_part");
                if (lblPartType.Text.Trim()== "Form 12BA" ||lblPartType.Text.Trim()== "Salary Breakup")
                {
                    lbl_part.Visible = false;
                }
                

                if (!String.IsNullOrEmpty(lblFile_Name.Text))
                {
                    a_LC.InnerText = "Click here to Download Form";
                    a_LC.HRef = ConfigurationManager.AppSettings["Form16"].ToString() + Financial_Year_Folder_Name.Text.ToString() + "/" + lblFile_Name.Text.ToString();
                }
                else
                {
                    a_LC.InnerText = "Not Available";
                }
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