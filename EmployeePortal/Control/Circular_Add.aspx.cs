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

public partial class EmployeePortal_Control_Circular_Add : EmployeePortalAdminSession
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
                    Bind_UploadCircularById();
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
    //        if (SecureQueryString.IsQueryStringSecure(txtCircularContent.Text.ToString()) == false)
    //        {
    //            Response.Redirect("../Error.aspx", false);
    //            Context.ApplicationInstance.CompleteRequest();
    //            return;
    //        }

    //        #endregion

    //        #region Security
    //        string fileName = fu_UploadFile.FileName;  //Akash
    //        string pattern = @".*\..*\..*"; //Akash, This pattern checks for two or more dots in the filename

    //        if (!System.Text.RegularExpressions.Regex.IsMatch(fileName, pattern)) //Akash
    //        {
    //            if (fu_UploadFile.HasFile)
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
    //            else
    //            {
    //                if (Request.QueryString["id"] == null)
    //                {
    //                    lblMessage.Visible = true;
    //                    lblMessage.Text = "Select file";
    //                    return;
    //                }
    //            }
    //        }
    //        #endregion
    //        object[] insertdata = new object[6];

    //        if (!string.IsNullOrEmpty(txtCircularContent.Text.ToString()))
    //        {
    //            insertdata[0] = xssFilter(txtCircularContent.Text.ToString());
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
    //            string succcess = objEmp.InsertCircular(insertdata);

    //        if (succcess != "0")
    //        {
    //            if (Request.QueryString["id"] != null)
    //            {
    //                clear();
    //                lblMessage.Visible = true;

    //                lblMessage.Text = "Circular Updated Successfully";
    //            }
    //            else
    //            {
    //                clear();
    //                lblMessage.Visible = true;

    //                lblMessage.Text = "Circular Added Successfully";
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
            if (!SecureQueryString.IsQueryStringSecure(txtCircularContent.Text))
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            #endregion

            object[] insertdata = new object[6];

            //  Circular Content
            insertdata[0] = !string.IsNullOrEmpty(txtCircularContent.Text)
                ? xssFilter(txtCircularContent.Text)
                : DBNull.Value;

            //  FILE UPLOAD (SECURE)
            string uploadedFileName = "";

            if (fu_UploadFile.HasFile)
            {
                try
                {
                    string uploadPath = Server.MapPath("~/MDLJobPortal/writereaddata/Circular/");

                    uploadedFileName = SecureUploadHelper.SaveFile(
                        fu_UploadFile.PostedFile,
                        uploadPath,
                        new string[] { ".pdf" },   // ONLY PDF
                        200 * 1024                // 200 MB
                    );
                }
                catch (Exception ex)
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = ex.Message;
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
            }

            if (string.IsNullOrEmpty(uploadedFileName))
            {
                lblMessage.Visible = true;
                lblMessage.Text = "Please upload a valid PDF file.";
                return;
            }

            insertdata[1] = uploadedFileName;

            //  IP Address
            insertdata[2] = IpAddress();

            //  ID (Update / Insert)
            insertdata[3] = Request.QueryString["id"] != null
                ? objdal.Decode(Request.QueryString["id"])
                : DBNull.Value;

            //  DB CALL
            string success = objEmp.InsertCircular(insertdata);

            if (success != "0")
            {
                clear();
                lblMessage.Visible = true;
                lblMessage.Text = Request.QueryString["id"] != null
                    ? "Circular Updated Successfully"
                    : "Circular Added Successfully";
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
            txtCircularContent.Text = "";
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

    #region Bind Circular by Id
    private void Bind_UploadCircularById()
    {
        try
        {
            string id = objdal.Decode(Request.QueryString["id"].ToString());
            DataSet Ds = objEmp.GetUploadCircularById(id);

            if (!string.IsNullOrEmpty(Ds.Tables[0].Rows[0]["CircularContent"].ToString()))
            {
                txtCircularContent.Text = Ds.Tables[0].Rows[0]["CircularContent"].ToString();
            }
            if (!string.IsNullOrEmpty(Ds.Tables[0].Rows[0]["FileName"].ToString()))
            {
                lblFileName.Text = Ds.Tables[0].Rows[0]["FileName"].ToString();

                string filename = lblFileName.Text;
                hrefFile.Attributes.Add("data-file", filename);
                hrefFile.Attributes.Add("data-document", "Circular");
                hrefFile.Attributes.Add("class", "document");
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
                string filepath = Server.MapPath(ConfigurationManager.AppSettings["Employee_Circular_Uploadfiles"].ToString());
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
                            string imgUrl = ConfigurationManager.AppSettings["Employee_Circular_Uploadfiles"].ToString() + FileName.ToString();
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