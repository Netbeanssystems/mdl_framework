using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using System.IO;
using ServiceProvider;
using System.Text;
using System.Web;
using System.Globalization;
public partial class MDLJobPortal2016_Photograph_Signature : ApprenticePortalUserSession
{
    DataTable dt;
    IApp_User objapp = new App_User();
    jobportal objdal = new jobportal();
    IJob_Admin objJob = new Job_Admin();
    DataTable ds = new DataTable();
    IJob_User obj_JobUser = new Job_User();

    string flagPhoto = "";
    string flagSignature = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["Login_id"] != null)
            {

            }
            else
            {
                Response.Redirect("logout.aspx", false);
                return;
            }
            ISFormCompleted();


            if (!IsPostBack)
            {
                if (true)
                {
                    LoadData();
                }

                string reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString());
                Session["id1"] = objdal.Decode(Request.QueryString["id"]);
                bindTabs();
                bindJobTitle();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void bindTabs()
    {
        try
        {
            string job_id = objdal.Decode(Request.QueryString["id"].ToString());
            string reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString());
            string strStage = objdal.ExecScal("SELECT Stage FROM [dbo_mdl].[tbl_App_Job_Applicants] WHERE Id=" + job_id + " and reg_Id=" + reg_id + " ");
            ancPI.HRef = "job_application.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "";

            int Stage = Convert.ToInt32(strStage);
            if (Stage > 0)
            {
                ancEQ.HRef = "Educational_details.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "";
            }
            if (Stage > 1)
            {
                ancPaI.HRef = "Parent_JobInfo.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "&sts=W";
            }
            if (Stage > 2)
            {
                ancPS.HRef = "Photograph_Signature.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "";
            }
            if (Stage > 3)
            {
                ancUD.HRef = "DocumentUpload.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void bindJobTitle()
    {
        try
        {
            if (Request.QueryString["id"] != null)
            {
                int Job_id = Convert.ToInt32(objdal.Decode(Request.QueryString["id"]));
                string JobName = objdal.ExecScal("SELECT Job_title FROM [dbo_mdl].[tbl_App_post_job] WHERE Id=" + Job_id + " ");
                lblJobName.Text = JobName.ToString();
            }
            else
            {
                Response.Redirect("logout.aspx", false);
                return;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btn_photo_signature_Click(object sender, EventArgs e)
    {
        try
        {
            if (Session["reg_id"] != null)
            {
                Session["reg_id"] = objdal.Decode(Request.QueryString["reg_id"].ToString());
                Session["id1"] = objdal.Decode(Request.QueryString["id"]);
                object[] insertdata = new object[5];
                insertdata[0] = Session["reg_id"].ToString();
                insertdata[1] = InsertPhoto();
                if (flagPhoto == "true")
                {
                    return;
                }
                insertdata[2] = InsertSignature();
                if (flagSignature == "true")
                {
                    return;
                }
                insertdata[3] = IpAddress();
                insertdata[4] = objdal.Decode(Request.QueryString["id"]);
                string succcess = objapp.App_Insert_Photo_and_signature(insertdata);
                if (succcess == "1")
                {
                    string job_id = objdal.Decode(Request.QueryString["id"].ToString());
                    string reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString());
                    string strStage = objdal.ExecScal("SELECT Stage FROM [dbo_mdl].[tbl_App_Job_Applicants] WHERE Id=" + job_id + " and reg_Id=" + reg_id + " ");
                    int Stage = Convert.ToInt32(strStage);

                    if (Stage > 4)
                    {
                    }
                    else
                    {
                        int StageUpdate = objdal.ExecNonQuery("UPDATE [dbo_mdl].[tbl_App_Job_Applicants] SET Stage=4 WHERE Id=" + job_id + " and reg_Id=" + reg_id + " ");
                    }

                    Response.Redirect("DocumentUpload.aspx?reg_id=" + Request.QueryString["reg_id"].ToString() + "&id=" + Request.QueryString["id"], false);
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    //public string InsertPhoto()
    //{
    //    string FileName = "";
    //    try
    //    {
    //        if (!string.IsNullOrEmpty(fu_photo.FileName))
    //        {
    //            string filepath = Server.MapPath("~/MDLApprentice/writereaddata/Photo/ ");
    //            HttpFileCollection UploadFiles = Request.Files;

    //            for (int i = 0; i < UploadFiles.Count; i++)
    //            {
    //                if (UploadFiles.GetKey(i).Contains("fu_photo"))
    //                {
    //                    HttpPostedFile UserPostedFile = UploadFiles[i];
    //                    string Extension = Path.GetExtension(UserPostedFile.FileName);

    //                    if (Extension == ".jpg" || Extension == ".jpeg" || Extension == ".JPG" ||
    //                        Extension == ".JPEG" || Extension == ".PNG" || Extension == ".png" ||
    //                        Extension == ".BMP" || Extension == ".bmp")
    //                    {
    //                        if (UserPostedFile.ContentLength >= 0 && UserPostedFile.ContentLength < 700000)
    //                        {
    //                            DateTime dt = DateTime.Now;
    //                            string date = dt.ToString();
    //                            date = date.ToString().Replace("/", "");
    //                            date = date.ToString().Replace(":", "");
    //                            date = date.ToString().Replace(" ", "");
    //                            FileName = date + "_" + System.IO.Path.GetFileName(UserPostedFile.FileName.ToString().Replace(" ", ""));
    //                            UserPostedFile.SaveAs(filepath + "\\" + FileName.ToString());
    //                            string imgUrl = "~/MDLApprentice/writereaddata/Photo/" + FileName.ToString();
    //                            img_Photo.Visible = true;
    //                            img_Photo.ImageUrl = imgUrl;
    //                        }
    //                        else
    //                        {
    //                            flagPhoto = "true";
    //                            lbl_ErrorMsg.Visible = true;
    //                            lbl_ErrorMsg.Text = "Photo Upload File Size Limit Exceeds 700 KB";
    //                        }
    //                    }
    //                    else
    //                    {
    //                        flagPhoto = "true";
    //                        lbl_ErrorMsg.Visible = true;
    //                        lbl_ErrorMsg.Text = "Please select only jpg, jpeg, bmp, png, gif and pdf file.";
    //                    }

    //                }
    //            }
    //        }
    //        else
    //        {
    //            FileName = hfPhoto.Value;
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        showError(ex.ToString());
    //    }
    //    return FileName;
    //}

    //public string InsertSignature()
    //{
    //    string FileName = "";
    //    try
    //    {
    //        if (!string.IsNullOrEmpty(fu_signature.FileName))
    //        {
    //            string filepath = Server.MapPath("~/MDLApprentice/writereaddata/signature/");
    //            HttpFileCollection UploadFiles = Request.Files;

    //            for (int i = 0; i < UploadFiles.Count; i++)
    //            {
    //                if (UploadFiles.GetKey(i).Contains("fu_signature"))
    //                {
    //                    HttpPostedFile UserPostedFile = UploadFiles[i];
    //                    string Extension = Path.GetExtension(UserPostedFile.FileName);

    //                    if (Extension == ".jpg" || Extension == ".jpeg" || Extension == ".JPG" ||
    //                        Extension == ".JPEG" || Extension == ".PNG" || Extension == ".png" ||
    //                        Extension == ".BMP" || Extension == ".bmp")
    //                    {
    //                        if (UserPostedFile.ContentLength >= 0 && UserPostedFile.ContentLength < 700000)
    //                        {
    //                            DateTime dt = DateTime.Now;
    //                            string date = dt.ToString();
    //                            date = date.ToString().Replace("/", "");
    //                            date = date.ToString().Replace(":", "");
    //                            date = date.ToString().Replace(" ", "");
    //                            FileName = date + "_" + System.IO.Path.GetFileName(UserPostedFile.FileName.ToString().Replace(" ", ""));
    //                            UserPostedFile.SaveAs(filepath + "\\" + FileName.ToString());
    //                            string imgUrl = "~/MDLApprentice/writereaddata/signature/" + FileName.ToString();
    //                            img_Signature.Visible = true;
    //                            img_Signature.ImageUrl = imgUrl;
    //                        }
    //                        else
    //                        {
    //                            flagSignature = "true";
    //                            lbl_ErrorMsg.Visible = true;
    //                            lbl_ErrorMsg.Text = "Signiture Upload File Size Limit Exceeds 700 KB";
    //                        }
    //                    }
    //                    else
    //                    {
    //                        flagSignature = "true";
    //                        lbl_ErrorMsg.Visible = true;
    //                        lbl_ErrorMsg.Text = "Please select only jpg, jpeg, bmp, png, gif and pdf file.";
    //                    }
    //                }
    //            }
    //        }
    //        else
    //        {
    //            FileName = hfSignature.Value;

    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        showError(ex.ToString());
    //    }
    //    return FileName;
    //}


    public string InsertPhoto()
    {
        try
        {
            if (!fu_photo.HasFile)
                return hfPhoto.Value;

            string filePath = Server.MapPath("~/MDLApprentice/writereaddata/Photo/");

            string fileName = SecureUploadHelper.SaveImage(
                fu_photo.PostedFile,
                filePath,
                700 // KB
            );

            img_Photo.Visible = true;
            img_Photo.ImageUrl = "~/MDLApprentice/writereaddata/Photo/" + fileName;

            return fileName;
        }
        catch (Exception ex)
        {
            flagPhoto = "true";
            lbl_ErrorMsg.Visible = true;
            lbl_ErrorMsg.Text = ex.Message;
            showError(ex.ToString());
            return "";
        }
    }

    public string InsertSignature()
    {
        try
        {
            if (!fu_signature.HasFile)
                return hfSignature.Value;

            string filePath = Server.MapPath("~/MDLApprentice/writereaddata/signature/");

            string fileName = SecureUploadHelper.SaveImage(
                fu_signature.PostedFile,
                filePath,
                700 // KB
            );

            img_Signature.Visible = true;
            img_Signature.ImageUrl = "~/MDLApprentice/writereaddata/signature/" + fileName;

            return fileName;
        }
        catch (Exception ex)
        {
            flagSignature = "true";
            lbl_ErrorMsg.Visible = true;
            lbl_ErrorMsg.Text = ex.Message;
            showError(ex.ToString());
            return "";
        }
    }

    public void showError(string error)
    {
        //Response.Write(error.ToString());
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

    public void LoadData()
    {
        try
        {
            DataSet ds = objapp.App_Get_Photo_and_signature(objdal.Decode(Request.QueryString["reg_id"].ToString()));

            if (ds.Tables[0].Rows.Count > 0)
            {
                string imgPhotoUrl = "~/MDLApprentice/writereaddata/Photo/" + ds.Tables[0].Rows[0]["photo_name"].ToString();
                img_Photo.Visible = true;
                img_Photo.ImageUrl = imgPhotoUrl;


                string imgsignatureUrl = "~/MDLApprentice/writereaddata/signature/" + ds.Tables[0].Rows[0]["signature_name"].ToString();
                img_Signature.Visible = true;
                img_Signature.ImageUrl = imgsignatureUrl;

                rfv_fu_photo.Enabled = false;
                rfv_fu_signature.Enabled = false;

                hfPhoto.Value = ds.Tables[0].Rows[0]["photo_name"].ToString();
                hfSignature.Value = ds.Tables[0].Rows[0]["signature_name"].ToString();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btn_PreviousEducation_Click(object sender, EventArgs e)
    {
        Response.Redirect("Parent_JobInfo.aspx?reg_id=" + Request.QueryString["reg_id"].ToString() + "&id=" + Request.QueryString["id"] + "&sts=W", false);
    }

    private void ISFormCompleted()
    {
        try
        {
            if (Request.QueryString["reg_id"] != null && Request.QueryString["id"] != null)
            {
                object[] insertdata = new object[5];
                insertdata[0] = objdal.Decode(Request.QueryString["reg_id"].ToString());
                insertdata[1] = objdal.Decode(Request.QueryString["id"]);
                DataSet ds_jobApply = objapp.App_GetUserData_by_Regid_AND_JobId(insertdata);
                if (ds_jobApply.Tables[0].Rows.Count > 0)
                {
                    string IsCompleted = ds_jobApply.Tables[0].Rows[0]["IsCompleted"].ToString();
                    if (IsCompleted == "C" || IsCompleted == "P")
                    {
                        Response.Redirect("logout.aspx", false);
                        return;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
}