using Com.MDL.Services;
using ServiceProvider;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class EmployeePortal_Control_Payslip_Add : EmployeePortalAdminSession
{
    #region Object Declaration
    jobportal objdal = new jobportal();
    IEmployee_AdminLogin objEmp = new Employee_Admin();
    Validate objvalid = new Validate();
    public int fileUploadCount = 0;
    #endregion

    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            #region check sql injection
            if (Check_SQL_Injection() == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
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
            if (!Page.IsPostBack)
            {
                if (Session["User_id"] != null || (Session["Login_cat"] != null))
                {
                    GetYearsList();
                    GetMonthList();
                }
                else
                {
                    Session.Clear();
                    Session.Abandon();
                    Response.Redirect("Logout.aspx", false);
                }
            }
            #endregion
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    #endregion

    //#region Button Click Events
    //protected void btn_upload_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        string Year = ddlYearList.SelectedItem.Text;
    //        string Month = ddlMonthList.SelectedItem.Text;
    //        string filepath = Server.MapPath(ConfigurationManager.AppSettings["Employee_Payslip_Uploadfiles"].ToString());
    //        if (string.IsNullOrEmpty(filepath))
    //        {
    //            throw new Exception("File Path Not Found.");
    //        }
    //        if (!Directory.Exists(filepath))
    //        {
    //            Directory.CreateDirectory(filepath);
    //        }

    //        if (!Directory.Exists(filepath + "\\" + Year + "\\" + Month))
    //        {
    //            Directory.CreateDirectory(filepath + "\\" + Year + "\\" + Month);
    //        }

    //        HttpFileCollection UploadFiles = Request.Files;

    //        // Create DataTable
    //        DataTable dtPayslipFile = new DataTable();
    //        dtPayslipFile.Columns.Add("Emp_PNO", typeof(string));
    //        dtPayslipFile.Columns.Add("Payslip_File_Name", typeof(string));
    //        dtPayslipFile.Columns.Add("Month", typeof(string));
    //        dtPayslipFile.Columns.Add("Year", typeof(int));
    //        dtPayslipFile.Columns.Add("Added_on", typeof(DateTime));
    //        dtPayslipFile.Columns.Add("Mod_on", typeof(DateTime));
    //        dtPayslipFile.Columns.Add("Added_Ip", typeof(string));
    //        dtPayslipFile.Columns.Add("Mod_Ip", typeof(string));
    //        dtPayslipFile.Columns.Add("Del_sts", typeof(string));
    //        dtPayslipFile.Columns.Add("Status", typeof(string));
    //        dtPayslipFile.Columns.Add("Error", typeof(Int16));
    //        dtPayslipFile.Columns.Add("Message", typeof(string));

    //        fileUploadCount = 0;
    //        for (int i = 0; i < UploadFiles.Count; i++)
    //        {
    //            string fileName = fu_UploadFile.FileName;  //Akash
    //            string pattern = @".*\..*\..*"; //Akash, This pattern checks for two or more dots in the filename

    //            if (!System.Text.RegularExpressions.Regex.IsMatch(fileName, pattern)) //Akash
    //            {
    //                if (UploadFiles.GetKey(i).Contains("fu_UploadFile"))
    //                {
    //                    fileUploadCount += 1;
    //                    HttpPostedFile UserPostedFile = UploadFiles[i];
    //                    string Extension = Path.GetExtension(UserPostedFile.FileName);
    //                    var extension = objvalid.GetFileExtType(fu_UploadFile.FileBytes).ToUpper();
    //                    string FileName = Path.GetFileName(UserPostedFile.FileName.ToString().Replace(" ", ""));
    //                    string newFileName = Path.GetFileNameWithoutExtension(UserPostedFile.FileName.ToString().Replace(" ", ""));
    //                    string UploadedFileName = newFileName + "_" + Month + "_" + Year + "_" + "Payslip.pdf";
    //                    var allowedExtensionsStr = "PDF";
    //                    var allowedExtensions = allowedExtensionsStr.Split(',').ToList();
    //                    if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
    //                    {
    //                        try
    //                        {
    //                            UserPostedFile.SaveAs(filepath + "\\" + Year + "\\" + Month + "\\" + UploadedFileName);
    //                            dtPayslipFile.Rows.Add(newFileName, UploadedFileName, Month, Year, DateTime.Now, DateTime.Now, IpAddress(), IpAddress(), "N", "APP", 0, "");
    //                        }
    //                        catch (Exception ex)
    //                        {
    //                            dtPayslipFile.Rows.Add("", UploadedFileName, Month, Year, DateTime.Now, DateTime.Now, IpAddress(), IpAddress(), "Y", "APP", 1, ex.Message);
    //                        }
    //                    }
    //                    else
    //                    {
    //                        lblMessage.Visible = true;
    //                        lblMessage.Text = "Please upload a valid file";
    //                        return;
    //                    }
    //                }
    //            }
    //        }
    //        string strMsg = objEmp.EmployeePayslipInsertUpdate(dtPayslipFile);
    //        if (strMsg == "1")
    //        {
    //            Bindgrid();
    //            lblMessage.Visible = true;
    //            lblMessage.Text = "Payslip uploaded successfully";
    //        }
    //        else
    //        {
    //            throw new Exception("Something went wrong");
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        lblMessage.Visible = true;
    //        lblMessage.Text = ex.Message;
    //    }
    //}
    //#endregion

    #region Button Click Events
    protected void btn_upload_Click(object sender, EventArgs e)
    {
        try
        {
            string Year = ddlYearList.SelectedItem.Text;
            string Month = ddlMonthList.SelectedItem.Text;

            string basePath = Server.MapPath(
                ConfigurationManager.AppSettings["Employee_Payslip_Uploadfiles"].ToString()
            );

            if (string.IsNullOrEmpty(basePath))
                throw new Exception("File path not configured.");

            string uploadPath = Path.Combine(basePath, Year, Month);

            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            // 🔹 Prepare DataTable
            DataTable dtPayslipFile = new DataTable();
            dtPayslipFile.Columns.Add("Emp_PNO", typeof(string));
            dtPayslipFile.Columns.Add("Payslip_File_Name", typeof(string));
            dtPayslipFile.Columns.Add("Month", typeof(string));
            dtPayslipFile.Columns.Add("Year", typeof(int));
            dtPayslipFile.Columns.Add("Added_on", typeof(DateTime));
            dtPayslipFile.Columns.Add("Mod_on", typeof(DateTime));
            dtPayslipFile.Columns.Add("Added_Ip", typeof(string));
            dtPayslipFile.Columns.Add("Mod_Ip", typeof(string));
            dtPayslipFile.Columns.Add("Del_sts", typeof(string));
            dtPayslipFile.Columns.Add("Status", typeof(string));
            dtPayslipFile.Columns.Add("Error", typeof(short));
            dtPayslipFile.Columns.Add("Message", typeof(string));

            HttpFileCollection files = Request.Files;
            fileUploadCount = 0;

            for (int i = 0; i < files.Count; i++)
            {
                if (!files.GetKey(i).Contains("fu_UploadFile"))
                    continue;

                HttpPostedFile postedFile = files[i];

                if (postedFile == null || postedFile.ContentLength == 0)
                    continue;

                fileUploadCount++;

                string originalName = Path.GetFileName(postedFile.FileName);
                string empPNO = Path.GetFileNameWithoutExtension(originalName);

                string finalFileName =
                    empPNO + "_" + Month + "_" + Year + "_Payslip.pdf";

                try
                {
                    // 🔐 CENTRAL SECURE UPLOAD
                    string storedFile = SecureUploadHelper.SaveFile(
                        postedFile,
                        uploadPath,
                        new string[] { ".pdf" },
                        2048 // 2 MB
                    );

                    // Rename to business filename
                    string finalPath = Path.Combine(uploadPath, finalFileName);
                    File.Move(
                        Path.Combine(uploadPath, storedFile),
                        finalPath
                    );

                    dtPayslipFile.Rows.Add(
                        empPNO,
                        finalFileName,
                        Month,
                        Convert.ToInt32(Year),
                        DateTime.Now,
                        DateTime.Now,
                        IpAddress(),
                        IpAddress(),
                        "N",
                        "APP",
                        0,
                        ""
                    );
                }
                catch (Exception ex)
                {
                    dtPayslipFile.Rows.Add(
                        empPNO,
                        finalFileName,
                        Month,
                        Convert.ToInt32(Year),
                        DateTime.Now,
                        DateTime.Now,
                        IpAddress(),
                        IpAddress(),
                        "Y",
                        "APP",
                        1,
                        ex.Message
                    );
                }
            }

            string result = objEmp.EmployeePayslipInsertUpdate(dtPayslipFile);

            if (result == "1")
            {
                Bindgrid();
                lblMessage.Visible = true;
                lblMessage.Text = "Payslip uploaded successfully";
            }
            else
            {
                throw new Exception("Database insert failed.");
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
            lblMessage.Visible = true;
            lblMessage.Text = "Invalid or unsafe PDF file. Upload blocked.";
        }
    }
    #endregion


    #region Common Functions
    private void GetYearsList()
    {
        int year = DateTime.Now.Year;
        for (int i = year; i >= year - 5; i--)
        {
            ListItem li = new ListItem(i.ToString());
            ddlYearList.Items.Add(li);
        }
        ddlYearList.Items.FindByText(year.ToString()).Selected = true;
    }

    private void GetMonthList()
    {
        List<string> dateList = new List<string>();
        DateTime dt = DateTime.Now;
        for (int i = 1; i <= 6; i++)
        {
            dt = dt.AddMonths(-1);
            var month = dt.ToString("MMMM");
            var year = dt.Year;
            dateList.Add(String.Format("{0}", month));
        }
        ddlMonthList.DataSource = dateList;
        ddlMonthList.DataBind();
    }

    private bool Check_SQL_Injection()
    {
        string query_str = Request.QueryString.ToString();
        bool sts = SecureQueryString.IsQueryStringSecure(query_str);
        return sts;
    }

    private void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");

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

    #region BindGrid and Search
    private void Bindgrid()
    {
        try
        {
            string Year = ddlYearList.SelectedItem.Text;
            string Month = ddlMonthList.SelectedItem.Text;
            object[] insertdata = new object[2];
            insertdata[0] = Month;
            insertdata[1] = Year;
            DataSet ds = objEmp.GetEmployeePayslipDetailsByWhereClause(insertdata);

            int Total_Success_Uploaded = fileUploadCount - Convert.ToInt32(ds.Tables[1].Rows[0]["Total_Issue"].ToString());

            lbl_count.Text = "Total Uploaded Count" + " : " + fileUploadCount + ", " + "Total Issues Count" + " : " + ds.Tables[1].Rows[0]["Total_Issue"].ToString() + ", " + "Total Success Count" + " : " + Total_Success_Uploaded;
            lbl_count.Visible = true;
            _PageDataSource.DataSource = ds.Tables[0].DefaultView;
            _PageDataSource.AllowPaging = true;
            _PageDataSource.PageSize = gd_Payslip_Uploaded_details_list.PageSize;
            _PageDataSource.CurrentPageIndex = CurrentPage;
            _PageDataSource.CurrentPageIndex = CurrentPage;
            ViewState["TotalPages"] = _PageDataSource.PageCount;
            this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
            this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
            this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
            this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
            this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
            gd_Payslip_Uploaded_details_list.DataSource = _PageDataSource;
            gd_Payslip_Uploaded_details_list.DataBind();
            gd_Payslip_Uploaded_details_list.Visible = true;
            doPaging();
            dlPaging.Visible = true;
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
            string Year = ddlYearList.SelectedItem.Text;
            string Month = ddlMonthList.SelectedItem.Text;
            where += " dbo_mdl.tbl_Employee_Payslip_File_Details.Del_Sts='N' and dbo_mdl.tbl_Employee_Payslip_File_Details.[Error] = 1 and dbo_mdl.tbl_Employee_Payslip_File_Details.[Month] = '" + Month + "' and dbo_mdl.tbl_Employee_Payslip_File_Details.[Year]=" + Year + "";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return where;
    }
    #endregion
}