using System;
using System.Web;
using System.Web.UI;
using SageFrame.Web;
using DataProvider;
using ServiceProvider;
using System.Data;
using System.IO;
using static Microsoft.SqlServer.Management.Sdk.Sfc.RequestObjectInfo;
using System.Linq;

public partial class Publish_MDL_E_Vendor_control_vendor_gst_info : VendorPortalAdminSession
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
            #region Secure Text Validation

            if (!SecureQueryString.IsQueryStringSecure2(txt_VenderName.Text) ||
                !SecureQueryString.IsQueryStringSecure2(txt_Address.Text) ||
                !SecureQueryString.IsQueryStringSecure2(txt_PANNo.Text) ||
                !SecureQueryString.IsQueryStringSecure2(txt_EmailID.Text) ||
                !SecureQueryString.IsQueryStringSecure2(txtGSTNo.Text))
            {
                Response.Redirect("~/Error.aspx", false);
                return;
            }

            #endregion

            object[] insertdata = new object[4];
            insertdata[0] = hfID.Value;
            insertdata[1] = txtGSTNo.Text.Trim();

            #region Secure File Upload (GLOBAL HELPER USED)

            if (fileupGST.HasFile)
            {
                try
                {
                    string savePath = Server.MapPath("~/writereaddata/VenderGST/");

                    string[] allowedExt =
                    {
                    ".pdf", ".doc", ".docx", ".jpg", ".jpeg", ".png"
                };

                    string savedFileName = SecureUploadHelper.SaveFile(
                        fileupGST.PostedFile,
                        savePath,
                        allowedExt,
                        2048 // KB = 2MB
                    );

                    insertdata[2] = savedFileName;
                }
                catch (Exception ex)
                {
                    success.Visible = false;
                    error.Visible = true;
                    lbl_error.Text = ex.Message;
                    return;
                }
            }
            else
            {
                insertdata[2] = hyperFileName.Text;
            }

            #endregion

            insertdata[3] = Request.ServerVariables["REMOTE_ADDR"];

            string result = objVender.UpdateVenderInfo(insertdata);

            if (result == "1")
            {
                success.Visible = true;
                lbl_success.Text = "Information Updated Successfully";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }


    //protected void btnSubmitGST_Click(object sender, EventArgs e)
    //{
    //    try
    //    {

    //        #region Security

    //        if (fileupGST.HasFile)
    //        {
    //            if (fileupGST.PostedFile.ContentLength > 2000000)
    //            {
    //                success.Visible = false;
    //                error.Visible = true;
    //                lbl_error.Text = "Maximum file size limit is 2 MB.";
    //                return;
    //            }
    //            string FileExtention = System.IO.Path.GetExtension(fileupGST.FileName);
    //            if (FileExtention == ".pdf" || FileExtention == ".PDF" )
    //            {
    //            }
    //            else
    //            {
    //                success.Visible = false;
    //                error.Visible = true;
    //                lbl_error.Text = "Invalid Extension";
    //                return;
    //            }
    //            var extension = objvalid.GetFileExtType(fileupGST.FileBytes).ToUpper();
    //            var allowedExtensionsStr = "pdf,PDF,jpeg, gif, jpeg2";

    //            var allowedExtensions = allowedExtensionsStr.Split(',').ToList();
    //            if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
    //            {

    //            }
    //            else
    //            {
    //                success.Visible = false;
    //                error.Visible = true;
    //                lbl_error.Text = "Please select only PDF file.";
    //                return;
    //            }
    //        }

    //        #endregion

    //        bool IsInoutSecure = SecureQueryString.IsQueryStringSecure2(txt_VenderName.Text.ToString());
    //        if (IsInoutSecure == false)
    //        {
    //            HttpContext.Current.Response.Redirect("~/Error.aspx", false);
    //            return;
    //        }
    //        IsInoutSecure = SecureQueryString.IsQueryStringSecure2(txt_Address.Text.ToString());
    //        if (IsInoutSecure == false)
    //        {
    //            HttpContext.Current.Response.Redirect("~/Error.aspx", false);
    //            return;
    //        }
    //        IsInoutSecure = SecureQueryString.IsQueryStringSecure2(txt_PANNo.Text.ToString());
    //        if (IsInoutSecure == false)
    //        {
    //            HttpContext.Current.Response.Redirect("~/Error.aspx", false);
    //            return;
    //        }
    //        IsInoutSecure = SecureQueryString.IsQueryStringSecure2(txt_EmailID.Text.ToString());
    //        if (IsInoutSecure == false)
    //        {
    //            HttpContext.Current.Response.Redirect("~/Error.aspx", false);
    //            return;
    //        }
    //        IsInoutSecure = SecureQueryString.IsQueryStringSecure2(txtGSTNo.Text.ToString());
    //        if (IsInoutSecure == false)
    //        {
    //            HttpContext.Current.Response.Redirect("~/Error.aspx", false);
    //            return;
    //        }


    //        object[] insertdata = new object[4];
    //        insertdata[0] = hfID.Value;
    //        insertdata[1] = txtGSTNo.Text.ToString().Trim();

    //        if (fileupGST.HasFile)
    //        {
    //            insertdata[2] = InsertGSTFile();
    //        }
    //        else
    //        {
    //            insertdata[2] = hyperFileName.Text.ToString();
    //        }

    //        if (flagGSTFile == "true")
    //        {
    //            return;
    //        }

    //        insertdata[3] = Request.ServerVariables["REMOTE_ADDR"];
    //        string succcess = objVender.UpdateVenderInfo(insertdata);
    //        if (succcess == "1")
    //        {
    //            success.Visible = true;
    //            lbl_success.Text = "Information Updated Successfully";
    //        }

    //    }
    //    catch (Exception ex)
    //    {
    //        showError(ex.ToString());
    //    }
    //}

    // Currently not in use, as we are using a global helper for secure file upload. Keeping this as reference for now.
    public string InsertGSTFile()
    {
        string FileName = "";
        try
        {
            string filepath = Server.MapPath("~/writereaddata/VenderGST/");
            HttpFileCollection UploadFiles = Request.Files;

            for (int i = 0; i < UploadFiles.Count; i++)
            {
                if (UploadFiles.GetKey(i).Contains("fileupGST"))
                {
                    HttpPostedFile UserPostedFile = UploadFiles[i];
                    string Extension = Path.GetExtension(UserPostedFile.FileName);

                    if (Extension == ".jpg" || Extension == ".jpeg" || Extension == ".JPG" ||
                        Extension == ".JPEG" || Extension == ".PNG" || Extension == ".png" ||
                        Extension == ".pdf" || Extension == ".PDF" || Extension == ".doc" || Extension == ".DOC")
                    {
                        if (UserPostedFile.ContentLength >= 0 && UserPostedFile.ContentLength < 2000000)
                        {
                            DateTime dt = DateTime.Now;
                            string date = dt.ToString();
                            date = date.ToString().Replace("-", "");
                            date = date.ToString().Replace("/", "");
                            date = date.ToString().Replace(":", "");
                            date = date.ToString().Replace(" ", "");
                            FileName = date + "_" + System.IO.Path.GetFileName(UserPostedFile.FileName.ToString().Replace(" ", ""));
                            UserPostedFile.SaveAs(filepath + "\\" + FileName.ToString());
                        }
                        else
                        {
                            flagGSTFile = "true";
                            error.Visible = true;
                            lbl_error.Text = "Photo Upload File Size Limit Exceeds 700 KB";
                        }
                    }
                    else
                    {
                        flagGSTFile = "true";
                        error.Visible = true;
                        lbl_error.Text = "Please select only jpg, jpeg, png, pdf and doc file.";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return FileName;
    }

    public void showError(string error)
    {
        DAL.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
}