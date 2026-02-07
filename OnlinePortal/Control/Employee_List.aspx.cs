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

public partial class OnlinePortal_Control_Employee_List : OnlinePortalAdminSession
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
            #region Sql Injection for Input Field
            //if (SecureQueryString.IsQueryStringSecure(txt_search.Text.ToString()) == false)
            //{
            //    Response.Redirect("../Error.aspx", false);
            //    Context.ApplicationInstance.CompleteRequest();
            //    return;
            //}
            #endregion
            string Where = Search();
            DataSet ds = objJob.Online_GetEmployeeDetailsByWhereClause(Where);
           
     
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

            if (!string.IsNullOrEmpty(txt_EmployeeID.Text.ToString()))
            {
                where += " dbo_mdl.tbl_Online_user_registration.Employee_Id like '%" + xssFilter(txt_EmployeeID.Text.ToString()).Trim() + "%' and  ";
            }
            if (!string.IsNullOrEmpty(txt_DateOfRetirement.Text.ToString()))
            {
                where += " convert(varchar(20),dbo_mdl.tbl_Online_user_registration.DateOfRetirement,103) ='" + xssFilter(txt_DateOfRetirement.Text.ToString()).Trim() + "' and  ";
            }
            if (!string.IsNullOrEmpty(txt_EmailId.Text.ToString()))
            {
                where += " dbo_mdl.tbl_Online_user_registration.primary_email like '%" + xssFilter(txt_EmailId.Text.ToString()).Trim() + "%' and  ";
            }
            if (!string.IsNullOrEmpty(txt_MobileNo.Text.ToString()))
            {
                where += " dbo_mdl.tbl_Online_user_registration.mobile_no like '%" + xssFilter(txt_MobileNo.Text.ToString()).Trim() + "%' and  ";
            }
            if (!string.IsNullOrEmpty(txt_FirstName.Text.ToString()))
            {
                where += " dbo_mdl.tbl_Online_user_registration.first_name like '%" + xssFilter(txt_FirstName.Text.ToString()).Trim() + "%' and  ";
            }
            if (!string.IsNullOrEmpty(txt_MiddleName.Text.ToString()))
            {
                where += " dbo_mdl.tbl_Online_user_registration.middle_name like '%" + xssFilter(txt_MiddleName.Text.ToString()).Trim() + "%' and  ";
            }
            if (!string.IsNullOrEmpty(txt_LastName.Text.ToString()))
            {
                where += " dbo_mdl.tbl_Online_user_registration.last_name like '%" + xssFilter(txt_LastName.Text.ToString()).Trim() + "%' and  ";
            }

            if (ddl_Search_Criteria.SelectedValue.ToString()!="0")
            {
                if (ddl_Search_Criteria.SelectedValue.ToString()== "1")
                {
                    where += " dbo_mdl.tbl_Online_user_registration.UpdateRequest ='Y' and  ";
                }
                if (ddl_Search_Criteria.SelectedValue.ToString() == "4")
                {
                    where += " dbo_mdl.tbl_Online_user_registration.UpdateRequest ='R' and  ";
                }
                else if (ddl_Search_Criteria.SelectedValue.ToString() == "2")
                {
                    where += " dbo_mdl.tbl_Online_user_registration.Category = 'Y' and  ";
                }
                else if (ddl_Search_Criteria.SelectedValue.ToString() == "3")
                {
                    where += " dbo_mdl.tbl_Online_user_registration.Category = 'N' and  ";
                }

            }

            //if (!string.IsNullOrEmpty(txt_search.Text.ToString()))
            //{
            //    where += " dbo_mdl.tbl_Online_user_registration.PensionID like '%" + xssFilter(txt_search.Text.ToString()).Trim() + "%' OR ";
            //    where += " dbo_mdl.tbl_Online_user_registration.Employee_Id like '%" + xssFilter(txt_search.Text.ToString()).Trim() + "%' OR ";
            //    where += "  dbo_mdl.tbl_Online_user_registration.first_name like '%" + xssFilter(txt_search.Text.ToString()).Trim() + "%' OR ";
            //    where += "  dbo_mdl.tbl_Online_user_registration.middle_name like '%" + xssFilter(txt_search.Text.ToString()).Trim() + "%' OR ";
            //    where += "  dbo_mdl.tbl_Online_user_registration.last_name like '%" + xssFilter(txt_search.Text.ToString()).Trim() + "%' AND ";
            //}

            where += " dbo_mdl.tbl_Online_user_registration.Del_Sts='N' ";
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

    protected void lbtn_download_excel_Click(object sender, EventArgs e)
    {
        try
        {
            string Where = Search();
            DataSet ds = objJob.Online_GetEmployeeDetailsByWhereClause(Where);
            string path = Server.MapPath(ConfigurationManager.AppSettings["OnlinePortal_Uploadfiles"].ToString()) + "Employee_List.xls";
            if (Directory.Exists(path))
            {
                foreach (string file in Directory.GetFiles(path))
                {
                    File.Delete(file);
                }
            }
            string str = DownloadToExcelData("Employee_List.xls", "Employee List", ds);
            System.IO.StreamWriter oExcelWriter = System.IO.File.CreateText(Server.MapPath(ConfigurationManager.AppSettings["OnlinePortal_Uploadfiles"].ToString()) + "Employee_List.xls");
            oExcelWriter.WriteLine(str);
            oExcelWriter.Close();
            Response.Redirect(ConfigurationManager.AppSettings["OnlinePortal_Uploadfiles"].ToString() + "Employee_List.xls", false);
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
            if (e.CommandName.Equals("View"))
            {
                int reg_Id = Convert.ToInt32(e.CommandArgument.ToString());
                Response.Redirect("Create_Employee.aspx?pkid=" + objdal.Encode(reg_Id.ToString()), false);
            }

            //if (e.CommandName.Equals("download"))
            //{
            //    int reg_Id = Convert.ToInt32(e.CommandArgument.ToString());
            //    Response.Redirect("LC.aspx?pkid=" + objdal.Encode(reg_Id.ToString()), false);
            //}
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
                HtmlAnchor a_LC = (HtmlAnchor)e.Row.FindControl("a_LC");
                Label lbl_Life_Cert_FileName = (Label)e.Row.FindControl("lbl_Life_Cert_FileName");
                Label lblContactDetailsUpdate = (Label)e.Row.FindControl("lblContactDetailsUpdate");
                Label lbl_Life_Cert_IsApproved = (Label)e.Row.FindControl("lbl_Life_Cert_IsApproved");
                Label lblAdminActionOn = (Label)e.Row.FindControl("lblAdminActionOn");
                Label lblUpdate_Request_Date = (Label)e.Row.FindControl("lblUpdate_Request_Date");
                Label lblUpdate_Request_Adm_Action_Date = (Label)e.Row.FindControl("lblUpdate_Request_Adm_Action_Date");

                Label lbl_Self_Expire_sts = (Label)e.Row.FindControl("lbl_Self_Expire_sts");
                Label lbl_Spouse_Expire_sts = (Label)e.Row.FindControl("lbl_Spouse_Expire_sts");

                if (lbl_Self_Expire_sts.Text=="Y")
                {
                    lbl_Self_Expire_sts.Text = "Yes";
                }
                else
                {
                    lbl_Self_Expire_sts.Text = "No";
                }

                if (lbl_Spouse_Expire_sts.Text == "Y")
                {
                    lbl_Spouse_Expire_sts.Text = "Yes";
                }
                else
                {
                    lbl_Spouse_Expire_sts.Text = "No";
                }


                if (!String.IsNullOrEmpty(lbl_Life_Cert_FileName.Text))
                {
                    a_LC.InnerText = "View Life Certificate";
                    a_LC.HRef = ConfigurationManager.AppSettings["RetiredExecutivePension"].ToString() + lbl_Life_Cert_FileName.Text.ToString();
                }
                else
                {
                    a_LC.InnerText = "Not Available";
                }


                //switch (lbl_Life_Cert_IsApproved.Text)
                //{
                //    case "REQ":
                //        lbl_Life_Cert_IsApproved.Text = "Life Certificate Approval Request";
                //        e.Row.Attributes.CssStyle.Value = "background-color: Yellow !important;";
                //        break;
                //    case "BLK":
                //        lbl_Life_Cert_IsApproved.Text = "NA";
                //        break;
                //    case "APP":
                //        lbl_Life_Cert_IsApproved.Text = "Approved on " + lblAdminActionOn.Text.ToString();
                //        break;
                //    case "REJ":
                //        lbl_Life_Cert_IsApproved.Text = "Rejected on " + lblAdminActionOn.Text.ToString();
                //        break;
                //    default:
                //        lbl_Life_Cert_IsApproved.Text = "NA";
                //        break;
                //}

                 
                if (lblContactDetailsUpdate.Text == "Y")
                {
                    lblContactDetailsUpdate.Text = "Update Contact Details Request on " + lblUpdate_Request_Date.Text.ToString();
                    //e.Row.Attributes.CssStyle.Value = "background-color: Yellow !important;";
                    e.Row.Attributes.Add("name", "request");
                }
                else if (lblContactDetailsUpdate.Text == "R")
                {
                    lblContactDetailsUpdate.Text = "Update Contact Details Request Rejected on " + lblUpdate_Request_Adm_Action_Date.Text.ToString();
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

    protected void btn_approve_Click(object sender, EventArgs e)
    {
        try
        {
            string ids = strCheckBoxId(gd_job_details_list);
            if (ids != "")
            {
                object[] Data = new object[2];
                Data[0] = ids.ToString();
                Data[1] = "APP";
                string Success = objJob.Online_updatePostJob_AppBlkDelSts_ids(Data);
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
            string ids = strCheckBoxId(gd_job_details_list);
            if (ids != "")
            {
                object[] Data = new object[2];
                Data[0] = ids.ToString();
                Data[1] = "BLK";
                string Success = objJob.Online_updatePostJob_AppBlkDelSts_ids(Data);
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
            string ids = strCheckBoxId(gd_job_details_list);
            if (ids != "")
            {
                object[] Data = new object[2];
                Data[0] = ids.ToString();
                Data[1] = "Update";
                string Success = objJob.Online_updatePostJob_AppBlkDelSts_ids(Data);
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
            string ids = strCheckBoxId(gd_job_details_list);
            if (ids != "")
            {
                object[] Data = new object[2];
                Data[0] = ids.ToString();
                Data[1] = "Reject";
                string Success = objJob.Online_updatePostJob_AppBlkDelSts_ids(Data);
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


    protected void btn_App_LC_Click(object sender, EventArgs e)
    {
        try
        {
            string ids = strCheckBoxId(gd_job_details_list);
            if (ids != "")
            {
                object[] Data = new object[2];
                Data[0] = ids.ToString();
                Data[1] = "APP";
                string Success = objJob.Online_update_AppRejLifeCertificate(Data);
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
                Data[1] = "REJ";
                string Success = objJob.Online_update_AppRejLifeCertificate(Data);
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
            sTHead += @"<TH vAlign=,middle align=left>Category</TH> ";
            sTHead += @"<TH vAlign=middle align=left>Name</TH>";
            sTHead += @"<TH vAlign=middle align=left>Permanant Address</TH>";
            sTHead += @"<TH vAlign=middle align=left>Correspondence Address</TH>";
            sTHead += @"<TH vAlign=middle align=left>Mobile Number</TH>";
            sTHead += @"<TH vAlign=middle align=left>Alternate Mobile Number</TH>";
            sTHead += @"<TH vAlign=middle align=left> Primary Email Id</TH>";
            sTHead += @"<TH vAlign=middle align=left>Alternate Email Id</TH>";
            sTHead += @"<TH vAlign=middle align=left>Date Of Birth</TH>";
            sTHead += @"<TH vAlign=middle align=left>Date Of Retirement</TH>";
            sTHead += @"<TH vAlign=middle align=left>Designation</TH>";
            sTHead += @"<TH vAlign=middle align=left>Spouse Name</TH>";
            sTHead += @"<TH vAlign=middle align=left>Physically/Mentally Challenged Child Name</TH>";
            sTHead += @"<TH vAlign=middle align=left>Self Expire sts</TH>";
            sTHead += @"<TH vAlign=middle align=left>Spouse Expire sts</TH>";            
            sTHead += @"</TR>";
            for (Index = 0; Index <= ds.Tables[0].Rows.Count - 1; Index++)
            {
                int Index1 = Index + 1;
                sTableData.Append(@"<TR style='background:#FFFFFF'>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + Index1 + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Employee_Id"].ToString() + "</TD>");

                if (ds.Tables[0].Rows[Index]["Category"].ToString()=="Y")
                {
                    sTableData.Append(@"<TD vAlign=middle align=left> Executive </TD>");
                }
                else
                {
                    sTableData.Append(@"<TD vAlign=middle align=left> Non Executive </TD>");
                }
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Full_Name"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["PermanentAddress"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["CorrespondenceAddress"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["mobile_no"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["alternate_mobile_no"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["primary_email"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["alternate_email"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["date_of_birth"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["DateOfRetirement"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Designation"].ToString() + "</TD>"); 
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["SpouseName"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["PhysicallyMentallyChallengedChildName"].ToString() + "</TD>");
                if (ds.Tables[0].Rows[Index]["Self_Expire_sts"].ToString() == "Y")
                {
                    sTableData.Append(@"<TD vAlign=middle align=left>" + "Yes" + "</TD>");
                }
                else
                {
                    sTableData.Append(@"<TD vAlign=middle align=left>" + "No" + "</TD>");
                }
                if (ds.Tables[0].Rows[Index]["Spouse_Expire_sts"].ToString() == "Y")
                {
                    sTableData.Append(@"<TD vAlign=middle align=left>" + "Yes" + "</TD>");
                }
                else
                {
                    sTableData.Append(@"<TD vAlign=middle align=left>" + "No" + "</TD>");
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
            showError(ex.ToString());
            return "0";
        }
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
    
}