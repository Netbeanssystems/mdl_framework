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

public partial class OnlinePortal_Upload_LC : OnlinePortalUserSession
{
    jobportal objdal = new jobportal();
    IOnline_AdminLogin objJob = new Online_AdminLogin();
    IOnlinePortal_User objOnlinePortal = new OnlinePortal_User();
    Validate objvalid = new Validate();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            #region check sql injection
            if (Check_SQL_Injection() == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            #endregion

            if (!IsPostBack)
            {
                string where = " WHERE tbl_Online_life_cerificate_year_wise.Del_sts='N' AND  tbl_Online_life_cerificate_year_wise.Status='APP' and tbl_Online_user_registration.Del_sts='N' AND  tbl_Online_user_registration.Status='APP' ";
                where += " AND Life_Certificate_upload_year='" + DateTime.Now.Year.ToString() + "'  AND Approval_sts='Y' AND Employee_id LIKE '%" + Session["Employee_id"].ToString() + "%'  ";
                DataSet ds = objOnlinePortal.Online_Get_Life_Certificate_where(where);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    lblApproval.Text = "Your Life certificate is already approved for the year " + ds.Tables[0].Rows[0]["Life_Certificate_upload_year"].ToString() + ".";
                    div_table.Visible = false;
                    div_msg.Visible = true;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
    private void Bind_UploadedFiles()
    {
        throw new NotImplementedException();
    }
    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            object[] insertdata = new object[6];
            if (Session["reg_id"] != null)
            {
                insertdata[0] = Session["reg_id"].ToString();
            }
            else
            {
                Response.Redirect("login.aspx", false);
                return;
            }

            if (InsertFile() != string.Empty)
            {
                insertdata[1] = InsertFile();
                insertdata[2] = DateTime.Now.Year.ToString();
                insertdata[3] = "N";
                insertdata[4] = IpAddress();

                string succcess = objOnlinePortal.Online_Insert_Life_Certificate_Year_Wise(insertdata);

                if (succcess == "1")
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = "Files Uploaded Successfully";
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                }
                else if (succcess == "2")
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = "Files Uploaded Successfully";
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                }
                else if (succcess == "3")
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = "Your Life Certificate already uploaded and approved this year.";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
            else
            {
                lblMessage.Visible = true;
                lblMessage.Text = "Please upload a valid a valid file";
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    //public string InsertFile()
    //{
    //    string FileName = "";
    //    try
    //    {
    //        string fileName = fu_UploadFile.FileName;  //Akash
    //        string pattern = @".*\..*\..*"; //Akash, This pattern checks for two or more dots in the filename

    //        if (!System.Text.RegularExpressions.Regex.IsMatch(fileName, pattern)) //Akash
    //        {

    //            if (!string.IsNullOrEmpty(fu_UploadFile.FileName))
    //            {
    //                var extension = objvalid.GetFileExtType(fu_UploadFile.FileBytes).ToUpper();

    //                var allowedExtensionsStr = "PDF,JPEG,JPG";

    //                var allowedExtensions = allowedExtensionsStr.Split(',').ToList();

    //                if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
    //                {
    //                    string pathString = HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["Life_Certificate"].ToString() + DateTime.Now.Year.ToString() + "");
    //                    if (!Directory.Exists(pathString))
    //                    {
    //                        Directory.CreateDirectory(pathString);
    //                    }
    //                    string filepath = Server.MapPath(ConfigurationManager.AppSettings["Life_Certificate"].ToString()) + DateTime.Now.Year.ToString();
    //                    HttpFileCollection UploadFiles = Request.Files;
    //                    for (int i = 0; i < UploadFiles.Count; i++)
    //                    {
    //                        if (UploadFiles.GetKey(i).Contains("fu_UploadFile"))
    //                        {
    //                            HttpPostedFile UserPostedFile = UploadFiles[i];
    //                            string Extension = Path.GetExtension(UserPostedFile.FileName);

    //                            if (Extension == ".pdf" || Extension == ".PDF" || Extension == ".JPG" || Extension == ".jpg" || Extension == ".JPEG" || Extension == ".jpeg")
    //                            {
    //                                DateTime dt = DateTime.Now;
    //                                string date = dt.ToString();
    //                                date = date.ToString().Replace("/", "");
    //                                date = date.ToString().Replace(":", "");
    //                                date = date.ToString().Replace(" ", "");
    //                                FileName = date + "_" + System.IO.Path.GetFileName(UserPostedFile.FileName.ToString().Replace(" ", ""));
    //                                UserPostedFile.SaveAs(filepath + "\\" + FileName.ToString());
    //                            }
    //                            else
    //                            {
    //                                //lblMessage.Visible = true;
    //                                //lblMessage.Text = "Select Valid file.";
    //                            }

    //                        }
    //                    }
    //                }
    //                else
    //                {
    //                    FileName = string.Empty;
    //                }
    //            }
    //            else
    //            {
    //                FileName = string.Empty;
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        showError(ex.ToString());
    //    }
    //    return FileName;
    //}

    public string InsertFile()
    {
        try
        {
            if (!fu_UploadFile.HasFile)
                return string.Empty;

            // Base path from config (unchanged behavior)
            string basePath = ConfigurationManager.AppSettings["Life_Certificate"].ToString();
            string yearFolder = DateTime.Now.Year.ToString();

            string fullPath = Server.MapPath(basePath + yearFolder + "/");

            if (!Directory.Exists(fullPath))
                Directory.CreateDirectory(fullPath);

            // 🔐 CENTRALIZED SECURE UPLOAD
            string savedFileName = SecureUploadHelper.SaveFile(
                fu_UploadFile.PostedFile,
                fullPath,
                new string[] { ".pdf", ".jpg", ".jpeg" }, // allowed
                700 // KB
            );

            return savedFileName;
        }
        catch (Exception ex)
        {
            // Internal logging
            showError(ex.ToString());

            // Safe user message
            ScriptManager.RegisterStartupScript(
                this,
                GetType(),
                "UploadError",
                "alert('Invalid or unsafe file. Upload blocked.');",
                true
            );

            return string.Empty;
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
    public string xssFilter(string str)
    {
        return Encoder.HtmlEncode(str);
    }
    private bool Check_SQL_Injection()
    {
        string query_str = Request.QueryString.ToString();
        bool sts = SecureQueryString.IsQueryStringSecure(query_str);
        return sts;
    }
}