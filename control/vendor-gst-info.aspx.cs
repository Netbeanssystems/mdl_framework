using System;
using System.Web;
using System.Web.UI;
using SageFrame.Web;
using DataProvider;
using ServiceProvider;
using System.Data;
using System.IO;
using System.Linq;

public partial class control_vendor_gst_info : Session
{
    IVenderGST objVender = new VenderGST();
    string flagGSTFile = "";
    Validate objvalid = new Validate();


    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (!string.IsNullOrEmpty(SecureQueryString.PrimaryId.ToString()))
                {
                    loadData();
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void loadData()
    {
        try
        {
            if (!IsPostBack)
            {
                string where = " tbl_VenderGST.id=" + SecureQueryString.PrimaryId.ToString();
                DataSet dsVender = objVender.GetVenderGSTInfo(where);
                if (dsVender.Tables[0].Rows.Count > 0)
                {
                    hfID.Value = dsVender.Tables[0].Rows[0]["id"].ToString();
                    txt_VenderCode.Text = dsVender.Tables[0].Rows[0]["Vender_Code"].ToString();
                    txt_VenderName.Text = dsVender.Tables[0].Rows[0]["Vender_Name"].ToString();
                    txt_Address.Text = dsVender.Tables[0].Rows[0]["VenderAddress"].ToString();
                    txt_PANNo.Text = dsVender.Tables[0].Rows[0]["Permanent_Account_Number"].ToString();
                    txt_EmailID.Text = dsVender.Tables[0].Rows[0]["Email_ID"].ToString();
                    txtGSTNo.Text = dsVender.Tables[0].Rows[0]["GST_Number"].ToString();
                    hyperFileName.Text = dsVender.Tables[0].Rows[0]["GST_FileName"].ToString();
                    hyperFileName.NavigateUrl = "~/writereaddata/VenderGST/" + dsVender.Tables[0].Rows[0]["GST_FileName"].ToString();

                    if (!string.IsNullOrEmpty(dsVender.Tables[0].Rows[0]["GST_FileName"].ToString()))
                    {
                        fileupGST.Visible = true;
                        hyperFileName.Visible = true;
                    }
                    else
                    {
                        fileupGST.Visible = true;
                        hyperFileName.Visible = false;
                    }

                }
                else
                {
                    error.Visible = true;
                    lbl_error.Text = "Invalid Details.";
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btnSubmitGST_Click(object sender, EventArgs e)
    {
        try
        {
            InsertGSTFile();
            bool IsInoutSecure = SecureQueryString.IsQueryStringSecure2(txt_VenderName.Text.ToString());
            if (IsInoutSecure == false)
            {
                HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                return;
            }
            IsInoutSecure = SecureQueryString.IsQueryStringSecure2(txt_Address.Text.ToString());
            if (IsInoutSecure == false)
            {
                HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                return;
            }
            IsInoutSecure = SecureQueryString.IsQueryStringSecure2(txt_PANNo.Text.ToString());
            if (IsInoutSecure == false)
            {
                HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                return;
            }
            IsInoutSecure = SecureQueryString.IsQueryStringSecure2(txt_EmailID.Text.ToString());
            if (IsInoutSecure == false)
            {
                HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                return;
            }
            IsInoutSecure = SecureQueryString.IsQueryStringSecure2(txtGSTNo.Text.ToString());
            if (IsInoutSecure == false)
            {
                HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                return;
            }


            if (FileName != "")
            {

                object[] insertdata = new object[4];
                insertdata[0] = hfID.Value;
                insertdata[1] = txtGSTNo.Text.ToString().Trim();

                if (fileupGST.HasFile)
                {
                    string File = FileName;
                    if (File == "1")
                    {
                        HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                        return;
                    }
                    else
                    {
                        insertdata[2] = FileName;
                    }
                }
                else
                {
                    insertdata[2] = hyperFileName.Text.ToString();
                }

                if (flagGSTFile == "true")
                {
                    return;
                }

                insertdata[3] = Request.ServerVariables["REMOTE_ADDR"];
                string succcess = objVender.UpdateVenderInfo(insertdata);
                if (succcess == "1")
                {
                    success.Visible = true;
                    lbl_success.Text = "Information Added Successfully";
                }

            }


        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    string FileName = "";

    // New Docs validation 
    public string InsertGSTFile()
    {
        try
        {
            if (!fileupGST.HasFile)
                return "";



            //  Upload path (UNCHANGED)
            string filepath = Server.MapPath("~/writereaddata/VenderGST/");

            //  CALL COMMON METHOD (KEY POINT)
            FileName = SecureUploadHelper.SaveFile(
                fileupGST.PostedFile,
                filepath,
                new string[] { ".pdf" }, // allowed extensions
                700                      // size in KB
            );

            return FileName;
        }
        catch (Exception ex)
        {
            // Log full error internally
            showError(ex.ToString());

            // Show safe message to user
            ScriptManager.RegisterStartupScript(
                this,
                GetType(),
                "UploadError",
                "alert('Invalid or unsafe PDF file. Upload blocked.');",
                true
            );

            return "1";
        }
    }

    //public string InsertGSTFile()
    //{

    //    try
    //    {
    //        if(fileupGST.FileName != "")
    //        {

    //            if (!IsValidPdf(fileupGST.FileBytes))
    //            {
    //                error.Visible = true;
    //                lbl_error.Text = "Invalid or corrupted PDF file.";
    //                return "1";
    //            }
    //            var extension = objvalid.GetFileExtType(fileupGST.FileBytes).ToUpper();
    //            //  var allowedExtensionsStr = ConfigurationManager.AppSettings["AllowedFileExtensions"].ToString();

    //            var allowedExtensionsStr = "PDF";

    //            var allowedExtensions = allowedExtensionsStr.Split(',').ToList();
    //            if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
    //            {



    //                string filepath = Server.MapPath("~/writereaddata/VenderGST/");
    //                HttpFileCollection UploadFiles = Request.Files;

    //                for (int i = 0; i < UploadFiles.Count; i++)
    //                {
    //                    if (UploadFiles.GetKey(i).Contains("fileupGST"))
    //                    {
    //                        HttpPostedFile UserPostedFile = UploadFiles[i];
    //                        string Extension = Path.GetExtension(UserPostedFile.FileName);

    //                        string extenssion1 = Extension.Trim('.');
    //                        if (extenssion1.ToLower() != "pdf")
    //                        {
    //                            return "1";
    //                        }
    //                        if (UserPostedFile.ContentLength >= 0 && UserPostedFile.ContentLength < 700000)
    //                        {
    //                            DateTime dt = DateTime.Now;
    //                            string date = dt.ToString();
    //                            date = date.ToString().Replace("-", "");
    //                            date = date.ToString().Replace("/", "");
    //                            date = date.ToString().Replace(":", "");
    //                            date = date.ToString().Replace(" ", "");
    //                            FileName = date + "_" + System.IO.Path.GetFileName(UserPostedFile.FileName.ToString().Replace(" ", ""));
    //                            UserPostedFile.SaveAs(filepath + "\\" + FileName.ToString());
    //                        }
    //                        else
    //                        {
    //                            flagGSTFile = "true";
    //                            error.Visible = true;
    //                            lbl_error.Text = "Photo Upload File Size Limit Exceeds 700 KB";
    //                        }
    //                    }
    //                }

    //            }


    //            else
    //            {
    //                ScriptManager.RegisterStartupScript(this, GetType(), "FixMenus", "alert('Please upload a valid file')", true);

    //            }
    //        }


    //    }
    //    catch (Exception ex)
    //    {
    //        showError(ex.ToString());
    //    }
    //    return FileName;
    //}

    public void showError(string error)
    {
        DAL.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

}