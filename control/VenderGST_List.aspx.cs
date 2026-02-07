using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ServiceProvider;
using System.Data;
using System.Configuration;
using System.Web.UI.HtmlControls;
using DataProvider;
using System.Text;
using System.IO;


public partial class control_VenderGST_List : Session
{
    IVenderGST objVender = new VenderGST();
    static Int64 min = 0; static Int64 max = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                BindGrid();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }







    protected void btnEdit_Click(object sender, EventArgs e)
    {
        int id = Convert.ToInt32(((Button)sender).CommandArgument.ToString());
        Response.Redirect("vendor-gst-info.aspx?pkid=" + SecureQueryString.Encode(id.ToString()));
    }

    private void BindGrid()
    {
        string where = Search();
        DataSet ds = objVender.GetVenderGSTInfo(where);

        if (ds.Tables.Count > 0)
        {
            if (ds.Tables[0].Rows.Count > 0)
            {
                pagging.Visible = true;
                _PageDataSource.DataSource = ds.Tables[0].DefaultView;
                _PageDataSource.AllowPaging = true;
                _PageDataSource.PageSize = 50;
                //_PageDataSource.PageSize = Convert.ToInt16(ConfigurationManager.AppSettings["pagesize"].ToString());
                _PageDataSource.CurrentPageIndex = CurrentPage;
                ViewState["TotalPages"] = _PageDataSource.PageCount;
                this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
                this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
                gvVenderGSTList.DataSource = _PageDataSource;
                gvVenderGSTList.DataBind();
                gvVenderGSTList.Visible = true;
                doPaging();
                if (_PageDataSource.PageCount == 1)
                {
                    pagging.Visible = false;
                }
            }
            else
            {
                DataTable dt = new DataTable();
                gvVenderGSTList.DataSource = dt;
                gvVenderGSTList.DataBind();
            }
        }
        else
        {
            DataTable dt = new DataTable();
            gvVenderGSTList.DataSource = dt;
            gvVenderGSTList.DataBind();
        }
    }

    private string Search()
    {
        string where = " ";

        if (ddlSearch.SelectedValue.ToString() == "1")
        {
            where += " tbl_VenderGST.Vender_Code=" + txtSearch.Text.ToString().Trim() + " AND ";
        }
        else if (ddlSearch.SelectedValue.ToString() == "2")
        {
            where += " tbl_VenderGST.Permanent_Account_Number='" + txtSearch.Text.ToString().Trim() + "' AND ";
        }
        else if (ddlSearch.SelectedValue.ToString() == "3")
        {
            where += " tbl_VenderGST.GST_Number='" + txtSearch.Text.ToString().Trim() + "' AND ";
        }

        where += " tbl_VenderGST.Del_Sts='N' ";
        return where;
    }

    #region gridview events
    protected void gvVenderGSTList_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                ((CheckBox)e.Row.FindControl("allchk")).Attributes.Add("onclick", "javascript:SelectAll('" + ((CheckBox)e.Row.FindControl("allchk")).ClientID + "')");
            }

            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
                || e.Row.RowState == DataControlRowState.Normal
                || e.Row.RowState == DataControlRowState.Selected))
            {
                Label lblFileName = (Label)e.Row.FindControl("lblFileName");
                ImageButton imgbtnFile = (ImageButton)e.Row.FindControl("imgbtnFile");
                if (!string.IsNullOrEmpty(lblFileName.Text))
                {
                    imgbtnFile.Visible = true;
                }
                else
                {
                    imgbtnFile.Visible = false;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    #endregion

    #region Grid Paging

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
        }
    }

    protected void lbtnLast_Click(object sender, EventArgs e)
    {
        try
        {
            CurrentPage = (Convert.ToInt32(ViewState["TotalPages"]) - 1);
            BindGrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void lbtnNext_Click(object sender, EventArgs e)
    {
        try
        {
            CurrentPage += 1;
            BindGrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void lbtnPrevious_Click(object sender, EventArgs e)
    {
        try
        {
            CurrentPage -= 1;
            BindGrid();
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
            CurrentPage = 0;
            BindGrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void dlPaging_ItemCommand(object source, DataListCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.Equals("Paging"))
            {
                CurrentPage = Convert.ToInt16(e.CommandArgument.ToString());
                BindGrid();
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
                lnkbtnPage.CssClass = "pagging active";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #endregion

    #region strCheckBoxId
    private string strCheckBoxId(GridView dgName)
    {
        string id = "";
        try
        {
            int Count = dgName.Rows.Count;
            int ch = 0;
            foreach (GridViewRow dg in dgName.Rows)
            {
                CheckBox chk = (CheckBox)dg.FindControl("selectchk");
                if (chk.Checked)
                {
                    ch++;
                    if (id.Equals(""))
                    {
                        Label lbl_id = (Label)dg.FindControl("lblid");
                        string p_id = lbl_id.Text;
                        id = "" + p_id + "";
                    }
                    else
                    {
                        Label lbl_id = (Label)dg.FindControl("lblid");
                        string p_id = lbl_id.Text;
                        id = id + "," + p_id + "";
                    }
                }
            }

            return id;
        }
        catch (Exception ex)
        {
            return id;
        }
    }
    #endregion

    protected void btnApprove_Click(object sender, EventArgs e)
    {
        try
        {
            string strId = strCheckBoxId(gvVenderGSTList);
            if (!string.IsNullOrEmpty(strId.ToString()))
            {
                string Status = "APP";
                string VenderGST_ID = strId.TrimEnd(',').ToString();
                string str = objVender.UpdateVenderStatus(Status.ToString(), VenderGST_ID.ToString());

                if (str == "1")
                {
                    divSuccess.Visible = true;
                    divSuccess.InnerText = "Vender Approved successfully.";
                }
                else
                {
                    divError.Visible = true;
                    divError.InnerText = "Vender can not be Approved.";
                }
                BindGrid();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('Please select at least one checkbox');", true);
                return;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btnBlock_Click(object sender, EventArgs e)
    {
        try
        {
            string strId = strCheckBoxId(gvVenderGSTList);
            if (!string.IsNullOrEmpty(strId.ToString()))
            {
                string Status = "BLK";
                string VenderGST_ID = strId.TrimEnd(',').ToString();
                string str = objVender.UpdateVenderStatus(Status.ToString(), VenderGST_ID.ToString());

                if (str == "1")
                {
                    divSuccess.Visible = true;
                    divSuccess.InnerText = "Vender Blocked successfully.";
                }
                else
                {
                    divError.Visible = true;
                    divError.InnerText = "Vender can not be Blocked.";
                }
                BindGrid();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('Please select at least one checkbox');", true);
                return;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btnDelete_Click(object sender, EventArgs e)
    {
        try
        {
            string strId = strCheckBoxId(gvVenderGSTList);
            if (!string.IsNullOrEmpty(strId.ToString()))
            {
                string Status = "Y";
                string VenderGST_ID = strId.TrimEnd(',').ToString();
                string str = objVender.UpdateVenderStatus(Status.ToString(), VenderGST_ID.ToString());

                if (str == "1")
                {
                    divSuccess.Visible = true;
                    divSuccess.InnerText = "Vender Deleted successfully.";
                }
                else
                {
                    divError.Visible = true;
                    divError.InnerText = "Vender can not be Deleted.";
                }
                BindGrid();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('Please select at least one checkbox');", true);
                return;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            BindGrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }

    protected void imgbtnFile_Click(object sender, EventArgs e)
    {
        try
        {
            string FileName = ((ImageButton)sender).CommandArgument.ToString();
            if (!string.IsNullOrEmpty(FileName))
            {
                Response.Redirect("../writereaddata/VenderGST/" + FileName + "", "_blank", "");
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public void showError(string error)
    {
        DAL.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }


    protected void imgExportExcel_Click(object sender, EventArgs e)
    {
        try
        {
            string where = Search();
            DataSet ds = objVender.GetVenderGSTInfo(where);

            if (ds.Tables.Count > 0)
            {
                StringBuilder html = new StringBuilder();
                html.Append(@"<HTML><body><table border=0 cellpading=0 cellspacing=0><tr><td>");
                html.Append(@"<br/><table border=1 cellpading=0 cellspacing=0><TR><TH colspan=18 align=center bgcolor=gray><b>Vendor Details</b></TH></TR></table>");
                html.Append(@"<TABLE Border=1 cellpading=0 cellspacing=0>");
                html.Append(@"<TR><TH align=left><b>Sr.No</b></TH><TH align=left><b>Vender Code</b></TH>");
                html.Append(@"<TH align=left><b>Vender Name</b></TH><TH align=left><b>Vender Address</TH>");
                html.Append(@"<TH align=left><b>Email_ID</b></TH><TH align=left><b>ECC Number</TH>");
                html.Append(@"<TH align=left><b>Excise Reg Number</b></TH><TH align=left><b>Excise Range</TH>");
                html.Append(@"<TH align=left><b>Excise Division</b></TH><TH align=left><b>Excise Commissionerate</TH><TH align=left><b>Central Sales Tax Number</TH><TH align=left><b>Local Sales Tax Number</TH>");
                html.Append(@"<TH align=left><b>Permanent Account Number</TH>");
                html.Append(@"<TH align=left><b>Service Tax Registration No</b></TH><TH align=left><b>GST Number</TH><TH align=left><b>Telephone No</TH><TH align=left><b>Fax No</TH><TH align=left><b>GST Number Added Date</TH></TR>");

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    html.Append(@"<TR><td align=left>" + (i + 1) + "</td> <td align=left>" + ds.Tables[0].Rows[i]["Vender_Code"].ToString() + "</td>");
                    html.Append(@"<td align=left>" + ds.Tables[0].Rows[i]["Vender_Name"].ToString() + "</td><td align=left>" + ds.Tables[0].Rows[i]["VenderAddress"].ToString() + "</td>");
                    html.Append(@"<td align=left>" + ds.Tables[0].Rows[i]["Email_ID"].ToString() + "</td><td align=left>" + ds.Tables[0].Rows[i]["ECC_Number"].ToString() + "</td>");
                    html.Append(@"<td align=left>" + ds.Tables[0].Rows[i]["Excise_Reg_Number"].ToString() + "</td><td align=left>" + ds.Tables[0].Rows[i]["Excise_Range"].ToString() + "</td>");
                    html.Append(@"<td align=left>" + ds.Tables[0].Rows[i]["Excise_Division"].ToString() + "</td><td align=left>" + ds.Tables[0].Rows[i]["Excise_Commissionerate"].ToString() + "</td>");
                    html.Append(@"<td align=left>" + ds.Tables[0].Rows[i]["Central_Sales_Tax_Number"].ToString() + "</td><td align=left>" + ds.Tables[0].Rows[i]["Local_Sales_Tax_Number"].ToString() + "</td>");

                    html.Append(@"<td align=left>" + ds.Tables[0].Rows[i]["Permanent_Account_Number"].ToString() + "</td><td align=left>" + ds.Tables[0].Rows[i]["Service_Tax_Registration_No"].ToString() + "</td>");
                    html.Append(@"<td align=left>" + ds.Tables[0].Rows[i]["GST_Number"].ToString() + "</td><td align=left>" + ds.Tables[0].Rows[i]["Telephone_No"].ToString() + "</td><td align=left>" + ds.Tables[0].Rows[i]["Fax_No"].ToString() + "</td><td align=left>" + ds.Tables[0].Rows[i]["GST_Number_AddedOn"].ToString() + "</td></TR>");
                }
                html.Append(@"</TABLE></body></HTML>");
                string sTable = html.ToString();
                ExportToExcel(sTable);
            }
        }
        catch (Exception ex)
        {

        }
    }

    public void ExportToExcel(string html)
    {
        string path = Server.MapPath("../writereaddata/VenderGST\\") + "VendorGSTDetails.xls";
        if (Directory.Exists(path))
        {
            foreach (string file in Directory.GetFiles(path))
            {
                File.Delete(file);
            }
        }
        System.IO.StreamWriter oExcelWriter = System.IO.File.CreateText(Server.MapPath("../writereaddata/VenderGST\\") + "VendorGSTDetails.xls");
        oExcelWriter.WriteLine(html);
        oExcelWriter.Close();
        Response.Redirect("../writereaddata/VenderGST\\" + "VendorGSTDetails.xls", false);
    }




}