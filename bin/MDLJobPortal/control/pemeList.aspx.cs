using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using ClosedXML.Excel;
using System.Configuration;
using System.IO;
using System.Web.UI.HtmlControls;

public partial class MDLJobPortal2016_control_pemeList : JobPortalAdminSession
{
    jobportal objdal = new jobportal();
    Job_Admin objAdmin = new Job_Admin();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {

            if (Session["User_id"] == null)
            {
                Response.Redirect("logout.aspx", false);
            }
            if (Session["IsExecutive"].ToString().Trim() == "ADMINEXE")
            {
                ddlCategory.Items.Remove(ddlCategory.Items.FindByValue("N"));
            }
            else if (Session["IsExecutive"].ToString().Trim() == "ADMINNE")
            {
                ddlCategory.Items.Remove(ddlCategory.Items.FindByValue("Y"));
            }

            if (!IsPostBack)
            {
                ddlJobList.Items.Add(new ListItem("Select", "0"));
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }

    protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            lblMessage.Text = "";
            lblMessage.Visible = false;
            ddlJobList.Items.Clear();
            string IsExecutive = ddlCategory.SelectedValue.ToString();
            DataSet dsGetJobList = objAdmin.GetJobListForFinalMeritList(IsExecutive);
            if (dsGetJobList.Tables[0].Rows.Count > 0)
            {
                ddlJobList.Items.Add(new ListItem("Select", "0"));
                foreach (DataRow dr in dsGetJobList.Tables[0].Rows)
                {
                    ddlJobList.Items.Add(new ListItem(dr["Job_title"].ToString(), dr["Id"].ToString()));
                }
            }
            else
            {
                ddlJobList.Items.Add(new ListItem("Select", "0"));
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }


    protected void btnManual_Click(object sender, EventArgs e)
    {
        try
        {
            ddlUserCategary.ClearSelection();
            BindData();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void BindData()
    {
        try
        {
            string Where = "  Where  ";


            Where += " tbl_Job_Applicants.Status='APP' AND  ";
            Where += " tbl_Job_Applicants.Del_Sts='N'  AND ";
            Where += " tbl_Job_Applicants.Id='" + ddlJobList.SelectedValue.ToString() + "' AND ";
            Where += " tbl_Job_Applicants.sh_final='Y'";

            DataSet ds = objAdmin.GetApplicantFeesDetails(Where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                gvShortlisted_list.DataSource = ds;
                gvShortlisted_list.DataBind();
                trcategary.Visible = true;
                lblMessage.Visible = false;
            }
            else
            {
                gvShortlisted_list.DataSource = null;
                gvShortlisted_list.DataBind();
                //lblMessage.Visible = true;
                //lblMessage.ForeColor = Color.Red;
                //lblMessage.Text = "Records Not Found";
                trcategary.Visible = false;
                lblMessage.Visible = false;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void gvShortlisted_list_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
                    || e.Row.RowState == DataControlRowState.Normal
                    || e.Row.RowState == DataControlRowState.Selected))
            {
                Label lbl_ShortlistedForFinal = (Label)e.Row.FindControl("lbl_ShortlistedForFinal");
                Label lblPolice_VerificationFile = (Label)e.Row.FindControl("lblPolice_VerificationFile");
                HtmlAnchor hrefPEME_File = (HtmlAnchor)e.Row.FindControl("hrefPEME_File");
                HtmlAnchor hrefPolice_VerificationFile = (HtmlAnchor)e.Row.FindControl("hrefPolice_VerificationFile");
                CheckBox selectchk = (CheckBox)e.Row.FindControl("selectchk");
                Label lblPEME_Date = (Label)e.Row.FindControl("lblPEME_Date");
                Label lblPEME_Doc_Verify_Sts = (Label)e.Row.FindControl("lblPEME_Doc_Verify_Sts");
                Label lblPEME_Date_2 = (Label)e.Row.FindControl("lblPEME_Date_2");
                Label lblPEME_Date_3 = (Label)e.Row.FindControl("lblPEME_Date_3");
                Label lblIsExecutive = (Label)e.Row.FindControl("lblIsExecutive");
                Label lblregid = (Label)e.Row.FindControl("lblregid");
                Label lblid = (Label)e.Row.FindControl("lblid");
                HtmlAnchor hrefFile = (HtmlAnchor)e.Row.FindControl("hrefFile");
                //
                Label lblPEME_upload_u_date = (Label)e.Row.FindControl("lblPEME_upload_u_date");
                Label lblPEME_upload_u_sts = (Label)e.Row.FindControl("lblPEME_upload_u_sts");

                Label lblUserAttestation_Verify_Status = (Label)e.Row.FindControl("lblUserAttestation_Verify_Status");

                if (lblPEME_upload_u_sts.Text == "N")
                {
                    hrefPEME_File.Visible = false;
                    lblPEME_upload_u_date.Visible = true;
                    lblPEME_upload_u_date.Text = "PEME form not uploaded";

                }
                else if (lblPEME_upload_u_sts.Text == "Y")
                {
           
                    hrefPEME_File.Visible = true;
                    hrefPEME_File.HRef = "PEME_Preview.aspx?reg_id=" + objdal.Encode(lblregid.Text.ToString()) + "&id=" + objdal.Encode(lblid.Text.ToString());
                    lblPEME_upload_u_date.Visible = true;
                    lblPEME_upload_u_date.Text = " <br/> Form submitted on " + lblPEME_upload_u_date.Text;
                }
                //
                if (lblIsExecutive.Text == "Y")
                {
                    hrefFile.HRef = "preview.aspx?reg_id=" + objdal.Encode(lblregid.Text.ToString()) + "&id=" + objdal.Encode(lblid.Text.ToString());
                }
                else
                {
                    hrefFile.HRef = "PreviewNE.aspx?reg_id=" + objdal.Encode(lblregid.Text.ToString()) + "&id=" + objdal.Encode(lblid.Text.ToString());
                }
                //


                if (lblPEME_Date_2.Text=="")
                {
                    lblPEME_Date_2.Text = "NA";
                }
                if (lblPEME_Date_3.Text == "")
                {
                    lblPEME_Date_3.Text = "NA";
                }
                if (lbl_ShortlistedForFinal.Text.ToString().Trim() == "Y")
                {
                    lbl_ShortlistedForFinal.Text = "Shortlisted For PEME";
                }
                else
                {
                    lbl_ShortlistedForFinal.Text = "Pending";
                }
                if (lblPolice_VerificationFile.Text.ToString().Trim() != "")
                {
                    hrefPolice_VerificationFile.Visible = true;
                    lblPolice_VerificationFile.Visible = false;
                    hrefPolice_VerificationFile.HRef = "../writereaddata/Documents/" + lblPolice_VerificationFile.Text.ToString().Trim();
                }
                else
                {
                    hrefPolice_VerificationFile.Visible = false;
                    lblPolice_VerificationFile.Visible = true;
                    lblPolice_VerificationFile.Text = "Not Uploaded";
                }
                if (lblPEME_Doc_Verify_Sts.Text.ToString().Trim() == "Y")
                {
                    lblPEME_Doc_Verify_Sts.ForeColor = Color.Green;
                    lblPEME_Doc_Verify_Sts.Attributes.Add("style", "font-weight: bold;");
                    Label lblPEME_Doc_Verify_date = (Label)e.Row.FindControl("lblPEME_Doc_Verify_date");
                    lblPEME_Doc_Verify_Sts.Text = " PEME Form Verified on " + lblPEME_Doc_Verify_date.Text.ToString()+ "<br/><br/>";
                }
                else
                {
                    lblPEME_Doc_Verify_Sts.Text = " PEME Form Not Verified.<br/><br/>";
                }

                //if (lblUserAttestation_Verify_Status.Text.ToString().Trim() == "Y")
                //{
                //    lblUserAttestation_Verify_Status.ForeColor = Color.Green;
                //    lblUserAttestation_Verify_Status.Attributes.Add("style", "font-weight: bold;");
                
                //    Label lblUserAttestation_UploadDate = (Label)e.Row.FindControl("lblUserAttestation_UploadDate");
                //    lblUserAttestation_Verify_Status.Text = " Attestation Form Verified on <br/>" + lblUserAttestation_UploadDate.Text.ToString() + "<br/>";
                //}
                //else
                //{
                //    lblUserAttestation_Verify_Status.Text = " Attestation Form Not Verified.<br/>";
                //}
                

                //Label lblPEME_File = (Label)e.Row.FindControl("lblPEME_File");
                //if (lblPEME_File.Text.ToString().Trim() != "")
                //{
                //    hrefPEME_File.Visible = true;
                //    lblPEME_File.Visible = false;
                //    hrefPEME_File.HRef = "../writereaddata/Documents/" + lblPEME_File.Text.ToString().Trim();
                //}
                //else
                //{
                //    hrefPEME_File.Visible = false;
                //    lblPEME_File.Visible = true;
                //    lblPEME_File.Text = "Not Uploaded";
                //    lblPEME_Date.Text = "NA";
                //}
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private string strCheckBoxId(GridView dgName)
    {
        string id = "";
        try
        {
            int Count = dgName.Rows.Count;
            int ch = 0;
            foreach (GridViewRow dg in dgName.Rows)
            {
                CheckBox chk = (CheckBox)dg.FindControl("selectchk");
                if (chk.Checked)
                {
                    ch++;
                    if (id.Equals(""))
                    {
                        Label lbl_id = (Label)dg.FindControl("lblApplicantID");
                        string p_id = lbl_id.Text;
                        id = "" + p_id + "";
                    }
                    else
                    {
                        Label lbl_id = (Label)dg.FindControl("lblApplicantID");
                        string p_id = lbl_id.Text;
                        id = id + "," + p_id + "";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return id;
    }

    protected void btnPEMEDocVerify_Click(object sender, EventArgs e)
    {
        try
        {
            string Applicant_ID = strCheckBoxId(gvShortlisted_list);
            Applicant_ID = Applicant_ID.TrimEnd(',').ToString();

            if (!string.IsNullOrEmpty(Applicant_ID.ToString()))
            {
                int i = objdal.ExecNonQuery(" UPDATE dbo_mdl.tbl_Job_Applicants SET PEME_Doc_Verify_Sts='Y', PEME_Doc_Verify_date=getdate()  WHERE Applicant_Id in (" + Applicant_ID + ")   ");
                if (i > 0)
                {
                    BindData();
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Green;
                    lblMessage.Text = " PEME Document Verified Succesfully ";
                }
                else
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Red;
                    lblMessage.Text = "PEME Document Not Verify because Candidate not uploaded PEME Document ";
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('Please select first checkboxes');", true);
                return;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    //
    protected void btn_Re_Invite_Click(object sender, EventArgs e)
    {
        try
        {
            string Applicant_ID = strCheckBoxId(gvShortlisted_list);
            Applicant_ID = Applicant_ID.TrimEnd(',').ToString();

            if (!string.IsNullOrEmpty(Applicant_ID.ToString()))
            {
                int i = objdal.ExecNonQuery(" UPDATE dbo_mdl.tbl_Job_Applicants SET Re_Invite_PEME_Notification='Y', Re_Invite_PEME_Sts='Y'  WHERE Applicant_Id in (" + Applicant_ID + ")  AND  PEME_File!=''  AND PEME_Exam_Attendance='N' AND PEME_Re_Invite_Count !='2' AND PEME_SH_Sts='H' ");
                if (i > 0)
                {
                    BindData();
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Green;
                    lblMessage.Text = " Candidate Re-Invite status Updated Succesfully ";
                }
                else
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Red;
                    lblMessage.Text = " Candidate Re-Invite status Not Updated ";
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('Please select first checkboxes');", true);
                return;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    //

    protected void imgbtnShortlisted_Click(object sender, EventArgs e)
    {
        try
        {
            if (ddlCategory.SelectedValue.ToString() != "0" && ddlJobList.SelectedValue.ToString() != "0")
            {
                object[] Data = new object[5];
                Data[0] = ddlJobList.SelectedValue.ToString();
                Data[1] = "Y";

                DataSet ds = objAdmin.GetShortlistedApplicantForFinal(Data);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    #region Logic

                    string path = Server.MapPath(ConfigurationManager.AppSettings["UploadFilePath"].ToString()) + "ShortlistedForFinalList.xlsx";
                    File.Delete(path);

                    var workbook = new XLWorkbook();
                    var worksheet = workbook.Worksheets.Add("Sheet1");
                    var cols = worksheet.Columns();
                    cols.Width = 18;
                    worksheet.Cell(1, 1).Style.Font.Bold = true;
                    worksheet.Cell(1, 2).Style.Font.Bold = true;
                    worksheet.Cell(1, 3).Style.Font.Bold = true;
                    worksheet.Cell(1, 4).Style.Font.Bold = true;
                    worksheet.Cell(1, 5).Style.Font.Bold = true;
                    worksheet.Cell(1, 6).Style.Font.Bold = true;
                    worksheet.Cell(1, 7).Style.Font.Bold = true;
                    worksheet.Cell(1, 8).Style.Font.Bold = true;
                    worksheet.Cell(1, 9).Style.Font.Bold = true;
                    worksheet.Cell(1, 10).Style.Font.Bold = true;
                    worksheet.Cell(1, 11).Style.Font.Bold = true;
                    worksheet.Cell(1, 12).Style.Font.Bold = true;
                    worksheet.Cell(1, 13).Style.Font.Bold = true;

                    worksheet.Cell(1, 1).Value = "Registration No";
                    worksheet.Cell(1, 2).Value = "Job Registration No";
                    worksheet.Cell(1, 3).Value = "User Name";
                    worksheet.Cell(1, 4).Value = "Date of Birth";
                    worksheet.Cell(1, 5).Value = "Gender";
                    worksheet.Cell(1, 6).Value = "Email ID";
                    worksheet.Cell(1, 7).Value = "Alternate Email ID";
                    worksheet.Cell(1, 8).Value = "Mobile No";
                    worksheet.Cell(1, 9).Value = "Marital Status";
                    worksheet.Cell(1, 10).Value = "Nationality";
                    worksheet.Cell(1, 11).Value = "Religion";
                    worksheet.Cell(1, 12).Value = "Category";
                    worksheet.Cell(1, 13).Value = "Status";

                    int iRowCnt = 2;
                    for (int j = 0; j < ds.Tables[0].Rows.Count; j++)
                    {
                        worksheet.Cell(iRowCnt, 1).Value = ds.Tables[0].Rows[j]["Unique_reg_Id"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 2).Value = ds.Tables[0].Rows[j]["Job_reg_No"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 3).Value = ds.Tables[0].Rows[j]["Name"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 4).Value = ds.Tables[0].Rows[j]["date_of_birth"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 5).Value = ds.Tables[0].Rows[j]["gender"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 6).Value = ds.Tables[0].Rows[j]["primary_email"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 7).Value = ds.Tables[0].Rows[j]["alternate_email"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 8).Value = ds.Tables[0].Rows[j]["mobile_no"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 9).Value = ds.Tables[0].Rows[j]["Marital_Status"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 10).Value = ds.Tables[0].Rows[j]["Nationality"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 11).Value = ds.Tables[0].Rows[j]["Religion"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 12).Value = ds.Tables[0].Rows[j]["Category"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 13).Value = ds.Tables[0].Rows[j]["Status"].ToString().Trim();
                        iRowCnt = iRowCnt + 1;
                    }

                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment;filename=ShortlistedForFinalList.xlsx");
                    workbook.SaveAs(path);
                    Response.TransmitFile(path);
                    Response.End();

                    #endregion
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' No Data Found.');", true);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void imgbtnNotShortlisted_Click(object sender, EventArgs e)
    {
        try
        {
            if (ddlCategory.SelectedValue.ToString() != "0" && ddlJobList.SelectedValue.ToString() != "0")
            {
                object[] Data = new object[5];
                Data[0] = ddlJobList.SelectedValue.ToString();
                Data[1] = "N";

                DataSet ds = objAdmin.GetShortlistedApplicantForFinal(Data);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    #region Logic

                    string path = Server.MapPath(ConfigurationManager.AppSettings["UploadFilePath"].ToString()) + "NotShortlistedForFinalList.xlsx";
                    File.Delete(path);

                    var workbook = new XLWorkbook();
                    var worksheet = workbook.Worksheets.Add("Sheet1");
                    var cols = worksheet.Columns();
                    cols.Width = 18;
                    worksheet.Cell(1, 1).Style.Font.Bold = true;
                    worksheet.Cell(1, 2).Style.Font.Bold = true;
                    worksheet.Cell(1, 3).Style.Font.Bold = true;
                    worksheet.Cell(1, 4).Style.Font.Bold = true;
                    worksheet.Cell(1, 5).Style.Font.Bold = true;
                    worksheet.Cell(1, 6).Style.Font.Bold = true;
                    worksheet.Cell(1, 7).Style.Font.Bold = true;
                    worksheet.Cell(1, 8).Style.Font.Bold = true;
                    worksheet.Cell(1, 9).Style.Font.Bold = true;
                    worksheet.Cell(1, 10).Style.Font.Bold = true;
                    worksheet.Cell(1, 11).Style.Font.Bold = true;
                    worksheet.Cell(1, 12).Style.Font.Bold = true;
                    worksheet.Cell(1, 13).Style.Font.Bold = true;

                    worksheet.Cell(1, 1).Value = "Registration No";
                    worksheet.Cell(1, 2).Value = "Job Registration No";
                    worksheet.Cell(1, 3).Value = "User Name";
                    worksheet.Cell(1, 4).Value = "Date of Birth";
                    worksheet.Cell(1, 5).Value = "Gender";
                    worksheet.Cell(1, 6).Value = "Email ID";
                    worksheet.Cell(1, 7).Value = "Alternate Email ID";
                    worksheet.Cell(1, 8).Value = "Mobile No";
                    worksheet.Cell(1, 9).Value = "Marital Status";
                    worksheet.Cell(1, 10).Value = "Nationality";
                    worksheet.Cell(1, 11).Value = "Religion";
                    worksheet.Cell(1, 12).Value = "Category";
                    worksheet.Cell(1, 13).Value = "Status";

                    int iRowCnt = 2;
                    for (int j = 0; j < ds.Tables[0].Rows.Count; j++)
                    {
                        worksheet.Cell(iRowCnt, 1).Value = ds.Tables[0].Rows[j]["Unique_reg_Id"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 2).Value = ds.Tables[0].Rows[j]["Job_reg_No"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 3).Value = ds.Tables[0].Rows[j]["Name"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 4).Value = ds.Tables[0].Rows[j]["date_of_birth"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 5).Value = ds.Tables[0].Rows[j]["gender"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 6).Value = ds.Tables[0].Rows[j]["primary_email"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 7).Value = ds.Tables[0].Rows[j]["alternate_email"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 8).Value = ds.Tables[0].Rows[j]["mobile_no"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 9).Value = ds.Tables[0].Rows[j]["Marital_Status"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 10).Value = ds.Tables[0].Rows[j]["Nationality"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 11).Value = ds.Tables[0].Rows[j]["Religion"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 12).Value = ds.Tables[0].Rows[j]["Category"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 13).Value = ds.Tables[0].Rows[j]["Status"].ToString().Trim();
                        iRowCnt = iRowCnt + 1;
                    }

                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment;filename=NotShortlistedForFinalList.xlsx");
                    workbook.SaveAs(path);
                    Response.TransmitFile(path);
                    Response.End();

                    #endregion
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' No Data Found.');", true);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void ddlUserCategary_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string Where = "  Where  ";
            Where += " tbl_Job_Applicants.Status='APP' AND  ";
            Where += " tbl_Job_Applicants.Del_Sts='N'  AND ";
            Where += " tbl_Job_Applicants.Id='" + ddlJobList.SelectedValue.ToString() + "' AND ";
            Where += " tbl_Job_Applicants.sh_final='Y'";

            if (ddlUserCategary.SelectedValue.ToString() != "0")
            {
                Where += " AND   tbl_Job_Applicants.Category='" + ddlUserCategary.SelectedItem.Text.ToString().Trim() + "'  ";
            }

            DataSet ds = objAdmin.GetApplicantFeesDetails(Where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                gvShortlisted_list.DataSource = ds;
                gvShortlisted_list.DataBind();
                trcategary.Visible = true;
                //btnPEMEDocVerify.Visible = true;
            }
            else
            {
                gvShortlisted_list.DataSource = null;
                gvShortlisted_list.DataBind();


                //btnPEMEDocVerify.Visible = false;
                trcategary.Visible = false;
                //lblMessage.Visible = true;
                //lblMessage.ForeColor = Color.Red;
                //lblMessage.Text = "Records Not Found";
                //trcategary.Visible = false;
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

    protected void lbtn_download_excel_Click(object sender, EventArgs e)
    {
        try
        {
            checkMemberSession();
            string Where = "  Where  ";
            Where += " tbl_Job_Applicants.Status='APP' AND  ";
            Where += " tbl_Job_Applicants.Del_Sts='N'  AND ";
            Where += " tbl_Job_Applicants.Id='" + ddlJobList.SelectedValue.ToString() + "' AND ";
            Where += " tbl_Job_Applicants.sh_final='Y'";

            if (ddlUserCategary.SelectedValue.ToString() != "0")
            {
                Where += " AND  tbl_Job_Applicants.Category='" + ddlUserCategary.SelectedItem.Text.ToString().Trim() + "'  ";
            }

            DataSet ds = objAdmin.GetApplicantFeesDetails(Where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                #region Logic

                string path = Server.MapPath(ConfigurationManager.AppSettings["UploadFilePath"].ToString()) + "ShortlistedForFinalList.xlsx";
                File.Delete(path);

                var workbook = new XLWorkbook();
                var worksheet = workbook.Worksheets.Add("Sheet1");
                var cols = worksheet.Columns();
                cols.Width = 18;
                worksheet.Cell(1, 1).Style.Font.Bold = true;
                worksheet.Cell(1, 2).Style.Font.Bold = true;
                worksheet.Cell(1, 3).Style.Font.Bold = true;
                worksheet.Cell(1, 4).Style.Font.Bold = true;
                worksheet.Cell(1, 5).Style.Font.Bold = true;
                worksheet.Cell(1, 6).Style.Font.Bold = true;
                worksheet.Cell(1, 7).Style.Font.Bold = true;
                worksheet.Cell(1, 8).Style.Font.Bold = true;
                worksheet.Cell(1, 9).Style.Font.Bold = true;
                worksheet.Cell(1, 10).Style.Font.Bold = true;
                

                worksheet.Cell(1, 1).Value = "Sr.No";
                worksheet.Cell(1, 2).Value = "Candidate Full Name";
                worksheet.Cell(1, 3).Value = "Job Registration Number";
                worksheet.Cell(1, 4).Value = "Category";
                worksheet.Cell(1, 5).Value = "Gender";
                worksheet.Cell(1, 6).Value = "Shortlisted for PEME Exam";
                worksheet.Cell(1, 7).Value = "PEME FORM";
                worksheet.Cell(1, 8).Value = "Police Verification";
                worksheet.Cell(1, 9).Value = "PEME Exam Date";
                worksheet.Cell(1, 10).Value = "Document Verify Status";
                

                int iRowCnt = 2;
                for (int j = 0; j < ds.Tables[0].Rows.Count; j++)
                {
                    int Index1 = j + 1;
                    string FullName = ds.Tables[0].Rows[j]["salutation"].ToString() + " " + ds.Tables[0].Rows[j]["first_name"].ToString() + " " + ds.Tables[0].Rows[j]["middle_name"].ToString() + " " + ds.Tables[0].Rows[j]["last_name"].ToString();
                    worksheet.Cell(iRowCnt, 1).Value = Index1;
                    worksheet.Cell(iRowCnt, 2).Value = FullName;
                    worksheet.Cell(iRowCnt, 3).Value = ds.Tables[0].Rows[j]["Job_reg_No"].ToString().Trim();
                    worksheet.Cell(iRowCnt, 4).Value = ds.Tables[0].Rows[j]["Category"].ToString().Trim();
                    worksheet.Cell(iRowCnt, 5).Value = ds.Tables[0].Rows[j]["gender"].ToString().Trim();
                    worksheet.Cell(iRowCnt, 6).Value = "Shortlisted For PEME";

                    if (ds.Tables[0].Rows[j]["PEME_File"].ToString() !="")
                    {
                        worksheet.Cell(iRowCnt, 7).Value = "Uploaded";
                    }
                    else
                    {
                        worksheet.Cell(iRowCnt, 7).Value = "Not Uploaded";
                    }

                    if (ds.Tables[0].Rows[j]["Police_VerificationFile"].ToString() != "")
                    {
                        worksheet.Cell(iRowCnt, 8).Value = "Uploaded";
                    }
                    else
                    {
                        worksheet.Cell(iRowCnt, 8).Value = "Not Uploaded";
                    }
                    worksheet.Cell(iRowCnt, 9).Value = ds.Tables[0].Rows[j]["PEME_Date"].ToString().Trim();
                    if (ds.Tables[0].Rows[j]["PEME_Doc_Verify_Sts"].ToString() == "Y")
                    {
                        worksheet.Cell(iRowCnt, 10).Value = "Yes";
                    }
                    else
                    {
                        worksheet.Cell(iRowCnt, 10).Value = "No";
                    }

                    iRowCnt = iRowCnt + 1;
                }

                Response.Clear();
                Response.Buffer = true;
                Response.Charset = "";
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment;filename=Final_Shortlist.xlsx");
                workbook.SaveAs(path);
                Response.TransmitFile(path);
                Response.End();

                #endregion
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' No Data Found.');", true);
                return;
            }


        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void checkMemberSession()
    {
        try
        {
            if (Session["User_id"] == null)
            {
                Response.Redirect("logout.aspx", false);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

}