using Com.MDL.Services;
using DataProvider;
using ServiceProvider;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
public partial class OnlinePortal_Grievance_list : OnlinePortalUserSession
{
    DAL obj_Dal = new DAL();
    IOnline_AdminLogin objJob = new Online_AdminLogin();
    IOnlinePortal_User obj_user = new OnlinePortal_User();
    protected void Page_Load(object sender, EventArgs e)
    {       
        if (Session["reg_id"] == null && Session["Employee_Id"] == null)
        {
            Response.Redirect("Logout.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }
        if (!IsPostBack)
        {
            if (Session["reg_id"] != null)
            {
                BindGrid();
            }
        }
    }

    private void BindGrid()
    {
        try
        {
            DataSet ds = new DataSet();
            object[] getData = new object[2];
            string where = " where tbl_Online_Grievance.Reg_Id = " + Session["reg_id"].ToString();
            getData[0] = where.ToString();
            getData[1] = " order by Grievance_raised_date desc";
            ds = obj_user.GetGrievancebyWhere(getData);
            _PageDataSource.DataSource = ds.Tables[0].DefaultView;
            _PageDataSource.AllowPaging = true;
            _PageDataSource.PageSize = gd_grievance.PageSize;
            _PageDataSource.CurrentPageIndex = CurrentPage;
            _PageDataSource.CurrentPageIndex = CurrentPage;
            ViewState["TotalPages"] = _PageDataSource.PageCount;
            this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
            this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
            this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
            this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
            this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
            gd_grievance.DataSource = _PageDataSource;
            gd_grievance.DataBind();
            gd_grievance.Visible = true;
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

    protected void lnK_btn_View_Command(object sender, CommandEventArgs e)
    {
        ModalPopupExtender2.Show();
        string Grievance_id = e.CommandArgument.ToString();
        DataSet ds = new DataSet();
        object[] getData = new object[2];
        getData[0] = " where Grievance_Id = " + Grievance_id.ToString();
        getData[1] = " order by Grievance_raised_date desc";
        ds = obj_user.GetGrievancebyWhere(getData);
        lbl_subject.Text = ds.Tables[0].Rows[0]["Subject_Name"].ToString();
        lbl_mobileNo.Text = ds.Tables[0].Rows[0]["user_mob_no"].ToString();
        lbl_emailId.Text = ds.Tables[0].Rows[0]["user_email_id"].ToString();
        lbl_Details.Text = ds.Tables[0].Rows[0]["Grievance_Details"].ToString();
        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Grievance_filename"].ToString()))
        {
            lbl_FileUpload2.Visible = false;
            anc_FileUpload1.Visible = true;
            anc_FileUpload1.HRef = "writereaddata/Grievance/" + ds.Tables[0].Rows[0]["Grievance_filename"].ToString() + "";
            //lbl_FileUpload1.Text = ds.Tables[0].Rows[0]["Grievance_filename"].ToString();

        }
        else
        {
            anc_FileUpload1.Visible = false;
            lbl_FileUpload2.Visible = true;
            lbl_FileUpload2.Text = "NA";
        }
        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Grievance_reply"].ToString()))
        {
            lbl_reply.Text = ds.Tables[0].Rows[0]["Grievance_reply"].ToString();
        }
        else
        {
            lbl_reply.Text = "NA";
        }
        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Grievance_reply_date"].ToString()))
        {
            lbl_replydate.Text = ds.Tables[0].Rows[0]["Grievance_reply_date"].ToString();
        }
        else
        {
            lbl_replydate.Text = "NA";
        }
        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Grievance_reply_filename"].ToString()))
        {
            lbl_reply_filename1.Visible = false;
            anc_reply_filename.Visible = true;
            anc_reply_filename.HRef = "writereaddata/Grievance/" + ds.Tables[0].Rows[0]["Grievance_reply_filename"].ToString() + "";
            //lbl_reply_filename.Text = ds.Tables[0].Rows[0]["Grievance_reply_filename"].ToString();
        }
        else
        {
            anc_reply_filename.Visible = false;
            lbl_reply_filename1.Visible = true;
            lbl_reply_filename1.Text = "NA";                      
        }
        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Grievance_additional_filename"].ToString()))
        {
            anc_additional_filename.Visible = true;
            lbl_additional_filename1.Visible = false;
            anc_additional_filename.HRef = "writereaddata/Grievance/" + ds.Tables[0].Rows[0]["Grievance_additional_filename"].ToString() + "";
            //lbl_reply_filename.Text = ds.Tables[0].Rows[0]["Grievance_reply_filename"].ToString();
        }
        else
        {
            anc_additional_filename.Visible = false;
            lbl_additional_filename1.Visible = true;
            lbl_additional_filename1.Text = "NA";
        }
    }

    protected void lnK_btn_feedback_Command(object sender, CommandEventArgs e)
    {
        //Response.Redirect("feedback.aspx")
        Response.Redirect("feedback.aspx?Grievance_Id="+DAL.Encode(e.CommandArgument.ToString()), false);        
    }

    protected void gd_grievance_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
               || e.Row.RowState == DataControlRowState.Normal
               || e.Row.RowState == DataControlRowState.Selected))
            {
                Label lbl_reply_Sts = (Label)e.Row.FindControl("lbl_reply_Sts");
                Label lbl_feedback_Sts = (Label)e.Row.FindControl("lbl_feedback_Sts");
                Label lbl_btn_close = (Label)e.Row.FindControl("lbl_btn_close");
                LinkButton lnK_btn_Close = (LinkButton)e.Row.FindControl("lnK_btn_Close");
                LinkButton lnK_btn_feedback = (LinkButton)e.Row.FindControl("lnK_btn_feedback");
                Label lbl_closed_date = (Label)e.Row.FindControl("lbl_closed_date");
                Label lbl_closed_sts = (Label)e.Row.FindControl("lbl_closed_Sts");
                if (string.IsNullOrEmpty(lbl_closed_date.Text.ToString()))
                {
                    lbl_closed_date.Text = "NA";
                }
                if (lbl_reply_Sts.Text.ToString() == "Y")
                {
                    if (lbl_feedback_Sts.Text.ToString() == "N" && lbl_closed_sts.Text.ToString() == "N")
                    {
                        lnK_btn_feedback.Enabled = true;
                        lnK_btn_Close.Enabled = true;
                    }
                    else if (lbl_feedback_Sts.Text.ToString() == "Y" && lbl_closed_sts.Text.ToString() == "N")
                    {
                        lnK_btn_feedback.Enabled = false;
                        lnK_btn_feedback.CssClass = null;
                        lnK_btn_feedback.Text = "Feedback is Given.";
                        lnK_btn_feedback.ForeColor = Color.Gray;
                        lnK_btn_Close.Enabled = true;
                    }
                    else if (lbl_feedback_Sts.Text.ToString() == "Y" && lbl_closed_sts.Text.ToString() == "Y")
                    {
                        lnK_btn_feedback.Enabled = false;
                        lnK_btn_feedback.CssClass = null;
                        lnK_btn_feedback.Text = "Feedback is Given.";
                        lnK_btn_feedback.ForeColor = Color.Gray;
                        lnK_btn_Close.Visible = false;
                        lbl_btn_close.Visible = true;
                        lbl_btn_close.Text = "Closed";
                    }
                    else if (lbl_closed_sts.Text.ToString() == "Y")
                    {
                        lnK_btn_Close.Visible = false;
                        lbl_btn_close.Visible = true;
                        lbl_btn_close.Text = "Closed";
                    }
                }
                else
                {
                    lnK_btn_feedback.Enabled = false;
                    lnK_btn_feedback.ForeColor = Color.Gray;
                    lnK_btn_feedback.Text = "NA";
                    lnK_btn_Close.Visible = false;
                    lbl_btn_close.Visible = true;
                    lbl_btn_close.Text = "NA";
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
       
    }

    protected void lnK_btn_Close_Command(object sender, CommandEventArgs e)
    {
        LinkButton lnK_btn_Close = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnK_btn_Close.NamingContainer;
        if (row != null)
        {
            int index = row.RowIndex; //gets the row index selected
            Label lbl_feedback_sts = (Label)gd_grievance.Rows[index].FindControl("lbl_feedback_Sts");
            string sts = lbl_feedback_sts.Text;
            if (sts == "Y")
            {
                string grievance_id = e.CommandArgument.ToString();
                object[] insertdata = new object[2];
                insertdata[0] = grievance_id.ToString();
                insertdata[1] = "U";
                string str = obj_user.Insert_online_Grievance_closed_sts(insertdata);
                if (str.ToString() != "0")
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = "Grievance is closed successfully.";
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('Please give feedback before closing the grievance.');", true);
                return;
            }
        }
        BindGrid();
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
            this.BindGrid();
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
            this.BindGrid();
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
            this.BindGrid();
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
            this.BindGrid();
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
                this.BindGrid();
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

    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
}