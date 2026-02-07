using Com.MDL.Services;
using DataProvider;
using ServiceProvider;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class OnlinePortal_Control_employee_grievance : OnlinePortalAdminSession
{
    #region Object Declaration    
    jobportal objdal = new jobportal();
    IOnline_AdminLogin objJob = new Online_AdminLogin();
    IOnlinePortal_User obj_user = new OnlinePortal_User();
    Validate objvalid = new Validate();
    #endregion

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
                    int i = objdal.ExecNonQuery("UPDATE [dbo].[tbl_Online_Grievance] SET Grievance_closed_sts='Y', Grievance_Closed_by='A', Grievance_closed_date=getdate() where Grievance_raised_date <= DATEADD(day, -30, getdate()) and Grievance_reply_sts='Y' and Grievance_closed_sts='N'");
                    Bindgrid();
                    CalculateAverageReplyDays();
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
            DataSet ds = new DataSet();
            object[] getData = new object[2];
            string where = " where Grievance_closed_sts='N' and ";
            where += Search();
            getData[0] = where.ToString();
            getData[1] = " order by Grievance_raised_date desc";
            ds = obj_user.GetGrievancebyWhere(getData);
            _PageDataSource.DataSource = ds.Tables[0].DefaultView;
            _PageDataSource.AllowPaging = true;
            _PageDataSource.PageSize = gd_employee_grievance_list.PageSize;
            _PageDataSource.CurrentPageIndex = CurrentPage;
            _PageDataSource.CurrentPageIndex = CurrentPage;
            ViewState["TotalPages"] = _PageDataSource.PageCount;
            this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
            this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
            this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
            this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
            this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
            gd_employee_grievance_list.DataSource = _PageDataSource;
            gd_employee_grievance_list.DataBind();
            gd_employee_grievance_list.Visible = true;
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

            if (!string.IsNullOrEmpty(txt_EmailId.Text.ToString()))
            {
                where += " dbo.tbl_Online_Grievance.user_email_id like '%" + xssFilter(txt_EmailId.Text.ToString()).Trim() + "%' and  ";
            }
            if (!string.IsNullOrEmpty(txt_MobileNo.Text.ToString()))
            {
                where += " dbo.tbl_Online_Grievance.user_mob_no like '%" + xssFilter(txt_MobileNo.Text.ToString()).Trim() + "%' and  ";
            }
            if (!string.IsNullOrEmpty(txt_DateOfGrievanceFrom.Text.ToString()))
            {
                where += " convert(varchar(20),dbo.tbl_Online_Grievance.Grievance_raised_date,103) >='" + xssFilter(txt_DateOfGrievanceFrom.Text.ToString()).Trim() + "' and  ";
            }
            if (!string.IsNullOrEmpty(txt_DateOfGrievanceTo.Text.ToString()))
            {
                where += " convert(varchar(20),dbo.tbl_Online_Grievance.Grievance_raised_date,103) <='" + xssFilter(txt_DateOfGrievanceTo.Text.ToString()).Trim() + "' and  ";
            }
            where += " dbo.tbl_Online_Grievance.Grievance_del_sts='N' ";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return where;
    }

    private void CalculateAverageReplyDays()
    {
        DataSet ds = new DataSet();
        ds = objJob.GetAllGrievanceRepliesDays();
        int total = ds.Tables[0].Rows.Count;
        int interval = 0;
        foreach (DataRow dr in ds.Tables[0].Rows)
        {
            if (!string.IsNullOrEmpty(dr["Reply_interval"].ToString()))
            {
                interval = interval + Convert.ToInt32(dr["Reply_interval"].ToString());
            }
        }
        float Average_days = interval / total;
        lbl_averagedays.Text = Average_days.ToString() + " Days";
    }

    protected void gd_employee_grievance_list_RowCommand(object sender, GridViewCommandEventArgs e)
    {

    }

    protected void gd_employee_grievance_list_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DataSet ds = new DataSet();
            object[] getdata = new object[1];
            Label lbl_reply_Sts = (Label)e.Row.FindControl("lbl_reply_Sts");
            LinkButton lnl_btn_Reply = (LinkButton)e.Row.FindControl("lnl_btn_Reply");
            LinkButton lnk_btn_replygiven = (LinkButton)e.Row.FindControl("lnk_btn_replygiven");
            Label lbl_openClose = (Label)e.Row.FindControl("lbl_openclose");
            Label lbl_closed_sts = (Label)e.Row.FindControl("lbl_closed_Sts");
            Label lbl = (Label)e.Row.FindControl("lbl_GrievanceId");
            LinkButton lnK_btn_Close = (LinkButton)e.Row.FindControl("lnK_btn_Close");
            getdata[0] = lbl.Text;
            ds = objJob.Online_GetDaysofReply(getdata);
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                if (lbl_reply_Sts.Text.ToString() == "Y")
                {
                    lnl_btn_Reply.Visible = false;
                    //lnl_btn_Reply.Enabled = false;
                    lnk_btn_replygiven.Visible = true;
                }
                if (lbl_closed_sts.Text.ToString() == "Y")
                {
                    lbl_openClose.Text = "Closed";
                    lnK_btn_Close.CssClass = null;
                    lnK_btn_Close.Enabled = false;
                    lnK_btn_Close.ForeColor = Color.Gray;
                    lnK_btn_Close.Text = "Closed";
                }
                else
                {
                    lbl_openClose.Text = "Open";
                    lnK_btn_Close.Enabled = true;
                }

                if (Convert.ToInt32(dr["Days"].ToString()) >= 3)
                {
                    //   e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml("#dc5e5e");
                    e.Row.Attributes.Add("name", "pending");
                }
            }
        }
    }

    protected void lnl_btn_Reply_Command(object sender, CommandEventArgs e)
    {
        //rqfv_txt_reply.Enabled = true;
        cleardata();
        ModalPopupExtender1.Show();
        tr_reply.Visible = true;
        tr_replyattachment.Visible = true;
        btnSubmit.Visible = true;
        tr_replygiven.Visible = false;
        tr_replyfile.Visible = false;
        tr_additionalreplyattachment.Visible = true;
        tr_additionalFile.Visible = false;
        hfGrievance_Id.Value = e.CommandArgument.ToString();
    }

    private bool Check_SQL_Injection()
    {
        string query_str = Request.QueryString.ToString();
        bool sts = SecureQueryString.IsQueryStringSecure(query_str);
        return sts;
    }

    #region Common functions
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
    private void cleardata()
    {
        txt_Reply.Text = string.Empty;
    }
    #endregion

    #region upload Reply file   
    private string getfile(FileUpload Filecontrol)
    {
        try
        {
            string file = "";
            string fpath = "";
            file = Filecontrol.PostedFile.FileName;
            file = Path.GetFileName(file);
            if (!file.Equals(""))
            {
                string filename = Path.GetFileNameWithoutExtension(file);
                string extenssion = Path.GetExtension(file);
                DateTime dt = DateTime.Now;
                string fname = dt.ToString().Replace("/", "");
                fname = fname.ToString().Replace(":", "");
                fname = fname.ToString().Replace(" ", "");
                file = fname + filename + extenssion;
                string s_path = Server.MapPath("../writereaddata/Grievance/");
                fpath = s_path + file;
                Filecontrol.PostedFile.SaveAs(fpath);
            }
            return file;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return "";
    }

    #endregion

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            string grievance_id = hfGrievance_Id.Value.ToString();
            object[] insertdata = new object[6];
            insertdata[0] = grievance_id.ToString();
            if (!string.IsNullOrEmpty(txt_Reply.Text.ToString()))
            {
                insertdata[1] = txt_Reply.Text.ToString();
            }
            else
            {
                insertdata[1] = DBNull.Value;
            }
            if (FileUpload1.HasFile)
            {
                var extension = objvalid.GetFileExtType(FileUpload1.FileBytes).ToUpper();

                var allowedExtensionsStr = "PDF,JPEG,JPG,PNG";

                var allowedExtensions = allowedExtensionsStr.Split(',').ToList();

                if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
                {
                    if (FileUpload1.PostedFile.ContentLength < 4096001)
                    {
                        string exxt = System.IO.Path.GetExtension(FileUpload1.PostedFile.FileName);
                        if (exxt != "")
                        {
                            insertdata[2] = getfile(FileUpload1);
                        }
                    }
                    else
                    {
                        lbl_msg.ForeColor = Color.Maroon;
                        lbl_msg.Text = "Uploaded file size exceeds";
                        return;
                    }
                }
                else
                {
                    lbl_msg.ForeColor = Color.Maroon;
                    lbl_msg.Text = "Please upload a valid file";
                    return;
                }
            }
            else
            {
                insertdata[2] = DBNull.Value;
            }
            if (FileUpload2.HasFile)
            {
                var extension = objvalid.GetFileExtType(FileUpload2.FileBytes).ToUpper();

                var allowedExtensionsStr = "PDF,JPEG,JPG,PNG";

                var allowedExtensions = allowedExtensionsStr.Split(',').ToList();

                if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
                {
                    if (FileUpload2.PostedFile.ContentLength < 4096001)
                    {
                        string exxt = System.IO.Path.GetExtension(FileUpload2.PostedFile.FileName);
                        if (exxt != "")
                        {
                            insertdata[4] = getfile(FileUpload2);
                        }
                    }
                    else
                    {
                        lbl_msg.ForeColor = Color.Maroon;
                        lbl_msg.Text = "Uploaded file size exceeds";
                        return;
                    }
                }
            }
            else
            {
                insertdata[4] = DBNull.Value;
            }
            insertdata[3] = IpAddress();
            string succcess = objJob.Insert_online_grievance_admin_reply(insertdata);
            if (succcess != "0")
            {
                cleardata();
                generate_mail(grievance_id);
                lblMessage.Visible = true;
                lblMessage.Text = "Reply sent successfully";
            }
            Bindgrid();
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
            anc_FileUpload1.HRef = "../writereaddata/Grievance/" + ds.Tables[0].Rows[0]["Grievance_filename"].ToString() + "";
            //lbl_FileUpload1.Text = ds.Tables[0].Rows[0]["Grievance_filename"].ToString();
        }
        else
        {
            anc_FileUpload1.Visible = false;
            lbl_FileUpload2.Visible = true;
            lbl_FileUpload2.Text = "NA";
        }
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        rqfv_txt_reply.Enabled = false;
        ModalPopupExtender1.Hide();
    }

    #region SendMail
    private void generate_mail(string id)
    {
        try
        {
            object[] getdata = new object[3];
            getdata[0] = "(tbl_Online_Grievance.Grievance_Id= " + id.ToString() + ")";
            DataSet ds = obj_user.GetUserDatawithGrievanceformail(getdata);
            if (ds.Tables[0].Rows.Count > 0)
            {
                string FullName = ds.Tables[0].Rows[0]["salutation"].ToString() + " " + ds.Tables[0].Rows[0]["first_name"].ToString() + " " + ds.Tables[0].Rows[0]["middle_name"].ToString() + " " + ds.Tables[0].Rows[0]["last_name"].ToString();

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["user_email_id"].ToString()))
                {
                    string from = ConfigurationManager.AppSettings["admin_Online_Portal"].ToString();
                    string strbody = "";

                    //string cc = ConfigurationManager.AppSettings["CC"].ToString();
                    //string from = ConfigurationManager.AppSettings["from"].ToString();

                    string cc = "";
                    string to = ds.Tables[0].Rows[0]["user_email_id"].ToString();

                    string subject = "Grievance on " + ds.Tables[0].Rows[0]["Subject_Name"].ToString() + " by ex-employee " + FullName.ToString();
                    strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
                    strbody += "<b>Sir/Madam, </b></td></tr>";
                    strbody += "<tr><td><br>Our submission to the your grievance is as below: </td></tr>";
                    //strbody += "<br><br>Following are the Details ";
                    strbody += "<br><br><tr><td>" + ds.Tables[0].Rows[0]["Grievance_reply"].ToString() + "</td></tr>";
                    //strbody += "<tr><td>User Email_Id</td><td>" + ds.Tables[0].Rows[0]["user_email_id"].ToString() + "</td></tr>";
                    //strbody += "<tr><td>User Mobile No</td><td>" + ds.Tables[0].Rows[0]["user_mob_no"].ToString() + "</td></tr></table>";
                    strbody += "<br><tr><td>Kindly check the Retirement Portal for details.<br /><br /></td></tr>";
                    strbody += "<br><tr><td>Regards,</td></tr><br><tr><td><b>Mazagon Dock Shipbuilders Limited.</b></td></tr><br /><br />";
                    strbody += "<br /><br /><strong><em>* This is system generated mail please do not reply back.</em></strong> </font> </td></tr></table>";
                    objdal.sendMail_Online(to, from, strbody, subject, cc);
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    #endregion

    public string xssFilter(string str)
    {
        return Microsoft.Security.Application.Encoder.HtmlEncode(str);
    }

    protected void btn_search_Click(object sender, EventArgs e)
    {
        try
        {
            CurrentPage = 0;//
            Bindgrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void lnK_btn_Close_Command(object sender, CommandEventArgs e)
    {
        string grievance_id = e.CommandArgument.ToString();
        object[] insertdata = new object[2];
        insertdata[0] = grievance_id.ToString();
        insertdata[1] = "A";
        string str = obj_user.Insert_online_Grievance_closed_sts(insertdata);
        if (str.ToString() != "0")
        {
            lblMessage.Visible = true;
            lblMessage.Text = "Grievance is closed successfully.";
        }
        Bindgrid();
    }

    protected void gd_employee_grievance_list_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (Session["Login_cat"].ToString().Trim() == "SUPER")
        {
            ((DataControlField)gd_employee_grievance_list.Columns
                .Cast<DataControlField>()
                .Where(fld => fld.HeaderText == "Close")
                .SingleOrDefault()).Visible = true;
        }
    }

    protected void lnk_btn_replygiven_Command(object sender, CommandEventArgs e)
    {
        ModalPopupExtender1.Show();
        tr_reply.Visible = false;
        tr_replyattachment.Visible = false;
        tr_additionalreplyattachment.Visible = false;
        tr_replygiven.Visible = true;
        tr_replyfile.Visible = true;
        tr_additionalFile.Visible = true;
        btnSubmit.Visible = false;
        hfGrievance_Id.Value = e.CommandArgument.ToString();
        string Grievance_id = e.CommandArgument.ToString();
        DataSet ds = new DataSet();
        object[] getData = new object[2];
        getData[0] = " where Grievance_Id = " + Grievance_id.ToString();
        getData[1] = " order by Grievance_raised_date desc";
        ds = obj_user.GetGrievancebyWhere(getData);
        if (ds.Tables[0].Rows != null)
        {
            lbl_reply.Text = ds.Tables[0].Rows[0]["Grievance_reply"].ToString();
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Grievance_reply_filename"].ToString()))
            {
                anc_reply_filename.Visible = true;
                lbl_reply_filename1.Visible = false;
                anc_reply_filename.HRef = "../writereaddata/Grievance/" + ds.Tables[0].Rows[0]["Grievance_reply_filename"].ToString() + "";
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
                anc_additional_filename.HRef = "../writereaddata/Grievance/" + ds.Tables[0].Rows[0]["Grievance_additional_filename"].ToString() + "";
                //lbl_reply_filename.Text = ds.Tables[0].Rows[0]["Grievance_reply_filename"].ToString();
            }
            else
            {
                anc_additional_filename.Visible = false;
                lbl_additional_filename1.Visible = true;
                lbl_additional_filename1.Text = "NA";
            }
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

}