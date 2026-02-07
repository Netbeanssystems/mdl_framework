using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using ServiceProvider;
using System.Web;
using Microsoft.Security.Application;

public partial class MDLJobPortal_control_CityMaster : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    IJob_Admin objjobadmin = new Job_Admin();
    LoginStatus objlogin = new LoginStatus();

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
           // checkcookie();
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
            string id = "";
            if (!IsPostBack)
            {
                bindStates();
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

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            if (Page.IsValid)
            {
                bool IsInoutSecure = SecureQueryString.IsQueryStringSecure(txt_city.Text.ToString());
                if (IsInoutSecure == false)
                {
                    HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                    return;
                }

                string degree_type = "";
                string user = Session["User_id"].ToString();
                //string user = "sagar";
                object[] inserdata = new object[5];
                inserdata[0] = xssFilter(txt_city.Text.ToString().Trim());
                inserdata[1] = ddlStateMaster.SelectedValue.ToString();
                inserdata[2] = "1";
                inserdata[3] = IpAddress();

                if (btn_submit.Text.Equals("Add"))
                {
                    string msg = objjobadmin.Insert_tbl_mst_City(inserdata);
                    if (msg == "1")
                    {
                        bindgrid();
                        lblMessage.Visible = true;
                        lblMessage.ForeColor = Color.Green;
                        lblMessage.Text = "City Added Successfully!";
                    }
                    else if (msg == "2")
                    {
                        bindgrid();
                        lblMessage.Visible = true;
                        lblMessage.ForeColor = Color.Maroon;
                        lblMessage.Text = "City Name Already Exists";
                    }
                    txt_city.Text = "";
                }
                else if (btn_submit.Text.Equals("Update"))
                {
                    inserdata[4] = hf_id.Value;
                    string msg = objjobadmin.Update_tbl_mst_City(inserdata);
                    if (msg == "1")
                    {
                        bindgrid();
                        lblMessage.Visible = true;
                        lblMessage.ForeColor = Color.Green;
                        lblMessage.Text = "City Updated Successfully!";
                    }
                    else if (msg == "2")
                    {
                        bindgrid();
                        lblMessage.Visible = true;
                        lblMessage.ForeColor = Color.Maroon;
                        lblMessage.Text = " City Name Already Exists";
                    }
                    txt_city.Text = "";
                    ddlStateMaster.ClearSelection();
                    btn_submit.Text = "Add";
                }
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
        string key = Request.Cookies["Tax"].Values["keys"].ToString();
        if (!string.IsNullOrEmpty(key))
        {
            DataSet ds = objlogin.checkcookie("", key, Session["portal"].ToString());

            if (ds.Tables[0].Rows[0]["result"].ToString() == "0")
            {
                Session.Abandon();
                Response.Redirect("Login.aspx");
            }
        }
    }
    // new code by rohit 0219

    private void bindgrid()
    {
        try
        {
            DataSet ds = objjobadmin.Get_City_Master_WhereClause(WhereClause());
            if (ds.Tables[0].Rows.Count > 0)
            {
                lblRowCount.Text = ds.Tables[0].Rows.Count+" Records Found.";
                lblRowCount.Visible = true;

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
                _PageDataSource.PageSize = gd_degree_list.PageSize;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                ViewState["TotalPages"] = _PageDataSource.PageCount;

                this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
                this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
                this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
                gd_degree_list.DataSource = _PageDataSource;
                gd_degree_list.DataBind();
                gd_degree_list.Visible = true;
                doPaging();
                if (_PageDataSource.PageCount == 1)
                {
                    dlPaging.Visible = false;
                }
            }
            else
            {
                lblRowCount.Visible = false;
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
            string ids = strCheckBoxId(gd_degree_list);
            if (ids != "")
            {

                object[] data = new object[2];
                data[0] = ids;
                data[1] = "DEL";
                string msg = objjobadmin.Update_City_Master_App_Blk_Del_Sts(data);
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

    private string strCheckBoxId(GridView gd_degree_list)
    {
        string id = "";
        try
        {
            int Count = gd_degree_list.Rows.Count;
            int ch = 0;
            foreach (GridViewRow gvrow in gd_degree_list.Rows)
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
                if (gd_degree_list.PageIndex != 0)
                {
                    gd_degree_list.PageIndex = gd_degree_list.PageIndex - 1;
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
            string ids = strCheckBoxId(gd_degree_list);
            if (ids != "")
            {
                object[] data = new object[2];
                data[0] = ids;
                data[1] = "BLK";
                string msg = objjobadmin.Update_City_Master_App_Blk_Del_Sts(data);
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
            string ids = strCheckBoxId(gd_degree_list);
            if (ids != "")
            {
                object[] data = new object[2];
                data[0] = ids;
                data[1] = "APP";
                string msg = objjobadmin.Update_City_Master_App_Blk_Del_Sts(data);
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

    protected void gd_degree_list_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //int pagesize;
                //pagesize = gd_degree_list.PageSize;
                //e.Row.Cells[2].Text = ((CurrentPage * pagesize) + e.Row.RowIndex + 1).ToString();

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

    protected void gd_degree_list_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.Equals("Modify"))
            {
                int degree_id = Convert.ToInt32(e.CommandArgument.ToString());
                GridViewRow row;
                row = (GridViewRow)((LinkButton)e.CommandSource).Parent.Parent;
                Label lbl_City_Name = (Label)gd_degree_list.Rows[row.RowIndex].FindControl("lbl_City_Name");
                txt_city.Text = lbl_City_Name.Text;

                Label lblid = (Label)gd_degree_list.Rows[row.RowIndex].FindControl("lblid");
                Label lblState_id = (Label)gd_degree_list.Rows[row.RowIndex].FindControl("lblState_id");
                hf_id.Value = lblid.Text;
                if (!string.IsNullOrEmpty(lblState_id.Text.ToString()))
                {
                    ddlStateMaster.ClearSelection();
                    ddlStateMaster.Items.FindByValue(lblState_id.Text.ToString()).Selected = true;
                }
                btn_submit.Text = "Update";
                bindgrid();
                lblMessage.Visible = false;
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

    protected void bindStates()
    {
        try
        {
            DataSet dsState = objdal.ExecDataSet("SELECT State_id, State_Name FROM dbo.tbl_mst_State WHERE Country_id=1 AND State_del_sts='N' AND State_status='APP' ORDER BY State_Name");
            if (dsState.Tables[0].Rows.Count > 0)
            {
                ddlStateMaster.Items.Clear();
                ddlStateMaster.Items.Add(new ListItem("select", "0"));
                foreach (DataRow dr in dsState.Tables[0].Rows)
                {
                    ddlStateMaster.Items.Add(new ListItem(dr["State_Name"].ToString(), dr["State_id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btn_Search_Click(object sender, EventArgs e)
    {
        bindgrid();
    }

    public string WhereClause()
    {
        string Where = " Where tbl_mst_City.City_del_sts='N' ";
        if (!string.IsNullOrEmpty(txt_Search_City.Text.ToString()))
        {
            Where += " AND tbl_mst_City.City_Name LIKE '%"+ txt_Search_City.Text.ToString() + "%' ";
        }
        if (!string.IsNullOrEmpty(txt_Search_State.Text.ToString()))
        {
            Where += " AND tbl_mst_State.State_Name LIKE '%" + txt_Search_State.Text.ToString() + "%' ";
        }
        return Where;
    }
}