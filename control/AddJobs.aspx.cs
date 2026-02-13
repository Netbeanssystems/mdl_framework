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
using Microsoft.SqlServer.Management.Smo.Agent;
using Com.MDL.Services;
using DocumentFormat.OpenXml.Vml;
using DocumentFormat.OpenXml.Spreadsheet;

public partial class control_AddJobs : Session
{
    ICareer objCareer = new Career();
    Validate objvalid = new Validate();


    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {



                LoadCareerCategory();
                if (!string.IsNullOrEmpty(SecureQueryString.PrimaryId.ToString()))
                {
                    DataSet ds = objCareer.GetCareerJobDetailsByCareer_Job_ID(SecureQueryString.PrimaryId.ToString());
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        if (ds.Tables[0].Rows[0]["Career_Cat_ID"].ToString() == "2" || ds.Tables[0].Rows[0]["Career_Cat_ID"].ToString() == "3")
                        {
                            divNonExecutive.Visible = true;
                            divCommon.Visible = true;
                            divExecutive.Visible = false;
                        }
                        else
                        {
                            divNonExecutive.Visible = true;
                            divExecutive.Visible = true;
                            divCommon.Visible = true;
                        }

                        ddl_Category.SelectedValue = ds.Tables[0].Rows[0]["Career_Cat_ID"].ToString();
                        txtDateOfPosting.Text = ds.Tables[0].Rows[0]["Date_of_Posting"].ToString();
                        txtarchivedate.Text = ds.Tables[0].Rows[0]["archivedate"].ToString();
                        txtclosingdate.Text = ds.Tables[0].Rows[0]["Closingdate"].ToString();
                        txtAdvRefNo.Value = ds.Tables[0].Rows[0]["AdvRefNumber"].ToString();
                        txtadvrefhindi.Value = ds.Tables[0].Rows[0]["AdvRefNumberHindi"].ToString();
                        txtPost.Value = ds.Tables[0].Rows[0]["Job_Post"].ToString();
                        txtposthindi.Value = ds.Tables[0].Rows[0]["HindiPost"].ToString();
                        txtDetails.Value = ds.Tables[0].Rows[0]["Job_Details"].ToString();
                        txtDetailsHindi.Value = ds.Tables[0].Rows[0]["Hindi_job_Detail"].ToString();
                        lblFileLink.Visible = true;
                        lblFileLink.Text = ds.Tables[0].Rows[0]["FileName"].ToString();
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
                            txtLink.Text = ds.Tables[0].Rows[0]["LinkPath"].ToString();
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

    protected void LoadCareerCategory()
    {
        try
        {
            DataSet ds = objCareer.GetCareerCategory();
            if (ds.Tables[0].Rows.Count > 0)
            {
                ddl_Category.Items.Clear();
                ddl_Category.Items.Add(new ListItem("Select", "0"));
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    ddl_Category.Items.Add(new ListItem(dr["Career_Cat_Name"].ToString(), dr["Career_Cat_id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void ddl_Category_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddl_Category.SelectedValue == "0")
            {
                divExecutive.Visible = false;
                divNonExecutive.Visible = false;
                divCommon.Visible = true;
            }
            if (ddl_Category.SelectedValue == "1")
            {
                divExecutive.Visible = true;
                divNonExecutive.Visible = true;
                divCommon.Visible = true;

            }
            if (ddl_Category.SelectedValue == "2")
            {
                divExecutive.Visible = false;
                divNonExecutive.Visible = true;
                divCommon.Visible = true;
                txtPost.Value = "";
                txtDetails.Value = "";
            }
            if (ddl_Category.SelectedValue == "3")
            {
                divExecutive.Visible = false;
                divNonExecutive.Visible = true;
                divCommon.Visible = true;
                txtPost.Value = "";
                txtDetails.Value = "";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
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
    string FileName = "";
    public string InsertFileJobs()
    {

        //try
        //{

        //    var extension = objvalid.GetFileExtType(fileuploadJobs.FileBytes).ToUpper();
        //    //  var allowedExtensionsStr = ConfigurationManager.AppSettings["AllowedFileExtensions"].ToString();

        //    var allowedExtensionsStr = "PDF";

        //    var allowedExtensions = allowedExtensionsStr.Split(',').ToList();
        //    if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
        //      //  if (extension !="EXE")
        //    {
        //        string filepath = Server.MapPath("~/writereaddata/career/");
        //        HttpFileCollection UploadFiles = Request.Files;

        //        for (int i = 0; i < UploadFiles.Count; i++)
        //        {
        //            if (UploadFiles.GetKey(i).Contains("fileuploadJobs"))
        //            {
        //                HttpPostedFile UserPostedFile = UploadFiles[i];

        //                if (UserPostedFile.ContentLength > 0)
        //                {
        //                    FileName = System.IO.Path.GetFileNameWithoutExtension(UserPostedFile.FileName);
        //                    string extenssion = System.IO.Path.GetExtension(UserPostedFile.FileName);
        //                    DateTime dt = DateTime.Now;
        //                    string date = dt.ToString().Replace("/", "");
        //                    date = date.ToString().Replace(":", "");
        //                    date = date.ToString().Replace(" ", "");
        //                    FileName = FileName.Replace(" ", "_") + "_" + date + extenssion;

        //                    UserPostedFile.SaveAs(filepath + "\\" + FileName.ToString());
        //                }
        //            }
        //        }


        //    }
        //    else
        //    {
        //        //     fileuploadJobs.Controls.Clear();
        //        ScriptManager.RegisterStartupScript(this, GetType(), "FixMenus", "alert('Please upload a valid file')", true);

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
                    "NoJobFile",
                    "alert('Please select a PDF file.');",
                    true
                );
                return "";
            }

            // 🔒 Upload path (UNCHANGED)
            string filepath = Server.MapPath("~/writereaddata/career/");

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
                "InvalidJobPdf",
                "alert('Invalid or corrupted PDF file.');",
                true
            );

            showError(ex.ToString());
            return "";
        }

        return FileName;

    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try

        {
            InsertFileJobs();
            // {


            if (!string.IsNullOrEmpty(SecureQueryString.PrimaryId.ToString()))
            {
                object[] UpdateData = new object[15];

                UpdateData[0] = SecureQueryString.PrimaryId.ToString();
                UpdateData[1] = ddl_Category.SelectedValue.ToString();
                UpdateData[2] = txtDateOfPosting.Text.ToString();
                UpdateData[3] = txtAdvRefNo.Value.ToString();
                UpdateData[4] = txtPost.Value.ToString();
                UpdateData[5] = txtDetails.Value.ToString();
                if (!string.IsNullOrEmpty(FileName))
                {
                    UpdateData[6] = FileName;
                }
                else
                {
                    UpdateData[6] = lblFileLink.Text.ToString();
                }

                UpdateData[7] = IpAddress();
                UpdateData[8] = txtLink.Text.ToString();
                UpdateData[9] = txtarchivedate.Text.ToString(); //Akash
                UpdateData[10] = txtclosingdate.Text.ToString();
                UpdateData[11] = txtDetailsHindi.Value.ToString();
                UpdateData[12] = txtposthindi.Value.ToString();
                UpdateData[13] = txtadvrefhindi.Value.ToString();//Akash
                string Status = objCareer.UpdateJobDetailsByCareer_Job_ID(UpdateData);
                int i = Convert.ToInt32(Status);

                if (i == 1)
                {
                    divSuccess.InnerHtml = "Job Updated successfully.";
                    divSuccess.Visible = true;
                    divError.Visible = false;
                    clear();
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
                object[] InsertData = new object[15];

                InsertData[0] = ddl_Category.SelectedValue.ToString();
                InsertData[1] = txtDateOfPosting.Text.ToString();
                InsertData[2] = txtAdvRefNo.Value.ToString();
                InsertData[3] = txtPost.Value.ToString();
                InsertData[4] = txtDetails.Value.ToString();
                InsertData[5] = FileName;
                // InsertData[5] = fileuploadJobs.ToString();
                InsertData[6] = IpAddress();
                InsertData[7] = txtLink.Text.ToString();
                InsertData[8] = txtarchivedate.Text.ToString(); //Akash
                InsertData[9] = txtclosingdate.Text.ToString();
                InsertData[10] = txtDetailsHindi.Value.ToString();
                InsertData[11] = txtposthindi.Value.ToString();
                InsertData[12] = txtadvrefhindi.Value.ToString();//Akash


                string Status = objCareer.InsertJobDetails(InsertData);
                int i = Convert.ToInt32(Status);

                if (i > 0)
                {
                    divSuccess.InnerHtml = "Job added successfully.";
                    divSuccess.Visible = true;
                    divError.Visible = false;
                    clear();
                }
                else
                {
                    divSuccess.InnerHtml = "Job can not be added.";
                    divError.Visible = true;
                    divSuccess.Visible = false;
                }
            }
            //  }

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
            string str = objCareer.DeleteCareerFileByCareer_Job_ID(SecureQueryString.PrimaryId.ToString());
            if (str == "1")
            {
                divSuccess.InnerHtml = "File Deleted successfully.";
                divSuccess.Visible = true;
                divError.Visible = false;
                Response.Redirect("AddJobs.aspx?pkid=" + SecureQueryString.Encode(SecureQueryString.PrimaryId.ToString()), false);
            }
            else
            {
                divSuccess.InnerHtml = "File can not be Deleted.";
                divError.Visible = true;
                divSuccess.Visible = false;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void clear()
    {
        txtDateOfPosting.Text = "";
        txtAdvRefNo.Value = "";
        txtPost.Value = "";
        txtDetails.Value = "";
        lblFileLink.Text = "";
        txtLink.Text = "";
        rbtnFile_Link.ClearSelection();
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


    //protected void fileuploadJobs_Unload(object sender, EventArgs e)
    //{
    //    ScriptManager.RegisterStartupScript(this, GetType(), "FixMenus", "alert('Please upload a valid file')", true);

    //}

    protected void btnCategory_Click(object sender, EventArgs e)
    {
        ddl_Category_SelectedIndexChanged(sender, e);
    }
}