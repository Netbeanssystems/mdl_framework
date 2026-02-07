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
using Ionic.Zip;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Collections.Generic;
using iTextSharp.text.html.simpleparser;
using System.Data.OleDb;
using ICSharpCode.SharpZipLib.Zip;

public partial class preview : JobPortalUserSession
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
                    bindUserAdditionalDocuments();
                    object[] insertdata = new object[5];
                    insertdata[0] = Session["reg_id"].ToString();
                    insertdata[1] = objdal.Decode(Request.QueryString["id"]);
                    #region Bind data by_reg id and job_id
                    DataSet ds_jobApply = obj_JobUser.GetUserData_by_Regid_AND_JobId(insertdata);
                    if (ds_jobApply.Tables[0].Rows.Count > 0)
                    {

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

                        string Person_With_Disability = ds_jobApply.Tables[0].Rows[0]["Person_With_Disability"].ToString();
                        if (Person_With_Disability == "Y")
                        {
                            bank.Visible = false;
                        }
                        else
                        {
                            bank.Visible = true;
                        }


                        #region Educational section 19 09 2016

                        DataSet ds_Educational = obj_JobUser.GetjobpostdatabyId(objdal.Decode(Request.QueryString["id"].ToString()));
                        if (ds_Educational.Tables[0].Rows.Count > 0)
                        {
                            //for education Qualification
                            string isSSC = ds_Educational.Tables[0].Rows[0]["isSSC"].ToString();
                            string isHSC = ds_Educational.Tables[0].Rows[0]["isHSC"].ToString();
                            string isGraduation = ds_Educational.Tables[0].Rows[0]["isGraduation"].ToString();
                            string isPostGraduation = ds_Educational.Tables[0].Rows[0]["isPostGraduation"].ToString();
                            string isDiploma = ds_Educational.Tables[0].Rows[0]["isDiploma"].ToString();

                            string Gate_reg = ds_Educational.Tables[0].Rows[0]["Gate_reg"].ToString();
                            if (Gate_reg == "Y")
                            {
                                tr_get_regi_no.Visible = true;
                            }
                            else
                            {
                                tr_get_regi_no.Visible = false;
                            }

                            tr_SSC.Visible = true;
                            tr_HSC.Visible = true;
                            tr_UG.Visible = true;

                            if (isDiploma == "Y")
                            {
                                tr_Diploma.Visible = true;
                            }
                            else
                            {
                                tr_Diploma.Visible = false;
                            }

                            if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Other_InstituteName"].ToString()))
                            {
                                tr_Other.Visible = true;
                            }
                            else
                            {
                                tr_Other.Visible = false;
                            }


                            if (isPostGraduation == "Y")
                            {
                                tr_PG.Visible = true;
                            }
                            else
                            {
                                tr_PG.Visible = false;
                            }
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
                        //   ADDED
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
                        //------------------------------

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

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["city_name"].ToString()))
                        {
                            lbl_TestCenter.Text = ds_jobApply.Tables[0].Rows[0]["city_name"].ToString();
                        }
                        else
                        {
                            lbl_TestCenter.Text = "NA";
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Driving_License"].ToString()))
                        {
                            lbl_drivinglincence.Text = ds_jobApply.Tables[0].Rows[0]["Driving_License"].ToString();
                        }
                        else
                        {
                            lbl_drivinglincence.Text = "NA";
                        }
                        #endregion

                        #region Extra field 

                        DataSet ds = obj_JobUser.GetDynamicFieldsByJobId(objdal.Decode(Request.QueryString["id"].ToString()));
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Dynamic_English"].ToString()))
                            {
                                tr_extra_field1.Visible = true;
                                lbl_field1_Name.Text = ds.Tables[0].Rows[0]["Dynamic_English"].ToString() + " / " + ds.Tables[0].Rows[0]["Dynamic_Hindi"].ToString() + " :";
                                if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["ExtraField1"].ToString()))
                                {
                                    lbl_field1data.Text = ds_jobApply.Tables[0].Rows[0]["ExtraField1"].ToString();
                                }
                                else
                                {
                                    lbl_field1data.Text = "NA";
                                }
                            }
                        }
                        if (ds.Tables[0].Rows.Count > 1)
                        {
                            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[1]["Dynamic_English"].ToString()))
                            {
                                tr_extra_field2.Visible = true;
                                lbl_field2_Name.Text = ds.Tables[0].Rows[1]["Dynamic_English"].ToString() + " / " + ds.Tables[0].Rows[1]["Dynamic_Hindi"].ToString() + " :";
                                if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["ExtraField2"].ToString()))
                                {
                                    lbl_field2data.Text = ds_jobApply.Tables[0].Rows[0]["ExtraField2"].ToString();
                                }
                                else
                                {
                                    lbl_field2data.Text = "NA";
                                }
                            }
                        }

                        if (ds.Tables[0].Rows.Count > 2)
                        {
                            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[2]["Dynamic_English"].ToString()))
                            {
                                tr_extra_field3.Visible = true;
                                lbl_field3_Name.Text = ds.Tables[0].Rows[2]["Dynamic_English"].ToString() + " / " + ds.Tables[0].Rows[2]["Dynamic_Hindi"].ToString() + " :";
                                if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["ExtraField3"].ToString()))
                                {
                                    lbl_field3data.Text = ds_jobApply.Tables[0].Rows[0]["ExtraField3"].ToString();
                                }
                                else
                                {
                                    lbl_field3data.Text = "NA";
                                }
                            }
                        }
                        if (ds.Tables[0].Rows.Count > 3)
                        {
                            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[3]["Dynamic_English"].ToString()))
                            {
                                tr_extra_field4.Visible = true;
                                lbl_field4_Name.Text = ds.Tables[0].Rows[3]["Dynamic_English"].ToString() + " / " + ds.Tables[0].Rows[3]["Dynamic_Hindi"].ToString() + " :";

                                if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["ExtraField4"].ToString()))
                                {
                                    lbl_field4data.Text = ds_jobApply.Tables[0].Rows[0]["ExtraField4"].ToString();
                                }
                                else
                                {
                                    lbl_field4data.Text = "NA";
                                }
                            }
                        }
                        if (ds.Tables[0].Rows.Count > 4)
                        {
                            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[4]["Dynamic_English"].ToString()))
                            {
                                tr_extra_field5.Visible = true;
                                lbl_field5_Name.Text = ds.Tables[0].Rows[4]["Dynamic_English"].ToString() + " / " + ds.Tables[0].Rows[4]["Dynamic_Hindi"].ToString() + " :";
                                if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["ExtraField5"].ToString()))
                                {
                                    lbl_field5data.Text = ds_jobApply.Tables[0].Rows[0]["ExtraField5"].ToString();
                                }
                                else
                                {
                                    lbl_field5data.Text = "NA";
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
                        if (ds_jobApply.Tables[0].Rows[0]["Is_MDL_Employee"].ToString() == "Y")
                        {
                            lbl_mdl_emp.Text = "Yes";
                            lbl_MDL_Employee_No.Text = ds_jobApply.Tables[0].Rows[0]["MDL_Employee_No"].ToString();

                            tr_MDL_Employee_No.Visible = true;
                        }
                        else
                        {
                            lbl_mdl_emp.Text = "NA";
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


                        //----------------------------------//For educational qualification--------------------------
                        #endregion

                        #region SSC


                        //
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["ssc_gradeName"].ToString()))
                        {
                            lbl_ssc_grade.Text = ds_jobApply.Tables[0].Rows[0]["ssc_gradeName"].ToString();
                        }
                        else
                        {
                            lbl_ssc_grade.Text = "NA";
                        }
                        //
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["SSC_InstituteName"].ToString()))
                        {
                            lbl_ssc_institute.Text = ds_jobApply.Tables[0].Rows[0]["SSC_InstituteName"].ToString();
                        }
                        else
                        {
                            lbl_ssc_institute.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["ssc_pass_date"].ToString()))
                        {
                            string[] date = ds_jobApply.Tables[0].Rows[0]["ssc_pass_date"].ToString().Split('/');
                            if (date[2].ToString() == "1900")
                            {
                                tr_SSC.Visible = false;
                            }
                            else
                            {
                                lbl_ssc_pass_date.Text = ds_jobApply.Tables[0].Rows[0]["ssc_pass_date"].ToString();
                                tr_SSC.Visible = true;
                            }

                        }
                        else
                        {
                            tr_SSC.Visible = false;
                        }

                        string sscCourceType = ds_jobApply.Tables[0].Rows[0]["ssc_type_of_cource"].ToString();
                        DataSet ds_sscCourceTypeName = obj_JobUser.GetCourceTypeName(sscCourceType);
                        if (ds_sscCourceTypeName.Tables[0].Rows.Count > 0)
                        {
                            if (!string.IsNullOrEmpty(ds_sscCourceTypeName.Tables[0].Rows[0]["Education_Type"].ToString()))
                            {
                                lbl_ssc_type.Text = ds_sscCourceTypeName.Tables[0].Rows[0]["Education_Type"].ToString();
                            }
                            else
                            {
                                lbl_ssc_type.Text = "NA";
                            }
                        }
                        else
                        {
                            lbl_ssc_type.Text = "NA";
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["ssc_perc"].ToString()))
                        {

                            lbl_ssc_per.Text = ds_jobApply.Tables[0].Rows[0]["ssc_perc"].ToString();
                        }
                        else
                        {
                            lbl_ssc_per.Text = "NA";
                        }

                        #endregion SSC

                        #region HSC

                        string hscCourceType = ds_jobApply.Tables[0].Rows[0]["hsc_type_of_cource"].ToString();
                        DataSet ds_hscCourceTypeName = obj_JobUser.GetCourceTypeName(hscCourceType);
                        if (ds_hscCourceTypeName.Tables[0].Rows.Count > 0)
                        {
                            if (!string.IsNullOrEmpty(ds_hscCourceTypeName.Tables[0].Rows[0]["Education_Type"].ToString()))
                            {
                                lbl_hsc_type.Text = ds_hscCourceTypeName.Tables[0].Rows[0]["Education_Type"].ToString();
                            }
                            else
                            {
                                lbl_hsc_type.Text = "NA";
                            }

                        }
                        else
                        {
                            lbl_hsc_type.Text = "NA";
                        }
                        //
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["hsc_gradeName"].ToString()))
                        {
                            lbl_hsc_grade.Text = ds_jobApply.Tables[0].Rows[0]["hsc_gradeName"].ToString();
                        }
                        else
                        {
                            lbl_hsc_grade.Text = "NA";
                        }
                        //

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["HSC_InstituteName"].ToString()))
                        {
                            lbl_hsc_institute.Text = ds_jobApply.Tables[0].Rows[0]["HSC_InstituteName"].ToString();
                        }
                        else
                        {
                            lbl_hsc_institute.Text = "NA";
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["hsc_perc"].ToString()))
                        {
                            lbl_hsc_per.Text = ds_jobApply.Tables[0].Rows[0]["hsc_perc"].ToString();
                        }
                        else
                        {
                            lbl_hsc_per.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["hsc_pass_date"].ToString()))
                        {
                            string[] date = ds_jobApply.Tables[0].Rows[0]["hsc_pass_date"].ToString().Split('/');
                            if (date[2].ToString() == "1900")
                            {
                                lbl_hsc_pass_date.Visible = false;
                            }
                            else
                            {
                                lbl_hsc_pass_date.Text = ds_jobApply.Tables[0].Rows[0]["hsc_pass_date"].ToString();
                                tr_HSC.Visible = true;
                            }
                        }
                        else
                        {
                            lbl_hsc_pass_date.Text = "NA";
                            tr_HSC.Visible = false;
                        }

                        #endregion HSC

                        #region Graduation

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["graduation_pass_date"].ToString()))
                        {
                            string[] date = ds_jobApply.Tables[0].Rows[0]["graduation_pass_date"].ToString().Split('/');
                            if (date[2].ToString() == "1900")
                            {
                                tr_UG.Visible = false;
                            }
                            else
                            {
                                lbl_ug_pass_date.Text = ds_jobApply.Tables[0].Rows[0]["graduation_pass_date"].ToString();
                                tr_UG.Visible = true;
                            }
                        }
                        else
                        {
                            tr_UG.Visible = false;
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["graduation_Duration"].ToString()))
                        {
                            lbl_ug_duration.Text = ds_jobApply.Tables[0].Rows[0]["graduation_Duration"].ToString();
                        }
                        else
                        {
                            lbl_ug_duration.Text = "NA";
                        }

                        string degreeid = ds_jobApply.Tables[0].Rows[0]["graduation_name"].ToString();

                        DataSet ds_DegreeName = obj_JobUser.GetDegreeName(degreeid);
                        if (ds_DegreeName.Tables[0].Rows.Count > 0)
                        {
                            if (!string.IsNullOrEmpty(ds_DegreeName.Tables[0].Rows[0]["Degree_name"].ToString()))
                            {
                                lbl_ug_name.Text = ds_DegreeName.Tables[0].Rows[0]["Degree_name"].ToString();
                            }
                            else
                            {
                                lbl_ug_name.Text = "NA";
                            }
                            //if (!string.IsNullOrEmpty(ds_DegreeName.Tables[0].Rows[0]["Degree_Duration"].ToString()))
                            //{
                            //    lbl_ug_duration.Text = ds_DegreeName.Tables[0].Rows[0]["Degree_Duration"].ToString();
                            //}
                            //else
                            //{
                            //    lbl_ug_duration.Text = "NA";
                            //}
                        }
                        else
                        {
                            lbl_ug_name.Text = "NA";
                            lbl_ug_duration.Text = "NA";
                        }

                        string specilizationid = ds_jobApply.Tables[0].Rows[0]["graduation_spe_name"].ToString();
                        DataSet ds_specilizationName = obj_JobUser.GetSpecilizationName(specilizationid);
                        if (ds_specilizationName.Tables[0].Rows.Count > 0)
                        {
                            if (!string.IsNullOrEmpty(ds_specilizationName.Tables[0].Rows[0]["Specialization_name"].ToString()))
                            {
                                lbl_ug_sp.Text = ds_specilizationName.Tables[0].Rows[0]["Specialization_name"].ToString();

                            }
                            else
                            {
                                //lbl_ug_sp.Text = "NA";
                                tr_UG.Visible = false;
                            }
                        }
                        else
                        {
                            //lbl_ug_sp.Text = "NA";
                            tr_UG.Visible = false;
                        }

                        //
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["graduation_gradeName"].ToString()))
                        {
                            lbl_ug_grade.Text = ds_jobApply.Tables[0].Rows[0]["graduation_gradeName"].ToString();
                        }
                        else
                        {
                            lbl_ug_grade.Text = "NA";
                        }
                        //

                        string ugCourceType = ds_jobApply.Tables[0].Rows[0]["graduation_type_of_cource"].ToString();
                        DataSet ds_ugCourceTypeName = obj_JobUser.GetCourceTypeName(ugCourceType);
                        if (ds_ugCourceTypeName.Tables[0].Rows.Count > 0)
                        {
                            if (!string.IsNullOrEmpty(ds_ugCourceTypeName.Tables[0].Rows[0]["Education_Type"].ToString()))
                            {
                                lbl_ug_type.Text = ds_ugCourceTypeName.Tables[0].Rows[0]["Education_Type"].ToString();
                            }
                            else
                            {
                                lbl_ug_type.Text = "NA";
                            }
                        }
                        else
                        {
                            lbl_ug_type.Text = "NA";
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["UG_InstituteName"].ToString()))
                        {
                            lbl_degree_univ.Text = ds_jobApply.Tables[0].Rows[0]["UG_InstituteName"].ToString();
                        }
                        else
                        {
                            lbl_degree_univ.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["graduation_perc"].ToString()))
                        {
                            lbl_ug_per.Text = ds_jobApply.Tables[0].Rows[0]["graduation_perc"].ToString();
                        }
                        else
                        {
                            lbl_ug_per.Text = "NA";
                        }

                        #endregion Graduation

                        #region Post Graduation

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["post_graduation_pass_date"].ToString()))
                        {
                            string[] date = ds_jobApply.Tables[0].Rows[0]["post_graduation_pass_date"].ToString().Split('/');
                            if (date[2].ToString() == "1900")
                            {
                                tr_PG.Visible = false;
                            }
                            else
                            {
                                lbl_pg_pass_date.Text = ds_jobApply.Tables[0].Rows[0]["post_graduation_pass_date"].ToString();
                                tr_PG.Visible = true;
                            }

                        }
                        else
                        {
                            tr_PG.Visible = false;
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["post_graduation_duration"].ToString()))
                        {
                            lbl_pg_duration.Text = ds_jobApply.Tables[0].Rows[0]["post_graduation_duration"].ToString();
                        }
                        else
                        {
                            lbl_pg_duration.Text = "NA";
                        }

                        string PGId = ds_jobApply.Tables[0].Rows[0]["post_graduation_name"].ToString();
                        string pgSpecilizatiId = ds_jobApply.Tables[0].Rows[0]["post_graduation_spe_name"].ToString();

                        DataSet ds_PGIdName = obj_JobUser.GetDegreeName(PGId);
                        if (ds_PGIdName.Tables[0].Rows.Count > 0)
                        {
                            if (!string.IsNullOrEmpty(ds_PGIdName.Tables[0].Rows[0]["Degree_name"].ToString()))
                            {
                                lbl_pg_name.Text = ds_PGIdName.Tables[0].Rows[0]["Degree_name"].ToString();
                            }
                            else
                            {
                                lbl_pg_name.Text = "NA";
                            }
                        }
                        else
                        {
                            lbl_pg_name.Text = "NA";
                            lbl_pg_duration.Text = "NA";
                        }
                        DataSet ds_pgSpecilizatiId = obj_JobUser.GetSpecilizationName(pgSpecilizatiId);
                        if (ds_pgSpecilizatiId.Tables[0].Rows.Count > 0)
                        {
                            if (!string.IsNullOrEmpty(ds_pgSpecilizatiId.Tables[0].Rows[0]["Specialization_name"].ToString()))
                            {
                                lbl_pg_sp.Text = ds_pgSpecilizatiId.Tables[0].Rows[0]["Specialization_name"].ToString();
                            }
                            else
                            {
                                tr_PG.Visible = false;
                            }
                        }
                        else
                        {
                            tr_PG.Visible = false;
                            //lbl_pg_sp.Text = "NA";
                        }
                        //
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["post_graduation_gradeName"].ToString()))
                        {
                            lbl_pg_grade.Text = ds_jobApply.Tables[0].Rows[0]["post_graduation_gradeName"].ToString();
                        }
                        else
                        {
                            lbl_pg_grade.Text = "NA";
                        }
                        //
                        string pgCourceType = ds_jobApply.Tables[0].Rows[0]["post_graduation_type_of_cource"].ToString();
                        DataSet ds_pgCourceTypeName = obj_JobUser.GetCourceTypeName(pgCourceType);
                        if (ds_pgCourceTypeName.Tables[0].Rows.Count > 0)
                        {
                            if (!string.IsNullOrEmpty(ds_pgCourceTypeName.Tables[0].Rows[0]["Education_Type"].ToString()))
                            {
                                lbl_pg_type.Text = ds_pgCourceTypeName.Tables[0].Rows[0]["Education_Type"].ToString();
                            }
                            else
                            {
                                lbl_pg_type.Text = "NA";
                            }
                        }
                        else
                        {
                            lbl_pg_type.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["PG_InstituteName"].ToString()))
                        {
                            lbl_pg_univ.Text = ds_jobApply.Tables[0].Rows[0]["PG_InstituteName"].ToString();
                        }
                        else
                        {
                            lbl_pg_univ.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["post_graduation_perc"].ToString()))
                        {
                            lbl_pg_per.Text = ds_jobApply.Tables[0].Rows[0]["post_graduation_perc"].ToString();
                        }
                        else
                        {
                            lbl_pg_per.Text = "NA";
                        }

                        #endregion post graduation

                        #region Other
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["other_cource_duration"].ToString()))
                        {
                            lbl_others_duration.Text = ds_jobApply.Tables[0].Rows[0]["other_cource_duration"].ToString();
                        }
                        else
                        {
                            lbl_others_duration.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["other_cource_name"].ToString()))
                        {
                            lbl_others_course.Text = ds_jobApply.Tables[0].Rows[0]["other_cource_name"].ToString();
                        }
                        else
                        {
                            lbl_others_course.Text = "NA";
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["other_degree_name"].ToString()))
                        {
                            lbl_others_name.Text = ds_jobApply.Tables[0].Rows[0]["other_degree_name"].ToString();
                        }
                        else
                        {
                            lbl_others_name.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["other_specialization_name"].ToString()))
                        {
                            lbl_others_sp.Text = ds_jobApply.Tables[0].Rows[0]["other_specialization_name"].ToString();
                        }
                        else
                        {
                            lbl_others_sp.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["other_pass_date"].ToString()))
                        {
                            string[] date = ds_jobApply.Tables[0].Rows[0]["other_pass_date"].ToString().Split('/');
                            if (date[2].ToString() == "1900")
                            {
                                tr_Other.Visible = false;
                            }
                            else
                            {
                                lbl_others_pass_date.Text = ds_jobApply.Tables[0].Rows[0]["other_pass_date"].ToString();
                                tr_Other.Visible = true;
                            }

                        }
                        else
                        {
                            tr_Other.Visible = false;
                        }


                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["other_gradeName"].ToString()))
                        {
                            lbl_others_grade.Text = ds_jobApply.Tables[0].Rows[0]["other_gradeName"].ToString();
                        }
                        else
                        {
                            lbl_others_grade.Text = "NA";
                        }

                        string other_type_of_courceID = ds_jobApply.Tables[0].Rows[0]["other_type_of_cource"].ToString();
                        DataSet ds_other_typeName = obj_JobUser.GetCourceTypeName(other_type_of_courceID);
                        if (ds_other_typeName.Tables[0].Rows.Count > 0)
                        {
                            if (!string.IsNullOrEmpty(ds_other_typeName.Tables[0].Rows[0]["Education_Type"].ToString()))
                            {
                                lbl_others_type.Text = ds_other_typeName.Tables[0].Rows[0]["Education_Type"].ToString();
                            }
                            else
                            {
                                lbl_others_type.Text = "NA";
                            }

                        }
                        else
                        {
                            lbl_others_type.Text = "NA";
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Other_InstituteName"].ToString()))
                        {
                            lbl_others_univ.Text = ds_jobApply.Tables[0].Rows[0]["Other_InstituteName"].ToString();
                        }
                        else
                        {
                            lbl_others_univ.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["other_perc"].ToString()))
                        {
                            lbl_others_per.Text = ds_jobApply.Tables[0].Rows[0]["other_perc"].ToString();
                        }
                        else
                        {
                            lbl_others_per.Text = "NA";
                        }



                        #endregion other

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["academic_info"].ToString()))
                        {
                            lbl_edu_qua_other.Text = ds_jobApply.Tables[0].Rows[0]["academic_info"].ToString();
                            trAcademic_OtherInfo.Visible = true;

                        }
                        else
                        {
                            trAcademic_OtherInfo.Visible = false;
                        }

                        #region Diploma
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Diploma_name"].ToString()))
                        {
                            lbl_diploma_name.Text = ds_jobApply.Tables[0].Rows[0]["Diploma_name"].ToString();

                            tr_Diploma.Visible = true;
                        }
                        else
                        {
                            lbl_diploma_name.Text = "NA";
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Diploma_Duration"].ToString()))
                        {
                            lbl_diploma_duration.Text = ds_jobApply.Tables[0].Rows[0]["Diploma_Duration"].ToString();
                        }
                        else
                        {
                            lbl_diploma_duration.Text = "NA";
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["diploma_pass_date"].ToString()))
                        {
                            string[] date = ds_jobApply.Tables[0].Rows[0]["diploma_pass_date"].ToString().Split('/');
                            if (date[2].ToString() == "1900")
                            {
                                tr_Diploma.Visible = false;
                            }
                            else
                            {
                                lbl_diploma_pass_date.Text = ds_jobApply.Tables[0].Rows[0]["diploma_pass_date"].ToString();
                                tr_Diploma.Visible = true;
                            }

                        }
                        else
                        {
                            tr_Diploma.Visible = false;
                        }
                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["diploma_perc"].ToString()))
                        {
                            lbl_diploma_perc.Text = ds_jobApply.Tables[0].Rows[0]["diploma_perc"].ToString();
                        }
                        else
                        {
                            lbl_diploma_perc.Text = "NA";
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["diploma_gradeName"].ToString()))
                        {
                            lbl_diploma_grade.Text = ds_jobApply.Tables[0].Rows[0]["diploma_gradeName"].ToString();
                        }
                        else
                        {
                            lbl_diploma_grade.Text = "NA";
                        }

                        string diploma_typeID = ds_jobApply.Tables[0].Rows[0]["diploma_type_of_cource"].ToString();
                        DataSet ds_diploma_typeName = obj_JobUser.GetCourceTypeName(diploma_typeID);
                        if (ds_diploma_typeName.Tables[0].Rows.Count > 0)
                        {
                            if (!string.IsNullOrEmpty(ds_diploma_typeName.Tables[0].Rows[0]["Education_Type"].ToString()))
                            {
                                lbl_diploma_type.Text = ds_diploma_typeName.Tables[0].Rows[0]["Education_Type"].ToString();
                            }
                            else
                            {
                                lbl_diploma_type.Text = "NA";
                            }

                        }
                        else
                        {
                            lbl_diploma_type.Text = "NA";
                        }

                        if (!string.IsNullOrEmpty(ds_jobApply.Tables[0].Rows[0]["Diploma_InstituteName"].ToString()))
                        {
                            lbl_diploma_institute.Text = ds_jobApply.Tables[0].Rows[0]["Diploma_InstituteName"].ToString();
                        }
                        else
                        {
                            lbl_diploma_institute.Text = "NA";
                        }


                        #endregion Diploma
                        //
                        #region Bank Detail
                        DataSet ds_ProcessingFees = obj_JobUser.Get_ProcessingFeesDetails(Session["reg_id"].ToString(), objdal.Decode(Request.QueryString["id"]));

                        if (ds_ProcessingFees.Tables[0].Rows.Count > 0)
                        {

                            if (ds_ProcessingFees.Tables[0].Rows[0]["Payment_Mode"].ToString() == "Online")
                            {
                                trBankOnline.Visible = true;
                                bank.Visible = false;
                                lbl_payment_typeOnline.Text = ds_ProcessingFees.Tables[0].Rows[0]["payment_type"].ToString();
                                lbl_payment_dateOnline.Text = ds_ProcessingFees.Tables[0].Rows[0]["payment_date"].ToString();
                                lbl_Transaction_AmountOnline.Text = ds_ProcessingFees.Tables[0].Rows[0]["Transaction_Amount"].ToString();
                                lbl_payment_detailOnline.Text = ds_ProcessingFees.Tables[0].Rows[0]["payment_detail"].ToString();
                                lbl_payment_referenceOnline.Text = ds_ProcessingFees.Tables[0].Rows[0]["payment_reference"].ToString();
                                lbl_payment_modeOnline.Text = ds_ProcessingFees.Tables[0].Rows[0]["Payment_Mode"].ToString();
                            }
                            else
                            {
                                trBankOnline.Visible = false;
                                bank.Visible = true;

                                lbltransactionMode.Text = ds_ProcessingFees.Tables[0].Rows[0]["Payment_Mode"].ToString();

                                if (!string.IsNullOrEmpty(ds_ProcessingFees.Tables[0].Rows[0]["BankBranch"].ToString()))
                                {
                                    lbl_branch_name.Text = ds_ProcessingFees.Tables[0].Rows[0]["BankBranch"].ToString();
                                }
                                if (!string.IsNullOrEmpty(ds_ProcessingFees.Tables[0].Rows[0]["BankCode"].ToString()))
                                {
                                    lbl_bank_code.Text = ds_ProcessingFees.Tables[0].Rows[0]["BankCode"].ToString();
                                }
                                if (!string.IsNullOrEmpty(ds_ProcessingFees.Tables[0].Rows[0]["DateOfRemitance"].ToString()))
                                {
                                    lbl_DateOfRemitance.Text = ds_ProcessingFees.Tables[0].Rows[0]["DateOfRemitance"].ToString();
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
                            
                            }
                        }
                        else
                        {
                            bank.Visible = false;
                        }
                        //
                        #endregion
                    }
                    #endregion Bind data by_reg id and job_id

                    #region Bind Work Experince data

                    DataSet ds_WorkExperinceData = obj_JobUser.GetWorkExperinceDataByReg_id(Session["reg_id"].ToString());
                    if (ds_WorkExperinceData.Tables[0].Rows.Count > 0)
                    {
                        lblTotalPostQualificationExperinece.Text = ds_WorkExperinceData.Tables[0].Rows[0]["Total_Duration"].ToString();
                        lblTotalExperince.Text = ds_WorkExperinceData.Tables[0].Rows[0]["All_ExperienceDuration"].ToString();
                        gvWorkExperienceDetails.DataSource = ds_WorkExperinceData;
                        gvWorkExperienceDetails.DataBind();

                        trWorkExp.Visible = true;
                        trTotalWorkExp.Visible = true;
                    }
                    else
                    {

                        trWorkExp.Visible = false;
                        trTotalWorkExp.Visible = false;
                    }
                    #endregion

                    #region Bind data for User Document

                    DataSet ds_DocumentsId = obj_JobUser.GetDocumentsId(objdal.Decode(Request.QueryString["id"].ToString()));
                    if (ds_DocumentsId.Tables[0].Rows.Count > 0)
                    {
                        string Document_Ids = ds_DocumentsId.Tables[0].Rows[0]["Document_Ids"].ToString();
                        string regid = Session["reg_id"].ToString();

                        if (!string.IsNullOrEmpty(Document_Ids))
                        {
                            DataSet ds = obj_JobUser.GetDocumentUser(Document_Ids, regid);
                            if (ds.Tables[0].Rows.Count > 0)
                            {
                                gvBindUserDocuments.DataSource = ds;
                                gvBindUserDocuments.DataBind();
                                trDocument.Visible = true;
                            }
                            else
                            {
                                trDocument.Visible = false;
                            }
                        }
                        else
                        {
                            trDocument.Visible = false;
                        }

                    }
                    else
                    {
                        trDocument.Visible = false;
                    }

                    #endregion

                    #region Bind Extra Document
                    string where = " Where ";
                    where += " tbl_user_Extra_Document.reg_id='" + Session["reg_id"].ToString() + "'";
                    where += " AND tbl_user_Extra_Document.Del_sts='N' AND tbl_user_Extra_Document.Status='APP' ";
                    DataSet dsDocExtra = obj_JobUser.GetUser_Extra_DocumentDetails(where);
                    if (dsDocExtra.Tables[0].Rows.Count > 0)
                    {
                        gvBindExtraDoc.DataSource = dsDocExtra;
                        gvBindExtraDoc.DataBind();
                        trExtraDocumentTitle.Visible = true;
                        trExtraDocument.Visible = true;
                    }
                    #endregion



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

    protected void gvWorkExperienceDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
                    || e.Row.RowState == DataControlRowState.Normal
                    || e.Row.RowState == DataControlRowState.Selected))
            {
                Label lbl_type_of_company = (Label)e.Row.FindControl("lbl_type_of_company");
                DataSet ds = obj_JobUser.GetCompany_TypeByID(lbl_type_of_company.Text);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    lbl_type_of_company.Text = ds.Tables[0].Rows[0]["company_Type"].ToString().Trim();
                }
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
            //
            DataSet ds_DocumentsId = obj_JobUser.GetDocumentsId(objdal.Decode(Request.QueryString["id"].ToString()));
            if (ds_DocumentsId.Tables[0].Rows.Count > 0)
            {
                string Degree_Ids = ds_DocumentsId.Tables[0].Rows[0]["AdditionalDocDegree"].ToString();
                //
                string userUG_PGId = "";

                DataSet dsEducational = obj_JobUser.Get_Eduacational_And_ExperienceData(Session["reg_id"].ToString());

                if (dsEducational.Tables[0].Rows.Count > 0)
                {
                    if (!string.IsNullOrEmpty(dsEducational.Tables[0].Rows[0]["graduation_name"].ToString()))
                    {
                        string UserDegree = dsEducational.Tables[0].Rows[0]["graduation_name"].ToString();
                        userUG_PGId += UserDegree + ",";
                    }
                    if (!string.IsNullOrEmpty(dsEducational.Tables[0].Rows[0]["post_graduation_name"].ToString()))
                    {
                        string UserPg = dsEducational.Tables[0].Rows[0]["post_graduation_name"].ToString();
                        userUG_PGId += UserPg + ",";
                    }
                }

                userUG_PGId = userUG_PGId.TrimEnd(',');
                string AdditionalDoc1 = "";
                var UG_PGId = userUG_PGId.ToString().Split(',');
                var JobPostDegree_Ids = Degree_Ids.ToString().Split(',');
                var AdditionalDoc = UG_PGId.Intersect(JobPostDegree_Ids);
                foreach (string s in AdditionalDoc)
                {
                    AdditionalDoc1 += s + ",";
                }
                AdditionalDoc1 = AdditionalDoc1.TrimEnd(',');
                if (AdditionalDoc1 != "")
                {
                    string regid = Session["reg_id"].ToString();
                    DataSet ds = obj_JobUser.GetUserAdditionalDoc(AdditionalDoc1, regid);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        gvBindUserAdditionalDocuments.DataSource = ds;
                        gvBindUserAdditionalDocuments.DataBind();

                        trAddDocTitle.Visible = true;
                        trAddDocGrid.Visible = true;
                    }
                    else
                    {
                        trAddDocTitle.Visible = false;
                        trAddDocGrid.Visible = false;
                    }
                }
                else
                {
                    trAddDocTitle.Visible = false;
                    trAddDocGrid.Visible = false;
                }
            }
            //
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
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
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return FeesAmount;
    }

    #region Gridview Document bound Event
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
                Label lblUserdocument_fileName = (Label)e.Row.FindControl("lblUserdocument_fileName");

                if (!string.IsNullOrEmpty(lblUserdocument_fileName.Text))
                {
                    hrefFile.HRef = "~/MDLJobPortal/writereaddata/Documents/" + lblUserdocument_fileName.Text;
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

    protected void gvBindUserAdditionalDocuments_RowDataBound(object sender, GridViewRowEventArgs e)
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
                HtmlAnchor hrefAddtionalFile = (HtmlAnchor)e.Row.FindControl("hrefAddtionalFile");
                Label lblAdditionalDoc_file_name = (Label)e.Row.FindControl("lblAdditionalDoc_file_name");

                if (!string.IsNullOrEmpty(lblAdditionalDoc_file_name.Text))
                {

                    hrefAddtionalFile.HRef = "~/MDLJobPortal/writereaddata/AdditionalDocuments/" + lblAdditionalDoc_file_name.Text;
                }
                else
                {
                    hrefAddtionalFile.HRef = lblAdditionalDoc_file_name.Text;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void gvBindExtraDoc_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {

            }

            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
                || e.Row.RowState == DataControlRowState.Normal
                || e.Row.RowState == DataControlRowState.Selected))
            {
                HtmlAnchor hrefExtraFile = (HtmlAnchor)e.Row.FindControl("hrefExtraFile");
                //LinkButton lbtnAdditionalDoc = (LinkButton)e.Row.FindControl("lbtnAdditionalDoc");

                Label lblExtraDocFileName = (Label)e.Row.FindControl("lblExtraDocFileName");
                if (!string.IsNullOrEmpty(lblExtraDocFileName.Text))
                {
                    hrefExtraFile.HRef = "~/MDLJobPortal/writereaddata/Documents/" + lblExtraDocFileName.Text;
                }
                //else
                //{
                //    hrefFile.HRef = lbtnAdditionalDoc.Text;
                //}
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    #endregion

}