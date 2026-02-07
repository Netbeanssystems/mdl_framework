using System;
using System.IO;
using DataProvider;


public partial class control_Upload_File : Session
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            string FileName = Path.GetFileNameWithoutExtension(fu_File.FileName);
            string extenssion = Path.GetExtension(fu_File.FileName);
            string filepath = Server.MapPath("~/images/pdf\\");
            FileName = FileName.Replace(" ", "_") + extenssion;
            fu_File.SaveAs(filepath + FileName.ToString());

            divSuccess.InnerHtml = "File Uploded Successfully.";
            divSuccess.Visible = true;

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    public void showError(string error)
    {
        DAL.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
}