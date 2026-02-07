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


public partial class Publish_MDL_E_Vendor_control_vendor_registration : VendorPortalAdminSession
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
                Bindgrid();
                Vendor_Type();
                Nature_of_Business();
                Get_Vendor_Status();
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

            bool sts = SecureQueryString.IsQueryStringSecure2(txt_search_in.Text.ToString());
            if (sts == false)
            {
                HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                return;
            }

            ds = objadmin.Get_vendor_List_Detail(bind_Grid_search());

            if (ds.Tables[0].Rows.Count > 0)
            {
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
    private void Vendor_Type()
    {
        try
        {
            ds = objmethod.Vendor_Type();
            ddl_vendor_type.Items.Clear();
            ddl_vendor_type.Items.Add(new ListItem("Select", "0"));
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr1 in ds.Tables[0].Rows)
                {
                    ddl_vendor_type.Items.Add(new ListItem(dr1["Vendor_type"].ToString(), dr1["Vendor_id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    private void Nature_of_Business()
    {
        try
        {
            ds = objuser.Nature_of_Business();
            ddl_nature_business.Items.Clear();
            ddl_nature_business.Items.Add(new ListItem("Select", "0"));
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr1 in ds.Tables[0].Rows)
                {
                    ddl_nature_business.Items.Add(new ListItem(dr1["NB_name"].ToString(), dr1["NB_id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    private void Get_Vendor_Status()
    {
        try
        {
            ds = objadmin.Get_Vendor_Status();
            ddl_vendor_sts.Items.Clear();
            ddl_vendor_sts.Items.Add(new ListItem("Select", "0"));
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr1 in ds.Tables[0].Rows)
                {
                    ddl_vendor_sts.Items.Add(new ListItem(dr1["vendor_status_name"].ToString(), dr1["vendor_status_id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    [System.Web.Services.WebMethod]
    public static string DateCheck(string sel_date, string follow_up_date)
    {
        string[] tempdate = sel_date.Split('/');
        string date1 = "";
        if (tempdate.Length == 3)
        {
            string dd = tempdate[0];
            string mm = tempdate[1];
            string yy = tempdate[2];
            yy = yy.Substring(0, 4);
            date1 = mm + "/" + dd + "/" + yy;
        }
        tempdate = follow_up_date.Split('/');
        string date2 = "";
        if (tempdate.Length == 3)
        {
            string dd = tempdate[0];
            string mm = tempdate[1];
            string yy = tempdate[2];
            yy = yy.Substring(0, 4);
            date2 = mm + "/" + dd + "/" + yy;
        }
        string msg = "";
        DateTime selDate = Convert.ToDateTime(date1);
        DateTime followUpDate = Convert.ToDateTime(date2);
        if (selDate < followUpDate)
        {
            msg = "Invalid date";

        }
        return msg;

    }
    protected void btn_search_Click(object sender, EventArgs e)
    {
        try
        {
            IsInputSecure();
            Bindgrid();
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

            Label lbl_login_vendor_id = (Label)e.Row.FindControl("lbl_login_vendor_id");
            Label lbl_vendor_status_name = (Label)e.Row.FindControl("lbl_vendor_status_name");
            Label lbl_action = (Label)e.Row.FindControl("lbl_action");
            Label lbl_Discrepancy_Status = (Label)e.Row.FindControl("lbl_Discrepancy_Status");
            HtmlAnchor hrefViewForm = (HtmlAnchor)e.Row.FindControl("hrefViewForm");
            HtmlAnchor hrefAction = (HtmlAnchor)e.Row.FindControl("hrefAction");
            Label lbl_Renew_Vendor_sts = (Label)e.Row.FindControl("lbl_Renew_Vendor_sts");

            if (lbl_Renew_Vendor_sts.Text.ToString() == "N")
            {
                hrefViewForm.HRef = "organization_information.aspx?vendor_id=" + vendor.Encode(lbl_login_vendor_id.Text.ToString());
            }
            else
            {
                hrefViewForm.HRef = "organization_information_ren.aspx?vendor_id=" + vendor.Encode(lbl_login_vendor_id.Text.ToString());
            }
          
            hrefAction.HRef = "Vendor_Certificate.aspx?id=" + vendor.Encode(lbl_login_vendor_id.Text.ToString());

            //if (lbl_vendor_status_name.Text == "Pending")
            //{
            //    lbl_action.Visible = true;
            //    hrefAction.Visible = false;
            //}

            //if (lbl_vendor_status_name.Text == "Completed")
            //{
            //    e.Row.BackColor = System.Drawing.Color.FromName("#A4BBE7");
            //}

            //if (lbl_Discrepancy_Status.Text == "Y")
            //{
            //    e.Row.BackColor = System.Drawing.Color.FromName("#ff0000");
            //}
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_download_excel_Click(object sender, EventArgs e)
    {
        try
        {
            //checkMemberSession();
            string Where = bind_Grid_search();
            ds = objadmin.Get_vendor_List_Detail(bind_Grid_search());
            string path = Server.MapPath(ConfigurationManager.AppSettings["VendorListFilePath"].ToString()) + "Vendor_List.xls";

            if (Directory.Exists(path))
            {
                foreach (string file in Directory.GetFiles(path))
                {
                    File.Delete(file);
                }
            }
            string str = DownloadToExcelData("Vendor_List.xls", "List of Vendor", "", ds);
            System.IO.StreamWriter oExcelWriter = System.IO.File.CreateText(Server.MapPath(ConfigurationManager.AppSettings["VendorListFilePath"].ToString()) + "Vendor_List.xls");
            oExcelWriter.WriteLine(str);
            oExcelWriter.Close();
            Response.Redirect(ConfigurationManager.AppSettings["VendorListFilePath"].ToString() + "Vendor_List.xls", false);

        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    public string bind_Grid_search()
    {
        string where = " Where ";
        try
        {
            // txt_row_start.Text = "1";

            if (ddl_search_in.SelectedValue.ToString() == "1")
            {
                where += "vendor_code like '%" + txt_search_in.Text.Trim().ToString() + "%'" + " and ";
            }
            else if (ddl_search_in.SelectedValue.ToString() == "2")
            {
                where += "login_vendor_company_name like '%" + txt_search_in.Text.Trim().ToString() + "%'" + " and ";
            }
            else if (ddl_search_in.SelectedValue.ToString() == "3")
            {
                where += "login_user_name like '%" + txt_search_in.Text.Trim().ToString() + "%'" + " and ";
            }
            if (ddl_vendor_type.SelectedIndex > 0)
            {
                where += "login_vendor_type=" + ddl_vendor_type.SelectedValue + " and ";
            }
            if (ddl_nature_business.SelectedIndex > 0)
            {
                where += "login_vendor_nature_of_business like '%" + ddl_nature_business.SelectedValue.ToString() + "%'" + " and ";
            }
            if (!string.IsNullOrEmpty(txt_reg_from.Text.ToString()))
            {
                if (!string.IsNullOrEmpty(txt_reg_to.Text.ToString()))
                {
                    where += "convert(varchar(50),vendor_reg_date,103) between convert(varchar(50),'" + txt_reg_from.Text.ToString() + "',103) and convert(varchar(50),'" + txt_reg_to.Text.ToString() + "',103) and ";
                }
            }
            if (!string.IsNullOrEmpty(txt_exp_from.Text.ToString()))
            {
                if (!string.IsNullOrEmpty(txt_exp_to.Text.ToString()))
                {
                    where += "convert(varchar(50),vendor_exp_date,103) between convert(varchar(50),'" + txt_exp_from.Text.ToString() + "',103) and convert(varchar(50),'" + txt_exp_to.Text.ToString() + "',103) and ";
                }
            }
            if (ddl_vendor_sts.SelectedIndex > 0)
            {
                where += "vendor_reg_status=" + ddl_vendor_sts.SelectedValue + " and ";
            }

            where += " vendor_exp_date >=getdate()  and Active_Vendor_sts='Y' and login_user_cat <> 'ADM'   ";
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
        return where;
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

    private string DownloadToExcelData(string StrFileName, string StrFileHeader, string p_3, DataSet ds_VendorList)
    {
        try
        {
            int Index;
            int colspan = ds_VendorList.Tables[0].Rows.Count;
            string sTableStart = @"<HTML><BODY><br/><br/><br/><table cellpadding='3' border='1' cellspacing='3' width='100%'>";
            string sTableEnd = @"</table></BODY></HTML>";
            string sTHead = "<TR>";
            StringBuilder sTableData = new StringBuilder();

            sTHead += @"<TH vAlign=middle align=center> Sr.No</TH>";
            sTHead += @"<TH vAlign=middle align=center>Vendor Code</TH>";
            sTHead += @"<TH vAlign=middle align=center>Vendor Name</TH>";
            sTHead += @"<TH vAlign=middle align=center>Vendor Type</TH>";
            sTHead += @"<TH vAlign=middle align=center>Nature of Business</TH>";
            sTHead += @"<TH vAlign=middle align=center>Login Email</TH>";
            sTHead += @"<TH vAlign=middle align=center>Application Date</TH>";
            sTHead += @"<TH vAlign=middle align=center>Date of Registration</TH>";
            sTHead += @"<TH vAlign=middle align=center>Expiry Date</TH>";
            sTHead += @"<TH vAlign=middle align=center>Appointment Date</TH>";
            sTHead += @"<TH vAlign=middle align=center>Status</TH>";
            sTHead += @"</TR>";
            for (Index = 0; Index <= ds_VendorList.Tables[0].Rows.Count - 1; Index++)
            {


                sTableData.Append(@"<TR style='background:#FFFFFF'>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_VendorList.Tables[0].Rows[Index]["Sr_No"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_VendorList.Tables[0].Rows[Index]["vendor_code"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_VendorList.Tables[0].Rows[Index]["login_vendor_company_name"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_VendorList.Tables[0].Rows[Index]["Vendor_type"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_VendorList.Tables[0].Rows[Index]["na_names"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_VendorList.Tables[0].Rows[Index]["login_user_name"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_VendorList.Tables[0].Rows[Index]["vendor_reg_date"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_VendorList.Tables[0].Rows[Index]["login_after_reg_date"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_VendorList.Tables[0].Rows[Index]["vendor_exp_date"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_VendorList.Tables[0].Rows[Index]["Appointment_Date"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_VendorList.Tables[0].Rows[Index]["vendor_status_name"].ToString() + "</TD>");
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

    private void IsInputSecure()
    {
        bool Is_txt_search_inSecure = SecureQueryString.IsQueryStringSecure2(txt_search_in.Text.ToString());
        if (Is_txt_search_inSecure == false)
        {
            HttpContext.Current.Response.Redirect("~/Error.aspx", false);
            return;
        }

        bool Is_txt_reg_fromSecure = SecureQueryString.IsQueryStringSecure(txt_reg_from.Text.ToString());
        if (Is_txt_reg_fromSecure == false)
        {
            HttpContext.Current.Response.Redirect("~/Error.aspx", false);
            return;
        }
        bool Is_txt_reg_toSecure = SecureQueryString.IsQueryStringSecure(txt_reg_to.Text.ToString());
        if (Is_txt_reg_toSecure == false)
        {
            HttpContext.Current.Response.Redirect("~/Error.aspx", false);
            return;
        }

        bool Is_txt_exp_fromSecure = SecureQueryString.IsQueryStringSecure(txt_exp_from.Text.ToString());
        if (Is_txt_exp_fromSecure == false)
        {
            HttpContext.Current.Response.Redirect("~/Error.aspx", false);
            return;
        }

        bool Is_txt_exp_toSecure = SecureQueryString.IsQueryStringSecure(txt_exp_to.Text.ToString());
        if (Is_txt_exp_toSecure == false)
        {
            HttpContext.Current.Response.Redirect("~/Error.aspx", false);
            return;
        }

    }
}