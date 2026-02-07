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

public partial class MDLJobPortal2016_control_verify_attestation_form : JobPortalAdminSession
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

            if (ddlUserCategary.SelectedValue.ToString() != "0")
            {
                Where += "   tbl_job_applicants.category='" + ddlUserCategary.SelectedValue.ToString().Trim() + "'  and ";
            }
            Where += " tbl_Job_Applicants.Status='APP' AND  ";
            Where += " tbl_Job_Applicants.Del_Sts='N'  AND ";
            Where += " tbl_Job_Applicants.Id='" + ddlJobList.SelectedValue.ToString() + "' AND ";
            //Where += " tbl_Job_Applicants.PEME_SH_Sts='F'  AND ";
            Where += " tbl_Job_Applicants.UserAttestation_UploadStatus='Y'  AND ";
            Where += " tbl_Job_Applicants.IsCompleted='C'  AND ";
            Where += " tbl_Job_Applicants.IsAccepted='Y'  AND ";
            Where += " tbl_Job_Applicants.sh_final='Y' ";

            DataSet ds = objAdmin.GetApplicantFeesDetails(Where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                gvShortlisted_list.DataSource = ds;
                gvShortlisted_list.DataBind();
                trcategary.Visible = true;
            }
            else
            {
                ddlUserCategary.ClearSelection();
                gvShortlisted_list.DataSource = null;
                gvShortlisted_list.DataBind();
                trcategary.Visible = false;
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

                Label lbluserAttestation_File_Name = (Label)e.Row.FindControl("lbluserAttestation_File_Name");
                HtmlAnchor href_AttestationForm = (HtmlAnchor)e.Row.FindControl("href_AttestationForm");
                Label lblUserAttestation_UploadDate = (Label)e.Row.FindControl("lblUserAttestation_UploadDate");
                Label lblUserAttestation_Verify_Status = (Label)e.Row.FindControl("lblUserAttestation_Verify_Status");

                Label lblIsExecutive = (Label)e.Row.FindControl("lblIsExecutive");
                Label lblregid = (Label)e.Row.FindControl("lblregid");
                Label lblid = (Label)e.Row.FindControl("lblid");
                HtmlAnchor hrefFile = (HtmlAnchor)e.Row.FindControl("hrefFile");

                href_AttestationForm.Visible = true;
                href_AttestationForm.HRef = "ViewAttestationForm.aspx?reg_id=" + objdal.Encode(lblregid.Text.ToString()) + "&id=" + objdal.Encode(lblid.Text.ToString());

                //if (lbluserAttestation_File_Name.Text.ToString().Trim() != "")
                //{
                //    href_AttestationForm.Visible = true;
                //    href_AttestationForm.HRef = "../writereaddata/Documents/" + lbluserAttestation_File_Name.Text.ToString().Trim();
                //}
                //else
                //{
                //    lbluserAttestation_File_Name.Visible = true;
                //    lbluserAttestation_File_Name.Text = "Not Uploaded";
                //}

                //if (lblUserAttestation_UploadDate.Text.ToString() == "" && lblUserAttestation_Verify_Status.Text.ToString() == "")
                //{
                //    lblUserAttestation_UploadDate.Text = "Not Uploaded";
                //    lblUserAttestation_Verify_Status.Text = "Pending";
                //}

                if (lblUserAttestation_Verify_Status.Text.ToString() == "")
                {
                    lblUserAttestation_Verify_Status.Text = "Pending";
                }

                if (lblIsExecutive.Text == "Y")
                {
                    hrefFile.HRef = "preview.aspx?reg_id=" + objdal.Encode(lblregid.Text.ToString()) + "&id=" + objdal.Encode(lblid.Text.ToString());
                }
                else
                {
                    hrefFile.HRef = "PreviewNE.aspx?reg_id=" + objdal.Encode(lblregid.Text.ToString()) + "&id=" + objdal.Encode(lblid.Text.ToString());
                }
                //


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
    protected void btn_AttestationForm_Verify_Click(object sender, EventArgs e)
    {
        try
        {
            string Applicant_ID = strCheckBoxId(gvShortlisted_list);
            Applicant_ID = Applicant_ID.TrimEnd(',').ToString();

            if (!string.IsNullOrEmpty(Applicant_ID.ToString()))
            {
                int i = objdal.ExecNonQuery(" UPDATE dbo_mdl.tbl_Job_Applicants SET UserAttestation_Verify_Status='Approved'  WHERE Applicant_Id in (" + Applicant_ID + ")  ");
                if (i > 0)
                {
                    BindData();
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Green;
                    lblMessage.Text = "Attestation Form Verified Succesfully";
                }
                else
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Red;
                    lblMessage.Text = "Attestation Form Not Verified. ";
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
    protected void btn_Reject_Click(object sender, EventArgs e)
    {
        try
        {
            string Applicant_ID = strCheckBoxId(gvShortlisted_list);
            Applicant_ID = Applicant_ID.TrimEnd(',').ToString();

            if (!string.IsNullOrEmpty(Applicant_ID.ToString()))
            {
                int i = objdal.ExecNonQuery(" UPDATE dbo_mdl.tbl_Job_Applicants SET UserAttestation_Verify_Status='Rejected'  WHERE Applicant_Id in (" + Applicant_ID + ")  ");
                if (i > 0)
                {
                    BindData();
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Green;
                    lblMessage.Text = "Attestation Form Verification Rejected";
                }
                else
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Red;
                    lblMessage.Text = "Attestation Form Verification Not Rejected.";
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

            BindData();
            string Where = "  Where  ";
            Where += " tbl_Job_Applicants.Status='APP' AND  ";
            Where += " tbl_Job_Applicants.Del_Sts='N'  AND ";
            Where += " tbl_Job_Applicants.Id='" + ddlJobList.SelectedValue.ToString() + "' AND ";
            Where += " tbl_Job_Applicants.PEME_SH_Sts='F'  AND ";
            Where += " tbl_Job_Applicants.IsCompleted='C'  AND ";
            Where += " tbl_Job_Applicants.IsAccepted='Y'  AND ";
            Where += " tbl_Job_Applicants.sh_final='Y'";

            if (ddlUserCategary.SelectedValue.ToString() != "0")
            {
                Where += " AND  tbl_Job_Applicants.Category='" + ddlUserCategary.SelectedItem.Text.ToString().Trim() + "'  ";
            }

            DataSet ds = objAdmin.GetApplicantFeesDetails(Where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                gvShortlisted_list.DataSource = ds;
                gvShortlisted_list.DataBind();
                trcategary.Visible = true;
                btn_AttestationForm_Verify.Visible = true;
                btn_Reject.Visible = true;
            }
            else
            {
                gvShortlisted_list.DataSource = null;
                gvShortlisted_list.DataBind();
                btn_AttestationForm_Verify.Visible = false;
                btn_Reject.Visible = false;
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
            Where += " tbl_Job_Applicants.PEME_SH_Sts='F'  AND ";
            Where += " tbl_Job_Applicants.IsCompleted='C'  AND ";
            Where += " tbl_Job_Applicants.IsAccepted='Y'  AND ";
            Where += " tbl_Job_Applicants.sh_final='Y'";

            if (ddlUserCategary.SelectedValue.ToString() != "0")
            {
                Where += " AND  tbl_user_registration.Category='" + ddlUserCategary.SelectedItem.Text.ToString().Trim() + "'  ";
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
                worksheet.Cell(1, 6).Value = "Attestation Form";
                worksheet.Cell(1, 7).Value = "Attestation Form Upload date";
                worksheet.Cell(1, 8).Value = "Verify Status";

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

                    if (ds.Tables[0].Rows[j]["userAttestation_File_Name"].ToString() != "")
                    {
                        worksheet.Cell(iRowCnt, 6).Value = "Uploaded";
                    }
                    else
                    {
                        worksheet.Cell(iRowCnt, 6).Value = "Not Uploaded";
                    }

                    if (ds.Tables[0].Rows[j]["UserAttestation_UploadDate"].ToString() != "")
                    {
                        worksheet.Cell(iRowCnt, 7).Value = ds.Tables[0].Rows[j]["UserAttestation_UploadDate"].ToString();
                    }
                    else
                    {
                        worksheet.Cell(iRowCnt, 7).Value = "Not Uploaded";
                    }
                  
                    if (ds.Tables[0].Rows[j]["UserAttestation_Verify_Status"].ToString() !="")
                    {
                        worksheet.Cell(iRowCnt, 8).Value = ds.Tables[0].Rows[j]["UserAttestation_Verify_Status"].ToString();
                    }
                    else
                    {
                        worksheet.Cell(iRowCnt, 8).Value = "Pending";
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