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

public partial class OnlinePortal_Control_News_Add : OnlinePortalAdminSession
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
                    Bind_UploadNoticeById();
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

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {

            #region Sql Injection for Input Field
            if (SecureQueryString.IsQueryStringSecure(txtNoticeContent.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txtFromDate.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txtToDate.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            #endregion

            #region Security

            if (fu_UploadFile.HasFile)
            {
                if (fu_UploadFile.PostedFile.ContentLength > 5000000)
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = "Maximum file size limit is 5 MB.";
                    return;
                }
                string FileExtention = System.IO.Path.GetExtension(fu_UploadFile.FileName);
                if (FileExtention == ".pdf" || FileExtention == ".PDF")
                {
                }
                else
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = "Invalid Extension.";
                    return;
                }
            }

            #endregion
            object[] insertdata = new object[10];

            if (!string.IsNullOrEmpty(txtNoticeContent.Text.ToString()))
            {
                insertdata[0] = xssFilter(txtNoticeContent.Text.ToString());
            }
            else
            {
                insertdata[0] = DBNull.Value;
            }
            if (Request.QueryString["id"] != null)
            {
                string FileName = InsertFile();
                if (FileName != "")
                {
                    insertdata[1] = FileName;
                }
                else
                {
                    insertdata[1] = lblFileName.Text.ToString();
                }

            }
            else
            {
                insertdata[1] = InsertFile();
            }

            insertdata[2] = IpAddress();
            if (Request.QueryString["id"] != null)
            {
                insertdata[3] = objdal.Decode(Request.QueryString["id"].ToString());
            }
            else
            {
                insertdata[3] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txtFromDate.Text.ToString()))
            {
                insertdata[4] = objdal.DateConvert(xssFilter(txtFromDate.Text.ToString()));
            }
            else
            {
                insertdata[4] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txtToDate.Text.ToString()))
            {
                insertdata[5] = objdal.DateConvert(xssFilter(txtToDate.Text.ToString()));
            }
            else
            {
                insertdata[5] = DBNull.Value;
            }

            if (chkNew.Checked == true)
            {

                insertdata[6] = "1";
            }
            else
            {
                insertdata[6] = "0";
            }

            insertdata[7] = ddlNoticefor.SelectedValue.ToString();

            string succcess = objJob.InsertUploadNotice(insertdata);

            if (succcess != "0")
            {
                if (Request.QueryString["id"] != null)
                {
                    clear();
                    lblMessage.Visible = true;

                    lblMessage.Text = "Notice Updated Successfully";
                }
                else
                {
                    clear();
                    lblMessage.Visible = true;

                    lblMessage.Text = "Notice Added Successfully";
                }
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void clear()
    {
        try
        {
            txtNoticeContent.Text = "";
            lblFileName.Text = "";
            hrefFile.Visible = false;
            txtFromDate.Text = "";
            txtToDate.Text = "";
            chkNew.Checked = false;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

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

    private void Bind_UploadNoticeById()
    {
        try
        {
            string id = objdal.Decode(Request.QueryString["id"].ToString());
            //DataSet Ds_TechnicalPanalInfo = objJob.GetTechnical_Panal_Info_By_Id(id);
            DataSet Ds = objJob.GetUploadNoticeById(id);

            if (!string.IsNullOrEmpty(Ds.Tables[0].Rows[0]["NoticeFor"].ToString()))
            {
                ddlNoticefor.Items.FindByValue(Ds.Tables[0].Rows[0]["NoticeFor"].ToString()).Selected = true;
            }
            if (!string.IsNullOrEmpty(Ds.Tables[0].Rows[0]["NoticeContent"].ToString()))
            {
                txtNoticeContent.Text = Ds.Tables[0].Rows[0]["NoticeContent"].ToString();
            }
            if (!string.IsNullOrEmpty(Ds.Tables[0].Rows[0]["FileName"].ToString()))
            {
                lblFileName.Text = Ds.Tables[0].Rows[0]["FileName"].ToString();
                hrefFile.HRef = ConfigurationManager.AppSettings["RetiredExecutiveUploadNotice"].ToString() + lblFileName.Text;
                hrefFile.InnerText = lblFileName.Text.ToString();
                hrefFile.Visible = true;
            }
            if (!string.IsNullOrEmpty(Ds.Tables[0].Rows[0]["FromDate"].ToString()))
            {
                txtFromDate.Text = Ds.Tables[0].Rows[0]["FromDate"].ToString();
            }
            if (!string.IsNullOrEmpty(Ds.Tables[0].Rows[0]["ToDate"].ToString()))
            {
                txtToDate.Text = Ds.Tables[0].Rows[0]["ToDate"].ToString();
            }
            if (!string.IsNullOrEmpty(Ds.Tables[0].Rows[0]["IsNew"].ToString()))
            {
                if (Ds.Tables[0].Rows[0]["IsNew"].ToString() == "1")
                {
                    chkNew.Checked = true;
                }
                else
                {
                    chkNew.Checked = false;
                }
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

    //                var allowedExtensionsStr = "JPG,JPEG,PNG,BMP,PDF";

    //                var allowedExtensions = allowedExtensionsStr.Split(',').ToList();

    //                if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
    //                {
    //                    string filepath = Server.MapPath(ConfigurationManager.AppSettings["RetiredExecutiveUploadNotice"].ToString());
    //                    HttpFileCollection UploadFiles = Request.Files;

    //                    for (int i = 0; i < UploadFiles.Count; i++)
    //                    {
    //                        if (UploadFiles.GetKey(i).Contains("fu_UploadFile"))
    //                        {
    //                            HttpPostedFile UserPostedFile = UploadFiles[i];
    //                            string Extension = Path.GetExtension(UserPostedFile.FileName);

    //                            if (Extension == ".jpg" || Extension == ".jpeg" || Extension == ".JPG" ||
    //                                Extension == ".JPEG" || Extension == ".PNG" || Extension == ".png" ||
    //                                Extension == ".BMP" || Extension == ".bmp" ||
    //                                Extension == ".PDF" || Extension == ".pdf")
    //                            {
    //                                DateTime dt = DateTime.Now;
    //                                string date = dt.ToString();
    //                                date = date.ToString().Replace("/", "");
    //                                date = date.ToString().Replace(":", "");
    //                                date = date.ToString().Replace(" ", "");
    //                                FileName = date + "_" + System.IO.Path.GetFileName(UserPostedFile.FileName.ToString().Replace(" ", ""));
    //                                UserPostedFile.SaveAs(filepath + "\\" + FileName.ToString());
    //                                string imgUrl = ConfigurationManager.AppSettings["RetiredExecutiveUploadNotice"].ToString() + FileName.ToString();
    //                            }
    //                            else
    //                            {
    //                                //flagPhoto = "true";
    //                                //lbl_ErrorMsg.Visible = true;
    //                                //lbl_ErrorMsg.Text = "Please select only jpg, jpeg, bmp, png, gif and pdf file.";
    //                            }
    //                        }
    //                    }
    //                }
    //                else
    //                {
    //                    //FileName = hfPhoto.Value;
    //                }
    //            }
    //            else
    //            {
    //                //FileName = hfPhoto.Value;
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
                return "";

            string savePath = Server.MapPath(
                ConfigurationManager.AppSettings["RetiredExecutiveUploadNotice"].ToString()
            );

            if (!Directory.Exists(savePath))
                Directory.CreateDirectory(savePath);

            string storedFileName = SecureUploadHelper.SaveFile(
                fu_UploadFile.PostedFile,
                savePath,
                new string[]
                {
                ".jpg", ".jpeg", ".png", ".bmp", ".pdf"
                },
                5120 // 5 MB (adjust if needed)
            );

            return storedFileName;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());

            ScriptManager.RegisterStartupScript(
                this,
                GetType(),
                "UploadError",
                "alert('Invalid or unsafe file. Upload blocked.');",
                true
            );

            return "";
        }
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