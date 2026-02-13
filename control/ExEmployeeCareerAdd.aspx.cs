using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ServiceProvider;
using System.Data;
using System.Configuration;
using System.Web.UI.HtmlControls;
using DataProvider;
using System.Text;
using System.IO;

public partial class control_ExEmployeeCareerAdd : Session
{
    IExEmployeeCareer objExEmpCareer = new ExEmployeeCareer();
    Validate objvalid = new Validate();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                LoadExEmployeeCareerCategory();
                if (!string.IsNullOrEmpty(SecureQueryString.PrimaryId.ToString()))
                {
                    DataSet ds = objExEmpCareer.GetExEmployeeCareerByEx_Employee_Career_JobID(SecureQueryString.PrimaryId.ToString());
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        ddl_Category.SelectedValue = ds.Tables[0].Rows[0]["Ex_Employee_Career_CatID"].ToString();
                        txtDateOfPosting.Text = ds.Tables[0].Rows[0]["Ex_Employee_Date_of_Posting"].ToString();
                        txtNotification.Value = ds.Tables[0].Rows[0]["Ex_Employee_Notification"].ToString();
                        lblFileLink.Visible = true;
                        lblFileLink.Text = ds.Tables[0].Rows[0]["Ex_Employee_FileName"].ToString();
                        if (!string.IsNullOrEmpty(lblFileLink.Text))
                        {
                            liFileUpload.Visible = true;
                            imgbtnFiledelete.Visible = true;
                            lilink.Visible = false;
                            rbtnFile_Link.SelectedValue = "File";
                        }
                        else
                        {
                            lilink.Visible = true;
                            liFileUpload.Visible = false;
                            rbtnFile_Link.SelectedValue = "Link";
                            txtLink.Text = ds.Tables[0].Rows[0]["Ex_Employee_LinkPath"].ToString();
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }

    protected void LoadExEmployeeCareerCategory()
    {
        try
        {
            DataSet ds = objExEmpCareer.GetExEmployeeCareerCategory();
            if (ds.Tables[0].Rows.Count > 0)
            {
                ddl_Category.Items.Clear();
                ddl_Category.Items.Add(new ListItem("Select", "0"));
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    ddl_Category.Items.Add(new ListItem(dr["Ex_Employee_CatName"].ToString(), dr["Ex_Employee_CatID"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    string FileName = "";
    int count = 0;
    public string InsertFileJobs()
    {

        //try
        //{
        //    if (fileuploadJobs.FileName != "")
        //    {
        //        var extension = objvalid.GetFileExtType(fileuploadJobs.FileBytes).ToUpper();
        //        //  var allowedExtensionsStr = ConfigurationManager.AppSettings["AllowedFileExtensions"].ToString();

        //        var allowedExtensionsStr = "PDF";

        //        var allowedExtensions = allowedExtensionsStr.Split(',').ToList();
        //        if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
        //        //  if (extension !="EXE")
        //        {
        //            string filepath = Server.MapPath("~/writereaddata/ex-employees/");
        //            HttpFileCollection UploadFiles = Request.Files;

        //            for (int i = 0; i < UploadFiles.Count; i++)
        //            {
        //                if (UploadFiles.GetKey(i).Contains("fileuploadJobs"))
        //                {
        //                    HttpPostedFile UserPostedFile = UploadFiles[i];

        //                    if (UserPostedFile.ContentLength > 0)
        //                    {
        //                        FileName = Path.GetFileNameWithoutExtension(UserPostedFile.FileName);
        //                        string extenssion = Path.GetExtension(UserPostedFile.FileName);
        //                        DateTime dt = DateTime.Now;
        //                        string date = dt.ToString().Replace("/", "");
        //                        date = date.ToString().Replace(":", "");
        //                        date = date.ToString().Replace(" ", "");
        //                        FileName = FileName.Replace(" ", "_") + "_" + date + extenssion;

        //                        UserPostedFile.SaveAs(filepath + "\\" + FileName.ToString());
        //                    }
        //                }
        //            }
        //        }
        //        else
        //        {
        //            count++;
        //            ScriptManager.RegisterStartupScript(this, GetType(), "FixMenus", "alert('Please upload a valid file')", true);

        //        }

        //    }


        //}
        //catch (Exception ex)
        //{
        //    showError(ex.ToString());
        //}
        //return FileName;

        try
        {
            if (!fileuploadJobs.HasFile)
            {
                ScriptManager.RegisterStartupScript(
                    this,
                    GetType(),
                    "NoExEmpFile",
                    "alert('Please select a PDF file.');",
                    true
                );
                return "";
            }

            // 🔒 Upload path (UNCHANGED)
            string filepath = Server.MapPath("~/writereaddata/ex-employees/");

            // 🔒 COMMON METHOD CALL
            FileName = SecureUploadHelper.SaveFile(
                fileuploadJobs.PostedFile,
                filepath,
                new[] { ".pdf" },   // allowed extensions
                1024                // size in KB
            );
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(
                this,
                GetType(),
                "InvalidExEmpPdf",
                "alert('Invalid or corrupted PDF file.');",
                true
            );

            showError(ex.ToString());
            return "";
        }

        return FileName;

    }

    protected void rbtnFile_Link_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (rbtnFile_Link.SelectedValue == "File")
            {
                liFileUpload.Visible = true;
                lilink.Visible = false;
            }
            else
            {
                lilink.Visible = true;
                liFileUpload.Visible = false;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            InsertFileJobs();
            if (count == 0)
            {

                if (!string.IsNullOrEmpty(SecureQueryString.PrimaryId.ToString()))
                {
                    object[] UpdateData = new object[10];

                    UpdateData[0] = SecureQueryString.PrimaryId.ToString();
                    UpdateData[1] = ddl_Category.SelectedValue.ToString();
                    UpdateData[2] = txtDateOfPosting.Text.ToString();
                    UpdateData[3] = txtNotification.Value.ToString();
                    if (!string.IsNullOrEmpty(FileName))
                    {
                        UpdateData[4] = FileName;
                    }
                    else
                    {
                        UpdateData[4] = lblFileLink.Text.ToString();
                    }
                    UpdateData[5] = IpAddress();
                    UpdateData[6] = txtLink.Text.ToString();
                    UpdateData[7] = txtnotiHindi.Value.ToString();
                    UpdateData[8] = txtclosingdate.Text.ToString().Trim();
                    UpdateData[9] = txtarchivedate.Text.ToString().Trim();

                    string Status = objExEmpCareer.UpdateExEmployeeJobByEx_Employee_Career_JobID(UpdateData);
                    int i = Convert.ToInt32(Status);

                    if (i == 1)
                    {
                        divSuccess.InnerHtml = "Job Updated successfully.";
                        divSuccess.Visible = true;
                        divError.Visible = false;
                        Clear();
                    }
                    else
                    {
                        divError.InnerHtml = "Job can not be Updated.";
                        divError.Visible = true;
                        divSuccess.Visible = false;
                    }

                }
                else
                {
                    object[] InsertData = new object[10];

                    InsertData[0] = ddl_Category.SelectedValue.ToString();
                    InsertData[1] = txtDateOfPosting.Text.ToString().Trim();
                    InsertData[2] = txtNotification.Value.ToString();
                    InsertData[3] = FileName;
                    InsertData[4] = IpAddress();
                    InsertData[5] = txtLink.Text.ToString();
                    InsertData[6] = txtnotiHindi.Value.ToString();
                    InsertData[7] = txtclosingdate.Text.ToString().Trim();
                    InsertData[8] = txtarchivedate.Text.ToString().Trim();

                    string Status = objExEmpCareer.InsertExEmployeeCareerDetails(InsertData);
                    int i = Convert.ToInt32(Status);

                    if (i > 0)
                    {
                        divSuccess.InnerHtml = "Job added successfully.";
                        divSuccess.Visible = true;
                        divError.Visible = false;
                        Clear();
                    }
                    else
                    {
                        divSuccess.InnerHtml = "Job can not be added.";
                        divError.Visible = true;
                        divSuccess.Visible = false;
                    }
                }

            }


        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void imgbtnFiledelete_Click(object sender, EventArgs e)
    {
        try
        {
            string str = objExEmpCareer.DeleteExEmployeeCareerFile(SecureQueryString.PrimaryId.ToString());
            if (str == "1")
            {
                divSuccess.InnerHtml = "File Deleted successfully.";
                divSuccess.Visible = true;
                divError.Visible = false;
                Response.Redirect("ExEmployeeCareerAdd.aspx?pkid=" + SecureQueryString.Encode(SecureQueryString.PrimaryId.ToString()), false);
            }
            else
            {
                divError.InnerHtml = "File can not be Deleted.";
                divError.Visible = true;
                divSuccess.Visible = false;
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void Clear()
    {
        txtDateOfPosting.Text = "";
        txtNotification.Value = "";
        lblFileLink.Text = "";
        rbtnFile_Link.ClearSelection();
        txtLink.Text = "";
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

    public void showError(string error)
    {
        DAL.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

}