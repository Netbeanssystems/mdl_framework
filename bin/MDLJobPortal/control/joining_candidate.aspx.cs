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

public partial class MDLJobPortal2016_control_joining_candidate : JobPortalAdminSession
{
    jobportal objdal = new jobportal();
    Job_Admin objAdmin = new Job_Admin();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {

            #region check sql injection
            string pageurl = HttpContext.Current.Request.Url.AbsoluteUri;
            bool pageurlsts = SecureQueryString.IsQueryStringSecure(pageurl);
                  //if (pageurlsts == false)
            //{
            //    HttpContext.Current.Response.Redirect("~/Error.aspx", false);
            //    return;
            //}
            //if (Request.QueryString != null)
            //{
            //    bool sts = SecureQueryString.IsQueryStringSecure(Request.QueryString.ToString());
            //    if (sts == false)
            //    {
            //        HttpContext.Current.Response.Redirect("~/Error.aspx", false);
            //        return;
            //    }
            //}
            #endregion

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

            bool IsInoutSecure = SecureQueryString.IsQueryStringSecure(txt_JobRegistrationNumber.Text.ToString());
            if (IsInoutSecure == false)
            {
                HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                return;
            }

            DataSet ds = objAdmin.GetApplicantFeesDetails(WhereClasue());
            if (ds.Tables[0].Rows.Count > 0)
            {
                gvShortlisted_list.DataSource = ds;
                gvShortlisted_list.DataBind();
                trcategary.Visible = true;
            }
            else
            {
                gvShortlisted_list.DataSource = null;
                gvShortlisted_list.DataBind();

                ddlUserCategary.ClearSelection();
                //lblMessage.Visible = true;
                //lblMessage.ForeColor = Color.Red;
                //lblMessage.Text = "Records Not Found";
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
                Label lblActual_Joining_Date = (Label)e.Row.FindControl("lblActual_Joining_Date");
                Label lblCategary_Against_Joining = (Label)e.Row.FindControl("lblCategary_Against_Joining");
                Label lblPersonal_Number = (Label)e.Row.FindControl("lblPersonal_Number");
                Label lblJoining_Division = (Label)e.Row.FindControl("lblJoining_Division");
                Label lblJoining_Discipline = (Label)e.Row.FindControl("lblJoining_Discipline");

                Label lblPEME_SH_Sts = (Label)e.Row.FindControl("lblPEME_SH_Sts");
                Label lblUserSignedAppointment_Letter = (Label)e.Row.FindControl("lblUserSignedAppointment_Letter");
                HtmlAnchor hrefUserSignedAppointment_Letter = (HtmlAnchor)e.Row.FindControl("hrefUserSignedAppointment_Letter");
                Label lblTentative_Joining_Date = (Label)e.Row.FindControl("lblTentative_Joining_Date");

                Label lbl_full_name = (Label)e.Row.FindControl("lbl_full_name");
                Label lblIsExecutive = (Label)e.Row.FindControl("lblIsExecutive");

                HtmlAnchor hrefFile = (HtmlAnchor)e.Row.FindControl("hrefFile");
                hrefFile.InnerHtml = lbl_full_name.Text.ToString();

                Label lblregid = (Label)e.Row.FindControl("lblregid");
                Label lblid = (Label)e.Row.FindControl("lblid");
                Label lblUploadDateA_L = (Label)e.Row.FindControl("lblUploadDateA_L");

                

                if (lblIsExecutive.Text == "Y")
                {
                    hrefFile.HRef = "preview.aspx?reg_id=" + objdal.Encode(lblregid.Text.ToString()) + "&id=" + objdal.Encode(lblid.Text.ToString());
                }
                else
                {
                    hrefFile.HRef = "PreviewNE.aspx?reg_id=" + objdal.Encode(lblregid.Text.ToString()) + "&id=" + objdal.Encode(lblid.Text.ToString());
                }


                if (lblUserSignedAppointment_Letter.Text != "")
                {
                    hrefUserSignedAppointment_Letter.HRef = "~/MDLJobPortal/writereaddata/Documents/" + lblUserSignedAppointment_Letter.Text.ToString().Trim();
                    lblUploadDateA_L.Visible = true;
                }
                else
                {
                    lblUserSignedAppointment_Letter.Visible = true;
                    lblUserSignedAppointment_Letter.Text = "Not Uploaded";
                }

                if (lblTentative_Joining_Date.Text == "")
                {
                    lblTentative_Joining_Date.Text = "Not Updated";
                }

                if (lblPEME_SH_Sts.Text == "F")
                {
                    lblPEME_SH_Sts.Text = "Fit";
                }

                //if (lblActual_Joining_Date.Text == "")
                //{
                //    lblActual_Joining_Date.Text = "NA";
                //}
                //if (lblCategary_Against_Joining.Text == "")
                //{
                //    lblCategary_Against_Joining.Text = "NA";
                //}
                //if (lblPersonal_Number.Text == "")
                //{
                //    lblPersonal_Number.Text = "NA";
                //}
                //if (lblJoining_Division.Text == "")
                //{
                //    lblJoining_Division.Text = "NA";
                //}
                //if (lblJoining_Discipline.Text == "")
                //{
                //    lblJoining_Discipline.Text = "NA";
                //}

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
                worksheet.Cell(1, 9).Style.Font.Bold = true;
                worksheet.Cell(1, 10).Style.Font.Bold = true;


                worksheet.Cell(1, 1).Value = "Sr.No";
                worksheet.Cell(1, 2).Value = "Candidate Full Name";
                worksheet.Cell(1, 3).Value = "Category";
                worksheet.Cell(1, 4).Value = "Medical Fitness";
                worksheet.Cell(1, 5).Value = "Tentative Joining Date";
                worksheet.Cell(1, 6).Value = "Signed App Letter Upload Date";
                worksheet.Cell(1, 7).Value = "Actual Date of Joining";
                worksheet.Cell(1, 8).Value = "Categary Against Which Candidate Joining";
                worksheet.Cell(1, 9).Value = "Personal Number";
                worksheet.Cell(1, 10).Value = "Joining division";
                worksheet.Cell(1, 11).Value = "Joining Dicipline";


                int iRowCnt = 2;
                for (int j = 0; j < ds.Tables[0].Rows.Count; j++)
                {
                    int Index1 = j + 1;
                    string FullName = ds.Tables[0].Rows[j]["salutation"].ToString() + " " + ds.Tables[0].Rows[j]["first_name"].ToString() + " " + ds.Tables[0].Rows[j]["middle_name"].ToString() + " " + ds.Tables[0].Rows[j]["last_name"].ToString();
                    worksheet.Cell(iRowCnt, 1).Value = Index1;
                    worksheet.Cell(iRowCnt, 2).Value = FullName;
                    worksheet.Cell(iRowCnt, 3).Value = ds.Tables[0].Rows[j]["Category"].ToString().Trim();
                    if (ds.Tables[0].Rows[j]["PEME_SH_Sts"].ToString() == "F")
                    {
                        worksheet.Cell(iRowCnt, 4).Value = "Fit";
                    }
                    else if (ds.Tables[0].Rows[j]["PEME_SH_Sts"].ToString() == "U")
                    {
                        worksheet.Cell(iRowCnt, 4).Value = "Un Fit";
                    }
                    else if (ds.Tables[0].Rows[j]["PEME_SH_Sts"].ToString() == "H")
                    {
                        worksheet.Cell(iRowCnt, 4).Value = "Hold";
                    }

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[j]["Tentative_Joining_Date"].ToString()))
                    {
                        worksheet.Cell(iRowCnt, 5).Value = ds.Tables[0].Rows[j]["Tentative_Joining_Date"].ToString();
                    }
                    else
                    {
                        worksheet.Cell(iRowCnt, 5).Value = "Not Uploaded";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[j]["UserSignedAppointment_Letter"].ToString()))
                    {
                        worksheet.Cell(iRowCnt, 6).Value = ds.Tables[0].Rows[j]["UploadDateA_L1"].ToString();
                    }
                    else
                    {
                        worksheet.Cell(iRowCnt, 6).Value = "Not Uploaded";
                    }

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[j]["Actual_Joining_Date"].ToString()))
                    {
                        worksheet.Cell(iRowCnt, 7).Value = ds.Tables[0].Rows[j]["Actual_Joining_Date"].ToString().Trim();
                    }
                    else
                    {
                        worksheet.Cell(iRowCnt, 7).Value = "NA";
                    }

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[j]["Categary_Against_Joining"].ToString()))
                    {
                        worksheet.Cell(iRowCnt, 8).Value = ds.Tables[0].Rows[j]["Categary_Against_Joining"].ToString().Trim();
                    }
                    else
                    {
                        worksheet.Cell(iRowCnt, 8).Value = "NA";
                    }

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[j]["Personal_Number"].ToString()))
                    {
                        worksheet.Cell(iRowCnt, 9).Value = ds.Tables[0].Rows[j]["Personal_Number"].ToString().Trim();
                    }
                    else
                    {
                        worksheet.Cell(iRowCnt, 9).Value = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[j]["Joining_Division"].ToString()))
                    {
                        worksheet.Cell(iRowCnt, 10).Value = ds.Tables[0].Rows[j]["Joining_Division"].ToString().Trim();
                    }
                    else
                    {
                        worksheet.Cell(iRowCnt, 10).Value = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[j]["Joining_Discipline"].ToString()))
                    {
                        worksheet.Cell(iRowCnt, 11).Value = ds.Tables[0].Rows[j]["Joining_Discipline"].ToString().Trim();
                    }
                    else
                    {
                        worksheet.Cell(iRowCnt, 11).Value = "NA";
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
    //
    protected void gvShortlisted_list_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {

            GridViewRow rowSelect = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
            int rowindex = rowSelect.RowIndex;
            Label lblJob_reg_No = (Label)gvShortlisted_list.Rows[rowindex].FindControl("lblJob_reg_No");
            Label lblActual_Joining_Date = (Label)gvShortlisted_list.Rows[rowindex].FindControl("lblActual_Joining_Date");
            Label lblCategary_Against_Joining = (Label)gvShortlisted_list.Rows[rowindex].FindControl("lblCategary_Against_Joining");
            Label lblPersonal_Number = (Label)gvShortlisted_list.Rows[rowindex].FindControl("lblPersonal_Number");
            Label lblJoining_Division = (Label)gvShortlisted_list.Rows[rowindex].FindControl("lblJoining_Division");
            Label lblJoining_Discipline = (Label)gvShortlisted_list.Rows[rowindex].FindControl("lblJoining_Discipline");


            TextBox txtActual_Joining_Date = (TextBox)gvShortlisted_list.Rows[rowindex].FindControl("txtActual_Joining_Date");
            TextBox txtCategary_Against_Joining = (TextBox)gvShortlisted_list.Rows[rowindex].FindControl("txtCategary_Against_Joining");
            TextBox txtPersonal_Number = (TextBox)gvShortlisted_list.Rows[rowindex].FindControl("txtPersonal_Number");
            TextBox txtJoining_Division = (TextBox)gvShortlisted_list.Rows[rowindex].FindControl("txtJoining_Division");
            TextBox txtJoining_Discipline = (TextBox)gvShortlisted_list.Rows[rowindex].FindControl("txtJoining_Discipline");
            LinkButton lbtn_EditPI = (LinkButton)gvShortlisted_list.Rows[rowindex].FindControl("lbtn_EditPI");
            LinkButton lbtn_UpdatePI = (LinkButton)gvShortlisted_list.Rows[rowindex].FindControl("lbtn_UpdatePI");
            LinkButton lbtnCancelPI = (LinkButton)gvShortlisted_list.Rows[rowindex].FindControl("lbtnCancelPI");

            RequiredFieldValidator rfvtxtActual_Joining_Date = (RequiredFieldValidator)gvShortlisted_list.Rows[rowindex].FindControl("rfvtxtActual_Joining_Date");
            RequiredFieldValidator rfvtxtCategary_Against_Joining = (RequiredFieldValidator)gvShortlisted_list.Rows[rowindex].FindControl("rfvtxtCategary_Against_Joining");
            RequiredFieldValidator rfvtxtPersonal_Number = (RequiredFieldValidator)gvShortlisted_list.Rows[rowindex].FindControl("rfvtxtPersonal_Number");
            RequiredFieldValidator rfvtxtJoining_Division = (RequiredFieldValidator)gvShortlisted_list.Rows[rowindex].FindControl("rfvtxtJoining_Division");
            RequiredFieldValidator rfvtxtJoining_Discipline = (RequiredFieldValidator)gvShortlisted_list.Rows[rowindex].FindControl("rfvtxtJoining_Discipline");



            if (e.CommandName == "EditPI")
            {
                lbtn_EditPI.Visible = false;
                lbtn_UpdatePI.Visible = true;
                lbtnCancelPI.Visible = true;

                lblActual_Joining_Date.Visible = false;
                lblCategary_Against_Joining.Visible = false;
                lblPersonal_Number.Visible = false;
                lblJoining_Division.Visible = false;
                lblJoining_Discipline.Visible = false;

                txtActual_Joining_Date.Visible = true;
                txtCategary_Against_Joining.Visible = true;
                txtPersonal_Number.Visible = true;
                txtJoining_Division.Visible = true;
                txtJoining_Discipline.Visible = true;


                txtActual_Joining_Date.Text = lblActual_Joining_Date.Text;
                txtCategary_Against_Joining.Text = lblCategary_Against_Joining.Text;
                txtPersonal_Number.Text = lblPersonal_Number.Text;
                txtJoining_Division.Text = lblJoining_Division.Text;
                txtJoining_Discipline.Text = lblJoining_Discipline.Text;


                rfvtxtActual_Joining_Date.Enabled = true;
                rfvtxtCategary_Against_Joining.Enabled = true;
                rfvtxtPersonal_Number.Enabled = true;
                rfvtxtJoining_Division.Enabled = true;
                rfvtxtJoining_Discipline.Enabled = true;


            }
            else if (e.CommandName == "CancelPI")
            {
                lbtn_EditPI.Visible = true;
                lbtn_UpdatePI.Visible = false;
                lbtnCancelPI.Visible = false;

                lblActual_Joining_Date.Visible = true;
                lblCategary_Against_Joining.Visible = true;
                lblPersonal_Number.Visible = true;
                lblJoining_Division.Visible = true;
                lblJoining_Discipline.Visible = true;

                txtActual_Joining_Date.Visible = false;
                txtCategary_Against_Joining.Visible = false;
                txtPersonal_Number.Visible = false;
                txtJoining_Division.Visible = false;
                txtJoining_Discipline.Visible = false;


                rfvtxtActual_Joining_Date.Enabled = false;
                rfvtxtCategary_Against_Joining.Enabled = false;
                rfvtxtPersonal_Number.Enabled = false;
                rfvtxtJoining_Division.Enabled = false;
                rfvtxtJoining_Discipline.Enabled = false;
            }
            if (e.CommandName == "UpdatePI")
            {

                object[] insertdata = new object[10];
                insertdata[0] = lblJob_reg_No.Text.ToString().Trim();
                if (!string.IsNullOrEmpty(txtActual_Joining_Date.Text.ToString()))
                {
                    insertdata[1] = objdal.DateConvert(txtActual_Joining_Date.Text.ToString());
                }
                else
                {
                    insertdata[1] = DBNull.Value;
                }

                if (!string.IsNullOrEmpty(txtCategary_Against_Joining.Text.ToString()))
                {
                    insertdata[2] = txtCategary_Against_Joining.Text.ToString();
                }
                else
                {
                    insertdata[2] = DBNull.Value;
                }

                if (!string.IsNullOrEmpty(txtPersonal_Number.Text.ToString()))
                {
                    insertdata[3] = txtPersonal_Number.Text.ToString();
                }
                else
                {
                    insertdata[3] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txtJoining_Division.Text.ToString()))
                {
                    insertdata[4] = txtJoining_Division.Text.ToString();
                }
                else
                {
                    insertdata[4] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txtJoining_Discipline.Text.ToString()))
                {
                    insertdata[5] = txtJoining_Discipline.Text.ToString();
                }
                else
                {
                    insertdata[5] = DBNull.Value;
                }

                insertdata[6] = IpAddress();
                string succcess = objAdmin.Update_Joining_CandidateDetail(insertdata);

                if (succcess == "1")
                {
                    rfvtxtActual_Joining_Date.Enabled = false;
                    rfvtxtCategary_Against_Joining.Enabled = false;
                    rfvtxtPersonal_Number.Enabled = false;
                    rfvtxtJoining_Division.Enabled = false;
                    rfvtxtJoining_Discipline.Enabled = false;
                    BindData();
                    lblMessage.Text = "Candidate Detail Updated Succesfully";
                }
                else
                {
                    lblMessage.Text = "Candidate Detail Updated Succesfully";
                }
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
    private string WhereClasue()
    {
        string Where = "  Where ";
        try
        {
            Where += " tbl_Job_Applicants.Status='APP' AND  ";
            Where += " tbl_Job_Applicants.Del_Sts='N'  AND ";
            Where += " tbl_Job_Applicants.Replace_Sts='N'  AND ";

            
            if (ddlJobList.SelectedValue.ToString() != "0")
            {
                Where += " tbl_Job_Applicants.Id='" + ddlJobList.SelectedValue.ToString() + "' AND ";
            }
       
            if (ddlUserCategary.SelectedValue.ToString() != "0")
            {
                Where += "  tbl_Job_Applicants.Category='" + ddlUserCategary.SelectedItem.Text.ToString().Trim() + "'  and  ";
            }
            if (!string.IsNullOrEmpty(txt_JobRegistrationNumber.Text.ToString()))
            {
                Where += " tbl_Job_Applicants.Job_reg_No='" + txt_JobRegistrationNumber.Text.ToString().Trim() + "' AND ";
            }
            Where += " tbl_Job_Applicants.PEME_SH_Sts='F'  AND ";
            Where += " tbl_Job_Applicants.sh_final='Y'";

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return Where;
    }
    //
}