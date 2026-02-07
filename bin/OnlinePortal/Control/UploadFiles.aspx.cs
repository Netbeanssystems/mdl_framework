using System;
using System.Data;
using System.Web.UI;
using Com.MDL.Services;
using System.IO;
using System.Web;
using ServiceProvider;
using System.Configuration;

public partial class OnlinePortal_Control_UploadFiles : System.Web.UI.Page
{
    jobportal objdal = new jobportal();

    IOnline_AdminLogin objJob = new Online_AdminLogin();
    IOnlinePortal_User objOnlinePortal = new OnlinePortal_User();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["User_id"] == null)
            {
                Response.Redirect("logout.aspx", false);
            }

            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null && Request.QueryString["title"] != null)
                {
                    Bind_UploadedFiles();
                }
                else
                {
                    //BindDropdown();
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
        //try
        //{
        //    if (fu_UploadFile.HasFiles)
        //    {
        //        foreach (HttpPostedFile uploadedFile in fu_UploadFile.PostedFiles)
        //        {
        //            if (uploadedFile.ContentLength > 2000000)
        //            {
        //                lblMessage.Visible = true;
        //                lblMessage.Text = "Maximum file size limit is 2 MB.";
        //                return;
        //            }

        //            string FileExtention = System.IO.Path.GetExtension(uploadedFile.FileName);
        //            if (FileExtention == ".pdf" || FileExtention == ".PDF")
        //            {
        //            }
        //            else
        //            {
        //                lblMessage.Visible = true;
        //                lblMessage.Text = "Invalid Extension.";
        //                return;
        //            }


        //            uploadedFile.SaveAs(System.IO.Path.Combine(Server.MapPath(ConfigurationManager.AppSettings["RetiredExecutivePension"].ToString()), uploadedFile.FileName));
        //            listofuploadedfiles.Text += String.Format("{0}<br />", uploadedFile.FileName);
        //        }
        //    }
        //    lblMessage.Visible = true;
        //    lblMessage.Text = "Files Uploaded Successfully";
        //}
        //catch (Exception ex)
        //{
        //    showError(ex.ToString());
        //}
    }
     
}