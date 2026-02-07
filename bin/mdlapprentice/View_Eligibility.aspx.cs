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
    IApp_User objApp = new App_User();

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
            string str = objApp.App_CheckIfAlreadyApplied(objdal.Decode(Request.QueryString["reg_id"]), objdal.Decode(Request.QueryString["id"]));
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
            DataSet ds = objApp.App_GetJobPostDetails(objdal.Decode(Request.QueryString["id"]));
            if (ds.Tables[0].Rows.Count > 0)
            {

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
                    if (ds.Tables[0].Rows[0]["post_only_for"].ToString().Contains("obccl"))
                    {
                        divOBCCL.Visible = true;
                    }
                    else
                    {
                        divOBCCL.Visible = false;
                    }

                    if (ds.Tables[0].Rows[0]["post_only_for"].ToString().Contains("obcncl"))
                    {
                        divOBCNCL.Visible = true;
                    }
                    else
                    {
                        divOBCNCL.Visible = false;
                    }

                    if (ds.Tables[0].Rows[0]["post_only_for"].ToString().Contains("st"))
                    {
                        divst.Visible = true;
                    }
                    else
                    {
                        divst.Visible = false;
                    }
                    //
                    if (ds.Tables[0].Rows[0]["post_only_for"].ToString().Contains("ews"))
                    {
                        divEWS.Visible = true;
                    }
                    else
                    {
                        divEWS.Visible = false;
                    }
                    if (ds.Tables[0].Rows[0]["post_only_for"].ToString().Contains("sebc"))
                    {
                        divSEBC.Visible = true;
                    }
                    else
                    {
                        divSEBC.Visible = false;
                    }
                    //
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
                        if (ds.Tables[0].Rows[0]["post_only_for"].ToString().Contains("obccl"))
                        {
                            divOBCPWDCL.Visible = true;
                        }
                        else
                        {
                            divOBCPWDNCL.Visible = false;
                        }
                        if (ds.Tables[0].Rows[0]["post_only_for"].ToString().Contains("st"))
                        {
                            divSTPWD.Visible = true;
                        }
                        else
                        {
                            divSTPWD.Visible = false;
                        }
                        //
                        if (ds.Tables[0].Rows[0]["post_only_for"].ToString().Contains("ews"))
                        {
                            divEWSPWD.Visible = true;
                        }
                        else
                        {
                            divEWSPWD.Visible = false;
                        }
                        if (ds.Tables[0].Rows[0]["post_only_for"].ToString().Contains("sebc"))
                        {
                            divSEBCPWD.Visible = true;
                        }
                        else
                        {
                            divSEBCPWD.Visible = false;
                        }

                    }
                }

                lblStipend.Text = ds.Tables[0].Rows[0]["Stipend"].ToString(); 
                lblUpperAgeLimitAsOn.Text = ds.Tables[0].Rows[0]["Age_limit_on"].ToString();
                int Post_age_max = 0, Obc_age_relaxation = 0, Obc_ncl_age_relaxation = 0, General_age_relaxation = 0, Obc_age_relaxation_CCL = 0, Obc_age_relaxation_NCL = 0,
                    Sc_age_relaxation = 0, St_age_relaxation = 0,SEBC_age_relaxation = 0, EWS_age_relaxation = 0, Physical_disability_age_relaxation = 0;
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Post_age_max"].ToString()))
                {
                    Post_age_max = Convert.ToInt32(ds.Tables[0].Rows[0]["Post_age_max"].ToString());
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Obc_age_relaxation"].ToString()))
                {
                    Obc_age_relaxation_CCL = Convert.ToInt32(ds.Tables[0].Rows[0]["Obc_age_relaxation"].ToString());
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Obc_ncl_age_relaxation"].ToString()))
                {
                    Obc_age_relaxation_NCL = Convert.ToInt32(ds.Tables[0].Rows[0]["Obc_ncl_age_relaxation"].ToString());
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["General_age_relaxation"].ToString()))
                {
                    General_age_relaxation = Convert.ToInt32(ds.Tables[0].Rows[0]["General_age_relaxation"].ToString());
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Sc_age_relaxation"].ToString()))
                {
                    Sc_age_relaxation = Convert.ToInt32(ds.Tables[0].Rows[0]["Sc_age_relaxation"].ToString());
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["St_age_relaxation"].ToString()))
                {
                    St_age_relaxation = Convert.ToInt32(ds.Tables[0].Rows[0]["St_age_relaxation"].ToString());
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Physical_disability_age_relaxation"].ToString()))
                {
                    Physical_disability_age_relaxation = Convert.ToInt32(ds.Tables[0].Rows[0]["Physical_disability_age_relaxation"].ToString());
                }
                //
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["SEBC_age_relaxation"].ToString()))
                {
                    SEBC_age_relaxation = Convert.ToInt32(ds.Tables[0].Rows[0]["SEBC_age_relaxation"].ToString());
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["EWS_age_relaxation"].ToString()))
                {
                    EWS_age_relaxation = Convert.ToInt32(ds.Tables[0].Rows[0]["EWS_age_relaxation"].ToString());
                }
                //

                int GeneralAge = Post_age_max + General_age_relaxation;

                int ObcAge_CCL = Post_age_max + Obc_age_relaxation_CCL;
                int ObcAge_NCL = Post_age_max + Obc_age_relaxation_NCL;

                int ScAge = Post_age_max + Sc_age_relaxation;
                int StAge = Post_age_max + St_age_relaxation;

                int ObcPwd_CCL = Post_age_max + Obc_age_relaxation_CCL + Physical_disability_age_relaxation;
                int ObcPwd_NCL = Post_age_max + Obc_age_relaxation_NCL + Physical_disability_age_relaxation;

                int ScPwd = Post_age_max + Sc_age_relaxation + Physical_disability_age_relaxation;
                int GeneralPwd = Post_age_max + General_age_relaxation + Physical_disability_age_relaxation;
                int StPwd = Post_age_max + St_age_relaxation + Physical_disability_age_relaxation;

                //
                int EWSAge = Post_age_max + EWS_age_relaxation;
                int SEBCAge = Post_age_max + SEBC_age_relaxation;

                int EWSPwd = Post_age_max + EWS_age_relaxation + Physical_disability_age_relaxation;
                int SEBCPwd = Post_age_max + SEBC_age_relaxation + Physical_disability_age_relaxation;
                //

                lblJobRequirement.Text = ds.Tables[0].Rows[0]["Job_requirement"].ToString(); 
                lblUpperAgeLimit.Text = ds.Tables[0].Rows[0]["Post_age_max"].ToString();

                lblGeneralCandidate.Text = GeneralAge.ToString();

                lblobccl.Text = ObcAge_CCL.ToString();
                lblobcncl.Text = ObcAge_NCL.ToString();

                lblSC.Text = ScAge.ToString();
                lblST.Text = StAge.ToString();
                lblPWD.Text = GeneralPwd.ToString();

                lblOBCPWDCL.Text = ObcPwd_CCL.ToString();
                lblOBCPWDNCL.Text = ObcPwd_NCL.ToString();

                lblSCPWD.Text = ScPwd.ToString();
                lblSTPWD.Text = StPwd.ToString();
                //
                lblEWS.Text = EWSAge.ToString();
                lblSEBC.Text = SEBCAge.ToString();

                lblEWSPWD.Text = EWSPwd.ToString();
                lblSEBCPWD.Text = SEBCPwd.ToString();
                //

                string isVIII = ds.Tables[0].Rows[0]["isVIII"].ToString();
                string isSSC = ds.Tables[0].Rows[0]["isSSC"].ToString();
                string is_ITI = ds.Tables[0].Rows[0]["is_ITI"].ToString();
                string is_Graduation = ds.Tables[0].Rows[0]["isGraduation"].ToString();
                string is_Instructor = ds.Tables[0].Rows[0]["is_Instructor"].ToString();
                string is_Excellence = ds.Tables[0].Rows[0]["is_Excellence"].ToString();

                if (isVIII == "Y")
                {
                    lblQualiRequired.Text = "VIII Std Or Above";
                }
                else if (isSSC == "Y")
                {
                    lblQualiRequired.Text = "SSC Std Or Above";
                }
                else if (is_ITI == "Y")
                {
                    lblQualiRequired.Text = "ITI";
                }
                else if (is_Graduation == "Y")
                {
                    lblQualiRequired.Text = "Graduation/Diploma";
                }
                else if (is_Instructor == "Y")
                {
                    lblQualiRequired.Text = "Instructor on Contract";
                }
                else if (is_Excellence == "Y")
                {
                    lblQualiRequired.Text = "Center of Excellence";
                }
                else
                {
                    lblQualiRequired.Text = "NA";
                }

                string Degree_ids = ds.Tables[0].Rows[0]["Trade_Ids"].ToString();
                StringBuilder str = new StringBuilder();
                if (Degree_ids != "")
                {
                    DataSet ds1 = objApp.App_Get_Trades_ids(Degree_ids);
                    if (ds1.Tables[0].Rows.Count > 0)
                    {
                        str.Append("<ul>");

                        for (int i = 0; i < ds1.Tables[0].Rows.Count; i++)
                        {
                            if (ds1.Tables[0].Rows[i]["Trade_Duration"].ToString()=="4")
                            {
                                str.Append("<li>" + ds1.Tables[0].Rows[i]["Trade_Name"].ToString() + " : 1 Year & 3 Months (Training Period) </li>");
                            }
                            else
                            {
                                str.Append("<li>" + ds1.Tables[0].Rows[i]["Trade_Name"].ToString() + " : " + ds1.Tables[0].Rows[i]["Trade_Duration"].ToString() + " Years (Training Period) </li>");
                            }
                           
                        }
                        str.Append("</ul>");
                    }
                }

                divTrades.InnerHtml = str.ToString();

                //DataSet ds_Education_Ids = objdal.ExecDataSet("SELECT Education_Ids,Percentage_min  FROM dbo_mdl.tbl_App_post_job where Id=" + objdal.Decode(Request.QueryString["id"]));
                //string[] EducationId = ds_Education_Ids.Tables[0].Rows[0]["Education_Ids"].ToString().Split(',');
                //string[] Percentage_min = ds_Education_Ids.Tables[0].Rows[0]["Percentage_min"].ToString().Split(',');

                //StringBuilder Education = new StringBuilder();
                //Education.Append("<ul>");
                //for (int i = 0; i < EducationId.Length; i++)
                //{
                //    Education.Append("<li>" + GetEducationName(EducationId[i].ToString()) + " : " + Percentage_min[i].ToString() + "%</li>");
                //}
                //Education.Append("</ul>");
                //divEducationPercentage.InnerHtml = Education.ToString();

                StringBuilder Education = new StringBuilder();
                Education.Append("<ul>");
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["post_only_for"].ToString()))
                {
                    if (ds.Tables[0].Rows[0]["post_only_for"].ToString().Contains("general"))
                    {
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["General_Mark"].ToString()))
                        {
                            Education.Append("<li> General : " + ds.Tables[0].Rows[0]["General_Mark"].ToString() + "%</li>");
                        }
                    } 
                    if (ds.Tables[0].Rows[0]["post_only_for"].ToString().Contains("obccl"))
                    {
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Obc_Mark"].ToString()))
                        {
                            Education.Append("<li> OBC (CL) : " + ds.Tables[0].Rows[0]["Obc_Mark"].ToString() + "%</li>");
                        }
                    } 
                    if (ds.Tables[0].Rows[0]["post_only_for"].ToString().Contains("obcncl"))
                    {
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Obc_ncl_Mark"].ToString()))
                        {
                            Education.Append("<li> OBC (NCL) : " + ds.Tables[0].Rows[0]["Obc_ncl_Mark"].ToString() + "%</li>");
                        }
                    }
                    if (ds.Tables[0].Rows[0]["post_only_for"].ToString().Contains("sc"))
                    {
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Sc_Mark"].ToString()))
                        {
                            Education.Append("<li> SC : " + ds.Tables[0].Rows[0]["Sc_Mark"].ToString() + "%</li>");
                        }
                    }
                    if (ds.Tables[0].Rows[0]["post_only_for"].ToString().Contains("st"))
                    {
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["St_Mark"].ToString()))
                        {
                            Education.Append("<li> ST : " + ds.Tables[0].Rows[0]["St_Mark"].ToString() + "%</li>");
                        }
                    }
                    //
                    if (ds.Tables[0].Rows[0]["post_only_for"].ToString().Contains("ews"))
                    {
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["EWS_Mark"].ToString()))
                        {
                            Education.Append("<li> EWS : " + ds.Tables[0].Rows[0]["EWS_Mark"].ToString() + "%</li>");
                        }
                    }
                    if (ds.Tables[0].Rows[0]["post_only_for"].ToString().Contains("sebc"))
                    {
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["SEBC_Mark"].ToString()))
                        {
                            Education.Append("<li> SEBC : " + ds.Tables[0].Rows[0]["SEBC_Mark"].ToString() + "%</li>");
                        }
                    }
                    //
                    if (ds.Tables[0].Rows[0]["post_only_for"].ToString().Contains("pd"))
                    {
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Physical_disability_Mark"].ToString()))
                        {
                            Education.Append("<li> PWD : " + ds.Tables[0].Rows[0]["Physical_disability_Mark"].ToString() + "%</li>");
                        }
                    }
                }
                Education.Append("</ul>");
                divEducationPercentage.InnerHtml = Education.ToString();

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

    public string GetEducationName(string Education_id)
    {
        string str = "";
        try
        {
            str = objdal.ExecScal("SELECT Education_name FROM dbo_mdl.tbl_App_MstEducation where Education_Id=" + Education_id);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return str;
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

}