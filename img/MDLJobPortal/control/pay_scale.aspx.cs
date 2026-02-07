using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using System.Web;
using Microsoft.Security.Application;

public partial class control_pay_scale : JobPortalAdminSession
{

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
            Response.Write(ex.Message);
            return;
        }
        finally
        {

        }
    }

    jobportal objdal = new jobportal();
    biztbl_pay_scale obj_pay_scale = new biztbl_pay_scale();
    biztbl_grade obj_grade = new biztbl_grade();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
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
            string id;
            if (!IsPostBack)
            {
                obj_grade.Searchtbl_grade();
                if (obj_grade.Dstbl_grade.Tables[0].Rows.Count > 0)
                {
                    ddl_grade.Items.Add(new ListItem("Select", "0"));
                    foreach (DataRow dr in obj_grade.Dstbl_grade.Tables[0].Rows)
                    {
                        ddl_grade.Items.Add(new ListItem(dr["Grade_name"].ToString(), dr["Id"].ToString()));
                    }
                }
                Binddata();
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

    private void loaddata(string id)
    {
        try
        {
            obj_pay_scale.Id = id.ToString();
            obj_pay_scale.Searchtbl_pay_scaleByID();
            if (obj_pay_scale.Dstbl_pay_scale.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(obj_pay_scale.Dstbl_pay_scale.Tables[0].Rows[0]["Pay_scale"].ToString()))
                {
                    txt_pay_scale.Text = obj_pay_scale.Dstbl_pay_scale.Tables[0].Rows[0]["Pay_scale"].ToString();
                }
                else
                {
                    txt_pay_scale.Text = "";
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void Binddata()
    {
        try
        {
            obj_pay_scale.Searchtbl_pay_scale_gridview();
            if (obj_pay_scale.Dstbl_pay_scale.Tables[0].Rows.Count > 0)
            {
                btn_approve.Visible = true;
                btn_approve1.Visible = true;
                btn_block.Visible = true;
                btn_block1.Visible = true;
                btn_delete1.Visible = true;
                btn_delete.Visible = true;
                details.Visible = true;
                lbl_count.Text = "Total Search Count" + " : " + obj_pay_scale.Dstbl_pay_scale.Tables[0].Rows.Count.ToString();
                _PageDataSource.DataSource = obj_pay_scale.Dstbl_pay_scale.Tables[0].DefaultView;
                _PageDataSource.AllowPaging = true;
                _PageDataSource.PageSize = gd_pay_scale_list.PageSize;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                ViewState["TotalPages"] = _PageDataSource.PageCount;

                this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
                this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
                this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
                gd_pay_scale_list.DataSource = _PageDataSource;
                gd_pay_scale_list.DataBind();
                gd_pay_scale_list.Visible = true;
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
                btn_delete1.Visible = false;
                btn_delete.Visible = false;
                details.Visible = false;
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

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            bool IsInoutSecure = SecureQueryString.IsQueryStringSecure(txt_pay_scale.Text.ToString());
            if (IsInoutSecure == false)
            {
                HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                return;
            }

            if (Page.IsValid)
            {
                obj_pay_scale.Searchtbl_pay_scale();
                if (obj_pay_scale.Dstbl_pay_scale.Tables[0].Rows.Count > 0)
                {
                    if (!string.IsNullOrEmpty(obj_pay_scale.Dstbl_pay_scale.Tables[0].Rows[0]["Pay_scale"].ToString()))
                    {
                        foreach (DataRow dr in obj_pay_scale.Dstbl_pay_scale.Tables[0].Rows)
                        {
                            if (dr["Pay_scale"].ToString().Replace(" ", "") == txt_pay_scale.Text.ToString().Replace(" ", ""))
                            {
                                lblMessage.Visible = true;
                                lblMessage.ForeColor = Color.Maroon;
                                lblMessage.Text = " Pay Scale Already Exists";
                                txt_pay_scale.Text = "";
                                return;
                            }
                        }
                    }
                }
                if (btn_submit.Text.Equals("Add"))
                {
                    obj_pay_scale.Grade_id = ddl_grade.SelectedValue;
                    obj_pay_scale.Searchtbl_pay_scale_gradecount();
                    if (obj_pay_scale.Dstbl_pay_scale.Tables[0].Rows.Count > 0)
                    {
                        lblMessage.Visible = true;
                        lblMessage.ForeColor = Color.Maroon;
                        lblMessage.Text = "Grade is Already associated with Pay Scale";
                        txt_pay_scale.Text = "";
                        return;
                    }
                    string pay_scale = xssFilter(txt_pay_scale.Text.Trim());
                    obj_pay_scale.Pay_scale = pay_scale;
                    obj_pay_scale.Grade_id = ddl_grade.SelectedValue;
                    obj_pay_scale.Added_by = Session["User_id"].ToString();
                    obj_pay_scale.Add_ip = IpAddress().ToString();
                    obj_pay_scale.Inserttbl_pay_scale();
                    if (obj_pay_scale.Success == 1)
                    {
                        lblMessage.Visible = true;
                        lblMessage.Text = "Pay Scale Added Successfully";
                        lblMessage.ForeColor = Color.Green;
                        txt_pay_scale.Text = "";
                    }
                    else if (obj_pay_scale.Success == 2)
                    {
                        lblMessage.Visible = true;
                        lblMessage.ForeColor = Color.Maroon;
                        lblMessage.Text = " Pay Scale Already Exists";
                    }
                    Binddata();
                }
                else if (btn_submit.Text.Equals("Update"))
                {
                    string pay_scale = xssFilter(txt_pay_scale.Text.Trim());
                    obj_pay_scale.Pay_scale = pay_scale;
                    obj_pay_scale.Grade_id = ddl_grade.SelectedValue;
                    obj_pay_scale.Mod_by = Session["User_id"].ToString();
                    obj_pay_scale.Mod_ip = IpAddress().ToString();
                    obj_pay_scale.Mod_on = DateTime.Now;
                    obj_pay_scale.Id = hf_pay_id.Value;
                    obj_pay_scale.Updatetbl_pay_scale();

                    if (obj_pay_scale.Success == 1)
                    {
                        lblMessage.ForeColor = Color.Green;
                        lblMessage.Text = "Pay Scale Updated Successfully";
                        txt_pay_scale.Text = "";
                    }
                    else if (obj_pay_scale.Success == 2)
                    {
                        lblMessage.ForeColor = Color.Maroon;
                        lblMessage.Text = " Pay Scale Already Exists";
                    }
                    btn_submit.Text = "Add";
                    txt_pay_scale.Text = "";
                }
                Binddata();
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

    public void showError(string error)
    {
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");

    }

    protected void btn_delete_Click(object sender, EventArgs e)
    {
        try
        {
            CurrentPage = CurrentPage - 1;
            string ids = strCheckBoxId(gd_pay_scale_list);
            if (ids != "")
            {
                obj_pay_scale.Ids = ids;
                obj_pay_scale.Deletetbl_pay_scale_delete();
                if (obj_pay_scale.Success == 1)
                {
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = "Record(s) Deleted successfully.";
                    lblMessage.Visible = true;
                }
                else
                {
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = "Record(s) cannot be Deleted. Please try again!";
                    lblMessage.Visible = true;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('Please select atleast one record');", true);
            }
            Binddata();
            CurrentPage = CurrentPage - 1;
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
            string ids = strCheckBoxId(gd_pay_scale_list);
            if (ids != "")
            {
                obj_pay_scale.Ids = ids;
                obj_pay_scale.Updatetbl_pay_scale_approve();
                if (obj_pay_scale.Success == 1)
                {
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = "Record(s) Approved successfully.";
                    lblMessage.Visible = true;
                }
                else
                {
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = "Record(s) cannot be Approved. Please try again!";
                    lblMessage.Visible = true;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('Please select atleast one record');", true);
            }
            Binddata();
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
            string ids = strCheckBoxId(gd_pay_scale_list);
            if (ids != "")
            {
                obj_pay_scale.Ids = ids;
                obj_pay_scale.Updatetbl_pay_scale_block();
                if (obj_pay_scale.Success == 1)
                {
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = "Record(s) blocked successfully.";
                    lblMessage.Visible = true;
                }
                else
                {
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = "Record(s) cannot be blocked. Please try again!";
                    lblMessage.Visible = true;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('Please select atleast one record');", true);
            }
            Binddata();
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
            this.Binddata();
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
            this.Binddata();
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
            //CurrentPage += 1;
            CurrentPage += 1;//
            this.Binddata();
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
            CurrentPage = (Convert.ToInt32(ViewState["TotalPages"]) - 1);//
            //CurrentPage = (Convert.ToInt32(ViewState["TotalPages"]) - 1);
            this.Binddata();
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

    protected void dlPaging_ItemCommand(object source, DataListCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.Equals("Paging"))
            {
                CurrentPage = Convert.ToInt16(e.CommandArgument.ToString());
                this.Binddata();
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

    protected void gd_pay_scale_list_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                int pagesize;
                pagesize = gd_pay_scale_list.PageSize;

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

    protected void gd_pay_scale_list_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.Equals("Modify"))
            {
                int payscale_id = Convert.ToInt32(e.CommandArgument.ToString());
                GridViewRow row;
                row = (GridViewRow)((LinkButton)e.CommandSource).Parent.Parent;
                Label lbl_pay_scale = (Label)gd_pay_scale_list.Rows[row.RowIndex].FindControl("lbl_pay_scale");
                txt_pay_scale.Text = lbl_pay_scale.Text;
                Label lblgradeid = (Label)gd_pay_scale_list.Rows[row.RowIndex].FindControl("lblgradeid");
                ddl_grade.SelectedValue = lblgradeid.Text.ToString();
                Label lblid = (Label)gd_pay_scale_list.Rows[row.RowIndex].FindControl("lblid");
                hf_pay_id.Value = lblid.Text;
                Binddata();
                btn_submit.Text = "Update";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void ddl_grade_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            Binddata();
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


