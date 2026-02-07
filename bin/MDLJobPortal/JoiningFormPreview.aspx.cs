using Com.MDL.Services;
using ServiceProvider;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MDLJobPortal_JoiningFormPreview : JobPortalUserSession
{
    jobportal objdal = new jobportal();
    IJob_User obj_JobUser = new Job_User();
    IJob_Admin objJob = new Job_Admin();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                Binddata();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btnEdit1_Click(object sender, EventArgs e)
    {
        Response.Redirect("JoiningForm.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(hfJob_Id.Value.ToString()), false);
    }

    protected void btnEdit2_Click(object sender, EventArgs e)
    {
        Response.Redirect("JoiningFormStep2.aspx?JId=" + Request.QueryString["JId"].ToString(), false);
    }

    protected void btnEdit3_Click(object sender, EventArgs e)
    {
        Response.Redirect("JoiningFormStep3.aspx?JId=" + Request.QueryString["JId"].ToString(), false);
    }

    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    public void Binddata()
    {
        try
        {
            string photo = "";
            string query = "  select [dbo_mdl].[fn_GetPhoto_Name]('" + Session["reg_id"].ToString() + "') as photo_name ";
            DataSet dsphoto = objdal.ExecDataSet(query);
            if (!string.IsNullOrEmpty(dsphoto.Tables[0].Rows[0]["photo_name"].ToString()))
            {
                photo = dsphoto.Tables[0].Rows[0]["photo_name"].ToString();
                string photo_name = Server.MapPath("~/MDLJobPortal/writereaddata/Photo/" + dsphoto.Tables[0].Rows[0]["photo_name"].ToString());
                if (File.Exists(photo_name))
                {
                    img_photo.Src = "~/MDLJobPortal/writereaddata/Photo/" + dsphoto.Tables[0].Rows[0]["photo_name"].ToString();
                }
                else
                {
                    img_photo.Src = "~/MDLJobPortal/writereaddata/Photo/no_photo_icon_big.gif";
                }
            }
            else
            {
                img_photo.Src = "~/MDLJobPortal/writereaddata/Photo/no_photo_icon_big.gif";
            }
            string whereClause = " where Joining_Id=" + objdal.Decode(Request.QueryString["JId"].ToString()) + " and Del_sts='N' and Status='APP'";
            DataSet ds = obj_JobUser.GetJoining_FormDetailWhereClause(whereClause);
            if (ds.Tables[0].Rows.Count > 0)
            {
                #region Name / Job_title / Job_title_Hindi

                string Where = "  Where  ";
                Where += "  dbo_mdl.tbl_Job_Applicants.Applicant_Id='" + ds.Tables[0].Rows[0]["Applicant_Id"].ToString() + "'  ";
                Where += "  and  dbo_mdl.tbl_Job_Applicants.Status='APP' and  dbo_mdl.tbl_Job_Applicants.Del_Sts='N'  ";
                DataSet dsApplicants = objJob.GetApplicantFeesDetails(Where);
                if (dsApplicants.Tables[0].Rows.Count > 0)
                {
                    string middle_name = "";
                    string last_name = "";
                    if (!string.IsNullOrEmpty(dsApplicants.Tables[0].Rows[0]["middle_name"].ToString()))
                    {
                        middle_name = dsApplicants.Tables[0].Rows[0]["middle_name"].ToString().Trim();
                    }
                    if (!string.IsNullOrEmpty(dsApplicants.Tables[0].Rows[0]["last_name"].ToString()))
                    {
                        last_name = dsApplicants.Tables[0].Rows[0]["last_name"].ToString().Trim();
                    }
                    lblName3.InnerHtml = lblName1.InnerHtml = lblName2.InnerHtml = lblName.InnerHtml = dsApplicants.Tables[0].Rows[0]["salutation"].ToString() + " " + dsApplicants.Tables[0].Rows[0]["first_name"].ToString() + " " + middle_name + " " + last_name;

                    lblJob_title1.InnerHtml = lblJobTitle.InnerHtml = dsApplicants.Tables[0].Rows[0]["Job_title"].ToString();
                    lblJob_title_Hindi1.InnerHtml = lblJob_title_Hindi.InnerHtml = dsApplicants.Tables[0].Rows[0]["Job_title_Hindi"].ToString();

                    if (dsApplicants.Tables[0].Rows[0]["UserJoiningForm_UploadStatus"].ToString() == "Y")
                    {
                        Response.Redirect("dashboard.aspx", false);
                        return;
                    }

                }

                #endregion

                #region step 1 and 2

                hfApplicant_Id.Value = ds.Tables[0].Rows[0]["Applicant_Id"].ToString();
                hfJob_Id.Value = ds.Tables[0].Rows[0]["Job_Id"].ToString();
                lblAppointment_letter_number3.InnerHtml = lblAppointment_letter_number2.InnerHtml = lblAppointment_letter_number1.InnerHtml = lblAppointment_letter_number.InnerHtml = ds.Tables[0].Rows[0]["Appointment_letter_number"].ToString();
                lblAppointment_letter_date3.InnerHtml = lblAppointment_letter_date1.InnerHtml = lblAppointment_letter_date2.InnerHtml = lblAppointment_letter_date.InnerHtml = ds.Tables[0].Rows[0]["Appointment_letter_date"].ToString();
                lblReported_Joining_date2.InnerHtml = lblReported_Joining_date3.InnerHtml = lblReported_Joining_date1.InnerHtml = lblReported_Joining_date.InnerHtml = ds.Tables[0].Rows[0]["Reported_Joining_date"].ToString();

                if (ds.Tables[0].Rows[0]["DOB_Certificate_doc"].ToString() == "Y")
                {
                    lblDOB_Certificate_doc.InnerHtml = "Yes";
                }
                else
                {
                    lblDOB_Certificate_doc.InnerHtml = "No";
                }

                if (ds.Tables[0].Rows[0]["Post_Graduation_Certificate_doc"].ToString() == "Y")
                {
                    lblPost_Graduation_Certificate_doc.InnerHtml = "Yes";
                }
                else
                {
                    lblPost_Graduation_Certificate_doc.InnerHtml = "No";
                }

                if (ds.Tables[0].Rows[0]["Graduation_Certificate_doc"].ToString() == "Y")
                {
                    lblGraduation_Certificate_doc.InnerHtml = "Yes";
                }
                else
                {
                    lblGraduation_Certificate_doc.InnerHtml = "No";
                }
                if (ds.Tables[0].Rows[0]["Experience_certificate_doc"].ToString() == "Y")
                {
                    lblExperience_certificate_doc.InnerHtml = "Yes";
                }
                else
                {
                    lblExperience_certificate_doc.InnerHtml = "No";
                }
                if (ds.Tables[0].Rows[0]["Turnover_doc"].ToString() == "Y")
                {
                    lblTurnover_doc.InnerHtml = "Yes";
                }
                else
                {
                    lblTurnover_doc.InnerHtml = "No";
                }
                if (ds.Tables[0].Rows[0]["Category_certificate_doc"].ToString() == "Y")
                {
                    lblCategory_certificate_doc.InnerHtml = "Yes";
                }
                else
                {
                    lblCategory_certificate_doc.InnerHtml = "No";
                }
                if (ds.Tables[0].Rows[0]["Five_HundredBond_doc"].ToString() == "Y")
                {
                    lblFive_HundredBond_doc.InnerHtml = "Yes";
                }
                else
                {
                    lblFive_HundredBond_doc.InnerHtml = "No";
                }
                if (ds.Tables[0].Rows[0]["PVR_doc"].ToString() == "Y")
                {
                    lblPVR_doc.InnerHtml = "Yes";
                }
                else
                {
                    lblPVR_doc.InnerHtml = "No";
                }
                if (ds.Tables[0].Rows[0]["Medical_doc"].ToString() == "Y")
                {
                    lblMedical_doc.InnerHtml = "Yes";
                }
                else
                {
                    lblMedical_doc.InnerHtml = "No";
                }
                if (ds.Tables[0].Rows[0]["Pan_doc"].ToString() == "Y")
                {
                    lblPan_doc.InnerHtml = "Yes";
                }
                else
                {
                    lblPan_doc.InnerHtml = "No";
                }
                if (ds.Tables[0].Rows[0]["Aadhar_doc"].ToString() == "Y")
                {
                    lblAadhar_doc.InnerHtml = "Yes";
                }
                else
                {
                    lblAadhar_doc.InnerHtml = "No";
                }
                #endregion

                #region step 3
                //char[] charArray = new char[30];

                //char[] Full_Name = ds.Tables[0].Rows[0]["Full_Name"].ToString().ToCharArray();

                //for (int i = 0; i < Full_Name.Length; i++)
                //{
                //    charArray[i] = Full_Name[i];
                //}

                #region Name

                lblsalutation.InnerHtml = ds.Tables[0].Rows[0]["Salutation"].ToString() + " " + ds.Tables[0].Rows[0]["Full_Name"].ToString();
                //lbl_Name1.InnerHtml = charArray[0].ToString().Replace("\0", "");
                //lbl_Name2.InnerHtml = charArray[1].ToString().Replace("\0", "");
                //lbl_Name3.InnerHtml = charArray[2].ToString().Replace("\0", "");
                //lbl_Name4.InnerHtml = charArray[3].ToString().Replace("\0", "");
                //lbl_Name5.InnerHtml = charArray[4].ToString().Replace("\0", "");
                //lbl_Name6.InnerHtml = charArray[5].ToString().Replace("\0", "");
                //lbl_Name7.InnerHtml = charArray[6].ToString().Replace("\0", "");
                //lbl_Name8.InnerHtml = charArray[7].ToString().Replace("\0", "");
                //lbl_Name9.InnerHtml = charArray[8].ToString().Replace("\0", "");
                //lbl_Name10.InnerHtml = charArray[9].ToString().Replace("\0", "");
                //lbl_Name11.InnerHtml = charArray[10].ToString().Replace("\0", "");
                //lbl_Name12.InnerHtml = charArray[11].ToString().Replace("\0", "");
                //lbl_Name13.InnerHtml = charArray[12].ToString().Replace("\0", "");
                //lbl_Name14.InnerHtml = charArray[13].ToString().Replace("\0", "");
                //lbl_Name15.InnerHtml = charArray[14].ToString().Replace("\0", "");
                //lbl_Name16.InnerHtml = charArray[15].ToString().Replace("\0", "");
                //lbl_Name17.InnerHtml = charArray[16].ToString().Replace("\0", "");
                //lbl_Name18.InnerHtml = charArray[17].ToString().Replace("\0", "");
                //lbl_Name19.InnerHtml = charArray[18].ToString().Replace("\0", "");
                //lbl_Name20.InnerHtml = charArray[19].ToString().Replace("\0", "");
                //lbl_Name21.InnerHtml = charArray[20].ToString().Replace("\0", "");
                //lbl_Name22.InnerHtml = charArray[21].ToString().Replace("\0", "");
                //lbl_Name23.InnerHtml = charArray[22].ToString().Replace("\0", "");
                //lbl_Name24.InnerHtml = charArray[23].ToString().Replace("\0", "");
                //lbl_Name25.InnerHtml = charArray[24].ToString().Replace("\0", "");
                //lbl_Name26.InnerHtml = charArray[25].ToString().Replace("\0", "");
                //lbl_Name27.InnerHtml = charArray[26].ToString().Replace("\0", "");
                //lbl_Name28.InnerHtml = charArray[27].ToString().Replace("\0", "");
                //lbl_Name29.InnerHtml = charArray[28].ToString().Replace("\0", "");
                //lbl_Name30.InnerHtml = charArray[29].ToString().Replace("\0", "");

                #endregion

                lblPresent.InnerHtml = ds.Tables[0].Rows[0]["Present_scale"].ToString();
                lblBasic.InnerHtml = ds.Tables[0].Rows[0]["Basic_pay"].ToString();
                lblNationality.InnerHtml = ds.Tables[0].Rows[0]["Nationality"].ToString();
                lblStateofDomicile.InnerHtml = ds.Tables[0].Rows[0]["Domicile_State"].ToString();
                lblReligion.InnerHtml = ds.Tables[0].Rows[0]["Religion"].ToString();
                lblCategory.InnerHtml = ds.Tables[0].Rows[0]["Category"].ToString();

                //#region DOB 

                //char[] Birthdate = ds.Tables[0].Rows[0]["Birthdate"].ToString().ToCharArray();

                //lblDD1.InnerHtml = Birthdate[0].ToString();
                //lblDD2.InnerHtml = Birthdate[1].ToString();

                //lblDM1.InnerHtml = Birthdate[3].ToString();
                //lblDM2.InnerHtml = Birthdate[4].ToString();

                //lblDY1.InnerHtml = Birthdate[6].ToString();
                //lblDY2.InnerHtml = Birthdate[7].ToString();
                //lblDY3.InnerHtml = Birthdate[8].ToString();
                //lblDY4.InnerHtml = Birthdate[9].ToString();

                //#endregion

                //#region Joining Date
                //char[] date_of_Joining = ds.Tables[0].Rows[0]["date_of_Joining"].ToString().ToCharArray();

                //lblJD1.InnerHtml = date_of_Joining[0].ToString();
                //lblJD2.InnerHtml = date_of_Joining[1].ToString();

                //lblJM1.InnerHtml = date_of_Joining[3].ToString();
                //lblJM2.InnerHtml = date_of_Joining[4].ToString();

                //lblJY1.InnerHtml = date_of_Joining[6].ToString();
                //lblJY2.InnerHtml = date_of_Joining[7].ToString();
                //lblJY3.InnerHtml = date_of_Joining[8].ToString();
                //lblJY4.InnerHtml = date_of_Joining[9].ToString();

                //#endregion


                lblJD1.InnerHtml = ds.Tables[0].Rows[0]["date_of_Joining"].ToString();
                lblDD1.InnerHtml = ds.Tables[0].Rows[0]["Birthdate"].ToString();

                if (ds.Tables[0].Rows[0]["PWD"].ToString() == "OH")
                {
                    chkOH.Checked = true;
                }
                else if (ds.Tables[0].Rows[0]["PWD"].ToString() == "VH")
                {
                    chkVH.Checked = true;
                }
                else if (ds.Tables[0].Rows[0]["PWD"].ToString() == "HH")
                {
                    chkHH.Checked = true;
                }

                if (ds.Tables[0].Rows[0]["ExServiceman"].ToString() == "Y")
                {
                    chkExServiceman.Checked = true;
                }

                if (ds.Tables[0].Rows[0]["IsMinority"].ToString() == "Y")
                {
                    lblMinority.InnerHtml = "Yes";
                }
                else
                {
                    lblMinority.InnerHtml = "No";
                }
                lblIdentification.InnerHtml = ds.Tables[0].Rows[0]["Identification_Mark"].ToString();
                lblBloodGroup.InnerHtml = ds.Tables[0].Rows[0]["BloodGroup"].ToString();
                if (ds.Tables[0].Rows[0]["MaritalStatus"].ToString() == "M")
                {
                    chkMarried.Checked = true;
                }
                else if (ds.Tables[0].Rows[0]["MaritalStatus"].ToString() == "U")
                {
                    chkUnmarried.Checked = true;
                }
                else if (ds.Tables[0].Rows[0]["MaritalStatus"].ToString() == "D")
                {
                    chkDivorcee.Checked = true;
                }
                else if (ds.Tables[0].Rows[0]["MaritalStatus"].ToString() == "W")
                {
                    chkWidower.Checked = true;
                }

                lblPAddressLine1.InnerHtml = ds.Tables[0].Rows[0]["PAddressLine1"].ToString();
                lblPAddressLine2.InnerHtml = ds.Tables[0].Rows[0]["PAddressLine2"].ToString();
                lblPCity.InnerHtml = ds.Tables[0].Rows[0]["PCity"].ToString();
                lblPPinCode.InnerHtml = ds.Tables[0].Rows[0]["PPinCode"].ToString();
                lblPLandline.InnerHtml = ds.Tables[0].Rows[0]["PLandline"].ToString();
                lblPMobile.InnerHtml = ds.Tables[0].Rows[0]["PMobile"].ToString();
                lblPResidingSince.InnerHtml = ds.Tables[0].Rows[0]["PResidingSince"].ToString();
                lblLAddressLine1.InnerHtml = ds.Tables[0].Rows[0]["LAddressLine1"].ToString();
                lblLAddressLine2.InnerHtml = ds.Tables[0].Rows[0]["LAddressLine2"].ToString();
                lblLCity.InnerHtml = ds.Tables[0].Rows[0]["LCity"].ToString();
                lblLPinCode.InnerHtml = ds.Tables[0].Rows[0]["LPinCode"].ToString();
                lblLState.InnerHtml = ds.Tables[0].Rows[0]["LState"].ToString();
                lblLLandline.InnerHtml = ds.Tables[0].Rows[0]["LLandline"].ToString();
                lblLMobile.InnerHtml = ds.Tables[0].Rows[0]["LMobile"].ToString();
                lblPersonal_Email_ID.InnerHtml = ds.Tables[0].Rows[0]["Personal_Email_ID"].ToString();
                lblPersonal_Email_ID_BL.InnerHtml = ds.Tables[0].Rows[0]["Personal_Email_ID_BL"].ToString();

                #endregion

                #region Step 4

                lblEPersonName.InnerHtml = ds.Tables[0].Rows[0]["EPersonName"].ToString();
                lblERelationship.InnerHtml = ds.Tables[0].Rows[0]["ERelationship"].ToString();
                lblEAddressLine1.InnerHtml = ds.Tables[0].Rows[0]["EAddressLine1"].ToString();
                lblEAddressLine2.InnerHtml = ds.Tables[0].Rows[0]["EAddressLine2"].ToString();
                lblECity.InnerHtml = ds.Tables[0].Rows[0]["ECity"].ToString();
                lblEPinCode.InnerHtml = ds.Tables[0].Rows[0]["EPinCode"].ToString();
                lblELandline.InnerHtml = ds.Tables[0].Rows[0]["ELandline"].ToString();
                lblEMobile.InnerHtml = ds.Tables[0].Rows[0]["EMobile"].ToString();
                lblFName.InnerHtml = ds.Tables[0].Rows[0]["FName"].ToString();
                lblFOccupation.InnerHtml = ds.Tables[0].Rows[0]["FOccupation"].ToString();
                lblFNetIncome.InnerHtml = ds.Tables[0].Rows[0]["FNetIncome"].ToString();
                if (ds.Tables[0].Rows[0]["FStaying"].ToString() == "Y")
                {
                    lblFStaying.InnerHtml = "Yes";
                }
                else
                {
                    lblFStaying.InnerHtml = "No";
                }

                lblFBirthDate.InnerHtml = objdal.DateConvert(ds.Tables[0].Rows[0]["FBirthDate"].ToString());
                lblMName.InnerHtml = ds.Tables[0].Rows[0]["MName"].ToString();
                lblMOccupation.InnerHtml = ds.Tables[0].Rows[0]["MOccupation"].ToString();
                lblMNetIncome.InnerHtml = ds.Tables[0].Rows[0]["MNetIncome"].ToString();

                if (ds.Tables[0].Rows[0]["MStaying"].ToString() == "Y")
                {
                    lblMStaying.InnerHtml = "Yes";
                }
                else
                {
                    lblMStaying.InnerHtml = "No";
                }

                lblMBirthDate.InnerHtml = objdal.DateConvert(ds.Tables[0].Rows[0]["MBirthDate"].ToString());
                lblSPName.InnerHtml = ds.Tables[0].Rows[0]["SPName"].ToString();
                lblSPOccupation.InnerHtml = ds.Tables[0].Rows[0]["SPOccupation"].ToString();
                lblSPNetIncome.InnerHtml = ds.Tables[0].Rows[0]["SPNetIncome"].ToString();

                if (ds.Tables[0].Rows[0]["SPStaying"].ToString() == "Y")
                {
                    lblSPStaying.InnerHtml = "Yes";
                }
                else
                {
                    lblSPStaying.InnerHtml = "No";
                }

                lblSPBirthDate.InnerHtml = objdal.DateConvert(ds.Tables[0].Rows[0]["SPBirthDate"].ToString());
                lblSIName1.InnerHtml = ds.Tables[0].Rows[0]["SIName1"].ToString();
                lblSPOccupation1.InnerHtml = ds.Tables[0].Rows[0]["SPOccupation1"].ToString();
                lblSPNetIncome1.InnerHtml = ds.Tables[0].Rows[0]["SPNetIncome1"].ToString();

                if (ds.Tables[0].Rows[0]["SPStaying1"].ToString() == "Y")
                {
                    lblSPStaying1.InnerHtml = "Yes";
                }
                else
                {
                    lblSPStaying1.InnerHtml = "No";
                }

                lblSPBirthDate1.InnerHtml = objdal.DateConvert(ds.Tables[0].Rows[0]["SPBirthDate1"].ToString());
                lblSIName2.InnerHtml = ds.Tables[0].Rows[0]["SIName2"].ToString();
                lblSIOccupation2.InnerHtml = ds.Tables[0].Rows[0]["SIOccupation2"].ToString();
                lblSINetIncome2.InnerHtml = ds.Tables[0].Rows[0]["SINetIncome2"].ToString();

                if (ds.Tables[0].Rows[0]["SIStaying2"].ToString() == "Y")
                {
                    lblSIStaying2.InnerHtml = "Yes";
                }
                else
                {
                    lblSIStaying2.InnerHtml = "No";
                }

                lblSIBirthDate2.InnerHtml = objdal.DateConvert(ds.Tables[0].Rows[0]["SIBirthDate2"].ToString());
                lblSIName3.InnerHtml = ds.Tables[0].Rows[0]["SIName3"].ToString();
                lblSIOccupation3.InnerHtml = ds.Tables[0].Rows[0]["SIOccupation3"].ToString();
                lblSINetIncome3.InnerHtml = ds.Tables[0].Rows[0]["SINetIncome3"].ToString();

                if (ds.Tables[0].Rows[0]["SIStaying3"].ToString() == "Y")
                {
                    lblSIStaying3.InnerHtml = "Yes";
                }
                else
                {
                    lblSIStaying3.InnerHtml = "No";
                }

                lblSIBirthDate3.InnerHtml = objdal.DateConvert(ds.Tables[0].Rows[0]["SIBirthDate3"].ToString());
                lblCName1.InnerHtml = ds.Tables[0].Rows[0]["CName1"].ToString();
                lblCOccupation1.InnerHtml = ds.Tables[0].Rows[0]["COccupation1"].ToString();
                lblCNetIncome1.InnerHtml = ds.Tables[0].Rows[0]["CNetIncome1"].ToString();
                if (ds.Tables[0].Rows[0]["CStaying1"].ToString() == "Y")
                {
                    lblCStaying1.InnerHtml = "Yes";
                }
                else
                {
                    lblCStaying1.InnerHtml = "No";
                }


                lblCBirthDate1.InnerHtml = objdal.DateConvert(ds.Tables[0].Rows[0]["CBirthDate1"].ToString());
                lblCGender1.InnerHtml = ds.Tables[0].Rows[0]["CGender1"].ToString();
                lblCName2.InnerHtml = ds.Tables[0].Rows[0]["CName2"].ToString();
                lblCOccupation2.InnerHtml = ds.Tables[0].Rows[0]["COccupation2"].ToString();
                lblCNetIncome2.InnerHtml = ds.Tables[0].Rows[0]["CNetIncome2"].ToString();

                if (ds.Tables[0].Rows[0]["CStaying2"].ToString() == "Y")
                {
                    lblCStaying2.InnerHtml = "Yes";
                }
                else
                {
                    lblCStaying2.InnerHtml = "No";
                }

                lblCBirthDate2.InnerHtml = objdal.DateConvert(ds.Tables[0].Rows[0]["CBirthDate2"].ToString());
                lblCGender2.InnerHtml = ds.Tables[0].Rows[0]["CGender2"].ToString();
                #endregion

                #region Step 5
                BindLanguageData();
                BindEducationalData();

                //lblMInstitution.InnerHtml = ds.Tables[0].Rows[0]["MInstitution"].ToString();
                //lblMClass.InnerHtml = ds.Tables[0].Rows[0]["MClass"].ToString();
                //lblMPassedYear.InnerHtml = ds.Tables[0].Rows[0]["MPassedYear"].ToString();
                //lblMTitle.InnerHtml = ds.Tables[0].Rows[0]["MTitle"].ToString();
                //lblMPeriodicalName.InnerHtml = ds.Tables[0].Rows[0]["MPeriodicalName"].ToString();
                //lblSCouseName.InnerHtml = ds.Tables[0].Rows[0]["SCouseName"].ToString();
                //lblSFromDate.InnerHtml = ds.Tables[0].Rows[0]["SFromDate"].ToString();
                //lblSTodate.InnerHtml = ds.Tables[0].Rows[0]["STodate"].ToString();
                //lblSpSportName.InnerHtml = ds.Tables[0].Rows[0]["SpSportName"].ToString();
                //lblSpRepresentedLevel.InnerHtml = ds.Tables[0].Rows[0]["SpRepresentedLevel"].ToString();
                //lblSpRepresntedDate.InnerHtml = ds.Tables[0].Rows[0]["SpRepresntedDate"].ToString();
                BindMembershipData();
                BindShortTermCourseData();
                BindSportsActivities();
                #endregion

                #region Step 6
                BindPreviousWorkExperienceData();
                #endregion

                #region step 7
                lblPublicServantFullName.InnerHtml = ds.Tables[0].Rows[0]["PublicServantFullName"].ToString();
                lblPublicServantDesignationAddress.InnerHtml = ds.Tables[0].Rows[0]["PublicServantDesignationAddress"].ToString();
                lblPublicServantServiceBelong.InnerHtml = ds.Tables[0].Rows[0]["PublicServantServiceBelong"].ToString();
                #endregion

                #region step 8

                #endregion

                #region step 9
                lblPSSelfName.InnerHtml = ds.Tables[0].Rows[0]["PSSelfName"].ToString();
                lblPSSelfPositionHeld.InnerHtml = ds.Tables[0].Rows[0]["PSSelfPositionHeld"].ToString();
                lblPSSelfIsReturnFiledSeparately.InnerHtml = ds.Tables[0].Rows[0]["PSSelfIsReturnFiledSeparately"].ToString();
                lblPSSpouseName.InnerHtml = ds.Tables[0].Rows[0]["PSSpouseName"].ToString();
                lblPSSpousePositionHeld.InnerHtml = ds.Tables[0].Rows[0]["PSSpousePositionHeld"].ToString();
                lblPSSpouseIsReturnFiledSeparately.InnerHtml = ds.Tables[0].Rows[0]["PSSpouseIsReturnFiledSeparately"].ToString();
                lblPSDependentName1.InnerHtml = ds.Tables[0].Rows[0]["PSDependentName1"].ToString();
                lblPSDependentPositionHeld1.InnerHtml = ds.Tables[0].Rows[0]["PSDependentPositionHeld1"].ToString();
                lblPSDependentIsReturnFiledSeparately1.InnerHtml = ds.Tables[0].Rows[0]["PSDependentIsReturnFiledSeparately1"].ToString();
                lblPSDependentName2.InnerHtml = ds.Tables[0].Rows[0]["PSDependentName2"].ToString();
                lblPSDependentPositionHeld2.InnerHtml = ds.Tables[0].Rows[0]["PSDependentPositionHeld2"].ToString();
                lblPSDependentIsReturnFiledSeparately2.InnerHtml = ds.Tables[0].Rows[0]["PSDependentIsReturnFiledSeparately2"].ToString();
                lblPSDependentName3.InnerHtml = ds.Tables[0].Rows[0]["PSDependentName3"].ToString();
                lblPSDependentPositionHeld3.InnerHtml = ds.Tables[0].Rows[0]["PSDependentPositionHeld3"].ToString();
                lblPSDependentIsReturnFiledSeparately3.InnerHtml = ds.Tables[0].Rows[0]["PSDependentIsReturnFiledSeparately3"].ToString();
                #endregion

                #region step 10

                lblCashRemark.InnerHtml = ds.Tables[0].Rows[0]["CashRemark"].ToString();
                lblInsuranceRemark.InnerHtml = ds.Tables[0].Rows[0]["InsuranceRemark"].ToString();
                lblFixedRemark.InnerHtml = ds.Tables[0].Rows[0]["FixedRemark"].ToString();
                lblShareRemark.InnerHtml = ds.Tables[0].Rows[0]["ShareRemark"].ToString();
                lblMutualRemark.InnerHtml = ds.Tables[0].Rows[0]["MutualRemark"].ToString();
                lblPensionSchemeRemark.InnerHtml = ds.Tables[0].Rows[0]["PensionSchemeRemark"].ToString();
                lblOtherInvestmentsRemark.InnerHtml = ds.Tables[0].Rows[0]["OtherInvestmentsRemark"].ToString();
                lblPersonalLoansRemark.InnerHtml = ds.Tables[0].Rows[0]["PersonalLoansRemark"].ToString();
                lblMotorVehiclesRemark.InnerHtml = ds.Tables[0].Rows[0]["MotorVehiclesRemark"].ToString();
                lblJewelleryRemark.InnerHtml = ds.Tables[0].Rows[0]["JewelleryRemark"].ToString();
                lblGoldRemark.InnerHtml = ds.Tables[0].Rows[0]["GoldRemark"].ToString();
                lblSilverRemark.InnerHtml = ds.Tables[0].Rows[0]["SilverRemark"].ToString();
                lblPreciousMetalsRemark.InnerHtml = ds.Tables[0].Rows[0]["PreciousMetalsRemark"].ToString();
                lblCompositeItemsRemark.InnerHtml = ds.Tables[0].Rows[0]["CompositeItemsRemark"].ToString();
                lblAnyOtherAssetsRemark.InnerHtml = ds.Tables[0].Rows[0]["AnyOtherAssetsRemark"].ToString();

                #endregion

                #region step 11

                lblPropertyDescription1.InnerHtml = ds.Tables[0].Rows[0]["PropertyDescription1"].ToString();
                lblPreciseLocation1.InnerHtml = ds.Tables[0].Rows[0]["PreciseLocation1"].ToString();
                lblLandArea1.InnerHtml = ds.Tables[0].Rows[0]["LandArea1"].ToString();
                lblNatureOfLand1.InnerHtml = ds.Tables[0].Rows[0]["NatureOfLand1"].ToString();
                lblExtentofInterest1.InnerHtml = ds.Tables[0].Rows[0]["ExtentofInterest1"].ToString();
                lblPublicServantDesc1.InnerHtml = ds.Tables[0].Rows[0]["PublicServantDesc1"].ToString();
                lblDateofAcquisition1.InnerHtml = ds.Tables[0].Rows[0]["DateofAcquisition1"].ToString();
                lblHowAcquired1.InnerHtml = ds.Tables[0].Rows[0]["HowAcquired1"].ToString();
                lblPropertyValue1.InnerHtml = ds.Tables[0].Rows[0]["PropertyValue1"].ToString();
                lblTotalAnnualIncome1.InnerHtml = ds.Tables[0].Rows[0]["TotalAnnualIncome1"].ToString();
                lblIPRemarks1.InnerHtml = ds.Tables[0].Rows[0]["IPRemarks1"].ToString();
                lblPropertyDescription2.InnerHtml = ds.Tables[0].Rows[0]["PropertyDescription2"].ToString();
                lblPreciseLocation2.InnerHtml = ds.Tables[0].Rows[0]["PreciseLocation2"].ToString();
                lblLandArea2.InnerHtml = ds.Tables[0].Rows[0]["LandArea2"].ToString();
                lblNatureOfLand2.InnerHtml = ds.Tables[0].Rows[0]["NatureOfLand2"].ToString();
                lblExtentofInterest2.InnerHtml = ds.Tables[0].Rows[0]["ExtentofInterest2"].ToString();
                lblPublicServantDesc2.InnerHtml = ds.Tables[0].Rows[0]["PublicServantDesc2"].ToString();
                lblDateofAcquisition2.InnerHtml = ds.Tables[0].Rows[0]["DateofAcquisition2"].ToString();
                lblHowAcquired2.InnerHtml = ds.Tables[0].Rows[0]["HowAcquired2"].ToString();
                lblPropertyValue2.InnerHtml = ds.Tables[0].Rows[0]["PropertyValue2"].ToString();
                lblTotalAnnualIncome2.InnerHtml = ds.Tables[0].Rows[0]["TotalAnnualIncome2"].ToString();
                lblIPRemarks2.InnerHtml = ds.Tables[0].Rows[0]["IPRemarks2"].ToString();
                #endregion

                #region step 12
                BindDebtsStatementData();
                #endregion

                #region step 13
                lblExecutiveName.InnerHtml = ds.Tables[0].Rows[0]["ExecutiveName"].ToString();
                lblPNo.InnerHtml = ds.Tables[0].Rows[0]["PNo"].ToString();
                lblDesignation.InnerHtml = ds.Tables[0].Rows[0]["Designation"].ToString();
                if (ds.Tables[0].Rows[0]["IsEmployeePFSts"].ToString() == "Y")
                {
                    lblIsEmployeePFSts.InnerHtml = "Yes";
                }
                else
                {
                    lblIsEmployeePFSts.InnerHtml = "No";
                }
                lblPFAccNo.InnerHtml = ds.Tables[0].Rows[0]["PFAccNo"].ToString();
                lblPFAccMaintainedName.InnerHtml = ds.Tables[0].Rows[0]["PFAccMaintainedName"].ToString();
                lblRPFCAddress.InnerHtml = ds.Tables[0].Rows[0]["RPFCAddress"].ToString();
                lblUANNo.InnerHtml = ds.Tables[0].Rows[0]["UANNo"].ToString();

                if (ds.Tables[0].Rows[0]["IsMEPSSts"].ToString() == "Y")
                {
                    lblIsMEPSSts.InnerHtml = "Yes";
                }
                else
                {
                    lblIsMEPSSts.InnerHtml = "No";
                }
                lblPensionAccNo.InnerHtml = ds.Tables[0].Rows[0]["PensionAccNo"].ToString();

                if (ds.Tables[0].Rows[0]["TransferPFToMdlSts"].ToString() == "Y")
                {
                    lblTransferPFToMdlSts.InnerHtml = "Yes";
                }
                else
                {
                    lblTransferPFToMdlSts.InnerHtml = "No";
                }

                #endregion

            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindLanguageData()
    {
        try
        {
            StringBuilder strData = new StringBuilder();
            string where = " where Joining_Id=" + objdal.Decode(Request.QueryString["JId"].ToString()) + " and Status='App' and Del_sts='N'";
            DataSet ds = obj_JobUser.GetLanguageDataJn(where);

            strData.Append("<table border=\"0\" cellspacing=\"0\" cellpadding=\"0\" width=\"100%\"> <tbody>");
            strData.Append("<tr>");
            strData.Append("<td width=\"8%\" align=\"center\" style=\"border:1px solid #000;\"><strong>16</strong></td>");
            strData.Append("<td width=\"91%\" colspan=\"9\" style=\"border:1px solid #000; border-left:none;\"><strong>Languages </strong>(Tick in the box)*<strong></strong></td>");
            strData.Append("</tr>");

            strData.Append("<tr>");
            strData.Append("<td width=\"18%\" colspan=\"2\" style=\"border:1px solid #000; border-top: none;\">Mother tongue</td>");
            strData.Append("<td width=\"14%\" style=\"border: 1px solid #000; border-left: none; border-top: none;\">&nbsp;</td>");
            strData.Append("<td width=\"10%\" style=\"border: 1px solid #000; border-left: none; border-top: none;\" align=\"center\">Speak</td>");
            strData.Append("<td width=\"10%\" style=\"border: 1px solid #000; border-left: none; border-top: none;\" align=\"center\">&nbsp;</td>");
            strData.Append("<td width=\"11%\" style=\"border: 1px solid #000; border-left: none; border-top: none;\" align=\"center\">Read</td>");
            strData.Append("<td width=\"10%\" style=\"border: 1px solid #000; border-left: none; border-top: none;\" align=\"center\">&nbsp;</td>");
            strData.Append("<td width=\"12%\" style=\"border: 1px solid #000; border-left: none; border-top: none;\" align=\"center\">Write</td>");
            strData.Append("<td width=\"11%\" style=\"border: 1px solid #000; border-left: none; border-top: none;\">&nbsp;</td>");
            strData.Append("</tr>");
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    strData.Append("<tr>");

                    strData.Append("<td width=\"18%\" colspan=\"2\" style=\"border: 1px solid #000; border-top: none;\"> Language " + (i + 1) + "</td>");
                    strData.Append("<td width=\"14%\" style=\"border: 1px solid #000; border-left: none; border-top: none;\">" + ds.Tables[0].Rows[i]["Language_Name"].ToString() + "</td>");
                    strData.Append("<td width=\"10%\" style=\"border: 1px solid #000; border-left: none; border-top: none;\" align=\"center\">Speak</td>");
                    if (ds.Tables[0].Rows[i]["SpeakSts"].ToString() == "Y")
                    {
                        strData.Append("<td width=\"10%\" style=\"border: 1px solid #000; border-left: none; border-top: none;\" align=\"center\">Yes</td>");
                    }
                    else
                    {
                        strData.Append("<td width=\"10%\" style=\"border: 1px solid #000; border-left: none; border-top: none;\" align=\"center\">No</td>");
                    }
                    strData.Append("<td width=\"11%\" style=\"border: 1px solid #000; border-left: none; border-top: none;\" align=\"center\">Read</td>");
                    if (ds.Tables[0].Rows[i]["ReadSts"].ToString() == "Y")
                    {
                        strData.Append("<td width=\"10%\" style=\"border: 1px solid #000; border-left: none; border-top: none;\" align=\"center\">Yes</td>");
                    }
                    else
                    {
                        strData.Append("<td width=\"10%\" style=\"border: 1px solid #000; border-left: none; border-top: none;\" align=\"center\">No</td>");
                    }
                    strData.Append("<td width=\"12%\" style=\"border: 1px solid #000; border-left: none; border-top: none;\" align=\"center\">Write</td>");
                    if (ds.Tables[0].Rows[i]["WriteSts"].ToString() == "Y")
                    {
                        strData.Append("<td width=\"11%\" style=\"border: 1px solid #000; border-left: none; border-top: none;\">Yes</td>");
                    }
                    else
                    {
                        strData.Append("<td width=\"11%\" style=\"border: 1px solid #000; border-left: none; border-top: none;\">No</td>");
                    }
                    strData.Append("</tr>");
                }
                strData.Append("</tbody> </table>");
            }
            else
            {
                strData.Append("</tbody> </table>");
            }

            tblLanguages.InnerHtml = strData.ToString();

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindEducationalData()
    {
        try
        {

            string where = " where Joining_Id=" + objdal.Decode(Request.QueryString["JId"].ToString()) + " and Status='App' and Del_sts='N'";
            DataSet ds = obj_JobUser.GetEducationalDataJn(where);

            StringBuilder strData = new StringBuilder();
            strData.Append("<table border=\"0\" cellspacing=\"0\" cellpadding=\"0\" width=\"100%\">  <tbody>");
            strData.Append("<tr>");
            strData.Append("<td width=\"7%\" align=\"center\" style=\"border: 1px solid #000;\"><strong>17</strong></td>");
            strData.Append("<td width=\"92%\" colspan=\"7\" style=\"border: 1px solid #000; border-left: none;\"><strong>Educational Qualifications *</strong>(Including technical/post graduate from matriculation or equivalent onwards)<strong></strong></td>");
            strData.Append("</tr>");
            strData.Append("<tr>");
            strData.Append("<td width=\"19%\" colspan=\"3\" align=\"center\" style=\"border: 1px solid #000; border-top: none;\">Date</td>");
            strData.Append("<td width=\"28%\" rowspan=\"2\" align=\"center\" style=\"border: 1px solid #000; border-top: none; border-left: none;\">Institution/    University</td>");
            strData.Append("<td width=\"13%\" rowspan=\"2\" align=\"center\" style=\"border: 1px solid #000; border-top: none; border-left: none;\">Exam    Passed</td>");
            strData.Append("<td width=\"11%\" rowspan=\"2\" align=\"center\" style=\"border: 1px solid #000; border-left: none; border-top: none;\">Class / Grade &amp; %age</td>");
            strData.Append("<td width=\"13%\" rowspan=\"2\" align=\"center\" style=\"border: 1px solid #000; border-left: none; border-top: none;\">Year of Passing</td>");
            strData.Append("<td width=\"15%\" rowspan=\"2\" align=\"center\" style=\"border: 1px solid #000; border-left: none; border-top: none;\"><strong>Verified    by </strong>(office use only)<strong></strong></td>");
            strData.Append("</tr>");
            strData.Append("<tr>");
            strData.Append("<td width=\"9%\" colspan=\"2\" align=\"center\" style=\"border: 1px solid #000; border-top: none; border-right: none;\">From</td>");
            strData.Append("<td width=\"9%\" align=\"center\" style=\"border: 1px solid #000; border-top: none;\">To</td>");
            strData.Append("</tr>");

            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    strData.Append("<tr>");
                    strData.Append("<td width=\"9%\" colspan=\"2\" align=\"center\" style=\"border: 1px solid #000; border-top: none; border-right: none;\">" + ds.Tables[0].Rows[i]["From_date"].ToString() + "</td>");
                    strData.Append("<td width=\"9%\" align=\"center\" style=\"border: 1px solid #000; border-top: none;\">" + ds.Tables[0].Rows[i]["To_date"].ToString() + "</td>");
                    strData.Append("<td width=\"28%\" style=\"border: 1px solid #000; border-left: none; border-top: none;\"><strong>" + ds.Tables[0].Rows[i]["Institution_name"].ToString() + "</strong></td>");
                    strData.Append("<td width=\"13%\" align=\"center\" style=\"border: 1px solid #000; border-left: none; border-top: none;\">" + ds.Tables[0].Rows[i]["Exam_passed"].ToString() + "</td>");
                    strData.Append("<td width=\"11%\" style=\"border: 1px solid #000; border-left: none; border-top: none;\"><strong>" + ds.Tables[0].Rows[i]["Class"].ToString() + "</strong></td>");
                    strData.Append("<td width=\"13%\" style=\"border: 1px solid #000; border-left: none; border-top: none;\"><strong>" + ds.Tables[0].Rows[i]["PassingYear"].ToString() + "</strong></td>");
                    if (i == 0)
                    {
                        strData.Append("<td width=\"15%\" rowspan=\"5\" style=\"border: 1px solid #000; border-left: none; border-top: none;\"><strong></strong></td>");
                    }
                    strData.Append("</tr>");
                }
            }
            strData.Append("</tbody> </table>");
            tblEducational.InnerHtml = strData.ToString();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindPreviousWorkExperienceData()
    {
        try
        {
            string where = " where Joining_Id=" + objdal.Decode(Request.QueryString["JId"].ToString()) + " and Status='App' and Del_sts='N'";
            DataSet ds = obj_JobUser.GetPreviousWorkExperienceDataJn(where);

            StringBuilder strData = new StringBuilder();
            strData.Append("<table border=\"0\" cellspacing=\"0\" cellpadding=\"0\" width=\"101%\"><tbody>");
            strData.Append("<tr>");
            strData.Append("<td width=\"8%\" align=\"center\" style=\"border: 1px solid #000;\"><strong>21</strong></td>");
            strData.Append("<td width=\"91%\" colspan=\"7\" style=\"border: 1px solid #000; border-left: none;\"><strong>Previous Work Experience* </strong>(In chronological order, starting with last employment)</td>");
            strData.Append("</tr>");

            strData.Append("<tr>");
            strData.Append("<td width=\"19%\" colspan=\"3\" align=\"center\" style=\"border: 1px solid #000; border-top: none;\">Date</td>");
            strData.Append("<td width=\"22%\" rowspan=\"2\" align=\"center\" style=\"border: 1px solid #000; border-top: none; border-left: none;\">Organization    Name &amp; Address</td>");
            strData.Append("<td width=\"8%\" rowspan=\"2\" style=\"border: 1px solid #000; border-top: none; border-left: none;\">Pvt. / Govt./ PSU</td>");
            strData.Append("<td width=\"16%\" rowspan=\"2\" style=\"border: 1px solid #000; border-left: none; border-top: none;\">Last Designation</td>");
            strData.Append("<td width=\"17%\" rowspan=\"2\" style=\"border: 1px solid #000; border-left: none; border-top: none;\">Last Net Monthly Salary (`)p.m.</td>");
            strData.Append("<td width=\"15%\" rowspan=\"2\" style=\"border: 1px solid #000; border-left: none; border-top: none;\"><strong>Verified    by </strong>(office use only)<strong></strong></td>");
            strData.Append("</tr>");

            strData.Append("<tr>");
            strData.Append("<td width=\"9%\" colspan=\"2\" align=\"center\" style=\"border: 1px solid #000; border-top: none; border-right: none;\">From</td>");
            strData.Append("<td width=\"9%\" align=\"center\" style=\"border: 1px solid #000; border-top: none;\">To</td>");
            strData.Append("</tr>");


            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    strData.Append("<tr>");
                    strData.Append("<td width=\"9%\" colspan=\"2\" align=\"center\" height=\"80\" style=\"border: 1px solid #000; border-top: none; border-right: none;\">" + ds.Tables[0].Rows[i]["From_date"].ToString() + "</td>");
                    strData.Append("<td width=\"9%\" align=\"center\" style=\"border: 1px solid #000; border-top: none;\">" + ds.Tables[0].Rows[i]["To_date"].ToString() + "</td>");
                    strData.Append("<td width=\"22%\" style=\"border: 1px solid #000; border-left: none; border-top: none;\">" + ds.Tables[0].Rows[i]["Organization_name"].ToString() + "</td>");
                    strData.Append("<td width=\"8%\" style=\"border: 1px solid #000; border-left: none; border-top: none;\"><strong>" + ds.Tables[0].Rows[i]["PvtGovtPsu"].ToString() + "</strong></td>");
                    strData.Append("<td width=\"16%\" style=\"border: 1px solid #000; border-left: none; border-top: none;\"><strong>" + ds.Tables[0].Rows[i]["LastDesignation"].ToString() + "</strong></td>");
                    strData.Append("<td width=\"17%\" align=\"center\" style=\"border: 1px solid #000; border-left: none; border-top: none;\"><strong>" + ds.Tables[0].Rows[i]["LastNMSalary"].ToString() + "</strong></td>");
                    if (i == 0)
                    {
                        strData.Append("<td width=\"15%\" rowspan=\"7\" style=\"border: 1px solid #000; border-left: none; border-top: none;\"><strong>&nbsp;</strong></td>");
                    }

                    strData.Append("</tr>");
                }

            }
            strData.Append("</tbody> </table>");
            tblPreviousWorkExp.InnerHtml = strData.ToString();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindDebtsStatementData()
    {
        try
        {
            string where = " where Joining_Id=" + objdal.Decode(Request.QueryString["JId"].ToString()) + " and Status='App' and Del_sts='N'";
            DataSet ds = obj_JobUser.GetDebtsStatementDataJn(where);
            StringBuilder strData = new StringBuilder();
            strData.Append("<table border=\"0\" cellspacing=\"0\" cellpadding=\"0\" align=\"left\" style=\"margin: 15px 0px;\" class=\"stmtmov\"><tbody>");
            strData.Append("<tr>");
            strData.Append("<td width=\"36\" align=\"center\" style=\"border: 1px solid #000\">Sr.<br> No</td>");
            strData.Append("<td width=\"175\" align=\"center\" style=\"border: 1px solid #000; border-left: none;\">Debtor (Self/Spouse or dependent children)</td>");
            strData.Append("<td width=\"180\" align=\"center\" style=\"border: 1px solid #000; border-left: none;\">Name and address of<br> Creditor</td>");
            strData.Append("<td width=\"144\" align=\"center\" style=\"border: 1px solid #000; border-left: none;\">Nature of Debt/'liability and amount</td>");
            strData.Append("<td width=\"102\" align=\"center\" style=\"border: 1px solid #000; border-left: none;\">Remarks</td>");
            strData.Append("</tr>");
            strData.Append("<tr>");
            strData.Append("<td width=\"36\" valign=\"top\" align=\"center\" style=\"border: 1px solid #000; border-top: none;\">1</td>");
            strData.Append("<td width=\"175\" valign=\"top\" align=\"center\" style=\"border: 1px solid #000; border-top: none; border-left: none;\">2</td>");
            strData.Append("<td width=\"180\" valign=\"top\" align=\"center\" style=\"border: 1px solid #000; border-top: none; border-left: none;\">3</td>");
            strData.Append("<td width=\"144\" valign=\"top\" align=\"center\" style=\"border: 1px solid #000; border-top: none; border-left: none;\">4</td>");
            strData.Append("<td width=\"102\" valign=\"top\" align=\"center\" style=\"border: 1px solid #000; border-top: none; border-left: none;\">5</td>");
            strData.Append("</tr>");

            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    strData.Append("<tr>");
                    strData.Append("<td width=\"36\" valign=\"top\" align=\"center\" style=\"border: 1px solid #000; border-top: none;\">" + (i + 1) + "</td>");
                    strData.Append("<td width=\"175\" valign=\"top\" align=\"center\" style=\"border: 1px solid #000; border-top: none; border-left: none;\"><label>" + ds.Tables[0].Rows[i]["Debtor"].ToString() + "</label></td>");
                    strData.Append("<td width=\"180\" valign=\"top\" align=\"center\" style=\"border: 1px solid #000; border-top: none; border-left: none;\"><label>" + ds.Tables[0].Rows[i]["NameAddressCreditor"].ToString() + "</label></td>");
                    strData.Append("<td width=\"144\" valign=\"top\" align=\"center\" style=\"border: 1px solid #000; border-top: none; border-left: none;\"><label>" + ds.Tables[0].Rows[i]["NatureDebtAmount"].ToString() + "</label></td>");
                    strData.Append("<td width=\"102\" valign=\"top\" align=\"center\" style=\"border: 1px solid #000; border-top: none; border-left: none;\"><label>" + ds.Tables[0].Rows[i]["Remarks"].ToString() + "</label></td>");
                    strData.Append("</tr>");
                }

            }

            strData.Append("</tbody> </table>");
            tblDebts.InnerHtml = strData.ToString();

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            string s_query = " update [dbo_mdl].[tbl_Job_Applicants] set UserJoiningForm_UploadStatus='Y', Joining_Id=" + objdal.Decode(Request.QueryString["JId"].ToString()) + ", UserJoiningForm_UploadDate=getdate() where Applicant_Id=" + hfApplicant_Id.Value.ToString() + "  ";
            int i = objdal.ExecNonQuery(s_query);
            if (i > 0)
            {

                divJoining.Visible = false;
                divJoiningSucessmsg.Visible = true;
                string Dashboard = "<a href=\"Dashboard.aspx\">Dashboard</a>";
                lblmsg.Text = "Thank you for submitting Joining form. Status of your Joining Form Approval can be seen on the “" + Dashboard + "” page under 'Download / Uplaod Document' column. ";

            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void btnEdit4_Click(object sender, EventArgs e)
    {
        Response.Redirect("JoiningFormStep4.aspx?JId=" + Request.QueryString["JId"].ToString(), false);
    }

    protected void btnEdit5_Click(object sender, EventArgs e)
    {
        Response.Redirect("JoiningFormStep5.aspx?JId=" + Request.QueryString["JId"].ToString(), false);
    }
    protected void btnEdit6_Click(object sender, EventArgs e)
    {
        Response.Redirect("JoiningFormStep6.aspx?JId=" + Request.QueryString["JId"].ToString(), false);
    }

    private void BindMembershipData()
    {
        try
        {
            string where = " where Joining_Id=" + objdal.Decode(Request.QueryString["JId"].ToString()) + " and Status='App' and Del_sts='N'";
            DataSet ds = obj_JobUser.GetMembershipInfoDataJn(where);
            StringBuilder strData = new StringBuilder();
            strData.Append("<table border=\"0\" cellspacing=\"0\" cellpadding=\"0\" width=\"100%\"> <tbody>");
            strData.Append("<tr>");
            strData.Append("<td width=\"7%\" align=\"center\" style=\"border: 1px solid #000;\"><strong>18</strong></td>");
            strData.Append("<td width=\"92%\" colspan=\"5\" style=\"border: 1px solid #000; border-left:none;\"><strong>Membership of Professional Institutions/ Publications</strong></td></tr>");
            strData.Append("<tr><td width=\"13%\" colspan=\"2\" align=\"center\" style=\"border: 1px solid #000; border-top: none;\">Institution</td>");
            strData.Append("<td width=\"12%\" align=\"center\" style=\"border: 1px solid #000; border-left: none; border-top: none; border-top: none;\">Class</td>");
            strData.Append("<td width=\"13%\" align=\"center\" style=\"border: 1px solid #000; border-left: none; border-top: none;\">Year Passed</td>");
            strData.Append("<td width=\"15%\" align=\"center\" style=\"border: 1px solid #000; border-left: none; border-top: none;\">Title</td>");
            strData.Append("<td width=\"44%\" align=\"center\" style=\"border: 1px solid #000; border-left: none; border-top: none;\">Name of Periodical Or Publisher and Year</td>");
            strData.Append("</tr>");
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    strData.Append("<tr>");
                    strData.Append(" <td width=\"13%\" colspan=\"2\" align=\"center\" style=\"border: 1px solid #000; border-top: none;\"> <label>" + ds.Tables[0].Rows[i]["MInstitution"].ToString() + "</label></td>");
                    strData.Append("<td width=\"12%\" align=\"center\" style=\"border: 1px solid #000; border-left: none; border-top: none; border-top: none;\"> <label>" + ds.Tables[0].Rows[i]["MClass"].ToString() + "</label></td>");
                    strData.Append("<td width=\"13%\" align=\"center\" style=\"border: 1px solid #000; border-left: none; border-top: none;\"><label>" + ds.Tables[0].Rows[i]["MPassedYear"].ToString() + "</label></td>");
                    strData.Append("<td width=\"15%\" align=\"center\" style=\"border: 1px solid #000; border-left: none; border-top: none;\"> <label>" + ds.Tables[0].Rows[i]["MTitle"].ToString() + "</label></td>");
                    strData.Append("<td width=\"44%\" align=\"center\" style=\"border: 1px solid #000; border-left: none; border-top: none;\">  <label>" + ds.Tables[0].Rows[i]["MPeriodicalName"].ToString() + "</label></td>");
                    strData.Append("</tr>");
                }
            }
            else
            {
                strData.Append("<tr>");
                strData.Append(" <td width=\"13%\" colspan=\"2\" align=\"center\" style=\"border: 1px solid #000; border-top: none;\"> <label>NA</label></td>");
                strData.Append("<td width=\"12%\" align=\"center\" style=\"border: 1px solid #000; border-left: none; border-top: none; border-top: none;\"> <label>NA</label></td>");
                strData.Append("<td width=\"13%\" align=\"center\" style=\"border: 1px solid #000; border-left: none; border-top: none;\"><label>NA</label></td>");
                strData.Append("<td width=\"15%\" align=\"center\" style=\"border: 1px solid #000; border-left: none; border-top: none;\"> <label>NA</label></td>");
                strData.Append("<td width=\"44%\" align=\"center\" style=\"border: 1px solid #000; border-left: none; border-top: none;\">  <label>NA</label></td>");
                strData.Append("</tr>");
            }

            strData.Append("</tbody> </table>");
            tblMembership.InnerHtml = strData.ToString();

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void BindShortTermCourseData()
    {
        try
        {
            string where = " where Joining_Id=" + objdal.Decode(Request.QueryString["JId"].ToString()) + " and Status='App' and Del_sts='N'";
            DataSet ds = obj_JobUser.GetShortTermCourseDataJn(where);
            StringBuilder strData = new StringBuilder();
            strData.Append("<table border=\"0\" cellspacing=\"0\" cellpadding=\"0\" width=\"100%\"> <tbody>");
            strData.Append("<tr>");
            strData.Append("<td width=\"7%\" align=\"center\" style=\"border: 1px solid #000;\"><strong>19</strong></td>");
            strData.Append("<td width=\"92%\" colspan=\"3\" style=\"border: 1px solid #000; border-left: none;\"><strong>Short term Courses attended</strong></td></tr>");
            strData.Append("<tr>");
            strData.Append("<td width=\"60%\" colspan=\"2\" align=\"center\" style=\"border: 1px solid #000; border-top: none;\">Course Name</td>");
            strData.Append("<td width=\"19%\" align=\"center\" style=\"border: 1px solid #000; border-left: none; border-top: none;\">From Date</td>");
            strData.Append("<td width=\"19%\" align=\"center\" style=\"border: 1px solid #000; border-left: none; border-top: none;\">To Date</td>");
            strData.Append("</tr>");
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    strData.Append("<tr>");
                    strData.Append("<td width=\"60%\" colspan=\"2\" align=\"center\" style=\"border: 1px solid #000; border-top: none;\"><strong><label>" + ds.Tables[0].Rows[i]["SCouseName"].ToString() + "</label></strong></td>");
                    strData.Append("<td width=\"19%\" align=\"center\" style=\"border: 1px solid #000; border-left: none; border-top: none;\"><strong><label>" + ds.Tables[0].Rows[i]["SFromDate"].ToString() + "</label></strong></td>");
                    strData.Append("<td width=\"19%\" align=\"center\" style=\"border: 1px solid #000; border-left: none; border-top: none;\"><strong><label>" + ds.Tables[0].Rows[i]["STodate"].ToString() + "</label></strong></td>");
                    strData.Append("</tr>");
                }
            }
            else
            {
                strData.Append("<tr>");
                strData.Append("<td width=\"60%\" colspan=\"2\" align=\"center\" style=\"border: 1px solid #000; border-top: none;\">NA</td>");
                strData.Append("<td width=\"19%\" align=\"center\" style=\"border: 1px solid #000; border-left: none; border-top: none;\">NA</td>");
                strData.Append("<td width=\"19%\" align=\"center\" style=\"border: 1px solid #000; border-left: none; border-top: none;\">NA</td>");
                strData.Append("</tr>");
            }
            strData.Append("</tbody> </table>");
            tblShortTermCourse.InnerHtml = strData.ToString();

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void BindSportsActivities()
    {
        try
        {
            string where = " where Joining_Id=" + objdal.Decode(Request.QueryString["JId"].ToString()) + " and Status='App' and Del_sts='N'";
            DataSet ds = obj_JobUser.GetSportsActivitiesJn(where);
            StringBuilder strData = new StringBuilder();
            strData.Append("<table border=\"0\" cellspacing=\"0\" cellpadding=\"0\" width=\"100%\"> <tbody>");
            strData.Append("<tr>");
            strData.Append("<td width=\"7%\" align=\"center\" style=\"border: 1px solid #000;\"><strong>20</strong></td>");
            strData.Append("<td width=\"92%\" colspan=\"3\" style=\"border: 1px solid #000; border-left: none;\"><strong>Sports/ Co-Curricular Activities</strong></td></tr>");
            strData.Append("<tr>");
            strData.Append("<td width=\"60%\" colspan=\"2\" align=\"center\" style=\"border: 1px solid #000; border-top: none;\">Sports/ Co-Curricular Activities</td>");
            strData.Append("<td width=\"19%\" align=\"center\" style=\"border: 1px solid #000; border-left: none; border-top: none;\">Level at which represented. (e.g. University, State, National etc.)</td>");
            strData.Append("<td width=\"19%\" align=\"center\" style=\"border: 1px solid #000; border-left: none; border-top: none;\">Month &amp; Year when represented</td>");
            strData.Append("</tr>");
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    strData.Append("<tr>");
                    strData.Append("<td width=\"60%\" colspan=\"2\" align=\"center\" style=\"border: 1px solid #000; border-top: none;\"><strong><label>" + ds.Tables[0].Rows[i]["SpSportName"].ToString() + "</label></strong></td>");
                    strData.Append("<td width=\"19%\" align=\"center\" style=\"border: 1px solid #000; border-left: none; border-top: none;\"><strong><label>" + ds.Tables[0].Rows[i]["SpRepresentedLevel"].ToString() + "</label></strong></td>");
                    strData.Append("<td width=\"19%\" align=\"center\" style=\"border: 1px solid #000; border-left: none; border-top: none;\"><strong><label>" + ds.Tables[0].Rows[i]["SpRepresntedDate"].ToString() + "</label></strong></td>");
                    strData.Append("</tr>");
                }
            }
            else
            {
                strData.Append("<tr>");
                strData.Append("<td width=\"60%\" colspan=\"2\" align=\"center\" style=\"border: 1px solid #000; border-top: none;\">NA</td>");
                strData.Append("<td width=\"19%\" align=\"center\" style=\"border: 1px solid #000; border-left: none; border-top: none;\">NA</td>");
                strData.Append("<td width=\"19%\" align=\"center\" style=\"border: 1px solid #000; border-left: none; border-top: none;\">NA</td>");
                strData.Append("</tr>");
            }
            strData.Append("</tbody> </table>");
            tblSportsActivities.InnerHtml = strData.ToString();

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
}
 