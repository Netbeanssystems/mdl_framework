using Com.MDL.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MDLJobPortal_control_Add_Instruction : JobPortalAdminSession
{
    Job_Admin objAdmin = new Job_Admin();
    Validate objvalid = new Validate();
    string flag = "";
    string fileName = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["User_id"] != null)
        {

        }
        else
        {
            Response.Redirect("Logout.aspx");
        }
        if (!IsPostBack)
        {
            BindJobList();
        }
    }
    protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BindJobList();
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
            fileName = InsertFile();
            if (fileName != "")
            {
                object[] data = new object[5];
                data[0] = ddlJobList.SelectedValue.ToString();
                data[1] = fileName;
                data[2] = ddl_InstructionType.SelectedValue.ToString();
                data[3] = IpAddress();
                string str = objAdmin.UpdateInstructionFileName(data);
                if (str == "1")
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = "WT Instruction File Inserted Succesfully";
                }
                else if (str == "2")
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = "PI Instruction File Inserted Succesfully";
                }
                else if (str == "3")
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = "Induction Manual File Inserted Succesfully";
                }
                else if (str == "4")
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = "CDA Rules File Inserted Succesfully";
                }
                else
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = "File Not Inserted";
                }
                ClearAll();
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
    //        if (!string.IsNullOrEmpty(fu_UploadFile.FileName))
    //        {
    //            var extension = objvalid.GetFileExtType(fu_UploadFile.FileBytes).ToUpper();

    //            var allowedExtensionsStr = "PDF,DOC,DOCX";

    //            var allowedExtensions = allowedExtensionsStr.Split(',').ToList();

    //            if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
    //            {
    //                string filepath = Server.MapPath("~/MDLJobPortal/writereaddata/Documents/");
    //                HttpFileCollection UploadFiles = Request.Files;
    //                for (int i = 0; i < UploadFiles.Count; i++)
    //                {
    //                    if (UploadFiles.GetKey(i).Contains("fu_UploadFile"))
    //                    {
    //                        HttpPostedFile UserPostedFile = UploadFiles[i];
    //                        string Extension = System.IO.Path.GetExtension(UserPostedFile.FileName);
    //                        if (Extension == ".pdf" || Extension == ".PDF" ||
    //                            Extension == ".doc" || Extension == ".DOC" ||
    //                            Extension == ".docx" || Extension == ".DOCX")
    //                        {
    //                            if (UserPostedFile.ContentLength >= 0 && UserPostedFile.ContentLength < 3072000)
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
    //                                flag = "true";
    //                                lblMessage.Visible = true;
    //                                lblMessage.Text = "Instructions File Size Limit Exceeds 3 MB";
    //                            }
    //                        }
    //                        else
    //                        {
    //                            flag = "true";
    //                            lblMessage.Visible = true;
    //                            lblMessage.Text = "Please select only  pdf, doc, docx file.";
    //                        }
    //                    }
    //                }
    //            }
    //            else {
    //                flag = "true";
    //                lblMessage.Visible = true;
    //                lblMessage.Text = "Please select only  pdf, doc, docx file.";
    //            }
    //        }
    //        else
    //        {
    //            FileName = "";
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

            string savePath = Server.MapPath("~/MDLJobPortal/writereaddata/Documents/");

            if (!Directory.Exists(savePath))
                Directory.CreateDirectory(savePath);

            //  Central secure upload
            string storedFileName = SecureUploadHelper.SaveFile(
                fu_UploadFile.PostedFile,
                savePath,
                new string[] { ".pdf", ".doc", ".docx" },
                3072 // 3 MB
            );

            return storedFileName;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());

            flag = "true";
            lblMessage.Visible = true;
            lblMessage.Text = "Invalid or unsafe document. Upload blocked.";

            return "";
        }
    }

    public void BindJobList()
    {
        lblMessage.Text = "";
        lblMessage.Visible = false;
        ddlJobList.Items.Clear();
        ddlJobList.Items.Add(new ListItem("Select", "0"));
        string IsExecutive = ddlCategory.SelectedValue.ToString();
        DataSet dsGetJobList = objAdmin.GetJobListByIsExecutive(IsExecutive);
        if (dsGetJobList.Tables[0].Rows.Count > 0)
        {

            foreach (DataRow dr in dsGetJobList.Tables[0].Rows)
            {
                ddlJobList.Items.Add(new ListItem(dr["Job_title"].ToString(), dr["Id"].ToString()));
            }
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

    public void ClearAll()
    {
        ddl_InstructionType.ClearSelection();
        ddlCategory.ClearSelection();
        ddlJobList.ClearSelection();
    }

}