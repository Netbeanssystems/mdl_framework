using System;
using System.Data;
using System.Web.UI;
using Com.MDL.Services;
using System.IO;
using System.Web;
using ServiceProvider;
using System.Configuration;
using Microsoft.Security.Application;
using System.Linq;

public partial class EmployeePortal_Control_NoticeBoard_Add : EmployeePortalAdminSession
{
    jobportal objdal = new jobportal();
    IEmployee_AdminLogin objEmp = new Employee_Admin();
    Validate objvalid = new Validate();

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
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null && Request.QueryString["title"] != null)
                {
                    string de_id = objdal.Decode(Request.QueryString["id"]);
                    string job_title = (Request.QueryString["title"].ToString());
                    string mess_title = objdal.Decode(Request.QueryString["title"].ToString());
                    Bind_UploadNoticeBoardById();
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    #endregion

    #region show error
    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");

    }
    #endregion

    #region Submit button Click
    //protected void btn_submit_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        #region Sql Injection for Input Field
    //        if (SecureQueryString.IsQueryStringSecure(txtNoticeBoardContent.Text.ToString()) == false)
    //        {
    //            Response.Redirect("../Error.aspx", false);
    //            Context.ApplicationInstance.CompleteRequest();
    //            return;
    //        }

    //        #endregion

    //        #region Security

    //        if (fu_UploadFile.HasFile)
    //        {
    //            string fileName = fu_UploadFile.FileName;  //Akash
    //            string pattern = @".*\..*\..*"; //Akash, This pattern checks for two or more dots in the filename

    //            if (!System.Text.RegularExpressions.Regex.IsMatch(fileName, pattern)) //Akash
    //            {
    //                if (fu_UploadFile.PostedFile.ContentLength > 209715200)
    //                {
    //                    lblMessage.Visible = true;
    //                    lblMessage.Text = "Maximum file size limit is 200 MB.";
    //                    return;
    //                }
    //                var extension = objvalid.GetFileExtType(fu_UploadFile.FileBytes).ToUpper();
    //                var allowedExtensionsStr = "PDF";
    //                var allowedExtensions = allowedExtensionsStr.Split(',').ToList();
    //                if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
    //                {
    //                }
    //                else
    //                {
    //                    lblMessage.Visible = true;
    //                    lblMessage.Text = "Invalid Extension.. Select .pdf Extension File";
    //                    return;
    //                }
    //            }
    //        }
    //        else
    //        {
    //            if(Request.QueryString["id"]==null)
    //            { 
    //            lblMessage.Visible = true;
    //            lblMessage.Text = "Select file";
    //            return;
    //            }
    //        }

    //        #endregion
    //        object[] insertdata = new object[6];

    //        if (!string.IsNullOrEmpty(txtNoticeBoardContent.Text.ToString()))
    //        {
    //            insertdata[0] = xssFilter(txtNoticeBoardContent.Text.ToString());
    //        }
    //        else
    //        {
    //            insertdata[0] = DBNull.Value;
    //        }
    //        if (Request.QueryString["id"] != null)
    //        {
    //            string FileName = InsertFile();
    //            if (FileName != "")
    //            {
    //                insertdata[1] = FileName;
    //            }
    //            else
    //            {
    //                insertdata[1] = lblFileName.Text.ToString();
    //            }

    //        }
    //        else
    //        {
    //            insertdata[1] = InsertFile();
    //        }

    //        insertdata[2] = IpAddress();
    //        if (Request.QueryString["id"] != null)
    //        {
    //            insertdata[3] = objdal.Decode(Request.QueryString["id"].ToString());
    //        }
    //        else
    //        {
    //            insertdata[3] = DBNull.Value;
    //        }

    //        if (insertdata[1].ToString() == "")
    //        {
    //            lblMessage.Visible = true;
    //            lblMessage.Text = "Please upload a valid file";
    //            return;
    //        }

    //        string succcess = objEmp.InsertNoticeBoard(insertdata);

    //        if (succcess != "0")
    //        {
    //            if (Request.QueryString["id"] != null)
    //            {
    //                clear();
    //                lblMessage.Visible = true;

    //                lblMessage.Text = "NoticeBoard Updated Successfully";
    //            }
    //            else
    //            {
    //                clear();
    //                lblMessage.Visible = true;

    //                lblMessage.Text = "NoticeBoard Added Successfully";
    //            }
    //        }

    //    }
    //    catch (Exception ex)
    //    {
    //        showError(ex.ToString());
    //    }
    //}

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            #region SQL Injection Protection
            if (!SecureQueryString.IsQueryStringSecure(txtNoticeBoardContent.Text))
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            #endregion

            object[] insertdata = new object[6];

            // 🔹 Notice Board Content (XSS safe)
            insertdata[0] = !string.IsNullOrEmpty(txtNoticeBoardContent.Text)
                ? xssFilter(txtNoticeBoardContent.Text)
                : DBNull.Value;

            // 🔹 FILE UPLOAD (CENTRAL SECURITY)
            string uploadedFileName = "";

            if (fu_UploadFile.HasFile)
            {
                try
                {
                    string uploadPath = Server.MapPath("~/MDLJobPortal/writereaddata/NoticeBoard/");

                    uploadedFileName = SecureUploadHelper.SaveFile(
                        fu_UploadFile.PostedFile,
                        uploadPath,
                        new string[] { ".pdf" },     // ONLY PDF
                        200 * 1024                  // 200 MB
                    );
                }
                catch (Exception ex)
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = ex.Message; // safe error from helper
                    return;
                }
            }
            else
            {
                // 🔹 Edit mode → keep old file
                if (Request.QueryString["id"] != null)
                {
                    uploadedFileName = lblFileName.Text;
                }
                else
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = "Please upload a PDF file.";
                    return;
                }
            }

            if (string.IsNullOrEmpty(uploadedFileName))
            {
                lblMessage.Visible = true;
                lblMessage.Text = "Please upload a valid PDF file.";
                return;
            }

            insertdata[1] = uploadedFileName;

            // 🔹 IP Address
            insertdata[2] = IpAddress();

            // 🔹 ID (Insert / Update)
            insertdata[3] = Request.QueryString["id"] != null
                ? objdal.Decode(Request.QueryString["id"])
                : DBNull.Value;

            // 🔹 DB CALL
            string success = objEmp.InsertNoticeBoard(insertdata);

            if (success != "0")
            {
                clear();
                lblMessage.Visible = true;
                lblMessage.Text = Request.QueryString["id"] != null
                    ? "NoticeBoard Updated Successfully"
                    : "NoticeBoard Added Successfully";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
            lblMessage.Visible = true;
            lblMessage.Text = "Something went wrong while uploading.";
        }
    }

    #endregion

    #region clear
    private void clear()
    {
        try
        {
            txtNoticeBoardContent.Text = "";
            lblFileName.Text = "";
            hrefFile.Visible = false;

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    #endregion

    #region check Member Session
    protected void checkMemberSession()
    {
        try
        {
            if (Session["User_id"] == null)
            {
                Response.Redirect("logout.aspx", false);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    #endregion

    #region IpAddress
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

    #region Bind NoticeBoard by Id
    private void Bind_UploadNoticeBoardById()
    {
        try
        {
            string id = objdal.Decode(Request.QueryString["id"].ToString());
            DataSet Ds = objEmp.GetUploadNoticeBoardById(id);

            if (!string.IsNullOrEmpty(Ds.Tables[0].Rows[0]["NoticeBoardContent"].ToString()))
            {
                txtNoticeBoardContent.Text = Ds.Tables[0].Rows[0]["NoticeBoardContent"].ToString();
            }
            if (!string.IsNullOrEmpty(Ds.Tables[0].Rows[0]["FileName"].ToString()))
            {
                lblFileName.Text = Ds.Tables[0].Rows[0]["FileName"].ToString();

                hrefFile.HRef = ConfigurationManager.AppSettings["Employee_NoticeBoard_Uploadfiles"].ToString() + lblFileName.Text;
                hrefFile.InnerText = lblFileName.Text.ToString();
                hrefFile.Visible = true;
            }


        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    #endregion

    #region InsertFile
    public string InsertFile()
    {
        string FileName = "";
        try
        {
            if (!string.IsNullOrEmpty(fu_UploadFile.FileName))
            {
                string filepath = Server.MapPath(ConfigurationManager.AppSettings["Employee_NoticeBoard_Uploadfiles"].ToString());
                if (string.IsNullOrEmpty(filepath))
                {
                    throw new Exception("File Path Not Found.");
                }
                if (!Directory.Exists(filepath))
                {
                    Directory.CreateDirectory(filepath);
                }
                HttpFileCollection UploadFiles = Request.Files;

                for (int i = 0; i < UploadFiles.Count; i++)
                {
                    if (UploadFiles.GetKey(i).Contains("fu_UploadFile"))
                    {
                        HttpPostedFile UserPostedFile = UploadFiles[i];
                        var extension = objvalid.GetFileExtType(fu_UploadFile.FileBytes).ToUpper();
                        var allowedExtensionsStr = "PDF";
                        var allowedExtensions = allowedExtensionsStr.Split(',').ToList();
                        if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
                        {
                            DateTime dt = DateTime.Now;
                            string date = dt.ToString();
                            date = date.ToString().Replace("/", "");
                            date = date.ToString().Replace(":", "");
                            date = date.ToString().Replace(" ", "");
                            FileName = date + "_" + System.IO.Path.GetFileName(UserPostedFile.FileName.ToString().Replace(" ", ""));
                            UserPostedFile.SaveAs(filepath + "\\" + FileName.ToString());
                            string imgUrl = ConfigurationManager.AppSettings["Employee_NoticeBoard_Uploadfiles"].ToString() + FileName.ToString();
                        }
                        else
                        {
                        }
                    }
                }
            }
            else
            {
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return FileName;
    }
    #endregion

    #region xssFilter
    public string xssFilter(string str)
    {
        return Encoder.HtmlEncode(str);
    }
    #endregion

    #region Check_SQL_Injection
    private bool Check_SQL_Injection()
    {
        string query_str = Request.QueryString.ToString();
        bool sts = SecureQueryString.IsQueryStringSecure(query_str);
        return sts;
    }
    #endregion
}

