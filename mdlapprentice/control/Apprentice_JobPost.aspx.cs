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

public partial class MDLApprentice_control_Apprentice_JobPost : ApprenticePortalAdminSession
{
    jobportal objdal = new jobportal();
    IApp_AdminMasters objMst = new App_AdminMasters();
    IApprentice_Admin objJob = new Apprentice_Admin();
    string resume = "";
    Validate objvalid = new Validate();

    #region Page Load

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");
            if (!IsPostBack)
            {
                if (Session["Login_cat"] != null)
                {
                    GroupName();
                    LoadTestCenter();
                    LoadDocumentlist();
                    txt_last_date_apply.Attributes.Add("ReadOnly", "ReadOnly");
                    txt_job_post_date.Attributes.Add("ReadOnly", "ReadOnly");
                    txt_age_limit_on.Attributes.Add("ReadOnly", "ReadOnly");
                    if (Request.QueryString["id"] != null)
                    {
                        btnPreview.Text = "जॉब पोस्ट अद्यतन करें / Update Job Post";
                        BindDataDynamic();
                        BindInternalDocData();
                        BindData();
                    }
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
     
    #region Bind Functions

    private void GroupName()
    {
        try
        {
            DataSet dsGroup = objMst.App_GetGroupNames();
            if (dsGroup.Tables[0].Rows.Count > 0)
            {
                ddl_GroupName.Items.Add(new ListItem("Select", "0"));
                foreach (DataRow dr in dsGroup.Tables[0].Rows)
                {
                    ddl_GroupName.Items.Add(new ListItem(dr["Group_Name"].ToString(), dr["Group_Id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void LoadDivisions()
    {
        try
        {
            //string EducationID = "";
            //if (ddl_GroupName.SelectedValue.ToString() == "1")
            //{
            //    EducationID = "1";
            //}
            //else if (ddl_GroupName.SelectedValue.ToString() == "2")
            //{
            //    EducationID = "2";
            //}
            //else if (ddl_GroupName.SelectedValue.ToString() == "3")
            //{
            //    EducationID = "3";
            //}


            //DataSet dsTrades = objMst.App_GetTradesByEducationId(EducationID);
            DataSet dsTrades = objMst.App_GetTradesByGroupId(ddl_GroupName.SelectedValue.ToString());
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
            DataSet dsEducation = objMst.App_GetEducations(ddl_GroupName.SelectedValue.ToString());
            if (dsEducation.Tables[0].Rows.Count > 0)
            {
                gvEducation.DataSource = dsEducation.Tables[0];
                gvEducation.DataBind();

                foreach (GridViewRow dr in gvEducation.Rows)
                {
                    string Eduid = dsEducation.Tables[0].Rows[0]["Education_Id"].ToString();
                    CheckBox chk_Education = (CheckBox)dr.FindControl("chk_Education");
                    Label lbl_Education_id = (Label)dr.FindControl("lbl_Education_id");
                    CheckBoxList chklist_Trade = (CheckBoxList)dr.FindControl("chklist_Trade");
                    CheckBoxList chklistMode = (CheckBoxList)dr.FindControl("chklistMode");
                    //if (lbl_Education_id.Text.ToString() == "4" || lbl_Education_id.Text.ToString() == "5")
                    //{
                    //    chk_Education.Checked = true;
                    //    chk_Education.Enabled = false;
                    //    chklist_Trade.Visible = true;
                    //    chklistMode.Visible = true;
                    //}
                    
                }
            }
            chk_isSSC.Visible = false;
            chk_isITI.Visible = false;
            chk_isEight.Visible = false;
            chk_isgraduate.Visible = false;
            chk_isInstructor.Visible = false;
            chk_isExcellence.Visible = false;
            chk_isSSC.Checked = false;
            chk_isITI.Checked = false;
            chk_isEight.Checked = false;
            chk_isgraduate.Checked = false;
            chk_isInstructor.Checked = false;
            chk_isExcellence.Checked = false;
            if (ddl_GroupName.SelectedValue.ToString() == "1")
            {
                chk_isSSC.Visible = true;
                chk_isSSC.Checked = true;
            }
            if (ddl_GroupName.SelectedValue.ToString() == "2")
            {
                chk_isITI.Visible = true;
                chk_isITI.Checked = true;
            }
            if (ddl_GroupName.SelectedValue.ToString() == "3")
            {
                chk_isEight.Visible = true;
                chk_isEight.Checked = true;
            }
            if (ddl_GroupName.SelectedValue.ToString() == "4")
            {
                chk_isgraduate.Visible = true;
                chk_isgraduate.Checked = true;
            }
            if (ddl_GroupName.SelectedValue.ToString() == "5")
            {
                chk_isInstructor.Visible = true;
                chk_isInstructor.Checked = true;
            }
            if (ddl_GroupName.SelectedValue.ToString() == "6")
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
            //if (ddl_GroupName.SelectedValue.ToString() != "0")
            //{
            //    DataSet ds = objMst.App_GetDocuments_byGroupname(ddl_GroupName.SelectedValue.ToString());
            //    if (ds.Tables[0].Rows.Count > 0)
            //    {
            //        string document_id = ds.Tables[0].Rows[0]["Document_Ids"].ToString();
            //        string[] document = document_id.Split(',');
            //        for (int index = 0; index < gvDocuments.Rows.Count; index++)
            //        {
            //            CheckBox selectchk = (CheckBox)gvDocuments.Rows[index].FindControl("selectchk");
            //            Label lbl_document_Id = (Label)gvDocuments.Rows[index].FindControl("lbl_document_Id");
            //            for (int i = 0; i < document.Length; i++)
            //            {
            //                if (lbl_document_Id.Text.ToString() == document[i].ToString())
            //                {
            //                    selectchk.Checked = true;
            //                    selectchk.Enabled = false;
            //                }
            //            }
            //        }
            //    }
            //}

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
            int JobId = Convert.ToInt32(objdal.Decode(Request.QueryString["id"]));
            DataSet dsJobPreview = objJob.App_GetJobPostDetails(JobId);
            if (dsJobPreview.Tables[0].Rows.Count > 0)
            {
                #region Basic Information
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Job_post_date"].ToString()))
                {
                    txt_job_post_date.Text = dsJobPreview.Tables[0].Rows[0]["Job_post_date"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Last_date_apply"].ToString()))
                {
                    txt_last_date_apply.Text = dsJobPreview.Tables[0].Rows[0]["Last_date_apply"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Job_post_Time"].ToString()))
                {
                    txt_job_post_date_time.Text = dsJobPreview.Tables[0].Rows[0]["Job_post_Time"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Last_date_apply_Time"].ToString()))
                {
                    txt_last_date_apply_time.Text = dsJobPreview.Tables[0].Rows[0]["Last_date_apply_Time"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Advertisement_no"].ToString()))
                {
                    txt_advertisement_no.Text = dsJobPreview.Tables[0].Rows[0]["Advertisement_no"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["GroupId"].ToString()))
                {
                    ddl_GroupName.Items.FindByValue(dsJobPreview.Tables[0].Rows[0]["GroupId"].ToString()).Selected = true;
                    if (dsJobPreview.Tables[0].Rows[0]["GroupId"].ToString() != "0")
                    {
                        LoadDivisions();
                        BindEducationData();
                        LoadDocumentlist();
                    }
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Job_title"].ToString()))
                {
                    txt_job_title.Text = dsJobPreview.Tables[0].Rows[0]["Job_title"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Job_title_Hindi"].ToString()))
                {
                    txt_job_titleHindi.Value = dsJobPreview.Tables[0].Rows[0]["Job_title_Hindi"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Job_requirement"].ToString()))
                {
                    txt_JobRequirement.Text = dsJobPreview.Tables[0].Rows[0]["Job_requirement"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Total_post"].ToString()))
                {
                    txt_total_post.Text = dsJobPreview.Tables[0].Rows[0]["Total_post"].ToString();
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
                    txt_general_post.Text = dsJobPreview.Tables[0].Rows[0]["General_post"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["General_age_relaxation"].ToString()))
                {
                    txt_general_relaxation.Text = dsJobPreview.Tables[0].Rows[0]["General_age_relaxation"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["General_Mark"].ToString()))
                {
                    txt_generalmarks.Text = dsJobPreview.Tables[0].Rows[0]["General_Mark"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["General_fees"].ToString()))
                {
                    txt_general_fees.Text = dsJobPreview.Tables[0].Rows[0]["General_fees"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Obc_post"].ToString()))
                {
                    txt_obccl_post.Text = dsJobPreview.Tables[0].Rows[0]["Obc_post"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Obc_age_relaxation"].ToString()))
                {
                    txt_obccl_relaxation.Text = dsJobPreview.Tables[0].Rows[0]["Obc_age_relaxation"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Obc_Mark"].ToString()))
                {
                    txt_obcclmarks.Text = dsJobPreview.Tables[0].Rows[0]["Obc_Mark"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Obc_fees"].ToString()))
                {
                    txt_obccl_fees.Text = dsJobPreview.Tables[0].Rows[0]["Obc_fees"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Obc_ncl_post"].ToString()))
                {
                    txt_obcncl_post.Text = dsJobPreview.Tables[0].Rows[0]["Obc_ncl_post"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Obc_ncl_age_relaxation"].ToString()))
                {
                    txt_obcncl_relaxation.Text = dsJobPreview.Tables[0].Rows[0]["Obc_ncl_age_relaxation"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Obc_ncl_Mark"].ToString()))
                {
                    txt_obcnclmarks.Text = dsJobPreview.Tables[0].Rows[0]["Obc_ncl_Mark"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Obc_ncl_fees"].ToString()))
                {
                    txt_obcncl_fees.Text = dsJobPreview.Tables[0].Rows[0]["Obc_ncl_fees"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Sc_post"].ToString()))
                {
                    txt_sc_post.Text = dsJobPreview.Tables[0].Rows[0]["Sc_post"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Sc_age_relaxation"].ToString()))
                {
                    txt_sc_relaxation.Text = dsJobPreview.Tables[0].Rows[0]["Sc_age_relaxation"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Sc_Mark"].ToString()))
                {
                    txt_scmarks.Text = dsJobPreview.Tables[0].Rows[0]["Sc_Mark"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Sc_fees"].ToString()))
                {
                    txt_sc_fees.Text = dsJobPreview.Tables[0].Rows[0]["Sc_fees"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["St_post"].ToString()))
                {
                    txt_st_post.Text = dsJobPreview.Tables[0].Rows[0]["St_post"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["St_age_relaxation"].ToString()))
                {
                    txt_st_relaxation.Text = dsJobPreview.Tables[0].Rows[0]["St_age_relaxation"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["St_Mark"].ToString()))
                {
                    txt_stmarks.Text = dsJobPreview.Tables[0].Rows[0]["St_Mark"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["St_fees"].ToString()))
                {
                    txt_st_fees.Text = dsJobPreview.Tables[0].Rows[0]["St_fees"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["AFC_Post"].ToString()))
                {
                    txt_afc_post.Text = dsJobPreview.Tables[0].Rows[0]["AFC_Post"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["AFC_Age_Relaxation"].ToString()))
                {
                    txt_afc_relaxation.Text = dsJobPreview.Tables[0].Rows[0]["AFC_Age_Relaxation"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["AFC_Mark"].ToString()))
                {
                    txt_afcmarks.Text = dsJobPreview.Tables[0].Rows[0]["AFC_Mark"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["AFC_Fees"].ToString()))
                {
                    txt_afc_fees.Text = dsJobPreview.Tables[0].Rows[0]["AFC_Fees"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Vh_post"].ToString()))
                {
                    txt_vh.Text = dsJobPreview.Tables[0].Rows[0]["Vh_post"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Vh_age_relaxation"].ToString()))
                {
                    txt_vh_relaxation.Text = dsJobPreview.Tables[0].Rows[0]["Vh_age_relaxation"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Hh_post"].ToString()))
                {
                    txt_hh.Text = dsJobPreview.Tables[0].Rows[0]["Hh_post"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Hh_age_relaxation"].ToString()))
                {
                    txt_hh_relaxation.Text = dsJobPreview.Tables[0].Rows[0]["Hh_age_relaxation"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Oh_post"].ToString()))
                {
                    txt_oh.Text = dsJobPreview.Tables[0].Rows[0]["Oh_post"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Oh_age_relaxation"].ToString()))
                {
                    txt_oh_relaxation.Text = dsJobPreview.Tables[0].Rows[0]["Oh_age_relaxation"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Physical_disability_post"].ToString()))
                {
                    txt_phy_dis_post.Text = dsJobPreview.Tables[0].Rows[0]["Physical_disability_post"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Physical_disability_age_relaxation"].ToString()))
                {
                    txt_phy_dis_relaxation.Text = dsJobPreview.Tables[0].Rows[0]["Physical_disability_age_relaxation"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Physical_disability_Mark"].ToString()))
                {
                    txt_phydismarks.Text = dsJobPreview.Tables[0].Rows[0]["Physical_disability_Mark"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Physical_disability_fees"].ToString()))
                {
                    txt_phy_dis_fees.Text = dsJobPreview.Tables[0].Rows[0]["Physical_disability_fees"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["division_NoOfposts"].ToString()))
                {
                    string divisionsplit = dsJobPreview.Tables[0].Rows[0]["division_NoOfposts"].ToString();
                    string[] div = divisionsplit.Split(',');
                    for (int index = 0; index < div.Length; index++)
                    {
                        TextBox txtDivisionPosts = (TextBox)gvDivision.Rows[index].FindControl("txtDivisionPosts");
                        txtDivisionPosts.Text = div[index];
                    }
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Age_limit_on"].ToString()))
                {
                    txt_age_limit_on.Text = dsJobPreview.Tables[0].Rows[0]["Age_limit_on"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Post_age_min"].ToString()))
                {
                    txt_age_min.Text = dsJobPreview.Tables[0].Rows[0]["Post_age_min"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Post_age_max"].ToString()))
                {
                    txt_age_on.Text = dsJobPreview.Tables[0].Rows[0]["Post_age_max"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["UpperAgeAfterRelaxation"].ToString()))
                {
                    txtUpperAgelimit.Text = dsJobPreview.Tables[0].Rows[0]["UpperAgeAfterRelaxation"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Post_other_information"].ToString()))
                {
                    txt_post_other_info.Text = dsJobPreview.Tables[0].Rows[0]["Post_other_information"].ToString();
                }

                //Mew code Added
               
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["EWS_post"].ToString()))
                {
                    txt_EWS_Post.Text = dsJobPreview.Tables[0].Rows[0]["EWS_post"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["EWS_age_relaxation"].ToString()))
                {
                    txt_EWS_relaxation.Text = dsJobPreview.Tables[0].Rows[0]["EWS_age_relaxation"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["EWS_fees"].ToString()))
                {
                    txt_EWS_fees.Text = dsJobPreview.Tables[0].Rows[0]["EWS_fees"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["EWS_Mark"].ToString()))
                {
                    txt_EWSmarks.Text = dsJobPreview.Tables[0].Rows[0]["EWS_Mark"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["SEBC_post"].ToString()))
                {
                    txt_SEBC_post.Text = dsJobPreview.Tables[0].Rows[0]["SEBC_post"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["SEBC_age_relaxation"].ToString()))
                {
                    txt_SEBC_relaxation.Text = dsJobPreview.Tables[0].Rows[0]["SEBC_age_relaxation"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["SEBC_fees"].ToString()))
                {
                    txt_SEBC_fees.Text = dsJobPreview.Tables[0].Rows[0]["SEBC_fees"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["SEBC_Mark"].ToString()))
                {
                    txt_SEBCmarks.Text = dsJobPreview.Tables[0].Rows[0]["SEBC_Mark"].ToString();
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
                    txt_edu_other_info.Text = dsJobPreview.Tables[0].Rows[0]["Educational_other_information"].ToString();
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
                    txt_Stipend.Text = dsJobPreview.Tables[0].Rows[0]["Stipend"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Job_description"].ToString()))
                {
                    txt_job_description.Text = dsJobPreview.Tables[0].Rows[0]["Job_description"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["JobInstructions"].ToString()))
                {
                    txtJobInstructions.Value = dsJobPreview.Tables[0].Rows[0]["JobInstructions"].ToString();
                }
                if (!string.IsNullOrEmpty(dsJobPreview.Tables[0].Rows[0]["Job_other_information"].ToString()))
                {
                    txt_job_other_info.Text = dsJobPreview.Tables[0].Rows[0]["Job_other_information"].ToString();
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
                    lbl_FileUpload1.Visible = true;
                    lbtn_remove.Visible = true;
                    rfv_FileUpload1.Enabled = false;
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
                GvBindDynamic.Visible = true;
                lblGvBindDynamic.Visible = true;
                GvBindDynamic.DataSource = ds.Tables[0];
                GvBindDynamic.DataBind();
            }
            else
            {
                GvBindDynamic.Visible = false;
                lblgvDynamicField.Visible = false;

            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindInternalDocData()
    {
        try
        {
            DataSet ds = new DataSet();
            ds = objJob.App_GetInternalDocDataByJobId(Convert.ToInt32(objdal.Decode(Request.QueryString["id"])));

            if (ds.Tables[0].Rows.Count > 0)
            {
                GvBindDocuments.Visible = true;
                lblGvBindDocuments.Visible = true;
                GvBindDocuments.DataSource = ds.Tables[0];
                GvBindDocuments.DataBind();
            }
            else
            {
                GvBindDocuments.Visible = false;
                lblGvBindDocuments.Visible = false;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindPhysicalPost()
    {
        try
        {

            int vh = 0;
            int hh = 0;
            int oh = 0;

            if (chk_vh.Checked)
            {
                vh = Convert.ToInt32(txt_vh.Text.ToString());
            }
            if (chk_hh.Checked)
            {
                hh = Convert.ToInt32(txt_hh.Text.ToString());
            }
            if (chk_oh.Checked)
            {
                oh = Convert.ToInt32(txt_oh.Text.ToString());
            }

            txt_phy_dis_post.Text = (vh + hh + oh).ToString();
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

            if (Request.QueryString["id"] != null && lbl_Education_id.Text.ToString() != "")
            {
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
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #endregion

    #region Selected Index Changed

    protected void ddl_GroupName_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            LoadDivisions();
            BindEducationData();
            LoadDocumentlist();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void chk_Education_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chk_Education = (CheckBox)sender;
        if (chk_Education.Checked)
        {
            GridViewRow gr = (GridViewRow)((CheckBox)sender).Parent.Parent;
            CheckBoxList chklist_Trade = (CheckBoxList)gvEducation.Rows[gr.RowIndex].FindControl("chklist_Trade");
            CheckBoxList chklistMode = (CheckBoxList)gvEducation.Rows[gr.RowIndex].FindControl("chklistMode");
            chklist_Trade.Visible = true;
            chklistMode.Visible = true;
        }
        else
        {
            GridViewRow gr = (GridViewRow)((CheckBox)sender).Parent.Parent;
            CheckBoxList chklist_Trade = (CheckBoxList)gvEducation.Rows[gr.RowIndex].FindControl("chklist_Trade");
            CheckBoxList chklistMode = (CheckBoxList)gvEducation.Rows[gr.RowIndex].FindControl("chklistMode");
            chklist_Trade.Visible = false;
            chklistMode.Visible = false;
            chklist_Trade.ClearSelection();
            chklistMode.ClearSelection();
        }
        hf_Course.Value = "2";
    }

    protected void chk_PhyCat_CheckedChanged(object sender, EventArgs e)
    {
        if (chk_vh.Checked || chk_hh.Checked || chk_oh.Checked)
        {
            chk_pd.Checked = true;
            BindPhysicalPost();
            hf_Course.Value = "1";
        }
        else
        {
            chk_pd.Checked = false;
        }
    }

    protected void txt_PhyCat_OnTextChanged(object sender, EventArgs e)
    {
        try
        {
            BindPhysicalPost();
            hf_Course.Value = "1";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #endregion

    #region Button Click Event

    protected void GenerateRowsField(object sender, EventArgs e)
    {
        try
        {
            hf_Course.Value = "4";
            int numbers = int.Parse(this.txtNumbsersField.Text.Trim());
            if (numbers <= 5)
            {
                int gvrows = Convert.ToInt32(GvBindDynamic.Rows.Count.ToString());
                int checkRow = numbers + gvrows;

                if (checkRow <= 5)
                {
                    DataTable dt = new DataTable();
                    dt.Columns.Add("ID", typeof(string));
                    dt.Columns.Add("Name", typeof(string));
                    dt.Columns.Add("Number", typeof(int));
                    for (int i = 0; i < numbers; i++)
                    {
                        dt.Rows.Add("", "", null);
                    }
                    gvDynamicField.DataSource = dt;
                    gvDynamicField.DataBind();
                    btnGenerateRowField.Visible = false;
                    lbl_msg.Visible = false;
                    lblNumbsersField.Visible = false;
                    txtNumbsersField.Visible = false;
                    lblgvDynamicField.Visible = true;
                }
                else
                {
                    lbl_msg.Text = "Please select Dynamic Field";
                }
            }
            else
            {
                lbl_msg.Text = "Please select Dynamic Field";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void GenerateRows(object sender, EventArgs e)
    {
        try
        {
            hf_Course.Value = "4";
            int numbers = int.Parse(this.txtNumbsers.Text.Trim());
            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("Number", typeof(int));
            for (int i = 0; i < numbers; i++)
            {
                dt.Rows.Add("", "", null);
            }
            gvInternalDocument.DataSource = dt;
            gvInternalDocument.DataBind();
            btnGenerateRow.Visible = false;
            lblgvInternalDocument.Visible = true;
            lblNumbsers.Visible = false;
            txtNumbsers.Visible = false;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void lbtn_remove_Click(object sender, EventArgs e)
    {
        try
        {
            lbl_FileUpload1.Text = "";
            lbtn_remove.Visible = false;
            rfv_FileUpload1.Enabled = true;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void imgbtndeleteDynamicField_Click(object sender, EventArgs e)
    {
        try
        {
            int id = Convert.ToInt32(((ImageButton)sender).CommandArgument.ToString());
            string msg = objJob.App_DeleteDynamicField(id);
            if (msg == "1")
            {
                BindDataDynamic();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void imgbtndelete_Click(object sender, EventArgs e)
    {
        try
        {
            int id = Convert.ToInt32(((ImageButton)sender).CommandArgument.ToString());
            string msg = objJob.App_DeleteInternalDoc(id);
            if (msg == "1")
            {
                BindInternalDocData();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btn_Preview_Click(object sender, EventArgs e)
    {
        // try
        // {
            GetInetrnalDoc();
            if(count ==0)
            {
                if (Page.IsValid)
                {



                    #region Job Post Total Count With Distribution Count & Division Count
                    string IsNoOfPost = CheckDivisionPost();
                    if (IsNoOfPost == "1")
                    {
                        hf_Course.Value = "5";
                        ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('No. of division posts are not matcheing with total no of posts');", true);
                        return;
                    }

                    int TotalJobPost = Convert.ToInt32(txt_total_post.Text.ToString());
                    if (TotalJobPost <= 0)
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('Total Number of Post can not be Zero');", true);
                        return;
                    }

                    int CategaryTotalJobpostCount = 0;

                    if (chk_general.Checked)
                    {
                        CategaryTotalJobpostCount = CategaryTotalJobpostCount + Convert.ToInt32(txt_general_post.Text.ToString());
                    }
                    if (chk_obccl.Checked)
                    {
                        CategaryTotalJobpostCount = CategaryTotalJobpostCount + Convert.ToInt32(txt_obccl_post.Text.ToString());
                    }
                    if (chk_obcncl.Checked)
                    {
                        CategaryTotalJobpostCount = CategaryTotalJobpostCount + Convert.ToInt32(txt_obcncl_post.Text.ToString());
                    }
                    if (chk_sc.Checked)
                    {
                        CategaryTotalJobpostCount = CategaryTotalJobpostCount + Convert.ToInt32(txt_sc_post.Text.ToString());
                    }
                    if (chk_st.Checked)
                    {
                        CategaryTotalJobpostCount = CategaryTotalJobpostCount + Convert.ToInt32(txt_st_post.Text.ToString());
                    }
                    if (chk_afc.Checked)
                    {
                        CategaryTotalJobpostCount = CategaryTotalJobpostCount + Convert.ToInt32(txt_afc_post.Text.ToString());
                    }
                    if (chk_vh.Checked)
                    {
                        CategaryTotalJobpostCount = CategaryTotalJobpostCount + Convert.ToInt32(txt_vh.Text.ToString());
                    }
                    if (chk_hh.Checked)
                    {
                        CategaryTotalJobpostCount = CategaryTotalJobpostCount + Convert.ToInt32(txt_hh.Text.ToString());
                    }
                    if (chk_oh.Checked)
                    {
                        CategaryTotalJobpostCount = CategaryTotalJobpostCount + Convert.ToInt32(txt_oh.Text.ToString());
                    }

                    // New code added

                    if (chk_EWS.Checked)
                    {
                        CategaryTotalJobpostCount = CategaryTotalJobpostCount + Convert.ToInt32(txt_EWS_Post.Text.ToString());
                    }
                    if (chk_SEBC.Checked)
                    {
                        CategaryTotalJobpostCount = CategaryTotalJobpostCount + Convert.ToInt32(txt_SEBC_post.Text.ToString());
                    }



                    if (CategaryTotalJobpostCount != TotalJobPost)
                    {
                        hf_Course.Value = "1";
                        ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('Categary wise Job post count not matches with Total number of Job Post');", true);
                        return;
                    }

                    #endregion

                    System.Text.RegularExpressions.Regex rx = new System.Text.RegularExpressions.Regex("<[^>]*>");
                    object[] insertdata = new object[81];

                #region Basic Information
                // insertdata[0] = Convert.ToDateTime((txt_job_post_date.Text)+ " " + (txt_job_post_date_time.Text.Trim()) + ":00").ToString("yyyy/MM/dd hh:mm:ss tt");
                insertdata[0] = Convert.ToDateTime((objdal.DateConvert(txt_job_post_date.Text.ToString()) + " " + txt_job_post_date_time.Text.Trim() + ":00"));
                //+ " " + txt_job_post_date_time.Text.Trim() + ":00");
                // insertdata[1] = Convert.ToDateTime((txt_last_date_apply.Text)+ " " + (txt_last_date_apply_time.Text.Trim()) + ":00").ToString("yyyy/MM/dd hh:mm:ss tt");
                insertdata[1] = Convert.ToDateTime((objdal.DateConvert(txt_last_date_apply.Text.ToString()) + " " + txt_last_date_apply_time.Text.Trim() + ":00"));
                //+ " " + txt_last_date_apply_time.Text.Trim() + ":00");
                //insertdata[2] = txt_advertisement_no.Text.ToString().Trim();
                //insertdata[2] = txt_advertisement_no.Text.ToString().Trim();
                insertdata[2] = rx.Replace(txt_advertisement_no.Text.ToString(), "");
                    insertdata[3] = txt_job_title.Text.ToString().Trim();
                    if (!string.IsNullOrEmpty(txt_job_titleHindi.Value.ToString().Trim()))
                    {
                        insertdata[4] = Regex.Replace((txt_job_titleHindi.Value).ToString().Trim(), "<.*?>", String.Empty);
                    }
                    else
                    {
                        insertdata[4] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_JobRequirement.Text.ToString().Trim()))
                    {
                        insertdata[5] = txt_JobRequirement.Text.ToString().Trim();
                    }
                    else
                    {
                        insertdata[5] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_total_post.Text.ToString().Trim()))
                    {
                        insertdata[6] = Convert.ToInt32(txt_total_post.Text.ToString().Trim());
                    }
                    else
                    {
                        insertdata[6] = DBNull.Value;
                    }
                    #endregion

                    #region Qualifying Requirements 
                    string jp_of = "";
                    if (chk_general.Checked) { jp_of = "general,"; } else { jp_of = ""; }
                    if (chk_obccl.Checked) { jp_of = jp_of + "obccl,"; } else { jp_of = jp_of; }
                    if (chk_obcncl.Checked) { jp_of = jp_of + "obcncl,"; } else { jp_of = jp_of; }
                    if (chk_sc.Checked) { jp_of = jp_of + "sc,"; } else { jp_of = jp_of; }
                    if (chk_st.Checked) { jp_of = jp_of + "st,"; } else { jp_of = jp_of; }
                    if (chk_afc.Checked) { jp_of = jp_of + "afc,"; } else { jp_of = jp_of; }
                    if (chk_vh.Checked) { jp_of = jp_of + "vh,"; } else { jp_of = jp_of; }
                    if (chk_hh.Checked) { jp_of = jp_of + "hh,"; } else { jp_of = jp_of; }
                    if (chk_oh.Checked) { jp_of = jp_of + "oh,"; } else { jp_of = jp_of; }
                    if (chk_pd.Checked) { jp_of = jp_of + "pd,"; } else { jp_of = jp_of; }
                    //
                    if (chk_EWS.Checked) { jp_of = jp_of + "ews,"; } else { jp_of = jp_of; }
                    if (chk_SEBC.Checked) { jp_of = jp_of + "sebc,"; } else { jp_of = jp_of; }

                    insertdata[7] = jp_of.Trim(',');
                    if (!string.IsNullOrEmpty(txt_general_post.Text.ToString().Trim()))
                    {
                        insertdata[8] = Convert.ToInt32(txt_general_post.Text.ToString().Trim());
                    }
                    else
                    {
                        insertdata[8] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_general_relaxation.Text.ToString().Trim()))
                    {
                        insertdata[9] = Convert.ToInt32(txt_general_relaxation.Text.ToString().Trim());
                    }
                    else
                    {
                        insertdata[9] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_general_fees.Text.ToString().Trim()))
                    {
                        insertdata[10] = Convert.ToDouble(txt_general_fees.Text.ToString().Trim());
                    }
                    else
                    {
                        insertdata[10] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_obccl_post.Text.ToString().Trim()))
                    {
                        insertdata[11] = Convert.ToInt32(txt_obccl_post.Text.ToString().Trim());
                    }
                    else
                    {
                        insertdata[11] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_obccl_relaxation.Text.ToString().Trim()))
                    {
                        insertdata[12] = Convert.ToInt32(txt_obccl_relaxation.Text.ToString().Trim());
                    }
                    else
                    {
                        insertdata[12] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_obccl_fees.Text.ToString().Trim()))
                    {
                        insertdata[13] = Convert.ToDouble(txt_obccl_fees.Text.ToString().Trim());
                    }
                    else
                    {
                        insertdata[13] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_obcncl_post.Text.ToString().Trim()))
                    {
                        insertdata[14] = Convert.ToInt32(txt_obcncl_post.Text.ToString().Trim());
                    }
                    else
                    {
                        insertdata[14] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_obcncl_relaxation.Text.ToString().Trim()))
                    {
                        insertdata[15] = Convert.ToInt32(txt_obcncl_relaxation.Text.ToString().Trim());
                    }
                    else
                    {
                        insertdata[15] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_obcncl_fees.Text.ToString().Trim()))
                    {
                        insertdata[16] = Convert.ToDouble(txt_obcncl_fees.Text.ToString().Trim());
                    }
                    else
                    {
                        insertdata[16] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_sc_post.Text.ToString().Trim()))
                    {
                        insertdata[17] = Convert.ToInt32(txt_sc_post.Text.ToString().Trim());
                    }
                    else
                    {
                        insertdata[17] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_sc_relaxation.Text.ToString().Trim()))
                    {
                        insertdata[18] = Convert.ToInt32(txt_sc_relaxation.Text.ToString().Trim());
                    }
                    else
                    {
                        insertdata[18] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_sc_fees.Text.ToString().Trim()))
                    {
                        insertdata[19] = Convert.ToDouble(txt_sc_fees.Text.ToString().Trim());
                    }
                    else
                    {
                        insertdata[19] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_st_post.Text.ToString().Trim()))
                    {
                        insertdata[20] = Convert.ToInt32(txt_st_post.Text.ToString().Trim());
                    }
                    else
                    {
                        insertdata[20] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_st_relaxation.Text.ToString().Trim()))
                    {
                        insertdata[21] = Convert.ToInt32(txt_st_relaxation.Text.ToString().Trim());
                    }
                    else
                    {
                        insertdata[21] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_st_fees.Text.ToString().Trim()))
                    {
                        insertdata[22] = Convert.ToDouble(txt_st_fees.Text.ToString().Trim());
                    }
                    else
                    {
                        insertdata[22] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_afc_post.Text.ToString().Trim()))
                    {
                        insertdata[23] = DBNull.Value; // Convert.ToInt32(txt_afc_post.Text.ToString().Trim());
                    }
                    else
                    {
                        insertdata[23] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_afc_relaxation.Text.ToString().Trim()))
                    {
                        insertdata[24] = DBNull.Value; // Convert.ToInt32(txt_afc_relaxation.Text.ToString().Trim());
                    }
                    else
                    {
                        insertdata[24] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_afc_fees.Text.ToString().Trim()))
                    {
                        insertdata[25] = DBNull.Value; // Convert.ToDouble(txt_afc_fees.Text.ToString().Trim());
                    }
                    else
                    {
                        insertdata[25] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_vh.Text.ToString().Trim()))
                    {
                        insertdata[26] = Convert.ToInt32(txt_vh.Text.ToString().Trim());
                    }
                    else
                    {
                        insertdata[26] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_vh_relaxation.Text.ToString().Trim()))
                    {
                        insertdata[27] = Convert.ToInt32(txt_vh_relaxation.Text.ToString().Trim());
                    }
                    else
                    {
                        insertdata[27] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_hh.Text.ToString().Trim()))
                    {
                        insertdata[28] = Convert.ToInt32(txt_hh.Text.ToString().Trim());
                    }
                    else
                    {
                        insertdata[28] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_hh_relaxation.Text.ToString().Trim()))
                    {
                        insertdata[29] = Convert.ToInt32(txt_hh_relaxation.Text.ToString().Trim());
                    }
                    else
                    {
                        insertdata[29] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_oh.Text.ToString().Trim()))
                    {
                        insertdata[30] = Convert.ToInt32(txt_oh.Text.ToString().Trim());
                    }
                    else
                    {
                        insertdata[30] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_oh_relaxation.Text.ToString().Trim()))
                    {
                        insertdata[31] = Convert.ToInt32(txt_oh_relaxation.Text.ToString().Trim());
                    }
                    else
                    {
                        insertdata[31] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_phy_dis_post.Text.ToString().Trim()))
                    {
                        insertdata[32] = Convert.ToInt32(txt_phy_dis_post.Text.ToString().Trim());
                    }
                    else
                    {
                        insertdata[32] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_phy_dis_relaxation.Text.ToString().Trim()))
                    {
                        insertdata[33] = Convert.ToInt32(txt_phy_dis_relaxation.Text.ToString().Trim());
                    }
                    else
                    {
                        insertdata[33] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_phy_dis_fees.Text.ToString().Trim()))
                    {
                        insertdata[34] = Convert.ToDouble(txt_phy_dis_fees.Text.ToString().Trim());
                    }
                    else
                    {
                        insertdata[34] = DBNull.Value;
                    }

                    string division_id = "";
                    string divion_posts = "";
                    for (int index = 0; index < gvDivision.Rows.Count; index++)
                    {
                        Label lblDivisionId = (Label)gvDivision.Rows[index].FindControl("lblDivisionId");
                        TextBox txtDivisionPosts = (TextBox)gvDivision.Rows[index].FindControl("txtDivisionPosts");

                        division_id += lblDivisionId.Text.ToString() + ",";
                        divion_posts += txtDivisionPosts.Text.ToString() + ",";
                    }
                    division_id = division_id.TrimEnd(',');
                    divion_posts = divion_posts.TrimEnd(',');
                    insertdata[35] = division_id.ToString();
                    insertdata[36] = divion_posts.ToString();

                    insertdata[37] = Convert.ToDateTime(objdal.DateConvert(txt_age_limit_on.Text.ToString()));
                    if (!string.IsNullOrEmpty(txt_age_min.Text.ToString().Trim()))
                    {
                        insertdata[38] = txt_age_min.Text.ToString().Trim();
                    }
                    else
                    {
                        insertdata[38] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_age_on.Text.ToString().Trim()))
                    {
                        insertdata[39] = txt_age_on.Text.ToString().Trim();
                    }
                    else
                    {
                        insertdata[39] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txtUpperAgelimit.Text.ToString().Trim()))
                    {
                        insertdata[40] = txtUpperAgelimit.Text.ToString().Trim();
                    }
                    else
                    {
                        insertdata[40] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_post_other_info.Text.ToString().Trim()))
                    {
                        insertdata[41] = txt_post_other_info.Text.ToString().Trim();
                    }
                    else
                    {
                        insertdata[41] = DBNull.Value;
                    }
                    #endregion

                    #region Educational Qualification

                    if (chk_isEight.Checked)
                    {
                        insertdata[42] = "Y";
                    }
                    else
                    {
                        insertdata[42] = "N";
                    }
                    if (chk_isSSC.Checked)
                    {
                        insertdata[43] = "Y";
                    }
                    else
                    {
                        insertdata[43] = "N";
                    }
                    if (chk_isITI.Checked)
                    {
                        insertdata[44] = "Y";
                    }
                    else
                    {
                        insertdata[44] = "N";
                    }
                    if (chk_isgraduate.Checked)
                    {
                        insertdata[78] = "Y";
                    }
                    else
                    {
                        insertdata[78] = "N";
                    }
                    if (chk_isInstructor.Checked)
                    {
                        insertdata[79] = "Y";
                    }
                    else
                    {
                        insertdata[79] = "N";
                    }
                    if (chk_isExcellence.Checked)
                    {
                        insertdata[80] = "Y";
                    }
                    else
                    {
                        insertdata[80] = "N";
                    }
                    string Education_Id = "";
                    string TradeId = "";
                    foreach (GridViewRow dr in gvEducation.Rows)
                    {
                        CheckBox chk_Education = (CheckBox)dr.FindControl("chk_Education");
                        Label lbl_Education_id = (Label)dr.FindControl("lbl_Education_id");
                        if (chk_Education.Checked == true)
                        {
                            CheckBoxList chklist_Trade = (CheckBoxList)dr.FindControl("chklist_Trade");
                            foreach (ListItem Trade in chklist_Trade.Items)
                            {
                                if (Trade.Selected)
                                {
                                    TradeId += Trade.Value + ",";
                                }
                            }
                            Education_Id += lbl_Education_id.Text.ToString() + ",";
                        }
                    }
                    insertdata[45] = Education_Id.ToString().Trim(',');
                    insertdata[46] = TradeId.ToString().Trim(',');
                    insertdata[47] = DBNull.Value; //EduPercentage.ToString().Trim(',');
                    insertdata[48] = GetModeXml();
                    insertdata[49] = txt_edu_other_info.Text.ToString();
                    #endregion

                    #region Test Center 
                    string Testcenter_id = "";
                    foreach (GridViewRow dr in gvTest_center.Rows)
                    {
                        CheckBox chk_test_center = (CheckBox)dr.FindControl("chk_test_center");
                        Label lbl_test_center_id = (Label)dr.FindControl("lbl_test_center_id");
                        if (chk_test_center.Checked == true)
                        {
                            Testcenter_id += lbl_test_center_id.Text.ToString() + ",";
                        }
                    }
                    Testcenter_id = Testcenter_id.Trim(',');
                    if (!string.IsNullOrEmpty(Testcenter_id.ToString()))
                    {
                        insertdata[50] = Testcenter_id;
                    }
                    else
                    {
                        insertdata[50] = DBNull.Value;
                    }
                    #endregion

                    #region Job Description
                    if (!string.IsNullOrEmpty(txt_Stipend.Text.ToString().Trim()))
                    {
                        insertdata[51] = txt_Stipend.Text.ToString().Trim();
                    }
                    else
                    {
                        insertdata[51] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_job_description.Text.ToString().Trim()))
                    {
                        insertdata[52] = txt_job_description.Text.ToString().Trim();
                    }
                    else
                    {
                        insertdata[52] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txtJobInstructions.Value.ToString()))
                    {
                        insertdata[53] = txtJobInstructions.Value.ToString();
                    }
                    else
                    {
                        insertdata[53] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_job_other_info.Text.ToString().ToString()))
                    {
                        insertdata[54] = txt_job_other_info.Text.ToString().ToString();
                    }
                    else
                    {
                        insertdata[54] = DBNull.Value;
                    }
                    string DocumentId = "";
                    foreach (GridViewRow dr in gvDocuments.Rows)
                    {
                        CheckBox selectchk = (CheckBox)dr.FindControl("selectchk");
                        Label lbl_document_Id = (Label)dr.FindControl("lbl_document_Id");
                        if (selectchk.Checked == true)
                        {
                            DocumentId += lbl_document_Id.Text.ToString() + ",";
                        }
                    }
                    DocumentId = DocumentId.Trim(',');
                    if (!string.IsNullOrEmpty(DocumentId.ToString()))
                    {
                        insertdata[55] = DocumentId.ToString();
                    }
                    else
                    {
                        insertdata[55] = DBNull.Value;
                    }
                    insertdata[56] = GetDynamicField();
                    // insertdata[57] = GetInetrnalDoc();
                    insertdata[57] = PDF_XML;
                    if (FileUpload1.HasFile)
                    {
                        if (FileUpload1.PostedFile.ContentLength < 4096001)
                        {
                            var extension = objvalid.GetFileExtType(FileUpload1.FileBytes).ToUpper();

                            var allowedExtensionsStr = "PDF";

                            var allowedExtensions = allowedExtensionsStr.Split(',').ToList();
                            if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
                            {
                                string exxt = System.IO.Path.GetExtension(FileUpload1.PostedFile.FileName);
                                if (exxt != "")
                                {
                                    if (exxt.ToLower() == ".pdf")
                                    {
                                        insertdata[58] = getfile(FileUpload1);
                                    }
                                    else
                                    {
                                        lbl_msg.ForeColor = Color.Maroon;
                                        lbl_msg.Text = "Invalid File Format";
                                        return;
                                    }
                                }
                            }
                            else
                            {
                                lbl_msg.ForeColor = Color.Maroon;
                                lbl_msg.Text = "Invalid File Format";
                                return;
                            }
                        }
                        else
                        {
                            lbl_msg.ForeColor = Color.Maroon;
                            lbl_msg.Text = "Uploaded file size exceeds";
                            return;
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(lbl_FileUpload1.Text.ToString()))
                        {
                            insertdata[58] = lbl_FileUpload1.Text.ToString();
                        }
                        else
                        {
                            insertdata[58] = DBNull.Value;
                        }
                    }
                    #endregion

                    insertdata[59] = Session["User_id"].ToString();
                    insertdata[60] = IpAddress();
                    insertdata[61] = ddl_GroupName.SelectedValue.ToString().Trim();

                    #region Category wise minimum percentage
                    if (!string.IsNullOrEmpty(txt_generalmarks.Text.ToString().Trim()))
                    {
                        insertdata[62] = txt_generalmarks.Text.ToString().Trim();
                    }
                    else
                    {
                        insertdata[62] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_obcclmarks.Text.ToString().Trim()))
                    {
                        insertdata[63] = txt_obcclmarks.Text.ToString().Trim();
                    }
                    else
                    {
                        insertdata[63] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_obcnclmarks.Text.ToString().Trim()))
                    {
                        insertdata[64] = txt_obcnclmarks.Text.ToString().Trim();
                    }
                    else
                    {
                        insertdata[64] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_scmarks.Text.ToString().Trim()))
                    {
                        insertdata[65] = txt_scmarks.Text.ToString().Trim();
                    }
                    else
                    {
                        insertdata[65] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_stmarks.Text.ToString().Trim()))
                    {
                        insertdata[66] = txt_stmarks.Text.ToString().Trim();
                    }
                    else
                    {
                        insertdata[66] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_afcmarks.Text.ToString().Trim()))
                    {
                        insertdata[67] = txt_afcmarks.Text.ToString().Trim();
                    }
                    else
                    {
                        insertdata[67] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_phydismarks.Text.ToString().Trim()))
                    {
                        insertdata[68] = txt_phydismarks.Text.ToString().Trim();
                    }
                    else
                    {
                        insertdata[68] = DBNull.Value;
                    }
                    #endregion

                    // New code

                    #region New code for EWS and SEBC

                    if (!string.IsNullOrEmpty(txt_EWS_Post.Text.ToString().Trim()))
                    {
                        insertdata[70] = Convert.ToInt32(txt_EWS_Post.Text.ToString().Trim());
                    }
                    else
                    {
                        insertdata[70] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_EWS_relaxation.Text.ToString().Trim()))
                    {
                        insertdata[71] = Convert.ToInt32(txt_EWS_relaxation.Text.ToString().Trim());
                    }
                    else
                    {
                        insertdata[71] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_EWS_fees.Text.ToString().Trim()))
                    {
                        insertdata[72] = Convert.ToDouble(txt_EWS_fees.Text.ToString().Trim());
                    }
                    else
                    {
                        insertdata[72] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_EWSmarks.Text.ToString().Trim()))
                    {
                        insertdata[73] = txt_EWSmarks.Text.ToString().Trim();
                    }
                    else
                    {
                        insertdata[73] = DBNull.Value;
                    }

                    if (!string.IsNullOrEmpty(txt_SEBC_post.Text.ToString().Trim()))
                    {
                        insertdata[74] = Convert.ToInt32(txt_SEBC_post.Text.ToString().Trim());
                    }
                    else
                    {
                        insertdata[74] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_SEBC_relaxation.Text.ToString().Trim()))
                    {
                        insertdata[75] = Convert.ToInt32(txt_SEBC_relaxation.Text.ToString().Trim());
                    }
                    else
                    {
                        insertdata[75] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_SEBC_fees.Text.ToString().Trim()))
                    {
                        insertdata[76] = Convert.ToDouble(txt_SEBC_fees.Text.ToString().Trim());
                    }
                    else
                    {
                        insertdata[76] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txt_SEBCmarks.Text.ToString().Trim()))
                    {
                        insertdata[77] = txt_SEBCmarks.Text.ToString().Trim();
                    }
                    else
                    {
                        insertdata[77] = DBNull.Value;
                    }
                    #endregion

                    if (Request.QueryString["id"] != null)
                    {
                        int JobId = Convert.ToInt32(objdal.Decode(Request.QueryString["id"]));
                        insertdata[69] = JobId;
                        string succcess = objJob.App_UpdateJobPost(insertdata);
						Response.Write(succcess);
                        if (succcess != "0")
                        {
                            int job_id = Convert.ToInt32(succcess.ToString());
                            Response.Redirect("Apprentice_JobPost_Preview.aspx?id=" + objdal.Encode(job_id.ToString()), false);
                        }
                    }
                    else
                    {
                        string succcess = objJob.App_InsertJobPost(insertdata);
                        if (succcess != "0")
                        {
                            int job_id = Convert.ToInt32(succcess.ToString());
                            Response.Redirect("Apprentice_JobPost_Preview.aspx?id=" + objdal.Encode(job_id.ToString()), false);
                        }
                    }
                }
            }


           
        //}
        // catch (Exception ex)
        // {
            // showError(ex.ToString());
        // }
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

    public string RemoveSpecialChars(string str)
    {
        // Create  a string array and add the special characters you want to remove
        string[] chars = new string[] { ",", "/", "!", "@", "#", "$", "%", "^", "*", "'", "\"", ";", "_", "(", ")", ":", "|", "[", "]" };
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

    #endregion

    #region XML Bind Format
    private string GetModeXml()
    {
        string ModeXML = "<ROOT>";
        try
        {
            foreach (GridViewRow dr in gvEducation.Rows)
            {
                CheckBox chk_Education = (CheckBox)dr.FindControl("chk_Education");
                Label lbl_Education_id = (Label)dr.FindControl("lbl_Education_id");
                string ModeId = "";
                if (chk_Education.Checked == true)
                {
                    CheckBoxList chklistMode = (CheckBoxList)dr.FindControl("chklistMode");
                    foreach (ListItem Mode in chklistMode.Items)
                    {
                        if (Mode.Selected)
                        {
                            ModeId += Mode.Value + ",";
                        }
                    }
                    ModeId = ModeId.TrimEnd(',');
                    string EducationId = lbl_Education_id.Text.ToString();
                    ModeXML += "<Mode Education_Id='" + EducationId + "' ModeId='" + ModeId + "'></Mode>";
                }
            }
            ModeXML += "</ROOT>";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return ModeXML;
    }

    private string GetDynamicField()
    {
        string PDF_XMLDynamic = "<ROOT>";
        try
        {
            for (int Index = 0; Index < gvDynamicField.Rows.Count; Index++)
            {
                TextBox txtTitleEnglish = (TextBox)gvDynamicField.Rows[Index].FindControl("txtTitleEnglish");
                FCKeditor txtTitleHindi = (FCKeditor)gvDynamicField.Rows[Index].FindControl("txtTitleHindi");
                if (!string.IsNullOrEmpty(txtTitleEnglish.ToString()))
                {
                    string title = (txtTitleHindi.Value.Trim()).ToString();
                    title = Regex.Replace(title, "<.*?>", String.Empty);
                    PDF_XMLDynamic += "<Dynamic Dynamic_English='" + RemoveSpecialChars(txtTitleEnglish.Text.Replace("'", "")).Trim() + "' Dynamic_Hindi='" + RemoveSpecialChars(title.Replace("'", "")).Trim() + "'></Dynamic>";
                }
            }
            PDF_XMLDynamic += "</ROOT>";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return PDF_XMLDynamic;
    }

    int count = 0;
    string PDF_XML = "<ROOT>";
    private string GetInetrnalDoc()
    {
       
        try
        {
            Random objrandom = new Random();
            for (int Index = 0; Index < gvInternalDocument.Rows.Count; Index++)
            {
                TextBox txtTitle = (TextBox)gvInternalDocument.Rows[Index].FindControl("txtTitle");
                FileUpload fuTitleFile = (FileUpload)gvInternalDocument.Rows[Index].FindControl("fuTitleFile");

                var extension = objvalid.GetFileExtType(fuTitleFile.FileBytes).ToUpper();

                var allowedExtensionsStr = "PDF";

                var allowedExtensions = allowedExtensionsStr.Split(',').ToList();
                if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
                {

                    if (fuTitleFile.HasFile)
                    {
                        string act_file = System.IO.Path.GetFileName(fuTitleFile.FileName);
                        DateTime dt = DateTime.Now;
                        int mil = dt.Millisecond;
                        string fname = objrandom.Next(1000).ToString() + dt.Millisecond.ToString();
                        fname += dt.ToString().Replace("/", "");
                        fname = fname.ToString().Replace(":", "");
                        fname = fname.ToString().Replace(" ", "");
                        fname = fname + act_file.Replace(" ", "");
                        PDF_XML += "<Document Internal_Documents_Name='" + RemoveSpecialChars(txtTitle.Text.Replace("'", "")).Trim() + "' Internal_Documents_PDF='" + RemoveSpecialChars(fname.Replace("'", "")).Trim() + "'></Document>";
                        fuTitleFile.SaveAs(Server.MapPath("~/writereaddata/Job_Post\\") + RemoveSpecialChars(fname.Replace("'", "")).Trim());
                    }
                }
                else
                {
                    count++;
                    lbl_msg.ForeColor = Color.Maroon;
                    lbl_msg.Text = "Invalid File Format";
                }

                  
            }
            PDF_XML += "</ROOT>";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return PDF_XML;
    }

    #endregion

    #region upload Advertisement file

    private string getfile(FileUpload Filecontrol)
    {
        try
        {
            string file = "";
            string fpath = "";
            file = Filecontrol.PostedFile.FileName;
            file = Path.GetFileName(file);
            if (!file.Equals(""))
            {
                string filename = Path.GetFileNameWithoutExtension(file);
                string extenssion = Path.GetExtension(file);
                DateTime dt = DateTime.Now;
                string fname = dt.ToString().Replace("/", "");
                fname = fname.ToString().Replace(":", "");
                fname = fname.ToString().Replace(" ", "");
                file = fname + filename + extenssion;
                string s_path = Server.MapPath("~/writereaddata/");
                fpath = s_path + file;
                Filecontrol.PostedFile.SaveAs(fpath);
            }
            return file;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return "";
    }

    #endregion

    private string CheckDivisionPost()
    {
        string str = "";
        int count = 0;
        for (int i = 0; i < gvDivision.Rows.Count; i++)
        {
            TextBox txtDivisionPosts = (TextBox)gvDivision.Rows[i].FindControl("txtDivisionPosts");
            count = count + Convert.ToInt32(txtDivisionPosts.Text.ToString().Trim());
        }
        if (!string.IsNullOrEmpty(txt_total_post.Text.ToString().Trim()))
        {
            int NoOfPost = Convert.ToInt32(txt_total_post.Text.ToString().Trim());
            if (count > NoOfPost)
            {
                str = "1";
            }
            else if (count < NoOfPost)
            {
                str = "1";
            }
        }
        return str;
    }


    protected void gvDocuments_DataBinding(object sender, EventArgs e)
    {
        if (ddl_GroupName.SelectedValue.ToString() != "0")
        {
            string group_name = ddl_GroupName.SelectedValue.ToString();
            DataSet dsDocument = objMst.App_GetDocuments_byGroupname(group_name);
            if (!string.IsNullOrEmpty(dsDocument.Tables[0].Rows[0]["Document_Ids"].ToString()))
            {
                string document_id = dsDocument.Tables[0].Rows[0]["Document_Ids"].ToString();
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
        }
    }
}