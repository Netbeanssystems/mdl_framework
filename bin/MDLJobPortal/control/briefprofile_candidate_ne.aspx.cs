using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Com.MDL.Services;
using System.Text;
using ServiceProvider;
public partial class MDLJobPortal2016_control_briefprofile_candidate_ne : JobPortalAdminSession
{
    jobportal objdal = new jobportal();
    Job_Admin objAdmin = new Job_Admin();
    IJob_User obj_JobUser = new Job_User();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                string Where = "  Where  ";
                Where += " tbl_Job_Applicants.Id='" + objdal.Decode(Request.QueryString["id"]) + "' AND ";
                Where += " tbl_Job_Applicants.Status='APP' AND  ";
                Where += " tbl_Job_Applicants.Del_Sts='N'  AND ";
                Where += " tbl_Job_Applicants.sh_PI='Y' AND ";
                Where += " tbl_Job_Applicants.sh_wt='Y' AND ";
                Where += " tbl_Job_Applicants.IsAccepted='Y'  ";

                DataSet ds = objAdmin.GetApplicantFeesDetails(Where);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    lblJobTitle.Text = ds.Tables[0].Rows[0]["Job_title"].ToString();
                    lblJobTitle1.Text = ds.Tables[0].Rows[0]["Job_title"].ToString();

                    StringBuilder str = new StringBuilder();
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        str.Append(" <table border=\"1\" border=\"1\" cellpadding=\"5\" cellspacing=\"5\" width=\"830\" align=\"center\">  <tr>");
                        str.Append(" <th>Registration No.</th>");
                        str.Append(" <th>Candidate&rsquo;s Name</th>");
                        str.Append(" <th>Category</th>");
                        str.Append(" <th>Date of Birth</th></tr> <tr>");

                        str.Append(" <td>" + ds.Tables[0].Rows[i]["Job_reg_No"].ToString() + "</td>");
                        str.Append(" <td>" + ds.Tables[0].Rows[i]["salutation"].ToString() + " " + ds.Tables[0].Rows[i]["first_name"].ToString() + " " + ds.Tables[0].Rows[i]["Father_First_Name"].ToString() + " " + ds.Tables[0].Rows[i]["last_name"].ToString() + "</td>");
                        str.Append(" <td>" + ds.Tables[0].Rows[i]["Category"].ToString() + "</td>");
                        str.Append(" <td>" + ds.Tables[0].Rows[i]["date_of_birth"].ToString() + "</td> </tr>");

                        str.Append("</table> ");


                        //Educational Details

                        object[] insertdata = new object[5];
                        insertdata[0] = ds.Tables[0].Rows[i]["reg_Id"].ToString();
                        insertdata[1] = objdal.Decode(Request.QueryString["id"]);

                        DataSet ds_jobApply = obj_JobUser.GetNEUserData_by_Regid_AND_JobId(insertdata);
                        if (ds_jobApply.Tables[0].Rows.Count > 0)
                        {
                            str.Append("<h4> Educational Details</h4>");
                            str.Append(" <table border=\"1\" border=\"1\" cellpadding=\"5\" cellspacing=\"5\" width=\"830\" align=\"center\">  <tr>");
                            str.Append(" <th>Exam Passed</th>");
                            str.Append(" <th>Course.</th>");
                            str.Append(" <th>Name of Institute</th>");
                            str.Append(" <th>Year of Passing</th>");
                            str.Append(" <th>Subject</th>");
                            str.Append(" <th> % of marks</th>");
                            str.Append(" <th> Class/Div </th></tr> ");
                            #region 10 th 
                            if (ds_jobApply.Tables[0].Rows[0]["SSC_InstituteName"].ToString()!="")
                            {
                                str.Append(" <tr> ");
                                str.Append(" <td> VIII/ SSC/Army Class I or equivalent </td>");
                                str.Append(" <td>" + ds_jobApply.Tables[0].Rows[0]["SSC_Course"].ToString() + "</td>");
                                str.Append(" <td>" + ds_jobApply.Tables[0].Rows[0]["SSC_InstituteName"].ToString() + "</td>");
                                str.Append(" <td>" + ds_jobApply.Tables[0].Rows[0]["SSC_YearPassing"].ToString() + "</td>");
                                str.Append(" <td>" + ds_jobApply.Tables[0].Rows[0]["SSC_Subject"].ToString() + "</td>");
                                str.Append(" <td>" + ds_jobApply.Tables[0].Rows[0]["SSC_Percentage"].ToString() + "</td>");

                                string ssc_gradeId = ds_jobApply.Tables[0].Rows[0]["SSC_Class"].ToString();
                                DataSet ds_ssc_gradeName = obj_JobUser.GetGradeName(ssc_gradeId);
                                if (ds_ssc_gradeName.Tables[0].Rows.Count > 0)
                                {
                                    if (!string.IsNullOrEmpty(ds_ssc_gradeName.Tables[0].Rows[0]["Grade"].ToString()))
                                    {
                                        str.Append(" <td>" + ds_ssc_gradeName.Tables[0].Rows[0]["Grade"].ToString() + "</td>");
                                    }
                                }
                                str.Append(" </tr> ");
                            }
                            #endregion 10 th
                            #region 12 th 
                            if (ds_jobApply.Tables[0].Rows[0]["HSC_InstituteName"].ToString() != "")
                            {
                                str.Append(" <tr> ");
                                str.Append(" <td> HSC/12th </td>");
                                str.Append(" <td>" + ds_jobApply.Tables[0].Rows[0]["HSC_Course"].ToString() + "</td>");
                                str.Append(" <td>" + ds_jobApply.Tables[0].Rows[0]["HSC_InstituteName"].ToString() + "</td>");
                                str.Append(" <td>" + ds_jobApply.Tables[0].Rows[0]["HSC_YearPassing"].ToString() + "</td>");
                                str.Append(" <td>" + ds_jobApply.Tables[0].Rows[0]["HSC_Subject"].ToString() + "</td>");
                                str.Append(" <td>" + ds_jobApply.Tables[0].Rows[0]["HSC_Percentage"].ToString() + "</td>");

                                string HHC_gradeId = ds_jobApply.Tables[0].Rows[0]["HSC_Class"].ToString();
                                DataSet ds_HHC_gradeName = obj_JobUser.GetGradeName(HHC_gradeId);
                                if (ds_HHC_gradeName.Tables[0].Rows.Count > 0)
                                {
                                    if (!string.IsNullOrEmpty(ds_HHC_gradeName.Tables[0].Rows[0]["Grade"].ToString()))
                                    {
                                        str.Append(" <td>" + ds_HHC_gradeName.Tables[0].Rows[0]["Grade"].ToString() + "</td>");
                                    }
                                }

                                str.Append(" </tr> ");
                            }
                            #endregion 12 th
                            #region ITI 
                            if (ds_jobApply.Tables[0].Rows[0]["ITI_InstituteName"].ToString() != "")
                            {
                                str.Append(" <tr> ");
                                str.Append(" <td> ITI  </td>");
                                str.Append(" <td>" + ds_jobApply.Tables[0].Rows[0]["ITI_Course"].ToString() + "</td>");
                                str.Append(" <td>" + ds_jobApply.Tables[0].Rows[0]["ITI_InstituteName"].ToString() + "</td>");
                                str.Append(" <td>" + ds_jobApply.Tables[0].Rows[0]["ITI_YearPassing"].ToString() + "</td>");
                                str.Append(" <td>" + ds_jobApply.Tables[0].Rows[0]["ITI_Subject"].ToString() + "</td>");
                                str.Append(" <td>" + ds_jobApply.Tables[0].Rows[0]["ITI_Percentage"].ToString() + "</td>");
                                string ITI_Class = ds_jobApply.Tables[0].Rows[0]["ITI_Class"].ToString();
                                DataSet ds_ITI_Class = obj_JobUser.GetGradeName(ITI_Class);
                                if (ds_ITI_Class.Tables[0].Rows.Count > 0)
                                {
                                    if (!string.IsNullOrEmpty(ds_ITI_Class.Tables[0].Rows[0]["Grade"].ToString()))
                                    {
                                        str.Append(" <td>" + ds_ITI_Class.Tables[0].Rows[0]["Grade"].ToString() + "</td>");

                                    }
                                }

                                str.Append(" </tr> ");
                            }
                            #endregion ITI 
                            #region Apprenticeship-NAC 
                            if (ds_jobApply.Tables[0].Rows[0]["Apprentice_InstituteName"].ToString() != "")
                            {
                                str.Append(" <tr> ");
                                str.Append(" <td> Apprenticeship-NAC </td>");
                                str.Append(" <td>" + ds_jobApply.Tables[0].Rows[0]["Apprentice_Course"].ToString() + "</td>");
                                str.Append(" <td>" + ds_jobApply.Tables[0].Rows[0]["Apprentice_InstituteName"].ToString() + "</td>");
                                str.Append(" <td>" + ds_jobApply.Tables[0].Rows[0]["Apprentice_YearPassing"].ToString() + "</td>");
                                str.Append(" <td>" + ds_jobApply.Tables[0].Rows[0]["Apprentice_Subject"].ToString() + "</td>");
                                str.Append(" <td>" + ds_jobApply.Tables[0].Rows[0]["Apprentice_Percentage"].ToString() + "</td>");

                                string Apprentice_Class = ds_jobApply.Tables[0].Rows[0]["Apprentice_Class"].ToString();
                                DataSet ds_Apprentice_Class = obj_JobUser.GetGradeName(Apprentice_Class);
                                if (ds_Apprentice_Class.Tables[0].Rows.Count > 0)
                                {
                                    if (!string.IsNullOrEmpty(ds_Apprentice_Class.Tables[0].Rows[0]["Grade"].ToString()))
                                    {
                                        str.Append(" <td>" + ds_Apprentice_Class.Tables[0].Rows[0]["Grade"].ToString() + "</td>");

                                    }
                                }

                                str.Append(" </tr> ");
                            }
                            #endregion Apprenticeship-NAC 
                            #region Diploma/Degree

                            if (ds_jobApply.Tables[0].Rows[0]["Diploma_InstituteName"].ToString() != "")
                            {
                                str.Append(" <tr> ");
                                str.Append(" <td>" + ds_jobApply.Tables[0].Rows[0]["Diploma_Course"].ToString() + "</td>");
                                str.Append(" <td>" + ds_jobApply.Tables[0].Rows[0]["Diploma_InstituteName"].ToString() + "</td>");
                                str.Append(" <td>" + ds_jobApply.Tables[0].Rows[0]["Diploma_YearPassing"].ToString() + "</td>");
                                str.Append(" <td>" + ds_jobApply.Tables[0].Rows[0]["Diploma_Subject"].ToString() + "</td>");
                                str.Append(" <td>" + ds_jobApply.Tables[0].Rows[0]["Diploma_Percentage"].ToString() + "</td>");
                                string Diploma_Class = ds_jobApply.Tables[0].Rows[0]["Diploma_Class"].ToString();
                                DataSet ds_diploma_gradeName = obj_JobUser.GetGradeName(Diploma_Class);
                                if (ds_diploma_gradeName.Tables[0].Rows.Count > 0)
                                {
                                    if (!string.IsNullOrEmpty(ds_diploma_gradeName.Tables[0].Rows[0]["Grade"].ToString()))
                                    {
                                        str.Append(" <td>" + ds_diploma_gradeName.Tables[0].Rows[0]["Grade"].ToString() + "</td>");
                                    }
                                }

                                str.Append(" </tr> ");
                            }
                            #endregion  Diploma/Degree
                            #region Other
                            if (ds_jobApply.Tables[0].Rows[0]["Other_InstituteName"].ToString() != "")
                            {
                                str.Append(" <tr> ");
                                str.Append(" <td>" + ds_jobApply.Tables[0].Rows[0]["Other_Course"].ToString() + "</td>");
                                str.Append(" <td>" + ds_jobApply.Tables[0].Rows[0]["Other_InstituteName"].ToString() + "</td>");
                                str.Append(" <td>" + ds_jobApply.Tables[0].Rows[0]["Other_YearPassing"].ToString() + "</td>");
                                str.Append(" <td>" + ds_jobApply.Tables[0].Rows[0]["Other_Subject"].ToString() + "</td>");
                                str.Append(" <td>" + ds_jobApply.Tables[0].Rows[0]["Other_Percentage"].ToString() + "</td>");
                                string others_gradeid = ds_jobApply.Tables[0].Rows[0]["Other_Class"].ToString();
                                DataSet ds_others_gradeName = obj_JobUser.GetGradeName(others_gradeid);
                                if (ds_others_gradeName.Tables[0].Rows.Count > 0)
                                {
                                    if (!string.IsNullOrEmpty(ds_others_gradeName.Tables[0].Rows[0]["Grade"].ToString()))
                                    {
                                        str.Append(" <td>" + ds_others_gradeName.Tables[0].Rows[0]["Grade"].ToString() + "</td>");
                                    }
                                }
                                str.Append(" </tr> ");
                            }

                            #endregion Other
                            str.Append("</table> ");
                        }

                        str.Append(" <table border=\"1\" border=\"1\" cellpadding=\"5\" cellspacing=\"5\" width=\"830\" align=\"center\">  <tr>");

                        DataSet ds_WorkExperinceData = obj_JobUser.GetWorkExperinceDataByReg_id(ds.Tables[0].Rows[i]["reg_Id"].ToString());
                        if (ds_WorkExperinceData.Tables[0].Rows.Count > 0)
                        {
                            str.Append("<h4> Work Experince Details</h4>");

                            str.Append("<table border=\"1\" border=\"1\" cellpadding=\"5\" cellspacing=\"5\" width=\"830\" align=\"center\">  <tr>");
                            str.Append(" <th>Company Name.</th>");
                            str.Append(" <th>Designation</th>");
                            str.Append(" <th>From</th>");
                            str.Append(" <th>To</th>");
                            str.Append(" <th>Job Profile</th>  </tr> ");


                            for (int j = 0; j < ds_WorkExperinceData.Tables[0].Rows.Count; j++)
                            {
                                str.Append(" <tr>");

                                str.Append(" <td>" + ds_WorkExperinceData.Tables[0].Rows[j]["Company_Name"].ToString() + "</td>");
                                str.Append(" <td>" + ds_WorkExperinceData.Tables[0].Rows[j]["Designation"].ToString() + "</td>");
                                str.Append(" <td>" + ds_WorkExperinceData.Tables[0].Rows[j]["Working_From"].ToString() + "</td>");
                                str.Append(" <td>" + ds_WorkExperinceData.Tables[0].Rows[j]["Working_till"].ToString() + "</td>");
                                str.Append(" <td>" + ds_WorkExperinceData.Tables[0].Rows[j]["Job_Profile"].ToString() + "</td>");

                                str.Append(" </tr>");
                            }

                            str.Append("</table> ");
                            str.Append("<hr />");
                        }

                    }
                    ltAplicantInfo.Text = str.ToString();
                }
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
}