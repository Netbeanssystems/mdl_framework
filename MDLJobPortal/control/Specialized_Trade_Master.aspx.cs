using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using ServiceProvider;
using System.Web;
using Microsoft.Security.Application;
using static System.Collections.Specialized.BitVector32;

public partial class MDLJobPortal_control_Specialized_Trade_Master : JobPortalAdminSession
{
    jobportal objdal = new jobportal();
    IJob_Admin objjobadmin = new Job_Admin();
    ILoginStatus objlogin = new LoginStatus();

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


    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {

            checkcookie();
            // new code by rohit 0219
            Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");

            if (Session["User_id"] == null)
            {
                Response.Redirect("login.aspx", false);
            }

            #region check sql injection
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
            #endregion
            string strScript = "";
            if (!IsPostBack)
            {
                bindgrid();
            }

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
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    // new code by rohit 0219
    public void checkcookie()
    {
        HttpBrowserCapabilities objBrwInfo = Request.Browser;
        string key = Request.Cookies["Tax"].Values["keys"].ToString();
        if (!string.IsNullOrEmpty(key))
        {
            DataSet ds = objlogin.checkcookie(objBrwInfo.Browser, key, Session["portal"].ToString());

            if (ds.Tables[0].Rows[0]["result"].ToString() == "0")
            {
                Session.Abandon();
                Response.Redirect("Login.aspx");
            }
        }
    }
    // new code by rohit 0219
    private void loaddata(string id)
    {
        try
        {
            string where = " Where  Del_sts='N' and Trade_Id=" + id + " ";
            DataSet ds = objjobadmin.Get_Apprentice_Trade_WhereClause(where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Apprentice_TradeName"].ToString()))
                {
                    txt_Specialized_Trade.Text = ds.Tables[0].Rows[0]["Apprentice_TradeName"].ToString();
                }
                else
                {
                    txt_Specialized_Trade.Text = "";
                }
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
            if (Page.IsValid)
            {
                bool IsInoutSecure = SecureQueryString.IsQueryStringSecure(txt_Specialized_Trade.Text.ToString());
                if (IsInoutSecure == false)
                {
                    HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                    return;
                }

                object[] inserdata = new object[4];
                inserdata[0] = xssFilter(txt_Specialized_Trade.Text.ToString().Trim());
                inserdata[1] = IpAddress();
                if (btn_submit.Text.Equals("Add"))
                {
                    string msg = objjobadmin.Insert_Specialized_Trade(inserdata);
                    if (msg == "1")
                    {
                        bindgrid();
                        lblMessage.Visible = true;
                        lblMessage.ForeColor = Color.Green;
                        lblMessage.Text = "Specialized Trade Added Successfully!";
                    }
                    else if (msg == "2")
                    {
                        bindgrid();
                        lblMessage.Visible = true;
                        lblMessage.ForeColor = Color.Maroon;
                        lblMessage.Text = "Specialized Trade Name Already Exists";
                    }
                    txt_Specialized_Trade.Text = "";
                }
                else if (btn_submit.Text.Equals("Update"))
                {
                    inserdata[2] = hf_deg_id.Value;
                    string msg = objjobadmin.Update_Specialized_Trade(inserdata);
                    if (msg == "1")
                    {
                        bindgrid();
                        lblMessage.Visible = true;
                        lblMessage.ForeColor = Color.Green;
                        lblMessage.Text = "Specialized Trade Updated Successfully!";
                    }
                    else if (msg == "2")
                    {
                        bindgrid();
                        lblMessage.Visible = true;
                        lblMessage.ForeColor = Color.Maroon;
                        lblMessage.Text = " Specialized Trade Name Already Exists";
                    }
                    txt_Specialized_Trade.Text = "";
                    btn_submit.Text = "Add";
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void bindgrid()
    {
        try
        {
            string where = " Where  Del_sts='N' ORDER BY Trade_Id DESC ";
            DataSet ds = objjobadmin.Get_Apprentice_Trade_WhereClause(where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                btn_approve.Visible = true;
                btn_approve1.Visible = true;
                btn_block.Visible = true;
                btn_block1.Visible = true;
                btn_delete.Visible = true;
                btn_delete1.Visible = true;
                datetails.Visible = true;
                lbl_count.Text = "Total Search Count" + " : " + ds.Tables[0].Rows.Count.ToString();
                _PageDataSource.DataSource = ds.Tables[0].DefaultView;
                _PageDataSource.AllowPaging = true;
                _PageDataSource.PageSize = gv_list_list.PageSize;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                ViewState["TotalPages"] = _PageDataSource.PageCount;

                this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
                this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
                this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
                gv_list_list.DataSource = _PageDataSource;
                gv_list_list.DataBind();
                gv_list_list.Visible = true;
                doPaging();
                if (_PageDataSource.PageCount == 1)
                {
                    dlPaging.Visible = false;
                }
            }
            else
            {
                btn_approve.Visible = false;
                btn_approve1.Visible = false;
                btn_block.Visible = false;
                btn_block1.Visible = false;
                btn_delete.Visible = false;
                btn_delete1.Visible = false;
                datetails.Visible = false;
                lblMessage.ForeColor = Color.Maroon;
                lblMessage.Text = "No Record(s) Found.";
                lblMessage.Visible = true;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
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

    protected void btn_delete_Click(object sender, EventArgs e)
    {
        try
        {
            string ids = strCheckBoxId(gv_list_list);
            if (ids != "")
            {
                object[] data = new object[2];
                data[0] = ids;
                data[1] = "DEL";
                string msg = objjobadmin.Update_Specialized_Trade_AppBlkDelSts_ids(data);
                if (msg == "1")
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Record(s) Deleted Successfully!";

                }
                else
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Record(s) can not be deleted!";
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('Please select atleast one record');", true);
            }
            bindgrid();
            CurrentPage = CurrentPage - 1;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }

    private string strCheckBoxId(GridView gv_list_list)
    {
        string id = "";
        try
        {
            int Count = gv_list_list.Rows.Count;
            int ch = 0;
            foreach (GridViewRow gvrow in gv_list_list.Rows)
            {
                CheckBox chk = (CheckBox)gvrow.FindControl("chk");
                if (chk.Checked)
                {
                    ch++;
                    if (id.Equals(""))
                    {
                        Label lbl_id = (Label)gvrow.FindControl("lblid");
                        string p_id = lbl_id.Text;
                        id = "" + p_id + "";
                    }
                    else
                    {
                        Label lbl_id = (Label)gvrow.FindControl("lblid");
                        string p_id = lbl_id.Text;

                        id = id + "," + p_id + "";
                    }
                }
            }
            if (ch == Count)
            {
                if (gv_list_list.PageIndex != 0)
                {
                    gv_list_list.PageIndex = gv_list_list.PageIndex - 1;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return id;


    }

    protected void btn_block_Click(object sender, EventArgs e)
    {
        try
        {
            string ids = strCheckBoxId(gv_list_list);
            if (ids != "")
            {
                object[] data = new object[2];
                data[0] = ids;
                data[1] = "BLK";
                string msg = objjobadmin.Update_Specialized_Trade_AppBlkDelSts_ids(data);
                if (msg == "1")
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Record(s) Blocked Successfully!";

                }
                else
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Record(s) can not be blocked!";
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('Please select atleast one record');", true);
            }
            bindgrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btn_approve_Click(object sender, EventArgs e)
    {
        try
        {
            string ids = strCheckBoxId(gv_list_list);
            if (ids != "")
            {
                object[] data = new object[2];
                data[0] = ids;
                data[1] = "APP";
                string msg = objjobadmin.Update_Specialized_Trade_AppBlkDelSts_ids(data);
                if (msg == "1")
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Record(s) Approved Successfully!";

                }
                else
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Record(s) can not be approved!";
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('Please select atleast one record');", true);
            }
            bindgrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void lbtnFirst_Click(object sender, EventArgs e)
    {
        try
        {
            CurrentPage = 0;//
            this.bindgrid();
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
            this.bindgrid();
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
            this.bindgrid();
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
            this.bindgrid();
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
                this.bindgrid();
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

    public void showError(string error)
    {
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");

    }

    protected void gv_list_list_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                int pagesize;
                pagesize = gv_list_list.PageSize;
                e.Row.Cells[2].Text = ((CurrentPage * pagesize) + e.Row.RowIndex + 1).ToString();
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

    protected void gv_list_list_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.Equals("Modify"))
            {
                int degree_id = Convert.ToInt32(e.CommandArgument.ToString());
                GridViewRow row;
                row = (GridViewRow)((LinkButton)e.CommandSource).Parent.Parent;
                Label lblApprentice_TradeName = (Label)gv_list_list.Rows[row.RowIndex].FindControl("lblApprentice_TradeName");
                txt_Specialized_Trade.Text = lblApprentice_TradeName.Text;

                Label lblid = (Label)gv_list_list.Rows[row.RowIndex].FindControl("lblid");
                hf_deg_id.Value = lblid.Text;
                bindgrid();
                btn_submit.Text = "Update";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public string xssFilter(string str)
    {
        return AntiXss.HtmlEncode(str);
    }
}