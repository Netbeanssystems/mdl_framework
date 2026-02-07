using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using System.IO;
using ServiceProvider;
using System.Web;
using FredCK.FCKeditorV2;
using System.Text.RegularExpressions;
using System.Linq;

public partial class MDLApprentice_control_Apprentice_JobPost_Preview : ApprenticePortalAdminSession
{
    jobportal objdal = new jobportal();
    IApp_AdminMasters objMst = new App_AdminMasters();
    IApprentice_Admin objJob = new Apprentice_Admin();

    #region Page Load

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null && Session["Login_cat"] != null)
                {
                    LoadTestCenter();
                    LoadDocumentlist();
                    BindData();
                    BindDataDynamic();
                    BindIntaernalDoc();
                }
                else
                {
                    Response.Redirect("Login.aspx");
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #endregion

    #region Bind Data

    private void LoadDivisions()
    {
        try
        {
            //string EducationID = "";
            //if (lbl_GroupId.Text.ToString() == "1")
            //{
            //    EducationID = "1";
            //}
            //else if (lbl_GroupId.Text.ToString() == "2")
            //{
            //    EducationID = "2";
            //}
            //else if (lbl_GroupId.Text.ToString() == "3")
            //{
            //    EducationID = "3";
            //}

            //DataSet dsTrades = objMst.App_GetTradesByEducationId(EducationID.ToString());
            DataSet dsTrades = objMst.App_GetTradesByGroupId(lbl_GroupId.Text.ToString());
            if (dsTrades.Tables[0].Rows.Count > 0)
            {
                DataTable dtTrades = dsTrades.Tables[0];
                dtTrades.DefaultView.RowFilter = "Status='APP'";
                gvDivision.DataSource = dtTrades.DefaultView;
                gvDivision.DataBind();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindEducationData()
    {
        try
        {
            DataSet dsEducation = objMst.App_GetEducations(lbl_GroupId.Text.ToString());
            if (dsEducation.Tables[0].Rows.Count > 0)
            {
                gvEducation.DataSource = dsEducation.Tables[0];
                gvEducation.DataBind();
            }
            chk_isSSC.Visible = false;
            chk_isITI.Visible = false;
            chk_isEight.Visible = false;
            chk_isSSC.Checked = false;
            chk_isITI.Checked = false;
            chk_isEight.Checked = false;
            if (lbl_GroupId.Text.ToString() == "1")
            {
                chk_isSSC.Visible = true;
                chk_isSSC.Checked = true;
            }
            if (lbl_GroupId.Text.ToString() == "2")
            {
                chk_isITI.Visible = true;
                chk_isITI.Checked = true;
            }
            if (lbl_GroupId.Text.ToString() == "3")
            {
                chk_isEight.Visible = true;
                chk_isEight.Checked = true;
            }
            if (lbl_GroupId.Text.ToString() == "4")
            {
                chk_isgraduate.Visible = true;
                chk_isgraduate.Checked = true;
            }
            if (lbl_GroupId.Text.ToString() == "5")
            {
                lbl_GroupId.Visible = true;
                chk_isInstructor.Checked = true;
            }
            if (lbl_GroupId.Text.ToString() == "6")
            {
                chk_isExcellence.Visible = true;
                chk_isExcellence.Checked = true;
                td_Education.Visible = false;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void LoadTestCenter()
    {
        try
        {
            DataSet dsTestCenter = objMst.App_GetTestCenter();
            if (dsTestCenter.Tables[0].Rows.Count > 0)
            {
                gvTest_center.DataSource = dsTestCenter.Tables[0];
                gvTest_center.DataBind();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void LoadDocumentlist()
    {
        try
        {
            DataSet dsDocument = objMst.App_GetDocuments();
            if (dsDocument.Tables[0].Rows.Count > 0)
            {
                gvDocuments.DataSource = dsDocument.Tables[0];
                gvDocuments.DataBind();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void BindData()
    {
        try
        {
            int JobId = Convert.ToInt32(objdal.Decode(Request.QueryString["id"]));
            DataSet dsJobPreview = objJob.App_GetJobPostDetails(JobId);
            if (dsJobPreview.Tables[0].Rows.Count > 0)
            {
                #region Basic Information
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Job_post_date"].ToString()))
                {
                    lbl_job_post_date.Text = dsJobPreview.Tables[0].Rows[0]["Job_post_date"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Last_date_apply"].ToString()))
                {
                    lbl_last_date_apply.Text = dsJobPreview.Tables[0].Rows[0]["Last_date_apply"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Job_post_Time"].ToString()))
                {
                    lbl_job_post_date_time.Text = dsJobPreview.Tables[0].Rows[0]["Job_post_Time"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Last_date_apply_Time"].ToString()))
                {
                    lbl_last_date_apply_time.Text = dsJobPreview.Tables[0].Rows[0]["Last_date_apply_Time"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Advertisement_no"].ToString()))
                {
                    lbl_advertisement_no.Text = dsJobPreview.Tables[0].Rows[0]["Advertisement_no"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Group_Name"].ToString()))
                {
                    lbl_GroupId.Text = dsJobPreview.Tables[0].Rows[0]["GroupId"].ToString();
                    lbl_GroupName.Text = dsJobPreview.Tables[0].Rows[0]["Group_Name"].ToString();
                    LoadDivisions();
                    BindEducationData();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Job_title"].ToString()))
                {
                    lbl_job_title.Text = dsJobPreview.Tables[0].Rows[0]["Job_title"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Job_title_Hindi"].ToString()))
                {
                    lbl_job_titleHindi.Text = dsJobPreview.Tables[0].Rows[0]["Job_title_Hindi"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Job_requirement"].ToString()))
                {
                    lbl_JobRequirement.Text = dsJobPreview.Tables[0].Rows[0]["Job_requirement"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Total_post"].ToString()))
                {
                    lbl_total_post.Text = dsJobPreview.Tables[0].Rows[0]["Total_post"].ToString();
                }
                #endregion

                #region Qualifying Requirements  
                string get_post_only = "";
                string[] get_post_id;
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["post_only_for"].ToString()))
                {
                    get_post_only = dsJobPreview.Tables[0].Rows[0]["post_only_for"].ToString();
                    get_post_id = get_post_only.Split(',');
                    foreach (string s in get_post_id)
                    {
                        if (s.ToString() == "general")
                        {
                            chk_general.Checked = true;
                            continue;
                        }
                        else if (s.ToString() == "obccl")
                        {
                            chk_obccl.Checked = true;
                            continue;
                        }
                        else if (s.ToString() == "obcncl")
                        {
                            chk_obcncl.Checked = true;
                            continue;
                        }
                        else if (s.ToString() == "sc")
                        {
                            chk_sc.Checked = true;
                            continue;
                        }
                        else if (s.ToString() == "st")
                        {
                            chk_st.Checked = true;
                            continue;
                        }
                        else if (s.ToString() == "afc")
                        {
                            chk_afc.Checked = true;
                            continue;
                        }
                        else if (s.ToString() == "vh")
                        {
                            chk_vh.Checked = true;
                            continue;
                        }
                        else if (s.ToString() == "hh")
                        {
                            chk_hh.Checked = true;
                            continue;
                        }
                        else if (s.ToString() == "oh")
                        {
                            chk_oh.Checked = true;
                            continue;
                        }
                        else if (s.ToString() == "pd")
                        {
                            chk_pd.Checked = true;
                            continue;
                        }
                        else if (s.ToString() == "ews")
                        {
                            chk_EWS.Checked = true;
                            continue;
                        }
                        else if (s.ToString() == "sebc")
                        {
                            chk_SEBC.Checked = true;
                            continue;
                        }
                    }
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["General_post"].ToString()))
                {
                    lbl_general_post.Text = dsJobPreview.Tables[0].Rows[0]["General_post"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["General_age_relaxation"].ToString()))
                {
                    lbl_general_relaxation.Text = dsJobPreview.Tables[0].Rows[0]["General_age_relaxation"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["General_Mark"].ToString()))
                {
                    lbl_generalMarks.Text = dsJobPreview.Tables[0].Rows[0]["General_Mark"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["General_fees"].ToString()))
                {
                    lbl_general_fees.Text = dsJobPreview.Tables[0].Rows[0]["General_fees"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Obc_post"].ToString()))
                {
                    lbl_obccl_post.Text = dsJobPreview.Tables[0].Rows[0]["Obc_post"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Obc_age_relaxation"].ToString()))
                {
                    lbl_obccl_relaxation.Text = dsJobPreview.Tables[0].Rows[0]["Obc_age_relaxation"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Obc_Mark"].ToString()))
                {
                    lbl_obcclMarks.Text = dsJobPreview.Tables[0].Rows[0]["Obc_Mark"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Obc_fees"].ToString()))
                {
                    lbl_obccl_fees.Text = dsJobPreview.Tables[0].Rows[0]["Obc_fees"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Obc_ncl_post"].ToString()))
                {
                    lbl_obcncl_post.Text = dsJobPreview.Tables[0].Rows[0]["Obc_ncl_post"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Obc_ncl_age_relaxation"].ToString()))
                {
                    lbl_obcncl_relaxation.Text = dsJobPreview.Tables[0].Rows[0]["Obc_ncl_age_relaxation"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Obc_ncl_Mark"].ToString()))
                {
                    lbl_obcnclMarks.Text = dsJobPreview.Tables[0].Rows[0]["Obc_ncl_Mark"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Obc_ncl_fees"].ToString()))
                {
                    lbl_obcncl_fees.Text = dsJobPreview.Tables[0].Rows[0]["Obc_ncl_fees"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Sc_post"].ToString()))
                {
                    lbl_sc_post.Text = dsJobPreview.Tables[0].Rows[0]["Sc_post"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Sc_age_relaxation"].ToString()))
                {
                    lbl_sc_relaxation.Text = dsJobPreview.Tables[0].Rows[0]["Sc_age_relaxation"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Sc_Mark"].ToString()))
                {
                    lbl_scMarks.Text = dsJobPreview.Tables[0].Rows[0]["Sc_Mark"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Sc_fees"].ToString()))
                {
                    lbl_sc_fees.Text = dsJobPreview.Tables[0].Rows[0]["Sc_fees"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["St_post"].ToString()))
                {
                    lbl_st_post.Text = dsJobPreview.Tables[0].Rows[0]["St_post"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["St_age_relaxation"].ToString()))
                {
                    lbl_st_relaxation.Text = dsJobPreview.Tables[0].Rows[0]["St_age_relaxation"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["St_Mark"].ToString()))
                {
                    lbl_stMarks.Text = dsJobPreview.Tables[0].Rows[0]["St_Mark"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["St_fees"].ToString()))
                {
                    lbl_st_fees.Text = dsJobPreview.Tables[0].Rows[0]["St_fees"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["AFC_Post"].ToString()))
                {
                    lbl_afc_post.Text = dsJobPreview.Tables[0].Rows[0]["AFC_Post"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["AFC_Age_Relaxation"].ToString()))
                {
                    lbl_afc_relaxation.Text = dsJobPreview.Tables[0].Rows[0]["AFC_Age_Relaxation"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["AFC_Mark"].ToString()))
                {
                    lbl_afcMarks.Text = dsJobPreview.Tables[0].Rows[0]["AFC_Mark"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["AFC_Fees"].ToString()))
                {
                    lbl_afc_fees.Text = dsJobPreview.Tables[0].Rows[0]["AFC_Fees"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Vh_post"].ToString()))
                {
                    lbl_vh.Text = dsJobPreview.Tables[0].Rows[0]["Vh_post"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Vh_age_relaxation"].ToString()))
                {
                    lbl_vh_relaxation.Text = dsJobPreview.Tables[0].Rows[0]["Vh_age_relaxation"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Hh_post"].ToString()))
                {
                    lbl_hh.Text = dsJobPreview.Tables[0].Rows[0]["Hh_post"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Hh_age_relaxation"].ToString()))
                {
                    lbl_hh_relaxation.Text = dsJobPreview.Tables[0].Rows[0]["Hh_age_relaxation"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Oh_post"].ToString()))
                {
                    lbl_oh.Text = dsJobPreview.Tables[0].Rows[0]["Oh_post"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Oh_age_relaxation"].ToString()))
                {
                    lbl_oh_relaxation.Text = dsJobPreview.Tables[0].Rows[0]["Oh_age_relaxation"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Physical_disability_post"].ToString()))
                {
                    lbl_phy_dis_post.Text = dsJobPreview.Tables[0].Rows[0]["Physical_disability_post"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Physical_disability_age_relaxation"].ToString()))
                {
                    lbl_phy_dis_relaxation.Text = dsJobPreview.Tables[0].Rows[0]["Physical_disability_age_relaxation"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Physical_disability_Mark"].ToString()))
                {
                    lbl_phy_disMarks.Text = dsJobPreview.Tables[0].Rows[0]["Physical_disability_Mark"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Physical_disability_fees"].ToString()))
                {
                    lbl_phy_dis_fees.Text = dsJobPreview.Tables[0].Rows[0]["Physical_disability_fees"].ToString();
                } 
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["division_NoOfposts"].ToString()))
                {
                    string divisionsplit = dsJobPreview.Tables[0].Rows[0]["division_NoOfposts"].ToString();
                    string[] div = divisionsplit.Split(',');
                    for (int index = 0; index < gvDivision.Rows.Count; index++)
                    {
                        Label lblDivisionPosts = (Label)gvDivision.Rows[index].FindControl("lblDivisionPosts");
                        lblDivisionPosts.Text = div[index];
                    }
                } 
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Age_limit_on"].ToString()))
                {
                    lbl_age_limit_on.Text = dsJobPreview.Tables[0].Rows[0]["Age_limit_on"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Post_age_min"].ToString()))
                {
                    lbl_age_min.Text = dsJobPreview.Tables[0].Rows[0]["Post_age_min"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Post_age_max"].ToString()))
                {
                    lbl_age_on.Text = dsJobPreview.Tables[0].Rows[0]["Post_age_max"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["UpperAgeAfterRelaxation"].ToString()))
                {
                    lbl_UpperAgelimit.Text = dsJobPreview.Tables[0].Rows[0]["UpperAgeAfterRelaxation"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Post_other_information"].ToString()))
                {
                    lbl_post_other_info.Text = dsJobPreview.Tables[0].Rows[0]["Post_other_information"].ToString();
                }



                //Mew code Added

                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["EWS_post"].ToString()))
                {
                    lbl_EWS_post.Text = dsJobPreview.Tables[0].Rows[0]["EWS_post"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["EWS_age_relaxation"].ToString()))
                {
                    lbl_EWS_relaxation.Text = dsJobPreview.Tables[0].Rows[0]["EWS_age_relaxation"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["EWS_fees"].ToString()))
                {
                    lbl_EWS_fees.Text = dsJobPreview.Tables[0].Rows[0]["EWS_fees"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["EWS_Mark"].ToString()))
                {
                    lbl_EWSMarks.Text = dsJobPreview.Tables[0].Rows[0]["EWS_Mark"].ToString();
                }


                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["SEBC_post"].ToString()))
                {
                    lbl_SEBC_post.Text = dsJobPreview.Tables[0].Rows[0]["SEBC_post"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["SEBC_age_relaxation"].ToString()))
                {
                    lbl_SEBC_relaxation.Text = dsJobPreview.Tables[0].Rows[0]["SEBC_age_relaxation"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["SEBC_fees"].ToString()))
                {
                    lbl_SEBC_fees.Text = dsJobPreview.Tables[0].Rows[0]["SEBC_fees"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["SEBC_Mark"].ToString()))
                {
                    lbl_SEBCMarks.Text = dsJobPreview.Tables[0].Rows[0]["SEBC_Mark"].ToString();
                }

                #endregion

                #region Educational Qualification
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["isVIII"].ToString()))
                {
                    if (dsJobPreview.Tables[0].Rows[0]["isVIII"].ToString() == "Y")
                    {
                        chk_isEight.Checked = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["isSSC"].ToString()))
                {
                    if (dsJobPreview.Tables[0].Rows[0]["isSSC"].ToString() == "Y")
                    {
                        chk_isSSC.Checked = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["is_ITI"].ToString()))
                {
                    if (dsJobPreview.Tables[0].Rows[0]["is_ITI"].ToString() == "Y")
                    {
                        chk_isITI.Checked = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Education_Ids"].ToString()))
                {
                    string Eduid = dsJobPreview.Tables[0].Rows[0]["Education_Ids"].ToString();
                    string[] Edu = Eduid.Split(',');
                    for (int i = 0; i < Edu.Length; i++)
                    {
                        foreach (GridViewRow dr in gvEducation.Rows)
                        {
                            CheckBox chk_Education = (CheckBox)dr.FindControl("chk_Education");
                            Label lbl_Education_id = (Label)dr.FindControl("lbl_Education_id");
                            CheckBoxList chklist_Trade = (CheckBoxList)dr.FindControl("chklist_Trade");
                            CheckBoxList chklistMode = (CheckBoxList)dr.FindControl("chklistMode");
                            if (lbl_Education_id.Text.ToString() == Edu[i])
                            {
                                chk_Education.Checked = true;
                                chklist_Trade.Visible = true;
                                chklistMode.Visible = true;
                            }
                        }
                    }
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Trade_Ids"].ToString()))
                {
                    foreach (GridViewRow dr in gvEducation.Rows)
                    {
                        CheckBoxList chklist_Trade = (CheckBoxList)dr.FindControl("chklist_Trade");
                        string chklist = dsJobPreview.Tables[0].Rows[0]["Trade_Ids"].ToString();
                        string[] chklistids = chklist.Split(',');
                        for (int i = 0; i < chklistids.Length; i++)
                        {
                            foreach (ListItem li in chklist_Trade.Items)
                            {
                                if (li.Value == chklistids[i].ToString())
                                {
                                    li.Selected = true;
                                }
                            }
                        }
                    }
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Educational_other_information"].ToString()))
                {
                    lbl_edu_other_info.Text = dsJobPreview.Tables[0].Rows[0]["Educational_other_information"].ToString();
                }
                #endregion

                #region Test Center
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["test_center_ids"].ToString()))
                {
                    string TestCenter = dsJobPreview.Tables[0].Rows[0]["test_center_ids"].ToString();
                    string[] chk = TestCenter.Split(',');
                    for (int i = 0; i < chk.Length; i++)
                    {
                        foreach (GridViewRow dr in gvTest_center.Rows)
                        {
                            CheckBox chkbox = (CheckBox)dr.FindControl("chk_test_center");
                            Label lbl_degree_id = (Label)dr.FindControl("lbl_test_center_id");
                            if (lbl_degree_id.Text.ToString() == chk[i])
                            {
                                chkbox.Checked = true;
                            }
                        }
                    }
                }
                #endregion

                #region Job Description
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Stipend"].ToString()))
                {
                    lbl_Stipend.Text = dsJobPreview.Tables[0].Rows[0]["Stipend"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Job_description"].ToString()))
                {
                    lbl_job_description.Text = dsJobPreview.Tables[0].Rows[0]["Job_description"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["JobInstructions"].ToString()))
                {
                    lbl_JobInstructions.Text = dsJobPreview.Tables[0].Rows[0]["JobInstructions"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Job_other_information"].ToString()))
                {
                    lbl_job_other_info.Text = dsJobPreview.Tables[0].Rows[0]["Job_other_information"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Document_Ids"].ToString()))
                {
                    string document_id = dsJobPreview.Tables[0].Rows[0]["Document_Ids"].ToString();
                    string[] document = document_id.Split(',');
                    for (int index = 0; index < gvDocuments.Rows.Count; index++)
                    {
                        CheckBox selectchk = (CheckBox)gvDocuments.Rows[index].FindControl("selectchk");
                        Label lbl_document_Id = (Label)gvDocuments.Rows[index].FindControl("lbl_document_Id");
                        for (int i = 0; i < document.Length; i++)
                        {
                            if (lbl_document_Id.Text.ToString() == document[i].ToString())
                            {
                                selectchk.Checked = true;
                            }
                        }
                    }
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Upload_file_name"].ToString()))
                {
                    anc_FileUpload1.HRef = "~/writereaddata/" + dsJobPreview.Tables[0].Rows[0]["Upload_file_name"].ToString() + "";
                    lbl_FileUpload1.Text = dsJobPreview.Tables[0].Rows[0]["Upload_file_name"].ToString();
                }
                #endregion
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindDataDynamic()
    {
        try
        {
            DataSet ds = new DataSet();
            ds = objJob.App_GetDynamicDataByJobId(Convert.ToInt32(objdal.Decode(Request.QueryString["id"])));
            if (ds.Tables[0].Rows.Count > 0)
            {
                GvBindDynamic.DataSource = ds.Tables[0];
                GvBindDynamic.DataBind();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindIntaernalDoc()
    {
        try
        {
            DataSet ds = new DataSet();
            ds = objJob.App_GetInternalDocDataByJobId(Convert.ToInt32(objdal.Decode(Request.QueryString["id"])));
            if (ds.Tables[0].Rows.Count > 0)
            {
                GvBindDocuments.DataSource = ds.Tables[0];
                GvBindDocuments.DataBind();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #endregion

    #region Gridview Events

    protected void gvEducation_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowIndex < 0)
                return;
            CheckBox chk_Education = (CheckBox)e.Row.FindControl("chk_Education");
            Label lbl_Education_id = (Label)e.Row.FindControl("lbl_Education_id");
            CheckBoxList chklist_Trade = (CheckBoxList)e.Row.FindControl("chklist_Trade");
            DataSet dsTrades = objMst.App_GetTradesByEducationId(lbl_Education_id.Text.ToString());
            if (dsTrades.Tables[0].Rows.Count > 0)
            {
                DataTable dtTrades = dsTrades.Tables[0];
                dtTrades.DefaultView.RowFilter = "Status='APP'";
                chklist_Trade.DataSource = dtTrades.DefaultView;
                chklist_Trade.DataTextField = "Trade_Name";
                chklist_Trade.DataValueField = "Trade_Id";
                chklist_Trade.DataBind();
            }

            DataSet dsEducationMode = objMst.App_GetEducationMode();
            CheckBoxList chklistMode = (CheckBoxList)e.Row.FindControl("chklistMode");
            chklistMode.DataSource = dsEducationMode;
            chklistMode.DataTextField = "Education_Mode";
            chklistMode.DataValueField = "EducationMode_ID";
            chklistMode.DataBind();

            DataSet dsGetMode = objJob.App_GetModeByEducationIdAndJobId(objdal.Decode(Request.QueryString["id"]).ToString(), lbl_Education_id.Text.ToString());
            if (dsGetMode.Tables[0].Rows.Count > 0)
            {
                string chklist = dsGetMode.Tables[0].Rows[0]["Mode"].ToString();
                string[] chklistids = chklist.Split(',');
                for (int i = 0; i < chklistids.Length; i++)
                {
                    foreach (ListItem li in chklistMode.Items)
                    {
                        if (li.Value == chklistids[i].ToString())
                        {
                            li.Selected = true;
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

    protected void btnEdit_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("Apprentice_JobPost.aspx?id=" + Request.QueryString["id"].ToString(), false);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btnSaveNpostlater_Click(object sender, EventArgs e)
    {
        try
        {
            int JobId = Convert.ToInt32(objdal.Decode(Request.QueryString["id"]));
            string IsPosted = " UPDATE [dbo_mdl].[tbl_App_post_job] SET IsPosted='N' WHERE Id=" + JobId + " ";
            int i = objdal.ExecNonQuery(IsPosted);
            Response.Redirect("Apprentice_UpcomJobList.aspx", false);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        try
        {
            int JobId = Convert.ToInt32(objdal.Decode(Request.QueryString["id"]));
            string IsPosted = " UPDATE [dbo_mdl].[tbl_App_post_job] SET IsPosted='Y' WHERE Id=" + JobId + " ";
            int i = objdal.ExecNonQuery(IsPosted);
            Response.Redirect("Apprentice_JobList.aspx", false);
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

    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    #endregion

}