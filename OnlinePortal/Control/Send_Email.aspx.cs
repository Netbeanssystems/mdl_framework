using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using ServiceProvider;
using System.Net;
using Microsoft.Security.Application;
using System.Configuration;
public partial class OnlinePortal_Control_Send_Email : OnlinePortalAdminSession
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
            DataSet dsStates = objAdmin.Online_GetEmployeeDetailsByWhereClause(Where);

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
            if (!string.IsNullOrEmpty(txt_search.Text.ToString()))
            {
                where += " dbo_mdl.tbl_Online_user_registration.PensionID like '%" + xssFilter(txt_search.Text.ToString()).Trim() + "%' OR ";
                where += " dbo_mdl.tbl_Online_user_registration.Employee_Id like '%" + xssFilter(txt_search.Text.ToString()).Trim() + "%' OR ";
                where += "  dbo_mdl.tbl_Online_user_registration.first_name like '%" + xssFilter(txt_search.Text.ToString()).Trim() + "%' OR ";
                where += "  dbo_mdl.tbl_Online_user_registration.middle_name like '%" + xssFilter(txt_search.Text.ToString()).Trim() + "%' OR ";
                where += "  dbo_mdl.tbl_Online_user_registration.last_name like '%" + xssFilter(txt_search.Text.ToString()).Trim() + "%' AND ";
            }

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

    #region  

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

    protected void btn_SendEmail_Click(object sender, EventArgs e)
    {
        try
        {
            string ids = strCheckBoxId(gd_job_details_list);
            if (ids != "")
            {
                string send_id = "";
                string unsend_id = "";
                string Where = "  tbl_Online_user_registration.reg_Id in (" + ids + ") and dbo_mdl.tbl_Online_user_registration.Del_Sts = 'N' ";
                DataSet ds = objAdmin.Online_GetEmployeeDetailsByWhereClause(Where);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i]["primary_email"].ToString()))
                        {
                            string WhereEmail = " where Template_Id='" + ddlTemplateType.SelectedValue.ToString() + "' and Status='APP' AND Del_sts='N'";
                            DataSet dsEmail = objAdmin.Online_Email_Template_WhereClause(WhereEmail);
                            string body = WebUtility.HtmlDecode(dsEmail.Tables[0].Rows[0]["TemplateBody"].ToString());
                            string subject = dsEmail.Tables[0].Rows[0]["Template_Subject"].ToString();
                            body = body.Replace("@PENSIONID@", ds.Tables[0].Rows[i]["PensionID"].ToString());
                            body = body.Replace("@EMPLOYEEID@", ds.Tables[0].Rows[i]["Employee_Id"].ToString());
                            body = body.Replace("@EMPLOYENAME@", ds.Tables[0].Rows[i]["Full_Name"].ToString());

                            body = body.Replace("@PRIMARYEMAILID@", ds.Tables[0].Rows[i]["primary_email"].ToString());
                            body = body.Replace("@MOBILENO@", ds.Tables[0].Rows[i]["mobile_no"].ToString());
                            body = body.Replace("@GENDER@", ds.Tables[0].Rows[i]["gender"].ToString());
                            body = body.Replace("@DATEOFRETIREMENT@", ds.Tables[0].Rows[i]["DateOfRetirement"].ToString());
                            body = body.Replace("@DATEOFBIRTH@", ds.Tables[0].Rows[i]["date_of_birth"].ToString());
                            body = body.Replace("@CORPUSAMOUNT@", ds.Tables[0].Rows[i]["CorpusAmount"].ToString());

                            body = body.Replace("@ANNUITYAMOUNT@", ds.Tables[0].Rows[i]["AnnuityAmount"].ToString());
                            body = body.Replace("@CURRENTRATEOFINTEREST@", ds.Tables[0].Rows[i]["CurrentRateOfInterest"].ToString());
                            string to = ds.Tables[0].Rows[i]["primary_email"].ToString();
                            //string strfrm = "";
                            string strfrm =  ConfigurationManager.AppSettings["from_Online_Portal"].ToString();
                            string strcc = "";

                            send_id += ds.Tables[0].Rows[i]["Employee_Id"].ToString() + ",";
                            objdal.sendMail_Online(to, strfrm, body, subject, strcc);
                        }
                        else
                        {
                            unsend_id += ds.Tables[0].Rows[i]["Employee_Id"].ToString() + ",";
                        }
                    }
                    Bindgrid();
                    if (!string.IsNullOrEmpty(send_id))
                    {
                        send_id = send_id.TrimEnd(',');
                        lblMessage.Text = "Email sent successfully.(Employee Id " + send_id + ")";
                        lblMessage.Visible = true;
                    }
                    if (!string.IsNullOrEmpty(unsend_id))
                    {
                        unsend_id = unsend_id.TrimEnd(',');
                        lblError.Text = " Email not sent beacuse email id not available.(Employee Id " + unsend_id + ")";
                        lblError.Visible = true;
                    }
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('Please select atleast one record');", true);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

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