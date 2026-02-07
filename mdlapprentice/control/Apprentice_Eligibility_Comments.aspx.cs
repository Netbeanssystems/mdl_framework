using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using System.Text;
using System.Web.UI.HtmlControls;
using System.IO;
using ServiceProvider;
public partial class MDLApprentice_control_Apprentice_Eligibility_Comments : ApprenticePortalAdminSession
{
    jobportal objdal = new jobportal();
    IApp_User objApp = new App_User();
    protected void Page_Load(object sender, EventArgs e)
    {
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
    public void showError(string error)
    {
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");

    }
    protected void gd_job_response_list_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                int pagesize;
                pagesize = gd_job_response_list.PageSize;
                Label lblid = (Label)e.Row.FindControl("lblid");
                Label lblregid = (Label)e.Row.FindControl("lblregid");
                HtmlAnchor hrefFile = (HtmlAnchor)e.Row.FindControl("hrefFile");
                hrefFile.HRef = "Apprentice_Preview.aspx?reg_id=" + objdal.Encode(lblregid.Text.ToString()) + "&id=" + objdal.Encode(lblid.Text.ToString());


                Label lbl_IsAccepted = (Label)e.Row.FindControl("lbl_IsAccepted");
                Label lbl_IsAccepted_Status = (Label)e.Row.FindControl("lbl_IsAccepted_Status");

                if (lbl_IsAccepted.Text.ToString() == "Y")
                {
                    lbl_IsAccepted_Status.Text = "Accepted";
                    e.Row.Attributes.Add("name", "accept");

                }
                else if (lbl_IsAccepted.Text.ToString() == "R")
                {
                    lbl_IsAccepted_Status.Text = "Rejected";
                    e.Row.Attributes.Add("name", "reject");
                }
                else
                {
                    lbl_IsAccepted_Status.Text = "NA";
                    e.Row.Attributes.Add("name", "noaction");
                }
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
            DataSet ds_GetResponse = objApp.App_GetApplicantFeesDetails(WhereClause());
            if (ds_GetResponse.Tables[0].Rows.Count > 0)
            {
                string path = Server.MapPath(ConfigurationManager.AppSettings["WtUserNamePwdFile"].ToString()) + "Eligible-Candidates.xls";

                if (Directory.Exists(path))
                {
                    foreach (string file in Directory.GetFiles(path))
                    {
                        File.Delete(file);
                    }
                }
                string str = DownloadToExcelData("Eligible-Candidates.xls", "List of Eligible Candidates", "", ds_GetResponse);
                System.IO.StreamWriter oExcelWriter = System.IO.File.CreateText(Server.MapPath(ConfigurationManager.AppSettings["WtUserNamePwdFile"].ToString()) + "Eligible-Candidates.xls");
                oExcelWriter.WriteLine(str);
                oExcelWriter.Close();
                Response.Redirect(ConfigurationManager.AppSettings["WtUserNamePwdFile"].ToString() + "Eligible-Candidates.xls", false);

            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void btn_submit_Click(object sender, EventArgs e)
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
    public string WhereClause()
    {
        string where = " where ";
        try
        {
            where += " dbo_mdl.tbl_App_post_job.Id=" + objdal.Decode(Request.QueryString["id"]) + " and tbl_App_Job_Applicants.Status = 'APP' and tbl_App_Job_Applicants.Del_Sts = 'N' and tbl_App_Job_Applicants.IsCompleted='C'   ";
            if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() != "0")
            {
                if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "1")
                {
                    where += " and tbl_App_Job_Applicants.IsAccepted='R'  ";
                }
                else if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "2")
                {
                    where += " and tbl_App_Job_Applicants.IsAccepted='Y'  ";

                }
                else if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "3")
                {
                    where += " and tbl_App_Job_Applicants.sh_wt='Y'  ";
                }
                else if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "4")
                {
                    where += " and tbl_App_Job_Applicants.sh_PI='Y'  ";
                }
                else if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "5")
                {
                    where += " and tbl_App_user_registration.Person_With_Disability='Y'  ";
                }
                else if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "6")
                {
                    where += " and tbl_App_user_registration.gender='Male'  ";
                }
                else if (ddlsearchbyAcceptanceStatus.SelectedValue.ToString() == "7")
                {
                    where += " and tbl_App_user_registration.gender='Female'  ";
                }
            }
            if (ddlcategory.SelectedValue.ToString() != "Select")
            {
                where += " and tbl_App_user_registration.Category='" + ddlcategory.SelectedItem.Text.ToString() + "'  ";
            }
            #region From & To Date

            if (!string.IsNullOrEmpty(txtFrom_date.Text) && string.IsNullOrEmpty(txtTo_date.Text))
            {
                where += " and convert(datetime,convert(varchar(50),tbl_App_user_registration.Added_On,103),103)=convert(datetime,convert(varchar(50),'" + txtFrom_date.Text.ToString() + "',103),103)  ";
            }
            if (string.IsNullOrEmpty(txtFrom_date.Text) && !string.IsNullOrEmpty(txtTo_date.Text))
            {
                where += " and convert(datetime,convert(varchar(50),tbl_App_user_registration.Added_On,103),103)=convert(datetime,convert(varchar(50),'" + txtTo_date.Text.ToString() + "',103),103)  ";
            }
            if (!string.IsNullOrEmpty(txtFrom_date.Text) && !string.IsNullOrEmpty(txtTo_date.Text))
            {
                where += " and convert(datetime,convert(varchar(50),tbl_App_user_registration.Added_On,103),103)>= convert(datetime,convert(varchar(50),'" + txtFrom_date.Text.ToString() + "',103),103) and convert(datetime,convert(varchar(50),tbl_App_user_registration.Added_On,103),103)<= convert(datetime,convert(varchar(50),'" + txtTo_date.Text.ToString() + "',103),103)  ";
            }
            #endregion
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return where;
    }
    protected void lbtnback_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("Apprentice_JobList.aspx", false);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private string DownloadToExcelData(string StrFileName, string StrFileHeader, string p_3, DataSet ds_GetResponse)
    {
        try
        {
            int Index;
            int colspan = ds_GetResponse.Tables[0].Rows.Count;
            //  string sTableStart = @"<HTML><BODY><br/><br/><br/><table cellpadding='3' cellspacing='3' width='100%'  border='1' style='border-bottom: 1px solid #DDDDDD; padding: 7px; background: #fbfbfb;font-weight: normal;'>";
            string sTableStart = @"<HTML><BODY><br/><br/><br/><table cellpadding='3' cellspacing='3' width='100%'  border='1' style='border-bottom: 1px solid #DDDDDD; padding: 7px; background: #fbfbfb;font-weight: normal;'>";
            string sTableEnd = @"</table></BODY></HTML>";
            string sTHead = "<TR>";
            StringBuilder sTableData = new StringBuilder();

            sTHead += @"<TH vAlign=middle align=center> Sr.No</TH>";
            sTHead += @"<TH vAlign=middle align=center>Candidate Full Name</TH>";
            sTHead += @"<TH vAlign=middle align=center>Job Registration Number</TH>";
            sTHead += @"<TH vAlign=middle align=center>Gender</TH>";
            sTHead += @"<TH vAlign=middle align=center>Category</TH>";

            sTHead += @"<TH vAlign=middle align=center>HR Scrutiny Comments</TH>";
            sTHead += @"<TH vAlign=middle align=center>Technical Scrutiny Comments</TH>";
            //
            sTHead += @"<TH vAlign=middle align=center>Standard Comments By HR/Admin</TH>";
            sTHead += @"<TH vAlign=middle align=center>TechnicalScrutinyComments By Technical Panal</TH>";
            sTHead += @"<TH vAlign=middle align=center>Standard Comments By Tech Panal</TH>";
            sTHead += @"<TH vAlign=middle align=center>Accept Status</TH>";

            //


            sTHead += @"</TR>";
            for (Index = 0; Index <= ds_GetResponse.Tables[0].Rows.Count - 1; Index++)
            {
                int Index1 = Index + 1;
                string FullName = ds_GetResponse.Tables[0].Rows[Index]["salutation"].ToString() + " " + ds_GetResponse.Tables[0].Rows[Index]["first_name"].ToString() + " " + ds_GetResponse.Tables[0].Rows[Index]["middle_name"].ToString() + " " + ds_GetResponse.Tables[0].Rows[Index]["last_name"].ToString();
                sTableData.Append(@"<TR style='background:#FFFFFF'>");

                sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + Index1 + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + FullName + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Job_reg_No"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["gender"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["Category"].ToString() + "</TD>");

                if (!string.IsNullOrEmpty(ds_GetResponse.Tables[0].Rows[Index]["comment"].ToString()))
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["comment"].ToString() + "</TD>");
                }
                else
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "NA" + "</TD>");
                }
                if (!string.IsNullOrEmpty(ds_GetResponse.Tables[0].Rows[Index]["technical_comment"].ToString()))
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["technical_comment"].ToString() + "</TD>");
                }
                else
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "NA" + "</TD>");
                }


                if (!string.IsNullOrEmpty(ds_GetResponse.Tables[0].Rows[Index]["stdComment_name"].ToString()))
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["stdComment_name"].ToString() + "</TD>");
                }
                else
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "NA" + "</TD>");
                }
                if (!string.IsNullOrEmpty(ds_GetResponse.Tables[0].Rows[Index]["techComment"].ToString()))
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["techComment"].ToString() + "</TD>");
                }
                else
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "NA" + "</TD>");
                }
                if (!string.IsNullOrEmpty(ds_GetResponse.Tables[0].Rows[Index]["techStandard_comment_name"].ToString()))
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + ds_GetResponse.Tables[0].Rows[Index]["techStandard_comment_name"].ToString() + "</TD>");
                }
                else
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "NA" + "</TD>");
                }

                if (ds_GetResponse.Tables[0].Rows[Index]["IsAccepted"].ToString() == "Y")
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>Accepted</TD>");
                }
                else if (ds_GetResponse.Tables[0].Rows[Index]["IsAccepted"].ToString() == "R")
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>Rejected</TD>");
                }
                else
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + "NA" + "</TD>");
                }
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
    #endregion
    private void Bindgrid()
    {
        try
        {
            DataSet ds = objApp.App_GetApplicantFeesDetails(WhereClause());

            lblMessage.Visible = false;
            tbl_download.Visible = true;
            tblPaging.Visible = true;
            _PageDataSource.DataSource = ds.Tables[0].DefaultView;
            _PageDataSource.AllowPaging = true;
            _PageDataSource.PageSize = gd_job_response_list.PageSize;
            _PageDataSource.CurrentPageIndex = CurrentPage;
            _PageDataSource.CurrentPageIndex = CurrentPage;
            ViewState["TotalPages"] = _PageDataSource.PageCount;

            this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
            this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
            this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
            this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
            this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
            gd_job_response_list.DataSource = _PageDataSource;
            gd_job_response_list.DataBind();
            gd_job_response_list.Visible = true;
            doPaging();
            if (_PageDataSource.PageCount == 1)
            {
                dlPaging.Visible = false;
            }

            if (ds.Tables[0].Rows.Count > 0)
            {
            }
            else
            {
                lblMessage.Visible = true;
                lblMessage.ForeColor = Color.Maroon;
                lblMessage.Text = "No Record(s) Found.";
                tbl_download.Visible = false;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
}