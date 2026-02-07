using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using ServiceProvider;
using System.Web.UI.WebControls;
using System.Data;
using System.IO;
using Com.MDL.Services;
public partial class MDLJobPortal_fill_peme_form : JobPortalUserSession
{
    jobportal objdal = new jobportal();
    IJob_User obj_JobUser = new Job_User();
    IJob_Admin objJob = new Job_Admin();
    string flagPEME = "";
    string flagPoliceVe = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {

            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null && Request.QueryString["reg_id"] != null)
                {
                    string Where = "  Where  ";
                    Where += "  dbo_mdl.tbl_Job_Applicants.Id='" + objdal.Decode(Request.QueryString["id"]) + "'  and ";
                    Where += "  dbo_mdl.tbl_Job_Applicants.reg_Id='" + objdal.Decode(Request.QueryString["reg_Id"]) + "' ";
                    Where += " and  dbo_mdl.tbl_Job_Applicants.PEME_ShortlistDate is not null and (tbl_Job_Applicants.PEME_File IS NULL OR tbl_Job_Applicants.PEME_File = '') ";
                    DataSet ds = objJob.GetApplicantFeesDetails(Where);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        string name = ds.Tables[0].Rows[0]["salutation"].ToString() + " " + ds.Tables[0].Rows[0]["first_name"].ToString()+" ";
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["middle_name"].ToString()))
                        {
                            name += ds.Tables[0].Rows[0]["middle_name"].ToString()+" ";
                        }
                        name += ds.Tables[0].Rows[0]["last_name"].ToString();
                        lblName.Text = name;

                        hfPEMEShortlistDate.Value = ds.Tables[0].Rows[0]["PEME_ShortlistDate"].ToString();
                        hfPEMEShortlist_LastDate.Value = ds.Tables[0].Rows[0]["PEME_ExamApplyLastDate"].ToString();


                        lblJobTitle.Text = ds.Tables[0].Rows[0]["Job_title"].ToString();
                        lblJob_reg_No.Text = ds.Tables[0].Rows[0]["Job_reg_No"].ToString();
                        hfPEMEShortlistDate.Value = ds.Tables[0].Rows[0]["PEME_ShortlistDate"].ToString();
                        hfApplicant_Id.Value = ds.Tables[0].Rows[0]["Applicant_Id"].ToString();
                        string WherePEME = "  Where  ";
                        WherePEME += "  dbo_mdl.tbl_Job_Applicants.Id='" + objdal.Decode(Request.QueryString["id"]) + "'  and ";
                        WherePEME += "  dbo_mdl.tbl_Job_Applicants.reg_Id='" + objdal.Decode(Request.QueryString["reg_Id"]) + "' ";
                        DataSet dsPEME = obj_JobUser.GetPEMEDetailsWhere(WherePEME);

                        if (dsPEME.Tables[0].Rows.Count > 0)
                        {
                            txtPEMEExamDate.Text = dsPEME.Tables[0].Rows[0]["PEME_Date"].ToString();
                            txt_PhotoIdentityverified.Text = dsPEME.Tables[0].Rows[0]["PhotoIdentityVerifiedSts"].ToString();
                            txtRemarksAddnInformation.Text = dsPEME.Tables[0].Rows[0]["RemarksAddnInformation"].ToString();
                            txtFamilyHistory.Text = dsPEME.Tables[0].Rows[0]["FamilyHistory"].ToString();

                            rbtnFrequentHeadachesSts.SelectedValue = dsPEME.Tables[0].Rows[0]["FrequentHeadachesSts"].ToString();
                            rbtnAnydefectsInVisionSts.SelectedValue = dsPEME.Tables[0].Rows[0]["AnydefectsInVisionSts"].ToString();
                            rbtnHighBloodPressureSts.SelectedValue = dsPEME.Tables[0].Rows[0]["HighBloodPressureSts"].ToString();
                            rbtnHeartDiseasesSts.SelectedValue = dsPEME.Tables[0].Rows[0]["HeartDiseasesSts"].ToString();
                            rbtnChestPainSts.SelectedValue = dsPEME.Tables[0].Rows[0]["ChestPainSts"].ToString();
                            rbtnAsthmaSts.SelectedValue = dsPEME.Tables[0].Rows[0]["AsthmaSts"].ToString();
                            rbtnJointPainsSts.SelectedValue = dsPEME.Tables[0].Rows[0]["JointPainsSts"].ToString();
                            rbtnHerniaSts.SelectedValue = dsPEME.Tables[0].Rows[0]["HerniaSts"].ToString();
                            rbtnEarInfectionsSts.SelectedValue = dsPEME.Tables[0].Rows[0]["EarInfectionsSts"].ToString();
                            rbtnTyphoidSts.SelectedValue = dsPEME.Tables[0].Rows[0]["TyphoidSts"].ToString();
                            rbtnDiabetesSts.SelectedValue = dsPEME.Tables[0].Rows[0]["DiabetesSts"].ToString();
                            rbtnUrinarySts.SelectedValue = dsPEME.Tables[0].Rows[0]["UrinarySts"].ToString();
                            rbtnFitsSts.SelectedValue = dsPEME.Tables[0].Rows[0]["FitsSts"].ToString();
                            rbtnChronicNeckPainSts.SelectedValue = dsPEME.Tables[0].Rows[0]["ChronicNeckPainSts"].ToString();
                            rbtnPepticUlcerSts.SelectedValue = dsPEME.Tables[0].Rows[0]["PepticUlcerSts"].ToString();
                            rbtnVenerealDiseaseSts.SelectedValue = dsPEME.Tables[0].Rows[0]["VenerealDiseaseSts"].ToString();
                            rbtnPastAccidentsSts.SelectedValue = dsPEME.Tables[0].Rows[0]["PastAccidentsSts"].ToString();
                            rbtnPastOperationsSts.SelectedValue = dsPEME.Tables[0].Rows[0]["PastOperationsSts"].ToString();
                            rbtnPsychologicalSts.SelectedValue = dsPEME.Tables[0].Rows[0]["PsychologicalSts"].ToString();
                            rbtnSkinDiseaseSts.SelectedValue = dsPEME.Tables[0].Rows[0]["SkinDiseaseSts"].ToString();
                            rbtnKidneyStonesSts.SelectedValue = dsPEME.Tables[0].Rows[0]["KidneyStonesSts"].ToString();
                            rbtnLiverDiseaseSts.SelectedValue = dsPEME.Tables[0].Rows[0]["LiverDiseaseSts"].ToString();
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

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            object[] data = new object[30];

            data[0] = objdal.Decode(Request.QueryString["reg_id"].ToString());
            data[1] = objdal.Decode(Request.QueryString["id"]);

            data[2] = objdal.DateConvert(txtPEMEExamDate.Text.ToString()); // txtPEMEExamDate.Text.ToString();
            data[3] = txt_PhotoIdentityverified.Text.ToString();
            data[4] = rbtnFrequentHeadachesSts.SelectedValue.ToString();
            data[5] = rbtnAnydefectsInVisionSts.SelectedValue.ToString();
            data[6] = rbtnHighBloodPressureSts.SelectedValue.ToString();
            data[7] = rbtnHeartDiseasesSts.SelectedValue.ToString();
            data[8] = rbtnChestPainSts.SelectedValue.ToString();
            data[9] = rbtnAsthmaSts.SelectedValue.ToString();
            data[10] = rbtnJointPainsSts.SelectedValue.ToString();
            data[11] = rbtnHerniaSts.SelectedValue.ToString();
            data[12] = rbtnEarInfectionsSts.SelectedValue.ToString();
            data[13] = rbtnTyphoidSts.SelectedValue.ToString();
            data[14] = rbtnDiabetesSts.SelectedValue.ToString();
            data[15] = rbtnUrinarySts.SelectedValue.ToString();
            data[16] = rbtnFitsSts.SelectedValue.ToString();
            data[17] = rbtnChronicNeckPainSts.SelectedValue.ToString();
            data[18] = rbtnPepticUlcerSts.SelectedValue.ToString();
            data[19] = rbtnVenerealDiseaseSts.SelectedValue.ToString();
            data[20] = rbtnPastAccidentsSts.SelectedValue.ToString();
            data[21] = rbtnPastOperationsSts.SelectedValue.ToString();
            data[22] = rbtnPsychologicalSts.SelectedValue.ToString();
            data[23] = rbtnSkinDiseaseSts.SelectedValue.ToString();
            data[24] = rbtnKidneyStonesSts.SelectedValue.ToString();
            data[25] = rbtnLiverDiseaseSts.SelectedValue.ToString();
            data[26] = txtRemarksAddnInformation.Text.ToString();
            data[27] = txtFamilyHistory.Text.ToString();
            data[28] = IpAddress();
            data[29] = hfApplicant_Id.Value.ToString();

            string succcess = obj_JobUser.InsertUpdatePEMEDetail(data);

            if (succcess == "1" || succcess == "2")
            {
                Response.Redirect("PEME_Preview.aspx?reg_id=" + Request.QueryString["reg_id"].ToString() + "&id=" + Request.QueryString["id"].ToString(), false);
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
}
 