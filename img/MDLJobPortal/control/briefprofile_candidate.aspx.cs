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

public partial class MDLJobPortal2016_control_briefprofile_candidate : JobPortalAdminSession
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
                        str.Append(" <table border=\"1\" cellpadding=\"5\" cellspacing=\"5\" width=\"830\" align=\"center\">  <tr>");
                        str.Append(" <th>Registration No.</th>");
                        str.Append(" <th>Candidate&rsquo;s Name</th>");
                        str.Append(" <th>Category</th>");
                        str.Append(" <th>Date of Birth</th>");
                        str.Append(" <th>Highest Education</th>");
                        str.Append(" <th>Year of Passing</th>");
                        str.Append(" <th>Institute</th>  </tr> <tr>");

                        str.Append(" <td>" + ds.Tables[0].Rows[i]["Job_reg_No"].ToString() + "</td>");
                        str.Append(" <td>" + ds.Tables[0].Rows[i]["salutation"].ToString() + " " + ds.Tables[0].Rows[i]["first_name"].ToString() + " " + ds.Tables[0].Rows[i]["Father_First_Name"].ToString() + " " + ds.Tables[0].Rows[i]["last_name"].ToString() + "</td>");
                        str.Append(" <td>" + ds.Tables[0].Rows[i]["Category"].ToString() + "</td>");
                        str.Append(" <td>" + ds.Tables[0].Rows[i]["date_of_birth"].ToString() + "</td>");

                        string EducationType = "";
                        string HigherEducation = "";
                        string Institute = "";
                        string pass_date = "";


                        // lbl_edu_qua_other.Text = ds_jobApply.Tables[0].Rows[0]["academic_info"].ToString();

                        #region Higher Education

                        object[] insertdata = new object[5];
                        insertdata[0] = ds.Tables[0].Rows[i]["reg_Id"].ToString();
                        insertdata[1] = objdal.Decode(Request.QueryString["id"]);

                        DataSet ds_jobApply = obj_JobUser.GetUserData_by_Regid_AND_JobId(insertdata);
                        if (ds_jobApply.Tables[0].Rows.Count > 0)
                        {
                            if ((ds_jobApply.Tables[0].Rows[0]["post_graduation_pass_date"].ToString() != "") && (ds_jobApply.Tables[0].Rows[0]["post_graduation_name"].ToString()!=""))
                            {
                                //
                                string[] date = ds_jobApply.Tables[0].Rows[0]["post_graduation_pass_date"].ToString().Split('/');
                                if (date[2].ToString() != "1900")
                                {

                                    string degreeid = ds_jobApply.Tables[0].Rows[0]["post_graduation_name"].ToString();
                                    DataSet ds_DegreeName = obj_JobUser.GetDegreeName(degreeid);
                                    if (ds_DegreeName.Tables[0].Rows.Count > 0)
                                    {
                                        EducationType = "Post Graduation";
                                        HigherEducation = ds_DegreeName.Tables[0].Rows[0]["Degree_name"].ToString();
                                        Institute = ds_jobApply.Tables[0].Rows[0]["PG_InstituteName"].ToString();
                                        pass_date = ds_jobApply.Tables[0].Rows[0]["post_graduation_pass_date"].ToString();
                                    }

                                }
                                //

                            }
                            else if ((ds_jobApply.Tables[0].Rows[0]["graduation_pass_date"].ToString() != "") && (ds_jobApply.Tables[0].Rows[0]["graduation_name"].ToString()!=""))
                            {
                                string[] date = ds_jobApply.Tables[0].Rows[0]["graduation_pass_date"].ToString().Split('/');
                                if (date[2].ToString() != "1900")
                                {
                                    string PGId = ds_jobApply.Tables[0].Rows[0]["graduation_name"].ToString();
                                    DataSet ds_PGIdName = obj_JobUser.GetDegreeName(PGId);
                                    if (ds_PGIdName.Tables[0].Rows.Count > 0)
                                    {
                                        EducationType = "Graduation";
                                        HigherEducation = ds_PGIdName.Tables[0].Rows[0]["Degree_name"].ToString();
                                        Institute = ds_jobApply.Tables[0].Rows[0]["UG_InstituteName"].ToString();
                                        pass_date = ds_jobApply.Tables[0].Rows[0]["graduation_pass_date"].ToString();
                                    }
                                }
                            }
                            else if ((ds_jobApply.Tables[0].Rows[0]["diploma_pass_date"].ToString() != "") && (ds.Tables[0].Rows[0]["Diploma_name"].ToString()!=""))
                            {
                                string[] date = ds_jobApply.Tables[0].Rows[0]["diploma_pass_date"].ToString().Split('/');
                                if (date[2].ToString() != "1900")
                                {
                                    EducationType = "Diploma";
                                    HigherEducation = ds.Tables[0].Rows[0]["Diploma_name"].ToString();
                                    Institute = ds_jobApply.Tables[0].Rows[0]["Diploma_InstituteName"].ToString();
                                    pass_date = ds_jobApply.Tables[0].Rows[0]["diploma_pass_date"].ToString();
                                }
                            }
                            else if (ds_jobApply.Tables[0].Rows[0]["hsc_pass_date"].ToString() != "")
                            {
                                string[] date = ds_jobApply.Tables[0].Rows[0]["hsc_pass_date"].ToString().Split('/');
                                if (date[2].ToString() != "1900")
                                {
                                    EducationType = "HSC";
                                    HigherEducation = "";
                                    Institute = ds_jobApply.Tables[0].Rows[0]["HSC_InstituteName"].ToString();
                                    pass_date = ds_jobApply.Tables[0].Rows[0]["hsc_pass_date"].ToString();
                                }
                            }
                            else if (ds_jobApply.Tables[0].Rows[0]["ssc_pass_date"].ToString() != "")
                            {
                                string[] date = ds_jobApply.Tables[0].Rows[0]["ssc_pass_date"].ToString().Split('/');
                                if (date[2].ToString() != "1900")
                                {
                                    EducationType = "SSC";
                                    HigherEducation = "";
                                    Institute = ds_jobApply.Tables[0].Rows[0]["SSC_InstituteName"].ToString();
                                    pass_date = ds_jobApply.Tables[0].Rows[0]["ssc_pass_date"].ToString();
                                }
                            }
                        }

                        #endregion

                        str.Append(" <td>" + EducationType + " " + HigherEducation + "</td>");
                        str.Append(" <td>" + pass_date + "</td>");
                        str.Append(" <td>" + Institute + "</td></tr>");

                        str.Append("</table>  <br />");


                        DataSet ds_WorkExperinceData = obj_JobUser.GetWorkExperinceDataByReg_id(ds.Tables[0].Rows[i]["reg_Id"].ToString());
                        if (ds_WorkExperinceData.Tables[0].Rows.Count > 0)
                        {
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