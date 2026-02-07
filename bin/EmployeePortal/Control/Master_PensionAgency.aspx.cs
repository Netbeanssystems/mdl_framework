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

public partial class EmployeePortal_Control_Master_PensionAgency : EmployeePortalAdminSession
{
    #region Object Declaration
    IEmployee_AdminLogin objEmp = new Employee_Admin();
    jobportal objdal = new jobportal();
    #endregion

    #region page_load
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {               
                if (!string.IsNullOrEmpty(Request.QueryString["Id"]))
                {
                    ShowData(Request.QueryString["Id"]);
                }
                Bindgrid();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    #endregion

    #region BindGrid
    private void Bindgrid()
    {
        try
        {
            DataSet ds = new DataSet();
            ds = objEmp.Employee_Bind_PensionAgencyList();
            lbl_count.Text = "Total Search Count" + " : " + ds.Tables[0].Rows.Count.ToString();
            _PageDataSource.DataSource = ds.Tables[0].DefaultView;
            _PageDataSource.AllowPaging = true;
            _PageDataSource.PageSize = gd_agency.PageSize;
            _PageDataSource.CurrentPageIndex = CurrentPage;
            _PageDataSource.CurrentPageIndex = CurrentPage;
            ViewState["TotalPages"] = _PageDataSource.PageCount;
            this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
            this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
            this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
            this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
            this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
            gd_agency.DataSource = _PageDataSource;
            gd_agency.DataBind();
            gd_agency.Visible = true;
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

    #region ShowData
    private void ShowData(string Id)
    {
        try
        {
            DataSet ds = objEmp.GetPensionAgencybyID(Convert.ToInt32(Id.ToString()));
            if (ds.Tables[0].Rows.Count > 0)
            {
                txtAgency.Text = ds.Tables[0].Rows[0]["Agency_name"].ToString();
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

    #region Approve/Block/Delete
    private string strCheckBoxId(GridView gd_agency)
    {
        string id = "";
        try
        {
            int Count = gd_agency.Rows.Count;
            int ch = 0;
            foreach (GridViewRow gvrow in gd_agency.Rows)
            {
                CheckBox chk = (CheckBox)gvrow.FindControl("chk");
                if (chk.Checked)
                {
                    ch++;
                    if (id.Equals(""))
                    {
                        Label lbl_id = (Label)gvrow.FindControl("lblreg_Id");
                        string p_id = lbl_id.Text;
                        id = "" + p_id + "";
                    }
                    else
                    {
                        Label lbl_id = (Label)gvrow.FindControl("lblreg_Id");
                        string p_id = lbl_id.Text;

                        id = id + "," + p_id + "";
                    }
                }
            }
            if (ch == Count)
            {
                if (gd_agency.PageIndex != 0)
                {
                    gd_agency.PageIndex = gd_agency.PageIndex - 1;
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
        string ids = strCheckBoxId(gd_agency);
        if (ids != "")
        {
            object[] Data = new object[2];
            Data[0] = ids.ToString();
            Data[1] = "APP";
            string Success = objEmp.Employee_UpdateAgency_AppBlkDel_Data(Data);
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

    protected void btn_block_Click(object sender, EventArgs e)
    {
        string ids = strCheckBoxId(gd_agency);
        if (ids != "")
        {
            object[] Data = new object[2];
            Data[0] = ids.ToString();
            Data[1] = "BLK";
            string Success = objEmp.Employee_UpdateAgency_AppBlkDel_Data(Data);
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
                lblMessage.Text = " Records not Approved.";
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('Please select atleast one record');", true);
        }
        Bindgrid();
    }

    protected void btn_delete_Click(object sender, EventArgs e)
    {
        string ids = strCheckBoxId(gd_agency);
        if (ids != "")
        {
            object[] Data = new object[2];
            Data[0] = ids.ToString();
            Data[1] = "Delete";
            string Success = objEmp.Employee_UpdateAgency_AppBlkDel_Data(Data);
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
                lblMessage.Text = " Records not Approved.";
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('Please select atleast one record');", true);
        }
        Bindgrid();
    }
    #endregion

    #region btn_click
    protected void btn_Add_Click(object sender, EventArgs e)
    {
        object[] insertdata = new object[4];
        if (!string.IsNullOrEmpty(txtAgency.Text))
        {
            try
            {
                if (Request.QueryString["Id"] != null)
                {
                    insertdata[0] = Request.QueryString["Id"].ToString();
                }
                else
                {
                    insertdata[0] = DBNull.Value;
                }
                insertdata[1] = xssFilter(txtAgency.Text.Trim(' '));
                insertdata[2] = "1";
                insertdata[3] = IpAddress();
                string str = objEmp.UpdatePensionAgency(insertdata);
                if (!string.IsNullOrEmpty(str))
                {
                    if (str == "0")
                    {
                        lblMessage.Text = "Agency Inserted Successfully.";
                        txtAgency.Text = string.Empty;                        
                    }
                    else
                    {
                        lblMessage.Text = "Agency Updated Successfully.";
                        Response.Redirect("Master_PensionAgency.aspx", false);                        
                    }
                }

                Bindgrid();
            }
            catch (Exception ex)
            {
                showError(ex.ToString());
            }
        }
        else
        {
            lblMessage.Text = "";
        }
    }

    protected void lbtn_Edit_Click(object sender, EventArgs e)
    {
        try
        {
            Int64 Id = Convert.ToInt64(((LinkButton)sender).CommandArgument);
            Response.Redirect("Master_PensionAgency.aspx?Id=" + Id.ToString());
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    #endregion

    protected void gd_agency_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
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

   
}