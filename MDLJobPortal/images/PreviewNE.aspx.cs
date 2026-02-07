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
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;

public partial class MDLJobPortal2016_PreviewNE : JobPortalUserSession
{
    DataTable dt;
    jobportal objdal = new jobportal();
    IJob_Admin objJob = new Job_Admin();
    DataTable ds = new DataTable();
    IJob_User obj_JobUser = new Job_User();
    string photo = "";
    string sign = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["Login_id"] != null)
            {

            }
            else
            {
                Response.Redirect("logout.aspx", false);
                return;
            }

            #region try Start pageload
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                {
                    object[] insertdata = new object[5];
                    insertdata[0] = Session["reg_id"].ToString();
                    insertdata[1] = objdal.Decode(Request.QueryString["id"]);
                    #region Bind data by_reg id and job_id
                    DataSet ds_jobApply = obj_JobUser.GetNEUserData_by_Regid_AND_JobId(insertdata);
                    if (ds_jobApply.Tables[0].Rows.Count > 0)
                    {
                        if (ds_jobApply.Tables[0].Rows[0]["IsFresher"].ToString() == "Y")
                        {
                            lbltotalExperinece.Text = "0 Year";
                        }

                        if (ds_jobApply.Tables[0].Rows[0]["IsFresher_MDL"].ToString() == "Y")
                        {
                            lbltotalExperineceMDL.Text = "0 Year";
                        }

                        string Person_With_Disability = ds_jobApply.Tables[0].Rows[0]["Person_With_Disability"].ToString();
                        if (Person_With_Disability == "Y")
                        {
                            bank.Visible = false;
                        }
                        else
                        {
                            bank.Visible = true;
                        }

                        if (ds_jobApply.Tables[0].Rows[0]["IsCompleted"].ToString() == "C" || ds_jobApply.Tables[0].Rows[0]["IsCompleted"].ToString() == "P")
                        {
                            watermark.Visible = false;
                            EditAndSubmitpreview.Visible = false;
                            btn_edit.Visible = false;
                            btn_submit.Visible = false;
                            btnDownloadpdf.Visible = true;
                            divClose.Visible = true;
                            if (ds_jobApply.Tables[0].Rows[0]["IsCompleted"].ToString() == "P")
                            {
                                watermark.Visible = true;
                                btnDownloadpdf.Visible = false;
                                divClose.Visible = false;
                            }
                        }
                        else
                        {
                            watermark.Visible = true;
                            btnDownloadpdf.Visible = false;
                            divClose.Visible = false;
                        }

                        #region Educational section
                        string Job_Id = objdal.Decode(Request.QueryString["id"].ToString());
                        DataSet ds_Educational = obj_JobUser.GetjobpostdatabyId(Job_Id);
                        if (ds_Educational.Tables[0].Rows.Count > 0)
                        {
                            //

                            //for education Qualification
                            string isSSC = ds_Educational.Tables[0].Rows[0]["isSSC"].ToString();
                            string isHSC = ds_Educational.Tables[0].Rows[0]["isHSC"].ToString();
                            string isDiploma = ds_Educational.Tables[0].Rows[0]["isDiploma"].ToString();
                            string isGraduation = ds_Educational.Tables[0].Rows[0]["isGraduation"].ToString();
                            string isApprentice = ds_Educational.Tables[0].Rows[0]["isApprentice"].ToString();
                            string is_ITI = ds_Educational.Tables[0].Rows[0]["is_ITI"].ToString();
                            string Gate_reg = ds_Educational.Tables[0].Rows[0]["Gate_reg"].ToString();

                            if (isSSC == "Y")
                            {
                                tr_SSC.Visible = true;
                            }
                            if (isHSC == "Y")
                            {
                                tr_SSC.Visible = true;
                                tr_HSC.Visible = true;
                            }
                            if (is_ITI == "Y")
                            {
                                tr_ITI.Visible = true;
                            }
                            if (isApprentice == "Y")
                            {
                                tr_Apprenticeship.Visible = true;
                            }
                            if (isDiploma == "Y")
                            {
                                tr_SSC.Visible = true;
                                tr_HSC.Visible = true;
                                tbl_Diploma.Visible = true;
                            }
                            if (isGraduation == "Y")
                            {
                                tr_SSC.Visible = true;
                                tr_HSC.Visible = true;
                                tbl_Degree.Visible = true;
                            }

                            if (Gate_reg == "Y")
                            {
                                //tr_get_regi_no.Visible = true;
                            }
                            else
                            {
                                //tr_get_regi_no.Visible = false;
                            }

                        }
                        #endregion

                        #region Mediumof Passing
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["SSCMediumOfPassing"].ToString()))
                        {
                            lbl_SSCMediumOfPassing.Text = ds_jobApply.Tables[0].Rows[0]["SSCMediumOfPassing"].ToString();
                        }
                        else
                        {
                            lbl_SSCMediumOfPassing.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["HSC_MediumOfPassing"].ToString()))
                        {
                            lbl_HSC_MediumOfPassing.Text = ds_jobApply.Tables[0].Rows[0]["HSC_MediumOfPassing"].ToString();
                        }
                        else
                        {
                            lbl_HSC_MediumOfPassing.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["ITI_MediumOfPassing"].ToString()))
                        {
                            lbl_ITI_MediumOfPassing.Text = ds_jobApply.Tables[0].Rows[0]["ITI_MediumOfPassing"].ToString();
                        }
                        else
                        {
                            lbl_ITI_MediumOfPassing.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["ApprenticeMediumOfPassing"].ToString()))
                        {
                            lbl_ApprenticeMediumOfPassing.Text = ds_jobApply.Tables[0].Rows[0]["ApprenticeMediumOfPassing"].ToString();
                        }
                        else
                        {
                            lbl_ssc_cource.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Diploma_MediumOfPassing"].ToString()))
                        {
                            lbl_Diploma_MediumOfPassing.Text = ds_jobApply.Tables[0].Rows[0]["Diploma_MediumOfPassing"].ToString();
                        }
                        else
                        {
                            lbl_Diploma_MediumOfPassing.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Degree_MediumOfPassing"].ToString()))
                        {
                            lbl_Degree_MediumOfPassing.Text = ds_jobApply.Tables[0].Rows[0]["Degree_MediumOfPassing"].ToString();
                        }
                        else
                        {
                            lbl_Degree_MediumOfPassing.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Other_MediumOfPassing"].ToString()))
                        {
                            lbl_Other_MediumOfPassing.Text = ds_jobApply.Tables[0].Rows[0]["Other_MediumOfPassing"].ToString();
                        }
                        else
                        {
                            lbl_Other_MediumOfPassing.Text = "NA";
                        }

                        #endregion

                        #region Personal data
                        //
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Advertisement_no"].ToString()))
                        {
                            lbl_Adv_ref_no.Text = ds_jobApply.Tables[0].Rows[0]["Advertisement_no"].ToString();
                        }
                        else
                        {
                            lbl_Adv_ref_no.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Job_title"].ToString()))
                        {
                            lbl_post.Text = ds_jobApply.Tables[0].Rows[0]["Job_title"].ToString();
                        }
                        else
                        {
                            lbl_post.Text = "NA";
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Job_reg_No"].ToString()))
                        {
                            lblJobRegistrationNumber.Text = ds_jobApply.Tables[0].Rows[0]["Job_reg_No"].ToString();
                        }


                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["photo_name"].ToString()))
                        {
                            photo = ds_jobApply.Tables[0].Rows[0]["photo_name"].ToString();
                            string photo_name = Server.MapPath("~/MDLJobPortal/writereaddata/Photo/" + ds_jobApply.Tables[0].Rows[0]["photo_name"].ToString());
                            if (File.Exists(photo_name))
                            {
                                // img_photo.ImageUrl = "../MDLJobPortal/writereaddata/Photo/" + ds_jobApply.Tables[0].Rows[0]["photo_name"].ToString();
                                img_photo.Src = "~/MDLJobPortal/writereaddata/Photo/" + ds_jobApply.Tables[0].Rows[0]["photo_name"].ToString();

                            }
                            else
                            {
                                //img_photo.ImageUrl = "../MDLJobPortal/writereaddata/Photo/no_photo_icon_big.gif";
                                img_photo.Src = "~/MDLJobPortal/writereaddata/Photo/no_photo_icon_big.gif";
                            }
                        }
                        else
                        {
                            // img_photo.ImageUrl = "../MDLJobPortal/writereaddata/Photo/no_photo_icon_big.gif";
                            img_photo.Src = "~/MDLJobPortal/writereaddata/Photo/no_photo_icon_big.gif";

                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["signature_name"].ToString()))
                        {
                            sign = ds_jobApply.Tables[0].Rows[0]["signature_name"].ToString();
                            string signature_name = Server.MapPath("~/MDLJobPortal/writereaddata/signature/" + ds_jobApply.Tables[0].Rows[0]["signature_name"].ToString());
                            if (File.Exists(signature_name))
                            {
                                img_sign.Src = "~/MDLJobPortal/writereaddata/signature/" + ds_jobApply.Tables[0].Rows[0]["signature_name"].ToString();

                            }
                            else
                            {
                                img_sign.Src = "~/MDLJobPortal/writereaddata/signature/no_photo_icon_big.gif";
                            }
                        }
                        else
                        {
                            img_sign.Src = "~/MDLJobPortal/writereaddata/signature/no_photo_icon_big.gif";

                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Added_On"].ToString()))
                        {
                            lbl_app_sub_date.Text = ds_jobApply.Tables[0].Rows[0]["Added_On"].ToString();
                        }
                        else
                        {
                            lbl_app_sub_date.Text = "NA";
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["first_name"].ToString()))
                        {
                            lbl_Name.Text = ds_jobApply.Tables[0].Rows[0]["salutation"].ToString() + " " + ds_jobApply.Tables[0].Rows[0]["first_name"].ToString() + " " + ds_jobApply.Tables[0].Rows[0]["middle_name"].ToString() + " " + ds_jobApply.Tables[0].Rows[0]["last_name"].ToString();
                        }
                        else
                        {
                            lbl_Name.Text = "NA";
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Father_First_Name"].ToString()))
                        {
                            lbl_fname.Text = ds_jobApply.Tables[0].Rows[0]["Father_salutation"].ToString() + " " + ds_jobApply.Tables[0].Rows[0]["Father_First_Name"].ToString() + " " + ds_jobApply.Tables[0].Rows[0]["Father_Middle_Name"].ToString() + " " + ds_jobApply.Tables[0].Rows[0]["Father_Last_Name"].ToString();

                        }
                        else
                        {
                            lbl_fname.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["date_of_birth"].ToString()))
                        {
                            lbl_dob.Text = ds_jobApply.Tables[0].Rows[0]["date_of_birth"].ToString();
                        }
                        else
                        {
                            lbl_dob.Text = "NA";
                        }
                        //
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Age_As_On"].ToString()))
                        {
                            lbl_ageOn.Text = ds_jobApply.Tables[0].Rows[0]["Age_As_On"].ToString();
                        }
                        else
                        {
                            div_lblAge.Visible = false;
                            lbl_ageOn.Text = "NA";
                        }
                        //
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Religion"].ToString()))
                        {
                            lbl_religion.Text = ds_jobApply.Tables[0].Rows[0]["Religion"].ToString();
                        }
                        else
                        {
                            lbl_religion.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Category"].ToString()))
                        {
                            lbl_category.Text = ds_jobApply.Tables[0].Rows[0]["Category"].ToString();
                        }
                        else
                        {
                            lbl_category.Text = "NA";
                        }

                        //-----------Physical Disability Type ----------
                        if (ds_jobApply.Tables[0].Rows[0]["Person_With_Disability"].ToString() == "Y")
                        {
                            tr_physicalDisabilityType.Visible = true;
                            tr_percentageDisability.Visible = true;
                            tr_Scribe.Visible = true;

                            lbl_IsPerson_With_Disability.Text = "Yes";
                            if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Disability_Type"].ToString()))
                            {
                                lbl_phy_disability.Text = ds_jobApply.Tables[0].Rows[0]["Disability_Type"].ToString();
                            }
                            else
                            {
                                lbl_phy_disability.Text = "NA";
                            }
                            if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Disability_Percentage"].ToString()))
                            {
                                lbl_dis_perc.Text = ds_jobApply.Tables[0].Rows[0]["Disability_Percentage"].ToString();
                            }
                            else
                            {
                                lbl_dis_perc.Text = "NA";
                            }

                            if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Scribe_sts"].ToString()))
                            {
                                if (ds_jobApply.Tables[0].Rows[0]["Scribe_sts"].ToString() == "Y")
                                {
                                    lbl_scribe_sts.Text = "Yes";
                                }
                                else
                                {
                                    lbl_scribe_sts.Text = "No";
                                }

                            }
                            else
                            {
                                lbl_scribe_sts.Text = "NA";
                            }

                        }
                        else
                        {
                            tr_Scribe.Visible = false;
                            lbl_IsPerson_With_Disability.Text = "No";
                        }
                        //------------------------------

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Age_relaxation_sought1"].ToString()))
                        {
                            lbl_age_rex_sought.Text = ds_jobApply.Tables[0].Rows[0]["Age_relaxation_sought1"].ToString();
                        }
                        else
                        {
                            lbl_age_rex_sought.Text = "NA";
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["OnlineExamTraining"].ToString()))
                        {
                            string OTE = ds_jobApply.Tables[0].Rows[0]["OnlineExamTraining"].ToString();
                            if (OTE == "0")
							{
                                divOET.Visible = true;
                                lbl_OnlineExamTraining.Visible = true;
                                lbl_OnlineExamTraining.Text = "NO";

                            }
							else {
                            divOET.Visible = true;
                            lbl_OnlineExamTraining.Visible = true;
                            lbl_OnlineExamTraining.Text = ds_jobApply.Tables[0].Rows[0]["OnlineExamTraining"].ToString();
                            }
                        }
                        else
                        {
                            lbl_OnlineExamTraining.Text = "NA";
                        }



                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Is_MDL_Apprentice"].ToString()))
                        {
                            if (ds_jobApply.Tables[0].Rows[0]["Is_MDL_Apprentice"].ToString() == "Y")
                            {
                                lbl_Is_MDL_Apprentice.Text = "Yes";

                                if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Apprentice_Start_Date"].ToString()))
                                {
                                    lbl_ApprenticeStartDate.Text = ds_jobApply.Tables[0].Rows[0]["Apprentice_Start_Date"].ToString();
                                }
                                else
                                {
                                    lbl_ApprenticeStartDate.Text = "NA";
                                }
                                if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Apprentice_End_Date"].ToString()))
                                {
                                    lbl_ApprenticeEndDate.Text = ds_jobApply.Tables[0].Rows[0]["Apprentice_End_Date"].ToString();
                                }
                                else
                                {
                                    lbl_ApprenticeEndDate.Text = "NA";
                                }
                                if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Apprentice_Duration"].ToString()))
                                {
                                    lbl_ApprenticeDuration.Text = ds_jobApply.Tables[0].Rows[0]["Apprentice_Duration"].ToString() + " (In Year's)";
                                }
                                else
                                {
                                    lbl_ApprenticeDuration.Text = "NA";
                                }
                            }
                            else
                            {
                                lbl_Is_MDL_Apprentice.Text = "No";
                                tr_ApprenticeDate.Visible = false;
                                lbl_ApprenticeDuration.Text = "NA";
                            }
                        }
                        else
                        {
                            tr_ApprenticeDate.Visible = false;
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Nationality"].ToString()))
                        {
                            lbl_nationality.Text = ds_jobApply.Tables[0].Rows[0]["Nationality"].ToString();
                        }
                        else
                        {
                            lbl_nationality.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["State_of_Domicile"].ToString()))
                        {
                            lbl_stateOfDomicile.Text = ds_jobApply.Tables[0].Rows[0]["State_of_Domicile"].ToString();
                        }
                        else
                        {
                            lbl_stateOfDomicile.Text = "NA";
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["gender"].ToString()))
                        {
                            lbl_gender.Text = ds_jobApply.Tables[0].Rows[0]["gender"].ToString();
                        }
                        else
                        {
                            lbl_gender.Text = "NA";
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Marital_Status"].ToString()))
                        {
                            lbl_marital_sts.Text = ds_jobApply.Tables[0].Rows[0]["Marital_Status"].ToString();
                        }
                        else
                        {
                            lbl_marital_sts.Text = "NA";
                        }
                        //
                        if (ds_jobApply.Tables[0].Rows[0]["Marital_Status"].ToString() == "Married" && ds_jobApply.Tables[0].Rows[0]["gender"].ToString() == "Female")
                        {
                            tr_husband.Visible = true;
                            if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Husband_First_Name"].ToString()))
                            {
                                lbl_husband_name.Text = ds_jobApply.Tables[0].Rows[0]["Husband_Salutation"].ToString() + " " + ds_jobApply.Tables[0].Rows[0]["Husband_First_Name"].ToString() + " " + ds_jobApply.Tables[0].Rows[0]["Husband_Middle_Name"].ToString() + " " + ds_jobApply.Tables[0].Rows[0]["Husband_Last_Name"].ToString();
                            }
                            else
                            {
                                lbl_husband_name.Text = "NA";
                            }

                        }
                        else
                        {
                            lbl_husband_name.Text = "NA";
                        }
                        //
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["primary_email"].ToString()))
                        {
                            lbl_email.Text = ds_jobApply.Tables[0].Rows[0]["primary_email"].ToString();
                        }
                        else
                        {
                            lbl_email.Text = "NA";
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["alternate_email"].ToString()))
                        {
                            lbl_alter_email.Text = ds_jobApply.Tables[0].Rows[0]["alternate_email"].ToString();
                        }
                        else
                        {
                            tdAltEmailText.Visible = false;
                            tdAltEmail.Visible = false;
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["mobile_no"].ToString()))
                        {
                            lbl_mobile_no.Text = ds_jobApply.Tables[0].Rows[0]["mobile_no"].ToString();
                        }
                        else
                        {
                            lbl_mobile_no.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["alternate_mobile_no"].ToString()))
                        {
                            lbl_alt_mobile_no.Text = ds_jobApply.Tables[0].Rows[0]["alternate_mobile_no"].ToString();
                        }
                        else
                        {
                            tdAltMobileNo.Visible = false;
                            tdAltMobileNoText.Visible = false;
                        }



                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Emp_Exchange_No"].ToString()))
                        {
                            tr_emp_exchange_no.Visible = true;
                            lbl_emp_exchange_no.Text = ds_jobApply.Tables[0].Rows[0]["Emp_Exchange_No"].ToString();
                        }
                        else
                        {
                            lbl_emp_exchange_no.Text = "NA";
                        }


                        if (string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["test_center_ids"].ToString()) || ds_jobApply.Tables[0].Rows[0]["test_center_ids"].ToString() == "0")
                        {
                            td_test_text.Visible = false;
                            td_test_center.Visible = false;
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["city_name"].ToString()))
                        {
                            lbl_TestCenter.Text = ds_jobApply.Tables[0].Rows[0]["city_name"].ToString();
                        }
                        else
                        {
                            lbl_TestCenter.Text = "NA";
                        }

                        if (ds_jobApply.Tables[0].Rows[0]["is_Driving_Lincense"].ToString() == "Y")
                        {
                            if (ds_jobApply.Tables[0].Rows[0]["Driving_License"].ToString() != "Select")
                            {
                                tr_Driving_lincence.Visible = true;
                                lbl_drivinglincence.Text = "Yes";
                                lbl_DrivingLicenseType.Text = ds_jobApply.Tables[0].Rows[0]["Driving_License"].ToString();
                            }
                            else
                            {
                                lbl_drivinglincence.Text = "Yes";
                                lbl_DrivingLicenseType.Visible = false;
                                lbl_LicenseType.Visible = false;
                            }
                            if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Driving_License_Number"].ToString()))
                            {
                                lbl_DrivingLicenseNumber.Text = "/" + ds_jobApply.Tables[0].Rows[0]["Driving_License_Number"].ToString();
                            }

                        }
                        else
                        {
                            lbl_drivinglincence.Text = "No";
                            lbl_DrivingLicenseType.Visible = false;
                            lbl_LicenseType.Visible = false;
                        }

                        #endregion

                        #region Extra field 

                        DataSet ds = obj_JobUser.GetDynamicFieldsByJobId(objdal.Decode(Request.QueryString["id"].ToString()));
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Dynamic_English"].ToString()))
                            {
                                if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["ExtraField1"].ToString()))
                                {
                                    tr_extra_field1.Visible = true;
                                    lbl_field1_Name.Text = ds.Tables[0].Rows[0]["Dynamic_English"].ToString() + " / " + ds.Tables[0].Rows[0]["Dynamic_Hindi"].ToString() + " :";
                                    lbl_field1data.Text = ds_jobApply.Tables[0].Rows[0]["ExtraField1"].ToString();
                                }
                            }
                        }
                        if (ds.Tables[0].Rows.Count > 1)
                        {
                            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[1]["Dynamic_English"].ToString()))
                            {
                                if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["ExtraField2"].ToString()))
                                {
                                    tr_extra_field2.Visible = true;
                                    lbl_field2_Name.Text = ds.Tables[0].Rows[1]["Dynamic_English"].ToString() + " / " + ds.Tables[0].Rows[1]["Dynamic_Hindi"].ToString() + " :";
                                    lbl_field2data.Text = ds_jobApply.Tables[0].Rows[0]["ExtraField2"].ToString();
                                }
                            }
                        }

                        if (ds.Tables[0].Rows.Count > 2)
                        {
                            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[2]["Dynamic_English"].ToString()))
                            {
                                if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["ExtraField3"].ToString()))
                                {
                                    tr_extra_field3.Visible = true;
                                    lbl_field3_Name.Text = ds.Tables[0].Rows[2]["Dynamic_English"].ToString() + " / " + ds.Tables[0].Rows[2]["Dynamic_Hindi"].ToString() + " :";
                                    lbl_field3data.Text = ds_jobApply.Tables[0].Rows[0]["ExtraField3"].ToString();
                                }
                            }
                        }
                        if (ds.Tables[0].Rows.Count > 3)
                        {
                            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[3]["Dynamic_English"].ToString()))
                            {
                                if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["ExtraField4"].ToString()))
                                {
                                    tr_extra_field4.Visible = true;
                                    lbl_field4_Name.Text = ds.Tables[0].Rows[3]["Dynamic_English"].ToString() + " / " + ds.Tables[0].Rows[3]["Dynamic_Hindi"].ToString() + " :";
                                    lbl_field4data.Text = ds_jobApply.Tables[0].Rows[0]["ExtraField4"].ToString();
                                }
                            }
                        }
                        if (ds.Tables[0].Rows.Count > 4)
                        {
                            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[4]["Dynamic_English"].ToString()))
                            {
                                if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["ExtraField5"].ToString()))
                                {
                                    tr_extra_field5.Visible = true;
                                    lbl_field5_Name.Text = ds.Tables[0].Rows[4]["Dynamic_English"].ToString() + " / " + ds.Tables[0].Rows[4]["Dynamic_Hindi"].ToString() + " :";
                                    lbl_field5data.Text = ds_jobApply.Tables[0].Rows[0]["ExtraField5"].ToString();
                                }
                            }
                        }
                        /// 
                        #endregion

                        #region Ex-serviceman and is employee of MDL
                        //-------------Ex-serviceman and is employee of MDL---------------                 
                        if (ds_jobApply.Tables[0].Rows[0]["ex_Servicemen"].ToString() == "Y")
                        {
                            tr_ex_Servicemen_Years.Visible = true;
                            tr_ex_Servicemen_status.Visible = true;
                            lbl_ex_Servicemen.Text = "Yes";

                            if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["ex_Servicemen_Years"].ToString()))
                            {
                                lbl_ex_Servicemen_Years.Text = ds_jobApply.Tables[0].Rows[0]["ex_Servicemen_Years"].ToString();
                            }
                            else
                            {
                                lbl_ex_Servicemen_Years.Text = "NA";
                            }

                            if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["ex_Servicemen_Status"].ToString()))
                            {
                                lbl_ex_Servicemen_Status.Text = ds_jobApply.Tables[0].Rows[0]["ex_Servicemen_Status"].ToString();
                            }
                            else
                            {
                                lbl_ex_Servicemen_Status.Text = "NA";
                            }

                            if (lbl_ex_Servicemen_Status.Text == "Last Year Of Service")
                            {
                                lbl_ex_Service_DateOfRetirement.Text = ds_jobApply.Tables[0].Rows[0]["ex_Service_DateOfRetirement"].ToString();
                                tr_ex_Servicemen_date_of_retierment.Visible = true;
                            }

                        }
                        else
                        {
                            lbl_ex_Servicemen.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Is_work_in_shipbuilding_industry"].ToString()))
                        {
                            if (ds_jobApply.Tables[0].Rows[0]["Is_work_in_shipbuilding_industry"].ToString() == "Y")
                            {
                                lbl_Is_work_in_shipbuilding_industry.Text = "Yes";
                            }
                            else
                            {
                                lbl_Is_work_in_shipbuilding_industry.Text = "No";
                            }
                        }
                        else
                        {
                            lbl_Is_work_in_shipbuilding_industry.Text = "No";
                        }



                        if (ds_jobApply.Tables[0].Rows[0]["Is_MDL_Employee"].ToString() == "Y")
                        {
                            lbl_mdl_emp.Text = "Yes";
                            lbl_MDL_Employee_No.Text = ds_jobApply.Tables[0].Rows[0]["MDL_Employee_No"].ToString();
                            tr_MDL_Employee_No.Visible = false;
                         

                            tr_disciplinary.Visible = true;
                            if (ds_jobApply.Tables[0].Rows[0]["Is_disciplinary"].ToString() == "Y")
                            {
                                lbl_Is_disciplianry.Text = "Yes";
                                tr_disciplinary_Detail.Visible = true;
                                lbl_Disciplianry_Detail.Text = ds_jobApply.Tables[0].Rows[0]["Disciplinary_Detail"].ToString();
                            }
                            else
                            {
                                lbl_Is_disciplianry.Text = "No";
                                tr_disciplinary_Detail.Visible = false;
                            }

                        }
                        else
                        {

                            lbl_mdl_emp.Text = "No";
                        }

                        if (ds_jobApply.Tables[0].Rows[0]["Is_work_in_shipbuilding_industry"].ToString() == "Y")
                        {
                            trTotalWorkExp_MDL.Visible = true;
                            tr_MdlEmployee.Visible = true;
                        }
                        else
                        {
                            trTotalWorkExp_MDL.Visible = false;
                        }

                        #endregion

                        #region Corespondance address
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Line1"].ToString()))
                        {
                            lbl_line1.Text = ds_jobApply.Tables[0].Rows[0]["Line1"].ToString();
                        }
                        else
                        {
                            lbl_line1.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Line2"].ToString()))
                        {
                            lbl_line2.Text = ds_jobApply.Tables[0].Rows[0]["Line2"].ToString();
                        }
                        else
                        {
                            lbl_line2.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Line3"].ToString()))
                        {
                            lbl_line3.Text = ds_jobApply.Tables[0].Rows[0]["Line3"].ToString();
                            trLine3.Visible = true;
                        }
                        else
                        {
                            trLine3.Visible = false;
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["City"].ToString()))
                        {
                            lbl_city.Text = ds_jobApply.Tables[0].Rows[0]["City"].ToString();
                            trcity.Visible = true;
                        }
                        else
                        {
                            trcity.Visible = false;
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Pin_Code"].ToString()))
                        {
                            lbl_pin.Text = ds_jobApply.Tables[0].Rows[0]["Pin_Code"].ToString();
                            trPinCode.Visible = true;
                        }
                        else
                        {
                            trPinCode.Visible = false;
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["State"].ToString()))
                        {
                            lbl_state.Text = ds_jobApply.Tables[0].Rows[0]["State"].ToString();
                            trState.Visible = true;
                        }
                        else
                        {
                            trState.Visible = false;
                        }
                        //added by rohit
                        #region Parmament Addess
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["pLine1"].ToString()))
                        {
                            plbl_line1.Text = ds_jobApply.Tables[0].Rows[0]["pLine1"].ToString();
                        }
                        else
                        {
                            plbl_line1.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["pLine2"].ToString()))
                        {
                            plbl_line2.Text = ds_jobApply.Tables[0].Rows[0]["pLine2"].ToString();
                        }
                        else
                        {
                            plbl_line2.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["pLine3"].ToString()))
                        {
                            plbl_line3.Text = ds_jobApply.Tables[0].Rows[0]["pLine3"].ToString();
                            trLine3.Visible = true;
                        }
                        else
                        {
                            trLine3.Visible = false;
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["pCity"].ToString()))
                        {
                            plbl_city.Text = ds_jobApply.Tables[0].Rows[0]["pCity"].ToString();
                            trcity.Visible = true;
                        }
                        else
                        {
                            trcity.Visible = false;
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["pPin_Code"].ToString()))
                        {
                            plbl_pin.Text = ds_jobApply.Tables[0].Rows[0]["pPin_Code"].ToString();
                            trPinCode.Visible = true;
                        }
                        else
                        {
                            trPinCode.Visible = false;
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["pState"].ToString()))
                        {
                            plbl_state.Text = ds_jobApply.Tables[0].Rows[0]["pState"].ToString();
                            trState.Visible = true;
                        }
                        else
                        {
                            trState.Visible = false;
                        }

                        //added by rohit
                        #endregion
                        //----------------------------------//For educational qualification--------------------------
                        #endregion

                        #region SSC

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["SSC_Course"].ToString()))
                        {
                            lbl_ssc_cource.Text = ds_jobApply.Tables[0].Rows[0]["SSC_Course"].ToString();
                        }
                        else
                        {
                            lbl_ssc_cource.Text = "NA";
                        }


                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["SSC_InstituteName"].ToString()))
                        {
                            lbl_ssc_institute.Text = ds_jobApply.Tables[0].Rows[0]["SSC_InstituteName"].ToString();
                            tr_SSC.Visible = true;


                        }
                        else
                        {
                            tr_SSC.Visible = false;
                        }


                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["SSC_YearPassing"].ToString()))
                        {
                            string[] date = ds_jobApply.Tables[0].Rows[0]["SSC_YearPassing"].ToString().Split('/');
                            if (date[2].ToString() == "1900")
                            {
                                lbl_ssc_pass_date.Text = "NA";
                            }
                            else
                            {
                                lbl_ssc_pass_date.Text = ds_jobApply.Tables[0].Rows[0]["SSC_YearPassing"].ToString();
                            }
                        }
                        else
                        {
                            lbl_ssc_pass_date.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["SSC_Subject"].ToString()))
                        {
                            lbl_ssc_subject.Text = ds_jobApply.Tables[0].Rows[0]["SSC_Subject"].ToString();
                        }
                        else
                        {
                            lbl_ssc_subject.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["SSC_Percentage"].ToString()))
                        {
                            lbl_ssc_per.Text = ds_jobApply.Tables[0].Rows[0]["SSC_Percentage"].ToString();
                        }
                        else
                        {
                            lbl_ssc_per.Text = "NA";
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["SSC_Grade"].ToString()))
                        {
                            lbl_ssc_Class.Text = ds_jobApply.Tables[0].Rows[0]["SSC_Grade"].ToString();
                        }
                        else
                        {
                            lbl_ssc_Class.Text = "NA";
                        }

                        #endregion SSC

                        #region HSC

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["HSC_Course"].ToString()))
                        {
                            lbl_hsc_Course.Text = ds_jobApply.Tables[0].Rows[0]["HSC_Course"].ToString();
                        }
                        else
                        {
                            lbl_hsc_Course.Text = "NA";
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["HSC_InstituteName"].ToString()))
                        {
                            lbl_hsc_institute.Text = ds_jobApply.Tables[0].Rows[0]["HSC_InstituteName"].ToString();
                        }
                        else
                        {
                            tr_HSC.Visible = false;
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["HSC_YearPassing"].ToString()))
                        {
                            string[] date = ds_jobApply.Tables[0].Rows[0]["HSC_YearPassing"].ToString().Split('/');
                            if (date[2].ToString() == "1900")
                            {
                                lbl_hsc_pass_date.Text = "NA";
                            }
                            else
                            {
                                lbl_hsc_pass_date.Text = ds_jobApply.Tables[0].Rows[0]["HSC_YearPassing"].ToString();
                            }
                        }
                        else
                        {
                            lbl_hsc_pass_date.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["HSC_Percentage"].ToString()))
                        {
                            lbl_hsc_per.Text = ds_jobApply.Tables[0].Rows[0]["HSC_Percentage"].ToString();
                        }
                        else
                        {
                            lbl_hsc_per.Text = "NA";
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["HSC_Subject"].ToString()))
                        {
                            lbl_hsc_subject.Text = ds_jobApply.Tables[0].Rows[0]["HSC_Subject"].ToString();
                        }
                        else
                        {
                            lbl_hsc_subject.Text = "NA";
                        }


                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["HSC_Grade"].ToString()))
                        {
                            lbl_hsc_Class.Text = ds_jobApply.Tables[0].Rows[0]["HSC_Grade"].ToString();
                        }
                        else
                        {
                            lbl_hsc_Class.Text = "NA";
                        }

                        #endregion HSC

                        #region ITI

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["ITI_Course"].ToString()))
                        {
                            lbl_ITI_course.Text = ds_jobApply.Tables[0].Rows[0]["ITI_Course"].ToString();
                        }
                        else
                        {
                            tr_ITI.Visible = false;
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["ITI_InstituteName"].ToString()))
                        {
                            lbl_ITI_institute.Text = ds_jobApply.Tables[0].Rows[0]["ITI_InstituteName"].ToString();
                        }
                        else
                        {
                            tr_ITI.Visible = false;
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["ITI_YearPassing"].ToString()))
                        {
                            string[] date = ds_jobApply.Tables[0].Rows[0]["ITI_YearPassing"].ToString().Split('/');
                            if (date[2].ToString() == "1900")
                            {
                                lbl_ITI_pass_date.Text = "NA";
                            }
                            else
                            {
                                lbl_ITI_pass_date.Text = ds_jobApply.Tables[0].Rows[0]["ITI_YearPassing"].ToString();
                            }
                        }
                        else
                        {
                            lbl_ITI_pass_date.Text = "NA";
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["ITI_Percentage"].ToString()))
                        {
                            lbl_ITI_per.Text = ds_jobApply.Tables[0].Rows[0]["ITI_Percentage"].ToString();
                        }
                        else
                        {
                            lbl_ITI_per.Text = "NA";
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["ITI_Subject"].ToString()))
                        {
                            lbl_ITI_subject.Text = ds_jobApply.Tables[0].Rows[0]["ITI_Subject"].ToString();
                        }
                        else
                        {
                            lbl_ITI_subject.Text = "NA";
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["ITI_Grade"].ToString()))
                        {
                            lbl_ITI_Class.Text = ds_jobApply.Tables[0].Rows[0]["ITI_Grade"].ToString();
                        }
                        else
                        {
                            lbl_ITI_Class.Text = "NA";
                        }

                        #endregion ITI

                        #region Apprentice



                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Apprentice_Trade_Name"].ToString()))
                        {
                            lbl_Appretice_Course.Text = ds_jobApply.Tables[0].Rows[0]["Apprentice_Trade_Name"].ToString();
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Apprentice_Course"].ToString()))
                            {
                                lbl_Appretice_Course.Text = ds_jobApply.Tables[0].Rows[0]["Apprentice_Course"].ToString();
                            }
                            else
                            {
                                lbl_Appretice_Course.Text = "NA";
                                tr_Apprenticeship.Visible = false;
                            }
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Apprentice_InstituteName"].ToString()))
                        {
                            lbl_Apprentice_institute.Text = ds_jobApply.Tables[0].Rows[0]["Apprentice_InstituteName"].ToString();
                        }
                        else
                        {
                            tr_Apprenticeship.Visible = false;
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Apprentice_YearPassing"].ToString()))
                        {
                            string[] date = ds_jobApply.Tables[0].Rows[0]["Apprentice_YearPassing"].ToString().Split('/');
                            if (date[2].ToString() == "1900")
                            {
                                lbl_Apprentice_pass_date.Text = "NA";
                            }
                            else
                            {
                                lbl_Apprentice_pass_date.Text = ds_jobApply.Tables[0].Rows[0]["Apprentice_YearPassing"].ToString();
                            }
                        }
                        else
                        {
                            lbl_Apprentice_pass_date.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Apprentice_Percentage"].ToString()))
                        {
                            lbl_Apprentice_per.Text = ds_jobApply.Tables[0].Rows[0]["Apprentice_Percentage"].ToString();
                        }
                        else
                        {
                            lbl_Apprentice_per.Text = "NA";
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Apprentice_Subject"].ToString()))
                        {
                            lbl_Apprentice_subject.Text = ds_jobApply.Tables[0].Rows[0]["Apprentice_Subject"].ToString();
                        }
                        else
                        {
                            lbl_Apprentice_subject.Text = "NA";
                        }


                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Apprentice_Grade"].ToString()))
                        {
                            lbl_Apprentice_Class.Text = ds_jobApply.Tables[0].Rows[0]["Apprentice_Grade"].ToString();
                        }
                        else
                        {
                            lbl_Apprentice_Class.Text = "NA";
                        }

                        #endregion Apprentice

                        #region Diploma
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Diploma_No_Of_Sem"].ToString()))
                        {
                            lbl_Diploma_No_Of_Sem.Text = ds_jobApply.Tables[0].Rows[0]["Diploma_No_Of_Sem"].ToString();
                            if (ds_jobApply.Tables[0].Rows[0]["Diploma_No_Of_Sem"].ToString() == "4")
                            {
                                tr_Sem5.Visible = false;
                                tr_Sem6.Visible = false;
                                tr_Sem7.Visible = false;
                                tr_Sem8.Visible = false;
                            }
                            else if (ds_jobApply.Tables[0].Rows[0]["Diploma_No_Of_Sem"].ToString() == "6")
                            {
                                tr_Sem7.Visible = false;
                                tr_Sem8.Visible = false;
                            }
                        }
                        else
                        {
                            tr_sem_count.Visible = false;
                            tr_sem_title.Visible = false;
                            tr_Sem1.Visible = false;
                            tr_Sem2.Visible = false;
                            tr_Sem3.Visible = false;
                            tr_Sem4.Visible = false;
                            tr_Sem5.Visible = false;
                            tr_Sem6.Visible = false;
                            tr_Sem7.Visible = false;
                            tr_Sem8.Visible = false;
                            //tbl_Diploma.Visible = false;
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Diploma_Course"].ToString()))
                        {
                            lbl_Diploma_Course.Text = ds_jobApply.Tables[0].Rows[0]["Diploma_Course"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Diploma_InstituteName"].ToString()))
                        {
                            lbl_Diploma_InstituteName.Text = ds_jobApply.Tables[0].Rows[0]["Diploma_InstituteName"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Diploma_YearPassing"].ToString()))
                        {
                            string[] date = ds_jobApply.Tables[0].Rows[0]["Diploma_YearPassing"].ToString().Split('/');
                            if (date[2].ToString() == "1900")
                            {
                                lbl_Diploma_YearPassing.Text = "NA";
                            }
                            else
                            {
                                lbl_Diploma_YearPassing.Text = ds_jobApply.Tables[0].Rows[0]["Diploma_YearPassing"].ToString();
                            }
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Diploma_Percentage"].ToString()))
                        {
                            lbl_Diploma_Percentage.Text = ds_jobApply.Tables[0].Rows[0]["Diploma_Percentage"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Diploma_Grade"].ToString()))
                        {
                            lbl_Diploma_Class.Text = ds_jobApply.Tables[0].Rows[0]["Diploma_Grade"].ToString();
                        }
                        else
                        {
                            lbl_Diploma_Class.Text = "NA";
                        }

                        DataSet dsDiplomaMarks = obj_JobUser.Get_User_DiplomaMarks_NE(Session["reg_id"].ToString());
                        if (dsDiplomaMarks.Tables[0].Rows.Count > 0)
                        {
                            for (int i = 0; i < dsDiplomaMarks.Tables[0].Rows.Count; i++)
                            {
                                if (dsDiplomaMarks.Tables[0].Rows[i]["Semester"].ToString() == "1")
                                {
                                    lbl_ObtainedMark_Sem1.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_obtained_Marks"].ToString();
                                    lbl_OutOf_Mark_Sem1.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_OutOfMarks"].ToString();
                                    lbl_Diploma_Percentage_Sem1.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_Percentage"].ToString();
                                }
                                else if (dsDiplomaMarks.Tables[0].Rows[i]["Semester"].ToString() == "2")
                                {
                                    lbl_ObtainedMark_Sem2.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_obtained_Marks"].ToString();
                                    lbl_OutOf_Mark_Sem2.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_OutOfMarks"].ToString();
                                    lbl_Diploma_Percentage_Sem2.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_Percentage"].ToString();
                                }
                                else if (dsDiplomaMarks.Tables[0].Rows[i]["Semester"].ToString() == "3")
                                {
                                    lbl_ObtainedMark_Sem3.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_obtained_Marks"].ToString();
                                    lbl_OutOf_Mark_Sem3.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_OutOfMarks"].ToString();
                                    lbl_Diploma_Percentage_Sem3.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_Percentage"].ToString();
                                }
                                else if (dsDiplomaMarks.Tables[0].Rows[i]["Semester"].ToString() == "4")
                                {
                                    lbl_ObtainedMark_Sem4.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_obtained_Marks"].ToString();
                                    lbl_OutOf_Mark_Sem4.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_OutOfMarks"].ToString();
                                    lbl_Diploma_Percentage_Sem4.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_Percentage"].ToString();
                                }
                                else if (dsDiplomaMarks.Tables[0].Rows[i]["Semester"].ToString() == "5")
                                {
                                    lbl_ObtainedMark_Sem5.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_obtained_Marks"].ToString();
                                    lbl_OutOf_Mark_Sem5.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_OutOfMarks"].ToString();
                                    lbl_Diploma_Percentage_Sem5.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_Percentage"].ToString();
                                }
                                else if (dsDiplomaMarks.Tables[0].Rows[i]["Semester"].ToString() == "6")
                                {
                                    lbl_ObtainedMark_Sem6.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_obtained_Marks"].ToString();
                                    lbl_OutOf_Mark_Sem6.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_OutOfMarks"].ToString();
                                    lbl_Diploma_Percentage_Sem6.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_Percentage"].ToString();
                                }

                                else if (dsDiplomaMarks.Tables[0].Rows[i]["Semester"].ToString() == "7")
                                {
                                    lbl_ObtainedMark_Sem7.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_obtained_Marks"].ToString();
                                    lbl_OutOf_Mark_Sem7.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_OutOfMarks"].ToString();
                                    lbl_Diploma_Percentage_Sem7.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_Percentage"].ToString();
                                }

                                else if (dsDiplomaMarks.Tables[0].Rows[i]["Semester"].ToString() == "8")
                                {
                                    lbl_ObtainedMark_Sem8.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_obtained_Marks"].ToString();
                                    lbl_OutOf_Mark_Sem8.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_OutOfMarks"].ToString();
                                    lbl_Diploma_Percentage_Sem8.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_Percentage"].ToString();
                                }
                            }
                        }

                        #endregion Diploma

                        #region Other

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Other_Course"].ToString()))
                        {
                            lbl_others_Course.Text = ds_jobApply.Tables[0].Rows[0]["Other_Course"].ToString();
                            tr_Other.Visible = true;
                        }
                        else
                        {
                            tr_Other.Visible = false;
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Other_InstituteName"].ToString()))
                        {
                            lbl_others__institute.Text = ds_jobApply.Tables[0].Rows[0]["Other_InstituteName"].ToString();
                            tr_Other.Visible = true;
                        }
                        else
                        {
                            tr_Other.Visible = false;
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Other_YearPassing"].ToString()))
                        {
                            string[] date = ds_jobApply.Tables[0].Rows[0]["Other_YearPassing"].ToString().Split('/');
                            if (date[2].ToString() == "1900")
                            {
                                lbl_others_pass_date.Text = "NA";
                            }
                            else
                            {
                                lbl_others_pass_date.Text = ds_jobApply.Tables[0].Rows[0]["Other_YearPassing"].ToString();
                            }
                        }
                        else
                        {
                            lbl_others_pass_date.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Other_Percentage"].ToString()))
                        {
                            lbl_others_per.Text = ds_jobApply.Tables[0].Rows[0]["Other_Percentage"].ToString();
                        }
                        else
                        {
                            lbl_others_per.Text = "NA";
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Other_Subject"].ToString()))
                        {
                            lbl_others_subject.Text = ds_jobApply.Tables[0].Rows[0]["Other_Subject"].ToString();
                        }
                        else
                        {
                            lbl_others_subject.Text = "NA";
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Other_Grade"].ToString()))
                        {
                            lbl_others_Class.Text = ds_jobApply.Tables[0].Rows[0]["Other_Grade"].ToString();
                        }
                        else
                        {
                            lbl_others_Class.Text = "NA";
                        }

                        #endregion other

                        #region Degree

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Degree_No_Of_Sem"].ToString()))
                        {
                            lbl_Degree_No_Of_Sem.Text = ds_jobApply.Tables[0].Rows[0]["Degree_No_Of_Sem"].ToString();

                            if (ds_jobApply.Tables[0].Rows[0]["Degree_No_Of_Sem"].ToString() == "6")
                            {
                                tr_Degree_Sem7.Visible = false;
                                tr_Degree_Sem8.Visible = false;
                            }
                        }
                        else
                        {
                            tr_degree_sem_count.Visible = false;
                            tr_degree_sem_title.Visible = false;
                            tr_Degree_Sem1.Visible = false;
                            tr_Degree_Sem2.Visible = false;
                            tr_Degree_Sem3.Visible = false;
                            tr_Degree_Sem4.Visible = false;
                            tr_Degree_Sem5.Visible = false;
                            tr_Degree_Sem6.Visible = false;
                            tr_Degree_Sem7.Visible = false;
                            tr_Degree_Sem8.Visible = false;
                            //tbl_Degree.Visible = false;
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Degree_Name"].ToString()))
                        {
                            lbl_Degree_Course_Name.Text = ds_jobApply.Tables[0].Rows[0]["Degree_Name"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Degree_Specialization_Name"].ToString()))
                        {
                            lbl_Specialization_Name.Text = ds_jobApply.Tables[0].Rows[0]["Degree_Specialization_Name"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Degree_InstituteName"].ToString()))
                        {
                            lbl_Degree_InstituteName.Text = ds_jobApply.Tables[0].Rows[0]["Degree_InstituteName"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Degree_YearPassing"].ToString()))
                        {
                           
                            string[] date = ds_jobApply.Tables[0].Rows[0]["Degree_YearPassing"].ToString().Split('/');
                            if (date[2].ToString() == "1900")
                            {
                                lbl_Degree_YearPassing.Text = "NA";
                            }
                            else
                            {
                                lbl_Degree_YearPassing.Text = ds_jobApply.Tables[0].Rows[0]["Degree_YearPassing"].ToString();
                            }
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Degree_Percentage"].ToString()))
                        {
                            lbl_Degree_Percentage.Text = ds_jobApply.Tables[0].Rows[0]["Degree_Percentage"].ToString();
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Degree_Grade"].ToString()))
                        {
                            lbl_Degree_Class.Text = ds_jobApply.Tables[0].Rows[0]["Degree_Grade"].ToString();
                        }
                        else
                        {
                            lbl_Degree_Class.Text = "NA";
                        }

                        DataSet dsDegreeMarks = obj_JobUser.Get_User_DegreeMarks_NE(Session["reg_id"].ToString());

                        if (dsDegreeMarks.Tables[0].Rows.Count > 0)
                        {
                            for (int i = 0; i < dsDegreeMarks.Tables[0].Rows.Count; i++)
                            {
                                if (dsDegreeMarks.Tables[0].Rows[i]["Semester"].ToString() == "1")
                                {
                                    lbl_Degree_obtained_Marks_Sem1.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_obtained_Marks"].ToString();
                                    lbl_Degree_OutOfMarks_Sem1.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_OutOfMarks"].ToString();
                                    lbl_Degree_Percentage_Sem1.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_Percentage"].ToString();
                                }
                                else if (dsDegreeMarks.Tables[0].Rows[i]["Semester"].ToString() == "2")
                                {
                                    lbl_Degree_obtained_Marks_Sem2.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_obtained_Marks"].ToString();
                                    lbl_Degree_OutOfMarks_Sem2.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_OutOfMarks"].ToString();
                                    lbl_Degree_Percentage_Sem2.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_Percentage"].ToString();
                                }
                                else if (dsDegreeMarks.Tables[0].Rows[i]["Semester"].ToString() == "3")
                                {
                                    lbl_Degree_obtained_Marks_Sem3.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_obtained_Marks"].ToString();
                                    lbl_Degree_OutOfMarks_Sem3.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_OutOfMarks"].ToString();
                                    lbl_Degree_Percentage_Sem3.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_Percentage"].ToString();
                                }
                                else if (dsDegreeMarks.Tables[0].Rows[i]["Semester"].ToString() == "4")
                                {
                                    lbl_Degree_obtained_Marks_Sem4.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_obtained_Marks"].ToString();
                                    lbl_Degree_OutOfMarks_Sem4.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_OutOfMarks"].ToString();
                                    lbl_Degree_Percentage_Sem4.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_Percentage"].ToString();
                                }
                                else if (dsDegreeMarks.Tables[0].Rows[i]["Semester"].ToString() == "5")
                                {
                                    lbl_Degree_obtained_Marks_Sem5.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_obtained_Marks"].ToString();
                                    lbl_Degree_OutOfMarks_Sem5.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_OutOfMarks"].ToString();
                                    lbl_Degree_Percentage_Sem5.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_Percentage"].ToString();
                                }
                                else if (dsDegreeMarks.Tables[0].Rows[i]["Semester"].ToString() == "6")
                                {
                                    lbl_Degree_obtained_Marks_Sem6.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_obtained_Marks"].ToString();
                                    lbl_Degree_OutOfMarks_Sem6.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_OutOfMarks"].ToString();
                                    lbl_Degree_Percentage_Sem6.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_Percentage"].ToString();
                                }
                                else if (dsDegreeMarks.Tables[0].Rows[i]["Semester"].ToString() == "7")
                                {
                                    lbl_Degree_obtained_Marks_Sem7.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_obtained_Marks"].ToString();
                                    lbl_Degree_OutOfMarks_Sem7.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_OutOfMarks"].ToString();
                                    lbl_Degree_Percentage_Sem7.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_Percentage"].ToString();
                                }
                                else if (dsDegreeMarks.Tables[0].Rows[i]["Semester"].ToString() == "8")
                                {
                                    lbl_Degree_obtained_Marks_Sem8.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_obtained_Marks"].ToString();
                                    lbl_Degree_OutOfMarks_Sem8.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_OutOfMarks"].ToString();
                                    lbl_Degree_Percentage_Sem8.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_Percentage"].ToString();
                                }
                            }
                        }

                        #endregion

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Other_academic_info"].ToString()))
                        {
                            lbl_edu_qua_other.Text = ds_jobApply.Tables[0].Rows[0]["Other_academic_info"].ToString();
                            trAcademic_OtherInfo.Visible = true;
                        }
                        else
                        {
                            trAcademic_OtherInfo.Visible = false;
                        }

                        #region Bank Detail
                        DataSet ds_ProcessingFees = obj_JobUser.Get_ProcessingFeesDetails(Session["reg_id"].ToString(), objdal.Decode(Request.QueryString["id"]));

                        if (ds_ProcessingFees.Tables[0].Rows.Count > 0)
                        {
                            if (!string.IsNullOrEmpty(ds_ProcessingFees.Tables[0].Rows[0]["BankBranch"].ToString()))
                            {
                                lbl_branch_name.Text = ds_ProcessingFees.Tables[0].Rows[0]["BankBranch"].ToString();
                            }
                            else
                            {
                                bank.Visible = false;
                            }
                            if (!string.IsNullOrEmpty(ds_ProcessingFees.Tables[0].Rows[0]["BankCode"].ToString()))
                            {
                                lbl_bank_code.Text = ds_ProcessingFees.Tables[0].Rows[0]["BankCode"].ToString();
                            }
                            else
                            {
                                bank.Visible = false;
                            }
                            if (!string.IsNullOrEmpty(ds_ProcessingFees.Tables[0].Rows[0]["DateOfRemitance"].ToString()))
                            {
                                lbl_DateOfRemitance.Visible = true;
                                lbl_DateOfRemitance.Text = ds_ProcessingFees.Tables[0].Rows[0]["DateOfRemitance"].ToString();
                            }
                            else
                            {
                                bank.Visible = false;
                            }
                            if (!string.IsNullOrEmpty(ds_ProcessingFees.Tables[0].Rows[0]["Transaction_Amount"].ToString()))
                            {
                                lbl_transaction_amount.Text = ds_ProcessingFees.Tables[0].Rows[0]["Transaction_Amount"].ToString();
                            }
                            else
                            {
                                bank.Visible = false;
                            }
                            if (!string.IsNullOrEmpty(ds_ProcessingFees.Tables[0].Rows[0]["Journal_number"].ToString()))
                            {
                                lbl_Journal_number.Text = ds_ProcessingFees.Tables[0].Rows[0]["Journal_number"].ToString();
                            }
                            else
                            {
                                bank.Visible = false;
                            }
                        }
                        else
                        {
                            bank.Visible = false;
                            lbl_branch_name.Text = "NA";
                            lbl_bank_code.Text = "NA";
                            lbl_DateOfRemitance.Text = "NA";
                            lbl_transaction_amount.Text = "NA";
                            lbl_Journal_number.Text = "NA";
                        }
                        //
                        #endregion

                        #region Bind Parants Info
                        //added

                        if (ds_jobApply.Tables[0].Rows[0]["IsEmployee"].ToString() != "Y")
                        {
                            lbl_Parent.Visible = true;
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Father_FirstName"].ToString()))
                        {
                            divFatherInfo.Visible = true;
                            string FatherSalutation = ds_jobApply.Tables[0].Rows[0]["FatherSalutation"].ToString();
                            string Father_FirstName = ds_jobApply.Tables[0].Rows[0]["Father_FirstName"].ToString();
                            string Father_MiddleName = ds_jobApply.Tables[0].Rows[0]["Father_MiddleName"].ToString();
                            string Father_LastName = ds_jobApply.Tables[0].Rows[0]["Father_LastName"].ToString();
                            lblFatherFullName.Text = FatherSalutation + " " + Father_FirstName + " " + Father_MiddleName + " " + Father_LastName;
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Father_DepartmentName"].ToString()))
                        {
                            lblFDepartment.Text = ds_jobApply.Tables[0].Rows[0]["Father_DepartmentName"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Father_EmployeeNo"].ToString()))
                        {
                            lblFEmployeeNo.Text = ds_jobApply.Tables[0].Rows[0]["Father_EmployeeNo"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Father_Designation"].ToString()))
                        {
                            lblFDesignation.Text = ds_jobApply.Tables[0].Rows[0]["Father_Designation"].ToString();
                        }


                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Mother_FirstName"].ToString()))
                        {
                            divMotherInfo.Visible = true;
                            string MotherSalutation = ds_jobApply.Tables[0].Rows[0]["MotherSalutation"].ToString();
                            string Mother_FirstName = ds_jobApply.Tables[0].Rows[0]["Mother_FirstName"].ToString();
                            string Mother_MiddleName = ds_jobApply.Tables[0].Rows[0]["Mother_MiddleName"].ToString();
                            string Mother_LastName = ds_jobApply.Tables[0].Rows[0]["Mother_LastName"].ToString();
                            lblMotherFullName.Text = MotherSalutation + " " + Mother_FirstName + " " + Mother_MiddleName + " " + Mother_LastName;
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Mother_DepartmentName"].ToString()))
                        {
                            lblMDepartment.Text = ds_jobApply.Tables[0].Rows[0]["Mother_DepartmentName"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Mother_EmployeeNo"].ToString()))
                        {
                            lblMEmployeeNo.Text = ds_jobApply.Tables[0].Rows[0]["Mother_EmployeeNo"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Mother_Designation"].ToString()))
                        {
                            lblMDesignation.Text = ds_jobApply.Tables[0].Rows[0]["Mother_Designation"].ToString();
                        }

                        #endregion

                    }

                    #endregion Bind data by_reg id and job_id

                    #region Bind Work Experince data

                    DataSet ds_WorkExperinceData = obj_JobUser.GetNE_User_Work_ExperienceData_by_Regid(Session["reg_id"].ToString());
                    if (ds_WorkExperinceData.Tables[0].Rows.Count > 0)
                    {
                        lbltotalExperinece.Text = ds_WorkExperinceData.Tables[0].Rows[0]["Total_Duration"].ToString();
                        GvExperienceDetails.DataSource = ds_WorkExperinceData;
                        GvExperienceDetails.DataBind();

                        //trWorkExp.Visible = true;
                        //trTotalWorkExp.Visible = true;
                    }
                    else
                    {
                        //trWorkExp.Visible = false;
                        //trTotalWorkExp.Visible = false;
                    }



                    #endregion

                    BindMDLEmployee();
                }

            }
            else
            {
                //Response.Redirect("job_application.aspx", false);
            }
            #endregion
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
    protected void btn_edit_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("job_application_NE.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + Request.QueryString["id"], false);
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
            if (Request.QueryString["id"] != null)
            {
                Response.Redirect("job_declaration.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + Request.QueryString["id"], false);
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
    public string Category_relaxationUser()
    {
        string FeesAmount = "N";
        try
        {
            DataSet ds = obj_JobUser.GetjobpostdatabyId(objdal.Decode(Request.QueryString["id"]));
            DataSet ds_User = obj_JobUser.GetUserInfo_byRegId(Session["reg_id"].ToString());
            string[] get_post_id;
            get_post_id = (ds.Tables[0].Rows[0]["post_only_for"].ToString()).Split(',');


            #region MDL Empolyee

            if (ds_User.Tables[0].Rows[0]["Is_MDL_Employee"].ToString() == "Y")
            {
                if (ds_User.Tables[0].Rows[0]["Category"].ToString() == "General" || ds_User.Tables[0].Rows[0]["Category"].ToString() == "OBC" || ds_User.Tables[0].Rows[0]["Category"].ToString() == "SC" || ds_User.Tables[0].Rows[0]["Category"].ToString() == "ST")
                {

                    for (int i = 0; i < get_post_id.Length; i++)
                    {
                        if (get_post_id[i] == "mdl")
                        {
                            if (ds.Tables[0].Rows[0]["Mdl_fees"].ToString() == null || ds.Tables[0].Rows[0]["Mdl_fees"].ToString() == "" || ds.Tables[0].Rows[0]["Mdl_fees"].ToString() == "0")
                            {
                                FeesAmount = "N";
                            }
                            else
                            {
                                FeesAmount = ds.Tables[0].Rows[0]["Mdl_fees"].ToString();
                            }
                        }
                    }
                }
            }
            #endregion
            #region general
            if (ds_User.Tables[0].Rows[0]["Category"].ToString() == "General")
            {
                for (int i = 0; i < get_post_id.Length; i++)
                {
                    if (get_post_id[i] == "general")
                    {
                        if (ds.Tables[0].Rows[0]["General_fees"].ToString() == null || ds.Tables[0].Rows[0]["General_fees"].ToString() == "" || ds.Tables[0].Rows[0]["General_fees"].ToString() == "0")
                        {
                            FeesAmount = "N";
                        }
                        else
                        {
                            if (ds_User.Tables[0].Rows[0]["Person_With_Disability"].ToString() == "Y" && (ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "HH" || ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "OH" || ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "VH"))
                            {
                                FeesAmount = "N";
                            }
                            else
                            {
                                FeesAmount = ds.Tables[0].Rows[0]["General_fees"].ToString();
                            }
                        }
                    }
                }
            }
            #endregion

            #region OBC
            if (ds_User.Tables[0].Rows[0]["Category"].ToString() == "OBC")
            {
                for (int i = 0; i < get_post_id.Length; i++)
                {
                    if (get_post_id[i] == "obc")
                    {
                        if (ds.Tables[0].Rows[0]["Obc_fees"].ToString() == null || ds.Tables[0].Rows[0]["Obc_fees"].ToString() == "" || ds.Tables[0].Rows[0]["Obc_fees"].ToString() == "0")
                        {
                            FeesAmount = "N";
                        }
                        else
                        {
                            if (ds_User.Tables[0].Rows[0]["Person_With_Disability"].ToString() == "Y" && (ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "HH" || ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "OH" || ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "VH"))
                            {
                                FeesAmount = "N";
                            }
                            else
                            {
                                FeesAmount = ds.Tables[0].Rows[0]["Obc_fees"].ToString();
                            }
                        }
                    }

                }
            }
            #endregion

            #region SC
            if (ds_User.Tables[0].Rows[0]["Category"].ToString() == "SC")
            {
                for (int i = 0; i < get_post_id.Length; i++)
                {
                    if (get_post_id[i] == "sc")
                    {
                        if (ds.Tables[0].Rows[0]["Sc_fees"].ToString() == null || ds.Tables[0].Rows[0]["Sc_fees"].ToString() == "" || ds.Tables[0].Rows[0]["Sc_fees"].ToString() == "0")
                        {
                            FeesAmount = "N";
                        }
                        else
                        {
                            FeesAmount = ds.Tables[0].Rows[0]["Sc_fees"].ToString();
                        }
                    }

                }
            }
            #endregion

            #region ST
            if (ds_User.Tables[0].Rows[0]["Category"].ToString() == "ST")
            {
                for (int i = 0; i < get_post_id.Length; i++)
                {
                    if (get_post_id[i] == "st")
                    {
                        if (ds.Tables[0].Rows[0]["St_fees"].ToString() == null || ds.Tables[0].Rows[0]["St_fees"].ToString() == "" || ds.Tables[0].Rows[0]["St_fees"].ToString() == "0")
                        {
                            FeesAmount = "N";
                        }
                        else
                        {
                            FeesAmount = ds.Tables[0].Rows[0]["St_fees"].ToString();
                        }
                    }

                }
            }
            #endregion

            #region Exserviceman

            if (ds_User.Tables[0].Rows[0]["ex_Servicemen"].ToString() == "Y")
            {
                if (ds_User.Tables[0].Rows[0]["Category"].ToString() == "General" || ds_User.Tables[0].Rows[0]["Category"].ToString() == "OBC" || ds_User.Tables[0].Rows[0]["Category"].ToString() == "SC" || ds_User.Tables[0].Rows[0]["Category"].ToString() == "ST")
                {

                    for (int i = 0; i < get_post_id.Length; i++)
                    {
                        if (get_post_id[i] == "Ex-serviceman")
                        {
                            if (ds.Tables[0].Rows[0]["Ex_serviceman_fees"].ToString() == null || ds.Tables[0].Rows[0]["Ex_serviceman_fees"].ToString() == "" || ds.Tables[0].Rows[0]["Ex_serviceman_fees"].ToString() == "0")
                            {
                                FeesAmount = "N";
                            }
                            else
                            {
                                FeesAmount = ds.Tables[0].Rows[0]["Ex_serviceman_fees"].ToString();
                            }
                        }
                    }
                }
            }

            #endregion

           
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return FeesAmount;
    }


    private void BindMDLEmployee()
    {
        try
        {

            DataSet ds = obj_JobUser.GetMDL_EmployeeData(Session["reg_id"].ToString());
            if (ds.Tables[0].Rows.Count > 0)
            {
                lbltotalExperineceMDL.Text = ds.Tables[0].Rows[0]["Total_Duration"].ToString();
                Gv_MdlEmployee.DataSource = ds.Tables[0];
                Gv_MdlEmployee.DataBind();

            }
            for (int i = 0; i < Gv_MdlEmployee.Rows.Count; i++ )
            {
                if (ds.Tables[0].Rows[i]["Post_Held"].ToString() == "Other")
                {
                    Label txt_Post_Held_other = (Label)Gv_MdlEmployee.Rows[i].FindControl("txt_Post_Held_other");
                    txt_Post_Held_other.Visible = true;
                }
                else
                {
                    Label txt_Post_Held_other = (Label)Gv_MdlEmployee.Rows[i].FindControl("txt_Post_Held_other");
                    txt_Post_Held_other.Visible = false;
                }
                
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }


    }

}