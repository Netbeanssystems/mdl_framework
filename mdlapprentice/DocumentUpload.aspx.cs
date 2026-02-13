using Com.MDL.Services;
using ServiceProvider;
using System;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class MDLJobPortal2016_DocumentUpload : ApprenticePortalUserSession
{
    #region Object Declaration
    jobportal objdal = new jobportal();
    IApp_User objApp = new App_User();
    #endregion

    #region Page Load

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
                    bindDocumentUser();
                    bindUserAdditionalDocuments();
                }
            }
        }
        #endregion Try end

        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #endregion

    #region BindData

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

    private void bindUserAdditionalDocuments()
    {
        try
        {
            string reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString());
            DataSet dsAdditionalDoc = objApp.App_GetUserInfo_byRegId1(reg_id);

            hf_Person_With_Disability.Value = dsAdditionalDoc.Tables[0].Rows[0]["Person_With_Disability"].ToString();

            if (dsAdditionalDoc.Tables[0].Rows[0]["Person_With_Disability"].ToString() == "Y")
            {
                tr_PWD.Visible = true;
                if (!string.IsNullOrEmpty(dsAdditionalDoc.Tables[0].Rows[0]["Pwd_Certificate"].ToString()))
                {
                    lbl_PWD_Certificate.Text = dsAdditionalDoc.Tables[0].Rows[0]["Pwd_Certificate"].ToString();
                    a_PWD_Certificate.HRef = "~/MDLApprentice/writereaddata/Documents/" + dsAdditionalDoc.Tables[0].Rows[0]["Pwd_Certificate"].ToString();
                    rfv_PWD_Certificate.Enabled = false;
                }
                else
                {
                    a_PWD_Certificate.Visible = false;
                }
            }
            else
            {
                tr_PWD.Visible = false;
            }

            if (!string.IsNullOrEmpty(dsAdditionalDoc.Tables[0].Rows[0]["Relevant_Certificate"].ToString()))
            {
                lbl_Relevant_Certificate.Text = dsAdditionalDoc.Tables[0].Rows[0]["Relevant_Certificate"].ToString();
                a_Relevant.HRef = "~/MDLApprentice/writereaddata/Documents/" + dsAdditionalDoc.Tables[0].Rows[0]["Relevant_Certificate"].ToString();
                rfv_Relevant.Enabled = false;
            }
            else
            {
                a_Relevant.Visible = false;
            }

            if (!string.IsNullOrEmpty(dsAdditionalDoc.Tables[0].Rows[0]["Birth_Certificate"].ToString()))
            {
                lbl_BirthCertificate.Text = dsAdditionalDoc.Tables[0].Rows[0]["Birth_Certificate"].ToString();
                a_BirthCert.HRef = "~/MDLApprentice/writereaddata/Documents/" + dsAdditionalDoc.Tables[0].Rows[0]["Birth_Certificate"].ToString();
                rfvfu_BirthCert.Enabled = false;
            }
            else
            {
                a_BirthCert.Visible = false;
            }
            if (dsAdditionalDoc.Tables[0].Rows[0]["Category"].ToString().Trim() != "General")
            {
                tr_Caste.Visible = true;

                if (!string.IsNullOrEmpty(dsAdditionalDoc.Tables[0].Rows[0]["Caste_Certificate"].ToString()))
                {
                    lbl_CasteCertificate.Text = dsAdditionalDoc.Tables[0].Rows[0]["Caste_Certificate"].ToString();
                    a_CasteCert.HRef = "~/MDLApprentice/writereaddata/Documents/" + dsAdditionalDoc.Tables[0].Rows[0]["Caste_Certificate"].ToString();
                    rfvfu_CasteCert.Enabled = false;
                }
                else
                {
                    a_CasteCert.Visible = false;
                }
            }
            else
            {
                tr_Relevant.Visible = false;
                rfv_Relevant.Enabled = false;
                lbl_Relevant_Certificate.Text = string.Empty;
            }
            if (dsAdditionalDoc.Tables[0].Rows[0]["Category"].ToString().Trim() == "OBC(NCL)")
            {
                tr_NonCreamyLayer.Visible = true;
                if (!string.IsNullOrEmpty(dsAdditionalDoc.Tables[0].Rows[0]["NonCreamyLayerCert"].ToString()))
                {
                    lbl_NonCreamyLayerCert.Text = dsAdditionalDoc.Tables[0].Rows[0]["NonCreamyLayerCert"].ToString();
                    a_NonCreamyLayerCert.HRef = "~/MDLApprentice/writereaddata/Documents/" + dsAdditionalDoc.Tables[0].Rows[0]["NonCreamyLayerCert"].ToString();
                    rfvfu_NonCreamyLayerCert.Enabled = false;
                }
                else
                {
                    a_NonCreamyLayerCert.Visible = false;
                }
            }
            if (dsAdditionalDoc.Tables[0].Rows[0]["IsAFC"].ToString().Trim() == "Y")
            {
                tr_AFC.Visible = true;
                if (!string.IsNullOrEmpty(dsAdditionalDoc.Tables[0].Rows[0]["AFCCert"].ToString()))
                {
                    lblAFC.Text = dsAdditionalDoc.Tables[0].Rows[0]["AFCCert"].ToString();
                    a_AFC.HRef = "~/MDLApprentice/writereaddata/Documents/" + dsAdditionalDoc.Tables[0].Rows[0]["AFCCert"].ToString();
                    rfv_AFC.Enabled = false;
                }
                else
                {
                    a_AFC.Visible = false;
                }
            }
            if (dsAdditionalDoc.Tables[0].Rows[0]["ex_Servicemen"].ToString().Trim() == "Y")
            {
                tr_exservice.Visible = true;
                if (!string.IsNullOrEmpty(dsAdditionalDoc.Tables[0].Rows[0]["ex_Servicemen_Certificate"].ToString()))
                {
                    lblexservice.Text = dsAdditionalDoc.Tables[0].Rows[0]["ex_Servicemen_Certificate"].ToString();
                    a_exservice.HRef = "~/MDLApprentice/writereaddata/Documents/" + dsAdditionalDoc.Tables[0].Rows[0]["ex_Servicemen_Certificate"].ToString();
                    rfv_exservice.Enabled = false;
                }
                else
                {
                    a_exservice.Visible = false;
                }
            }

            if (!string.IsNullOrEmpty(dsAdditionalDoc.Tables[0].Rows[0]["AdditionalDocument1_Name"].ToString()))
            {
                txt_AdditionalDocument1.Text = dsAdditionalDoc.Tables[0].Rows[0]["AdditionalDocument1_Name"].ToString();
            }
            if (!string.IsNullOrEmpty(dsAdditionalDoc.Tables[0].Rows[0]["AdditionalDocument2_Name"].ToString()))
            {
                txt_AdditionalDocument2.Text = dsAdditionalDoc.Tables[0].Rows[0]["AdditionalDocument2_Name"].ToString();
            }

            if (!string.IsNullOrEmpty(dsAdditionalDoc.Tables[0].Rows[0]["AdditionalDocument1_File"].ToString()))
            {
                lblAdditionalDocument1.Text = dsAdditionalDoc.Tables[0].Rows[0]["AdditionalDocument1_File"].ToString();
                a_AdditionalDocument1.HRef = "~/MDLApprentice/writereaddata/Documents/" + dsAdditionalDoc.Tables[0].Rows[0]["AdditionalDocument1_File"].ToString();
            }
            else
            {
                a_AdditionalDocument1.Visible = false;
            }

            if (!string.IsNullOrEmpty(dsAdditionalDoc.Tables[0].Rows[0]["AdditionalDocument2_File"].ToString()))
            {
                lblAdditionalDocument2.Text = dsAdditionalDoc.Tables[0].Rows[0]["AdditionalDocument2_File"].ToString();
                a_AdditionalDocument2.HRef = "~/MDLApprentice/writereaddata/Documents/" + dsAdditionalDoc.Tables[0].Rows[0]["AdditionalDocument2_File"].ToString();
            }
            else
            {
                a_AdditionalDocument2.Visible = false;
            }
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
            DataSet ds_DocumentsId = objApp.App_GetjobpostdatabyId(objdal.Decode(Request.QueryString["id"].ToString()));

            lblJobName.Text = ds_DocumentsId.Tables[0].Rows[0]["Job_title"].ToString();
            if (ds_DocumentsId.Tables[0].Rows.Count > 0)
            {
                string GradEducation_Id = objdal.ExecScal("SELECT Graduation_EducationId FROM  [dbo_mdl].[tbl_App_EducatinalQualification] where reg_id=" + objdal.Decode(Request.QueryString["reg_id"]));
                string ALLDocument_Ids = ds_DocumentsId.Tables[0].Rows[0]["Document_Ids"].ToString();
                string regid = objdal.Decode(Request.QueryString["reg_id"].ToString());
                string Document_Ids = "";

                if (ds_DocumentsId.Tables[0].Rows[0]["GroupId"].ToString() == "4")
                {
                    string[] doc_id = new string[5];
                    doc_id = ALLDocument_Ids.Split(',');
                    for (int i = 0; i < doc_id.Length; i++)
                    {
                        if (doc_id[i].ToString() == "4" || doc_id[i].ToString() == "5")
                        {
                            if (doc_id[i].ToString() == GradEducation_Id)
                            {
                                Document_Ids += doc_id[i] + ",";
                            }
                        }
                        else
                        {
                            Document_Ids += doc_id[i] + ",";
                        }
                    }
                    Document_Ids = Document_Ids.TrimEnd(',');
                }
                else if (ds_DocumentsId.Tables[0].Rows[0]["GroupId"].ToString() == "6")
                {
                    DataSet dsEdu_WorkExp = objApp.App_GET_EduacationalData(objdal.Decode(Request.QueryString["reg_id"].ToString()));
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Institute"].ToString()) && !string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Marks"].ToString()))
                    {
                        Document_Ids = "1,";
                    }
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Institute"].ToString()) &&
                        !string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Marks"].ToString()))
                    {
                        Document_Ids += "2,";
                    }
                    Document_Ids = Document_Ids.TrimEnd(',');
                }
                else if (ds_DocumentsId.Tables[0].Rows[0]["GroupId"].ToString() == "5")
                {
                    DataSet dsEdu_WorkExp = objApp.App_GET_EduacationalData(objdal.Decode(Request.QueryString["reg_id"].ToString()));
                    string[] doc_id = new string[5];
                    doc_id = ALLDocument_Ids.Split(',');
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Institute"].ToString()) &&
                        !string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Marks"].ToString()))
                    {
                        for (int i = 0; i < doc_id.Length; i++)
                        {
                            if (doc_id[i].ToString() == "2")
                            {
                                Document_Ids += "2,";
                            }
                        }
                    }
                    if (dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Trade"].ToString() == "1027")
                    {
                        if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Institute"].ToString()) &&
                            !string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Marks"].ToString()))
                        {
                            for (int i = 0; i < doc_id.Length; i++)
                            {
                                if (doc_id[i].ToString() == "3")
                                {
                                    Document_Ids += "3,";
                                }
                                if (doc_id[i].ToString() == "6")
                                {
                                    Document_Ids += "6,";
                                }
                            }
                            if (dsEdu_WorkExp.Tables[0].Rows[0]["ITI_IsExperience"].ToString() == "Yes")
                            {
                                Document_Ids += "7,";
                            }
                        }
                        Document_Ids = Document_Ids.TrimEnd(',');
                    }
                    else if (dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Trade"].ToString() == "1028")
                    {
                        if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Institute"].ToString()) &&
                            !string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Marks"].ToString()))
                        {
                            for (int i = 0; i < doc_id.Length; i++)
                            {
                                if (doc_id[i].ToString() == "5")
                                {
                                    Document_Ids += "5,";
                                }
                            }
                            if (dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_IsExperience"].ToString() == "Yes")
                            {
                                Document_Ids += "7,";
                            }
                        }
                        Document_Ids = Document_Ids.TrimEnd(',');

                    }
                    else if (dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Trade"].ToString() == "1029")
                    {
                        if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Institute"].ToString()) &&
                            !string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Marks"].ToString()))
                        {
                            for (int i = 0; i < doc_id.Length; i++)
                            {
                                if (doc_id[i].ToString() == "4")
                                {
                                    Document_Ids += "4,";
                                }
                            }
                            if (dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_IsExperience"].ToString() == "Yes")
                            {
                                Document_Ids += "7,";
                            }
                        }
                        Document_Ids = Document_Ids.TrimEnd(',');
                    }
                }
                else if (ds_DocumentsId.Tables[0].Rows[0]["GroupId"].ToString() == "1")
                {
                    DataSet dsEdu_WorkExp = objApp.App_GET_EduacationalData(objdal.Decode(Request.QueryString["reg_id"].ToString()));
                    string[] doc_id = new string[5];
                    doc_id = ALLDocument_Ids.Split(',');
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Institute"].ToString()) &&
                        !string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Marks"].ToString()))
                    {
                        for (int i = 0; i < doc_id.Length; i++)
                        {
                            if (doc_id[i].ToString() == "2")
                            {
                                Document_Ids += "2,";
                            }
                        }
                    }
                    Document_Ids = Document_Ids.TrimEnd(',');
                }
                else if (ds_DocumentsId.Tables[0].Rows[0]["GroupId"].ToString() == "2")
                {
                    DataSet dsEdu_WorkExp = objApp.App_GET_EduacationalData(objdal.Decode(Request.QueryString["reg_id"].ToString()));
                    string[] doc_id = new string[5];
                    doc_id = ALLDocument_Ids.Split(',');
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Institute"].ToString()) &&
                        !string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Marks"].ToString()))
                    {
                        for (int i = 0; i < doc_id.Length; i++)
                        {
                            if (doc_id[i].ToString() == "3")
                            {
                                Document_Ids += "3,";
                            }
                        }
                    }
                    Document_Ids = Document_Ids.TrimEnd(',');
                }
                else
                {
                    DataSet dsEdu_WorkExp = objApp.App_GET_EduacationalData(objdal.Decode(Request.QueryString["reg_id"].ToString()));
                    string[] doc_id = new string[5];
                    doc_id = ALLDocument_Ids.Split(',');
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Institute"].ToString()) &&
                        !string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Marks"].ToString()))
                    {
                        for (int i = 0; i < doc_id.Length; i++)
                        {
                            if (doc_id[i].ToString() == "1")
                            {
                                Document_Ids += "1,";
                            }
                        }
                    }
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Institute"].ToString()) &&
                        !string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Marks"].ToString()))
                    {
                        for (int i = 0; i < doc_id.Length; i++)
                        {
                            if (doc_id[i].ToString() == "2")
                            {
                                Document_Ids += "2,";
                            }
                        }
                    }
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Institute"].ToString()) &&
                        !string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Marks"].ToString()))
                    {
                        for (int i = 0; i < doc_id.Length; i++)
                        {
                            if (doc_id[i].ToString() == "3")
                            {
                                Document_Ids += "3,";
                            }
                        }
                        if (dsEdu_WorkExp.Tables[0].Rows[0]["ITI_IsExperience"].ToString() == "Yes")
                        {
                            Document_Ids += "7,";
                        }
                    }
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Institute"].ToString()) &&
                        !string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Marks"].ToString()))
                    {
                        for (int i = 0; i < doc_id.Length; i++)
                        {
                            if (doc_id[i].ToString() == "4")
                            {
                                Document_Ids += "4,";
                            }
                        }
                        if (dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_IsExperience"].ToString() == "Yes")
                        {
                            Document_Ids += "7,";
                        }
                    }
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Institute"].ToString()) &&
                        !string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Marks"].ToString()))
                    {
                        for (int i = 0; i < doc_id.Length; i++)
                        {
                            if (doc_id[i].ToString() == "5")
                            {
                                Document_Ids += "5,";
                            }
                        }
                        if (dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_IsExperience"].ToString() == "Yes")
                        {
                            Document_Ids += "7,";
                        }
                    }
                    Document_Ids = Document_Ids.TrimEnd(',');
                }

                DataSet ds = objApp.App_GetDocumentUser(Document_Ids, regid);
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
                        DataSet dsRemainingUserDoc = objApp.App_GetApprovedDocuments(RemainingUserDoc);
                        if (dsRemainingUserDoc.Tables[0].Rows.Count > 0)
                        {
                            gvDocuments.DataSource = dsRemainingUserDoc;
                            gvDocuments.DataBind();
                        }
                    }
                }
                else
                {
                    DataSet dsRemainingUserDoc = objApp.App_GetApprovedDocuments(Document_Ids);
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

    private void laodDocumentlist()
    {
        try
        {
            DataSet ds_DocumentsId = objApp.App_GetjobpostdatabyId(objdal.Decode(Request.QueryString["id"].ToString()));
            if (ds_DocumentsId.Tables[0].Rows.Count > 0)
            {
                string Document_Ids = ds_DocumentsId.Tables[0].Rows[0]["Document_Ids"].ToString();
                DataSet ds = objApp.App_GetApprovedDocuments(Document_Ids);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    //gvDocuments.DataSource = ds;
                    //gvDocuments.DataBind();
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
            DataSet ds = objApp.App_Get_UserDocumentsData(objdal.Decode(Request.QueryString["reg_id"].ToString()));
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

    private void ISFormCompleted()
    {
        try
        {
            if (Request.QueryString["reg_id"] != null && Request.QueryString["id"] != null)
            {
                object[] insertdata = new object[5];
                insertdata[0] = objdal.Decode(Request.QueryString["reg_id"].ToString());
                insertdata[1] = objdal.Decode(Request.QueryString["id"]);
                DataSet ds_jobApply = objApp.App_GetUserData_by_Regid_AND_JobId(insertdata);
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

    #endregion

    #region Button Click Event

    //protected void btn_UploadDocument_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        System.Text.RegularExpressions.Regex rx = new System.Text.RegularExpressions.Regex("<[^>]*>");

    //        if (Request.QueryString["reg_id"] != null)
    //        {
    //            object[] insertdata = new object[16];
    //            insertdata[0] = objdal.Decode(Request.QueryString["reg_id"].ToString());
    //            insertdata[1] = objdal.Decode(Request.QueryString["id"]);
    //            HttpFileCollection hfc = Request.Files;
    //            Random objrandom = new Random();

    //            #region update Document Data

    //            HttpFileCollection Upadatehfc = Request.Files;
    //            Random Upadateobjrandom = new Random();
    //            string PDF_XML_UPDATE = "<ROOT>";

    //            for (int Index = 0; Index < gvBindUserDocuments.Rows.Count; Index++)
    //            {
    //                FileUpload fuTitleFile1 = (FileUpload)gvBindUserDocuments.Rows[Index].FindControl("fuTitleFile1");
    //                if (fuTitleFile1.HasFile)
    //                {
    //                    if (fuTitleFile1.PostedFile.ContentLength >= 0 && fuTitleFile1.PostedFile.ContentLength < 700000)
    //                    {
    //                        Label lbl_Documents_ID1 = (Label)gvBindUserDocuments.Rows[Index].FindControl("lbl_Documents_ID1");
    //                        Label lbl_document_Idmaster = (Label)gvBindUserDocuments.Rows[Index].FindControl("lbl_document_Idmaster");
    //                        Label lblUserdocumentName = (Label)gvBindUserDocuments.Rows[Index].FindControl("lblUserdocumentName");
    //                        string act_file = System.IO.Path.GetFileName(fuTitleFile1.FileName);
    //                        DateTime dt = DateTime.Now;
    //                        int mil = dt.Millisecond;
    //                        string fname = objrandom.Next(1000).ToString() + dt.Millisecond.ToString();
    //                        fname += dt.ToString().Replace("/", "");
    //                        fname = fname.ToString().Replace(":", "");
    //                        fname = fname.ToString().Replace(" ", "");
    //                        fname = fname + act_file.Replace(" ", "");
    //                        PDF_XML_UPDATE += "<pdf Documents_ID='" + lbl_Documents_ID1.Text + "' Id='" + RemoveSpecialChars(lbl_document_Idmaster.Text.Replace("'", "")).Trim() + "' Document_name='" + RemoveSpecialChars(lblUserdocumentName.Text.Replace("'", "")).Trim() + "' Document_file_name='" + RemoveSpecialChars(fname.Replace("'", "")).Trim() + "'></pdf>";
    //                        fuTitleFile1.SaveAs(Server.MapPath("~/MDLApprentice/writereaddata/Documents\\") + RemoveSpecialChars(fname.Replace("'", "")).Trim());
    //                    }
    //                    else
    //                    {
    //                        lbl_msg.Text = "Document Upload File Size Limit Exceeds 700 KB";
    //                        return;
    //                    }
    //                }
    //            }
    //            PDF_XML_UPDATE += "</ROOT>";
    //            #endregion

    //            if (!string.IsNullOrEmpty(PDF_XML_UPDATE))
    //            {
    //                insertdata[2] = PDF_XML_UPDATE.Replace("&", "and");
    //            }
    //            else
    //            {
    //                insertdata[2] = DBNull.Value;
    //            }
    //            if (fu_NonCreamyLayerCert.HasFile)
    //            {
    //                if (fu_NonCreamyLayerCert.PostedFile.ContentLength >= 0 && fu_NonCreamyLayerCert.PostedFile.ContentLength < 700000)
    //                {
    //                    string act_file = System.IO.Path.GetFileName(fu_NonCreamyLayerCert.FileName);
    //                    DateTime dt = DateTime.Now;
    //                    int mil = dt.Millisecond;
    //                    string fname = objrandom.Next(1000).ToString() + dt.Millisecond.ToString();
    //                    fname += dt.ToString().Replace("/", "");
    //                    fname = fname.ToString().Replace(":", "");
    //                    fname = fname.ToString().Replace(" ", "");
    //                    fname = fname + act_file.Replace(" ", "");
    //                    fu_NonCreamyLayerCert.SaveAs(Server.MapPath("~/MDLApprentice/writereaddata/Documents\\") + RemoveSpecialChars(fname.Replace("'", "")).Trim());
    //                    insertdata[3] = RemoveSpecialChars(fname.ToString().Replace("'", "")).Trim();
    //                }
    //                else
    //                {
    //                    lbl_msg.Text = "Document Upload File Size Limit Exceeds 700 KB";
    //                    return;
    //                }
    //            }
    //            else
    //            {
    //                if (!string.IsNullOrEmpty(lbl_NonCreamyLayerCert.Text.ToString()))
    //                {
    //                    insertdata[3] = lbl_NonCreamyLayerCert.Text.ToString();
    //                }
    //                else
    //                {
    //                    insertdata[3] = DBNull.Value;
    //                }
    //            }

    //            if (fu_AFC.HasFile)
    //            {
    //                if (fu_AFC.PostedFile.ContentLength >= 0 && fu_AFC.PostedFile.ContentLength < 700000)
    //                {
    //                    string act_file = System.IO.Path.GetFileName(fu_AFC.FileName);
    //                    DateTime dt = DateTime.Now;
    //                    int mil = dt.Millisecond;
    //                    string fname = objrandom.Next(1000).ToString() + dt.Millisecond.ToString();
    //                    fname += dt.ToString().Replace("/", "");
    //                    fname = fname.ToString().Replace(":", "");
    //                    fname = fname.ToString().Replace(" ", "");
    //                    fname = fname + act_file.Replace(" ", "");
    //                    fu_AFC.SaveAs(Server.MapPath("~/MDLApprentice/writereaddata/Documents\\") + RemoveSpecialChars(fname.Replace("'", "")).Trim());
    //                    insertdata[4] = RemoveSpecialChars(fname.ToString().Replace("'", "")).Trim();
    //                }
    //                else
    //                {
    //                    lbl_msg.Text = "Document Upload File Size Limit Exceeds 700 KB";
    //                    return;
    //                }
    //            }
    //            else
    //            {
    //                if (!string.IsNullOrEmpty(lblAFC.Text.ToString()))
    //                {
    //                    insertdata[4] = lblAFC.Text.ToString();
    //                }
    //                else
    //                {
    //                    insertdata[4] = DBNull.Value;
    //                }
    //            }

    //            if (fuAdditionalDocument1.HasFile)
    //            {
    //                if (fuAdditionalDocument1.PostedFile.ContentLength >= 0 && fuAdditionalDocument1.PostedFile.ContentLength < 700000)
    //                {
    //                    string act_file = System.IO.Path.GetFileName(fuAdditionalDocument1.FileName);
    //                    DateTime dt = DateTime.Now;
    //                    int mil = dt.Millisecond;
    //                    string fname = objrandom.Next(1000).ToString() + dt.Millisecond.ToString();
    //                    fname += dt.ToString().Replace("/", "");
    //                    fname = fname.ToString().Replace(":", "");
    //                    fname = fname.ToString().Replace(" ", "");
    //                    fname = fname + act_file.Replace(" ", "");
    //                    fuAdditionalDocument1.SaveAs(Server.MapPath("~/MDLApprentice/writereaddata/Documents\\") + RemoveSpecialChars(fname.Replace("'", "")).Trim());
    //                    insertdata[5] = RemoveSpecialChars(fname.ToString().Replace("'", "")).Trim();

    //                    //insertdata[6] = txt_AdditionalDocument1.Text.ToString();
    //                    insertdata[6] = rx.Replace(txt_AdditionalDocument1.Text.ToString(), "");
    //                }
    //                else
    //                {
    //                    lbl_msg.Text = "Document Upload File Size Limit Exceeds 700 KB";
    //                    return;
    //                }
    //            }
    //            else
    //            {
    //                if (!string.IsNullOrEmpty(lblAdditionalDocument1.Text.ToString()))
    //                {
    //                    insertdata[5] = lblAdditionalDocument1.Text.ToString();
    //                }
    //                else
    //                {
    //                    insertdata[5] = DBNull.Value;
    //                }

    //                if (!string.IsNullOrEmpty(txt_AdditionalDocument1.Text.ToString()))
    //                {
    //                    //insertdata[6] = txt_AdditionalDocument1.Text.ToString();
    //                    insertdata[6] = rx.Replace(txt_AdditionalDocument1.Text.ToString(), "");

    //                }
    //                else
    //                {
    //                    insertdata[6] = DBNull.Value;
    //                }
    //            }

    //            if (fuAdditionalDocument2.HasFile)
    //            {
    //                if (fuAdditionalDocument2.PostedFile.ContentLength >= 0 && fuAdditionalDocument2.PostedFile.ContentLength < 700000)
    //                {
    //                    string act_file = System.IO.Path.GetFileName(fuAdditionalDocument2.FileName);
    //                    DateTime dt = DateTime.Now;
    //                    int mil = dt.Millisecond;
    //                    string fname = objrandom.Next(1000).ToString() + dt.Millisecond.ToString();
    //                    fname += dt.ToString().Replace("/", "");
    //                    fname = fname.ToString().Replace(":", "");
    //                    fname = fname.ToString().Replace(" ", "");
    //                    fname = fname + act_file.Replace(" ", "");
    //                    fuAdditionalDocument2.SaveAs(Server.MapPath("~/MDLApprentice/writereaddata/Documents\\") + RemoveSpecialChars(fname.Replace("'", "")).Trim());
    //                    insertdata[7] = RemoveSpecialChars(fname.ToString().Replace("'", "")).Trim();
    //                    //insertdata[8] = txt_AdditionalDocument2.Text.ToString();
    //                    insertdata[8] = rx.Replace(txt_AdditionalDocument2.Text.ToString(), "");

    //                }
    //                else
    //                {
    //                    lbl_msg.Text = "Document Upload File Size Limit Exceeds 700 KB";
    //                    return;
    //                }
    //            }
    //            else
    //            {
    //                if (!string.IsNullOrEmpty(lblAdditionalDocument2.Text.ToString()))
    //                {
    //                    insertdata[7] = lblAdditionalDocument2.Text.ToString();
    //                }
    //                else
    //                {
    //                    insertdata[7] = DBNull.Value;
    //                }

    //                if (!string.IsNullOrEmpty(txt_AdditionalDocument2.Text.ToString()))
    //                {
    //                    //insertdata[8] = txt_AdditionalDocument2.Text.ToString();
    //                    insertdata[8] = rx.Replace(txt_AdditionalDocument2.Text.ToString(), "");
    //                }
    //                else
    //                {
    //                    insertdata[8] = DBNull.Value;
    //                }
    //            }

    //            #region document data

    //            string PDF_XML = "<ROOT>";

    //            for (int Index = 0; Index < gvDocuments.Rows.Count; Index++)
    //            {
    //                Label lbl_document_name = (Label)gvDocuments.Rows[Index].FindControl("lbl_document_name");
    //                if (!string.IsNullOrEmpty(lbl_document_name.ToString()))
    //                {
    //                    FileUpload fuTitleFile = (FileUpload)gvDocuments.Rows[Index].FindControl("fuTitleFile");
    //                    if (fuTitleFile.HasFile)
    //                    {
    //                        if (fuTitleFile.PostedFile.ContentLength >= 0 && fuTitleFile.PostedFile.ContentLength < 700000)
    //                        {
    //                            Label lblDocuments_ID = (Label)gvDocuments.Rows[Index].FindControl("lblDocuments_ID");
    //                            Label lbl_document_Id = (Label)gvDocuments.Rows[Index].FindControl("lbl_document_Id");
    //                            string act_file = System.IO.Path.GetFileName(fuTitleFile.FileName);
    //                            DateTime dt = DateTime.Now;
    //                            int mil = dt.Millisecond;
    //                            string fname = objrandom.Next(1000).ToString() + dt.Millisecond.ToString();
    //                            fname += dt.ToString().Replace("/", "");
    //                            fname = fname.ToString().Replace(":", "");
    //                            fname = fname.ToString().Replace(" ", "");
    //                            fname = fname + act_file.Replace(" ", "");

    //                            if (!string.IsNullOrEmpty(lblDocuments_ID.Text.ToString()))
    //                            {
    //                                PDF_XML += "<pdf Documents_ID='" + lblDocuments_ID.Text + "' Id='" + RemoveSpecialChars(lbl_document_Id.Text.Replace("'", "")).Trim() + "' Document_name='" + RemoveSpecialChars(lbl_document_name.Text.Replace("'", "")).Trim() + "' Document_file_name='" + RemoveSpecialChars(fname.Replace("'", "")).Trim() + "'></pdf>";
    //                                fuTitleFile.SaveAs(Server.MapPath("~/MDLApprentice/writereaddata/Documents\\") + RemoveSpecialChars(fname.Replace("'", "")).Trim());
    //                            }
    //                            else
    //                            {
    //                                PDF_XML += "<pdf Id='" + RemoveSpecialChars(lbl_document_Id.Text.Replace("'", "")).Trim() + "' Document_name='" + RemoveSpecialChars(lbl_document_name.Text.Replace("'", "")).Trim() + "' Document_file_name='" + RemoveSpecialChars(fname.Replace("'", "")).Trim() + "'></pdf>";
    //                                fuTitleFile.SaveAs(Server.MapPath("~/MDLApprentice/writereaddata/Documents\\") + RemoveSpecialChars(fname.Replace("'", "")).Trim());
    //                            }
    //                        }
    //                        else
    //                        {
    //                            lbl_msg.Text = "Document Upload File Size Limit Exceeds 700 KB";
    //                            return;
    //                        }
    //                    }
    //                    else
    //                    {
    //                        lbl_msg.Text = "Please select file";
    //                    }
    //                }
    //                else
    //                {
    //                    lbl_msg.Text = "Please select document title.";
    //                }
    //            }
    //            PDF_XML += "</ROOT>";
    //            #endregion

    //            if (!string.IsNullOrEmpty(PDF_XML))
    //            {
    //                insertdata[9] = PDF_XML.Replace("&", "and");
    //            }
    //            else
    //            {
    //                insertdata[9] = DBNull.Value;
    //            }

    //            if (fu_BirthCert.HasFile)
    //            {
    //                if (fu_BirthCert.PostedFile.ContentLength >= 0 && fu_BirthCert.PostedFile.ContentLength < 700000)
    //                {
    //                    string act_file = System.IO.Path.GetFileName(fu_BirthCert.FileName);
    //                    DateTime dt = DateTime.Now;
    //                    int mil = dt.Millisecond;
    //                    string fname = objrandom.Next(1000).ToString() + dt.Millisecond.ToString();
    //                    fname += dt.ToString().Replace("/", "");
    //                    fname = fname.ToString().Replace(":", "");
    //                    fname = fname.ToString().Replace(" ", "");
    //                    fname = fname + act_file.Replace(" ", "");
    //                    fu_BirthCert.SaveAs(Server.MapPath("~/MDLApprentice/writereaddata/Documents\\") + RemoveSpecialChars(fname.Replace("'", "")).Trim());
    //                    insertdata[10] = RemoveSpecialChars(fname.ToString().Replace("'", "")).Trim();
    //                }
    //                else
    //                {
    //                    lbl_msg.Text = "Document Upload File Size Limit Exceeds 700 KB";
    //                    return;
    //                }
    //            }
    //            else
    //            {
    //                if (!string.IsNullOrEmpty(lbl_BirthCertificate.Text.ToString()))
    //                {
    //                    insertdata[10] = lbl_BirthCertificate.Text.ToString();
    //                }
    //                else
    //                {
    //                    insertdata[10] = DBNull.Value;
    //                }
    //            }

    //            if (fu_CasteCert.HasFile)
    //            {
    //                if (fu_CasteCert.PostedFile.ContentLength >= 0 && fu_CasteCert.PostedFile.ContentLength < 700000)
    //                {
    //                    string act_file = System.IO.Path.GetFileName(fu_CasteCert.FileName);
    //                    DateTime dt = DateTime.Now;
    //                    int mil = dt.Millisecond;
    //                    string fname = objrandom.Next(1000).ToString() + dt.Millisecond.ToString();
    //                    fname += dt.ToString().Replace("/", "");
    //                    fname = fname.ToString().Replace(":", "");
    //                    fname = fname.ToString().Replace(" ", "");
    //                    fname = fname + act_file.Replace(" ", "");
    //                    fu_CasteCert.SaveAs(Server.MapPath("~/MDLApprentice/writereaddata/Documents\\") + RemoveSpecialChars(fname.Replace("'", "")).Trim());
    //                    insertdata[11] = RemoveSpecialChars(fname.ToString().Replace("'", "")).Trim();
    //                }
    //                else
    //                {
    //                    lbl_msg.Text = "Document Upload File Size Limit Exceeds 700 KB";
    //                    return;
    //                }
    //            }
    //            else
    //            {
    //                if (!string.IsNullOrEmpty(lbl_CasteCertificate.Text.ToString()))
    //                {
    //                    insertdata[11] = lbl_CasteCertificate.Text.ToString();
    //                }
    //                else
    //                {
    //                    insertdata[11] = DBNull.Value;
    //                }
    //            }

    //            insertdata[12] = IpAddress();

    //            #region Relevant certificate

    //            if (fu_Relevant.HasFile)
    //            {
    //                if (fu_Relevant.PostedFile.ContentLength >= 0 && fu_Relevant.PostedFile.ContentLength < 700000)
    //                {
    //                    string act_file = System.IO.Path.GetFileName(fu_Relevant.FileName);
    //                    DateTime dt = DateTime.Now;
    //                    int mil = dt.Millisecond;
    //                    string fname = objrandom.Next(1000).ToString() + dt.Millisecond.ToString();
    //                    fname += dt.ToString().Replace("/", "");
    //                    fname = fname.ToString().Replace(":", "");
    //                    fname = fname.ToString().Replace(" ", "");
    //                    fname = fname + act_file.Replace(" ", "");
    //                    fu_Relevant.SaveAs(Server.MapPath("~/MDLApprentice/writereaddata/Documents\\") + RemoveSpecialChars(fname.Replace("'", "")).Trim());
    //                    insertdata[13] = RemoveSpecialChars(fname.ToString().Replace("'", "")).Trim();
    //                }
    //                else
    //                {
    //                    lbl_msg.Text = "Document Upload File Size Limit Exceeds 700 KB";
    //                    return;
    //                }
    //            }
    //            else
    //            {
    //                if (!string.IsNullOrEmpty(lbl_Relevant_Certificate.Text.ToString()))
    //                {
    //                    insertdata[13] = lbl_Relevant_Certificate.Text.ToString();
    //                }
    //                else
    //                {
    //                    insertdata[13] = DBNull.Value;
    //                }
    //            }

    //            #endregion
    //            if (hf_Person_With_Disability.Value.ToString() == "Y")
    //            {
    //                #region Pwd certificate

    //                if (fu_PWD_Certificate.HasFile)
    //                {
    //                    if (fu_PWD_Certificate.PostedFile.ContentLength >= 0 && fu_PWD_Certificate.PostedFile.ContentLength < 700000)
    //                    {
    //                        string act_file = System.IO.Path.GetFileName(fu_PWD_Certificate.FileName);
    //                        DateTime dt = DateTime.Now;
    //                        int mil = dt.Millisecond;
    //                        string fname = objrandom.Next(1000).ToString() + dt.Millisecond.ToString();
    //                        fname += dt.ToString().Replace("/", "");
    //                        fname = fname.ToString().Replace(":", "");
    //                        fname = fname.ToString().Replace(" ", "");
    //                        fname = fname + act_file.Replace(" ", "");
    //                        fu_PWD_Certificate.SaveAs(Server.MapPath("~/MDLApprentice/writereaddata/Documents\\") + RemoveSpecialChars(fname.Replace("'", "")).Trim());
    //                        insertdata[14] = RemoveSpecialChars(fname.ToString().Replace("'", "")).Trim();
    //                    }
    //                    else
    //                    {
    //                        lbl_msg.Text = "Document Upload File Size Limit Exceeds 700 KB";
    //                        return;
    //                    }
    //                }
    //                else
    //                {
    //                    if (!string.IsNullOrEmpty(lbl_Relevant_Certificate.Text.ToString()))
    //                    {
    //                        insertdata[14] = lbl_PWD_Certificate.Text.ToString();
    //                    }
    //                    else
    //                    {
    //                        insertdata[14] = DBNull.Value;
    //                    }
    //                }

    //                #endregion
    //            }
    //            else
    //            {
    //                insertdata[14] = DBNull.Value;
    //            }

    //            if (fu_exservice.HasFile)
    //            {
    //                if (fu_exservice.PostedFile.ContentLength >= 0 && fu_exservice.PostedFile.ContentLength < 700000)
    //                {
    //                    string act_file = System.IO.Path.GetFileName(fu_exservice.FileName);
    //                    DateTime dt = DateTime.Now;
    //                    int mil = dt.Millisecond;
    //                    string fname = objrandom.Next(1000).ToString() + dt.Millisecond.ToString();
    //                    fname += dt.ToString().Replace("/", "");
    //                    fname = fname.ToString().Replace(":", "");
    //                    fname = fname.ToString().Replace(" ", "");
    //                    fname = fname + act_file.Replace(" ", "");
    //                    fu_exservice.SaveAs(Server.MapPath("~/MDLApprentice/writereaddata/Documents\\") + RemoveSpecialChars(fname.Replace("'", "")).Trim());
    //                    insertdata[15] = RemoveSpecialChars(fname.ToString().Replace("'", "")).Trim();
    //                }
    //                else
    //                {
    //                    lbl_msg.Text = "Document Upload File Size Limit Exceeds 700 KB";
    //                    return;
    //                }
    //            }
    //            else
    //            {
    //                if (!string.IsNullOrEmpty(lblAFC.Text.ToString()))
    //                {
    //                    insertdata[15] = lblAFC.Text.ToString();
    //                }
    //                else
    //                {
    //                    insertdata[15] = DBNull.Value;
    //                }
    //            }

    //            string succcess = objApp.App_Insert_UserDocuments(insertdata);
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

            Regex rx = new Regex("<[^>]*>");
            object[] insertdata = new object[16];

            insertdata[0] = objdal.Decode(Request.QueryString["reg_id"]);
            insertdata[1] = objdal.Decode(Request.QueryString["id"]);

            string docPath = Server.MapPath("~/MDLApprentice/writereaddata/Documents/");
            string PDF_XML_UPDATE = "<ROOT>";

            // ================= UPDATE DOCUMENTS =================
            for (int i = 0; i < gvBindUserDocuments.Rows.Count; i++)
            {
                FileUpload fu = (FileUpload)gvBindUserDocuments.Rows[i].FindControl("fuTitleFile1");
                if (fu != null && fu.HasFile)
                {
                    Label lblDocId = (Label)gvBindUserDocuments.Rows[i].FindControl("lbl_document_Idmaster");
                    Label lblName = (Label)gvBindUserDocuments.Rows[i].FindControl("lblUserdocumentName");
                    Label lblDocuments_ID = (Label)gvBindUserDocuments.Rows[i].FindControl("lbl_Documents_ID1");

                    string storedFile = UploadPdf(fu, docPath);

                    PDF_XML_UPDATE += "<pdf Documents_ID='" + lblDocuments_ID.Text +
                                      "' Id='" + RemoveSpecialChars(lblDocId.Text) +
                                      "' Document_name='" + RemoveSpecialChars(lblName.Text) +
                                      "' Document_file_name='" + storedFile + "'></pdf>";
                }
            }

            PDF_XML_UPDATE += "</ROOT>";
            insertdata[2] = PDF_XML_UPDATE.Replace("&", "and");

            // ================= SINGLE FILES =================
            insertdata[3] = fu_NonCreamyLayerCert.HasFile ? UploadPdf(fu_NonCreamyLayerCert, docPath) : (object)lbl_NonCreamyLayerCert.Text ?? DBNull.Value;
            insertdata[4] = fu_AFC.HasFile ? UploadPdf(fu_AFC, docPath) : (object)lblAFC.Text ?? DBNull.Value;
            insertdata[5] = fuAdditionalDocument1.HasFile ? UploadPdf(fuAdditionalDocument1, docPath) : (object)lblAdditionalDocument1.Text ?? DBNull.Value;
            insertdata[6] = rx.Replace(txt_AdditionalDocument1.Text, "");
            insertdata[7] = fuAdditionalDocument2.HasFile ? UploadPdf(fuAdditionalDocument2, docPath) : (object)lblAdditionalDocument2.Text ?? DBNull.Value;
            insertdata[8] = rx.Replace(txt_AdditionalDocument2.Text, "");

            // ================= MAIN DOCUMENT LIST =================
            string PDF_XML = "<ROOT>";

            for (int i = 0; i < gvDocuments.Rows.Count; i++)
            {
                FileUpload fu = (FileUpload)gvDocuments.Rows[i].FindControl("fuTitleFile");
                if (fu != null && fu.HasFile)
                {
                    Label lblDocId = (Label)gvDocuments.Rows[i].FindControl("lbl_document_Id");
                    Label lblName = (Label)gvDocuments.Rows[i].FindControl("lbl_document_name");

                    string storedFile = UploadPdf(fu, docPath);

                    PDF_XML += "<pdf Id='" + RemoveSpecialChars(lblDocId.Text) +
                               "' Document_name='" + RemoveSpecialChars(lblName.Text) +
                               "' Document_file_name='" + storedFile + "'></pdf>";
                }
            }

            PDF_XML += "</ROOT>";
            insertdata[9] = PDF_XML.Replace("&", "and");

            insertdata[10] = fu_BirthCert.HasFile ? UploadPdf(fu_BirthCert, docPath) : (object)lbl_BirthCertificate.Text ?? DBNull.Value;
            insertdata[11] = fu_CasteCert.HasFile ? UploadPdf(fu_CasteCert, docPath) : (object)lbl_CasteCertificate.Text ?? DBNull.Value;
            insertdata[12] = IpAddress();
            insertdata[13] = fu_Relevant.HasFile ? UploadPdf(fu_Relevant, docPath) : (object)lbl_Relevant_Certificate.Text ?? DBNull.Value;

            insertdata[14] = (hf_Person_With_Disability.Value == "Y" && fu_PWD_Certificate.HasFile)
                                ? UploadPdf(fu_PWD_Certificate, docPath)
                                : DBNull.Value;

            insertdata[15] = fu_exservice.HasFile ? UploadPdf(fu_exservice, docPath) : (object)lblAFC.Text ?? DBNull.Value;

            // ================= SAVE =================
            string result = objApp.App_Insert_UserDocuments(insertdata);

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


    protected void btn_PreviousProcessingFees_Click(object sender, EventArgs e)
    {
        Response.Redirect("Photograph_Signature.aspx?reg_id=" + Request.QueryString["reg_id"].ToString() + "&id=" + Request.QueryString["id"], false);
    }

    #endregion

    #region GridViewEvents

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
                    hrefFile.HRef = "~/MDLApprentice/writereaddata/Documents/" + lbtn_userDocument.Text;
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

    #endregion

    #region Common Functions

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

    public string RemoveSpecialChars(string str)
    {
        // Create  a string array and add the special characters you want to remove
        string[] chars = new string[] { ",", "/", "!", "@", "#", "$", "%", "^", "*", "'", "\"", ";", "_", "(", ")", ":", "|", "[", "]" };
        //Iterate the number of times based on the String array length.

        for (int i = 0; i < chars.Length; i++)
        {
            if (str.Contains(chars[i]))
            {
                str = str.Replace(chars[i], "");
            }
        }

        return str;
    }

    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    #endregion


    private string UploadPdf(FileUpload fu, string serverPath)
    {
        try
        {
            return SecureUploadHelper.SaveFile(
                fu.PostedFile,
                serverPath,
                new[] { ".pdf" },
                700
            );
        }
        catch (Exception ex)
        {
            lbl_msg.Text = ex.Message;
            throw;
        }
    }

}