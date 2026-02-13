using System;
using System.IO;
using System.Linq;
using System.Web.UI;
using DataProvider;


public partial class control_Upload_File : Session
{
    Validate objvalid = new Validate();
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            if (!fu_File.HasFile)
            {
                ScriptManager.RegisterStartupScript(
                    this,
                    GetType(),
                    "NoFile",
                    "alert('Please select a PDF file.');",
                    true
                );
                return;
            }

            // 🔒 Upload path (UNCHANGED)
            string filepath = Server.MapPath("~/images/pdf/");

            // 🔒 COMMON METHOD CALL
            string savedFileName = SecureUploadHelper.SaveFile(
                fu_File.PostedFile,
                filepath,
                new[] { ".pdf" }, // allowed extensions
                1024               // 1 MB
            );

            divSuccess.InnerHtml = "File uploaded successfully.";
            divSuccess.Visible = true;
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(
                this,
                GetType(),
                "UploadError",
                "alert('Please upload a valid PDF file.');",
                true
            );

            showError(ex.ToString());
        }
    }

    //protected void btnSubmit_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        string fileName = fu_File.FileName;  //Akash
    //        string pattern = @".*\..*\..*"; //Akash, This pattern checks for two or more dots in the filename

    //        if (!System.Text.RegularExpressions.Regex.IsMatch(fileName, pattern)) //Akash
    //        {
    //            var extension = objvalid.GetFileExtType(fu_File.FileBytes).ToUpper();

    //            var allowedExtensionsStr = "PDF";

    //            var allowedExtensions = allowedExtensionsStr.Split(',').ToList();
    //            if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
    //            //  if (extension !="EXE")
    //            {

    //                string FileName = Path.GetFileNameWithoutExtension(fu_File.FileName);
    //                string extenssion = Path.GetExtension(fu_File.FileName);
    //                string filepath = Server.MapPath("~/images/pdf\\");
    //                FileName = FileName.Replace(" ", "_") + extenssion;
    //                fu_File.SaveAs(filepath + FileName.ToString());

    //                divSuccess.InnerHtml = "File Uploded Successfully.";
    //                divSuccess.Visible = true;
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
    //}
    public void showError(string error)
    {
        DAL.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
}