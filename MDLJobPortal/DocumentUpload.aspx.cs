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
using System.Web.UI.HtmlControls;
using System.Linq;

public partial class MDLJobPortal2016_DocumentUpload : JobPortalUserSession
{
    DataTable dt;

    jobportal objdal = new jobportal();
    IJob_Admin objJob = new Job_Admin();
    DataTable ds = new DataTable();
    IJob_User obj_JobUser = new Job_User();
    Validate objvalid = new Validate();

    protected void Page_Load(object sender, EventArgs e)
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

        #region Try start
        try
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null && Request.QueryString["reg_id"] != null)
                {
                    bindTabs();
                    bindJobTitle();
                    bindDocumentUser();
                    bindUserAdditionalDocuments();
                    bindExtraDocument();
                }
            }
        }
        #endregion Try end

        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected override void OnLoad(EventArgs e)
    {
        Page.Title = "Document Upload :: Job Application :: MDL Job Portal :: Mazagon Dock Limited";
        base.OnLoad(e);
    }

    protected void bindTabs()
    {
        try
        {
            ancPI.HRef = "job_application.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "";
            ancEQ.HRef = "Educational_details.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "";
            ancWE.HRef = "Educational_details.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "&sts=W";
            ancPS.HRef = "Photograph_Signature.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "";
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
                string JobName = objdal.ExecScal("SELECT Job_title FROM [dbo_mdl].[tbl_post_job] WHERE Id=" + Job_id + " ");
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

    //protected void btn_UploadDocument_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        if (Request.QueryString["reg_id"] != null)
    //        {
    //            object[] insertdata = new object[10];
    //            insertdata[0] = objdal.Decode(Request.QueryString["reg_id"].ToString());
    //            insertdata[1] = objdal.Decode(Request.QueryString["id"]);

    //            #region document data
    //            HttpFileCollection hfc = Request.Files;
    //            Random objrandom = new Random();
    //            string PDF_XML = "<ROOT>";

    //            for (int Index = 0; Index < gvDocuments.Rows.Count; Index++)
    //            {
    //                Label lbl_document_name = (Label)gvDocuments.Rows[Index].FindControl("lbl_document_name");
    //                if (!string.IsNullOrEmpty(lbl_document_name.ToString()))
    //                {
    //                    FileUpload fuTitleFile = (FileUpload)gvDocuments.Rows[Index].FindControl("fuTitleFile");
    //                    if (fuTitleFile.HasFile)
    //                    {
    //                        var extension = objvalid.GetFileExtType(fuTitleFile.FileBytes).ToUpper();

    //                        var allowedExtensionsStr = "PDF";

    //                        var allowedExtensions = allowedExtensionsStr.Split(',').ToList();

    //                        if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
    //                        {
    //                            if (fuTitleFile.PostedFile.ContentLength >= 0 && fuTitleFile.PostedFile.ContentLength < 700000)
    //                            {
    //                                Label lblDocuments_ID = (Label)gvDocuments.Rows[Index].FindControl("lblDocuments_ID");
    //                                Label lbl_document_Id = (Label)gvDocuments.Rows[Index].FindControl("lbl_document_Id");
    //                                string act_file = System.IO.Path.GetFileName(fuTitleFile.FileName);
    //                                DateTime dt = DateTime.Now;
    //                                int mil = dt.Millisecond;
    //                                string fname = objrandom.Next(1000).ToString() + dt.Millisecond.ToString();
    //                                fname += dt.ToString().Replace("/", "");
    //                                fname = fname.ToString().Replace(":", "");
    //                                fname = fname.ToString().Replace(" ", "");
    //                                fname = fname + act_file.Replace(" ", "");

    //                                if (!string.IsNullOrEmpty(lblDocuments_ID.Text.ToString()))
    //                                {
    //                                    PDF_XML += "<pdf Documents_ID='" + lblDocuments_ID.Text + "' Id='" + RemoveSpecialChars(lbl_document_Id.Text.Replace("'", "")).Trim() + "' Document_name='" + RemoveSpecialChars(lbl_document_name.Text.Replace("'", "")).Trim() + "' Document_file_name='" + RemoveSpecialChars(fname.Replace("'", "")).Trim() + "'></pdf>";
    //                                    fuTitleFile.SaveAs(Server.MapPath("~/MDLJobPortal/writereaddata/Documents\\") + RemoveSpecialChars(fname.Replace("'", "")).Trim());
    //                                }
    //                                else
    //                                {
    //                                    PDF_XML += "<pdf Id='" + RemoveSpecialChars(lbl_document_Id.Text.Replace("'", "")).Trim() + "' Document_name='" + RemoveSpecialChars(lbl_document_name.Text.Replace("'", "")).Trim() + "' Document_file_name='" + RemoveSpecialChars(fname.Replace("'", "")).Trim() + "'></pdf>";
    //                                    fuTitleFile.SaveAs(Server.MapPath("~/MDLJobPortal/writereaddata/Documents\\") + RemoveSpecialChars(fname.Replace("'", "")).Trim());
    //                                }
    //                            }
    //                            else
    //                            {
    //                                lbl_msg.Text = "Document Upload File Size Limit Exceeds 700 KB";
    //                                return;
    //                            }
    //                        }
    //                        else
    //                        {
    //                            lbl_msg.Text = "Please select a valid file";
    //                            return;
    //                        }
    //                    }
    //                    else
    //                    {
    //                        lbl_msg.Text = "Please select file";
    //                        return;
    //                    }
    //                }
    //                else
    //                {
    //                    lbl_msg.Text = "Please select document title.";
    //                    return;
    //                }
    //            }
    //            PDF_XML += "</ROOT>";
    //            #endregion

    //            if (!string.IsNullOrEmpty(PDF_XML))
    //            {
    //                insertdata[2] = PDF_XML.Replace("&", "and");
    //            }
    //            else
    //            {
    //                insertdata[2] = DBNull.Value;
    //            }
    //            insertdata[3] = IpAddress();

    //            #region update Document Data

    //            HttpFileCollection Upadatehfc = Request.Files;
    //            Random Upadateobjrandom = new Random();
    //            string PDF_XML_UPDATE = "<ROOT>";

    //            for (int Index = 0; Index < gvBindUserDocuments.Rows.Count; Index++)
    //            {
    //                FileUpload fuTitleFile1 = (FileUpload)gvBindUserDocuments.Rows[Index].FindControl("fuTitleFile1");
    //                if (fuTitleFile1.HasFile)
    //                {
    //                    var extension = objvalid.GetFileExtType(fuTitleFile1.FileBytes).ToUpper();

    //                    var allowedExtensionsStr = "PDF";

    //                    var allowedExtensions = allowedExtensionsStr.Split(',').ToList();

    //                    if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
    //                    {
    //                        if (fuTitleFile1.PostedFile.ContentLength >= 0 && fuTitleFile1.PostedFile.ContentLength < 700000)
    //                        {
    //                            Label lbl_Documents_ID1 = (Label)gvBindUserDocuments.Rows[Index].FindControl("lbl_Documents_ID1");
    //                            Label lbl_document_Idmaster = (Label)gvBindUserDocuments.Rows[Index].FindControl("lbl_document_Idmaster");
    //                            Label lblUserdocumentName = (Label)gvBindUserDocuments.Rows[Index].FindControl("lblUserdocumentName");


    //                            string act_file = System.IO.Path.GetFileName(fuTitleFile1.FileName);
    //                            DateTime dt = DateTime.Now;
    //                            int mil = dt.Millisecond;
    //                            string fname = objrandom.Next(1000).ToString() + dt.Millisecond.ToString();
    //                            fname += dt.ToString().Replace("/", "");
    //                            fname = fname.ToString().Replace(":", "");
    //                            fname = fname.ToString().Replace(" ", "");
    //                            fname = fname + act_file.Replace(" ", "");


    //                            PDF_XML_UPDATE += "<pdf Documents_ID='" + lbl_Documents_ID1.Text + "' Id='" + RemoveSpecialChars(lbl_document_Idmaster.Text.Replace("'", "")).Trim() + "' Document_name='" + RemoveSpecialChars(lblUserdocumentName.Text.Replace("'", "")).Trim() + "' Document_file_name='" + RemoveSpecialChars(fname.Replace("'", "")).Trim() + "'></pdf>";
    //                            fuTitleFile1.SaveAs(Server.MapPath("~/MDLJobPortal/writereaddata/Documents\\") + RemoveSpecialChars(fname.Replace("'", "")).Trim());

    //                        }
    //                        else
    //                        {
    //                            lbl_msg.Text = "Document Upload File Size Limit Exceeds 700 KB";
    //                            return;
    //                        }
    //                    }
    //                    else
    //                    {
    //                        lbl_msg.Text = "Please select a valid file";
    //                        return;
    //                    }
    //                }
    //            }
    //            PDF_XML_UPDATE += "</ROOT>";
    //            #endregion

    //            if (!string.IsNullOrEmpty(PDF_XML))
    //            {
    //                insertdata[4] = PDF_XML_UPDATE.Replace("&", "and");
    //            }
    //            else
    //            {
    //                insertdata[4] = DBNull.Value;
    //            }

    //            #region Additional Doc document data
    //            HttpFileCollection hfcAdditionalDoc = Request.Files;
    //            Random objrandomAddDoc = new Random();
    //            string PDF_XMLAdditionalDoc = "<ROOT>";

    //            for (int Index = 0; Index < gvAdditionalDocument.Rows.Count; Index++)
    //            {
    //                Label lblUserAdditionadoc_Name = (Label)gvAdditionalDocument.Rows[Index].FindControl("lblUserAdditionadoc_Name");
    //                if (!string.IsNullOrEmpty(lblUserAdditionadoc_Name.ToString()))
    //                {
    //                    string AddDocName = lblUserAdditionadoc_Name.Text + " Document";

    //                    FileUpload fuAdditionalTitleFile = (FileUpload)gvAdditionalDocument.Rows[Index].FindControl("fuAdditionalTitleFile");
    //                    if (fuAdditionalTitleFile.HasFile)
    //                    {
    //                        var extension = objvalid.GetFileExtType(fuAdditionalTitleFile.FileBytes).ToUpper();

    //                        var allowedExtensionsStr = "PDF";

    //                        var allowedExtensions = allowedExtensionsStr.Split(',').ToList();

    //                        if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
    //                        {

    //                            if (fuAdditionalTitleFile.PostedFile.ContentLength >= 0 && fuAdditionalTitleFile.PostedFile.ContentLength < 700000)
    //                            {
    //                                Label lbl_Degree_Idmaster = (Label)gvAdditionalDocument.Rows[Index].FindControl("lbl_Degree_Idmaster");
    //                                //Label lbl_document_Id = (Label)gvDocuments.Rows[Index].FindControl("lbl_document_Id");
    //                                string act_file = System.IO.Path.GetFileName(fuAdditionalTitleFile.FileName);
    //                                DateTime dt = DateTime.Now;
    //                                int mil = dt.Millisecond;
    //                                string fname = objrandom.Next(1000).ToString() + dt.Millisecond.ToString();
    //                                fname += dt.ToString().Replace("/", "");
    //                                fname = fname.ToString().Replace(":", "");
    //                                fname = fname.ToString().Replace(" ", "");
    //                                fname = fname + act_file.Replace(" ", "");

    //                                PDF_XMLAdditionalDoc += "<pdf Degree_Id='" + RemoveSpecialChars(lbl_Degree_Idmaster.Text.Replace("'", "")).Trim() + "' AdditionalDoc_name='" + RemoveSpecialChars(AddDocName.Replace("'", "")).Trim() + "' AdditionalDoc_file_name='" + RemoveSpecialChars(fname.Replace("'", "")).Trim() + "'></pdf>";
    //                                fuAdditionalTitleFile.SaveAs(Server.MapPath("~/MDLJobPortal/writereaddata/AdditionalDocuments\\") + RemoveSpecialChars(fname.Replace("'", "")).Trim());
    //                            }
    //                            else
    //                            {
    //                                lbl_msg.Text = "Document Upload File Size Limit Exceeds 700 KB";
    //                                return;
    //                            }
    //                        }
    //                        else
    //                        {
    //                            lbl_msg.Text = "Please select a valid file";
    //                            return;
    //                        }
    //                    }
    //                    else
    //                    {
    //                        lbl_msg.Text = "Please select file";
    //                        return;
    //                    }
    //                }
    //                else
    //                {
    //                    lbl_msg.Text = "Please select document title.";
    //                    return;
    //                }
    //            }
    //            PDF_XMLAdditionalDoc += "</ROOT>";
    //            #endregion

    //            if (!string.IsNullOrEmpty(PDF_XMLAdditionalDoc))
    //            {
    //                insertdata[5] = PDF_XMLAdditionalDoc.Replace("&", "and");
    //            }
    //            else
    //            {
    //                insertdata[5] = DBNull.Value;
    //            }

    //            #region update Additional Document Data

    //            HttpFileCollection UpadateAddDochfc = Request.Files;
    //            Random UpadateAddDocrandom = new Random();
    //            string PDF_XML_AddDocUPDATE = "<ROOT>";

    //            for (int Index = 0; Index < gvBindUserAdditionalDocuments.Rows.Count; Index++)
    //            {
    //                FileUpload fuTitleAdditionalFile = (FileUpload)gvBindUserAdditionalDocuments.Rows[Index].FindControl("fuTitleAdditionalFile");
    //                if (fuTitleAdditionalFile.HasFile)
    //                {
    //                    if (fuTitleAdditionalFile.PostedFile.ContentLength >= 0 && fuTitleAdditionalFile.PostedFile.ContentLength < 700000)
    //                    {
    //                        Label lblAdditionalDoc_ID = (Label)gvBindUserAdditionalDocuments.Rows[Index].FindControl("lblAdditionalDoc_ID");
    //                        Label lblDegree_Id = (Label)gvBindUserAdditionalDocuments.Rows[Index].FindControl("lblDegree_Id");
    //                        Label lblAdditionalDoc_name = (Label)gvBindUserAdditionalDocuments.Rows[Index].FindControl("lblAdditionalDoc_name");


    //                        string act_file = System.IO.Path.GetFileName(fuTitleAdditionalFile.FileName);
    //                        DateTime dt = DateTime.Now;
    //                        int mil = dt.Millisecond;
    //                        string fname = objrandom.Next(1000).ToString() + dt.Millisecond.ToString();
    //                        fname += dt.ToString().Replace("/", "");
    //                        fname = fname.ToString().Replace(":", "");
    //                        fname = fname.ToString().Replace(" ", "");
    //                        fname = fname + act_file.Replace(" ", "");


    //                        PDF_XML_AddDocUPDATE += "<pdf AdditionalDoc_ID='" + lblAdditionalDoc_ID.Text + "' Degree_Id='" + RemoveSpecialChars(lblDegree_Id.Text.Replace("'", "")).Trim() + "' AdditionalDoc_name='" + RemoveSpecialChars(lblAdditionalDoc_name.Text.Replace("'", "")).Trim() + "' AdditionalDoc_file_name='" + RemoveSpecialChars(fname.Replace("'", "")).Trim() + "'></pdf>";
    //                        fuTitleAdditionalFile.SaveAs(Server.MapPath("~/MDLJobPortal/AdditionalDocuments\\") + RemoveSpecialChars(fname.Replace("'", "")).Trim());
    //                    }
    //                    else
    //                    {
    //                        lbl_msg.Text = "Document Upload File Size Limit Exceeds 700 KB";
    //                        return;
    //                    }
    //                }
    //            }
    //            PDF_XML_AddDocUPDATE += "</ROOT>";
    //            #endregion

    //            if (!string.IsNullOrEmpty(PDF_XML_AddDocUPDATE))
    //            {
    //                insertdata[6] = PDF_XML_AddDocUPDATE.Replace("&", "and");
    //            }
    //            else
    //            {
    //                insertdata[6] = DBNull.Value;
    //            }


    //            //add Extra Doc

    //            #region Extra document
    //            HttpFileCollection hfcExtra = Request.Files;
    //            Random objrandomExtra = new Random();
    //            string PDF_XMLExtraDoc = "<ROOT>";

    //            for (int Index = 0; Index < gvExtraDocument.Rows.Count; Index++)
    //            {
    //                TextBox txtExtraDocTitle = (TextBox)gvExtraDocument.Rows[Index].FindControl("txtExtraDocTitle");
    //                if (!string.IsNullOrEmpty(txtExtraDocTitle.ToString()))
    //                {
    //                    FileUpload fuAddExtraFile = (FileUpload)gvExtraDocument.Rows[Index].FindControl("fuAddExtraFile");
    //                    if (fuAddExtraFile.HasFile)
    //                    {
    //                        var extension = objvalid.GetFileExtType(fuAddExtraFile.FileBytes).ToUpper();

    //                        var allowedExtensionsStr = "PDF";

    //                        var allowedExtensions = allowedExtensionsStr.Split(',').ToList();

    //                        if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
    //                        {
    //                            if (fuAddExtraFile.PostedFile.ContentLength >= 0 && fuAddExtraFile.PostedFile.ContentLength < 700000)
    //                            {
    //                                string act_file = System.IO.Path.GetFileName(fuAddExtraFile.FileName);
    //                                DateTime dt = DateTime.Now;
    //                                int mil = dt.Millisecond;
    //                                string fname = objrandom.Next(1000).ToString() + dt.Millisecond.ToString();
    //                                fname += dt.ToString().Replace("/", "");
    //                                fname = fname.ToString().Replace(":", "");
    //                                fname = fname.ToString().Replace(" ", "");
    //                                fname = fname + act_file.Replace(" ", "");


    //                                PDF_XMLExtraDoc += "<pdf  ExtraDocName='" + RemoveSpecialChars(txtExtraDocTitle.Text.Replace("'", "")).Trim() + "' ExtraDocFileName='" + RemoveSpecialChars(fname.Replace("'", "")).Trim() + "'></pdf>";
    //                                fuAddExtraFile.SaveAs(Server.MapPath("~/MDLJobPortal/writereaddata/Documents\\") + RemoveSpecialChars(fname.Replace("'", "")).Trim());

    //                            }
    //                            else
    //                            {
    //                                lbl_msg.Text = "Document Upload File Size Limit Exceeds 700 KB";
    //                                return;
    //                            }
    //                        }
    //                        else
    //                        {
    //                            lbl_msg.Text = "Please select a valid file";
    //                            return;
    //                        }
    //                    }
    //                    else
    //                    {
    //                        lbl_msg.Text = "Please select file";
    //                        return;
    //                    }
    //                }
    //                else
    //                {
    //                    lbl_msg.Text = "Please select document title.";
    //                    return;
    //                }
    //            }
    //            PDF_XMLExtraDoc += "</ROOT>";
    //            #endregion


    //            if (!string.IsNullOrEmpty(PDF_XMLExtraDoc))
    //            {
    //                insertdata[7] = PDF_XMLExtraDoc.Replace("&", "and");
    //            }
    //            else
    //            {
    //                insertdata[7] = DBNull.Value;
    //            }

    //            //
    //            #region update Extra Document Data

    //            HttpFileCollection UpadateExtraDochfc = Request.Files;
    //            Random UpadateExtraDocrandom = new Random();
    //            string pdf_xml_Extradocupdate = "<ROOT>";

    //            for (int Index = 0; Index < gvBindExtraDoc.Rows.Count; Index++)
    //            {
    //                FileUpload fuExtraDocFileName = (FileUpload)gvBindExtraDoc.Rows[Index].FindControl("fuExtraDocFileName");
    //                if (fuExtraDocFileName.HasFile)
    //                {
    //                    if (fuExtraDocFileName.PostedFile.ContentLength >= 0 && fuExtraDocFileName.PostedFile.ContentLength < 700000)
    //                    {
    //                        Label lblExtraDocId = (Label)gvBindExtraDoc.Rows[Index].FindControl("lblExtraDocId");
    //                        Label lblExtraDocName = (Label)gvBindExtraDoc.Rows[Index].FindControl("lblExtraDocName");

    //                        TextBox txtExtraDocName = (TextBox)gvBindExtraDoc.Rows[Index].FindControl("txtExtraDocName");


    //                        string act_file = System.IO.Path.GetFileName(fuExtraDocFileName.FileName);
    //                        DateTime dt = DateTime.Now;
    //                        int mil = dt.Millisecond;
    //                        string fname = objrandom.Next(1000).ToString() + dt.Millisecond.ToString();
    //                        fname += dt.ToString().Replace("/", "");
    //                        fname = fname.ToString().Replace(":", "");
    //                        fname = fname.ToString().Replace(" ", "");
    //                        fname = fname + act_file.Replace(" ", "");


    //                        pdf_xml_Extradocupdate += "<pdf ExtraDocId='" + lblExtraDocId.Text + "' ExtraDocName='" + RemoveSpecialChars(txtExtraDocName.Text.Replace("'", "")).Trim() + "' ExtraDocFileName='" + RemoveSpecialChars(fname.Replace("'", "")).Trim() + "' ></pdf>";
    //                        fuExtraDocFileName.SaveAs(Server.MapPath("~/MDLJobPortal/writereaddata/Documents\\") + RemoveSpecialChars(fname.Replace("'", "")).Trim());
    //                    }
    //                    else
    //                    {
    //                        lbl_msg.Text = "Document Upload File Size Limit Exceeds 700 KB";
    //                        return;
    //                    }
    //                }
    //            }
    //            pdf_xml_Extradocupdate += "</ROOT>";
    //            #endregion
    //            //

    //            if (!string.IsNullOrEmpty(pdf_xml_Extradocupdate))
    //            {
    //                insertdata[8] = pdf_xml_Extradocupdate.Replace("&", "and");
    //            }
    //            else
    //            {
    //                insertdata[8] = DBNull.Value;
    //            }

    //            string succcess = obj_JobUser.Insert_UserDocuments(insertdata);

    //            if (succcess == "1")
    //            {
    //                Response.Redirect("preview.aspx?reg_id=" + Request.QueryString["reg_id"].ToString() + "&id=" + Request.QueryString["id"], false);
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        showError(ex.ToString());
    //    }
    //}

    protected void btn_UploadDocument_Click(object sender, EventArgs e)
    {
        try
        {
            if (Request.QueryString["reg_id"] == null)
                return;

            object[] insertdata = new object[10];
            insertdata[0] = objdal.Decode(Request.QueryString["reg_id"].ToString());
            insertdata[1] = objdal.Decode(Request.QueryString["id"]);

            string basePath = "~/MDLJobPortal/writereaddata/Documents/";
            string PDF_XML = "<ROOT>";

            // ================= MAIN DOCUMENTS =================
            for (int i = 0; i < gvDocuments.Rows.Count; i++)
            {
                Label lblName = (Label)gvDocuments.Rows[i].FindControl("lbl_document_name");
                FileUpload fu = (FileUpload)gvDocuments.Rows[i].FindControl("fuTitleFile");
                Label lblDocId = (Label)gvDocuments.Rows[i].FindControl("lbl_document_Id");
                Label lblDocuments_ID = (Label)gvDocuments.Rows[i].FindControl("lblDocuments_ID");

                if (fu != null && fu.HasFile)
                {
                    try
                    {
                        string storedFile = SecureUploadHelper.SaveFile(
                            fu.PostedFile,
                            Server.MapPath(basePath),
                            new[] { ".pdf" },
                            700
                        );

                        PDF_XML += "<pdf Documents_ID='" + lblDocuments_ID.Text +
                                   "' Id='" + RemoveSpecialChars(lblDocId.Text) +
                                   "' Document_name='" + RemoveSpecialChars(lblName.Text) +
                                   "' Document_file_name='" + storedFile + "'></pdf>";
                    }
                    catch (Exception ex)
                    {
                        lbl_msg.Text = ex.Message;
                        return;
                    }
                }
            }

            PDF_XML += "</ROOT>";
            insertdata[2] = PDF_XML.Replace("&", "and");
            insertdata[3] = IpAddress();

            // ================= ADDITIONAL DOCUMENTS =================
            string PDF_XML_ADD = "<ROOT>";

            for (int i = 0; i < gvAdditionalDocument.Rows.Count; i++)
            {
                TextBox txtTitle = (TextBox)gvAdditionalDocument.Rows[i].FindControl("txtExtraDocTitle");
                FileUpload fu = (FileUpload)gvAdditionalDocument.Rows[i].FindControl("fuAdditionalTitleFile");

                if (fu != null && fu.HasFile)
                {
                    try
                    {
                        string storedFile = SecureUploadHelper.SaveFile(
                            fu.PostedFile,
                            Server.MapPath(basePath),
                            new[] { ".pdf" },
                            700
                        );

                        PDF_XML_ADD += "<pdf ExtraDocName='" +
                            RemoveSpecialChars(txtTitle.Text) +
                            "' ExtraDocFileName='" + storedFile + "'></pdf>";
                    }
                    catch (Exception ex)
                    {
                        lbl_msg.Text = ex.Message;
                        return;
                    }
                }
            }

            PDF_XML_ADD += "</ROOT>";
            insertdata[5] = PDF_XML_ADD.Replace("&", "and");

            // ================= SAVE =================
            string result = obj_JobUser.Insert_UserDocuments(insertdata);

            if (result == "1")
            {
                Response.Redirect(
                    "preview.aspx?reg_id=" + Request.QueryString["reg_id"] +
                    "&id=" + Request.QueryString["id"],
                    false
                );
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

    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    public string RemoveSpecialChars(string str)
    {
        // Create  a string array and add the special characters you want to remove
        string[] chars = new string[] { ",", ".", "/", "!", "@", "#", "$", "%", "^", "*", "'", "\"", ";", "_", "(", ")", ":", "|", "[", "]" };
        //Iterate the number of times based on the String array length.
        return str;
    }

    private void laodDocumentlist()
    {
        try
        {
            DataSet ds_DocumentsId = obj_JobUser.GetDocumentsId(objdal.Decode(Request.QueryString["id"].ToString()));
            if (ds_DocumentsId.Tables[0].Rows.Count > 0)
            {
                string Document_Ids = ds_DocumentsId.Tables[0].Rows[0]["Document_Ids"].ToString();
                DataSet ds = obj_JobUser.GetApprovedDocuments(Document_Ids);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    gvDocuments.DataSource = ds;
                    gvDocuments.DataBind();
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void bindUserDocuments()
    {
        try
        {
            DataSet ds = obj_JobUser.Get_UserDocumentsData(objdal.Decode(Request.QueryString["reg_id"].ToString()));
            if (ds.Tables[0].Rows.Count > 0)
            {
                gvBindUserDocuments.DataSource = ds.Tables[0];
                gvBindUserDocuments.DataBind();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void gvBindUserDocuments_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                //((CheckBox)e.Row.FindControl("allchk")).Attributes.Add("onclick", "javascript:SelectAll('" + ((CheckBox)e.Row.FindControl("allchk")).ClientID + "')");
            }

            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
                || e.Row.RowState == DataControlRowState.Normal
                || e.Row.RowState == DataControlRowState.Selected))
            {
                HtmlAnchor hrefFile = (HtmlAnchor)e.Row.FindControl("hrefFile");
                LinkButton lbtn_userDocument = (LinkButton)e.Row.FindControl("lbtn_userDocument");

                if (!string.IsNullOrEmpty(lbtn_userDocument.Text))
                {
                    hrefFile.HRef = "~/MDLJobPortal/writereaddata/Documents/" + lbtn_userDocument.Text;
                }
                else
                {
                    hrefFile.HRef = lbtn_userDocument.Text;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void gvBindUserDocuments_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            GridViewRow rowSelect = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
            int rowindex = rowSelect.RowIndex;
            FileUpload fuTitleFile1 = (FileUpload)gvBindUserDocuments.Rows[rowindex].FindControl("fuTitleFile1");
            HtmlAnchor hrefFile = (HtmlAnchor)gvBindUserDocuments.Rows[rowindex].FindControl("hrefFile");
            Label lblMaximumSize = (Label)gvBindUserDocuments.Rows[rowindex].FindControl("lblMaximumSize");
            RequiredFieldValidator rfvfuTitleFile1 = (RequiredFieldValidator)gvBindUserDocuments.Rows[rowindex].FindControl("rfvfuTitleFile1");
            rfvfuTitleFile1.Enabled = true;

            hrefFile.Visible = false;
            fuTitleFile1.Visible = true;
            lblMaximumSize.Visible = true;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private string GetUsermstDocumentsId()
    {
        string str = "";
        try
        {
            DataSet ds_Isuser_document = obj_JobUser.Isuser_documentsAvailable(objdal.Decode(Request.QueryString["reg_id"].ToString()));
            if (ds_Isuser_document.Tables[0].Rows.Count > 0)
            {
                int Count = Convert.ToInt32(ds_Isuser_document.Tables[0].Rows.Count.ToString());
                for (int i = 0; i < Count; i++)
                {
                    str += ds_Isuser_document.Tables[0].Rows[i]["Id"].ToString() + ",";
                }
                str = str.TrimEnd(',');
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return str;
    }

    protected void btn_PreviousProcessingFees_Click(object sender, EventArgs e)
    {
        Response.Redirect("Photograph_Signature.aspx?reg_id=" + Request.QueryString["reg_id"].ToString() + "&id=" + Request.QueryString["id"], false);
    }

    protected void gvAdditionalDocument_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void gvAdditionalDocument_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void laodAdditionalDocumentlist()
    {
        try
        {
            DataSet ds_DocumentsId = obj_JobUser.GetDocumentsId(objdal.Decode(Request.QueryString["id"].ToString()));
            if (ds_DocumentsId.Tables[0].Rows.Count > 0)
            {
                string Degree_Ids = ds_DocumentsId.Tables[0].Rows[0]["Degree_ids"].ToString();
                DataSet ds = obj_JobUser.GetSelectedDegreeByIds(Degree_Ids);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    gvAdditionalDocument.DataSource = ds;
                    gvAdditionalDocument.DataBind();
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void bindUserAdditionalDocuments()
    {
        try
        {

            DataSet ds_DocumentsId = obj_JobUser.GetDocumentsId(objdal.Decode(Request.QueryString["id"].ToString()));
            if (ds_DocumentsId.Tables[0].Rows.Count > 0)
            {
                string Degree_Ids = ds_DocumentsId.Tables[0].Rows[0]["AdditionalDocDegree"].ToString();
                //
                string userUG_PGId = "";

                DataSet dsEducational = obj_JobUser.Get_Eduacational_And_ExperienceData(objdal.Decode(Request.QueryString["reg_id"].ToString()));

                if (dsEducational.Tables[0].Rows.Count > 0)
                {
                    if (!string.IsNullOrEmpty(dsEducational.Tables[0].Rows[0]["graduation_name"].ToString()))
                    {
                        string UserDegree = dsEducational.Tables[0].Rows[0]["graduation_name"].ToString();
                        userUG_PGId += UserDegree + ",";
                    }
                    if (!string.IsNullOrEmpty(dsEducational.Tables[0].Rows[0]["post_graduation_name"].ToString()))
                    {
                        string UserPg = dsEducational.Tables[0].Rows[0]["post_graduation_name"].ToString();
                        userUG_PGId += UserPg + ",";
                    }
                }

                userUG_PGId = userUG_PGId.TrimEnd(',');
                string AdditionalDoc1 = "";
                var UG_PGId = userUG_PGId.ToString().Split(',');
                var JobPostDegree_Ids = Degree_Ids.ToString().Split(',');
                var AdditionalDoc = UG_PGId.Intersect(JobPostDegree_Ids);
                foreach (string s in AdditionalDoc)
                {
                    AdditionalDoc1 += s + ",";
                }
                AdditionalDoc1 = AdditionalDoc1.TrimEnd(',');
                if (AdditionalDoc1 != "")
                {
                    #region Logic for Additional Document
                    string regid = objdal.Decode(Request.QueryString["reg_id"].ToString());

                    DataSet ds = obj_JobUser.GetUserAdditionalDoc(AdditionalDoc1, regid);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        gvBindUserAdditionalDocuments.DataSource = ds;
                        gvBindUserAdditionalDocuments.DataBind();
                        //AdditionalDoc1==1,2
                        //ds --1

                        string strDegreeUserTbl = "";
                        string RemainingAddDoc = "";
                        int count = ds.Tables[0].Rows.Count;

                        for (int i = 0; i < count; i++)
                        {
                            strDegreeUserTbl += ds.Tables[0].Rows[i]["Degree_Id"].ToString() + ",";
                        }

                        strDegreeUserTbl = strDegreeUserTbl.TrimEnd(',');

                        var DegreeIDJobPost = AdditionalDoc1.ToString().Split(',');
                        var DegreeIdUserAddDoctbl = strDegreeUserTbl.ToString().Split(',');


                        var listDiffRemainingAddDoc = DegreeIDJobPost.Except(DegreeIdUserAddDoctbl);
                        foreach (string s in listDiffRemainingAddDoc)
                        {
                            RemainingAddDoc += s + ",";
                        }
                        RemainingAddDoc = RemainingAddDoc.TrimEnd(',');

                        //
                        if (RemainingAddDoc != "")
                        {
                            DataSet dsRemainingAddDoc = obj_JobUser.GetSelectedDegreeByIds(RemainingAddDoc);
                            if (dsRemainingAddDoc.Tables[0].Rows.Count > 0)
                            {
                                gvAdditionalDocument.DataSource = dsRemainingAddDoc;
                                gvAdditionalDocument.DataBind();
                            }
                        }
                    }
                    else
                    {
                        DataSet dsAddDoc = obj_JobUser.GetSelectedDegreeByIds(AdditionalDoc1);
                        if (dsAddDoc.Tables[0].Rows.Count > 0)
                        {
                            gvAdditionalDocument.DataSource = dsAddDoc;
                            gvAdditionalDocument.DataBind();
                        }
                        else
                        {

                        }

                    }
                    #endregion
                }
                else
                {
                    DivAddDoc.Visible = false;
                }
            }
            else
            {

            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void gvBindUserAdditionalDocuments_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                //((CheckBox)e.Row.FindControl("allchk")).Attributes.Add("onclick", "javascript:SelectAll('" + ((CheckBox)e.Row.FindControl("allchk")).ClientID + "')");
            }

            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
                || e.Row.RowState == DataControlRowState.Normal
                || e.Row.RowState == DataControlRowState.Selected))
            {
                HtmlAnchor hrefAddtionalFile = (HtmlAnchor)e.Row.FindControl("hrefAddtionalFile");
                LinkButton lbtnAdditionalDoc = (LinkButton)e.Row.FindControl("lbtnAdditionalDoc");

                if (!string.IsNullOrEmpty(lbtnAdditionalDoc.Text))
                {
                    hrefAddtionalFile.HRef = "~/MDLJobPortal/writereaddata/AdditionalDocuments/" + lbtnAdditionalDoc.Text;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void gvBindUserAdditionalDocuments_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            GridViewRow rowSelect = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
            int rowindex = rowSelect.RowIndex;
            FileUpload fuTitleAdditionalFile = (FileUpload)gvBindUserAdditionalDocuments.Rows[rowindex].FindControl("fuTitleAdditionalFile");
            HtmlAnchor hrefAddtionalFile = (HtmlAnchor)gvBindUserAdditionalDocuments.Rows[rowindex].FindControl("hrefAddtionalFile");

            RequiredFieldValidator rfvfuTitleAdditionalFile = (RequiredFieldValidator)gvBindUserAdditionalDocuments.Rows[rowindex].FindControl("rfvfuTitleAdditionalFile");
            rfvfuTitleAdditionalFile.Enabled = true;

            hrefAddtionalFile.Visible = false;
            fuTitleAdditionalFile.Visible = true;

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void bindDocumentUser()
    {
        try
        {
            DataSet ds_DocumentsId = obj_JobUser.GetDocumentsId(objdal.Decode(Request.QueryString["id"].ToString()));
            if (ds_DocumentsId.Tables[0].Rows.Count > 0)
            {
                string Document_Ids = ds_DocumentsId.Tables[0].Rows[0]["Document_Ids"].ToString();
                string regid = objdal.Decode(Request.QueryString["reg_id"].ToString());

                DataSet ds = obj_JobUser.GetDocumentUser(Document_Ids, regid);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    gvBindUserDocuments.DataSource = ds;
                    gvBindUserDocuments.DataBind();

                    string strIdUserDocTbl = "";
                    string RemainingUserDoc = "";
                    int count = ds.Tables[0].Rows.Count;

                    for (int i = 0; i < count; i++)
                    {
                        strIdUserDocTbl += ds.Tables[0].Rows[i]["Id"].ToString() + ",";
                    }

                    strIdUserDocTbl = strIdUserDocTbl.TrimEnd(',');

                    var DocumentIDJobPost = Document_Ids.ToString().Split(',');
                    var IdUserDocTbl = strIdUserDocTbl.ToString().Split(',');

                    var listDiffRemainingDoc = DocumentIDJobPost.Except(IdUserDocTbl);
                    foreach (string s in listDiffRemainingDoc)
                    {
                        RemainingUserDoc += s + ",";
                    }
                    RemainingUserDoc = RemainingUserDoc.TrimEnd(',');

                    if (RemainingUserDoc != "")
                    {
                        DataSet dsRemainingUserDoc = obj_JobUser.GetApprovedDocuments(RemainingUserDoc);
                        if (dsRemainingUserDoc.Tables[0].Rows.Count > 0)
                        {
                            gvDocuments.DataSource = dsRemainingUserDoc;
                            gvDocuments.DataBind();
                        }
                    }
                }
                else
                {
                    DataSet dsRemainingUserDoc = obj_JobUser.GetApprovedDocuments(Document_Ids);
                    if (dsRemainingUserDoc.Tables[0].Rows.Count > 0)
                    {
                        gvDocuments.DataSource = dsRemainingUserDoc;
                        gvDocuments.DataBind();
                    }
                }
            }
            else
            {

            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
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
                DataSet ds_jobApply = obj_JobUser.GetUserData_by_Regid_AND_JobId(insertdata);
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

    //Extra Doc
    protected void GenerateRows(object sender, EventArgs e)
    {
        try
        {
            int InitialRow = 0;
            int Total = 0;
            int numbers = int.Parse(this.txtNumbsers.Text.Trim());
            if (!string.IsNullOrEmpty(hfExtraRowCount.Value.ToString()))
            {
                InitialRow = Convert.ToInt32(hfExtraRowCount.Value.ToString());
            }

            Total = numbers + InitialRow;
            if (Total <= 10)
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("ID", typeof(string));
                dt.Columns.Add("Name", typeof(string));
                dt.Columns.Add("Number", typeof(int));
                for (int i = 0; i < numbers; i++)
                {
                    dt.Rows.Add("", "", null);
                }
                gvExtraDocument.DataSource = dt;
                gvExtraDocument.DataBind();

                lbtnCloseExtraDoc.Visible = true;

                txtNumbsers.Visible = false;
                btnGenerateRow.Visible = false;
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' You can Upload Maximum 10 Document');", true);
                return;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void gvBindExtraDoc_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {

            }

            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
                || e.Row.RowState == DataControlRowState.Normal
                || e.Row.RowState == DataControlRowState.Selected))
            {
                HtmlAnchor hrefExtraFile = (HtmlAnchor)e.Row.FindControl("hrefExtraFile");

                Label lblExtraDocFileName = (Label)e.Row.FindControl("lblExtraDocFileName");
                if (!string.IsNullOrEmpty(lblExtraDocFileName.Text))
                {
                    hrefExtraFile.HRef = "~/MDLJobPortal/writereaddata/Documents/" + lblExtraDocFileName.Text;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void gvBindExtraDoc_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            GridViewRow rowSelect = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
            int rowindex = rowSelect.RowIndex;

            FileUpload fuExtraDocFileName = (FileUpload)gvBindExtraDoc.Rows[rowindex].FindControl("fuExtraDocFileName");
            HtmlAnchor hrefExtraFile = (HtmlAnchor)gvBindExtraDoc.Rows[rowindex].FindControl("hrefExtraFile");
            TextBox txtExtraDocName = (TextBox)gvBindExtraDoc.Rows[rowindex].FindControl("txtExtraDocName");

            Label lblExtraDocName = (Label)gvBindExtraDoc.Rows[rowindex].FindControl("lblExtraDocName");

            RequiredFieldValidator rfvfuExtraDocFileName = (RequiredFieldValidator)gvBindExtraDoc.Rows[rowindex].FindControl("rfvfuExtraDocFileName");
            rfvfuExtraDocFileName.Enabled = true;

            RequiredFieldValidator rfvtxtExtraDocName = (RequiredFieldValidator)gvBindExtraDoc.Rows[rowindex].FindControl("rfvtxtExtraDocName");
            rfvtxtExtraDocName.Enabled = true;

            lblExtraDocName.Visible = false;
            hrefExtraFile.Visible = false;
            fuExtraDocFileName.Visible = true;

            txtExtraDocName.Text = lblExtraDocName.Text.ToString();
            txtExtraDocName.Visible = true;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void bindExtraDocument()
    {
        try
        {
            string where = " Where ";
            where += " tbl_user_Extra_Document.reg_id='" + objdal.Decode(Request.QueryString["reg_id"].ToString()) + "'";
            where += " AND tbl_user_Extra_Document.Del_sts='N' AND tbl_user_Extra_Document.Status='APP' ";
            DataSet ds = obj_JobUser.GetUser_Extra_DocumentDetails(where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                gvBindExtraDoc.DataSource = ds;
                gvBindExtraDoc.DataBind();

                hfExtraRowCount.Value = ds.Tables[0].Rows.Count.ToString();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void IbtnRemove_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            string ExtraDocId = ((ImageButton)sender).CommandArgument.ToString();
            if (!string.IsNullOrEmpty(ExtraDocId))
            {
                string str = obj_JobUser.UpdateExtraDocDeleteStatus(ExtraDocId);
                bindExtraDocument();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void lbtnCloseExtraDoc_Click(object sender, EventArgs e)
    {
        try
        {
            gvExtraDocument.DataSource = null;
            gvExtraDocument.DataBind();
            lbtnCloseExtraDoc.Visible = false;

            txtNumbsers.Text = string.Empty;
            txtNumbsers.Visible = true;
            btnGenerateRow.Visible = true;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
}