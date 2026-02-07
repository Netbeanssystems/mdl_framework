using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using System.Web;
using Microsoft.Security.Application;

public partial class control_specilazation : JobPortalAdminSession
{
    jobportal objdal = new jobportal();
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


    biztbl_degree obj_degree = new biztbl_degree();
    biztbl_specialization obj_specialization = new biztbl_specialization();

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
            if (!IsPostBack)
            {
                loaddata();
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
            throw ex;
        }
    }

    private void bindgrid()
    {
        try
        {
            obj_specialization.Searchtbl_specialization();
            if (obj_specialization.Dstbl_specialization.Tables[0].Rows.Count > 0)
            {
                btn_delete.Visible = true;
                btn_delete1.Visible = true;
                btn_block1.Visible = true;
                btn_block.Visible = true;
                btn_approve.Visible = true;
                btn_approve1.Visible = true;
                details.Visible = true;
                lbl_count.Text = "Total Search Count" + " : " + obj_specialization.Dstbl_specialization.Tables[0].Rows.Count.ToString();
                _PageDataSource.DataSource = obj_specialization.Dstbl_specialization.Tables[0].DefaultView;
                _PageDataSource.AllowPaging = true;
                _PageDataSource.PageSize = gd_specialization_list.PageSize;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                ViewState["TotalPages"] = _PageDataSource.PageCount;

                this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
                this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
                this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
                gd_specialization_list.DataSource = _PageDataSource;
                gd_specialization_list.DataBind();
                gd_specialization_list.Visible = true;
                doPaging();
                if (_PageDataSource.PageCount == 1)
                {
                    dlPaging.Visible = false;
                }
            }
            else
            {
                btn_delete.Visible = false;
                btn_delete1.Visible = false;
                btn_block1.Visible = false;
                btn_block.Visible = false;
                btn_approve.Visible = false;
                btn_approve1.Visible = false;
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

    private void loaddata()
    {
        try
        {
            obj_degree.Searchtbl_degree();
            if (obj_degree.Dstbl_degree.Tables[0].Rows.Count > 0)
            {
                ddl_degree.Items.Add(new ListItem("Select", "0"));
                foreach (DataRow dr in obj_degree.Dstbl_degree.Tables[0].Rows)
                {
                    ddl_degree.Items.Add(new ListItem(dr["Degree_name"].ToString(), dr["id"].ToString()));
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

            bool IsInoutSecure = SecureQueryString.IsQueryStringSecure(txt_specialization.Text.ToString());
            if (IsInoutSecure == false)
            {
                HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                return;
            }

            if (btn_submit.Text.Equals("Add"))
            {
                string spec = xssFilter(txt_specialization.Text.Trim());
                obj_specialization.Degree_id = ddl_degree.SelectedValue;
                obj_specialization.Specialization_name = spec;
                obj_specialization.Added_by = Session["User_id"].ToString();
                obj_specialization.Add_ip = IpAddress();
                obj_specialization.Inserttbl_specialization_add();
                if (obj_specialization.Success == 1)
                {
                    bindgrid();
                    lblMessage.ForeColor = Color.Green;
                    lblMessage.Text = " Specialization Added Successfully!";

                    lblMessage.Visible = true;
                }
                else if (obj_specialization.Success == 2)
                {
                    bindgrid();
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = "Specialization Already Exist !";
                    lblMessage.Visible = true;

                }
                ddl_degree.SelectedIndex = 0;
                txt_specialization.Text = "";
            }
            else if (btn_submit.Text.Equals("Update"))
            {
                int Spe_id = Convert.ToInt32(hf_Spe_id.Value);
                obj_specialization.Id = Spe_id;
                obj_specialization.Degree_id = ddl_degree.SelectedValue;
                obj_specialization.Specialization_name = txt_specialization.Text.ToString();
                obj_specialization.Mod_by = Session["User_id"].ToString();
                obj_specialization.Mod_ip = IpAddress();
                obj_specialization.Updatetbl_specialization_edit();
                if (obj_specialization.Success == 1)
                {
                    bindgrid();
                    lblMessage.ForeColor = Color.Green;
                    lblMessage.Text = "Specialization Updated Successfully!";
                    ddl_degree.SelectedIndex = 0;
                    txt_specialization.Text = "";
                    lblMessage.Visible = true;
                }
                else
                {
                    bindgrid();
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Specialization Already Exist !";
                    lblMessage.Visible = true;

                }
                ddl_degree.SelectedIndex = 0;
                txt_specialization.Text = "";
                btn_submit.Text = "Add";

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

    private string strCheckBoxId(GridView gd_specialization_list)
    {
        string id = "";
        try
        {
            int Count = gd_specialization_list.Rows.Count;
            int ch = 0;
            foreach (GridViewRow gvrow in gd_specialization_list.Rows)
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
                if (gd_specialization_list.PageIndex != 0)
                {
                    gd_specialization_list.PageIndex = gd_specialization_list.PageIndex - 1;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return id;


    }

    protected void btn_delete_Click(object sender, EventArgs e)
    {
        try
        {
            string ids = strCheckBoxId(gd_specialization_list);
            if (ids != "")
            {
                obj_specialization.ids = ids;
                obj_specialization.uspDeletetbl_specialization_ids();
                if (obj_specialization.Success == 1)
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Record(s) Deleted Successfully!";
                }
                else
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Records not deleted.";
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

    protected void btn_block_Click(object sender, EventArgs e)
    {
        try
        {
            string ids = strCheckBoxId(gd_specialization_list);
            if (ids != "")
            {
                obj_specialization.ids = ids;
                obj_specialization.uspUpdatetbl_specialization_block_ids();
                if (obj_specialization.Success == 1)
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
            string ids = strCheckBoxId(gd_specialization_list);
            if (ids != "")
            {
                obj_specialization.ids = ids;
                obj_specialization.uspUpdatetbl_specialization_approve_ids();
                if (obj_specialization.Success == 1)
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

    protected void gd_specialization_list_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                int pagesize;
                pagesize = gd_specialization_list.PageSize;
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

    protected void gd_specialization_list_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.Equals("Modify"))
            {
                int degree_id = Convert.ToInt32(e.CommandArgument.ToString());
                GridViewRow row;
                row = (GridViewRow)((LinkButton)e.CommandSource).Parent.Parent;
                Label lbl_specialization_name = (Label)gd_specialization_list.Rows[row.RowIndex].FindControl("lbl_specialization_name");
                txt_specialization.Text = lbl_specialization_name.Text;
                Label lblid = (Label)gd_specialization_list.Rows[row.RowIndex].FindControl("lblid");
                hf_Spe_id.Value = lblid.Text;
                ddl_degree.SelectedValue = degree_id.ToString();
                bindgrid();
                btn_submit.Text = "Update";

                lblMessage.Visible = false;

            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void ddl_degree_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            txt_specialization.Text = getSpecializationOnDegree(Convert.ToInt32(ddl_degree.SelectedValue));
            bindgrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public string getSpecializationOnDegree(int degree_id)
    {
        string spec = "";
        try
        {
            obj_specialization.Degree_id = degree_id;
            obj_specialization.Searchtbl_specializationByID_degree();
            if (obj_specialization.Dstbl_specialization.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in obj_specialization.Dstbl_specialization.Tables[0].Rows)
                {
                    spec = spec + Convert.ToString(dr["Specialization_name"].ToString()) + ",";
                }
                spec = spec.Trim(',');
            }
            if (spec.Equals(""))
            {
                btn_submit.Text = "Add";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return spec;
    }

    public string xssFilter(string str)
    {
        return AntiXss.HtmlEncode(str);
    }
}
