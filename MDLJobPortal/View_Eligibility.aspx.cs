using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using ServiceProvider;
using System.Net;
using System.Text;

public partial class MDLJobPortal2016_View_Eligibility : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    biztbl_post_job obj_post_Post = new biztbl_post_job();
    biztbl_job_apply obj_jobapply = new biztbl_job_apply();
    IJob_User objuser = new Job_User();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["Login_id"] == null)
            {
                Response.Redirect("Welcome.aspx", false);
            }

            if (!IsPostBack)
            {
                if (Request.QueryString["reg_id"] != null && Request.QueryString["id"] != null)
                {
                    BindData();
                    CheckIfAlreadyApplied();
                    ISPerson_With_Disability();
                }
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void CheckIfAlreadyApplied()
    {
        try
        {
            string str = objuser.CheckIfAlreadyApplied(objdal.Decode(Request.QueryString["reg_id"]), objdal.Decode(Request.QueryString["id"]));
            if (str != "0")
            {
                lbtn_apply.Visible = false;
                lblApplied.Visible = true;
                return;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void BindData()
    {
        try
        {
            DataSet ds = objuser.GetJobPostDetails(objdal.Decode(Request.QueryString["id"]));
            if (ds.Tables[0].Rows.Count > 0)
            {
                lblJobTitle.Text = "Job Name - " + ds.Tables[0].Rows[0]["Job_title"].ToString() + "<hr/>";
                hfExclusivePwd.Value = ds.Tables[0].Rows[0]["ExclusivePwd"].ToString();

                if (ds.Tables[0].Rows[0]["ExclusivePwd"].ToString() == "Y")
                {
                    // lblExclusivepwd.Text = ds.Tables[0].Rows[0]["ExclusivePwd"].ToString();
                    lblExclusivepwd.Text = "Exclusively For Pwd Candiate  <br /> Pwd Type is " + ds.Tables[0].Rows[0]["ExclusivePwdCategary"].ToString();
                    lblExclusivepwd.Visible = true;
                    divExclusivepwd.Visible = true;
                }
                else
                {
                    lblExclusivepwd.Text = ds.Tables[0].Rows[0]["ExclusivePwd"].ToString();
                    lblExclusivepwd.Visible = false;
                    divExclusivepwd.Visible = false;

                }


                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["post_only_for"].ToString()))
                {
                    if (ds.Tables[0].Rows[0]["post_only_for"].ToString().Contains("general"))
                    {
                        divGeneral.Visible = true;
                    }
                    else
                    {
                        divGeneral.Visible = false;
                    }
                    if (ds.Tables[0].Rows[0]["post_only_for"].ToString().Contains("sc"))
                    {
                        divsc.Visible = true;
                    }
                    else
                    {
                        divsc.Visible = false;
                    }
                    if (ds.Tables[0].Rows[0]["post_only_for"].ToString().Contains("obc"))
                    {
                        divOBC.Visible = true;
                    }
                    else
                    {
                        divOBC.Visible = false;
                    }
                    if (ds.Tables[0].Rows[0]["post_only_for"].ToString().Contains("st"))
                    {
                        divst.Visible = true;
                    }
                    else
                    {
                        divst.Visible = false;
                    }
                    if (ds.Tables[0].Rows[0]["post_only_for"].ToString().Contains("ews"))
                    {
                        divEws.Visible = true;
                    }
                    else
                    {
                        divEws.Visible = false;
                    }

                    if (ds.Tables[0].Rows[0]["post_only_for"].ToString().Contains("pd"))
                    {
                        if (ds.Tables[0].Rows[0]["post_only_for"].ToString().Contains("general"))
                        {
                            divGenPWD.Visible = true;
                        }
                        else
                        {
                            divGenPWD.Visible = false;
                        }
                        if (ds.Tables[0].Rows[0]["post_only_for"].ToString().Contains("sc"))
                        {
                            divSCPWD.Visible = true;
                        }
                        else
                        {
                            divSCPWD.Visible = false;
                        }
                        if (ds.Tables[0].Rows[0]["post_only_for"].ToString().Contains("obc"))
                        {
                            divOBCPWD.Visible = true;
                        }
                        else
                        {
                            divOBCPWD.Visible = false;
                        }
                        if (ds.Tables[0].Rows[0]["post_only_for"].ToString().Contains("st"))
                        {
                            divSTPWD.Visible = true;
                        }
                        else
                        {
                            divSTPWD.Visible = false;
                        }
                        if (ds.Tables[0].Rows[0]["post_only_for"].ToString().Contains("ews"))
                        {
                            divEWSPWD.Visible = true;
                        }
                        else
                        {
                            divEWSPWD.Visible = false;
                        }

                    }
                }

                lblExpRe1.Text = lblExpRe.Text = ds.Tables[0].Rows[0]["Experience_to_be_reckoned_as_on"].ToString();
                lblUpperAgeLimitAsOn1.Text = lblUpperAgeLimitAsOn.Text = ds.Tables[0].Rows[0]["Age_limit_on"].ToString();

                int Post_age_max = Convert.ToInt32(ds.Tables[0].Rows[0]["Post_age_max"].ToString());

                int Obc_age_relaxation = Convert.ToInt32(ds.Tables[0].Rows[0]["Obc_age_relaxation"].ToString());
                int General_age_relaxation = Convert.ToInt32(ds.Tables[0].Rows[0]["General_age_relaxation"].ToString());
                int Sc_age_relaxation = Convert.ToInt32(ds.Tables[0].Rows[0]["Sc_age_relaxation"].ToString());
                int St_age_relaxation = Convert.ToInt32(ds.Tables[0].Rows[0]["St_age_relaxation"].ToString());

                //
                int EWS_Category_age_relaxation = Convert.ToInt32(ds.Tables[0].Rows[0]["EWS_Category_age_relaxation"].ToString());

                int Physical_disability_age_relaxation = Convert.ToInt32(ds.Tables[0].Rows[0]["Physical_disability_age_relaxation"].ToString());

                int GeneralAge = Post_age_max + General_age_relaxation;
                int ObcAge = Post_age_max + Obc_age_relaxation;
                int ScAge = Post_age_max + Sc_age_relaxation;
                int StAge = Post_age_max + St_age_relaxation;
                //
                int EWSAge = Post_age_max + EWS_Category_age_relaxation;

                int ObcPwd = Post_age_max + Obc_age_relaxation + Physical_disability_age_relaxation;
                int ScPwd = Post_age_max + Sc_age_relaxation + Physical_disability_age_relaxation;
                int GeneralPwd = Post_age_max + General_age_relaxation + Physical_disability_age_relaxation;
                int StPwd = Post_age_max + St_age_relaxation + Physical_disability_age_relaxation;

                int EWSPwd = Post_age_max + EWS_Category_age_relaxation + Physical_disability_age_relaxation;

                string expMin = ds.Tables[0].Rows[0]["Experience_min"].ToString();

                string expMax = ds.Tables[0].Rows[0]["Experience_max"].ToString();


                lblWorkExp.Text = "Minimum " + expMin + " Years";


                lblJobRequirement.Text = ds.Tables[0].Rows[0]["Job_requirement"].ToString();

                lblNoOfYears.Text = ds.Tables[0].Rows[0]["Experience_min"].ToString();
                lblUpperAgeLimit.Text = ds.Tables[0].Rows[0]["Post_age_max"].ToString();

                lblGeneralCandidate.Text = GeneralAge.ToString();
                lblOBC.Text = ObcAge.ToString();
                lblSC.Text = ScAge.ToString();
                lblST.Text = StAge.ToString();

                lblEWS.Text = EWSAge.ToString();
                lblEWSPWD.Text = EWSPwd.ToString();

                lblPWD.Text = GeneralPwd.ToString();
                lblOBCPWD.Text = ObcPwd.ToString();
                lblSCPWD.Text = ScPwd.ToString();
                lblSTPWD.Text = StPwd.ToString();

                string isSSC = ds.Tables[0].Rows[0]["isSSC"].ToString();
                string isHSC = ds.Tables[0].Rows[0]["isHSC"].ToString();
                string isGraduation = ds.Tables[0].Rows[0]["isGraduation"].ToString();
                string isPostGraduation = ds.Tables[0].Rows[0]["isPostGraduation"].ToString();
                string isDiploma = ds.Tables[0].Rows[0]["isDiploma"].ToString();

                if (ds.Tables[0].Rows[0]["IsExecutive"].ToString() == "Y")
                {
                    string strQualiRequired = "";
                    if (isSSC == "Y")
                    {
                        strQualiRequired = "SSC ,";
                    }
                    if (isHSC == "Y")
                    {
                        strQualiRequired += "HSC ,";
                    }
                    if (isDiploma == "Y")
                    {
                        strQualiRequired += "Diploma ,";
                    }
                    if (isGraduation == "Y")
                    {
                        strQualiRequired += "Graduation ,";
                    }
                    if (isPostGraduation == "Y")
                    {
                        strQualiRequired += "Post Graduation ,";
                    }
                    lblQualiRequired.Text = strQualiRequired.TrimEnd(',').ToString();

                    //if (isDiploma == "Y" && (isSSC == "Y" || isHSC == "Y" || isGraduation == "Y" || isPostGraduation == "Y"))
                    //{
                    //    lblQualiRequired.Text = "Diploma / ";
                    //}
                    //else
                    //{
                    //    lblQualiRequired.Text = "Diploma";
                    //}

                    //if (isPostGraduation == "Y" && isSSC == "Y" && isHSC == "Y" && isGraduation == "Y")
                    //{
                    //    lblQualiRequired.Text = "Post Graduation";
                    //}

                    //else if (isPostGraduation == "Y" && isDiploma == "N" && isSSC == "Y" && isHSC == "Y" && isGraduation == "Y")
                    //{
                    //    lblQualiRequired.Text = "Post Graduation";
                    //}

                    //else if (isPostGraduation == "N" && isDiploma == "N" && isSSC == "Y" && isHSC == "Y" && isGraduation == "Y")
                    //{
                    //    lblQualiRequired.Text = "Graduation";
                    //}

                    //else if (isPostGraduation == "N" && isSSC == "Y" && isHSC == "Y" && isGraduation == "Y")
                    //{
                    //    lblQualiRequired.Text = "Graduation";
                    //}

                    //else if (isPostGraduation == "N" && isDiploma == "N" && isSSC == "Y" && isHSC == "Y" && isGraduation == "N")
                    //{
                    //    lblQualiRequired.Text = "HSC";
                    //}

                    //else if (isPostGraduation == "N" && isDiploma == "N" && isSSC == "Y" && isHSC == "N" && isGraduation == "N")
                    //{
                    //    lblQualiRequired.Text = "SSC";
                    //}

                    //else if (isPostGraduation == "Y" && isSSC == "Y" && isHSC == "N" && isGraduation == "Y")
                    //{
                    //    lblQualiRequired.Text = "Post Graduation";
                    //}
                    //else if (isPostGraduation == "N" && isSSC == "Y" && isHSC == "N" && isGraduation == "Y")
                    //{
                    //    lblQualiRequired.Text = "Graduation";
                    //}
                    //else if (isHSC == "Y" && isGraduation == "Y")
                    //{
                    //    lblQualiRequired.Text = "Graduation";
                    //}

                    //
                    //
                    string DegreeRequired = "";
                    string Degree_ids = ds.Tables[0].Rows[0]["Degree_ids"].ToString();
                    StringBuilder str = new StringBuilder();
                    if (Degree_ids != "")
                    {
                        DataSet ds1 = objuser.Get_Degree_ids(Degree_ids);
                        if (ds1.Tables[0].Rows.Count > 0)
                        {
                            str.Append("<table>");
                            string[] MinPer = ds.Tables[0].Rows[0]["Percentage_min"].ToString().Split(',');
                            for (int i = 0; i < MinPer.Length; i++)
                            {
                                str.Append("<tr><td>" + ds1.Tables[0].Rows[i]["Degree_name"].ToString() + " : " + MinPer[i] + "% </td><td></td></tr>");
                            }
                            str.Append("</table> ");

                            //For degree
                            int countrow = Convert.ToInt32(ds1.Tables[0].Rows.Count.ToString());
                            for (int i = 0; i < countrow; i++)
                            {
                                string degree = ds1.Tables[0].Rows[i]["Degree_name"].ToString();
                                DegreeRequired += degree + "/";
                            }
                        }
                    }
                    if (str.ToString() != "")
                    {
                        divMinimumPer.InnerHtml = str.ToString();
                    }
                    else
                    {
                        lblminPerc.Visible = false;
                        liperc.Visible = false;
                    }
                    //
                    DegreeRequired = DegreeRequired.TrimEnd('/');

                }
                else
                {
                    string QualiRequired = "";
                    string MinimumPer = "";


                    if (ds.Tables[0].Rows[0]["isSSC"].ToString() == "Y")
                    {
                        QualiRequired += "SSC, ";
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["SSC_minper"].ToString()))
                        {
                            MinimumPer += "SSC (" + ds.Tables[0].Rows[0]["SSC_minper"].ToString() + " %), ";
                        }
                    }
                    if (ds.Tables[0].Rows[0]["isHSC"].ToString() == "Y")
                    {
                        QualiRequired += "HSC, ";
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["HSC_minper"].ToString()))
                        {
                            MinimumPer += "HSC (" + ds.Tables[0].Rows[0]["HSC_minper"].ToString() + " %), ";
                        }
                    }
                    if (ds.Tables[0].Rows[0]["isDiploma"].ToString() == "Y")
                    {
                        QualiRequired += "Diploma, ";
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Diploma_minper"].ToString()))
                        {
                            MinimumPer += "Diploma (" + ds.Tables[0].Rows[0]["Diploma_minper"].ToString() + " %), ";
                        }
                    }
                    if (ds.Tables[0].Rows[0]["isApprentice"].ToString() == "Y")
                    {
                        QualiRequired += "Apprentice, ";
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Apprentice_minper"].ToString()))
                        {
                            MinimumPer += "Apprentice (" + ds.Tables[0].Rows[0]["Apprentice_minper"].ToString() + " %), ";
                        }
                    }
                    if (ds.Tables[0].Rows[0]["is_ITI"].ToString() == "Y")
                    {
                        QualiRequired += "ITI, ";
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["ITI_minper"].ToString()))
                        {
                            MinimumPer += "ITI (" + ds.Tables[0].Rows[0]["ITI_minper"].ToString() + " %), ";
                        }
                    }
                    if (ds.Tables[0].Rows[0]["isGraduation"].ToString() == "Y")
                    {
                        //QualiRequired += "Graduation ("+ GetDegreename(ds.Tables[0].Rows[0]["Degree_ids"].ToString()) + ") , ";
                        QualiRequired += "Graduation, ";
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Graduation_minper"].ToString()))
                        {
                            MinimumPer += "Graduation (" + ds.Tables[0].Rows[0]["Graduation_minper"].ToString() + " %), ";
                        }
                    }
                    QualiRequired = QualiRequired.TrimEnd();
                    QualiRequired = QualiRequired.TrimEnd(',');
                    lblQualiRequired.Text = QualiRequired.ToString();

                    MinimumPer = MinimumPer.TrimEnd();
                    MinimumPer = MinimumPer.TrimEnd(',');
                    divMinimumPer.InnerText = MinimumPer.ToString();

                    //
                }



                string file = "~/writereaddata/" + ds.Tables[0].Rows[0]["Upload_file_name"].ToString();
                a_Advertisement.HRef = file.ToString();
                string id = objdal.Decode(Request.QueryString["id"]);
                hf_idvalue.Value = objdal.Encode(id);
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void ShowPdf()
    {
        try
        {
            DataSet ds = objuser.GetJobPostDetails(objdal.Decode(Request.QueryString["id"]));
            if (ds.Tables[0].Rows.Count > 0)
            {
                string filename = ds.Tables[0].Rows[0]["Upload_file_name"].ToString();
                string pdfPath = Server.MapPath("writereaddata/" + filename);
                WebClient client = new WebClient();
                Byte[] buffer = client.DownloadData(pdfPath);
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-length", buffer.Length.ToString());
                Response.BinaryWrite(buffer);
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
    protected void lbtn_apply_Click(object sender, EventArgs e)
    {
        try
        {
            Server.Transfer("Terms_and_conditions.aspx?reg_id=" + Request.QueryString["reg_id"].ToString() + "&id=" + Request.QueryString["id"]);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }

    private void ISPerson_With_Disability()
    {
        try
        {
            //DataSet ds_JobApplied = objuser.GetAppliedJob_byRegId(objdal.Decode(Request.QueryString["reg_id"]));
            DataSet ds = objuser.GetUserInfo_byRegId1(objdal.Decode(Request.QueryString["reg_id"]));
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (hfExclusivePwd.Value == "Y")
                {
                    if (ds.Tables[0].Rows[0]["Person_With_Disability"].ToString() == "Y")
                    {
                        lbtn_apply.Visible = true;
                    }
                    else
                    {
                        lbtn_apply.Visible = false;
                    }

                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public string GetDegreename(string Degree_ids)
    {
        string str = "";
        DataSet ds1 = objuser.Get_Degree_ids(Degree_ids);
        if (ds1.Tables[0].Rows.Count > 0)
        {
            for (int i = 0; i < ds1.Tables[0].Rows.Count; i++)
            {
                str += ds1.Tables[0].Rows[i]["Degree_name"].ToString() + ",";
            }
            str = str.TrimEnd(',');
        }
        return str;
    }
}