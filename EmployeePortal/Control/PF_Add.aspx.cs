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

public partial class EmployeePortal_Control_PF_Add : EmployeePortalAdminSession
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
            if (!Page.IsPostBack)
            {
                if (Session["User_id"] != null || (Session["Login_cat"] != null))
                {
                    GetYearsList();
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
    #endregion

    #region Button Click Events
    //protected void btn_upload_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        string Year = ddlYearList.SelectedItem.Text;
    //        string Month = "";
    //        string filepath = Server.MapPath(ConfigurationManager.AppSettings["Employee_PF_Uploadfiles"].ToString());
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
    //        DataTable dtPFFile = new DataTable();
    //        dtPFFile.Columns.Add("Emp_PNO", typeof(string));
    //        dtPFFile.Columns.Add("PF_File_Name", typeof(string));
    //        dtPFFile.Columns.Add("Month", typeof(string));
    //        dtPFFile.Columns.Add("Year", typeof(string));
    //        dtPFFile.Columns.Add("Added_on", typeof(DateTime));
    //        dtPFFile.Columns.Add("Mod_on", typeof(DateTime));
    //        dtPFFile.Columns.Add("Added_Ip", typeof(string));
    //        dtPFFile.Columns.Add("Mod_Ip", typeof(string));
    //        dtPFFile.Columns.Add("Del_sts", typeof(string));
    //        dtPFFile.Columns.Add("Status", typeof(string));
    //        dtPFFile.Columns.Add("Error", typeof(Int16));
    //        dtPFFile.Columns.Add("Message", typeof(string));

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
    //                    var extension = objvalid.GetFileExtType(fu_UploadFile.FileBytes).ToUpper();
    //                    string FileName = Path.GetFileName(UserPostedFile.FileName.ToString().Replace(" ", ""));
    //                    string newFileName = Path.GetFileNameWithoutExtension(UserPostedFile.FileName.ToString().Replace(" ", ""));
    //                    string UploadedFileName = newFileName + "_" + Year + "_" + "PF.pdf";
    //                    var allowedExtensionsStr = "PDF";
    //                    var allowedExtensions = allowedExtensionsStr.Split(',').ToList();
    //                    if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
    //                    {
    //                        try
    //                        {
    //                            UserPostedFile.SaveAs(filepath + "\\" + Year + "\\" + UploadedFileName);
    //                            dtPFFile.Rows.Add(newFileName, UploadedFileName, Month, Year, DateTime.Now, DateTime.Now, IpAddress(), IpAddress(), "N", "APP", 0, "");
    //                        }
    //                        catch (Exception ex)
    //                        {
    //                            dtPFFile.Rows.Add("", UploadedFileName, Month, Year, DateTime.Now, DateTime.Now, IpAddress(), IpAddress(), "Y", "APP", 1, ex.Message);
    //                        }
    //                    }
    //                    else
    //                    {
    //                        // dtPFFile.Rows.Add("", UploadedFileName, Month, Year, DateTime.Now, DateTime.Now, IpAddress(), IpAddress(), "Y", "APP", 1, "Please select only pdf file.");
    //                        lblMessage.Visible = true;
    //                        lblMessage.Text = "Please upload a valid file";
    //                        return;
    //                    }
    //                }
    //            }
    //        }
    //        string strMsg = objEmp.EmployeePFInsertUpdate(dtPFFile);
    //        if (strMsg == "1")
    //        {
    //            Bindgrid();
    //            lblMessage.Visible = true;
    //            lblMessage.Text = "PF uploaded successfully";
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

    protected void btn_upload_Click(object sender, EventArgs e)
    {
        try
        {
            string Year = ddlYearList.SelectedItem.Text;
            string Month = ""; // as per your logic

            string basePath = Server.MapPath(
                ConfigurationManager.AppSettings["Employee_PF_Uploadfiles"].ToString()
            );

            if (string.IsNullOrEmpty(basePath))
                throw new Exception("File path not configured.");

            string uploadPath = Path.Combine(basePath, Year, Month);

            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            //  Prepare DataTable
            DataTable dtPFFile = new DataTable();
            dtPFFile.Columns.Add("Emp_PNO", typeof(string));
            dtPFFile.Columns.Add("PF_File_Name", typeof(string));
            dtPFFile.Columns.Add("Month", typeof(string));
            dtPFFile.Columns.Add("Year", typeof(string));
            dtPFFile.Columns.Add("Added_on", typeof(DateTime));
            dtPFFile.Columns.Add("Mod_on", typeof(DateTime));
            dtPFFile.Columns.Add("Added_Ip", typeof(string));
            dtPFFile.Columns.Add("Mod_Ip", typeof(string));
            dtPFFile.Columns.Add("Del_sts", typeof(string));
            dtPFFile.Columns.Add("Status", typeof(string));
            dtPFFile.Columns.Add("Error", typeof(short));
            dtPFFile.Columns.Add("Message", typeof(string));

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
                string finalFileName = empPNO + "_" + Year + "_PF.pdf";

                try
                {
                    // 🔐 CENTRAL SECURE VALIDATION & SAVE
                    string tempFileName = SecureUploadHelper.SaveFile(
                        postedFile,
                        uploadPath,
                        new string[] { ".pdf" },
                        2048 // 2 MB
                    );

                    // Rename to business filename
                    string finalPath = Path.Combine(uploadPath, finalFileName);
                    File.Move(
                        Path.Combine(uploadPath, tempFileName),
                        finalPath
                    );

                    dtPFFile.Rows.Add(
                        empPNO,
                        finalFileName,
                        Month,
                        Year,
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
                    dtPFFile.Rows.Add(
                        empPNO,
                        finalFileName,
                        Month,
                        Year,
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

            string result = objEmp.EmployeePFInsertUpdate(dtPFFile);

            if (result == "1")
            {
                Bindgrid();
                lblMessage.Visible = true;
                lblMessage.Text = "PF uploaded successfully";
            }
            else
            {
                throw new Exception("Database insert failed");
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
        int currentYear = DateTime.Today.Year;
        ddlYearList.Items.Clear();
        string year = "";
        for (int i = 0; i <= 5; i++)
        {
            int fy = currentYear - i;
            int fy1 = fy + 1;
            if (DateTime.Now.Date > Convert.ToDateTime(fy + "-03-31").Date)
            {
                ddlYearList.Items.Add(fy.ToString() + "-" + fy1.ToString());
            }
            if (i == 0)
            {
                year = fy.ToString() + "-" + fy1.ToString();
            }
        }
        ddlYearList.Items.FindByText(year.ToString()).Selected = true;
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
            string Month = "";
            object[] insertdata = new object[1];
            insertdata[0] = Year;
            DataSet ds = objEmp.GetEmployeePFDetailsByWhereClause(insertdata);

            int Total_Success_Uploaded = fileUploadCount - Convert.ToInt32(ds.Tables[1].Rows[0]["Total_Issue"].ToString());

            lbl_count.Text = "Total Uploaded Count" + " : " + fileUploadCount + ", " + "Total Issues Count" + " : " + ds.Tables[1].Rows[0]["Total_Issue"].ToString() + ", " + "Total Success Count" + " : " + Total_Success_Uploaded;
            lbl_count.Visible = true;
            _PageDataSource.DataSource = ds.Tables[0].DefaultView;
            _PageDataSource.AllowPaging = true;
            _PageDataSource.PageSize = gd_PF_Uploaded_details_list.PageSize;
            _PageDataSource.CurrentPageIndex = CurrentPage;
            _PageDataSource.CurrentPageIndex = CurrentPage;
            ViewState["TotalPages"] = _PageDataSource.PageCount;
            this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
            this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
            this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
            this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
            this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
            gd_PF_Uploaded_details_list.DataSource = _PageDataSource;
            gd_PF_Uploaded_details_list.DataBind();
            gd_PF_Uploaded_details_list.Visible = true;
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
            string Month = "";
            where += " dbo_mdl.tbl_Employee_PF_File_Details.Del_Sts='N' and dbo_mdl.tbl_Employee_PF_File_Details.[Error] = 1 And dbo_mdl.tbl_Employee_PF_File_Details.[Year]=" + Year + "";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return where;
    }
    #endregion
}