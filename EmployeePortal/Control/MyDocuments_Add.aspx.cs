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

public partial class EmployeePortal_Control_MyDocuments_Add : EmployeePortalAdminSession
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

    #region Button Click Events
    //protected void btn_upload_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        int count = 0;

    //        string Year = ddlYearList.SelectedItem.Text;            
    //        string filepath = Server.MapPath(ConfigurationManager.AppSettings["Employee_MyDocuments_Uploadfiles"].ToString());
    //        if (string.IsNullOrEmpty(filepath))
    //        {
    //            throw new Exception("File Path Not Found.");
    //        }
    //        if (!Directory.Exists(filepath))
    //        {
    //            Directory.CreateDirectory(filepath);
    //        }

    //        if (!Directory.Exists(filepath + "\\" + Year ))
    //        {
    //            Directory.CreateDirectory(filepath + "\\" + Year );
    //        }

    //        HttpFileCollection UploadFiles = Request.Files;

    //        // Create DataTable
    //        DataTable dtDocuments = new DataTable();
    //        dtDocuments.Columns.Add("Emp_PNO", typeof(string));
    //        dtDocuments.Columns.Add("File_Name", typeof(string));
    //        dtDocuments.Columns.Add("Document_type", typeof(string));
    //        dtDocuments.Columns.Add("Year", typeof(int));
    //        dtDocuments.Columns.Add("Added_on", typeof(DateTime));
    //        dtDocuments.Columns.Add("Mod_on", typeof(DateTime));
    //        dtDocuments.Columns.Add("Added_Ip", typeof(string));
    //        dtDocuments.Columns.Add("Mod_Ip", typeof(string));
    //        dtDocuments.Columns.Add("Del_sts", typeof(string));
    //        dtDocuments.Columns.Add("Status", typeof(string));
    //        dtDocuments.Columns.Add("Error", typeof(Int16));
    //        dtDocuments.Columns.Add("Message", typeof(string));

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
    //                    string FileName = Path.GetFileName(UserPostedFile.FileName.ToString().Replace(" ", ""));
    //                    string newFileName = Path.GetFileNameWithoutExtension(UserPostedFile.FileName.ToString().Replace(" ", ""));
    //                    string[] file = newFileName.Split('_');
    //                    string EmployeeId = file[0].ToString();
    //                    var extension = objvalid.GetFileExtType(fu_UploadFile.FileBytes).ToUpper();
    //                    var allowedExtensionsStr = "PDF";
    //                    var allowedExtensions = allowedExtensionsStr.Split(',').ToList();
    //                    if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
    //                    {
    //                        string UploadedFileName = "";
    //                        if (ddltype.SelectedItem.Value == "1")
    //                        {
    //                            UploadedFileName = EmployeeId + "_" + Year + "_" + "Confimration_letter.pdf";
    //                            try
    //                            {
    //                                UserPostedFile.SaveAs(filepath + "\\" + Year + "\\" + UploadedFileName);
    //                                dtDocuments.Rows.Add(EmployeeId, UploadedFileName, ddltype.SelectedItem.Text, Year, DateTime.Now, DateTime.Now, IpAddress(), IpAddress(), "N", "APP", 0, "");
    //                            }
    //                            catch (Exception ex)
    //                            {
    //                                dtDocuments.Rows.Add("", UploadedFileName, ddltype.SelectedItem.Text, Year, DateTime.Now, DateTime.Now, IpAddress(), IpAddress(), "Y", "APP", 1, ex.Message);
    //                            }
    //                        }
    //                        else if (ddltype.SelectedItem.Value == "2")
    //                        {
    //                            UploadedFileName = EmployeeId + "_" + Year + "_" + "Increment_letter.pdf";
    //                            try
    //                            {
    //                                UserPostedFile.SaveAs(filepath + "\\" + Year + "\\" + UploadedFileName);
    //                                dtDocuments.Rows.Add(EmployeeId, UploadedFileName, ddltype.SelectedItem.Text, Year, DateTime.Now, DateTime.Now, IpAddress(), IpAddress(), "N", "APP", 0, "");
    //                            }
    //                            catch (Exception ex)
    //                            {
    //                                dtDocuments.Rows.Add("", UploadedFileName, ddltype.SelectedItem.Text, Year, DateTime.Now, DateTime.Now, IpAddress(), IpAddress(), "Y", "APP", 1, ex.Message);
    //                            }
    //                        }
    //                        else if (ddltype.SelectedItem.Value == "3")
    //                        {
    //                            UploadedFileName = EmployeeId + "_" + Year + "_" + "Payrevision_letter.pdf";
    //                            try
    //                            {
    //                                UserPostedFile.SaveAs(filepath + "\\" + Year + "\\" + UploadedFileName);
    //                                dtDocuments.Rows.Add(EmployeeId, UploadedFileName, ddltype.SelectedItem.Text, Year, DateTime.Now, DateTime.Now, IpAddress(), IpAddress(), "N", "APP", 0, "");
    //                            }
    //                            catch (Exception ex)
    //                            {
    //                                dtDocuments.Rows.Add("", UploadedFileName, ddltype.SelectedItem.Text, Year, DateTime.Now, DateTime.Now, IpAddress(), IpAddress(), "Y", "APP", 1, ex.Message);
    //                            }
    //                        }
    //                        else
    //                        {
    //                            dtDocuments.Rows.Add("", UploadedFileName, ddltype.SelectedItem.Text, Year, DateTime.Now, DateTime.Now, IpAddress(), IpAddress(), "Y", "APP", 1, "Please select only pdf file.");
    //                        }
    //                    }
    //                    else
    //                    {
    //                        count++;
    //                    }
    //                }
    //            }
    //        } 
    //        if(count == 0) 
    //        {
    //            string strMsg = objEmp.EmployeemydocumentsInsertUpdate(dtDocuments);
    //            if (strMsg == "1")
    //            {
    //                Bindgrid();
    //                lblMessage.Visible = true;
    //                lblMessage.Text = "Documets uploaded successfully";
    //            }
    //            else
    //            {
    //                throw new Exception("Something went wrong");
    //            }
    //        }
    //        else
    //        {
    //            lblMessage.Visible = true;
    //            lblMessage.Text = "Invalid File.";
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
            int count = 0;

            string Year = ddlYearList.SelectedItem.Text;
            string basePath = Server.MapPath(ConfigurationManager.AppSettings["Employee_MyDocuments_Uploadfiles"].ToString());

            if (string.IsNullOrEmpty(basePath))
                throw new Exception("File Path Not Found.");

            if (!Directory.Exists(basePath))
                Directory.CreateDirectory(basePath);

            string yearPath = Path.Combine(basePath, Year);
            if (!Directory.Exists(yearPath))
                Directory.CreateDirectory(yearPath);

            HttpFileCollection uploadFiles = Request.Files;

            DataTable dtDocuments = new DataTable();
            dtDocuments.Columns.Add("Emp_PNO", typeof(string));
            dtDocuments.Columns.Add("File_Name", typeof(string));
            dtDocuments.Columns.Add("Document_type", typeof(string));
            dtDocuments.Columns.Add("Year", typeof(int));
            dtDocuments.Columns.Add("Added_on", typeof(DateTime));
            dtDocuments.Columns.Add("Mod_on", typeof(DateTime));
            dtDocuments.Columns.Add("Added_Ip", typeof(string));
            dtDocuments.Columns.Add("Mod_Ip", typeof(string));
            dtDocuments.Columns.Add("Del_sts", typeof(string));
            dtDocuments.Columns.Add("Status", typeof(string));
            dtDocuments.Columns.Add("Error", typeof(Int16));
            dtDocuments.Columns.Add("Message", typeof(string));

            for (int i = 0; i < uploadFiles.Count; i++)
            {
                if (!uploadFiles.GetKey(i).Contains("fu_UploadFile"))
                    continue;

                HttpPostedFile postedFile = uploadFiles[i];

                // 🔒 Block double extension
                if (System.Text.RegularExpressions.Regex.IsMatch(postedFile.FileName, @".*\..*\..*"))
                {
                    count++;
                    continue;
                }

                string originalName = Path.GetFileNameWithoutExtension(postedFile.FileName);
                string[] parts = originalName.Split('_');

                if (parts.Length == 0)
                {
                    count++;
                    continue;
                }

                string employeeId = parts[0];
                string documentType = ddltype.SelectedItem.Text;
                string storedFileName = "";

                try
                {
                    // 🔒 Central secure upload
                    string tempFileName = SecureUploadHelper.SaveFile(
                        postedFile,
                        yearPath,
                        new[] { ".pdf" },
                        2048 // 2 MB
                    );

                    // Rename AFTER validation
                    if (ddltype.SelectedItem.Value == "1")
                        storedFileName = $"{employeeId}_{Year}_Confimration_letter.pdf";
                    else if (ddltype.SelectedItem.Value == "2")
                        storedFileName = $"{employeeId}_{Year}_Increment_letter.pdf";
                    else if (ddltype.SelectedItem.Value == "3")
                        storedFileName = $"{employeeId}_{Year}_Payrevision_letter.pdf";
                    else
                    {
                        File.Delete(Path.Combine(yearPath, tempFileName));
                        count++;
                        continue;
                    }

                    File.Move(
                        Path.Combine(yearPath, tempFileName),
                        Path.Combine(yearPath, storedFileName)
                    );

                    dtDocuments.Rows.Add(
                        employeeId,
                        storedFileName,
                        documentType,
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
                    dtDocuments.Rows.Add(
                        "",
                        "",
                        documentType,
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
                    count++;
                }
            }

            if (count == 0)
            {
                string result = objEmp.EmployeemydocumentsInsertUpdate(dtDocuments);
                if (result == "1")
                {
                    Bindgrid();
                    lblMessage.Visible = true;
                    lblMessage.Text = "Documents uploaded successfully";
                }
                else
                {
                    throw new Exception("Database operation failed");
                }
            }
            else
            {
                lblMessage.Visible = true;
                lblMessage.Text = "One or more files were invalid or unsafe.";
            }
        }
        catch (Exception ex)
        {
            lblMessage.Visible = true;
            lblMessage.Text = ex.Message;
            showError(ex.ToString());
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
            object[] insertdata = new object[2];
            insertdata[0] = Search();
            DataSet ds = objEmp.GetEmployeemydocumentsDetailsByWhereClause(insertdata);

            int Total_Success_Uploaded = fileUploadCount - Convert.ToInt32(ds.Tables[1].Rows[0]["Total_Issue"].ToString());

            lbl_count.Text = "Total Uploaded Count" + " : " + fileUploadCount + ", " + "Total Issues Count" + " : " + ds.Tables[1].Rows[0]["Total_Issue"].ToString() + ", " + "Total Success Count" + " : " + Total_Success_Uploaded;
            lbl_count.Visible = true;
            _PageDataSource.DataSource = ds.Tables[0].DefaultView;
            _PageDataSource.AllowPaging = true;
            _PageDataSource.PageSize = gd_documents_Uploaded_details_list.PageSize;
            _PageDataSource.CurrentPageIndex = CurrentPage;
            _PageDataSource.CurrentPageIndex = CurrentPage;
            ViewState["TotalPages"] = _PageDataSource.PageCount;
            this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
            this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
            this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
            this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
            this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
            gd_documents_Uploaded_details_list.DataSource = _PageDataSource;
            gd_documents_Uploaded_details_list.DataBind();
            gd_documents_Uploaded_details_list.Visible = true;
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
            where += " dbo_mdl.tbl_Employee_mydocuments.Del_Sts='N' and dbo_mdl.tbl_Employee_mydocuments.[Year]=" + Year + "";
            if (ddltype.SelectedItem.Value.ToString() != "0")
            {
                where += " and dbo_mdl.tbl_Employee_mydocuments.Document_type='" + ddltype.SelectedItem.Text.ToString() + "'";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return where;
    }
    #endregion
}