using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Com.MDL.Services;
using System.Configuration;
using System.Drawing;
using System.IO;
using ServiceProvider;
using System.Text;
using System.Globalization;

public partial class MDLJobPortal_control_UpdateAttestation : JobPortalAdminSession
{
    jobportal objdal = new jobportal();
    IJob_User obj_JobUser = new Job_User();
    IJob_Admin objJob = new Job_Admin();
    string flag_castefile = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["reg_id"] != null && Request.QueryString["id"] != null)
                {
                    string Where = "  Where  ";
                    Where += "  dbo_mdl.tbl_Job_Applicants.Id='" + objdal.Decode(Request.QueryString["id"]) + "'  and ";
                    Where += "  dbo_mdl.tbl_Job_Applicants.reg_Id='" + objdal.Decode(Request.QueryString["reg_Id"]) + "' ";
                    Where += "  and  dbo_mdl.tbl_Job_Applicants.Status='APP' and  dbo_mdl.tbl_Job_Applicants.Del_Sts='N'  ";
                    DataSet ds = objJob.GetApplicantFeesDetails(Where);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lblJob_reg_No.Text = ds.Tables[0].Rows[0]["Job_reg_No"].ToString();
                        lblJobTitle.Text = ds.Tables[0].Rows[0]["Job_title"].ToString();
                        hfApplicant_Id.Value = ds.Tables[0].Rows[0]["Applicant_Id"].ToString();

                        txtName.Text = ds.Tables[0].Rows[0]["first_name"].ToString() + " " + ds.Tables[0].Rows[0]["middle_name"].ToString() + " " + ds.Tables[0].Rows[0]["last_name"].ToString();
                        txtDOB.Text = ds.Tables[0].Rows[0]["date_of_birth"].ToString();
                        lbldate.InnerText = DateTime.Now.ToShortDateString();
                        lblPlace.InnerText = ds.Tables[0].Rows[0]["City"].ToString();
                        GetPresentAge();
                        txtNationality.Text = ds.Tables[0].Rows[0]["Nationality"].ToString();
                        txtReligion.Text = ds.Tables[0].Rows[0]["Religion"].ToString();
                        string PresentResidential = ds.Tables[0].Rows[0]["Line1"].ToString();
                        PresentResidential += ",\n" + ds.Tables[0].Rows[0]["Line2"].ToString();
                        PresentResidential += ",\n" + ds.Tables[0].Rows[0]["Line3"].ToString();
                        PresentResidential += ",\n" + ds.Tables[0].Rows[0]["City"].ToString();
                        PresentResidential += ", " + ds.Tables[0].Rows[0]["State"].ToString();
                        PresentResidential += ", " + ds.Tables[0].Rows[0]["Pin_Code"].ToString();
                        txtPresentResidentialAddress.Text = PresentResidential;
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["photo_name"].ToString().Trim()))
                        {
                            string path = Server.MapPath("~/MDLJobPortal/writereaddata/Photo/") + ds.Tables[0].Rows[0]["photo_name"].ToString();
                            if (File.Exists(path))
                            {
                                img_Photo.Src = "~/MDLJobPortal/writereaddata/Photo/" + ds.Tables[0].Rows[0]["photo_name"].ToString();
                            }
                            else if (Directory.Exists(path))
                            {
                                img_Photo.Src = "~/MDLJobPortal/writereaddata/Photo/" + ds.Tables[0].Rows[0]["photo_name"].ToString();
                            }
                            else
                            {
                                img_Photo.Src = "~/MDLJobPortal/writereaddata/Photo/no_photo_icon_big.gif";
                            }
                        }
                        else
                        {
                            img_Photo.Src = "~/MDLJobPortal/writereaddata/Photo/no_photo_icon_big.gif";
                        }

                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["signature_name"].ToString().Trim()))
                        {
                            string path = Server.MapPath("~/MDLJobPortal/writereaddata/Signature/") + ds.Tables[0].Rows[0]["signature_name"].ToString();
                            if (File.Exists(path))
                            {
                                img_signature.Src = "~/MDLJobPortal/writereaddata/Signature/" + ds.Tables[0].Rows[0]["signature_name"].ToString();
                            }
                            else if (Directory.Exists(path))
                            {
                                img_signature.Src = "~/MDLJobPortal/writereaddata/Signature/" + ds.Tables[0].Rows[0]["signature_name"].ToString();
                            }
                            else
                            {
                                img_signature.Src = "~/MDLJobPortal/writereaddata/Signature/no_photo_icon_big.gif";
                            }
                        }
                        else
                        {
                            img_signature.Src = "~/MDLJobPortal/writereaddata/Photo/no_photo_icon_big.gif";
                        }

                    }
                    else
                    {
                        Response.Redirect("Dashboard.aspx", false);
                        return;
                    }

                    SetInitialRow_AttestationAddnAddress();
                    SetInitialRow_EducationalQualificationAttn();
                    SetInitialRow_EmploymentDetailsAttn();

                    Binddata();
                    BindAttestationAddnAddress();
                    BindEducationalQualificationAttn();
                    BindEmploymentDetailsAttn();

                }

            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            object[] data = new object[75];
            data[0] = txtName.Text.ToString();
            data[1] = txtPresentResidentialAddress.Text.ToString();
            data[2] = txtPoliceStationNearestAddress.Text.ToString();
            data[3] = txtAuthorityCompleteAddress.Text.ToString();
            data[4] = txtHomeAddress.Text.ToString();
            data[5] = txtROPakAddress.Text.ToString();
            //XML Data
            #region AttestationAddnAddress

            string AttestationAddnAddresss_XMLDynamic = "<ROOT>";
            for (int Index = 0; Index < Gv_AttestationAddnAddress.Rows.Count; Index++)
            {
                Label lblAttenAddnAddressID = (Label)Gv_AttestationAddnAddress.Rows[Index].FindControl("lblAttenAddnAddressID");
                Label lblApplicantId = (Label)Gv_AttestationAddnAddress.Rows[Index].FindControl("lblApplicantId");
                Label lblAttestationID = (Label)Gv_AttestationAddnAddress.Rows[Index].FindControl("lblAttestationID");
                TextBox txt_Fromdate = (TextBox)Gv_AttestationAddnAddress.Rows[Index].FindControl("txt_Fromdate");
                TextBox txt_Todate = (TextBox)Gv_AttestationAddnAddress.Rows[Index].FindControl("txt_Todate");
                TextBox txtResidentialAddress = (TextBox)Gv_AttestationAddnAddress.Rows[Index].FindControl("txtResidentialAddress");
                TextBox txtDistinctHeadquarters = (TextBox)Gv_AttestationAddnAddress.Rows[Index].FindControl("txtDistinctHeadquarters");
                if (!string.IsNullOrEmpty(txt_Fromdate.Text.ToString()) && !string.IsNullOrEmpty(txt_Todate.Text.ToString()) && !string.IsNullOrEmpty(txtResidentialAddress.Text.ToString()) && !string.IsNullOrEmpty(txtDistinctHeadquarters.Text.ToString()))
                {
                    if (!string.IsNullOrEmpty(lblAttenAddnAddressID.Text.ToString()))
                    {
                        AttestationAddnAddresss_XMLDynamic += "<AttestationAddnAddress AttenAddnAddressID='" + lblAttenAddnAddressID.Text + "' FromDate='" + objdal.DateConvert(txt_Fromdate.Text).Replace("'", "").Trim() + "' ToDate='" + objdal.DateConvert(txt_Todate.Text).Replace("'", "").Trim() + "' ResidentialAddress='" + RemoveSpecialChars(txtResidentialAddress.Text.ToString().Replace("'", "")).Trim() + "' DistinctHeadquarters='" + RemoveSpecialChars(txtDistinctHeadquarters.Text.ToString().Replace("'", "")).Trim() + "'></AttestationAddnAddress>";
                    }
                    else
                    {
                        AttestationAddnAddresss_XMLDynamic += "<AttestationAddnAddress FromDate='" + objdal.DateConvert(txt_Fromdate.Text).Replace("'", "").Trim() + "' ToDate='" + objdal.DateConvert(txt_Todate.Text).Replace("'", "").Trim() + "' ResidentialAddress='" + RemoveSpecialChars(txtResidentialAddress.Text.ToString().Replace("'", "")).Trim() + "' DistinctHeadquarters='" + RemoveSpecialChars(txtDistinctHeadquarters.Text.ToString().Replace("'", "")).Trim() + "'></AttestationAddnAddress>";
                    }
                }



            }
            AttestationAddnAddresss_XMLDynamic += "</ROOT>";

            #endregion

            if (AttestationAddnAddresss_XMLDynamic.Trim() != "</ROOT></ROOT>")
            {
                data[6] = AttestationAddnAddresss_XMLDynamic;
            }
            else
            {
                data[6] = string.Empty;
            }
            //
            data[7] = txtFName.Text.ToString();
            data[8] = txtFBirthPlace.Text.ToString();
            data[9] = txtFOccupation.Text.ToString();
            data[10] = txtFPostalAddress.Text.ToString();
            data[11] = txtFHomeAddress.Text.ToString();

            data[12] = txtMName.Text.ToString();
            data[13] = txtMBirthPlace.Text.ToString();
            data[14] = txtMOccupation.Text.ToString();
            data[15] = txtMPostalAddress.Text.ToString();
            data[16] = txtMHomeAddress.Text.ToString();

            data[17] = txtWHName.Text.ToString();
            data[18] = txtWHSBirthPlace.Text.ToString();
            data[19] = txtWHSOccupation.Text.ToString();
            data[20] = txtWHSPostalAddress.Text.ToString();
            data[21] = txtWHSHomeAddress.Text.ToString();

            data[22] = txtBName.Text.ToString();
            data[23] = txtBBirthPlace.Text.ToString();
            data[24] = txtBOccupation.Text.ToString();
            data[25] = txtBPostalAddress.Text.ToString();
            data[26] = txtBHomeAddress.Text.ToString();

            data[27] = txtSName.Text.ToString();
            data[28] = txtSBirthPlace.Text.ToString();
            data[29] = txtSOccupation.Text.ToString();
            data[30] = txtSPostalAddress.Text.ToString();
            data[31] = txtSHomeAddress.Text.ToString();

            data[32] = txtForeignChildName1.Text.ToString();
            data[33] = txtForeignChildNationality1.Text.ToString();
            data[34] = txtForeignChildBirthPlace1.Text.ToString();
            data[35] = txtForeignChildCountryStuding1.Text.ToString();
            data[36] = objdal.DateConvert(txtForeignChildStudingCountryDate1.Text.ToString());

            data[37] = txtForeignChildName2.Text.ToString();
            data[38] = txtForeignChildNationality2.Text.ToString();
            data[39] = txtForeignChildBirthPlace2.Text.ToString();
            data[40] = txtForeignChildCountryStuding2.Text.ToString();
            data[41] = objdal.DateConvert(txtForeignChildStudingCountryDate2.Text.ToString());

            data[42] = txtNationality.Text.ToString();
            data[43] = objdal.DateConvert(txtDOB.Text.ToString());
            data[44] = txtPresentAge.Text.ToString();
            data[45] = txtAgeAtMatriculation.Text.ToString();
            data[46] = txtPlaceofBirth.Text.ToString();

            data[47] = txtDistrictStateToBelong.Text.ToString();
            data[48] = txtDistrictStateToOriginallyBelong.Text.ToString();
            data[49] = txtReligion.Text.ToString();
            data[50] = txtIsMemberOfScheduleCaste.Text.ToString();
            data[71] = InsertCasteCertificate();
            //XML Data

            #region EducationalQualification

            string EducationalQualification_XMLDynamic = "<ROOT>";
            for (int Index = 0; Index < gvEducationalQualificationAttn.Rows.Count; Index++)
            {
                Label lblEducationalAttnId = (Label)gvEducationalQualificationAttn.Rows[Index].FindControl("lblEducationalAttnId");
                Label lblAttestationID = (Label)gvEducationalQualificationAttn.Rows[Index].FindControl("lblAttestationID");
                Label lblApplicantId = (Label)gvEducationalQualificationAttn.Rows[Index].FindControl("lblApplicantId");
                TextBox txtSchoolNameFullAddress = (TextBox)gvEducationalQualificationAttn.Rows[Index].FindControl("txtSchoolNameFullAddress");
                TextBox txtEnteringDate = (TextBox)gvEducationalQualificationAttn.Rows[Index].FindControl("txtEnteringDate");
                TextBox txtLeavingDate = (TextBox)gvEducationalQualificationAttn.Rows[Index].FindControl("txtLeavingDate");
                TextBox txtExaminationPassedAppearing = (TextBox)gvEducationalQualificationAttn.Rows[Index].FindControl("txtExaminationPassedAppearing");

                if (!string.IsNullOrEmpty(txtSchoolNameFullAddress.Text.ToString()) && !string.IsNullOrEmpty(txtEnteringDate.Text.ToString()) && !string.IsNullOrEmpty(txtLeavingDate.Text.ToString()) && !string.IsNullOrEmpty(txtExaminationPassedAppearing.Text.ToString()))
                {
                    if (!string.IsNullOrEmpty(lblEducationalAttnId.Text.ToString()))
                    {
                        EducationalQualification_XMLDynamic += "<EducationalQualification EducationalAttnId='" + lblEducationalAttnId.Text + "' SchoolNameFullAddress='" + RemoveSpecialChars(txtSchoolNameFullAddress.Text.Replace("'", "")).Trim() + "' EnteringDate='" + objdal.DateConvert(txtEnteringDate.Text).Replace("'", "").Trim() + "' LeavingDate='" + objdal.DateConvert(txtLeavingDate.Text).Replace("'", "").Trim() + "' ExaminationPassedAppearing='" + RemoveSpecialChars(txtExaminationPassedAppearing.Text.ToString().Replace("'", "")).Trim() + "'></EducationalQualification>";
                    }
                    else
                    {
                        EducationalQualification_XMLDynamic += "<EducationalQualification SchoolNameFullAddress='" + RemoveSpecialChars(txtSchoolNameFullAddress.Text.Replace("'", "")).Trim() + "' EnteringDate='" + objdal.DateConvert(txtEnteringDate.Text).Replace("'", "").Trim() + "' LeavingDate='" + objdal.DateConvert(txtLeavingDate.Text).Replace("'", "").Trim() + "' ExaminationPassedAppearing='" + RemoveSpecialChars(txtExaminationPassedAppearing.Text.ToString().Replace("'", "")).Trim() + "'></EducationalQualification>";
                    }
                }

            }
            EducationalQualification_XMLDynamic += "</ROOT>";

            #endregion

            if (EducationalQualification_XMLDynamic.Trim() != "<ROOT></ROOT>")
            {
                data[51] = EducationalQualification_XMLDynamic;
            }
            else
            {
                data[51] = string.Empty;
            }

            //XML Data

            #region EducationalQualification

            string EmploymentDetails_XMLDynamic = "<ROOT>";

            for (int Index = 0; Index < gvEmploymentDetailsAttn.Rows.Count; Index++)
            {
                Label lblEmpAttnId = (Label)gvEmploymentDetailsAttn.Rows[Index].FindControl("lblEmpAttnId");
                Label lblAttestationID = (Label)gvEmploymentDetailsAttn.Rows[Index].FindControl("lblAttestationID");
                Label lblApplicantId = (Label)gvEmploymentDetailsAttn.Rows[Index].FindControl("lblApplicantId");
                TextBox txtEmpFrom = (TextBox)gvEmploymentDetailsAttn.Rows[Index].FindControl("txtEmpFrom");
                TextBox txtEmpTo = (TextBox)gvEmploymentDetailsAttn.Rows[Index].FindControl("txtEmpTo");
                TextBox txtPostEmpCategory = (TextBox)gvEmploymentDetailsAttn.Rows[Index].FindControl("txtPostEmpCategory");
                TextBox txtEmpNameAddress = (TextBox)gvEmploymentDetailsAttn.Rows[Index].FindControl("txtEmpNameAddress");
                TextBox txtEmpReasonLeaving = (TextBox)gvEmploymentDetailsAttn.Rows[Index].FindControl("txtEmpReasonLeaving");

                if (!string.IsNullOrEmpty(txtEmpFrom.Text.ToString()) && !string.IsNullOrEmpty(txtEmpTo.Text.ToString()) && !string.IsNullOrEmpty(txtPostEmpCategory.Text.ToString()) && !string.IsNullOrEmpty(txtEmpNameAddress.Text.ToString()) && !string.IsNullOrEmpty(txtEmpReasonLeaving.Text.ToString()))
                {
                    if (!string.IsNullOrEmpty(lblEmpAttnId.Text.ToString()))
                    {
                        EmploymentDetails_XMLDynamic += "<EmploymentDetails EmpAttnId='" + lblEmpAttnId.Text + "' EmpTo='" + objdal.DateConvert(txtEmpTo.Text).Replace("'", "").Trim() + "' EmpFrom='" + objdal.DateConvert(txtEmpFrom.Text).Replace("'", "").Trim() + "' PostEmpCategory='" + RemoveSpecialChars(txtPostEmpCategory.Text.Replace("'", "")).Trim() + "' EmpNameAddress='" + RemoveSpecialChars(txtEmpNameAddress.Text.ToString().Replace("'", "")).Trim() + "' EmpReasonLeaving='" + RemoveSpecialChars(txtEmpReasonLeaving.Text.ToString().Replace("'", "")).Trim() + "'></EmploymentDetails>";
                    }
                    else
                    {
                        EmploymentDetails_XMLDynamic += "<EmploymentDetails EmpTo='" + objdal.DateConvert(txtEmpTo.Text).Replace("'", "").Trim() + "' EmpFrom='" + objdal.DateConvert(txtEmpFrom.Text).Replace("'", "").Trim() + "' PostEmpCategory='" + RemoveSpecialChars(txtPostEmpCategory.Text.Replace("'", "")).Trim() + "' EmpNameAddress='" + RemoveSpecialChars(txtEmpNameAddress.Text.ToString().Replace("'", "")).Trim() + "' EmpReasonLeaving='" + RemoveSpecialChars(txtEmpReasonLeaving.Text.ToString().Replace("'", "")).Trim() + "'></EmploymentDetails>";
                    }
                }
            }

            EmploymentDetails_XMLDynamic += "</ROOT>";
            #endregion

            if (EmploymentDetails_XMLDynamic.Trim() != "<ROOT></ROOT>")
            {
                data[52] = EmploymentDetails_XMLDynamic;
            }
            else
            {
                data[52] = string.Empty;
            }

            data[53] = rbtnArrestedSts.SelectedValue.ToString();
            data[54] = rbtnProsecutedSts.SelectedValue.ToString();
            data[55] = rbtnDetentionSts.SelectedValue.ToString();
            data[56] = rbtnBoundDownSts.SelectedValue.ToString();
            data[57] = rbtnFinedByCourtSts.SelectedValue.ToString();
            data[58] = rbtnConvictedCourtOfLawSts.SelectedValue.ToString();
            data[59] = rbtnDebarredRusticatedSts.SelectedValue.ToString();
            data[60] = rbtnDebarredPublicServiceSts.SelectedValue.ToString();
            data[61] = rbtnCasePendingCourtSts.SelectedValue.ToString();
            data[62] = rbtnCasePendingAgainstUniversitySts.SelectedValue.ToString();
            data[63] = rbtnDischargeTrainingInstitutionSts.SelectedValue.ToString();
            data[64] = txtResponsiblePerson1.Text.ToString();
            data[65] = txtResponsiblePerson2.Text.ToString();

            if (!string.IsNullOrEmpty(hfAttn_Id.Value.ToString()))
            {
                data[66] = hfAttn_Id.Value.ToString();
            }
            else
            {
                data[66] = string.Empty;
            }

            if (Request.QueryString["reg_id"] != null)
            {
                data[67] = objdal.Decode(Request.QueryString["reg_id"].ToString());
            }
            else
            {
                data[67] = string.Empty;
            }
            if (Request.QueryString["id"] != null)
            {
                data[68] = objdal.Decode(Request.QueryString["id"].ToString());
            }
            else
            {
                data[68] = string.Empty;
            }

            if (!string.IsNullOrEmpty(hfApplicant_Id.Value.ToString()))
            {
                data[69] = hfApplicant_Id.Value.ToString();
            }
            else
            {
                data[69] = 0;
            }
            data[70] = IpAddress();
            data[72] = txtcasedetails.Text;
            string succcess = obj_JobUser.Insert_Update_AttestationDetails(data);
            if (succcess == "1" || succcess == "2")
            {
                Response.Redirect("ViewAttestationForm.aspx?reg_id=" + Request.QueryString["reg_id"].ToString() + "&id=" + Request.QueryString["id"].ToString(), false);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #region AttestationAddnAddress
    private void SetInitialRow_AttestationAddnAddress()
    {
        try
        {
            DataTable dt = new DataTable();
            DataRow dr = null;

            dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
            dt.Columns.Add(new DataColumn("AttenAddnAddressID", typeof(string)));
            dt.Columns.Add(new DataColumn("ApplicantId", typeof(string)));
            dt.Columns.Add(new DataColumn("AttestationID", typeof(string)));
            dt.Columns.Add(new DataColumn("Fromdate", typeof(string)));
            dt.Columns.Add(new DataColumn("Todate", typeof(string)));
            dt.Columns.Add(new DataColumn("ResidentialAddress", typeof(string)));
            dt.Columns.Add(new DataColumn("DistinctHeadquarters", typeof(string)));

            dr = dt.NewRow();

            dr["RowNumber"] = 1;
            dr["AttenAddnAddressID"] = string.Empty;
            dr["ApplicantId"] = string.Empty;
            dr["AttestationID"] = string.Empty;
            dr["Fromdate"] = string.Empty;
            dr["Todate"] = string.Empty;
            dr["ResidentialAddress"] = string.Empty;
            dr["DistinctHeadquarters"] = string.Empty;

            dt.Rows.Add(dr);

            //Store the DataTable in ViewState for future reference 
            ViewState["CurrentTable_AttestationAddnAddress"] = dt;
            //Bind the Gridview 
            Gv_AttestationAddnAddress.DataSource = dt;
            Gv_AttestationAddnAddress.DataBind();

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void IbtnRemove_AttestationAddnAddress_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            string[] index = ((ImageButton)sender).CommandArgument.ToString().Split(',');
            string RowId = index[0];
            DataTable dt = (DataTable)ViewState["CurrentTable_AttestationAddnAddress"];
            if (!string.IsNullOrEmpty(index[1].ToString()))
            {
                DataRow[] myrow = dt.Select("AttenAddnAddressID='" + index[1] + "'");
                foreach (DataRow r in myrow)
                {
                    r.Delete();
                }

                string str = obj_JobUser.Update_AttestationAddnAddressAttnDeleteStatus(index[1].ToString());

                Gv_AttestationAddnAddress.DataSource = dt;
                Gv_AttestationAddnAddress.DataBind();

                BindAttestationAddnAddress();
            }
            else
            {
                DataRow[] myrow = dt.Select("RowNumber='" + RowId + "'");
                foreach (DataRow r in myrow)
                {
                    r.Delete();
                }
                Gv_AttestationAddnAddress.DataSource = dt;
                Gv_AttestationAddnAddress.DataBind();
                SetPreviousData_AttestationAddnAddress();
            }


        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void SetPreviousData_AttestationAddnAddress()
    {
        try
        {
            if (ViewState["CurrentTable_AttestationAddnAddress"] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_AttestationAddnAddress"];
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {

                        Label lblAttenAddnAddressID = (Label)Gv_AttestationAddnAddress.Rows[i].Cells[0].FindControl("lblAttenAddnAddressID");
                        Label lblApplicantId = (Label)Gv_AttestationAddnAddress.Rows[i].Cells[1].FindControl("lblApplicantId");
                        Label lblAttestationID = (Label)Gv_AttestationAddnAddress.Rows[i].Cells[1].FindControl("lblAttestationID");
                        TextBox txt_Fromdate = (TextBox)Gv_AttestationAddnAddress.Rows[i].Cells[2].FindControl("txt_Fromdate");
                        TextBox txt_Todate = (TextBox)Gv_AttestationAddnAddress.Rows[i].Cells[3].FindControl("txt_Todate");

                        TextBox txtResidentialAddress = (TextBox)Gv_AttestationAddnAddress.Rows[i].Cells[3].FindControl("txtResidentialAddress");
                        TextBox txtDistinctHeadquarters = (TextBox)Gv_AttestationAddnAddress.Rows[i].Cells[3].FindControl("txtDistinctHeadquarters");

                        lblAttenAddnAddressID.Text = dt.Rows[i]["AttenAddnAddressID"].ToString();
                        lblApplicantId.Text = dt.Rows[i]["ApplicantId"].ToString();
                        lblAttestationID.Text = dt.Rows[i]["AttestationID"].ToString();
                        txt_Fromdate.Text = dt.Rows[i]["Fromdate"].ToString();
                        txt_Todate.Text = dt.Rows[i]["Todate"].ToString();
                        txtResidentialAddress.Text = dt.Rows[i]["ResidentialAddress"].ToString();
                        txtDistinctHeadquarters.Text = dt.Rows[i]["DistinctHeadquarters"].ToString();

                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void ImgAddNew_AttestationAddnAddress_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            AddNewRowToGrid_AttestationAddnAddress();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void AddNewRowToGrid_AttestationAddnAddress()
    {
        try
        {
            if (ViewState["CurrentTable_AttestationAddnAddress"] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable_AttestationAddnAddress"];
                DataRow drCurrentRow = null;
                if (dtCurrentTable.Rows.Count > 0)
                {

                    int RowCount = dtCurrentTable.Rows.Count;
                    if (RowCount >= 7)
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' You can add max 7 Additional Address');", true);
                        return;
                    }
                    drCurrentRow = dtCurrentTable.NewRow();
                    drCurrentRow["RowNumber"] = dtCurrentTable.Rows.Count + 1;
                    dtCurrentTable.Rows.Add(drCurrentRow);
                    ViewState["CurrentTable_AttestationAddnAddress"] = dtCurrentTable;

                    for (int i = 0; i < dtCurrentTable.Rows.Count - 1; i++)
                    {
                        Label lblAttenAddnAddressID = (Label)Gv_AttestationAddnAddress.Rows[i].Cells[0].FindControl("lblAttenAddnAddressID");
                        Label lblApplicantId = (Label)Gv_AttestationAddnAddress.Rows[i].Cells[0].FindControl("lblApplicantId");
                        Label lblAttestationID = (Label)Gv_AttestationAddnAddress.Rows[i].Cells[0].FindControl("lblAttestationID");
                        TextBox txt_Fromdate = (TextBox)Gv_AttestationAddnAddress.Rows[i].Cells[1].FindControl("txt_Fromdate");
                        TextBox txt_Todate = (TextBox)Gv_AttestationAddnAddress.Rows[i].Cells[2].FindControl("txt_Todate");
                        TextBox txtResidentialAddress = (TextBox)Gv_AttestationAddnAddress.Rows[i].Cells[3].FindControl("txtResidentialAddress");
                        TextBox txtDistinctHeadquarters = (TextBox)Gv_AttestationAddnAddress.Rows[i].Cells[4].FindControl("txtDistinctHeadquarters");

                        if (!string.IsNullOrEmpty(lblAttenAddnAddressID.Text))
                        {
                            dtCurrentTable.Rows[i]["AttenAddnAddressID"] = lblAttenAddnAddressID.Text;
                        }

                        if (!string.IsNullOrEmpty(lblApplicantId.Text))
                        {
                            dtCurrentTable.Rows[i]["ApplicantId"] = lblApplicantId.Text;
                        }

                        if (!string.IsNullOrEmpty(lblAttestationID.Text))
                        {
                            dtCurrentTable.Rows[i]["AttestationID"] = lblAttestationID.Text;
                        }

                        dtCurrentTable.Rows[i]["Fromdate"] = txt_Fromdate.Text;
                        dtCurrentTable.Rows[i]["Todate"] = txt_Todate.Text;
                        dtCurrentTable.Rows[i]["ResidentialAddress"] = txtResidentialAddress.Text;
                        dtCurrentTable.Rows[i]["DistinctHeadquarters"] = txtDistinctHeadquarters.Text;

                    }

                    Gv_AttestationAddnAddress.DataSource = dtCurrentTable;
                    Gv_AttestationAddnAddress.DataBind();
                }
            }
            SetPreviousData_AttestationAddnAddress();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void Gv_AttestationAddnAddress_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
                    || e.Row.RowState == DataControlRowState.Normal
                    || e.Row.RowState == DataControlRowState.Selected))
            {
                ImageButton IbtnRemove_AttestationAddnAddress = (ImageButton)e.Row.FindControl("IbtnRemove_AttestationAddnAddress");
                if (Gv_AttestationAddnAddress.Rows.Count == 0)
                {
                    IbtnRemove_AttestationAddnAddress.Visible = false;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindAttestationAddnAddress()
    {
        try
        {
            string where = " where ApplicantId=" + hfApplicant_Id.Value.ToString() + " and Status='App' and Del_sts='N'";
            DataSet ds = obj_JobUser.GetAttestationAddnAddressAttn(where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                Gv_AttestationAddnAddress.DataSource = ds.Tables[0];
                Gv_AttestationAddnAddress.DataBind();
                ViewState["CurrentTable_AttestationAddnAddress"] = ds.Tables[0];
                SetPreviousData_AttestationAddnAddress();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #endregion
    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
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
    public string RemoveSpecialChars(string str)
    {
        // Create  a string array and add the special characters you want to remove
        string[] chars = new string[] { ",", ".", "/", "!", "@", "#", "$", "%", "^", "*", "'", "\"", ";", "_", "(", ")", ":", "|", "[", "]" };
        //Iterate the number of times based on the String array length.
        return str;
    }
    //
    #region EducationalQualificationAttn
    private void SetInitialRow_EducationalQualificationAttn()
    {
        try
        {
            DataTable dt = new DataTable();
            DataRow dr = null;
            dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
            dt.Columns.Add(new DataColumn("EducationalAttnId", typeof(string)));
            dt.Columns.Add(new DataColumn("AttestationID", typeof(string)));
            dt.Columns.Add(new DataColumn("ApplicantId", typeof(string)));
            dt.Columns.Add(new DataColumn("SchoolNameFullAddress", typeof(string)));
            dt.Columns.Add(new DataColumn("EnteringDate", typeof(string)));
            dt.Columns.Add(new DataColumn("LeavingDate", typeof(string)));
            dt.Columns.Add(new DataColumn("ExaminationPassedAppearing", typeof(string)));

            dr = dt.NewRow();

            dr["RowNumber"] = 1;
            dr["EducationalAttnId"] = string.Empty;
            dr["AttestationID"] = string.Empty;
            dr["ApplicantId"] = string.Empty;
            dr["SchoolNameFullAddress"] = string.Empty;
            dr["EnteringDate"] = string.Empty;
            dr["LeavingDate"] = string.Empty;
            dr["ExaminationPassedAppearing"] = string.Empty;


            dt.Rows.Add(dr);
            //Store the DataTable in ViewState for future reference 
            ViewState["CurrentTable_EducationalQualificationAttn"] = dt;
            //Bind the Gridview 
            gvEducationalQualificationAttn.DataSource = dt;
            gvEducationalQualificationAttn.DataBind();

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void IbtnRemove_EducationalQualificationAttn_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            string[] index = ((ImageButton)sender).CommandArgument.ToString().Split(',');
            string RowId = index[0];
            DataTable dt = (DataTable)ViewState["CurrentTable_EducationalQualificationAttn"];
            if (!string.IsNullOrEmpty(index[1].ToString()))
            {
                DataRow[] myrow = dt.Select("EducationalAttnId='" + index[1] + "'");
                foreach (DataRow r in myrow)
                {
                    r.Delete();
                }
                string str = obj_JobUser.Update_EducationalQualificationAttnDeleteStatus(index[1].ToString());
                gvEducationalQualificationAttn.DataSource = dt;
                gvEducationalQualificationAttn.DataBind();
                BindEducationalQualificationAttn();
            }
            else
            {
                DataRow[] myrow = dt.Select("RowNumber='" + RowId + "'");
                foreach (DataRow r in myrow)
                {
                    r.Delete();
                }
                gvEducationalQualificationAttn.DataSource = dt;
                gvEducationalQualificationAttn.DataBind();
                SetPreviousData_EducationalQualificationAttn();
            }


        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void SetPreviousData_EducationalQualificationAttn()
    {
        try
        {
            if (ViewState["CurrentTable_EducationalQualificationAttn"] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_EducationalQualificationAttn"];
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {

                        Label lblEducationalAttnId = (Label)gvEducationalQualificationAttn.Rows[i].Cells[0].FindControl("lblEducationalAttnId");
                        Label lblAttestationID = (Label)gvEducationalQualificationAttn.Rows[i].Cells[1].FindControl("lblAttestationID");
                        Label lblApplicantId = (Label)gvEducationalQualificationAttn.Rows[i].Cells[1].FindControl("lblApplicantId");

                        TextBox txtSchoolNameFullAddress = (TextBox)gvEducationalQualificationAttn.Rows[i].Cells[2].FindControl("txtSchoolNameFullAddress");
                        TextBox txtEnteringDate = (TextBox)gvEducationalQualificationAttn.Rows[i].Cells[3].FindControl("txtEnteringDate");
                        TextBox txtLeavingDate = (TextBox)gvEducationalQualificationAttn.Rows[i].Cells[3].FindControl("txtLeavingDate");
                        TextBox txtExaminationPassedAppearing = (TextBox)gvEducationalQualificationAttn.Rows[i].Cells[3].FindControl("txtExaminationPassedAppearing");

                        lblEducationalAttnId.Text = dt.Rows[i]["EducationalAttnId"].ToString();
                        lblAttestationID.Text = dt.Rows[i]["AttestationID"].ToString();
                        lblApplicantId.Text = dt.Rows[i]["ApplicantId"].ToString();
                        txtSchoolNameFullAddress.Text = dt.Rows[i]["SchoolNameFullAddress"].ToString();
                        txtEnteringDate.Text = dt.Rows[i]["EnteringDate"].ToString();
                        txtLeavingDate.Text = dt.Rows[i]["LeavingDate"].ToString();
                        txtExaminationPassedAppearing.Text = dt.Rows[i]["ExaminationPassedAppearing"].ToString();

                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void ImgAddNew_EducationalQualificationAttn_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            //AddNewRowToGrid_AttestationAddnAddress();
            AddNewRowToGrid_EducationalQualificationAttn();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void ImgAddNew_EducationalQualificationAttn_Click()
    {
        try
        {
            if (ViewState["CurrentTable_EducationalQualificationAttn"] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable_EducationalQualificationAttn"];
                DataRow drCurrentRow = null;
                if (dtCurrentTable.Rows.Count > 0)
                {

                    int RowCount = dtCurrentTable.Rows.Count;
                    if (RowCount >= 7)
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' You can add max 7 Additional Address');", true);
                        return;
                    }
                    drCurrentRow = dtCurrentTable.NewRow();
                    drCurrentRow["RowNumber"] = dtCurrentTable.Rows.Count + 1;
                    dtCurrentTable.Rows.Add(drCurrentRow);
                    ViewState["CurrentTable_EducationalQualificationAttn"] = dtCurrentTable;

                    for (int i = 0; i < dtCurrentTable.Rows.Count - 1; i++)
                    {
                        Label lblEducationalAttnId = (Label)gvEducationalQualificationAttn.Rows[i].Cells[0].FindControl("lblEducationalAttnId");
                        Label lblAttestationID = (Label)gvEducationalQualificationAttn.Rows[i].Cells[1].FindControl("lblAttestationID");
                        Label lblApplicantId = (Label)gvEducationalQualificationAttn.Rows[i].Cells[1].FindControl("lblApplicantId");
                        TextBox txtSchoolNameFullAddress = (TextBox)gvEducationalQualificationAttn.Rows[i].Cells[2].FindControl("txtSchoolNameFullAddress");
                        TextBox txtEnteringDate = (TextBox)gvEducationalQualificationAttn.Rows[i].Cells[3].FindControl("txtEnteringDate");
                        TextBox txtLeavingDate = (TextBox)gvEducationalQualificationAttn.Rows[i].Cells[3].FindControl("txtLeavingDate");
                        TextBox txtExaminationPassedAppearing = (TextBox)gvEducationalQualificationAttn.Rows[i].Cells[2].FindControl("txtExaminationPassedAppearing");

                        dtCurrentTable.Rows[i]["EducationalAttnId"] = lblEducationalAttnId.Text;
                        dtCurrentTable.Rows[i]["AttestationID"] = lblAttestationID.Text;

                        //if (!string.IsNullOrEmpty(lblEducationalAttnId.Text))
                        //{
                        //    dtCurrentTable.Rows[i]["EducationalAttnId"] = lblEducationalAttnId.Text;
                        //}
                        //if (!string.IsNullOrEmpty(lblAttestationID.Text))
                        //{
                        //    dtCurrentTable.Rows[i]["AttestationID"] = lblAttestationID.Text;
                        //}
                        dtCurrentTable.Rows[i]["ApplicantId"] = lblApplicantId.Text;
                        dtCurrentTable.Rows[i]["SchoolNameFullAddress"] = txtSchoolNameFullAddress.Text;
                        dtCurrentTable.Rows[i]["EnteringDate"] = txtEnteringDate.Text;
                        dtCurrentTable.Rows[i]["LeavingDate"] = txtLeavingDate.Text;
                        dtCurrentTable.Rows[i]["ExaminationPassedAppearing"] = txtExaminationPassedAppearing.Text;

                    }
                    gvEducationalQualificationAttn.DataSource = dtCurrentTable;
                    gvEducationalQualificationAttn.DataBind();
                }
            }
            SetPreviousData_EducationalQualificationAttn();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void gvEducationalQualificationAttn_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
                    || e.Row.RowState == DataControlRowState.Normal
                    || e.Row.RowState == DataControlRowState.Selected))
            {
                ImageButton IbtnRemove_EducationalQualificationAttn = (ImageButton)e.Row.FindControl("IbtnRemove_EducationalQualificationAttn");
                if (gvEducationalQualificationAttn.Rows.Count == 0)
                {
                    IbtnRemove_EducationalQualificationAttn.Visible = false;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void AddNewRowToGrid_EducationalQualificationAttn()
    {
        try
        {
            if (ViewState["CurrentTable_EducationalQualificationAttn"] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable_EducationalQualificationAttn"];
                DataRow drCurrentRow = null;
                if (dtCurrentTable.Rows.Count > 0)
                {

                    int RowCount = dtCurrentTable.Rows.Count;
                    if (RowCount >= 7)
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' You can add max 7 Additional Address');", true);
                        return;
                    }
                    drCurrentRow = dtCurrentTable.NewRow();
                    drCurrentRow["RowNumber"] = dtCurrentTable.Rows.Count + 1;
                    dtCurrentTable.Rows.Add(drCurrentRow);
                    ViewState["CurrentTable_EducationalQualificationAttn"] = dtCurrentTable;

                    for (int i = 0; i < dtCurrentTable.Rows.Count - 1; i++)
                    {
                        Label lblEducationalAttnId = (Label)gvEducationalQualificationAttn.Rows[i].Cells[0].FindControl("lblEducationalAttnId");
                        Label lblAttestationID = (Label)gvEducationalQualificationAttn.Rows[i].Cells[1].FindControl("lblAttestationID");
                        Label lblApplicantId = (Label)gvEducationalQualificationAttn.Rows[i].Cells[1].FindControl("lblApplicantId");

                        TextBox txtSchoolNameFullAddress = (TextBox)gvEducationalQualificationAttn.Rows[i].Cells[2].FindControl("txtSchoolNameFullAddress");
                        TextBox txtEnteringDate = (TextBox)gvEducationalQualificationAttn.Rows[i].Cells[3].FindControl("txtEnteringDate");
                        TextBox txtLeavingDate = (TextBox)gvEducationalQualificationAttn.Rows[i].Cells[3].FindControl("txtLeavingDate");
                        TextBox txtExaminationPassedAppearing = (TextBox)gvEducationalQualificationAttn.Rows[i].Cells[2].FindControl("txtExaminationPassedAppearing");

                        if (!string.IsNullOrEmpty(lblEducationalAttnId.Text))
                        {
                            dtCurrentTable.Rows[i]["EducationalAttnId"] = lblEducationalAttnId.Text;
                        }
                        if (!string.IsNullOrEmpty(lblAttestationID.Text))
                        {
                            dtCurrentTable.Rows[i]["AttestationID"] = lblAttestationID.Text;
                        }
                        if (!string.IsNullOrEmpty(lblApplicantId.Text))
                        {
                            dtCurrentTable.Rows[i]["ApplicantId"] = lblApplicantId.Text;
                        }

                        dtCurrentTable.Rows[i]["SchoolNameFullAddress"] = txtSchoolNameFullAddress.Text;
                        dtCurrentTable.Rows[i]["EnteringDate"] = txtEnteringDate.Text;
                        dtCurrentTable.Rows[i]["LeavingDate"] = txtLeavingDate.Text;
                        dtCurrentTable.Rows[i]["ExaminationPassedAppearing"] = txtExaminationPassedAppearing.Text;

                    }
                    gvEducationalQualificationAttn.DataSource = dtCurrentTable;
                    gvEducationalQualificationAttn.DataBind();
                }
            }
            SetPreviousData_EducationalQualificationAttn();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void BindEducationalQualificationAttn()
    {
        try
        {
            string where = " where ApplicantId=" + hfApplicant_Id.Value.ToString() + " and Status='App' and Del_sts='N'";
            DataSet ds = obj_JobUser.GetEducationalQualificationAttn(where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                gvEducationalQualificationAttn.DataSource = ds.Tables[0];
                gvEducationalQualificationAttn.DataBind();
                ViewState["CurrentTable_EducationalQualificationAttn"] = ds.Tables[0];
                SetPreviousData_EducationalQualificationAttn();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #endregion
    //
    #region EducationalQualificationAttn
    private void SetInitialRow_EmploymentDetailsAttn()
    {
        try
        {
            DataTable dt = new DataTable();
            DataRow dr = null;
            dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
            dt.Columns.Add(new DataColumn("EmpAttnId", typeof(string)));
            dt.Columns.Add(new DataColumn("AttestationID", typeof(string)));
            dt.Columns.Add(new DataColumn("ApplicantId", typeof(string)));
            dt.Columns.Add(new DataColumn("EmpFrom", typeof(string)));
            dt.Columns.Add(new DataColumn("EmpTo", typeof(string)));
            dt.Columns.Add(new DataColumn("PostEmpCategory", typeof(string)));
            dt.Columns.Add(new DataColumn("EmpNameAddress", typeof(string)));
            dt.Columns.Add(new DataColumn("EmpReasonLeaving", typeof(string)));

            dr = dt.NewRow();

            dr["RowNumber"] = 1;
            dr["EmpAttnId"] = string.Empty;
            dr["AttestationID"] = string.Empty;
            dr["ApplicantId"] = string.Empty;
            dr["EmpFrom"] = string.Empty;
            dr["EmpTo"] = string.Empty;
            dr["PostEmpCategory"] = string.Empty;
            dr["EmpNameAddress"] = string.Empty;
            dr["EmpReasonLeaving"] = string.Empty;


            dt.Rows.Add(dr);
            //Store the DataTable in ViewState for future reference 
            ViewState["CurrentTable_EmploymentDetailsAttn"] = dt;
            //Bind the Gridview 
            gvEmploymentDetailsAttn.DataSource = dt;
            gvEmploymentDetailsAttn.DataBind();

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void IbtnRemove_EmploymentDetailsAttn_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            string[] index = ((ImageButton)sender).CommandArgument.ToString().Split(',');
            string RowId = index[0];
            DataTable dt = (DataTable)ViewState["CurrentTable_EmploymentDetailsAttn"];
            if (!string.IsNullOrEmpty(index[1].ToString()))
            {
                DataRow[] myrow = dt.Select("EmpAttnId='" + index[1] + "'");
                foreach (DataRow r in myrow)
                {
                    r.Delete();
                }
                string str = obj_JobUser.Update_EmploymentDetailsAttnDeleteStatus(index[1].ToString());
                gvEmploymentDetailsAttn.DataSource = dt;
                gvEmploymentDetailsAttn.DataBind();
                BindEmploymentDetailsAttn();
            }
            else
            {
                DataRow[] myrow = dt.Select("RowNumber='" + RowId + "'");
                foreach (DataRow r in myrow)
                {
                    r.Delete();
                }
                gvEmploymentDetailsAttn.DataSource = dt;
                gvEmploymentDetailsAttn.DataBind();
                SetPreviousData_EmploymentDetailsAttn();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void SetPreviousData_EmploymentDetailsAttn()
    {
        try
        {
            if (ViewState["CurrentTable_EmploymentDetailsAttn"] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_EmploymentDetailsAttn"];
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {

                        Label lblEmpAttnId = (Label)gvEmploymentDetailsAttn.Rows[i].Cells[0].FindControl("lblEmpAttnId");
                        Label lblAttestationID = (Label)gvEmploymentDetailsAttn.Rows[i].Cells[1].FindControl("lblAttestationID");
                        Label lblApplicantId = (Label)gvEmploymentDetailsAttn.Rows[i].Cells[1].FindControl("lblApplicantId");

                        TextBox txtEmpFrom = (TextBox)gvEmploymentDetailsAttn.Rows[i].Cells[2].FindControl("txtEmpFrom");
                        TextBox txtEmpTo = (TextBox)gvEmploymentDetailsAttn.Rows[i].Cells[3].FindControl("txtEmpTo");
                        TextBox txtPostEmpCategory = (TextBox)gvEmploymentDetailsAttn.Rows[i].Cells[3].FindControl("txtPostEmpCategory");
                        TextBox txtEmpNameAddress = (TextBox)gvEmploymentDetailsAttn.Rows[i].Cells[3].FindControl("txtEmpNameAddress");
                        TextBox txtEmpReasonLeaving = (TextBox)gvEmploymentDetailsAttn.Rows[i].Cells[3].FindControl("txtEmpReasonLeaving");

                        lblEmpAttnId.Text = dt.Rows[i]["EmpAttnId"].ToString();
                        lblAttestationID.Text = dt.Rows[i]["AttestationID"].ToString();
                        lblApplicantId.Text = dt.Rows[i]["ApplicantId"].ToString();
                        txtEmpFrom.Text = dt.Rows[i]["EmpFrom"].ToString();
                        txtEmpTo.Text = dt.Rows[i]["EmpTo"].ToString();
                        txtPostEmpCategory.Text = dt.Rows[i]["PostEmpCategory"].ToString();
                        txtEmpNameAddress.Text = dt.Rows[i]["EmpNameAddress"].ToString();
                        txtEmpReasonLeaving.Text = dt.Rows[i]["EmpReasonLeaving"].ToString();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void ImgAddNew_EmploymentDetailsAttn_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            AddNewRowToGrid_EmploymentDetailsAttn();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void ImgAddNew_EmploymentDetailsAttn_Click()
    {
        try
        {
            if (ViewState["CurrentTable_EmploymentDetailsAttn"] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable_EmploymentDetailsAttn"];
                DataRow drCurrentRow = null;
                if (dtCurrentTable.Rows.Count > 0)
                {
                    int RowCount = dtCurrentTable.Rows.Count;
                    if (RowCount >= 7)
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' You can add max 7 Additional Address');", true);
                        return;
                    }
                    drCurrentRow = dtCurrentTable.NewRow();
                    drCurrentRow["RowNumber"] = dtCurrentTable.Rows.Count + 1;
                    dtCurrentTable.Rows.Add(drCurrentRow);
                    ViewState["CurrentTable_EmploymentDetailsAttn"] = dtCurrentTable;

                    for (int i = 0; i < dtCurrentTable.Rows.Count - 1; i++)
                    {
                        Label lblEmpAttnId = (Label)gvEmploymentDetailsAttn.Rows[i].Cells[0].FindControl("lblEmpAttnId");
                        Label lblAttestationID = (Label)gvEmploymentDetailsAttn.Rows[i].Cells[1].FindControl("lblAttestationID");
                        Label lblApplicantId = (Label)gvEmploymentDetailsAttn.Rows[i].Cells[1].FindControl("lblApplicantId");
                        TextBox txtEmpFrom = (TextBox)gvEmploymentDetailsAttn.Rows[i].Cells[2].FindControl("txtEmpFrom");
                        TextBox txtEmpTo = (TextBox)gvEmploymentDetailsAttn.Rows[i].Cells[3].FindControl("txtEmpTo");
                        TextBox txtPostEmpCategory = (TextBox)gvEmploymentDetailsAttn.Rows[i].Cells[3].FindControl("txtPostEmpCategory");
                        TextBox txtEmpNameAddress = (TextBox)gvEmploymentDetailsAttn.Rows[i].Cells[2].FindControl("txtEmpNameAddress");
                        TextBox txtEmpReasonLeaving = (TextBox)gvEmploymentDetailsAttn.Rows[i].Cells[2].FindControl("txtEmpReasonLeaving");

                        if (!string.IsNullOrEmpty(lblEmpAttnId.Text))
                        {
                            dtCurrentTable.Rows[i]["EmpAttnId"] = lblEmpAttnId.Text;
                        }
                        if (!string.IsNullOrEmpty(lblAttestationID.Text))
                        {
                            dtCurrentTable.Rows[i]["AttestationID"] = lblAttestationID.Text;
                        }
                        if (!string.IsNullOrEmpty(lblApplicantId.Text))
                        {
                            dtCurrentTable.Rows[i]["ApplicantId"] = lblApplicantId.Text;
                        }
                     
                        dtCurrentTable.Rows[i]["EmpFrom"] = txtEmpFrom.Text;
                        dtCurrentTable.Rows[i]["EmpTo"] = txtEmpTo.Text;
                        dtCurrentTable.Rows[i]["PostEmpCategory"] = txtPostEmpCategory.Text;
                        dtCurrentTable.Rows[i]["EmpNameAddress"] = txtEmpNameAddress.Text;
                        dtCurrentTable.Rows[i]["EmpReasonLeaving"] = txtEmpReasonLeaving.Text;

                    }
                    gvEmploymentDetailsAttn.DataSource = dtCurrentTable;
                    gvEmploymentDetailsAttn.DataBind();
                }
            }
            SetPreviousData_EmploymentDetailsAttn();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void gvEmploymentDetailsAttn_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
                    || e.Row.RowState == DataControlRowState.Normal
                    || e.Row.RowState == DataControlRowState.Selected))
            {
                ImageButton IbtnRemove_EmploymentDetailsAttn = (ImageButton)e.Row.FindControl("IbtnRemove_EmploymentDetailsAttn");
                if (gvEmploymentDetailsAttn.Rows.Count == 0)
                {
                    IbtnRemove_EmploymentDetailsAttn.Visible = false;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void AddNewRowToGrid_EmploymentDetailsAttn()
    {
        try
        {
            if (ViewState["CurrentTable_EmploymentDetailsAttn"] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable_EmploymentDetailsAttn"];
                DataRow drCurrentRow = null;
                if (dtCurrentTable.Rows.Count > 0)
                {

                    int RowCount = dtCurrentTable.Rows.Count;
                    if (RowCount >= 7)
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' You can add max 7 Additional Address');", true);
                        return;
                    }
                    drCurrentRow = dtCurrentTable.NewRow();
                    drCurrentRow["RowNumber"] = dtCurrentTable.Rows.Count + 1;
                    dtCurrentTable.Rows.Add(drCurrentRow);
                    ViewState["CurrentTable_EmploymentDetailsAttn"] = dtCurrentTable;

                    for (int i = 0; i < dtCurrentTable.Rows.Count - 1; i++)
                    {
                        Label lblEmpAttnId = (Label)gvEmploymentDetailsAttn.Rows[i].Cells[0].FindControl("lblEmpAttnId");
                        Label lblAttestationID = (Label)gvEmploymentDetailsAttn.Rows[i].Cells[1].FindControl("lblAttestationID");
                        Label lblApplicantId = (Label)gvEmploymentDetailsAttn.Rows[i].Cells[1].FindControl("lblApplicantId");

                        TextBox txtEmpFrom = (TextBox)gvEmploymentDetailsAttn.Rows[i].Cells[2].FindControl("txtEmpFrom");
                        TextBox txtEmpTo = (TextBox)gvEmploymentDetailsAttn.Rows[i].Cells[3].FindControl("txtEmpTo");
                        TextBox txtPostEmpCategory = (TextBox)gvEmploymentDetailsAttn.Rows[i].Cells[3].FindControl("txtPostEmpCategory");
                        TextBox txtEmpNameAddress = (TextBox)gvEmploymentDetailsAttn.Rows[i].Cells[2].FindControl("txtEmpNameAddress");
                        TextBox txtEmpReasonLeaving = (TextBox)gvEmploymentDetailsAttn.Rows[i].Cells[2].FindControl("txtEmpReasonLeaving");

                        if (!string.IsNullOrEmpty(lblEmpAttnId.Text))
                        {
                            dtCurrentTable.Rows[i]["EmpAttnId"] = lblEmpAttnId.Text;
                        }
                        if (!string.IsNullOrEmpty(lblAttestationID.Text))
                        {
                            dtCurrentTable.Rows[i]["AttestationID"] = lblAttestationID.Text;
                        }
                        if (!string.IsNullOrEmpty(lblApplicantId.Text))
                        {
                            dtCurrentTable.Rows[i]["ApplicantId"] = lblApplicantId.Text;
                        }
                     

                        dtCurrentTable.Rows[i]["EmpFrom"] = txtEmpFrom.Text;
                        dtCurrentTable.Rows[i]["EmpTo"] = txtEmpTo.Text;
                        dtCurrentTable.Rows[i]["PostEmpCategory"] = txtPostEmpCategory.Text;
                        dtCurrentTable.Rows[i]["EmpNameAddress"] = txtEmpNameAddress.Text;
                        dtCurrentTable.Rows[i]["EmpReasonLeaving"] = txtEmpReasonLeaving.Text;


                    }
                    gvEmploymentDetailsAttn.DataSource = dtCurrentTable;
                    gvEmploymentDetailsAttn.DataBind();
                }
            }
            SetPreviousData_EmploymentDetailsAttn();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindEmploymentDetailsAttn()
    {
        try
        {
            string where = " where ApplicantId=" + hfApplicant_Id.Value.ToString() + " and Status='App' and Del_sts='N'";
            DataSet ds = obj_JobUser.GetEmploymentDetailsAttn(where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                gvEmploymentDetailsAttn.DataSource = ds.Tables[0];
                gvEmploymentDetailsAttn.DataBind();
                ViewState["CurrentTable_EmploymentDetailsAttn"] = ds.Tables[0];
                SetPreviousData_EmploymentDetailsAttn();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #endregion

    public void Binddata()
    {
        string Where = "  Where  ";
        Where += "  dbo_mdl.tbl_Attestation.Job_Id='" + objdal.Decode(Request.QueryString["id"]) + "'  and ";
        Where += "  dbo_mdl.tbl_Attestation.reg_Id='" + objdal.Decode(Request.QueryString["reg_Id"]) + "' ";
        Where += "  and  dbo_mdl.tbl_Attestation.Status='APP' and  dbo_mdl.tbl_Attestation.Del_Sts='N'  ";
        DataSet ds = obj_JobUser.GetAttestationDetailWhereClause(Where);
        if (ds.Tables[0].Rows.Count > 0)
        {

            hfAttn_Id.Value = ds.Tables[0].Rows[0]["Attn_Id"].ToString();
            txtName.Text = ds.Tables[0].Rows[0]["Name"].ToString();
            txtPresentResidentialAddress.Text = ds.Tables[0].Rows[0]["PresentResidentialAddress"].ToString();
            txtPoliceStationNearestAddress.Text = ds.Tables[0].Rows[0]["PoliceStationNearestAddress"].ToString();
            txtAuthorityCompleteAddress.Text = ds.Tables[0].Rows[0]["AuthorityCompleteAddress"].ToString();
            txtHomeAddress.Text = ds.Tables[0].Rows[0]["HomeAddress"].ToString();
            txtROPakAddress.Text = ds.Tables[0].Rows[0]["ROPakAddress"].ToString();

            txtFName.Text = ds.Tables[0].Rows[0]["FName"].ToString();
            txtFBirthPlace.Text = ds.Tables[0].Rows[0]["FBirthPlace"].ToString();
            txtFOccupation.Text = ds.Tables[0].Rows[0]["FOccupation"].ToString();
            txtFPostalAddress.Text = ds.Tables[0].Rows[0]["FPostalAddress"].ToString();
            txtFHomeAddress.Text = ds.Tables[0].Rows[0]["FHomeAddress"].ToString();

            txtMName.Text = ds.Tables[0].Rows[0]["MName"].ToString();
            txtMBirthPlace.Text = ds.Tables[0].Rows[0]["MBirthPlace"].ToString();
            txtMOccupation.Text = ds.Tables[0].Rows[0]["MOccupation"].ToString();
            txtMPostalAddress.Text = ds.Tables[0].Rows[0]["MPostalAddress"].ToString();
            txtMHomeAddress.Text = ds.Tables[0].Rows[0]["MHomeAddress"].ToString();

            txtWHName.Text = ds.Tables[0].Rows[0]["WHName"].ToString();
            txtWHSBirthPlace.Text = ds.Tables[0].Rows[0]["WHSBirthPlace"].ToString();
            txtWHSOccupation.Text = ds.Tables[0].Rows[0]["WHSOccupation"].ToString();
            txtWHSPostalAddress.Text = ds.Tables[0].Rows[0]["WHSPostalAddress"].ToString();
            txtWHSHomeAddress.Text = ds.Tables[0].Rows[0]["WHSHomeAddress"].ToString();

            txtBName.Text = ds.Tables[0].Rows[0]["BName"].ToString();
            txtBBirthPlace.Text = ds.Tables[0].Rows[0]["BBirthPlace"].ToString();
            txtBOccupation.Text = ds.Tables[0].Rows[0]["BOccupation"].ToString();
            txtBPostalAddress.Text = ds.Tables[0].Rows[0]["BPostalAddress"].ToString();
            txtBHomeAddress.Text = ds.Tables[0].Rows[0]["BHomeAddress"].ToString();

            txtSName.Text = ds.Tables[0].Rows[0]["SName"].ToString();
            txtSBirthPlace.Text = ds.Tables[0].Rows[0]["SBirthPlace"].ToString();
            txtSOccupation.Text = ds.Tables[0].Rows[0]["SOccupation"].ToString();
            txtSPostalAddress.Text = ds.Tables[0].Rows[0]["SPostalAddress"].ToString();
            txtSHomeAddress.Text = ds.Tables[0].Rows[0]["SHomeAddress"].ToString();

            txtForeignChildName1.Text = ds.Tables[0].Rows[0]["ForeignChildName1"].ToString();
            txtForeignChildNationality1.Text = ds.Tables[0].Rows[0]["ForeignChildNationality1"].ToString();
            txtForeignChildBirthPlace1.Text = ds.Tables[0].Rows[0]["ForeignChildBirthPlace1"].ToString();
            txtForeignChildCountryStuding1.Text = ds.Tables[0].Rows[0]["ForeignChildCountryStuding1"].ToString();
            txtForeignChildStudingCountryDate1.Text = ds.Tables[0].Rows[0]["ForeignChildStudingCountryDate1"].ToString();

            txtForeignChildName2.Text = ds.Tables[0].Rows[0]["ForeignChildName2"].ToString();
            txtForeignChildNationality2.Text = ds.Tables[0].Rows[0]["ForeignChildNationality2"].ToString();
            txtForeignChildBirthPlace2.Text = ds.Tables[0].Rows[0]["ForeignChildBirthPlace2"].ToString();
            txtForeignChildCountryStuding2.Text = ds.Tables[0].Rows[0]["ForeignChildCountryStuding2"].ToString();
            txtForeignChildStudingCountryDate2.Text = ds.Tables[0].Rows[0]["ForeignChildStudingCountryDate2"].ToString();

            txtNationality.Text = ds.Tables[0].Rows[0]["Nationality"].ToString();
            txtDOB.Text = ds.Tables[0].Rows[0]["DOB"].ToString();
            txtPresentAge.Text = ds.Tables[0].Rows[0]["PresentAge"].ToString();
            txtAgeAtMatriculation.Text = ds.Tables[0].Rows[0]["AgeAtMatriculation"].ToString();
            txtPlaceofBirth.Text = ds.Tables[0].Rows[0]["PlaceofBirth"].ToString();

            txtDistrictStateToBelong.Text = ds.Tables[0].Rows[0]["DistrictStateToBelong"].ToString();
            txtDistrictStateToOriginallyBelong.Text = ds.Tables[0].Rows[0]["DistrictStateToOriginallyBelong"].ToString();
            txtReligion.Text = ds.Tables[0].Rows[0]["Religion"].ToString();
            txtIsMemberOfScheduleCaste.Text = ds.Tables[0].Rows[0]["IsMemberOfScheduleCaste"].ToString();
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Filename_castecert"].ToString()))
            {
                string imgUrl = "~/MDLJobPortal/writereaddata/Documents/" + ds.Tables[0].Rows[0]["Filename_castecert"].ToString();
                a_caste.Visible = true;
                a_caste.HRef = imgUrl;
                hf_file.Value = ds.Tables[0].Rows[0]["Filename_castecert"].ToString();
            }
            else
            {
                a_caste.Visible = false;
            }


            rbtnArrestedSts.SelectedValue = ds.Tables[0].Rows[0]["ArrestedSts"].ToString();
            rbtnProsecutedSts.SelectedValue = ds.Tables[0].Rows[0]["ProsecutedSts"].ToString();
            rbtnDetentionSts.SelectedValue = ds.Tables[0].Rows[0]["DetentionSts"].ToString();
            rbtnBoundDownSts.SelectedValue = ds.Tables[0].Rows[0]["BoundDownSts"].ToString();
            rbtnFinedByCourtSts.SelectedValue = ds.Tables[0].Rows[0]["FinedByCourtSts"].ToString();
            rbtnConvictedCourtOfLawSts.SelectedValue = ds.Tables[0].Rows[0]["ConvictedCourtOfLawSts"].ToString();
            rbtnDebarredRusticatedSts.SelectedValue = ds.Tables[0].Rows[0]["DebarredRusticatedSts"].ToString();
            rbtnDebarredPublicServiceSts.SelectedValue = ds.Tables[0].Rows[0]["DebarredPublicServiceSts"].ToString();
            rbtnCasePendingCourtSts.SelectedValue = ds.Tables[0].Rows[0]["CasePendingCourtSts"].ToString();
            rbtnCasePendingAgainstUniversitySts.SelectedValue = ds.Tables[0].Rows[0]["CasePendingAgainstUniversitySts"].ToString();
            rbtnDischargeTrainingInstitutionSts.SelectedValue = ds.Tables[0].Rows[0]["DischargeTrainingInstitutionSts"].ToString();
            txtResponsiblePerson1.Text = ds.Tables[0].Rows[0]["ResponsiblePerson1"].ToString();
            txtResponsiblePerson2.Text = ds.Tables[0].Rows[0]["ResponsiblePerson2"].ToString();
            txtcasedetails.Text = ds.Tables[0].Rows[0]["Case_details"].ToString();
        }

    }

    protected void txtDOB_TextChanged(object sender, EventArgs e)
    {
        GetPresentAge();
    }

    public void GetPresentAge()
    {
        try
        {
            string currentdate = DateTime.Now.ToString("MM/dd/yyyy");
            string query = " SELECT [dbo_mdl].[fn_Get_Year_Month]('" + objdal.DateConvert(txtDOB.Text.ToString()) + "','" + currentdate + "') as PresentAge ";
            DataSet ds = objdal.ExecDataSet(query);
            if (ds.Tables[0].Rows.Count > 0)
            {
                txtPresentAge.Text = ds.Tables[0].Rows[0]["PresentAge"].ToString();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }

    protected void txtIsMemberOfScheduleCaste_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (txtIsMemberOfScheduleCaste.SelectedValue == "Y")
        {
            star_caste.Visible = true;
            rfvfu_caste.Enabled = true;
        }
        else
        {
            star_caste.Visible = false;
            rfvfu_caste.Enabled = false;
        }
    }

    public string InsertCasteCertificate()
    {
        string FileName = "";
        try
        {
            if (!string.IsNullOrEmpty(fu_caste.FileName))
            {
                string filepath = Server.MapPath("~/MDLJobPortal/writereaddata/Documents/ ");
                HttpFileCollection UploadFiles = Request.Files;

                for (int i = 0; i < UploadFiles.Count; i++)
                {
                    if (UploadFiles.GetKey(i).Contains("fu_caste"))
                    {
                        HttpPostedFile UserPostedFile = UploadFiles[i];
                        string Extension = Path.GetExtension(UserPostedFile.FileName);

                        if (Extension == ".pdf" || Extension == ".PDF")
                        {
                            if (UserPostedFile.ContentLength >= 0 && UserPostedFile.ContentLength < 700000)
                            {
                                DateTime dt = DateTime.Now;
                                string date = dt.ToString();
                                date = date.ToString().Replace("/", "");
                                date = date.ToString().Replace(":", "");
                                date = date.ToString().Replace(" ", "");
                                FileName = date + "_" + System.IO.Path.GetFileName(UserPostedFile.FileName.ToString().Replace(" ", ""));
                                UserPostedFile.SaveAs(filepath + "\\" + FileName.ToString());
                                string imgUrl = "~/MDLJobPortal/writereaddata/Documents/" + FileName.ToString();
                                a_caste.Visible = true;
                                a_caste.HRef = imgUrl;
                            }
                            else
                            {
                                flag_castefile = "true";
                                lbl_ErrorMsg.Visible = true;
                                lbl_ErrorMsg.Text = "Document Upload File Size Limit Exceeds 700 KB";
                            }
                        }
                        else
                        {
                            flag_castefile = "true";
                            lbl_ErrorMsg.Visible = true;
                            lbl_ErrorMsg.Text = "Please select only pdf file.";
                        }

                    }
                }
            }
            else
            {
                FileName = hf_file.Value;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return FileName;
    }
}