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
using System.Text;

public partial class OnlinePortal_Control_LifeCertificateList : OnlinePortalAdminSession
{
    #region Object Declaration
    jobportal objdal = new jobportal();
    IOnline_AdminLogin objJob = new Online_AdminLogin();
    IOnlinePortal_User objOnlinePortal = new OnlinePortal_User();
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
                    Bindgrid();
                }
                else
                {
                    Session.Clear();
                    Session.Abandon();
                    Response.Redirect("Logout.aspx", false);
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
            #region Sql Injection for Input Field
            if (SecureQueryString.IsQueryStringSecure(txt_search.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            #endregion
            string Where = Search();
            DataSet ds = objOnlinePortal.Online_Get_Life_Certificate_where(Where);
            datetails.Visible = true;
            lbl_count.Text = "Total Search Count" + " : " + ds.Tables[0].Rows.Count.ToString();
            _PageDataSource.DataSource = ds.Tables[0].DefaultView;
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
            where = " WHERE tbl_Online_life_cerificate_year_wise.Del_sts='N' AND  tbl_Online_life_cerificate_year_wise.Status='APP' and tbl_Online_user_registration.Del_sts='N' AND  tbl_Online_user_registration.Status='APP' ";
            try
            {
                if (!string.IsNullOrEmpty(txt_search.Text.ToString()))
                {
                    where += "  AND Employee_id LIKE '%" + txt_search.Text.ToString().Trim() + "%'  ";
                }
                if (ddl_LifeCertificate.SelectedValue.ToString() != "0")
                {
                    where += "  AND Approval_sts LIKE '%" + ddl_LifeCertificate.SelectedValue.ToString() + "%'  ";
                }
            }
            catch (Exception ex)
            {
                showError(ex.ToString());
            }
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

    protected void lbtn_response_Click(object sender, EventArgs e)
    {
        try
        {
            string id = ((LinkButton)sender).CommandArgument.ToString();
            Response.Redirect("Apprentice_ResponseDetails.aspx?id=" + objdal.Encode(id.ToString()), false);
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
            if (e.Row.RowType == DataControlRowType.Header)
            {

                ((CheckBox)e.Row.FindControl("cbSelectAll")).Attributes.Add("onclick", "javascript:CheckAll('" +
                        ((CheckBox)e.Row.FindControl("cbSelectAll")).ClientID + "')");
            }

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HtmlAnchor a_Life_Certificate_File_name = (HtmlAnchor)e.Row.FindControl("a_Life_Certificate_File_name");
                Label lblLife_Certificate_File_name = (Label)e.Row.FindControl("lblLife_Certificate_File_name");

                Label lblApproval_msg = (Label)e.Row.FindControl("lblApproval_msg");
                Label lblApproval_sts = (Label)e.Row.FindControl("lblApproval_sts");
                Label lblAdmin_approval_rejection_date = (Label)e.Row.FindControl("lblAdmin_approval_rejection_date");
                Label lblLife_Certificate_upload_year = (Label)e.Row.FindControl("lblLife_Certificate_upload_year");
                Label lblRemark = (Label)e.Row.FindControl("lblRemark");
                

                if (!String.IsNullOrEmpty(lblLife_Certificate_File_name.Text))
                {
                    a_Life_Certificate_File_name.HRef = ConfigurationManager.AppSettings["Life_Certificate"].ToString() + lblLife_Certificate_upload_year.Text.ToString().Trim() + "/" + lblLife_Certificate_File_name.Text.ToString();
                }
                if (lblApproval_sts.Text == "Y")
                {
                    lblRemark.Text = "NA";
                    lblApproval_msg.Text = "Approved by HR Dept. <br> Date : " + lblAdmin_approval_rejection_date.Text.ToString() + "";
                    e.Row.Attributes.Add("name", "accept");
                }
                else if (lblApproval_sts.Text == "R")
                {
                    if (string.IsNullOrEmpty(lblRemark.Text))
                    {
                        lblRemark.Text = "NA";
                    }
                    lblApproval_msg.Text = "Rejected by HR Dept.<br> Date : " + lblAdmin_approval_rejection_date.Text.ToString() + "";
                    e.Row.Attributes.Add("name", "reject");
                }
                else
                {
                    lblRemark.Text = "NA";
                    lblApproval_msg.Text = "Pending with HR Dept.";
                    e.Row.Attributes.Add("name", "noaction");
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

    private string strCheckBoxId(GridView gd_job_details_list)
    {
        string id = "";
        try
        {
            int Count = gd_job_details_list.Rows.Count;
            int ch = 0;
            foreach (GridViewRow gvrow in gd_job_details_list.Rows)
            {
                CheckBox chk = (CheckBox)gvrow.FindControl("chk");
                if (chk.Checked)
                {
                    ch++;
                    if (id.Equals(""))
                    {
                        Label lbl_id = (Label)gvrow.FindControl("lblLife_certificate_ID");
                        string p_id = lbl_id.Text;
                        id = "" + p_id + "";
                    }
                    else
                    {
                        Label lbl_id = (Label)gvrow.FindControl("lblLife_certificate_ID");
                        string p_id = lbl_id.Text;

                        id = id + "," + p_id + "";
                    }
                }
            }
            if (ch == Count)
            {
                if (gd_job_details_list.PageIndex != 0)
                {
                    gd_job_details_list.PageIndex = gd_job_details_list.PageIndex - 1;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return id;
    }
    protected void btn_App_LC_Click(object sender, EventArgs e)
    {
        try
        {
            string ids = strCheckBoxId(gd_job_details_list);
            if (ids != "")
            {
                object[] Data = new object[5];
                Data[0] = ids.ToString();
                Data[1] = "Y";
                Data[2] = DBNull.Value;
                Data[3] = IpAddress();
                string Success = objJob.Online_update_AppRejLifeCertificate_YearWise(Data);
                if (Success == "1")
                {

                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = "Record(s) Approved for Approval of Life Certificate!";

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
    protected void btn_Rej_LC_Click(object sender, EventArgs e)
    {
        try
        {
            string ids = strCheckBoxId(gd_job_details_list);
            if (ids != "")
            {
                object[] Data = new object[2];
                Data[0] = ids.ToString();
                Data[1] = "R";
                Data[2] = txtRemark.Text.ToString();
                Data[3] = IpAddress();
                string Success = objJob.Online_update_AppRejLifeCertificate_YearWise(Data);
                if (Success == "1")
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Record(s) Rejected for Approval of Life Certificate!";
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
        return Microsoft.Security.Application.Encoder.HtmlEncode(str);
    }
    private bool Check_SQL_Injection()
    {
        string query_str = Request.QueryString.ToString();
        bool sts = SecureQueryString.IsQueryStringSecure(query_str);
        return sts;
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            string ids = strCheckBoxId(gd_job_details_list);
            if (!string.IsNullOrEmpty(ids))
            {
                object[] Data = new object[5];
                Data[0] = ids.ToString();
                Data[1] = "R";
                Data[2] = txtRemark.Text.ToString();
                Data[3] = IpAddress();
                string Success = objJob.Online_update_AppRejLifeCertificate_YearWise(Data);
                if (Success == "1")
                {
                    txtRemark.Text = string.Empty;
                    Bindgrid();
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Record(s) Rejected for Approval of Life Certificate!";
                }
            }
            else
            {
                lblMessage.Visible = true;
                lblMessage.ForeColor = Color.Maroon;
                lblMessage.Text = " Records not Rejected.";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void lbtn_download_excel_Click(object sender, EventArgs e)
    {
        try
        {
            string Where = Search();
            DataSet ds = objOnlinePortal.Online_Get_Life_Certificate_where(Where);
            string path = Server.MapPath(ConfigurationManager.AppSettings["OnlinePortal_Uploadfiles"].ToString()) + "LifeCertificateList.xls";
            if (Directory.Exists(path))
            {
                foreach (string file in Directory.GetFiles(path))
                {
                    File.Delete(file);
                }
            }
            string str = DownloadToExcelData("LifeCertificateList.xls", "Life Certificate List", ds);
            System.IO.StreamWriter oExcelWriter = System.IO.File.CreateText(Server.MapPath(ConfigurationManager.AppSettings["OnlinePortal_Uploadfiles"].ToString()) + "LifeCertificateList.xls");
            oExcelWriter.WriteLine(str);
            oExcelWriter.Close();
            Response.Redirect(ConfigurationManager.AppSettings["OnlinePortal_Uploadfiles"].ToString() + "LifeCertificateList.xls", false);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }


    private string DownloadToExcelData(string StrFileName, string StrFileHeader, DataSet ds)
    {
        try
        {
            int Index;
            int colspan = ds.Tables[0].Rows.Count;
            string sTableStart = @"<HTML><BODY><table cellpadding='3' border='1' cellspacing='3' width='100%'>";
            string sTableEnd = @"</table></BODY></HTML>";
            string sTHead = "<TR>";
            StringBuilder sTableData = new StringBuilder();

            sTHead += @"<TH vAlign=middle align=left> Sr.No</TH>";
            sTHead += @"<TH vAlign=middle align=left> Employee Id Code</TH>";
            sTHead += @"<TH vAlign=,middle align=left>Name</TH> ";
            sTHead += @"<TH vAlign=middle align=left>Email ID</TH>";
            sTHead += @"<TH vAlign=middle align=left>Mobile No</TH>";
            sTHead += @"<TH vAlign=middle align=left>Year</TH>";
            sTHead += @"<TH vAlign=middle align=left>Remark</TH>";
            sTHead += @"<TH vAlign=middle align=left>Life Certificate Approval Status by HR Dept.</TH>";
            sTHead += @"</TR>";
            for (Index = 0; Index <= ds.Tables[0].Rows.Count - 1; Index++)
            {
                int Index1 = Index + 1;
                sTableData.Append(@"<TR style='background:#FFFFFF'>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + Index1 + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Employee_Id"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Full_Name"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["primary_email"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["mobile_no"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Life_Certificate_upload_year"].ToString() + "</TD>");

                string Remark = ds.Tables[0].Rows[Index]["Remark"].ToString();
                string LCAR_sts = "";


                if (ds.Tables[0].Rows[Index]["Approval_sts"].ToString().Trim() == "Y")
                {
                    Remark = "NA";
                    LCAR_sts = "Approved by HR Dept. <br> Date : " + ds.Tables[0].Rows[Index]["Admin_approval_rejection_date"].ToString() + "";
                }
                else if (ds.Tables[0].Rows[Index]["Approval_sts"].ToString().Trim() == "R")
                {
                    if (string.IsNullOrEmpty(ds.Tables[0].Rows[Index]["Remark"].ToString()))
                    {
                        Remark = "NA";
                    }
                    LCAR_sts= "Rejected by HR Dept.<br> Date : " + ds.Tables[0].Rows[Index]["Admin_approval_rejection_date"].ToString() + "";
                }
                else
                {
                    Remark = "NA";
                    LCAR_sts = "Pending with HR Dept.";
                }
                sTableData.Append(@"<TD vAlign=middle align=left>" + Remark + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + LCAR_sts + "</TD>");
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
            showError(ex.ToString());
            return "0";
        }
    }
}