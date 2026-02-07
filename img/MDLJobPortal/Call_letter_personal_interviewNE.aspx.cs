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
public partial class MDLJobPortal2016_Call_letter_personal_interviewNE : System.Web.UI.Page
{
    biztbl_job_apply obj_job_apply = new biztbl_job_apply();
    jobportal objdal = new jobportal();
    IJob_User obj_JobUser = new Job_User();
    Job_Admin objAdmin = new Job_Admin();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                {
                    string NewDir = (Server.MapPath("") + "\\writereaddata\\" + DateTime.Now.ToString("yyyy-MMM-dd-HHmmss") + "pdf\\");
                    string date_now = DateTime.Now.ToString("yyyy-MMM-dd-HHmmss");
                    if (!Directory.Exists(NewDir))
                    {
                        // Create the directory.
                        Directory.CreateDirectory(NewDir);
                    }
                    string reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString().Trim());
                    string id = objdal.Decode(Request.QueryString["id"].ToString().Trim());
                    if (id != "" && reg_id!="")
                    {
                        int c = Call_letter(reg_id, id);
                        if (c == 0)
                        {
                            Response.Redirect("Dashboard.aspx");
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
    private int Call_letter(string reg_id, string id)
    {
        try
        {
            #region User Info 
            string Job_title = "";
            string Job_title_1 = "";
            string Advt_no = "";
            string Advt_no_1 = "";
            string Job_id = "";
            object[] insertdata = new object[5];
            insertdata[0] = reg_id;
            insertdata[1] = id;
            DataSet ds_Callletter = obj_JobUser.GetNEUserData_by_Regid_AND_JobId(insertdata);
            if (ds_Callletter.Tables[0].Rows.Count > 0)
            {
    
                if (!string.IsNullOrEmpty((ds_Callletter.Tables[0].Rows[0]["sh_PI"].ToString().Trim())))
                {
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Advertisement_no"].ToString().Trim()))
                    {
                        Advt_no_1 = ds_Callletter.Tables[0].Rows[0]["Advertisement_no"].ToString().Trim();
                        Advt_no = Advt_no_1.Replace("/", "");

                        lbl_advt_no.Text = lbl_advt_no_1.Text = lbl_advt_no_2.Text = Advt_no_1;
                    }
                    else
                    {
                        lbl_advt_no.Text = lbl_advt_no_1.Text = lbl_advt_no_2.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Job_title"].ToString().Trim()))
                    {
                        Job_title_1 = ds_Callletter.Tables[0].Rows[0]["Job_title"].ToString().Trim();
                        Job_title = Job_title_1.Replace("/", "");

                        lbl_job_post.Text = lbl_job_post_1.Text = Job_title_1;
                        lbl_job_post1.Text = lbl_job_post_1.Text = Job_title_1;
                    }
                    else
                    {
                        lbl_job_post.Text = lbl_job_post_1.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["first_name"].ToString().Trim()))
                    {
                        string Candidate_salutation = ds_Callletter.Tables[0].Rows[0]["salutation"].ToString().Trim();
                        string first_name = ds_Callletter.Tables[0].Rows[0]["first_name"].ToString().Trim();
                        string middle_name = ds_Callletter.Tables[0].Rows[0]["middle_name"].ToString().Trim();
                        string last_name = ds_Callletter.Tables[0].Rows[0]["last_name"].ToString().Trim();
                        string Candidate_full_name = first_name + " " + middle_name + " " + last_name;
                        lbl_candidate_full_name.Text = Candidate_full_name;

                        lblfname.Text = first_name + "                    ";
                        lblmiddlename.Text = middle_name + "                    ";
                        lbllastname.Text = last_name + "                    ";
                    }
                    else
                    {
                        lblfname.Text = lblmiddlename.Text = lbllastname.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["JobId"].ToString().Trim()))
                    {
                        Job_id = ds_Callletter.Tables[0].Rows[0]["JobId"].ToString().Trim();
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Category"].ToString().Trim()))
                    {
                        string Candidate_category = ds_Callletter.Tables[0].Rows[0]["Category"].ToString().Trim();
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["PI_date"].ToString().Trim()))
                    {
                        lbl_dt_call.Text = lbl_dt_interview.Text = ds_Callletter.Tables[0].Rows[0]["PI_date"].ToString().Trim();
                       
                    }
                    else
                    {
                        lbl_dt_call.Text = lbl_dt_interview.Text = "NA";
                    }

                
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["PI_venue"].ToString().Trim()))
                    {
                        //
                        lbl_venue.Text = ds_Callletter.Tables[0].Rows[0]["PI_venue"].ToString();
                        lbl_City.Text = ds_Callletter.Tables[0].Rows[0]["PI_City"].ToString();
                        lbl_venue_address_1.Text = ds_Callletter.Tables[0].Rows[0]["PI_street1"].ToString();
                        lbl_venue_address_2.Text = ds_Callletter.Tables[0].Rows[0]["PI_street2"].ToString();
                        lbl_venue_address_3.Text = ds_Callletter.Tables[0].Rows[0]["PI_street3"].ToString();
                        lbl_venue_address_4.Text = ds_Callletter.Tables[0].Rows[0]["PI_street4"].ToString();
                        //
                    }
                    else
                    {
                        lbl_venue_address_1.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["PI_time"].ToString().Trim()))
                    {
                        lbl_reporting_time.Text = ds_Callletter.Tables[0].Rows[0]["PI_time"].ToString().Trim();
                    }
                    else
                    {
                        lbl_reporting_time.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Job_reg_No"].ToString().Trim()))
                    {
                        lbluniqueRegiNo.Text = ds_Callletter.Tables[0].Rows[0]["Job_reg_No"].ToString().Trim();
                    }
                    else
                    {
                        lbluniqueRegiNo.Text = "NA";
                    }
                    //added
                    #region Bind Work Experince data

                    DataSet ds_WorkExperinceData = obj_JobUser.GetNE_User_Work_ExperienceData_by_Regid(objdal.Decode(Request.QueryString["reg_id"].ToString()));
                    if (ds_WorkExperinceData.Tables[0].Rows.Count > 0)
                    {
                        lblTotalDuration.Text = ds_WorkExperinceData.Tables[0].Rows[0]["Total_Duration"].ToString();
                        GvExperienceDetails.DataSource = ds_WorkExperinceData;
                        GvExperienceDetails.DataBind();
                    }
                    #endregion

                    #region Educational section
                    string Job_Id = objdal.Decode(Request.QueryString["id"].ToString());
                    DataSet ds_Educational = obj_JobUser.GetjobpostdatabyId(Job_Id);
                    if (ds_Educational.Tables[0].Rows.Count > 0)
                    {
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
                            tr_Apprentice.Visible = true;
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

                    #region SSC

                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["SSC_Course"].ToString()))
                    {
                        lbl_ssc_cource.Text = ds_Callletter.Tables[0].Rows[0]["SSC_Course"].ToString();
                    }
                    else
                    {
                        lbl_ssc_cource.Text = "NA";
                    }


                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["SSC_InstituteName"].ToString()))
                    {
                        lbl_ssc_institute.Text = ds_Callletter.Tables[0].Rows[0]["SSC_InstituteName"].ToString();
                        tr_SSC.Visible = true;
                    }
                    else
                    {
                        tr_SSC.Visible = false;
                    }

                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["SSC_YearPassing"].ToString()))
                    {
                        lbl_ssc_pass_date.Text = ds_Callletter.Tables[0].Rows[0]["SSC_YearPassing"].ToString();
                    }
                    else
                    {
                        lbl_ssc_pass_date.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["SSC_Subject"].ToString()))
                    {
                        lbl_ssc_subject.Text = ds_Callletter.Tables[0].Rows[0]["SSC_Subject"].ToString();
                    }
                    else
                    {
                        lbl_ssc_subject.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["SSC_Percentage"].ToString()))
                    {
                        lbl_ssc_per.Text = ds_Callletter.Tables[0].Rows[0]["SSC_Percentage"].ToString();
                    }
                    else
                    {
                        lbl_ssc_per.Text = "NA";
                    }


                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["SSC_Grade"].ToString()))
                    {
                        lbl_ssc_Class.Text = ds_Callletter.Tables[0].Rows[0]["SSC_Grade"].ToString();
                    }
                    else
                    {
                        lbl_ssc_Class.Text = "NA";
                    }
                    #endregion SSC

                    #region HSC

                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["HSC_Course"].ToString()))
                    {
                        lbl_hsc_Course.Text = ds_Callletter.Tables[0].Rows[0]["HSC_Course"].ToString();
                    }
                    else
                    {
                        lbl_hsc_Course.Text = "NA";
                    }

                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["HSC_InstituteName"].ToString()))
                    {
                        lbl_hsc_institute.Text = ds_Callletter.Tables[0].Rows[0]["HSC_InstituteName"].ToString();
                        tr_HSC.Visible = true;
                    }
                    else
                    {
                        tr_HSC.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["HSC_YearPassing"].ToString()))
                    {
                        lbl_hsc_pass_date.Text = ds_Callletter.Tables[0].Rows[0]["HSC_YearPassing"].ToString();
                    }
                    else
                    {
                        lbl_hsc_pass_date.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["HSC_Percentage"].ToString()))
                    {
                        lbl_hsc_per.Text = ds_Callletter.Tables[0].Rows[0]["HSC_Percentage"].ToString();
                    }
                    else
                    {
                        lbl_hsc_per.Text = "NA";
                    }

                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["HSC_Subject"].ToString()))
                    {
                        lbl_hsc_subject.Text = ds_Callletter.Tables[0].Rows[0]["HSC_Subject"].ToString();
                    }
                    else
                    {
                        lbl_hsc_subject.Text = "NA";
                    }

                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["HSC_Grade"].ToString()))
                    {
                        lbl_hsc_Class.Text = ds_Callletter.Tables[0].Rows[0]["HSC_Grade"].ToString();
                    }
                    else
                    {
                        lbl_hsc_Class.Text = "NA";
                    }


                    #endregion HSC

                    #region ITI

                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["ITI_Course"].ToString()))
                    {
                        lbl_ITI_course.Text = ds_Callletter.Tables[0].Rows[0]["ITI_Course"].ToString();
                        tr_ITI.Visible = true;
                    }
                    else
                    {
                        tr_ITI.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["ITI_InstituteName"].ToString()))
                    {
                        lbl_ITI_institute.Text = ds_Callletter.Tables[0].Rows[0]["ITI_InstituteName"].ToString();
                        tr_ITI.Visible = true;
                    }
                    else
                    {
                        lbl_ITI_institute.Text = "NA";
                        tr_ITI.Visible = false;
                    }

                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["ITI_YearPassing"].ToString()))
                    {
                        lbl_ITI_pass_date.Text = ds_Callletter.Tables[0].Rows[0]["ITI_YearPassing"].ToString();
                    }
                    else
                    {
                        lbl_ITI_pass_date.Text = "NA";
                    }

                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["ITI_Percentage"].ToString()))
                    {
                        lbl_ITI_per.Text = ds_Callletter.Tables[0].Rows[0]["ITI_Percentage"].ToString();
                    }
                    else
                    {
                        lbl_ITI_per.Text = "NA";
                    }

                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["ITI_Subject"].ToString()))
                    {
                        lbl_ITI_subject.Text = ds_Callletter.Tables[0].Rows[0]["ITI_Subject"].ToString();
                    }
                    else
                    {
                        lbl_ITI_subject.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["ITI_Grade"].ToString()))
                    {
                        lbl_ITI_Class.Text = ds_Callletter.Tables[0].Rows[0]["ITI_Grade"].ToString();
                    }
                    else
                    {
                        lbl_ITI_Class.Text = "NA";
                    }

                    #endregion ITI

                    #region Apprentice


                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Apprentice_Course"].ToString()))
                    {
                        lbl_Appretice_Course.Text = ds_Callletter.Tables[0].Rows[0]["Apprentice_Course"].ToString();
                        tr_Apprentice.Visible = true;
                        tr_Apprentice.Visible = false;
                    }
                    else
                    {
                        lbl_Appretice_Course.Text = "NA";
                    }

                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Apprentice_InstituteName"].ToString()))
                    {
                        lbl_Apprentice_institute.Text = ds_Callletter.Tables[0].Rows[0]["Apprentice_InstituteName"].ToString();

                        tr_Apprentice.Visible = true;
                    }
                    else
                    {
                        tr_Apprentice.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Apprentice_YearPassing"].ToString()))
                    {
                        lbl_Apprentice_pass_date.Text = ds_Callletter.Tables[0].Rows[0]["Apprentice_YearPassing"].ToString();
                    }
                    else
                    {
                        lbl_Apprentice_pass_date.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Apprentice_Percentage"].ToString()))
                    {
                        lbl_Apprentice_per.Text = ds_Callletter.Tables[0].Rows[0]["Apprentice_Percentage"].ToString();
                    }
                    else
                    {
                        lbl_Apprentice_per.Text = "NA";
                    }

                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Apprentice_Subject"].ToString()))
                    {
                        lbl_Apprentice_subject.Text = ds_Callletter.Tables[0].Rows[0]["Apprentice_Subject"].ToString();
                    }
                    else
                    {
                        lbl_Apprentice_subject.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Apprentice_Grade"].ToString()))
                    {
                        lbl_Apprentice_Class.Text = ds_Callletter.Tables[0].Rows[0]["Apprentice_Grade"].ToString();
                    }
                    else
                    {
                        lbl_Apprentice_Class.Text = "NA";
                    }

                    #endregion Apprentice

                    #region Diploma
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Diploma_No_Of_Sem"].ToString()))
                    {
                        lbl_Diploma_No_Of_Sem.Text = ds_Callletter.Tables[0].Rows[0]["Diploma_No_Of_Sem"].ToString();
                        if (ds_Callletter.Tables[0].Rows[0]["Diploma_No_Of_Sem"].ToString() == "4")
                        {
                            tr_Sem5.Visible = false;
                            tr_Sem6.Visible = false;
                        }
                    }
                    else
                    {
                        tbl_Diploma.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Diploma_Course"].ToString()))
                    {
                        lbl_Diploma_Course.Text = ds_Callletter.Tables[0].Rows[0]["Diploma_Course"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Diploma_InstituteName"].ToString()))
                    {
                        lbl_Diploma_InstituteName.Text = ds_Callletter.Tables[0].Rows[0]["Diploma_InstituteName"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Diploma_YearPassing"].ToString()))
                    {
                        lbl_Diploma_YearPassing.Text = ds_Callletter.Tables[0].Rows[0]["Diploma_YearPassing"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Diploma_Percentage"].ToString()))
                    {
                        lbl_Diploma_Percentage.Text = ds_Callletter.Tables[0].Rows[0]["Diploma_Percentage"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Diploma_Grade"].ToString()))
                    {
                        lbl_Diploma_Class.Text = ds_Callletter.Tables[0].Rows[0]["Diploma_Grade"].ToString();
                    }
                    else
                    {
                        lbl_Diploma_Class.Text = "NA";
                    }

                    DataSet dsDiplomaMarks = obj_JobUser.Get_User_DiplomaMarks_NE(objdal.Decode(Request.QueryString["reg_id"].ToString()));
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
                        }
                    }

                    #endregion Diploma

                    #region Other



                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Other_Course"].ToString()))
                    {
                        lbl_others_Course.Text = ds_Callletter.Tables[0].Rows[0]["Other_Course"].ToString();
                        tr_Other.Visible = true;
                    }
                    else
                    {
                        tr_Other.Visible = false;
                    }

                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Other_InstituteName"].ToString()))
                    {
                        lbl_others__institute.Text = ds_Callletter.Tables[0].Rows[0]["Other_InstituteName"].ToString();
                        tr_Other.Visible = true;
                    }
                    else
                    {
                        tr_Other.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Other_YearPassing"].ToString()))
                    {
                        lbl_others_pass_date.Text = ds_Callletter.Tables[0].Rows[0]["Other_YearPassing"].ToString();
                    }
                    else
                    {
                        lbl_others_pass_date.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Other_Percentage"].ToString()))
                    {
                        lbl_others_per.Text = ds_Callletter.Tables[0].Rows[0]["Other_Percentage"].ToString();
                    }
                    else
                    {
                        lbl_others_per.Text = "NA";
                    }

                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Other_Subject"].ToString()))
                    {
                        lbl_others_subject.Text = ds_Callletter.Tables[0].Rows[0]["Other_Subject"].ToString();
                    }
                    else
                    {
                        lbl_others_subject.Text = "NA";
                    }

                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Other_Grade"].ToString()))
                    {
                        lbl_others_Class.Text = ds_Callletter.Tables[0].Rows[0]["Other_Grade"].ToString();
                    }
                    else
                    {
                        lbl_others_Class.Text = "NA";
                    }

                    #endregion other

                    #region Degree

                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Degree_No_Of_Sem"].ToString()))
                    {
                        lbl_Degree_No_Of_Sem.Text = ds_Callletter.Tables[0].Rows[0]["Degree_No_Of_Sem"].ToString();

                        if (ds_Callletter.Tables[0].Rows[0]["Degree_No_Of_Sem"].ToString() == "6")
                        {
                            tr_Degree_Sem7.Visible = false;
                            tr_Degree_Sem8.Visible = false;
                        }
                    }
                    else
                    {
                        tbl_Degree.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Degree_Name"].ToString()))
                    {
                        lbl_Degree_Course_Name.Text = ds_Callletter.Tables[0].Rows[0]["Degree_Name"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Degree_Specialization_Name"].ToString()))
                    {
                        lbl_Specialization_Name.Text = ds_Callletter.Tables[0].Rows[0]["Degree_Specialization_Name"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Degree_InstituteName"].ToString()))
                    {
                        lbl_Degree_InstituteName.Text = ds_Callletter.Tables[0].Rows[0]["Degree_InstituteName"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Degree_YearPassing"].ToString()))
                    {
                        lbl_Degree_YearPassing.Text = ds_Callletter.Tables[0].Rows[0]["Degree_YearPassing"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Degree_Percentage"].ToString()))
                    {
                        lbl_Degree_Percentage.Text = ds_Callletter.Tables[0].Rows[0]["Degree_Percentage"].ToString();
                    }

                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Degree_Grade"].ToString()))
                    {
                        lbl_Degree_Class.Text = ds_Callletter.Tables[0].Rows[0]["Degree_Grade"].ToString();
                    }
                    else
                    {
                        lbl_Degree_Class.Text = "NA";
                    }

                    DataSet dsDegreeMarks = obj_JobUser.Get_User_DegreeMarks_NE(objdal.Decode(Request.QueryString["reg_id"].ToString()));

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


                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Other_academic_info"].ToString()))
                    {
                        lbl_edu_qua_other.Text = ds_Callletter.Tables[0].Rows[0]["Other_academic_info"].ToString();
                        divAcademic_OtherInfo.Visible = true;
                    }
                    else
                    {
                        divAcademic_OtherInfo.Visible = false;
                    }
                }
            }
            else
            {
                return 0;
            }


            #endregion
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return 1;
    }
    class _events : PdfPageEventHelper
    {
        PdfContentByte pdfContent;
        public override void OnEndPage(PdfWriter writer, Document document)
        {
            try
            {
                string imageFilePath_mdl = HttpRuntime.AppDomainAppPath + "\\images\\mdl_logo.png";
                iTextSharp.text.Image mdl_jpg = iTextSharp.text.Image.GetInstance(imageFilePath_mdl);
                //Resize image depend upon your need
                mdl_jpg.ScaleAbsolute(367, 116);

                //Create PdfTable object
                PdfPTable pdfTab = new PdfPTable(1);
                //PdfPTable pdfTab1 = new PdfPTable(1);
                //We will have to create separate cells to include image logo and 2 separate strings
                PdfPCell pdfCell1 = new PdfPCell(mdl_jpg);

                pdfCell1.HorizontalAlignment = Element.ALIGN_CENTER;

                pdfCell1.Border = 0;

                //add all three cells into PdfTable
                pdfTab.AddCell(pdfCell1);

                pdfTab.TotalWidth = document.PageSize.Width - 20;

                pdfTab.WriteSelectedRows(0, -1, 10, document.PageSize.Height - 22, writer.DirectContent);

                pdfContent = writer.DirectContent;

            }
            catch (Exception ex)
            {
                return;
            }
        }

    }
    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        //required to avoid the runtime error "  
        //Control 'GridView1' of type 'GridView' must be placed inside a form tag with runat=server."  
    }
    protected void GvExperienceDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
                    || e.Row.RowState == DataControlRowState.Normal
                    || e.Row.RowState == DataControlRowState.Selected))
            {
                Label txt_TypeofCompany = (Label)e.Row.FindControl("txt_TypeofCompany");
                DataSet ds = obj_JobUser.GetCompany_TypeByID(txt_TypeofCompany.Text);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    txt_TypeofCompany.Text = ds.Tables[0].Rows[0]["company_Type"].ToString().Trim();
                }
                else
                {
                    txt_TypeofCompany.Text = "NA";
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
}