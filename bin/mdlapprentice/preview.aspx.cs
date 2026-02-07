using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Com.MDL.Services;
using System.IO;
using ServiceProvider;
using System.Web.UI.HtmlControls;
using System.Linq;

public partial class preview : ApprenticePortalUserSession
{
    #region Object Initialization

    DataTable dt;
    jobportal objdal = new jobportal();
    DataTable ds = new DataTable();
    IJob_User obj_JobUser = new Job_User();
    IApp_User objApp = new App_User();
    string photo = "";
    string sign = "";

    #endregion

    #region Page Load and Bind Data

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {

            if (Session["Login_id"] != null && Request.QueryString["id"] != null && Request.QueryString["reg_id"] != null)
            {

            }
            else
            {
                Response.Redirect("logout.aspx", false);
                return;
            }
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                {
                    object[] insertdata = new object[5];
                    insertdata[0] = objdal.Decode(Request.QueryString["reg_id"].ToString());
                    insertdata[1] = objdal.Decode(Request.QueryString["id"]);
                    BindTrades();
                    #region Bind data by_reg id and job_id

                    DataSet ds_jobApply = objApp.App_GetUserData_by_Regid_AND_JobId(insertdata);
                    if (ds_jobApply.Tables[0].Rows.Count > 0)
                    {
                        LoadData();
                        LoadParentInfp();
                        //bindUserDocuments();
                        bindDocumentUser();
                        if (ds_jobApply.Tables[0].Rows[0]["IsCompleted"].ToString() == "C" || ds_jobApply.Tables[0].Rows[0]["IsCompleted"].ToString() == "P")
                        {
                            watermark.Visible = false;
                            EditAndSubmitpreview.Visible = false;
                            btn_edit.Visible = false;
                            btn_submit.Visible = false;
                            if (ds_jobApply.Tables[0].Rows[0]["IsCompleted"].ToString() == "P")
                            {
                                watermark.Visible = true;
                                btnDownloadpdf.Visible = false;
                                divclose.Visible = false;
                            }
                        }
                        else
                        {
                            watermark.Visible = true;
                            btnDownloadpdf.Visible = false;
                            divclose.Visible = false;
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Exam_Fee"].ToString()))
                        {
                            lbl_ExamFee.Text = ds_jobApply.Tables[0].Rows[0]["Exam_Fee"].ToString();
                        }
                        else
                        {
                            bank.Visible = false;
                        }

                        string IsAFC = ds_jobApply.Tables[0].Rows[0]["IsAFC"].ToString();
                        if (IsAFC == "Y")
                        {
                            tr_AFC.Visible = true;
                            tr_AFCCert.Visible = true;
                            lbl_AFC.Text = "Yes";
                            a_AFC.HRef = "~/MDLApprentice/writereaddata/Documents/" + ds_jobApply.Tables[0].Rows[0]["AFCCert"].ToString();
                        }

                        string Isexservice = ds_jobApply.Tables[0].Rows[0]["ex_Servicemen"].ToString();
                        if (Isexservice == "Y")
                        {
                            tr_exservice.Visible = true;
                            tr_ex_Servicemen_status.Visible = true;
                            lbl_ex_Servicemen_Status.Text = "Yes";
                            a_exservice.HRef = "~/MDLApprentice/writereaddata/Documents/" + ds_jobApply.Tables[0].Rows[0]["ex_Servicemen_Certificate"].ToString();
                        }                        

                        #region Personal data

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
                        if (ds_jobApply.Tables[0].Rows[0]["GroupId"].ToString() == "4")
                        {
                            tr_NATS.Visible = true;
                            if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["NATS_Portal_Enrollment_id"].ToString()))
                            {
                                lbl_enrollment.Text = ds_jobApply.Tables[0].Rows[0]["NATS_Portal_Enrollment_id"].ToString();
                            }
                            else
                            {
                                lbl_enrollment.Text = "NA";
                            }
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Job_reg_No"].ToString()))
                        {
                            lblJobRegistrationNumber.Text = ds_jobApply.Tables[0].Rows[0]["Job_reg_No"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["photo_name"].ToString()))
                        {
                            photo = ds_jobApply.Tables[0].Rows[0]["photo_name"].ToString();
                            string photo_name = Server.MapPath("~/MDLApprentice/writereaddata/Photo/" + ds_jobApply.Tables[0].Rows[0]["photo_name"].ToString());
                            if (File.Exists(photo_name))
                            {
                                img_photo.Src = "~/MDLApprentice/writereaddata/Photo/" + ds_jobApply.Tables[0].Rows[0]["photo_name"].ToString();
                            }
                            else
                            {
                                img_photo.Src = "~/MDLApprentice/writereaddata/Photo/no_photo_icon_big.gif";
                            }
                        }
                        else
                        {
                            img_photo.Src = "~/MDLApprentice/writereaddata/Photo/no_photo_icon_big.gif";
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["signature_name"].ToString()))
                        {
                            sign = ds_jobApply.Tables[0].Rows[0]["signature_name"].ToString();
                            string signature_name = Server.MapPath("~/MDLApprentice/writereaddata/signature/" + ds_jobApply.Tables[0].Rows[0]["signature_name"].ToString());
                            if (File.Exists(signature_name))
                            {
                                img_sign.Src = "~/MDLApprentice/writereaddata/signature/" + ds_jobApply.Tables[0].Rows[0]["signature_name"].ToString();

                            }
                            else
                            {
                                img_sign.Src = "~/MDLApprentice/writereaddata/signature/no_photo_icon_big.gif";
                            }
                        }
                        else
                        {
                            img_sign.Src = "~/MDLApprentice/writereaddata/signature/no_photo_icon_big.gif";

                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["first_name"].ToString()))
                        {
                            string middle_name = "";
                            string last_name = "";
                            if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["middle_name"].ToString()))
                            {
                                middle_name = ds_jobApply.Tables[0].Rows[0]["middle_name"].ToString().Trim();
                            }
                            if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["last_name"].ToString()))
                            {
                                last_name = ds_jobApply.Tables[0].Rows[0]["last_name"].ToString().Trim();
                            }

                            lbl_Name.Text = ds_jobApply.Tables[0].Rows[0]["salutation"].ToString() + " " + ds_jobApply.Tables[0].Rows[0]["first_name"].ToString() + " " + middle_name + " " + last_name;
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
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Age_As_On"].ToString()))
                        {
                            lbl_ageOn.Text = ds_jobApply.Tables[0].Rows[0]["Age_As_On"].ToString();
                        }
                        else
                        {
                            div_lblAge.Visible = false;
                            lbl_ageOn.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Religion"].ToString()))
                        {
                            lbl_religion.Text = ds_jobApply.Tables[0].Rows[0]["Religion"].ToString();
                        }
                        else
                        {
                            lbl_religion.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Birth_Certificate"].ToString()))
                        {
                            a_BirthCert.HRef = "~/MDLApprentice/writereaddata/Documents/" + ds_jobApply.Tables[0].Rows[0]["Birth_Certificate"].ToString();
                        }
                        else
                        {
                            a_BirthCert.InnerText = "Not Available";
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Category"].ToString()))
                        {
                            if (ds_jobApply.Tables[0].Rows[0]["Category"].ToString().Trim() != "General")
                            {
                                tr_CasteCert.Visible = true;
                                if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Caste_Certificate"].ToString()))
                                {
                                    a_CasteCert.HRef = "~/MDLApprentice/writereaddata/Documents/" + ds_jobApply.Tables[0].Rows[0]["Caste_Certificate"].ToString();
                                }
                                else
                                {
                                    a_CasteCert.InnerText = "Not Available";
                                }
                            }
                            else
                            {
                                tr_Relevant.Visible = false;
                            }
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Category"].ToString()))
                        {
                            lbl_category.Text = ds_jobApply.Tables[0].Rows[0]["Category"].ToString();
                            if (ds_jobApply.Tables[0].Rows[0]["Category"].ToString() == "OBC(NCL)")
                            {
                                tr_NonCreamyCert.Visible = true;
                                if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["NonCreamyLayerCert"].ToString()))
                                {
                                    a_NonCreamyLayerCert.HRef = "~/MDLApprentice/writereaddata/Documents/" + ds_jobApply.Tables[0].Rows[0]["NonCreamyLayerCert"].ToString();
                                }
                                else
                                {
                                    a_NonCreamyLayerCert.InnerText = "Not Available";
                                }
                            }
                        }
                        else
                        {
                            lbl_category.Text = "NA";
                        }

                        if (ds_jobApply.Tables[0].Rows[0]["Person_With_Disability"].ToString() == "Y")
                        {
                            tr_physicalDisabilityType.Visible = true;
                            tr_percentageDisability.Visible = true;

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
                        }
                        else
                        {
                            lbl_IsPerson_With_Disability.Text = "NA";
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Age_relaxation_sought1"].ToString()))
                        {
                            lbl_age_rex_sought.Text = ds_jobApply.Tables[0].Rows[0]["Age_relaxation_sought1"].ToString();
                        }
                        else
                        {
                            lbl_age_rex_sought.Text = "NA";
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
                            tdAltEmail.Visible = false;
                            tdAltEmailText.Visible = false;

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

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["GATE_Reg_No"].ToString()))
                        {
                            tr_get_regi_no.Visible = true;
                            lbl_Gate_reg_no.Text = ds_jobApply.Tables[0].Rows[0]["GATE_Reg_No"].ToString();
                        }
                        else
                        {
                            lbl_Gate_reg_no.Text = "NA";
                        }

                        if (string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["test_center_ids"].ToString()) || ds_jobApply.Tables[0].Rows[0]["test_center_ids"].ToString() == "0")
                        {
                            td_test_text.Visible = false;
                            td_test_center.Visible = false;
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["TestCenter_Name"].ToString()))
                        {
                            lbl_TestCenter.Text = ds_jobApply.Tables[0].Rows[0]["TestCenter_Name"].ToString();
                        }
                        else
                        {
                            lbl_TestCenter.Text = "NA";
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

                        #endregion

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["AdditionalDocument1_File"].ToString()))
                        {
                            lblAdditionalDocument1.Text = ds_jobApply.Tables[0].Rows[0]["AdditionalDocument1_File"].ToString();
                            a_AdditionalDocument1.HRef = "~/MDLApprentice/writereaddata/Documents/" + ds_jobApply.Tables[0].Rows[0]["AdditionalDocument1_File"].ToString();
                            trExtraDocumentTitle.Visible = true;
                            trExtraDocument.Visible = true;

                            trdoc1.Visible = true;
                            if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["AdditionalDocument1_Name"].ToString()))
                            {
                                lbl_AdditionalDocument1_Name.Text = ds_jobApply.Tables[0].Rows[0]["AdditionalDocument1_Name"].ToString();
                            }
                            else
                            {
                                lbl_AdditionalDocument1_Name.Text = "Document 1";
                            }
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["AdditionalDocument2_File"].ToString()))
                        {
                            lblAdditionalDocument2.Text = ds_jobApply.Tables[0].Rows[0]["AdditionalDocument2_File"].ToString();
                            a_AdditionalDocument2.HRef = "~/MDLApprentice/writereaddata/Documents/" + ds_jobApply.Tables[0].Rows[0]["AdditionalDocument2_File"].ToString();
                            trExtraDocumentTitle.Visible = true;
                            trExtraDocument.Visible = true;
                            trdoc2.Visible = true;
                            if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["AdditionalDocument2_Name"].ToString()))
                            {
                                lbl_AdditionalDocument2_Name.Text = ds_jobApply.Tables[0].Rows[0]["AdditionalDocument2_Name"].ToString();
                            }
                            else
                            {
                                lbl_AdditionalDocument2_Name.Text = "Document 2";
                            }
                        }
                        //
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Relevant_Certificate"].ToString()))
                        {
                            lbl_Relevant.Text = ds_jobApply.Tables[0].Rows[0]["Relevant_Certificate"].ToString();
                            a_Relevant.HRef = "~/MDLApprentice/writereaddata/Documents/" + ds_jobApply.Tables[0].Rows[0]["Relevant_Certificate"].ToString();
                        }
                        if (ds_jobApply.Tables[0].Rows[0]["Person_With_Disability"].ToString() == "Y")
                        {
                            tr_PWD.Visible = true;
                            if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Pwd_Certificate"].ToString()))
                            {
                                lbl_PWD_Certificate.Text = ds_jobApply.Tables[0].Rows[0]["Pwd_Certificate"].ToString();
                                a_PWD_Certificate.HRef = "~/MDLApprentice/writereaddata/Documents/" + ds_jobApply.Tables[0].Rows[0]["Pwd_Certificate"].ToString();
                            }
                            else
                            {
                                lbl_PWD_Certificate.Text = "Docuemnt Not Available";
                                a_PWD_Certificate.Visible = false;
                                lbl_PWD_Certificate.Visible = true;

                            }
                        }
                        else
                        {
                            tr_PWD.Visible = false;
                        }

                    }
                    #endregion
                    BindEducationalStructure();
                    BindPayementDetail();


                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void LoadData()
    {
        try
        {
            DataSet dsEdu_WorkExp = objApp.App_GET_EduacationalData(objdal.Decode(Request.QueryString["reg_id"].ToString()));

            #region Bind Educational Details

            if (dsEdu_WorkExp.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Institute"].ToString()))
                {
                    txtVIII_Institute.Text = dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Institute"].ToString();
                }
                else
                {
                    tr_VIII.Visible = false;
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Admission"].ToString()))
                {
                    txtVIII_Admission.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Admission"].ToString()).ToString("dd/MM/yyyy");
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Passing"].ToString()))
                {
                    txtVIII_Passing.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Passing"].ToString()).ToString("dd/MM/yyyy");
                }

                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_TradeName"].ToString()))
                {
                    ddlVIII_Trade.Text = dsEdu_WorkExp.Tables[0].Rows[0]["VIII_TradeName"].ToString();
                }

                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Marks"].ToString()))
                {
                    txtVIII_Marks.Text = dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Marks"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_TypeCourse"].ToString()))
                {
                    ddlVIII_Mode.Text = dsEdu_WorkExp.Tables[0].Rows[0]["VIII_TypeCourse"].ToString();
                }

                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Class"].ToString()))
                {
                    ddlVIII_graduationGrade.Text = dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Class"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_PassedAttempt"].ToString()))
                {
                    ddlVIII_PassedAttempt.Text = dsEdu_WorkExp.Tables[0].Rows[0]["VIII_PassedAttempt"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Institute"].ToString()))
                {
                    txtSSC_Institute.Text = dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Institute"].ToString();
                }
                else
                {
                    tr_SSC.Visible = false;
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Admission"].ToString()))
                {
                    txtSSC_Admission.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Admission"].ToString()).ToString("dd/MM/yyyy");
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Passing"].ToString()))
                {
                    txtSSC_Passing.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Passing"].ToString()).ToString("dd/MM/yyyy");
                }

                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_TradeName"].ToString()))
                {
                    ddlSSC_Trade.Text = dsEdu_WorkExp.Tables[0].Rows[0]["SSC_TradeName"].ToString();
                }
                //new code for percentage
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_MarksObtained"].ToString()))
                {
                    txtSSC_obtainedMarks.Text = dsEdu_WorkExp.Tables[0].Rows[0]["SSC_MarksObtained"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_MarksTotal"].ToString()))
                {
                    txtSSC_TotalMarks.Text = dsEdu_WorkExp.Tables[0].Rows[0]["SSC_MarksTotal"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Marks"].ToString()))
                {
                    txtSSC_Marks.Text = dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Marks"].ToString();
                }
                
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_TypeCourse"].ToString()))
                {
                    ddlSSC_Mode.Text = dsEdu_WorkExp.Tables[0].Rows[0]["SSC_TypeCourse"].ToString();
                }

                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Class"].ToString()))
                {
                    ddlSSC_graduationGrade.Text = dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Class"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_PassedAttempt"].ToString()))
                {
                    ddlSSC_PassedAttempt.Text = dsEdu_WorkExp.Tables[0].Rows[0]["SSC_PassedAttempt"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Subject"].ToString()))
                {
                    txtSSC_Subject.Text = dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Subject"].ToString();
                }
                //New code for HSC 
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Institute"].ToString()))
                {
                    tr_HSC.Visible = true;
                    txtHSC_Institute.Text = dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Institute"].ToString();
                }
                else
                {
                    tr_HSC.Visible = false;
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Admission"].ToString()) && !dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Admission"].ToString().Contains("1900"))
                {
                    txtHSC_Admission.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Admission"].ToString()).ToString("dd/MM/yyyy");
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Passing"].ToString()) && !dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Passing"].ToString().Contains("1900"))
                {
                    txtHSC_Passing.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Passing"].ToString()).ToString("dd/MM/yyyy");
                }

                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Trade"].ToString()))
                {
                        ddlHSC_Trade.Text=dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Trade"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Marks"].ToString()))
                {
                    txtHSC_Marks.Text = dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Marks"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_TypeCourse"].ToString()))
                {
                    ddlHSC_Mode.Text = dsEdu_WorkExp.Tables[0].Rows[0]["HSC_TypeCourse"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Class"].ToString()))
                {
                    ddlHSC_graduationGrade.Text = dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Class"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_PassedAttempt"].ToString()))
                {
                    ddlHSC_PassedAttempt.Text = dsEdu_WorkExp.Tables[0].Rows[0]["HSC_PassedAttempt"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Subject"].ToString()))
                {
                    txtHSC_Subject.Text = dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Subject"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Institute"].ToString()))
                {
                    txtITI_Institute.Text = dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Institute"].ToString();
                }
                else
                {
                    tr_ITI.Visible = false;
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Admission"].ToString()))
                {
                    txtITI_Admission.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Admission"].ToString()).ToString("dd/MM/yyyy");
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Passing"].ToString()))
                {
                    txtITI_Passing.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Passing"].ToString()).ToString("dd/MM/yyyy");
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_TradeName"].ToString()))
                {
                    ddlITI_Trade.Text = dsEdu_WorkExp.Tables[0].Rows[0]["ITI_TradeName"].ToString();
                }
                //new code for percentage
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_MarksObtained"].ToString()))
                {
                    txtITI_obtainedMarks.Text = dsEdu_WorkExp.Tables[0].Rows[0]["ITI_MarksObtained"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_MarksTotal"].ToString()))
                {
                    txtITI_TotalMarks.Text = dsEdu_WorkExp.Tables[0].Rows[0]["ITI_MarksTotal"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Marks"].ToString()))
                {
                    txtITI_Marks.Text = dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Marks"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_TypeCourse"].ToString()))
                {
                    ddlITI_Mode.Text = dsEdu_WorkExp.Tables[0].Rows[0]["ITI_TypeCourse"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Class"].ToString()))
                {
                    ddlITI_graduationGrade.Text = dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Class"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_PassedAttempt"].ToString()))
                {
                    ddlITI_PassedAttempt.Text = dsEdu_WorkExp.Tables[0].Rows[0]["ITI_PassedAttempt"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Subject"].ToString()))
                {
                    txt_ITISubject.Text = dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Subject"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_IsExperience"].ToString()))
                {
                    ddlITI_Experience.Text = dsEdu_WorkExp.Tables[0].Rows[0]["ITI_IsExperience"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_ExperienceYrs"].ToString()))
                {
                    txtITI_ExperienceYears.Text = dsEdu_WorkExp.Tables[0].Rows[0]["ITI_ExperienceYrs"].ToString();
                }
                if ((dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_EducationId"].ToString() == "4") || (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Institute"].ToString())))
                {
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Name"].ToString()))
                    {
                        ddl_graduation.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Name"].ToString();
                    }
                    else
                    {
                        ddl_graduation.Text = "Graduation";
                    }
                }
                else
                {
                    tr_Graduation.Visible = false;
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Institute"].ToString()))
                {
                    txtgraduation_Institute.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Institute"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Admission"].ToString()))
                {
                    txtgraduation_Admission.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Admission"].ToString()).ToString("dd/MM/yyyy");
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Passing"].ToString()))
                {
                    txtgraduation_Passing.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Passing"].ToString()).ToString("dd/MM/yyyy");
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_TradeName"].ToString()))
                {
                    ddlGraduation_Trade.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_TradeName"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Marks"].ToString()))
                {
                    txtgraduation_Marks.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Marks"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_TypeCourse"].ToString()))
                {
                    ddlgraduation_Mode.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_TypeCourse"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Class"].ToString()))
                {
                    ddlgraduation_Grade.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Class"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_PassedAttempt"].ToString()))
                {
                    ddlGraduation_PassedAttempt.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_PassedAttempt"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Subject"].ToString()))
                {
                    txt_gradSubject.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Subject"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_IsExperience"].ToString()))
                {
                    ddlGraduation_Experience.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_IsExperience"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_ExperienceYrs"].ToString()))
                {
                    txtGraduation_ExpYears.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_ExperienceYrs"].ToString();
                }
                if ((dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_EducationId"].ToString() == "5") || (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Institute"].ToString())))
                {
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Name"].ToString()))
                    {
                        ddl_graduation.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Name"].ToString();
                    }
                    else
                    {
                        ddl_graduation.Text = "Diploma";
                    }
                    tr_Diploma.Visible = true;
                }
                else
                {
                    tr_Diploma.Visible = false;
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Institute"].ToString()))
                {
                    txtDiploma_Institute.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Institute"].ToString();                    
                } 
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Admission"].ToString()))
                {
                    txtDiploma_Admission.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Admission"].ToString()).ToString("dd/MM/yyyy");
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Passing"].ToString()))
                {
                    txtDiploma_Passing.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Passing"].ToString()).ToString("dd/MM/yyyy");
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_TradeName"].ToString()))
                {
                    ddlDiploma_Trade.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_TradeName"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Marks"].ToString()))
                {
                    txtDiploma_Marks.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Marks"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_TypeCourse"].ToString()))
                {
                    ddlDiploma_Mode.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_TypeCourse"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Class"].ToString()))
                {
                    ddlDiploma_Grade.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Class"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_PassedAttempt"].ToString()))
                {
                    ddlDiploma_PassedAttempt.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_PassedAttempt"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Subject"].ToString()))
                {
                    txt_DiplomaSubject.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Subject"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_IsExperience"].ToString()))
                {
                    ddlDiploma_Experience.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_IsExperience"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_ExperienceYrs"].ToString()))
                {
                    txtDiploma_ExpYears.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_ExperienceYrs"].ToString();
                }

                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Trade"].ToString()))
                {
                    ddl_InstructorPostApplied.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_TradeName"].ToString();
                    
                    if (dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Trade"].ToString() == "1027")
                    {
                        lbl_ITI.Text = "Apprenticeship (NAC)";
                        tr_ITI.Visible = true;
                        tr_Diploma.Visible = false;
                        tr_Graduation.Visible = false;
                        
                        td_ITIAdmission.Visible = false;
                        td_ITISubject.Visible = true;
                        tdITI_Attempt.Visible = false;
                        td_ITI_trade.Visible = false;
                        tdITI_Experience.Visible = true;
                        tdITI_ExpYears.Visible = true;
                    }
                    else if (dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Trade"].ToString() == "1028")
                    {
                        lbl_Diploma.Text = "Diploma (ISL)";
                        tr_Diploma.Visible = true;
                        tr_ITI.Visible = false;
                        tr_Graduation.Visible = false;
                        

                        td_DiplomaAdmission.Visible = false;
                        td_diplomaSubject.Visible = true;
                        td_DiplomaPassedAttempt.Visible = false;
                        tdDiploma_Trade.Visible = false;
                        td_DiplomaExperience.Visible = true;
                        td_DiplomaExpYears.Visible = true;
                    }
                    else if (dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Trade"].ToString() == "1029")
                    {
                        tr_Graduation.Visible = true;
                        tr_ITI.Visible = false;
                        tr_Diploma.Visible = false;

                        ddl_graduation.Visible = false;
                        lblGraduation.Visible = true;
                        lblGraduation.Text = "Graduation";
                        td_GradAdmission.Visible = false;
                        td_GradAttempt.Visible = false;
                        tdGraduaction_trade.Visible = false;
                        td_GradSubject.Visible = true;
                        td_GradExperience.Visible = true;
                        td_GradExpYears.Visible = true;
                    }
                    else
                    {
                        tr_Diploma.Visible = false;
                        tr_Graduation.Visible = false;
                        tr_ITI.Visible = false;
                    }

                }
               
                //if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Institute"].ToString()))
                //{
                //    txtInstructor_Institute.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Institute"].ToString();
                //}
                //else
                //{
                //    tr_Instructor.Visible = false;
                //}
                //if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Admission"].ToString()))
                //{
                //    txtInstructor_Admission.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Admission"].ToString()).ToString("dd/MM/yyyy");
                //}
                //if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Passing"].ToString()))
                //{
                //    txtInstructor_Passing.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Passing"].ToString()).ToString("dd/MM/yyyy");
                //}
                //if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_TradeName"].ToString()))
                //{
                //    ddlInstructor_Trade.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_TradeName"].ToString();
                //}
                //if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Marks"].ToString()))
                //{
                //    txtInstructor_Marks.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Marks"].ToString();
                //}
                //if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_TypeCourse"].ToString()))
                //{
                //    ddlInstructor_Mode.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_TypeCourse"].ToString();
                //}
                //if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Class"].ToString()))
                //{
                //    ddlInstructor_Grade.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Class"].ToString();
                //}
                //if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_PassedAttempt"].ToString()))
                //{
                //    ddlInstructor_PassedAttempt.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_PassedAttempt"].ToString();
                //}
                //if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Institute"].ToString()))
                //{
                //    txtExcellence_Institute.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Excellence__Institute"].ToString();
                //}
                //else
                //{
                //    tr_Excellence.Visible = false;
                //}
                //if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_Admission"].ToString()))
                //{
                //    txtExcellence_Admission.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_Admission"].ToString()).ToString("dd/MM/yyyy");
                //}
                //if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_Passing"].ToString()))
                //{
                //    txtExcellence_Passing.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_Passing"].ToString()).ToString("dd/MM/yyyy");
                //}
                //if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_TradeName"].ToString()))
                //{
                //    ddlExcellence_Trade.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_TradeName"].ToString();
                //}
                //if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Excellecnce_Marks"].ToString()))
                //{
                //    txtExcellence_Marks.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Excellecnce_Marks"].ToString();
                //}
                //if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_TypeCourse"].ToString()))
                //{
                //    ddlExcellence_Mode.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_TypeCourse"].ToString();
                //}
                //if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_Class"].ToString()))
                //{
                //    ddlExcellence_Grade.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_Class"].ToString();
                //}
                //if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_PassedAttempt"].ToString()))
                //{
                //    ddlExcellence_PassedAttempt.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_PassedAttempt"].ToString();
                //}
                if (string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["AddExam"].ToString()) && string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["AddExam2"].ToString()))
                {
                    tr_lblAdditionalInfo.Visible = false;
                    tr_AdditionalInfo.Visible = false;
                    tr_AdditionalEducation.Visible = false;
                    tr_AdditionalEducation2.Visible = false;
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["AddExam"].ToString()))
                {
                    txt_AddExam.Text = dsEdu_WorkExp.Tables[0].Rows[0]["AddExam"].ToString();
                }
                else
                {
                    tr_AdditionalEducation.Visible = false;
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["AddInstitute"].ToString()))
                {
                    txt_AddInstitute.Text = dsEdu_WorkExp.Tables[0].Rows[0]["AddInstitute"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["AddPassing"].ToString()))
                {
                    txt_AddPassing.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["AddPassing"].ToString()).ToString("dd/MM/yyyy");
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["AddTrade"].ToString()))
                {
                    txt_AddTrade.Text = dsEdu_WorkExp.Tables[0].Rows[0]["AddTrade"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["AddMarks"].ToString()))
                {
                    txt_AddMarks.Text = dsEdu_WorkExp.Tables[0].Rows[0]["AddMarks"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Add_TypeCourse"].ToString()))
                {
                    ddl_Mode.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Add_TypeCourse"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["AddExam1_Class"].ToString()))
                {
                    ddlAddExam1_graduationGrade.Text = dsEdu_WorkExp.Tables[0].Rows[0]["AddExam1_Class"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["AddExam2"].ToString()))
                {
                    txt_AddExam2.Text = dsEdu_WorkExp.Tables[0].Rows[0]["AddExam2"].ToString();
                }
                else
                {
                    tr_AdditionalEducation2.Visible = false;
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["AddInstitute2"].ToString()))
                {
                    txt_AddInstitute2.Text = dsEdu_WorkExp.Tables[0].Rows[0]["AddInstitute2"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["AddPassing2"].ToString()))
                {
                    txt_AddPassing2.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["AddPassing2"].ToString()).ToString("dd/MM/yyyy");
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["AddTrade2"].ToString()))
                {
                    txt_AddTrade2.Text = dsEdu_WorkExp.Tables[0].Rows[0]["AddTrade2"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["AddMarks2"].ToString()))
                {
                    txt_AddMarks2.Text = dsEdu_WorkExp.Tables[0].Rows[0]["AddMarks2"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Add_TypeCourse2"].ToString()))
                {
                    ddl_Mode2.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Add_TypeCourse2"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["AddExam2_Class"].ToString()))
                {
                    ddlAddExam2_graduationGrade.Text = dsEdu_WorkExp.Tables[0].Rows[0]["AddExam2_Class"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Other_Information"].ToString()))
                {
                    lbl_edu_qua_other.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Other_Information"].ToString();
                    trAcademic_OtherInfo.Visible = true;
                }
            }

            #endregion
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void LoadParentInfp()
    {
        try
        {
            DataSet dsParentInfo = objApp.App_Get_ParentJobInfo(objdal.Decode(Request.QueryString["reg_id"].ToString()));
            if (dsParentInfo.Tables[0].Rows.Count > 0)
            {
                if (dsParentInfo.Tables[0].Rows[0]["IsEmployee"].ToString() == "Y")
                {
                    if (!string.IsNullOrEmpty(dsParentInfo.Tables[0].Rows[0]["Father_FirstName"].ToString()))
                    {
                        lblFatherName.Text = dsParentInfo.Tables[0].Rows[0]["FatherSalutation"].ToString() + " " + dsParentInfo.Tables[0].Rows[0]["Father_FirstName"].ToString() + " " + dsParentInfo.Tables[0].Rows[0]["Father_MiddleName"].ToString() + " " + dsParentInfo.Tables[0].Rows[0]["Father_LastName"].ToString();
                    }
                    else
                    {
                        td_FatherInfo.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(dsParentInfo.Tables[0].Rows[0]["Father_DepartmentName"].ToString()))
                    {
                        lblFatherDepartmentName.Text = dsParentInfo.Tables[0].Rows[0]["Father_DepartmentName"].ToString();
                    }
                    if (!string.IsNullOrEmpty(dsParentInfo.Tables[0].Rows[0]["Father_EmployeeNo"].ToString()))
                    {
                        lblFatherEmployeeName.Text = dsParentInfo.Tables[0].Rows[0]["Father_EmployeeNo"].ToString();
                    }
                    if (!string.IsNullOrEmpty(dsParentInfo.Tables[0].Rows[0]["Father_Designation"].ToString()))
                    {
                        lblFatherPostName.Text = dsParentInfo.Tables[0].Rows[0]["Father_Designation"].ToString();
                    }
                    if (!string.IsNullOrEmpty(dsParentInfo.Tables[0].Rows[0]["Mother_FirstName"].ToString()))
                    {
                        lblMotherName.Text = dsParentInfo.Tables[0].Rows[0]["MotherSalutation"].ToString() + " " + dsParentInfo.Tables[0].Rows[0]["Mother_FirstName"].ToString() + " " + dsParentInfo.Tables[0].Rows[0]["Mother_MiddleName"].ToString() + " " + dsParentInfo.Tables[0].Rows[0]["Mother_LastName"].ToString();
                    }
                    else
                    {
                        td_MotherInfo.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(dsParentInfo.Tables[0].Rows[0]["Mother_DepartmentName"].ToString()))
                    {
                        lblMotherDepartmentName.Text = dsParentInfo.Tables[0].Rows[0]["Mother_DepartmentName"].ToString();
                    }
                    if (!string.IsNullOrEmpty(dsParentInfo.Tables[0].Rows[0]["Mother_EmployeeNo"].ToString()))
                    {
                        lblMotherEmployeeName.Text = dsParentInfo.Tables[0].Rows[0]["Mother_EmployeeNo"].ToString();
                    }
                    if (!string.IsNullOrEmpty(dsParentInfo.Tables[0].Rows[0]["Mother_Designation"].ToString()))
                    {
                        lblMotherPostName.Text = dsParentInfo.Tables[0].Rows[0]["Mother_Designation"].ToString();
                    }
                }
                else
                {
                    tr_lblParentInfo.Visible = false;
                    tr_ParentInfo.Visible = false;
                    td_FatherInfo.Visible = false;
                    td_MotherInfo.Visible = false;
                }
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
                        Document_Ids += "1,";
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
            DataSet ds_DocumentsId = objApp.App_GetjobpostdatabyId(objdal.Decode(Request.QueryString["id"].ToString()));
            //lblJobName.Text = ds_DocumentsId.Tables[0].Rows[0]["Job_title"].ToString();
            if (ds_DocumentsId.Tables[0].Rows.Count > 0)
            {
                string Document_Ids = ds_DocumentsId.Tables[0].Rows[0]["Document_Ids"].ToString();
                string regid = objdal.Decode(Request.QueryString["reg_id"].ToString());

                DataSet ds = objApp.App_GetDocumentUser(Document_Ids, regid);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    gvBindUserDocuments.DataSource = ds;
                    gvBindUserDocuments.DataBind();
                    trDocument.Visible = true;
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
        //try
        //{
        //    DataSet ds = objApp.App_Get_UserDocumentsData(objdal.Decode(Request.QueryString["reg_id"].ToString()));
        //    if (ds.Tables[0].Rows.Count > 0)
        //    {
        //        gvBindUserDocuments.DataSource = ds.Tables[0];
        //        gvBindUserDocuments.DataBind();
        //        trDocument.Visible = true;
        //    }
        //}
        //catch (Exception ex)
        //{
        //    showError(ex.ToString());
        //}
    }

    private void BindEducationalStructure()
    {
        try
        {
            if (Request.QueryString["id"] != null)
            {
                string Job_Id = objdal.Decode(Request.QueryString["id"]);
                DataSet ds = objApp.App_GetjobpostdatabyId(Job_Id);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    string isVIII = ds.Tables[0].Rows[0]["isVIII"].ToString();
                    string isSSC = ds.Tables[0].Rows[0]["isSSC"].ToString();
                    string is_ITI = ds.Tables[0].Rows[0]["is_ITI"].ToString();
                    string is_Graduation = ds.Tables[0].Rows[0]["isGraduation"].ToString();
                    string isDiploma = ds.Tables[0].Rows[0]["isDiploma"].ToString();
                    string is_Instructor = ds.Tables[0].Rows[0]["is_Instructor"].ToString();
                    string is_Excellence = ds.Tables[0].Rows[0]["is_Excellence"].ToString();
                    if (isVIII == "Y")
                    {
                        tr_SSC.Visible = false;
                        tr_HSC.Visible = false;
                        tr_Diploma.Visible = false;
                        tr_Graduation.Visible = false;
                        tr_ITI.Visible = false;
                    }
                    if (isSSC == "Y")
                    {
                        tr_VIII.Visible = false;
                        tr_HSC.Visible = false;
                        tr_Diploma.Visible = false;
                        tr_Graduation.Visible = false;
                        tr_ITI.Visible = false;
                        td_totalmarks.Visible = true;
                        td_obtainedmarks.Visible = true;
                        td_sscObtainedmarks.Visible = true;
                        td_sscTotalmarks.Visible = true;
                        tdSSC_attempt.Visible = false;
                    }
                    if (is_ITI == "Y")
                    {
                        tr_ITI.Visible = true;
                        tr_VIII.Visible = false;
                        tr_SSC.Visible = false;
                        tr_HSC.Visible = false;
                        tr_Diploma.Visible = false;
                        tr_Graduation.Visible = false;
                        td_totalmarks.Visible = true;
                        td_obtainedmarks.Visible = true;
                        td_ITIObtainedmarks.Visible = true;
                        td_ITITotalmarks.Visible = true;
                        tdITI_Attempt.Visible = false;
                        tdITI_Experience.Visible = false;
                        tdITI_ExpYears.Visible = false;
                        td_ITI_trade.Visible = true;
                    }
                    if (is_Graduation == "Y" || isDiploma == "Y")
                    {
                        td_attempt.Visible = false;
                        td_GradAttempt.Visible = false;
                        tr_HSC.Visible = false;
                        td_DiplomaPassedAttempt.Visible = false;
                        tdSSC_attempt.Visible = false;
                        tdITI_Attempt.Visible = false;
                        lbl_trade.Text = "Branch of Engineering or Diploma";
                    }
                    if (is_Instructor == "Y")
                    {
                        tr_InstructorPostApplied.Visible = true;
                       
                        tr_SSC.Visible = true;
                        //tr_HSC.Visible = true;
                        lbl_attempt.Text = "Experience";
                        td_admission.Visible = false;
                        td_subject.Visible = true;
                        lbl_trade.Text = "Experience in years";
                        //new code
                        //td_obtainedmarks.Visible = false;
                        //td_totalmarks.Visible = false;
                        td_attempt.Visible = true;
                        //HSC required fileds
                        td_HSCAdmission.Visible = false;
                        td_HSCSubject.Visible = true;
                        
                        td_sscadmission.Visible = false;
                        td_sscsubject.Visible = true;
                        ddlSSC_PassedAttempt.Visible = false;
                        ddlSSC_Trade.Visible = false;
                    }
                    if (is_Excellence == "Y")
                    {
                        {
                            tr_VIII.Visible = true;
                            tr_SSC.Visible = true;
                            tr_HSC.Visible = false;
                            tr_ITI.Visible = false;
                            tr_Diploma.Visible = false;
                            tr_Graduation.Visible = false;
                            tr_InstructorPostApplied.Visible = false;
                            txtVIII_Institute.Enabled = true;
                            ddlVIII_graduationGrade.Enabled = true;
                            //txtSSC_Marks.Visible = false;                            
                            td_attempt.Visible = false;
                            tdSSC_attempt.Visible = false;
                            tdVIII_attempt.Visible = false;
                            //tdITI_Attempt.Visible = false;
                            //td_GradAttempt.Visible = false;
                            td_trade.Visible = false;
                            tdSSC_trade.Visible = false;
                            tdVIII_trade.Visible = false;

                            //new code
                            //td_obtainedmarks.Visible = false;
                            //td_totalmarks.Visible=false;


                            //DataSet dsEducationType = objdal.ExecDataSet("select * from dbo_mdl.tbl_App_EducationMode");
                            //if (dsEducationType.Tables[0].Rows.Count > 0)
                            //{
                            //    ddlSSC_Mode.Items.Add(new ListItem("Select", "0"));
                            //    ddlVIII_Mode.Items.Add(new ListItem("Select", "0"));
                            //    foreach (DataRow dr in dsEducationType.Tables[0].Rows)
                            //    {
                            //        ddlVIII_Mode.Items.Add(new ListItem(dr["Education_Mode"].ToString().Trim(), dr["EducationMode_ID"].ToString()));
                            //        ddlSSC_Mode.Items.Add(new ListItem(dr["Education_Mode"].ToString().Trim(), dr["EducationMode_ID"].ToString()));
                            //    }
                            //}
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

    #endregion

    #region Button Click Events

    protected void btn_edit_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("job_application.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + Request.QueryString["id"], false);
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
            if (Request.QueryString["id"] != null && Request.QueryString["reg_id"] != null)
            {
                if (Convert.ToInt32(lbl_ExamFee.Text.ToString()) > 0)
                {
                    string job_id = objdal.Decode(Request.QueryString["id"].ToString());
                    string reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString());
                    int StageUpdate = objdal.ExecNonQuery("UPDATE [dbo_mdl].[tbl_App_Job_Applicants] SET Stage=6, IsCompleted='P' WHERE Id=" + job_id + " and reg_Id=" + reg_id + " ");
                    Response.Redirect("PayNow.aspx?reg_id=" + objdal.Encode(reg_id.ToString()) + "&id=" + objdal.Encode(job_id.ToString()), false);
                }
                else
                {
                    string job_id = objdal.Decode(Request.QueryString["id"].ToString());
                    string reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString());
                    int StageUpdate = objdal.ExecNonQuery("UPDATE [dbo_mdl].[tbl_App_Job_Applicants] SET Stage=7, IsCompleted='C' WHERE Id=" + job_id + " and reg_Id=" + reg_id + " ");
                    int ShipmentUpdate = objdal.ExecNonQuery("UPDATE [dbo_mdl].[tbl_App_Shipment] SET Amount=0, IsPaid='Y' WHERE Job_id=" + job_id + " and reg_Id=" + reg_id + " ");

                    Response.Redirect("ThankYou.aspx?reg_id=" + Request.QueryString["reg_id"].ToString() + "&id=" + Request.QueryString["id"], false);
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #endregion

    #region Gridview Document bound Event
    protected void gvBindUserDocuments_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
                || e.Row.RowState == DataControlRowState.Normal
                || e.Row.RowState == DataControlRowState.Selected))
            {
                HtmlAnchor hrefFile = (HtmlAnchor)e.Row.FindControl("hrefFile");
                Label lblUserdocument_fileName = (Label)e.Row.FindControl("lblUserdocument_fileName");

                if (!string.IsNullOrEmpty(lblUserdocument_fileName.Text))
                {
                    hrefFile.HRef = "~/MDLApprentice/writereaddata/Documents/" + lblUserdocument_fileName.Text;
                }
                else
                {
                    hrefFile.HRef = lblUserdocument_fileName.Text;
                }
            }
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
        string[] chars = new string[] { ",", ".", "/", "!", "@", "#", "$", "%", "^", "*", "'", "\"", ";", "_", "(", ")", ":", "|", "[", "]" };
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

    //Payment Section
    public void BindPayementDetail()
    {
        DataSet ds = objApp.App_GetShipmentDetails(objdal.Decode(Request.QueryString["id"]), objdal.Decode(Request.QueryString["reg_id"].ToString()));
        if (ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0]["IsPaid"].ToString() == "Y")
            {
                if (ds.Tables[0].Rows[0]["Amount"].ToString() == "0")
                {
                    exam_status.Visible = true;
                    bank.Visible = false;
                }
                else if (ds.Tables[0].Rows[0]["Payment_Mode"].ToString().Trim() == "ONLINE")
                {
                    lbl_bank_code.Text = ds.Tables[0].Rows[0]["Bank_Code"].ToString();
                    lbl_branch_name.Text = ds.Tables[0].Rows[0]["Bank_Branch"].ToString();
                    lbl_Journal_number.Text = ds.Tables[0].Rows[0]["Order_id"].ToString();
                    lbl_DateOfRemitance.Text = ds.Tables[0].Rows[0]["Remitance_Date"].ToString();
                    lbl_transaction_amount.Text = ds.Tables[0].Rows[0]["Amount"].ToString();
                    lbl_trnasaction.Text = "Transaction ID";
                    troff.Visible = false;

                    lbl_transaction_Id.Text = " Transaction Date";
                    lbl_payment_mode.Text = "Online";
                }
                else
                {
                    lbl_bank_code.Text = ds.Tables[0].Rows[0]["Bank_Code"].ToString();
                    lbl_branch_name.Text = ds.Tables[0].Rows[0]["Bank_Branch"].ToString();
                    lbl_Journal_number.Text = ds.Tables[0].Rows[0]["Journal_Number"].ToString();
                    lbl_DateOfRemitance.Text = ds.Tables[0].Rows[0]["Remitance_Date"].ToString();
                    lbl_transaction_amount.Text = ds.Tables[0].Rows[0]["Amount"].ToString();
                    lbl_trnasaction.Text = "Journal Number";
                    lbl_transaction_Id.Text = " Date Of Remitance";
                    troff.Visible = true;
                    lbl_payment_mode.Text = "Offline";
                }

            }
            else
            {
                bank.Visible = false;
            }
        }
        else
        {
            bank.Visible = false;
        }
    }
    private void BindTrades()
    {
        try
        {
            string strTrade_Ids = objdal.ExecScal("SELECT Trade_Ids FROM  [dbo_mdl].[tbl_App_post_job] where Id=" + objdal.Decode(Request.QueryString["id"]));
            DataSet dsTrade = objdal.ExecDataSet("SELECT Trade_Id,Education_Id, Trade_Name FROM [mdldb1].[dbo_mdl].[tbl_App_MstTrade] WHERE Trade_Id IN (" + strTrade_Ids + ")");
            if (dsTrade.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in dsTrade.Tables[0].Rows)
                {
                    if (dr["Education_Id"].ToString() == "1")
                    {
                        tr_SSC.Visible = true;
                    }
                    else if (dr["Education_Id"].ToString() == "2")
                    {
                        tr_ITI.Visible = true;
                    }
                    else if (dr["Education_Id"].ToString() == "4" || dr["Education_Id"].ToString() == "5")
                    {
                        tr_Graduation.Visible = true;
                        tr_SSC.Visible = true;
                        ddlSSC_Trade.Visible = false;
                    }
                    else if (dr["Education_Id"].ToString() == "6")
                    {
                        tr_InstructorPostApplied.Visible = true;
                        tr_SSC.Visible = true;
                        tr_ITI.Visible = true;
                        tr_Diploma.Visible = true;
                        tr_Graduation.Visible = true;
                    }
                    //else if (dr["Education_Id"].ToString() == "7")
                    //{                     
                    //    tr_Excellence.Visible = true;
                    //    tr_SSC.Visible = true;
                    //    ddlSSC_Trade.Visible = false;
                    //}
                    else
                    {
                        tr_VIII.Visible = true;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }
    //

}