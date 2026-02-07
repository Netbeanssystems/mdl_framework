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
using System.Web;
using System.Text;
public partial class MDLJobPortal2016_control_travelling_alloance_list : JobPortalAdminSession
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
    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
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
            DataSet ds = objAdmin.GetApplicantFeesDetails(WhereClasue());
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
                ddlTravellingAlloanceStatus.ClearSelection();
                ddlUserCategary.ClearSelection();
                trcategary.Visible = false;
             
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
 
    protected void ddlUserCategary_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DataSet ds = objAdmin.GetApplicantFeesDetails(WhereClasue());
            if (ds.Tables[0].Rows.Count > 0)
            {
                gvShortlisted_list.DataSource = ds;
                gvShortlisted_list.DataBind();
                trcategary.Visible = true;
                btnTA_Reject.Visible = true;
                btnTA_Approve.Visible = true;
                lblMessage.Visible = false;
            }
            else
            {
                gvShortlisted_list.DataSource = null;
                gvShortlisted_list.DataBind();
                //btnTA_Reject.Visible = false;
                //btnTA_Approve.Visible = false;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void lbtn_download_excel_Click(object sender, EventArgs e)
    {
        try
        {
            checkMemberSession();
            DataSet ds = objAdmin.GetApplicantFeesDetails(WhereClasue());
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

                worksheet.Cell(1, 1).Value = "Sr.No";
                worksheet.Cell(1, 2).Value = "Job Registration Number";
                worksheet.Cell(1, 3).Value = "Candidate Full Name";
                worksheet.Cell(1, 4).Value = "Category";
                worksheet.Cell(1, 5).Value = "Gender";
                worksheet.Cell(1, 6).Value = "Final Shortlist Status";
                worksheet.Cell(1, 7).Value = "Travelling Allowance Form";
                worksheet.Cell(1, 8).Value = "Travelling Allowance Status";

                int iRowCnt = 2;
                for (int j = 0; j < ds.Tables[0].Rows.Count; j++)
                {
                    int Index1 = j + 1;
                    string FullName = ds.Tables[0].Rows[j]["salutation"].ToString() + " " + ds.Tables[0].Rows[j]["first_name"].ToString() + " " + ds.Tables[0].Rows[j]["middle_name"].ToString() + " " + ds.Tables[0].Rows[j]["last_name"].ToString();


                    worksheet.Cell(iRowCnt, 1).Value = Index1;
               
                    worksheet.Cell(iRowCnt, 2).Value = ds.Tables[0].Rows[j]["Job_reg_No"].ToString().Trim();
                    worksheet.Cell(iRowCnt, 3).Value = FullName;
                    worksheet.Cell(iRowCnt, 4).Value = ds.Tables[0].Rows[j]["Category"].ToString().Trim();
                    worksheet.Cell(iRowCnt, 5).Value = ds.Tables[0].Rows[j]["gender"].ToString().Trim();

                    if (ds.Tables[0].Rows[j]["PEME_SH_Sts"].ToString() == "F")
                    {
                        worksheet.Cell(iRowCnt, 6).Value = "Fit";
                    }


                    if (ds.Tables[0].Rows[j]["TAFileName"].ToString() != "")
                    {
                        worksheet.Cell(iRowCnt, 7).Value = "Uploaded";
                    }
                    else
                    {
                        worksheet.Cell(iRowCnt, 7).Value = "Not Uploaded";
                    }
                    worksheet.Cell(iRowCnt, 8).Value = ds.Tables[0].Rows[j]["TAStatus"].ToString().Trim();
                    //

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
    protected void btnTA_Approve_Click(object sender, EventArgs e)
    {
        try
        {
            string Applicant_ID = strCheckBoxId(gvShortlisted_list);
            Applicant_ID = Applicant_ID.TrimEnd(',').ToString();
            if (!string.IsNullOrEmpty(Applicant_ID.ToString()))
            {
                int i = objdal.ExecNonQuery(" UPDATE dbo_mdl.tbl_Job_Applicants SET TAStatus='Approved' ,TA_Notification='Y' WHERE Applicant_Id in (" + Applicant_ID + ")  AND PEME_SH_Sts='F' AND  TAUploadDate!='' ");
                if (i > 0)
                {
                    BindData();
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Green;
                    lblMessage.Text = "Travelling Allowance Approved Succesfully";
                }
                else
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Red;
                    lblMessage.Text = "Travelling Allowance Status Not Approved  because Candidate not uploaded TA Form ";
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

    protected void btnTA_Reject_Click(object sender, EventArgs e)
    {
        try
        {
            string Applicant_ID = strCheckBoxId(gvShortlisted_list);
            Applicant_ID = Applicant_ID.TrimEnd(',').ToString();
            if (!string.IsNullOrEmpty(Applicant_ID.ToString()))
            {
                int i = objdal.ExecNonQuery(" UPDATE dbo_mdl.tbl_Job_Applicants SET TAStatus='Rejected' ,TA_Notification='Y'  WHERE Applicant_Id in (" + Applicant_ID + ")  AND PEME_SH_Sts='F' AND  TAUploadDate!='' ");
                if (i > 0)
                {
                    BindData();
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Green;
                    lblMessage.Text = "Travelling Allowance Rejected Succesfully";
                }
                else
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Red;
                    lblMessage.Text = "Travelling Allowance Status Not Rejected  because Candidate not uploaded TA Form ";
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

    protected void gvShortlisted_list_RowCommand(object sender, GridViewCommandEventArgs e)
    {

    }
    protected void gvShortlisted_list_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
                  || e.Row.RowState == DataControlRowState.Normal
                  || e.Row.RowState == DataControlRowState.Selected))
            {
                Label lblTAFileName = (Label)e.Row.FindControl("lblTAFileName");
                HtmlAnchor hrefViewTAFile = (HtmlAnchor)e.Row.FindControl("hrefViewTAFile");
                Label lblPEME_SH_Sts = (Label)e.Row.FindControl("lblPEME_SH_Sts");

                if (lblPEME_SH_Sts.Text.ToString()=="F")
                {
                    lblPEME_SH_Sts.Text = "Fit";
                }
                if (!string.IsNullOrEmpty(lblTAFileName.Text.ToString()))
                {
                    hrefViewTAFile.HRef = "~/MDLJobPortal/writereaddata/Documents/" + lblTAFileName.Text.ToString().Trim();
                    hrefViewTAFile.InnerHtml = "View TA Form";
                }
                else
                {
                    hrefViewTAFile.Visible = false;
                    lblTAFileName.Visible = true;
                    lblTAFileName.Text = "Not Uploaded";
                }

                //

                Label lblIsExecutive = (Label)e.Row.FindControl("lblIsExecutive");
                Label lblregid = (Label)e.Row.FindControl("lblregid");
                Label lblid = (Label)e.Row.FindControl("lblid");
                HtmlAnchor hrefFile = (HtmlAnchor)e.Row.FindControl("hrefFile");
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
    
    private string WhereClasue()
    {
        string Where = "  Where ";
        try
        {
            Where += " tbl_Job_Applicants.Status='APP' AND  ";
            Where += " tbl_Job_Applicants.Del_Sts='N'  AND ";
            Where += " tbl_Job_Applicants.Id='" + ddlJobList.SelectedValue.ToString() + "' AND ";
            Where += " tbl_Job_Applicants.sh_final='Y' AND ";
            Where += " tbl_Job_Applicants.PEME_SH_Sts='F' AND ";
            Where += " tbl_Job_Applicants.TAUploadDate!= '' AND ";
            if (ddlUserCategary.SelectedValue.ToString() != "0")
            {
                Where += "  tbl_Job_Applicants.Category='" + ddlUserCategary.SelectedItem.Text.ToString().Trim() + "' and ";
            }
            if (ddlTravellingAlloanceStatus.SelectedValue.ToString() != "0")
            {
                Where += "  tbl_Job_Applicants.TAStatus='" + ddlTravellingAlloanceStatus.SelectedItem.Text.ToString().Trim() + "' and ";
            }
            Where += " tbl_Job_Applicants.PEME_Exam_Attendance='Y' ";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return Where;
    }
    protected void ddlTravellingAlloanceStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DataSet ds = objAdmin.GetApplicantFeesDetails(WhereClasue());
            if (ds.Tables[0].Rows.Count > 0)
            {
                gvShortlisted_list.DataSource = ds;
                gvShortlisted_list.DataBind();
                trcategary.Visible = true;
                btnTA_Approve.Visible = true;
                btnTA_Reject.Visible = true;
                lblMessage.Visible = false;
            }
            else
            {
                gvShortlisted_list.DataSource = null;
                gvShortlisted_list.DataBind();
                //btnTA_Approve.Visible = false;
                //btnTA_Reject.Visible = false;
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