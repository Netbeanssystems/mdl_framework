using System;
using System.Data;
using System.Web.UI;
using Com.MDL.Services;
using System.Text;
using ServiceProvider;

public partial class MDLApprentice_control_briefprofile_candidate : ApprenticePortalAdminSession
{
    jobportal objdal = new jobportal();
    IApp_User objApp = new App_User();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                string Where = "  Where  ";
                Where += " tbl_App_Job_Applicants.Id='" + objdal.Decode(Request.QueryString["id"]) + "' AND ";
                Where += " tbl_App_Job_Applicants.Status='APP' AND  ";
                Where += " tbl_App_Job_Applicants.Del_Sts='N'  AND ";
                Where += " tbl_App_Job_Applicants.sh_PI='Y' AND ";
                Where += " tbl_App_Job_Applicants.sh_wt='Y' AND ";
                Where += " tbl_App_Job_Applicants.IsAccepted='Y'  ";
                DataSet ds = objApp.App_GetApplicantFeesDetails(Where);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    lblJobTitle.Text = ds.Tables[0].Rows[0]["Job_title"].ToString();
                    lblJobTitle1.Text = ds.Tables[0].Rows[0]["Job_title"].ToString();

                    StringBuilder str = new StringBuilder();

                    str.Append(" <table border=\"1\" cellpadding=\"5\" cellspacing=\"5\" width=\"830\" align=\"center\">  <tr>");
                    str.Append(" <th>Registration No.</th>");
                    str.Append(" <th>Candidate&rsquo;s Name</th>");
                    str.Append(" <th>Category</th>");
                    str.Append(" <th>Date of Birth</th>");
                    str.Append(" <th>Name of exam / course</th>");
                    str.Append(" <th>Name of Institute</th>");
                    str.Append(" <th>Year of Admission</th>");
                    str.Append(" <th>Year of Passing</th>");
                    str.Append(" <th>Subject / Trade for ITI </th>");
                    str.Append(" <th>Percentage of Marks</th>");
                    str.Append(" <th>Type of Course</th>");
                    str.Append(" <th>Class / Div</th>");
                    str.Append(" <th>Whether Passed in first attempt</th>  </tr> <tr>");
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {

                        string Nameofexam = "";
                        string NameofInstitute = "";
                        string YearofAdmission = "";
                        string YearofPassing = "";
                        string SubjectTrade = "";
                        string PercentageofMarks = "";
                        string TypeofCourse = "";
                        string ClassDiv = "";
                        string Attempt = "";

                        str.Append("<tr>");
                        str.Append(" <td>" + ds.Tables[0].Rows[i]["Job_reg_No"].ToString() + "</td>");
                        str.Append(" <td>" + ds.Tables[0].Rows[i]["salutation"].ToString() + " " + ds.Tables[0].Rows[i]["first_name"].ToString() + " " + ds.Tables[0].Rows[i]["Father_First_Name"].ToString() + " " + ds.Tables[0].Rows[i]["last_name"].ToString() + "</td>");
                        str.Append(" <td>" + ds.Tables[0].Rows[i]["Category"].ToString() + "</td>");
                        str.Append(" <td>" + ds.Tables[0].Rows[i]["date_of_birth"].ToString() + "</td>");

                        DataSet dsEdu_WorkExp = objApp.App_GET_EduacationalData(ds.Tables[0].Rows[i]["reg_id"].ToString());

                        if (ds.Tables[0].Rows[i]["GroupId"].ToString() == "1")
                        {
                            Nameofexam = "SSC";
                            NameofInstitute = dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Institute"].ToString();
     
                            SubjectTrade = dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Trade"].ToString();
                            PercentageofMarks = dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Marks"].ToString();
                            TypeofCourse = dsEdu_WorkExp.Tables[0].Rows[0]["SSC_TypeCourse"].ToString();
                            ClassDiv = dsEdu_WorkExp.Tables[0].Rows[0]["SSC_graduationGrade"].ToString();
                            Attempt = dsEdu_WorkExp.Tables[0].Rows[0]["SSC_PassedAttempt"].ToString();
                            if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Admission"].ToString()) && !dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Admission"].ToString().Contains("1900"))
                            {
                                YearofAdmission = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Admission"].ToString()).ToString("dd/MM/yyyy");
                            }
                            else
                            {
                                YearofAdmission = "NA";
                            }
                            if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Passing"].ToString()) && !dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Passing"].ToString().Contains("1900"))
                            {
                                YearofPassing = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Passing"].ToString()).ToString("dd/MM/yyyy");
                            }
                            else
                            {
                                YearofPassing = "NA";
                            }
                        }
                        else if (ds.Tables[0].Rows[i]["GroupId"].ToString() == "2")
                        {
                            Nameofexam = "I.T.I";
                            NameofInstitute = dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Institute"].ToString();
                            SubjectTrade = dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Trade"].ToString();
                            PercentageofMarks = dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Marks"].ToString();
                            TypeofCourse = dsEdu_WorkExp.Tables[0].Rows[0]["ITI_TypeCourse"].ToString();
                            ClassDiv = dsEdu_WorkExp.Tables[0].Rows[0]["ITI_graduationGrade"].ToString();
                            Attempt = dsEdu_WorkExp.Tables[0].Rows[0]["ITI_PassedAttempt"].ToString();

                            if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Admission"].ToString()) && !dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Admission"].ToString().Contains("1900"))
                            {
                                YearofAdmission = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Admission"].ToString()).ToString("dd/MM/yyyy");
                            }
                            else
                            {
                                YearofAdmission = "NA";
                            }
                            if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Passing"].ToString()) && !dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Passing"].ToString().Contains("1900"))
                            {
                                YearofPassing = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Passing"].ToString()).ToString("dd/MM/yyyy");
                            }
                            else
                            {
                                YearofPassing = "NA";
                            }
                           
                        }
                        else if (ds.Tables[0].Rows[i]["GroupId"].ToString() == "3")
                        {
                            Nameofexam = "VIII";
                            NameofInstitute = dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Institute"].ToString();

                            SubjectTrade = dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Trade"].ToString();
                            PercentageofMarks = dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Marks"].ToString();
                            TypeofCourse = dsEdu_WorkExp.Tables[0].Rows[0]["VIII_TypeCourse"].ToString();
                            ClassDiv = dsEdu_WorkExp.Tables[0].Rows[0]["VIII_graduationGrade"].ToString();
                            Attempt = dsEdu_WorkExp.Tables[0].Rows[0]["VIII_PassedAttempt"].ToString();

                            if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Admission"].ToString()) && !dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Admission"].ToString().Contains("1900"))
                            {
                                YearofAdmission = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Admission"].ToString()).ToString("dd/MM/yyyy");
                            }
                            else
                            {
                                YearofAdmission = "NA";
                            }
                            if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Passing"].ToString()) && !dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Passing"].ToString().Contains("1900"))
                            {
                                YearofPassing = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Passing"].ToString()).ToString("dd/MM/yyyy");
                            }
                            else
                            {
                                YearofPassing = "NA";
                            }
                        }
                        str.Append(" <td>" + Nameofexam + "</td>");
                        str.Append(" <td>" + NameofInstitute + "</td>");
                        str.Append(" <td>" + YearofAdmission + "</td>");
                        str.Append(" <td>" + YearofPassing + "</td>");
                        str.Append(" <td>" + SubjectTrade + "</td>");
                        str.Append(" <td>" + PercentageofMarks + "</td>");
                        str.Append(" <td>" + TypeofCourse + "</td>");
                        str.Append(" <td>" + ClassDiv + "</td>");
                        str.Append(" <td>" + Attempt + "</td></tr>");
                    }
                    str.Append("</table>  <br />");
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