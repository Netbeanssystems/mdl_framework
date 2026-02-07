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

public partial class MDLJobPortal2016_NE_Job_Post : JobPortalAdminSession
{
    jobportal objdal = new jobportal();
    biztbl_degree obj_degree = new biztbl_degree();
    biztbl_specialization obj_spec = new biztbl_specialization();
    biztbl_pay_scale obj_payscale = new biztbl_pay_scale();
    biztbl_grade obj_grade = new biztbl_grade();
    biztbl_post_job obj_jobpost = new biztbl_post_job();
    biztbl_Job_Audit_Trail obj_jobaudit = new biztbl_Job_Audit_Trail();
    biztbl_test_center obj_test_center = new biztbl_test_center();
    IJob_Admin objJob = new Job_Admin();
    string resume = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");
            if (Session["User_id"] == null)
            {
                Response.Redirect("login.aspx", false);
            }
            if (!IsPostBack)
            {
                if (Session["User_id"] == null)
                {
                    Response.Redirect("login.aspx", false);
                }
                else
                {
                    if (Session["Login_cat"].ToString().Trim() == "ADMITS")
                    {
                        divTech.Visible = true;
                        divJobs.Visible = false;
                        divlogout.Visible = true;
                    }
                    else
                    {
                        if (Session["IsExecutive"].ToString().Trim() == "ADMINEXE")
                        {
                            divTech.Visible = false;
                            divJobs.Visible = true;
                            divlogout.Visible = true;
                            divEx.Visible = true;
                        }
                        else if (Session["IsExecutive"].ToString().Trim() == "ADMINNE")
                        {
                            divTech.Visible = false;
                            divJobs.Visible = true;
                            divlogout.Visible = true;
                            divNE.Visible = true;
                        }
                        else
                        {
                            divTech.Visible = false;
                            divJobs.Visible = true;
                            divlogout.Visible = true;
                            divAll.Visible = true;
                        }
                    }

                    ddl_pay_scale.Items.Insert(0, new ListItem("Select", "0"));
                    ddl_grade.Items.Insert(0, new ListItem("Select", "0"));

                    BindData();
                    BindDataDynamic();
                    laodDocumentlist();
                    loaddata();
                    loadDivisions();
                    loadTestCenter();
                    Get_grade();
                    Get_pay_scale();

                    //
                    BindApprentice_Trade();
                    //

                    txt_last_date_apply.Attributes.Add("ReadOnly", "ReadOnly");
                    txt_job_post_date.Attributes.Add("ReadOnly", "ReadOnly");
                    txt_date_interview.Attributes.Add("ReadOnly", "ReadOnly");
                    txt_age_limit_on.Attributes.Add("ReadOnly", "ReadOnly");
                    txtExperience_Reckoned.Attributes.Add("ReadOnly", "ReadOnly");
                    if (Request.QueryString["id"] != null)
                    {
                        btn_Submit.Text = "जॉब पोस्ट पुष्टि करें / Confirm Job Post";
                        btnPreview.Visible = true;
                        string id = objdal.Decode(Request.QueryString["id"]);
                        string pagename = objdal.Decode(Request.QueryString["pagetitle"]);
                        if (pagename == "JobStatistics")
                        {
                            hf_chk.Value = pagename;
                            ChangeControlStatus(false);
                            FileUpload1.Enabled = false;
                            btn_Submit.Visible = false;
                            lbl_msg.ForeColor = Color.Maroon;
                            lbl_msg.Text = "For infrormation Only".ToUpper();
                            lbl_msg.Font.Bold = true;
                            lbl_msg.Visible = true;
                            showdata(id);
                        }
                        else if (pagename == "jobpostlist")
                        {
                            showdata(id);
                        }
                        else
                        {
                            showdata(id);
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
    private void laodDocumentlist()
    {
        try
        {
            DataSet ds = objJob.GetApprovedDocuments();
            gvDocuments.DataSource = ds;
            gvDocuments.DataBind();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void loadDivisions()
    {
        try
        {
            DataSet ds = objJob.GetDivisions();
            gvDivision.DataSource = ds;
            gvDivision.DataBind();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void loadTestCenter()
    {
        try
        {
            obj_test_center.Searchtbl_test_center();
            if (obj_test_center.Dstbl_test_center.Tables[0].Rows.Count > 0)
            {
                DataTable dt = new DataTable();
                dt = obj_test_center.Dstbl_test_center.Tables[0];
                dt.DefaultView.RowFilter = "city_sts='APP'";
                gv_test_center.DataSource = dt.DefaultView;
                gv_test_center.DataBind();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void Get_grade()
    {
        try
        {
            obj_grade.Searchtbl_grade_add_job();

            if (obj_grade.Dstbl_grade.Tables[0].Rows.Count > 0)
            {
                ddl_grade.ClearSelection();
                foreach (DataRow dr in obj_grade.Dstbl_grade.Tables[0].Rows)
                {
                    ddl_grade.Items.Add(new ListItem(dr["Grade_name"].ToString(), dr["Id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void Get_pay_scale()
    {
        try
        {
            if (ddl_grade.SelectedValue != "")
            {
                obj_payscale.Grade_id = ddl_grade.SelectedValue;
                obj_payscale.Searchtbl_pay_scaleByID();
                if (obj_payscale.Dstbl_pay_scale.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in obj_payscale.Dstbl_pay_scale.Tables[0].Rows)
                    {
                        ddl_pay_scale.Items.Add(new ListItem(dr["Pay_scale"].ToString(), dr["Id"].ToString()));
                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }

    private void loaddata()
    {
        try
        {
            obj_degree.Searchtbl_degree_loadgrid();
            if (obj_degree.Dstbl_degree.Tables[0].Rows.Count > 0)
            {
                DataTable dt = new DataTable();
                dt = obj_degree.Dstbl_degree.Tables[0];
                dt.DefaultView.RowFilter = "Degree_sts='APP'";
                gv_job.DataSource = dt.DefaultView;
                gv_job.DataBind();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void gv_job_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowIndex < 0)
                return;
            Label lbl_degree_id = (Label)e.Row.FindControl("lbl_degree_id");
            CheckBoxList chklist_spec = (CheckBoxList)e.Row.FindControl("chklist_spec");
            CheckBox chkbox = (CheckBox)e.Row.FindControl("chk_degree");
            obj_spec.Degree_id = lbl_degree_id.Text;
            obj_spec.Searchtbl_specializationByID_degree();
            DataTable dt = new DataTable();
            dt = obj_spec.Dstbl_specialization.Tables[0];
            dt.DefaultView.RowFilter = "Specialization_sts='APP'";
            chklist_spec.DataSource = dt.DefaultView;
            chklist_spec.DataTextField = "Specialization_name";
            chklist_spec.DataValueField = "Id";
            chklist_spec.DataBind();

            DataSet ds = objJob.GetEducationMode();
            CheckBoxList chklistMode = (CheckBoxList)e.Row.FindControl("chklistMode");

            chklistMode.DataSource = ds;
            chklistMode.DataTextField = "Mode";
            chklistMode.DataValueField = "Id";
            chklistMode.DataBind();

            if (Request.QueryString["id"] != null && lbl_degree_id.Text.ToString() != "")
            {
                DataSet dsGetMode = objJob.GetModeByDegreeAndJobId(objdal.Decode(Request.QueryString["id"]).ToString(), lbl_degree_id.Text.ToString());
                string chklist = dsGetMode.Tables[0].Rows[0]["mode"].ToString();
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

    public void showError(string error)
    {
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    private void ClearControl(Control control)
    {
        try
        {
            var textbox = control as TextBox;
            if (textbox != null)
                textbox.Text = string.Empty;

            foreach (Control childControl in control.Controls)
            {
                ClearControl(childControl);
            }
            foreach (GridViewRow gr in gv_job.Rows)
            {

                CheckBox chk = (CheckBox)gr.FindControl("chk_degree");
                chk.Checked = false;
                CheckBoxList chklist = (CheckBoxList)gr.FindControl("chklist_spec");
                chklist.Visible = false;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btn_Preview_Click(object sender, EventArgs e)
    {
        string IsValidate = CheckGridValidations();
        string IsNoOfPost = CheckDivisionPost();
        string Is_Selected_Edu_Qualification = ValidateQualification();

        #region Apprentice Trade Validation
        if (IsTradeSelected() == "0")
        {
            ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Select Atleast One 	Specialized Trade in Educational Qualification Tab');", true);
            return;
        }
        #endregion
        if (Is_Selected_Edu_Qualification == "0")
        {
            ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Select Atleast One Educational Qualification');", true);
            return;
        }
        else if (Is_Selected_Edu_Qualification == "2")
        {
            ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Please Enter Minimum Percenatage for Mandatory Qualification. (In Educational Qualification Tab)');", true);
            return;
        }

        try
        {
            if (Request.QueryString["id"] != null)
            {
                if (Page.IsValid)
                {
                    #region Job Post Count
                    //logic for Job Post Count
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
                    if (chk_sc.Checked)
                    {
                        CategaryTotalJobpostCount = CategaryTotalJobpostCount + Convert.ToInt32(txt_sc_post.Text.ToString());
                    }
                    if (chk_obc.Checked)
                    {
                        CategaryTotalJobpostCount = CategaryTotalJobpostCount + Convert.ToInt32(txt_obc_post.Text.ToString());
                    }
                    if (chk_mdl.Checked)
                    {
                        CategaryTotalJobpostCount = CategaryTotalJobpostCount + Convert.ToInt32(txt_mdl_post.Text.ToString());
                    }
                    if (chk_st.Checked)
                    {
                        CategaryTotalJobpostCount = CategaryTotalJobpostCount + Convert.ToInt32(txt_st_post.Text.ToString());
                    }
                    if (chk_ex_sm.Checked)
                    {
                        CategaryTotalJobpostCount = CategaryTotalJobpostCount + Convert.ToInt32(txt_Exserviceman_post.Text.ToString());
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
                    if (chk_EWS_category.Checked)
                    {
                        CategaryTotalJobpostCount = CategaryTotalJobpostCount + Convert.ToInt32(txt_EWS_category_post.Text.ToString());
                    }

                    if (chk_Ex_MDL_Employee.Checked)
                    {
                        CategaryTotalJobpostCount = CategaryTotalJobpostCount + Convert.ToInt32(txt_Ex_MDL_Employee_Post.Text.ToString());
                    }
                    if (chk_Ex_MDL_Apprentice.Checked)
                    {
                        CategaryTotalJobpostCount = CategaryTotalJobpostCount + Convert.ToInt32(txt_Ex_MDL_Apprentice_Post.Text.ToString());
                    }

                    if (CategaryTotalJobpostCount != TotalJobPost)
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('Categary wise Job post count not matches with Total number of Job Post');", true);
                        return;
                    }

                    //
                    #endregion

                    if (IsNoOfPost == "1")
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('No. of Division Post are not equal to Total No. of Post');", true);
                        return;
                    }

                    if (IsValidate == "1")
                    {

                    }
                    else if (IsValidate == "2")
                    {

                    }
                    else
                    {
                        object[] insertdata = new object[100];

                        #region Document id Code
                        string chkDocument = "";
                        foreach (GridViewRow dr in gvDocuments.Rows)
                        {
                            CheckBox selectchk = (CheckBox)dr.FindControl("selectchk");
                            Label lbl_document_Id = (Label)dr.FindControl("lbl_document_Id");
                            if (selectchk.Checked == true)
                            {
                                chkDocument += lbl_document_Id.Text.ToString() + ",";
                            }
                        }
                        chkDocument = chkDocument.Trim(',');

                        insertdata[0] = chkDocument;


                        #region date validation

                        //insertdata[1] = objdal.DateConvert(txt_job_post_date.Text);


                        #region New Code Date with Time

                        insertdata[1] = Convert.ToDateTime((objdal.DateConvert(txt_job_post_date.Text.ToString()) + " " + txt_job_post_date_time.Text.Trim() + ":00"));
                        insertdata[2] = Convert.ToDateTime((objdal.DateConvert(txt_last_date_apply.Text.ToString())) + " " + txt_last_date_apply_time.Text.Trim() + ":00");
                        #endregion

                        // insertdata[2] = objdal.DateConvert(txt_last_date_apply.Text);
                        string date_of_interview = objdal.DateConvert(txt_date_interview.Text);

                        if (Convert.ToDateTime(objdal.DateConvert(txt_last_date_apply.Text.ToString())) <= Convert.ToDateTime(DateTime.Now))
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('Last apply date should be greater than today');", true);
                            return;
                        }
                        if (date_of_interview != "")
                        {
                            date_of_interview = txt_date_interview.Text.ToString();
                            insertdata[3] = Convert.ToDateTime(objdal.DateConvert(date_of_interview).ToString());
                        }
                        else
                        {
                            insertdata[3] = DBNull.Value;
                        }

                        #region New Code with Time Validation
                        if (Convert.ToDateTime((objdal.DateConvert(txt_job_post_date.Text.ToString()) + " " + txt_job_post_date_time.Text.Trim() + ":00")) > Convert.ToDateTime((objdal.DateConvert(txt_last_date_apply.Text.ToString())) + " " + txt_last_date_apply_time.Text.Trim() + ":00"))
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('Job post date should be less than last apply date');", true);
                            txt_job_post_date.Text = "";
                            txt_last_date_apply.Text = "";
                            return;
                        }
                        else if (date_of_interview != "")
                        {

                            if (Convert.ToDateTime(objdal.DateConvert(txt_last_date_apply.Text.ToString())) > Convert.ToDateTime(objdal.DateConvert(txt_date_interview.Text.ToString())))
                            {
                                ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('Interview date should be greater than last apply date');", true);

                                txt_last_date_apply.Text = "";
                                txt_date_interview.Text = "";
                                return;
                            }
                        }
                        else
                        {
                            lbl_msg.Text = "";
                        }
                        #endregion


                        insertdata[4] = txt_advertisement_no.Text.ToString();
                        insertdata[5] = txt_job_title.Text.ToString();
                        insertdata[6] = txt_job_overview.Text.ToString();
                        insertdata[7] = Convert.ToDateTime(objdal.DateConvert(txt_age_limit_on.Text.ToString()));

                        if (txt_age_min.Text == "")
                        {
                            insertdata[8] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[8] = Convert.ToInt32(txt_age_min.Text);
                        }

                        if (txt_age_on.Text == "")
                        {
                            insertdata[9] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[9] = Convert.ToInt32(txt_age_on.Text);
                        }

                        if (txt_total_post.Text == "")
                        {
                            insertdata[10] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[10] = Convert.ToInt32(txt_total_post.Text);
                        }


                        if (txt_general_post.Text == "")
                        {
                            insertdata[11] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[11] = Convert.ToInt32(txt_general_post.Text);
                        }

                        if (txt_general_relaxation.Text == "")
                        {
                            insertdata[12] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[12] = Convert.ToInt32(txt_general_relaxation.Text);
                        }

                        if (txt_general_fees.Text == "")
                        {
                            insertdata[13] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[13] = Convert.ToDouble(txt_general_fees.Text);
                        }



                        if (txt_sc_post.Text == "")
                        {
                            insertdata[14] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[14] = Convert.ToInt32(txt_sc_post.Text);
                        }

                        if (txt_sc_relaxation.Text == "")
                        {
                            insertdata[15] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[15] = Convert.ToInt32(txt_sc_relaxation.Text);
                        }

                        if (txt_sc_fees.Text == "")
                        {
                            insertdata[16] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[16] = Convert.ToDouble(txt_sc_fees.Text);
                        }

                        if (txt_obc_post.Text == "")
                        {
                            insertdata[17] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[17] = Convert.ToInt32(txt_obc_post.Text);
                        }

                        if (txt_obc_relaxation.Text == "")
                        {
                            insertdata[18] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[18] = Convert.ToInt32(txt_obc_relaxation.Text);
                        }

                        if (txt_obc_fees.Text == "")
                        {
                            insertdata[19] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[19] = Convert.ToInt32(txt_obc_fees.Text);
                        }


                        if (txt_mdl_post.Text == "")
                        {
                            insertdata[20] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[20] = Convert.ToInt32(txt_mdl_post.Text);
                        }

                        if (txt_mdl_relaxation.Text == "")
                        {
                            insertdata[21] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[21] = Convert.ToInt32(txt_mdl_relaxation.Text);
                        }

                        if (txt_mdl_fees.Text == "")
                        {
                            insertdata[22] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[22] = Convert.ToInt32(txt_mdl_fees.Text);
                        }

                        if (txt_st_post.Text == "")
                        {
                            insertdata[23] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[23] = Convert.ToInt32(txt_st_post.Text);
                        }

                        if (txt_st_relaxation.Text == "")
                        {
                            insertdata[24] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[24] = Convert.ToInt32(txt_st_relaxation.Text);
                        }

                        if (txt_st_fees.Text == "")
                        {
                            insertdata[25] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[25] = Convert.ToDouble(txt_st_fees.Text);
                        }

                        if (txt_Exserviceman_post.Text == "")
                        {
                            insertdata[26] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[26] = Convert.ToInt32(txt_Exserviceman_post.Text);
                        }

                        if (txt_Exserviceman_relaxation.Text == "")
                        {
                            insertdata[27] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[27] = Convert.ToInt32(txt_Exserviceman_relaxation.Text);
                        }

                        if (txt_Exserviceman_fees.Text == "")
                        {
                            insertdata[28] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[28] = Convert.ToDouble(txt_Exserviceman_fees.Text);
                        }

                        if (txt_phy_dis_post.Text == "")
                        {
                            insertdata[29] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[29] = Convert.ToInt32(txt_phy_dis_post.Text);
                        }

                        if (txt_phy_dis_relaxation.Text == "")
                        {
                            insertdata[30] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[30] = Convert.ToInt32(txt_phy_dis_relaxation.Text);
                        }

                        if (txt_phy_dis_fees.Text == "")
                        {
                            insertdata[31] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[31] = Convert.ToDouble(txt_phy_dis_fees.Text);
                        }

                        if (txt_vh.Text == "")
                        {
                            insertdata[32] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[32] = Convert.ToDouble(txt_vh.Text);
                        }

                        if (txt_hh.Text == "")
                        {
                            insertdata[33] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[33] = Convert.ToInt32(txt_hh.Text);
                        }


                        if (txt_oh.Text == "")
                        {
                            insertdata[34] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[34] = Convert.ToInt32(txt_oh.Text);
                        }

                        if (txt_post_other_info.Text == "")
                        {
                            insertdata[35] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[35] = txt_post_other_info.Text.ToString();
                        }


                        string chkbox_id = "";
                        string chklist_id = "";
                        string txtper_id = "";

                        string mode_id = "";

                        foreach (GridViewRow dr in gv_job.Rows)
                        {
                            CheckBox chkbox = (CheckBox)dr.FindControl("chk_degree");
                            Label lbl_degree_id = (Label)dr.FindControl("lbl_degree_id");
                            TextBox txt_percentege = (TextBox)dr.FindControl("txt_percentage_min");

                            if (chkbox.Checked == true)
                            {
                                string IsSpe_Selected = "0";
                                CheckBoxList chklist_spec = (CheckBoxList)dr.FindControl("chklist_spec");
                                foreach (ListItem a in chklist_spec.Items)
                                {
                                    if (a.Selected)
                                    {
                                        chklist_id += a.Value + ",";
                                        IsSpe_Selected = "1";
                                    }
                                }

                                if (IsSpe_Selected == "0")
                                {
                                    ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('Select Specialization');", true);
                                    return;
                                }
                                chkbox_id += lbl_degree_id.Text.ToString() + ",";
                                txtper_id += txt_percentege.Text + ",";
                            }
                        }

                        mode_id = mode_id.TrimEnd(',');
                        chklist_id = chklist_id.Trim(',');
                        chkbox_id = chkbox_id.Trim(',');
                        txtper_id = txtper_id.Trim(',');

                        if (chk_isGraduation.Checked)
                        {
                            if (chkbox_id.Equals("") || chklist_id.Equals(""))
                            {
                                lbl_msg.ForeColor = Color.Maroon;
                                lbl_msg.Text = "Please select Degree and Specialization";
                                return;
                            }
                        }


                        //if (txtper_id.Equals(""))
                        //{
                        //    lbl_msg.ForeColor = Color.Maroon;
                        //    lbl_msg.Text = "Add minimum percentage criteria/ Atleast write '0' if minimum percentage criteria is not applicable. ";
                        //    return;
                        //}

                        if (!string.IsNullOrEmpty(chkbox_id))
                        {
                            insertdata[36] = chkbox_id.ToString();
                        }
                        else
                        {
                            insertdata[36] = DBNull.Value;
                        }

                        if (!string.IsNullOrEmpty(chklist_id))
                        {
                            insertdata[37] = chklist_id.ToString();
                        }
                        else
                        {
                            insertdata[37] = DBNull.Value;
                        }

                        if (txt_experience_min.Text == "")
                        {
                            insertdata[38] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[38] = Convert.ToDouble(txt_experience_min.Text);
                        }

                        if (txt_exprience_max.Text == "")
                        {
                            insertdata[39] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[39] = Convert.ToDouble(txt_exprience_max.Text);
                        }

                        insertdata[40] = txtper_id.ToString();

                        #region job_post_only_for

                        string jp_of = "";
                        if (chk_general.Checked)
                        {
                            jp_of = "general,";
                        }
                        else
                        {
                            jp_of = "";
                        }
                        if (chk_sc.Checked)
                        {
                            jp_of = jp_of + "sc,";
                        }
                        else
                        {
                            jp_of = jp_of;
                        }
                        if (chk_obc.Checked)
                        {
                            jp_of = jp_of + "obc,";
                        }
                        else
                        {
                            jp_of = jp_of;
                        }
                        if (chk_mdl.Checked)
                        {
                            jp_of = jp_of + "mdl,";
                        }
                        else
                        {
                            jp_of = jp_of;
                        }
                        if (chk_st.Checked)
                        {
                            jp_of = jp_of + "st,";
                        }
                        else
                        {
                            jp_of = jp_of;
                        }

                        if (chk_Ex_MDL_Employee.Checked)
                        {
                            jp_of = jp_of + "Ex_MDL_Employee,";
                        }
                        else
                        {
                            jp_of = jp_of;
                        }

                        if (chk_Ex_MDL_Apprentice.Checked)
                        {
                            jp_of = jp_of + "Ex_MDL_Apprentice,";
                        }
                        else
                        {
                            jp_of = jp_of;
                        }



                        if (chk_ex_sm.Checked)
                        {
                            jp_of = jp_of + "Ex-serviceman,";
                        }
                        else
                        {
                            jp_of = jp_of;
                        }
                        if (chk_vh.Checked)
                        {
                            jp_of = jp_of + "vh,";
                        }
                        else
                        {
                            jp_of = jp_of;
                        }
                        if (chk_hh.Checked)
                        {
                            jp_of = jp_of + "hh,";
                        }
                        else
                        {
                            jp_of = jp_of;
                        }
                        if (chk_oh.Checked)
                        {
                            jp_of = jp_of + "oh,";
                        }
                        else
                        {
                            jp_of = jp_of;
                        }
                        if (chk_pd.Checked)
                        {
                            jp_of = jp_of + "pd,";
                        }
                        else
                        {
                            jp_of = jp_of;
                        }
                        //
                        if (chk_EWS_category.Checked)
                        {
                            jp_of = jp_of + "ews,";
                        }
                        else
                        {
                            jp_of = jp_of;
                        }
                        //

                        insertdata[41] = jp_of.Trim(',');
                        #endregion


                        insertdata[42] = txt_edu_other_info.Text.ToString();
                        insertdata[43] = ddl_grade.SelectedValue;
                        insertdata[44] = txt_job_description.Text.ToString();
                        insertdata[45] = ddl_pay_scale.SelectedValue;
                        if (chkduration.Checked == true)
                        {
                            insertdata[46] = 'Y';
                            insertdata[47] = txt_duration.Text.ToString();
                        }
                        else
                        {
                            insertdata[46] = 'N';
                            insertdata[47] = DBNull.Value;
                        }
                        insertdata[48] = txt_job_requirement.Text.ToString();
                        insertdata[49] = txt_job_other_info.Text.ToString();

                        #endregion
                        #endregion

                        #region posted file validation
                        if (FileUpload1.HasFile)
                        {
                            if (FileUpload1.PostedFile.ContentLength < 4096001)
                            {
                                string exxt = System.IO.Path.GetExtension(FileUpload1.PostedFile.FileName);
                                if (exxt != "")
                                {
                                    if (exxt.ToLower() == ".pdf")
                                    {
                                        resume = getfile(FileUpload1);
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
                                lbl_msg.Text = "Uploaded file size exceeds";
                                return;
                            }
                        }
                        #endregion

                        if (txt_vh.Text != "" || txt_hh.Text != "" || txt_oh.Text != "")
                        {
                            int phy_dis = (Convert.ToInt32(txt_vh.Text) + Convert.ToInt32(txt_hh.Text) + Convert.ToInt32(txt_oh.Text));
                            txt_phy_dis_post.Text = phy_dis.ToString();
                        }
                        if (chk_isSSC.Checked == true)
                        {
                            insertdata[50] = 'Y';
                        }
                        else
                        {
                            insertdata[50] = 'N';
                        }

                        if (chk_isHSC.Checked == true)
                        {
                            insertdata[51] = 'Y';
                        }
                        else
                        {
                            insertdata[51] = 'N';
                        }

                        if (chk_isGraduation.Checked == true)
                        {
                            insertdata[52] = 'Y';
                        }
                        else
                        {
                            insertdata[52] = 'N';
                        }

                        #region Test Center Code
                        string chktestcenter_id = "";
                        foreach (GridViewRow dr in gv_test_center.Rows)
                        {
                            CheckBox chkbox = (CheckBox)dr.FindControl("chk_test_center");
                            Label lbl_test_center_id = (Label)dr.FindControl("lbl_test_center_id");
                            if (chkbox.Checked == true)
                            {
                                chktestcenter_id += lbl_test_center_id.Text.ToString() + ",";
                            }
                        }
                        chktestcenter_id = chktestcenter_id.Trim(',');
                        if (chktestcenter_id.Equals(""))
                        {
                            chktestcenter_id = "0";
                        }
                        insertdata[53] = chktestcenter_id;

                        #endregion

                        if (chk_Gate_reg.Checked == true)
                        {
                            insertdata[54] = 'Y';
                        }
                        else
                        {
                            insertdata[54] = 'N';
                        }

                        #region division ids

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

                        insertdata[55] = division_id.ToString();
                        insertdata[56] = divion_posts.ToString();

                        #endregion

                        insertdata[57] = txtUpperAgelimit.Text.ToString();

                        string id = "";
                        int Count = gv_job.Rows.Count;
                        int ch = 0;
                        foreach (GridViewRow dg in gv_job.Rows)
                        {
                            CheckBox chkExp = (CheckBox)dg.FindControl("chkExp");
                            if (chkExp.Checked)
                            {
                                ch++;
                                if (id.Equals(""))
                                {
                                    Label lbl_id = (Label)dg.FindControl("lbl_degree_id");
                                    string p_id = lbl_id.Text;
                                    id = "" + p_id + "";
                                }
                                else
                                {
                                    Label lbl_id = (Label)dg.FindControl("lbl_degree_id");
                                    string p_id = lbl_id.Text;
                                    id = id + "," + p_id + "";
                                }
                            }
                        }

                        insertdata[58] = mode_id.ToString();

                        insertdata[59] = id.ToString();

                        string user_id = Session["User_id"].ToString();
                        if (Request.QueryString["id"] == null)
                        {
                            insertdata[60] = resume.ToString();
                            insertdata[61] = user_id;
                            insertdata[62] = IpAddress();

                            if (!string.IsNullOrEmpty(txtExperience_Reckoned.Text.ToString()))
                            {
                                string Experience_Reckoned = txtExperience_Reckoned.Text.ToString();
                                insertdata[63] = Convert.ToDateTime(objdal.DateConvert(Experience_Reckoned).ToString());
                            }
                            else
                            {
                                insertdata[63] = DBNull.Value;
                            }


                            if (!string.IsNullOrEmpty(txtJobInstructions.Value.ToString()))
                            {
                                insertdata[64] = txtJobInstructions.Value.ToString();
                            }
                            else
                            {
                                insertdata[64] = DBNull.Value;
                            }

                            insertdata[65] = "N";

                            HttpFileCollection hfc = Request.Files;

                            Random objrandom = new Random();
                            string PDF_XML = "<ROOT>";

                            for (int Index = 0; Index < gvInternalDocument.Rows.Count; Index++)
                            {
                                TextBox txtTitle = (TextBox)gvInternalDocument.Rows[Index].FindControl("txtTitle");
                                if (!string.IsNullOrEmpty(txtTitle.ToString()))
                                {
                                    FileUpload fuTitleFile = (FileUpload)gvInternalDocument.Rows[Index].FindControl("fuTitleFile");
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

                                        PDF_XML += "<pdf Internal_Documents_Name='" + RemoveSpecialChars(txtTitle.Text.Replace("'", "")).Trim() + "' Internal_Documents_PDF='" + RemoveSpecialChars(fname.Replace("'", "")).Trim() + "'></pdf>";
                                        fuTitleFile.SaveAs(Server.MapPath("~/writereaddata/Job_Post\\") + RemoveSpecialChars(fname.Replace("'", "")).Trim());
                                    }
                                    else
                                    {
                                        lbl_msg.Text = "Please select file";
                                    }
                                }
                                else
                                {
                                    lbl_msg.Text = "Please select document title.";
                                }
                            }
                            PDF_XML += "</ROOT>";


                            if (!string.IsNullOrEmpty(PDF_XML))
                            {
                                insertdata[66] = PDF_XML.Replace("&", "and");
                            }
                            else
                            {
                                insertdata[66] = DBNull.Value;
                            }



                            if (chk_isPost_Graduation.Checked == true)
                            {
                                insertdata[67] = 'Y';
                            }
                            else
                            {
                                insertdata[67] = 'N';
                            }


                            if (chk_isDiploma.Checked == true)
                            {
                                insertdata[68] = 'Y';
                            }
                            else
                            {
                                insertdata[68] = 'N';
                            }

                            HttpFileCollection Dhfc = Request.Files;

                            Random objrandomDynamic = new Random();
                            string PDF_XMLDynamic = "<ROOT>";

                            for (int Index = 0; Index < gvDynamicField.Rows.Count; Index++)
                            {
                                TextBox txtTitleEnglish = (TextBox)gvDynamicField.Rows[Index].FindControl("txtTitleEnglish");
                                if (!string.IsNullOrEmpty(txtTitleEnglish.ToString()))
                                {
                                    FCKeditor txtTitleHindi = (FCKeditor)gvDynamicField.Rows[Index].FindControl("txtTitleHindi");
                                    string title = (txtTitleHindi.Value.Trim()).ToString();

                                    string act_file = Regex.Replace(title, "<.*?>", String.Empty);

                                    DateTime dt = DateTime.Now;
                                    int mil = dt.Millisecond;
                                    string fname = objrandomDynamic.Next(1000).ToString() + dt.Millisecond.ToString();
                                    fname += dt.ToString().Replace("/", "");
                                    fname = fname.ToString().Replace(":", "");
                                    fname = fname.ToString().Replace(" ", "");
                                    fname = fname + act_file.Replace(" ", "");

                                    PDF_XMLDynamic += "<pdf Dynamic_English='" + RemoveSpecialChars(txtTitleEnglish.Text.Replace("'", "")).Trim() + "' Dynamic_Hindi='" + RemoveSpecialChars(act_file.Replace("'", "")).Trim() + "'></pdf>";

                                    //}
                                    //else
                                    //{
                                    //    lbl_msg.Text = "Please select file";
                                    //}
                                }
                                else
                                {
                                    lbl_msg.Text = "Please select Dynamic Hindi.";
                                }
                            }
                            PDF_XMLDynamic += "</ROOT>";


                            if (!string.IsNullOrEmpty(PDF_XMLDynamic))
                            {
                                insertdata[69] = PDF_XMLDynamic.Replace("&", "and");
                            }
                            else
                            {
                                insertdata[69] = DBNull.Value;
                            }

                            if (txt_Ex_MDL_Employee_Post.Text == "")
                            {
                                insertdata[70] = DBNull.Value;
                            }
                            else
                            {
                                insertdata[70] = Convert.ToInt32(txt_Ex_MDL_Employee_Post.Text);
                            }
                            if (txt_Ex_MDL_Employee_Age_Relax.Text == "")
                            {
                                insertdata[71] = DBNull.Value;
                            }
                            else
                            {
                                insertdata[71] = Convert.ToInt32(txt_Ex_MDL_Employee_Age_Relax.Text);
                            }
                            if (txt_Ex_MDL_Employee_Fees.Text == "")
                            {
                                insertdata[72] = DBNull.Value;
                            }
                            else
                            {
                                insertdata[72] = Convert.ToInt32(txt_Ex_MDL_Employee_Fees.Text);
                            }

                            if (txt_Ex_MDL_Apprentice_Post.Text == "")
                            {
                                insertdata[73] = DBNull.Value;
                            }
                            else
                            {
                                insertdata[73] = Convert.ToInt32(txt_Ex_MDL_Apprentice_Post.Text);
                            }
                            if (txt_Ex_MDL_Apprentice_Age_Relax.Text == "")
                            {
                                insertdata[74] = DBNull.Value;
                            }
                            else
                            {
                                insertdata[74] = Convert.ToInt32(txt_Ex_MDL_Apprentice_Age_Relax.Text);
                            }
                            if (txt_Ex_MDL_Apprentice_Fees.Text == "")
                            {
                                insertdata[75] = DBNull.Value;
                            }
                            else
                            {
                                insertdata[75] = Convert.ToInt32(txt_Ex_MDL_Apprentice_Fees.Text);
                            }

                            if (txt_vh_relaxation.Text == "")
                            {
                                insertdata[76] = DBNull.Value;
                            }
                            else
                            {
                                insertdata[76] = Convert.ToInt32(txt_vh_relaxation.Text);
                            }
                            if (txt_hh_relaxation.Text == "")
                            {
                                insertdata[77] = DBNull.Value;
                            }
                            else
                            {
                                insertdata[77] = Convert.ToInt32(txt_hh_relaxation.Text);
                            }
                            if (txt_oh_relaxation.Text == "")
                            {
                                insertdata[78] = DBNull.Value;
                            }
                            else
                            {
                                insertdata[78] = Convert.ToInt32(txt_oh_relaxation.Text);
                            }

                            insertdata[79] = GetModeXml();

                            string Docid = "";
                            foreach (GridViewRow dg in gv_job.Rows)
                            {
                                CheckBox chkAdditionalDoc = (CheckBox)dg.FindControl("chkAdditionalDoc");
                                if (chkAdditionalDoc.Checked)
                                {
                                    if (Docid.Equals(""))
                                    {
                                        Label lbl_id = (Label)dg.FindControl("lbl_degree_id");
                                        string p_id = lbl_id.Text;
                                        Docid = "" + p_id + "";
                                    }
                                    else
                                    {
                                        Label lbl_id = (Label)dg.FindControl("lbl_degree_id");
                                        string p_id = lbl_id.Text;
                                        Docid = Docid + "," + p_id + "";
                                    }
                                }
                            }

                            insertdata[80] = Docid.ToString().TrimEnd(',');

                            //
                            string PwdCategary = "";
                            foreach (ListItem a in chklistExclusivelyPwdCategary.Items)
                            {
                                if (a.Selected)
                                {
                                    PwdCategary += a.Value + ",";
                                }
                            }
                            PwdCategary = PwdCategary.TrimEnd(',');

                            if (chkExclusivePwd.Checked)
                            {
                                insertdata[81] = "Y";
                                insertdata[82] = PwdCategary;
                            }
                            else
                            {
                                insertdata[81] = "N";
                                insertdata[82] = "";
                            }

                            insertdata[83] = GetCourseDurationXml();

                            if (!string.IsNullOrEmpty(txt_job_titleHindi.Value.ToString()))
                            {
                                insertdata[84] = Regex.Replace((txt_job_titleHindi.Value).ToString(), "<.*?>", String.Empty);
                            }
                            else
                            {
                                insertdata[84] = DBNull.Value;
                            }

                            if (chk_Apprentice.Checked == true)
                            {
                                insertdata[85] = 'Y';
                            }
                            else
                            {
                                insertdata[85] = 'N';
                            }

                            if (chk_ITI.Checked == true)
                            {
                                insertdata[86] = 'Y';
                            }
                            else
                            {
                                insertdata[86] = 'N';
                            }

                            if (chk_Gate_reg.Checked)
                            {
                                insertdata[87] = rbtnDrivingType.SelectedValue.ToString();
                            }
                            else
                            {
                                insertdata[87] = DBNull.Value;
                            }


                            //
                            if (!string.IsNullOrEmpty(txt_SSC_minper.Text.ToString()))
                            {
                                insertdata[88] = txt_SSC_minper.Text.ToString();
                            }
                            else
                            {
                                insertdata[88] = DBNull.Value;
                            }
                            if (!string.IsNullOrEmpty(txt_HSC_minper.Text.ToString()))
                            {
                                insertdata[89] = txt_HSC_minper.Text.ToString();
                            }
                            else
                            {
                                insertdata[89] = DBNull.Value;
                            }
                            if (!string.IsNullOrEmpty(txt_Graduation_minper.Text.ToString()))
                            {
                                insertdata[90] = txt_Graduation_minper.Text.ToString();
                            }
                            else
                            {
                                insertdata[90] = DBNull.Value;
                            }
                            if (!string.IsNullOrEmpty(txt_Diploma_minper.Text.ToString()))
                            {
                                insertdata[91] = txt_Diploma_minper.Text.ToString();
                            }
                            else
                            {
                                insertdata[91] = DBNull.Value;
                            }
                            if (!string.IsNullOrEmpty(txt_Apprentice_minper.Text.ToString()))
                            {
                                insertdata[92] = txt_Apprentice_minper.Text.ToString();
                            }
                            else
                            {
                                insertdata[92] = DBNull.Value;
                            }
                            if (!string.IsNullOrEmpty(txt_ITI_minper.Text.ToString()))
                            {
                                insertdata[93] = txt_ITI_minper.Text.ToString();
                            }
                            else
                            {
                                insertdata[93] = DBNull.Value;
                            }

                            // EWS Category

                            if (!string.IsNullOrEmpty(txt_EWS_category_post.Text.ToString()))
                            {
                                insertdata[94] = Convert.ToInt32(txt_EWS_category_post.Text);
                            }
                            else
                            {
                                insertdata[94] = DBNull.Value;
                            }
                            if (!string.IsNullOrEmpty(txt_EWS_category_Age_Relax.Text.ToString()))
                            {
                                insertdata[95] = Convert.ToInt32(txt_EWS_category_Age_Relax.Text);
                            }
                            else
                            {
                                insertdata[95] = DBNull.Value;
                            }
                            if (!string.IsNullOrEmpty(txt_EWS_category_Age_Fees.Text.ToString()))
                            {
                                insertdata[96] = Convert.ToDouble(txt_EWS_category_Age_Fees.Text);
                            }
                            else
                            {
                                insertdata[96] = DBNull.Value;
                            }
                            //
                            if (chk_Is_MDL_Exp_required.Checked)
                            {
                                insertdata[97] = "Y";
                            }
                            else
                            {
                                insertdata[97] = "N";
                            }


                            if (chk_Apprentice.Checked)
                            {
                                string ApprenticeSpecialisedTrade = "";
                                foreach (ListItem a in chklist_ApprenticeSpecialisedTrade.Items)
                                {
                                    if (a.Selected)
                                    {
                                        ApprenticeSpecialisedTrade += a.Value + ",";
                                    }
                                }
                                ApprenticeSpecialisedTrade = ApprenticeSpecialisedTrade.TrimEnd(',');
                                insertdata[98] = ApprenticeSpecialisedTrade;
                            }
                            else
                            {
                                insertdata[98] = string.Empty;
                            }

                            string succcess = objJob.InsertJobPost(insertdata);

                            if (succcess != "0")
                            {
                                ClearControl(this);
                                // lbl_msg.ForeColor = Color.Green;
                                // lbl_msg.Text = "Job Posted Successfully";
                                ddl_grade.SelectedIndex = 0;
                                ddl_pay_scale.SelectedIndex = 0;

                                int job_id = Convert.ToInt32(succcess.ToString());

                                obj_jobaudit.Job_id = job_id;
                                obj_jobaudit.User_id = user_id;
                                obj_jobaudit.Action = "Preview Job";
                                obj_jobaudit.Inserttbl_Job_Audit_Trail();

                                string pagetitle = "jobpostlist";
                                Response.Redirect("NE-Job-Preview.aspx?id=" + objdal.Encode(job_id.ToString()) + "&pagetitle=" + objdal.Encode(pagetitle.ToString()), false);

                            }

                        }
                        else if (Request.QueryString["id"] != null)
                        {
                            if (resume == "")
                            {
                                insertdata[60] = lbl_uploadname.Text;
                            }
                            else
                            {
                                insertdata[60] = resume;
                            }

                            string id1 = objdal.Decode(Request.QueryString["id"]);

                            insertdata[61] = user_id;
                            insertdata[62] = IpAddress();

                            if (!string.IsNullOrEmpty(txtExperience_Reckoned.Text.ToString()))
                            {
                                string Experience_Reckoned = txtExperience_Reckoned.Text.ToString();
                                insertdata[63] = Convert.ToDateTime(objdal.DateConvert(Experience_Reckoned).ToString());
                            }
                            else
                            {
                                insertdata[63] = DBNull.Value;
                            }
                            insertdata[64] = id1;

                            if (!string.IsNullOrEmpty(txtJobInstructions.Value.ToString()))
                            {
                                insertdata[65] = txtJobInstructions.Value.ToString();
                            }
                            else
                            {
                                insertdata[65] = DBNull.Value;
                            }
                            insertdata[66] = "N";
                            HttpFileCollection hfc = Request.Files;

                            Random objrandom = new Random();
                            string PDF_XML = "<ROOT>";

                            for (int Index = 0; Index < gvInternalDocument.Rows.Count; Index++)
                            {
                                TextBox txtTitle = (TextBox)gvInternalDocument.Rows[Index].FindControl("txtTitle");
                                if (!string.IsNullOrEmpty(txtTitle.ToString()))
                                {
                                    FileUpload fuTitleFile = (FileUpload)gvInternalDocument.Rows[Index].FindControl("fuTitleFile");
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

                                        PDF_XML += "<pdf Internal_Documents_Name='" + RemoveSpecialChars(txtTitle.Text.Replace("'", "")).Trim() + "' Internal_Documents_PDF='" + RemoveSpecialChars(fname.Replace("'", "")).Trim() + "'></pdf>";
                                        fuTitleFile.SaveAs(Server.MapPath("~/writereaddata/Job_Post\\") + RemoveSpecialChars(fname.Replace("'", "")).Trim());
                                    }
                                    else
                                    {
                                        lbl_msg.Text = "Please select file";
                                    }
                                }
                                else
                                {
                                    lbl_msg.Text = "Please select document title.";
                                }
                            }
                            PDF_XML += "</ROOT>";


                            if (!string.IsNullOrEmpty(PDF_XML))
                            {
                                insertdata[67] = PDF_XML.Replace("&", "and");
                            }
                            else
                            {
                                insertdata[67] = DBNull.Value;
                            }



                            if (chk_isPost_Graduation.Checked == true)
                            {
                                insertdata[68] = 'Y';
                            }
                            else
                            {
                                insertdata[68] = 'N';
                            }


                            if (chk_isDiploma.Checked == true)
                            {
                                insertdata[69] = 'Y';
                            }
                            else
                            {
                                insertdata[69] = 'N';
                            }

                            HttpFileCollection Dhfc = Request.Files;

                            Random objrandomDynamic = new Random();
                            string PDF_XMLDynamic = "<ROOT>";

                            for (int Index = 0; Index < gvDynamicField.Rows.Count; Index++)
                            {
                                TextBox txtTitleEnglish = (TextBox)gvDynamicField.Rows[Index].FindControl("txtTitleEnglish");
                                if (!string.IsNullOrEmpty(txtTitleEnglish.ToString()))
                                {
                                    FCKeditor txtTitleHindi = (FCKeditor)gvDynamicField.Rows[Index].FindControl("txtTitleHindi");
                                    string title = (txtTitleHindi.Value.Trim()).ToString();
                                    string act_file = Regex.Replace(title, "<.*?>", String.Empty);

                                    DateTime dt = DateTime.Now;
                                    int mil = dt.Millisecond;
                                    string fname = objrandomDynamic.Next(1000).ToString() + dt.Millisecond.ToString();
                                    fname += dt.ToString().Replace("/", "");
                                    fname = fname.ToString().Replace(":", "");
                                    fname = fname.ToString().Replace(" ", "");
                                    fname = fname + act_file.Replace(" ", "");

                                    PDF_XMLDynamic += "<pdf Dynamic_English='" + RemoveSpecialChars(txtTitleEnglish.Text.Replace("'", "")).Trim() + "' Dynamic_Hindi='" + RemoveSpecialChars(act_file.Replace("'", "")).Trim() + "'></pdf>";

                                    //}
                                    //else
                                    //{
                                    //    lbl_msg.Text = "Please select file";
                                    //}
                                }
                                else
                                {
                                    lbl_msg.Text = "Please select Dynamic Hindi.";
                                }
                            }
                            PDF_XMLDynamic += "</ROOT>";


                            if (!string.IsNullOrEmpty(PDF_XMLDynamic))
                            {
                                insertdata[70] = PDF_XMLDynamic.Replace("&", "and");
                            }
                            else
                            {
                                insertdata[70] = DBNull.Value;
                            }

                            if (txt_Ex_MDL_Employee_Post.Text == "")
                            {
                                insertdata[71] = DBNull.Value;
                            }
                            else
                            {
                                insertdata[71] = Convert.ToInt32(txt_Ex_MDL_Employee_Post.Text);
                            }
                            if (txt_Ex_MDL_Employee_Age_Relax.Text == "")
                            {
                                insertdata[72] = DBNull.Value;
                            }
                            else
                            {
                                insertdata[72] = Convert.ToInt32(txt_Ex_MDL_Employee_Age_Relax.Text);
                            }
                            if (txt_Ex_MDL_Employee_Fees.Text == "")
                            {
                                insertdata[73] = DBNull.Value;
                            }
                            else
                            {
                                insertdata[73] = Convert.ToInt32(txt_Ex_MDL_Employee_Fees.Text);
                            }



                            if (txt_Ex_MDL_Apprentice_Post.Text == "")
                            {
                                insertdata[74] = DBNull.Value;
                            }
                            else
                            {
                                insertdata[74] = Convert.ToInt32(txt_Ex_MDL_Apprentice_Post.Text);
                            }
                            if (txt_Ex_MDL_Apprentice_Age_Relax.Text == "")
                            {
                                insertdata[75] = DBNull.Value;
                            }
                            else
                            {
                                insertdata[75] = Convert.ToInt32(txt_Ex_MDL_Apprentice_Age_Relax.Text);
                            }
                            if (txt_Ex_MDL_Apprentice_Fees.Text == "")
                            {
                                insertdata[76] = DBNull.Value;
                            }
                            else
                            {
                                insertdata[76] = Convert.ToInt32(txt_Ex_MDL_Apprentice_Fees.Text);
                            }

                            if (txt_vh_relaxation.Text == "")
                            {
                                insertdata[77] = DBNull.Value;
                            }
                            else
                            {
                                insertdata[77] = Convert.ToInt32(txt_vh_relaxation.Text);
                            }
                            if (txt_hh_relaxation.Text == "")
                            {
                                insertdata[78] = DBNull.Value;
                            }
                            else
                            {
                                insertdata[78] = Convert.ToInt32(txt_hh_relaxation.Text);
                            }
                            if (txt_oh_relaxation.Text == "")
                            {
                                insertdata[79] = DBNull.Value;
                            }
                            else
                            {
                                insertdata[79] = Convert.ToInt32(txt_oh_relaxation.Text);
                            }

                            insertdata[80] = GetModeXml();




                            string Docid = "";
                            foreach (GridViewRow dg in gv_job.Rows)
                            {
                                CheckBox chkAdditionalDoc = (CheckBox)dg.FindControl("chkAdditionalDoc");
                                if (chkAdditionalDoc.Checked)
                                {
                                    if (Docid.Equals(""))
                                    {
                                        Label lbl_id = (Label)dg.FindControl("lbl_degree_id");
                                        string p_id = lbl_id.Text;
                                        Docid = "" + p_id + "";
                                    }
                                    else
                                    {
                                        Label lbl_id = (Label)dg.FindControl("lbl_degree_id");
                                        string p_id = lbl_id.Text;
                                        Docid = Docid + "," + p_id + "";
                                    }
                                }
                            }

                            insertdata[81] = Docid.ToString().TrimEnd(',');
                            //
                            string PwdCategary = "";
                            foreach (ListItem a in chklistExclusivelyPwdCategary.Items)
                            {
                                if (a.Selected)
                                {
                                    PwdCategary += a.Value + ",";
                                }
                            }
                            PwdCategary = PwdCategary.TrimEnd(',');

                            if (chkExclusivePwd.Checked)
                            {
                                insertdata[82] = "Y";
                                insertdata[83] = PwdCategary;
                            }
                            else
                            {
                                insertdata[82] = "N";
                                insertdata[83] = "";
                            }

                            insertdata[84] = GetCourseDurationXml();
                            if (!string.IsNullOrEmpty(txt_job_titleHindi.Value.ToString()))
                            {
                                insertdata[85] = Regex.Replace((txt_job_titleHindi.Value).ToString(), "<.*?>", String.Empty);
                            }
                            else
                            {
                                insertdata[85] = DBNull.Value;
                            }

                            if (chk_Apprentice.Checked == true)
                            {
                                insertdata[86] = 'Y';
                            }
                            else
                            {
                                insertdata[86] = 'N';
                            }


                            if (chk_ITI.Checked == true)
                            {
                                insertdata[87] = 'Y';
                            }
                            else
                            {
                                insertdata[87] = 'N';
                            }

                            if (chk_Gate_reg.Checked)
                            {
                                insertdata[88] = rbtnDrivingType.SelectedValue.ToString();
                            }
                            else
                            {
                                insertdata[88] = DBNull.Value;
                            }

                            //
                            if (!string.IsNullOrEmpty(txt_SSC_minper.Text.ToString()))
                            {
                                insertdata[89] = txt_SSC_minper.Text.ToString();
                            }
                            else
                            {
                                insertdata[89] = DBNull.Value;
                            }
                            if (!string.IsNullOrEmpty(txt_HSC_minper.Text.ToString()))
                            {
                                insertdata[90] = txt_HSC_minper.Text.ToString();
                            }
                            else
                            {
                                insertdata[90] = DBNull.Value;
                            }
                            if (!string.IsNullOrEmpty(txt_Graduation_minper.Text.ToString()))
                            {
                                insertdata[91] = txt_Graduation_minper.Text.ToString();
                            }
                            else
                            {
                                insertdata[91] = DBNull.Value;
                            }
                            if (!string.IsNullOrEmpty(txt_Diploma_minper.Text.ToString()))
                            {
                                insertdata[92] = txt_Diploma_minper.Text.ToString();
                            }
                            else
                            {
                                insertdata[92] = DBNull.Value;
                            }
                            if (!string.IsNullOrEmpty(txt_Apprentice_minper.Text.ToString()))
                            {
                                insertdata[93] = txt_Apprentice_minper.Text.ToString();
                            }
                            else
                            {
                                insertdata[93] = DBNull.Value;
                            }
                            if (!string.IsNullOrEmpty(txt_ITI_minper.Text.ToString()))
                            {
                                insertdata[94] = txt_ITI_minper.Text.ToString();
                            }
                            else
                            {
                                insertdata[94] = DBNull.Value;
                            }


                            // Ews Category
                            if (!string.IsNullOrEmpty(txt_EWS_category_post.Text.ToString()))
                            {
                                insertdata[95] = Convert.ToInt32(txt_EWS_category_post.Text);
                            }
                            else
                            {
                                insertdata[95] = DBNull.Value;
                            }
                            if (!string.IsNullOrEmpty(txt_EWS_category_Age_Relax.Text.ToString()))
                            {
                                insertdata[96] = Convert.ToInt32(txt_EWS_category_Age_Relax.Text);
                            }
                            else
                            {
                                insertdata[96] = DBNull.Value;
                            }
                            if (!string.IsNullOrEmpty(txt_EWS_category_Age_Fees.Text.ToString()))
                            {
                                insertdata[97] = Convert.ToDouble(txt_EWS_category_Age_Fees.Text);
                            }
                            else
                            {
                                insertdata[97] = DBNull.Value;
                            }
                            //
                            if (chk_Is_MDL_Exp_required.Checked)
                            {
                                insertdata[98] = "Y";
                            }
                            else
                            {
                                insertdata[98] = "N";
                            }

                            if (chk_Apprentice.Checked)
                            {
                                string ApprenticeSpecialisedTrade = "";
                                foreach (ListItem a in chklist_ApprenticeSpecialisedTrade.Items)
                                {
                                    if (a.Selected)
                                    {
                                        ApprenticeSpecialisedTrade += a.Value + ",";
                                    }
                                }
                                ApprenticeSpecialisedTrade = ApprenticeSpecialisedTrade.TrimEnd(',');
                                insertdata[99] = ApprenticeSpecialisedTrade;
                            }
                            else
                            {
                                insertdata[99] = string.Empty;
                            }

                            string succcess = objJob.UpdateJobPost(insertdata);

                            if (succcess == "1")
                            {
                                BindData();
                                obj_jobaudit.Job_id = id1;
                                obj_jobaudit.User_id = user_id;
                                obj_jobaudit.Action = "Update Job";
                                obj_jobaudit.Inserttbl_Job_Audit_Trail();
                                showdata(objdal.Decode(Request.QueryString["id"]));
                                lbl_msg.ForeColor = Color.Green;
                                lbl_msg.Text = "Job Updated Successfully";
                                divForm.Visible = false;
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
        string pagetitle1 = "jobpostlist";
        if (IsValidate == "1")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('Please enter Minimum Marks in Percentage');", true);
        }
        else if (IsValidate == "2")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('Please enter Course Mode');", true);
        }
        else
        {
            Response.Redirect("NE-Job-Preview.aspx?id=" + Request.QueryString["id"].ToString() + "&pagetitle=" + objdal.Encode(pagetitle1.ToString()), false);
        }
    }

    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        try
        {
            if (Page.IsValid)
            {
                #region Security

                if (FileUpload1.HasFile)
                {
                    if (FileUpload1.PostedFile.ContentLength > 2000000)
                    {
                        lbl_msg.ForeColor = Color.Red;
                        lbl_msg.Text = "Maximum file size limit is 2 MB";
                        return;
                    }
                    string FileExtention = System.IO.Path.GetExtension(FileUpload1.FileName);
                    if (FileExtention == ".pdf" || FileExtention == ".PDF")
                    {
                    }
                    else
                    {
                        lbl_msg.ForeColor = Color.Red;
                        lbl_msg.Text = "Invalid Extension.";
                        return;
                    }
                }

                #endregion

                #region Job Post Count
                //logic for Job Post Count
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
                if (chk_sc.Checked)
                {
                    CategaryTotalJobpostCount = CategaryTotalJobpostCount + Convert.ToInt32(txt_sc_post.Text.ToString());
                }
                if (chk_obc.Checked)
                {
                    CategaryTotalJobpostCount = CategaryTotalJobpostCount + Convert.ToInt32(txt_obc_post.Text.ToString());
                }
                if (chk_mdl.Checked)
                {
                    CategaryTotalJobpostCount = CategaryTotalJobpostCount + Convert.ToInt32(txt_mdl_post.Text.ToString());
                }
                if (chk_st.Checked)
                {
                    CategaryTotalJobpostCount = CategaryTotalJobpostCount + Convert.ToInt32(txt_st_post.Text.ToString());
                }
                if (chk_ex_sm.Checked)
                {
                    CategaryTotalJobpostCount = CategaryTotalJobpostCount + Convert.ToInt32(txt_Exserviceman_post.Text.ToString());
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

                if (chk_EWS_category.Checked)
                {
                    CategaryTotalJobpostCount = CategaryTotalJobpostCount + Convert.ToInt32(txt_EWS_category_post.Text.ToString());
                }
                //
                if (chk_Ex_MDL_Employee.Checked)
                {
                    CategaryTotalJobpostCount = CategaryTotalJobpostCount + Convert.ToInt32(txt_Ex_MDL_Employee_Post.Text.ToString());
                }
                if (chk_Ex_MDL_Apprentice.Checked)
                {
                    CategaryTotalJobpostCount = CategaryTotalJobpostCount + Convert.ToInt32(txt_Ex_MDL_Apprentice_Post.Text.ToString());
                }

                if (CategaryTotalJobpostCount != TotalJobPost)
                {
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('Categary wise Job post count not matches with Total number of Job Post');", true);
                    return;
                }

                //
                #endregion

                #region Apprentice Trade Validation
                if (IsTradeSelected() == "0")
                {
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Select Atleast One 	Specialized Trade in Educational Qualification Tab');", true);
                    return;
                }
                #endregion
                string IsNoOfPost = CheckDivisionPost();
                string IsValidate = CheckGridValidations();

                string Is_Selected_Edu_Qualification = ValidateQualification();
                if (Is_Selected_Edu_Qualification == "0")
                {
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Select Atleast One Educational Qualification');", true);
                    return;
                }
                else if (Is_Selected_Edu_Qualification == "2")
                {
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Please Enter Minimum Percenatage for Mandatory Qualification (In Educational Qualification Tab)');", true);
                    return;
                }
                if (IsNoOfPost == "1")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('No. of Division Post are not equal to Total No. of Post');", true);
                    return;
                }

                //if (IsValidate == "1")
                //{
                //    ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('Please enter Minimum Marks in Percentage');", true);
                //}
                //else if (IsValidate == "2")
                //{
                //    ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('Please enter Course Mode');", true);
                //}
                else
                {

                    object[] insertdata = new object[100];

                    #region Document id Code
                    string chkDocument = "";
                    foreach (GridViewRow dr in gvDocuments.Rows)
                    {
                        CheckBox selectchk = (CheckBox)dr.FindControl("selectchk");
                        Label lbl_document_Id = (Label)dr.FindControl("lbl_document_Id");
                        if (selectchk.Checked == true)
                        {
                            chkDocument += lbl_document_Id.Text.ToString() + ",";
                        }
                    }
                    chkDocument = chkDocument.Trim(',');

                    insertdata[0] = chkDocument;


                    #region date validation

                    //insertdata[1] = objdal.DateConvert(txt_job_post_date.Text);


                    #region New Code Date with Time

                    insertdata[1] = Convert.ToDateTime((objdal.DateConvert(txt_job_post_date.Text.ToString()) + " " + txt_job_post_date_time.Text.Trim() + ":00"));
                    insertdata[2] = Convert.ToDateTime((objdal.DateConvert(txt_last_date_apply.Text.ToString())) + " " + txt_last_date_apply_time.Text.Trim() + ":00");
                    #endregion

                    // insertdata[2] = objdal.DateConvert(txt_last_date_apply.Text);
                    string date_of_interview = objdal.DateConvert(txt_date_interview.Text);

                    if (Convert.ToDateTime(objdal.DateConvert(txt_last_date_apply.Text.ToString())) <= Convert.ToDateTime(DateTime.Now))
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('Last apply date should be greater than today');", true);
                        return;
                    }
                    if (date_of_interview != "")
                    {
                        date_of_interview = txt_date_interview.Text.ToString();
                        insertdata[3] = Convert.ToDateTime(objdal.DateConvert(date_of_interview).ToString());
                    }
                    else
                    {
                        insertdata[3] = DBNull.Value;
                    }

                    #region New Code with Time Validation
                    if (Convert.ToDateTime((objdal.DateConvert(txt_job_post_date.Text.ToString()) + " " + txt_job_post_date_time.Text.Trim() + ":00")) > Convert.ToDateTime((objdal.DateConvert(txt_last_date_apply.Text.ToString())) + " " + txt_last_date_apply_time.Text.Trim() + ":00"))
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('Job post date should be less than last apply date');", true);
                        txt_job_post_date.Text = "";
                        txt_last_date_apply.Text = "";
                        return;
                    }
                    else if (date_of_interview != "")
                    {

                        if (Convert.ToDateTime(objdal.DateConvert(txt_last_date_apply.Text.ToString())) > Convert.ToDateTime(objdal.DateConvert(txt_date_interview.Text.ToString())))
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('Interview date should be greater than last apply date');", true);

                            txt_last_date_apply.Text = "";
                            txt_date_interview.Text = "";
                            return;
                        }
                    }
                    else
                    {
                        lbl_msg.Text = "";
                    }
                    #endregion


                    insertdata[4] = txt_advertisement_no.Text.ToString();
                    insertdata[5] = txt_job_title.Text.ToString();
                    insertdata[6] = txt_job_overview.Text.ToString();
                    insertdata[7] = Convert.ToDateTime(objdal.DateConvert(txt_age_limit_on.Text.ToString()));

                    if (txt_age_min.Text == "")
                    {
                        insertdata[8] = DBNull.Value;
                    }
                    else
                    {
                        insertdata[8] = Convert.ToInt32(txt_age_min.Text);
                    }

                    if (txt_age_on.Text == "")
                    {
                        insertdata[9] = DBNull.Value;
                    }
                    else
                    {
                        insertdata[9] = Convert.ToInt32(txt_age_on.Text);
                    }

                    if (txt_total_post.Text == "")
                    {
                        insertdata[10] = DBNull.Value;
                    }
                    else
                    {
                        insertdata[10] = Convert.ToInt32(txt_total_post.Text);
                    }


                    if (txt_general_post.Text == "")
                    {
                        insertdata[11] = DBNull.Value;
                    }
                    else
                    {
                        insertdata[11] = Convert.ToInt32(txt_general_post.Text);
                    }

                    if (txt_general_relaxation.Text == "")
                    {
                        insertdata[12] = DBNull.Value;
                    }
                    else
                    {
                        insertdata[12] = Convert.ToInt32(txt_general_relaxation.Text);
                    }

                    if (txt_general_fees.Text == "")
                    {
                        insertdata[13] = DBNull.Value;
                    }
                    else
                    {
                        insertdata[13] = Convert.ToDouble(txt_general_fees.Text);
                    }



                    if (txt_sc_post.Text == "")
                    {
                        insertdata[14] = DBNull.Value;
                    }
                    else
                    {
                        insertdata[14] = Convert.ToInt32(txt_sc_post.Text);
                    }

                    if (txt_sc_relaxation.Text == "")
                    {
                        insertdata[15] = DBNull.Value;
                    }
                    else
                    {
                        insertdata[15] = Convert.ToInt32(txt_sc_relaxation.Text);
                    }

                    if (txt_sc_fees.Text == "")
                    {
                        insertdata[16] = DBNull.Value;
                    }
                    else
                    {
                        insertdata[16] = Convert.ToDouble(txt_sc_fees.Text);
                    }

                    if (txt_obc_post.Text == "")
                    {
                        insertdata[17] = DBNull.Value;
                    }
                    else
                    {
                        insertdata[17] = Convert.ToInt32(txt_obc_post.Text);
                    }

                    if (txt_obc_relaxation.Text == "")
                    {
                        insertdata[18] = DBNull.Value;
                    }
                    else
                    {
                        insertdata[18] = Convert.ToInt32(txt_obc_relaxation.Text);
                    }

                    if (txt_obc_fees.Text == "")
                    {
                        insertdata[19] = DBNull.Value;
                    }
                    else
                    {
                        insertdata[19] = Convert.ToInt32(txt_obc_fees.Text);
                    }


                    if (txt_mdl_post.Text == "")
                    {
                        insertdata[20] = DBNull.Value;
                    }
                    else
                    {
                        insertdata[20] = Convert.ToInt32(txt_mdl_post.Text);
                    }

                    if (txt_mdl_relaxation.Text == "")
                    {
                        insertdata[21] = DBNull.Value;
                    }
                    else
                    {
                        insertdata[21] = Convert.ToInt32(txt_mdl_relaxation.Text);
                    }

                    if (txt_mdl_fees.Text == "")
                    {
                        insertdata[22] = DBNull.Value;
                    }
                    else
                    {
                        insertdata[22] = Convert.ToInt32(txt_mdl_fees.Text);
                    }

                    if (txt_st_post.Text == "")
                    {
                        insertdata[23] = DBNull.Value;
                    }
                    else
                    {
                        insertdata[23] = Convert.ToInt32(txt_st_post.Text);
                    }

                    if (txt_st_relaxation.Text == "")
                    {
                        insertdata[24] = DBNull.Value;
                    }
                    else
                    {
                        insertdata[24] = Convert.ToInt32(txt_st_relaxation.Text);
                    }

                    if (txt_st_fees.Text == "")
                    {
                        insertdata[25] = DBNull.Value;
                    }
                    else
                    {
                        insertdata[25] = Convert.ToDouble(txt_st_fees.Text);
                    }

                    if (txt_Exserviceman_post.Text == "")
                    {
                        insertdata[26] = DBNull.Value;
                    }
                    else
                    {
                        insertdata[26] = Convert.ToInt32(txt_Exserviceman_post.Text);
                    }

                    if (txt_Exserviceman_relaxation.Text == "")
                    {
                        insertdata[27] = DBNull.Value;
                    }
                    else
                    {
                        insertdata[27] = Convert.ToInt32(txt_Exserviceman_relaxation.Text);
                    }

                    if (txt_Exserviceman_fees.Text == "")
                    {
                        insertdata[28] = DBNull.Value;
                    }
                    else
                    {
                        insertdata[28] = Convert.ToDouble(txt_Exserviceman_fees.Text);
                    }

                    if (txt_phy_dis_post.Text == "")
                    {
                        insertdata[29] = DBNull.Value;
                    }
                    else
                    {
                        insertdata[29] = Convert.ToInt32(txt_phy_dis_post.Text);
                    }

                    if (txt_phy_dis_relaxation.Text == "")
                    {
                        insertdata[30] = DBNull.Value;
                    }
                    else
                    {
                        insertdata[30] = Convert.ToInt32(txt_phy_dis_relaxation.Text);
                    }

                    if (txt_phy_dis_fees.Text == "")
                    {
                        insertdata[31] = DBNull.Value;
                    }
                    else
                    {
                        insertdata[31] = Convert.ToDouble(txt_phy_dis_fees.Text);
                    }

                    if (txt_vh.Text == "")
                    {
                        insertdata[32] = DBNull.Value;
                    }
                    else
                    {
                        insertdata[32] = Convert.ToDouble(txt_vh.Text);
                    }

                    if (txt_hh.Text == "")
                    {
                        insertdata[33] = DBNull.Value;
                    }
                    else
                    {
                        insertdata[33] = Convert.ToInt32(txt_hh.Text);
                    }


                    if (txt_oh.Text == "")
                    {
                        insertdata[34] = DBNull.Value;
                    }
                    else
                    {
                        insertdata[34] = Convert.ToInt32(txt_oh.Text);
                    }

                    if (txt_post_other_info.Text == "")
                    {
                        insertdata[35] = DBNull.Value;
                    }
                    else
                    {
                        insertdata[35] = txt_post_other_info.Text.ToString();
                    }


                    string chkbox_id = "";
                    string chklist_id = "";
                    string txtper_id = "";

                    string mode_id = "";

                    foreach (GridViewRow dr in gv_job.Rows)
                    {
                        CheckBox chkbox = (CheckBox)dr.FindControl("chk_degree");
                        Label lbl_degree_id = (Label)dr.FindControl("lbl_degree_id");
                        TextBox txt_percentege = (TextBox)dr.FindControl("txt_percentage_min");

                        if (chkbox.Checked == true)
                        {
                            //DropDownList ddlMode = (DropDownList)dr.FindControl("ddlMode");
                            //mode_id += ddlMode.SelectedValue.ToString() + ",";
                            string IsSpe_Selected = "0";

                            CheckBoxList chklist_spec = (CheckBoxList)dr.FindControl("chklist_spec");
                            foreach (ListItem a in chklist_spec.Items)
                            {
                                if (a.Selected)
                                {
                                    chklist_id += a.Value + ",";
                                    IsSpe_Selected = "1";
                                }
                            }

                            if (IsSpe_Selected == "0")
                            {
                                ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('Select Specialization');", true);
                                return;
                            }

                            chkbox_id += lbl_degree_id.Text.ToString() + ",";
                            txtper_id += txt_percentege.Text + ",";
                        }
                    }

                    mode_id = mode_id.TrimEnd(',');

                    chklist_id = chklist_id.Trim(',');
                    chkbox_id = chkbox_id.Trim(',');
                    txtper_id = txtper_id.Trim(',');
                    if (chk_isGraduation.Checked)
                    {
                        if (chkbox_id.Equals("") || chklist_id.Equals(""))
                        {
                            lbl_msg.ForeColor = Color.Maroon;
                            lbl_msg.Text = "Please select Degree and Specialization";
                            return;
                        }
                    }


                    //if (txtper_id.Equals(""))
                    //{
                    //    lbl_msg.ForeColor = Color.Maroon; 
                    //    lbl_msg.Text = "Add minimum percentage criteria/ Atleast write '0' if minimum percentage criteria is not applicable. ";
                    //    return;
                    //}

                    if (!string.IsNullOrEmpty(chkbox_id))
                    {
                        insertdata[36] = chkbox_id.ToString();
                    }
                    else
                    {
                        insertdata[36] = DBNull.Value;
                    }

                    if (!string.IsNullOrEmpty(chklist_id))
                    {
                        insertdata[37] = chklist_id.ToString();
                    }
                    else
                    {
                        insertdata[37] = DBNull.Value;
                    }

                    if (txt_experience_min.Text == "")
                    {
                        insertdata[38] = DBNull.Value;
                    }
                    else
                    {
                        insertdata[38] = Convert.ToDouble(txt_experience_min.Text);
                    }

                    if (txt_exprience_max.Text == "")
                    {
                        insertdata[39] = DBNull.Value;
                    }
                    else
                    {
                        insertdata[39] = Convert.ToDouble(txt_exprience_max.Text);
                    }


                    insertdata[40] = txtper_id.ToString();


                    //Added new region for requirement no. s

                    #region job_post_only_for

                    string jp_of = "";
                    if (chk_general.Checked)
                    {
                        jp_of = "general,";
                    }
                    else
                    {
                        jp_of = "";
                    }
                    if (chk_sc.Checked)
                    {
                        jp_of = jp_of + "sc,";
                    }
                    else
                    {
                        jp_of = jp_of;
                    }
                    if (chk_obc.Checked)
                    {
                        jp_of = jp_of + "obc,";
                    }
                    else
                    {
                        jp_of = jp_of;
                    }
                    if (chk_mdl.Checked)
                    {
                        jp_of = jp_of + "mdl,";
                    }
                    else
                    {
                        jp_of = jp_of;
                    }
                    if (chk_st.Checked)
                    {
                        jp_of = jp_of + "st,";
                    }
                    else
                    {
                        jp_of = jp_of;
                    }



                    if (chk_Ex_MDL_Employee.Checked)
                    {
                        jp_of = jp_of + "Ex_MDL_Employee,";
                    }
                    else
                    {
                        jp_of = jp_of;
                    }

                    if (chk_Ex_MDL_Apprentice.Checked)
                    {
                        jp_of = jp_of + "Ex_MDL_Apprentice,";
                    }
                    else
                    {
                        jp_of = jp_of;
                    }



                    if (chk_ex_sm.Checked)
                    {
                        jp_of = jp_of + "Ex-serviceman,";
                    }
                    else
                    {
                        jp_of = jp_of;
                    }
                    if (chk_vh.Checked)
                    {
                        jp_of = jp_of + "vh,";
                    }
                    else
                    {
                        jp_of = jp_of;
                    }
                    if (chk_hh.Checked)
                    {
                        jp_of = jp_of + "hh,";
                    }
                    else
                    {
                        jp_of = jp_of;
                    }
                    if (chk_oh.Checked)
                    {
                        jp_of = jp_of + "oh,";
                    }
                    else
                    {
                        jp_of = jp_of;
                    }
                    if (chk_pd.Checked)
                    {
                        jp_of = jp_of + "pd,";
                    }
                    else
                    {
                        jp_of = jp_of;
                    }

                    //
                    if (chk_EWS_category.Checked)
                    {
                        jp_of = jp_of + "ews,";
                    }
                    else
                    {
                        jp_of = jp_of;
                    }

                    //


                    insertdata[41] = jp_of.Trim(',');
                    #endregion


                    insertdata[42] = txt_edu_other_info.Text.ToString();
                    insertdata[43] = ddl_grade.SelectedValue;
                    insertdata[44] = txt_job_description.Text.ToString();
                    insertdata[45] = ddl_pay_scale.SelectedValue;
                    if (chkduration.Checked == true)
                    {
                        insertdata[46] = 'Y';
                        insertdata[47] = txt_duration.Text.ToString();
                    }
                    else
                    {
                        insertdata[46] = 'N';
                        insertdata[47] = DBNull.Value;
                    }
                    insertdata[48] = txt_job_requirement.Text.ToString();
                    insertdata[49] = txt_job_other_info.Text.ToString();

                    #endregion
                    #endregion

                    #region posted file validation
                    if (FileUpload1.HasFile)
                    {
                        if (FileUpload1.PostedFile.ContentLength < 4096001)
                        {
                            string exxt = System.IO.Path.GetExtension(FileUpload1.PostedFile.FileName);
                            if (exxt != "")
                            {
                                if (exxt.ToLower() == ".pdf")
                                {
                                    resume = getfile(FileUpload1);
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
                            lbl_msg.Text = "Uploaded file size exceeds";
                            return;
                        }
                    }
                    #endregion

                    if (txt_vh.Text != "" || txt_hh.Text != "" || txt_oh.Text != "")
                    {
                        int phy_dis = (Convert.ToInt32(txt_vh.Text) + Convert.ToInt32(txt_hh.Text) + Convert.ToInt32(txt_oh.Text));
                        txt_phy_dis_post.Text = phy_dis.ToString();
                    }


                    if (chk_isSSC.Checked == true)
                    {
                        insertdata[50] = 'Y';
                    }
                    else
                    {
                        insertdata[50] = 'N';
                    }

                    if (chk_isHSC.Checked == true)
                    {
                        insertdata[51] = 'Y';
                    }
                    else
                    {
                        insertdata[51] = 'N';
                    }

                    if (chk_isGraduation.Checked == true)
                    {
                        insertdata[52] = 'Y';
                    }
                    else
                    {
                        insertdata[52] = 'N';
                    }

                    #region Test Center Code
                    string chktestcenter_id = "";
                    foreach (GridViewRow dr in gv_test_center.Rows)
                    {
                        CheckBox chkbox = (CheckBox)dr.FindControl("chk_test_center");
                        Label lbl_test_center_id = (Label)dr.FindControl("lbl_test_center_id");
                        if (chkbox.Checked == true)
                        {
                            chktestcenter_id += lbl_test_center_id.Text.ToString() + ",";
                        }
                    }
                    chktestcenter_id = chktestcenter_id.Trim(',');
                    if (chktestcenter_id.Equals(""))
                    {
                        chktestcenter_id = "0";
                    }
                    insertdata[53] = chktestcenter_id;

                    #endregion

                    if (chk_Gate_reg.Checked == true)
                    {
                        insertdata[54] = 'Y';
                    }
                    else
                    {
                        insertdata[54] = 'N';
                    }


                    #region division ids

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

                    insertdata[55] = division_id.ToString();
                    insertdata[56] = divion_posts.ToString();

                    #endregion

                    insertdata[57] = txtUpperAgelimit.Text.ToString();

                    string id = "";
                    int Count = gv_job.Rows.Count;
                    int ch = 0;
                    foreach (GridViewRow dg in gv_job.Rows)
                    {
                        CheckBox chkExp = (CheckBox)dg.FindControl("chkExp");
                        if (chkExp.Checked)
                        {
                            ch++;
                            if (id.Equals(""))
                            {
                                Label lbl_id = (Label)dg.FindControl("lbl_degree_id");
                                string p_id = lbl_id.Text;
                                id = "" + p_id + "";
                            }
                            else
                            {
                                Label lbl_id = (Label)dg.FindControl("lbl_degree_id");
                                string p_id = lbl_id.Text;
                                id = id + "," + p_id + "";
                            }
                        }
                    }

                    insertdata[58] = mode_id.ToString();

                    insertdata[59] = id.ToString();

                    string user_id = Session["User_id"].ToString();
                    if (Request.QueryString["id"] == null)
                    {
                        insertdata[60] = resume.ToString();
                        insertdata[61] = user_id;
                        insertdata[62] = IpAddress();

                        if (!string.IsNullOrEmpty(txtExperience_Reckoned.Text.ToString()))
                        {
                            string Experience_Reckoned = txtExperience_Reckoned.Text.ToString();
                            insertdata[63] = Convert.ToDateTime(objdal.DateConvert(Experience_Reckoned).ToString());
                        }
                        else
                        {
                            insertdata[63] = DBNull.Value;
                        }


                        if (!string.IsNullOrEmpty(txtJobInstructions.Value.ToString()))
                        {
                            insertdata[64] = txtJobInstructions.Value.ToString();
                        }
                        else
                        {
                            insertdata[64] = DBNull.Value;
                        }

                        insertdata[65] = "N";

                        HttpFileCollection hfc = Request.Files;

                        Random objrandom = new Random();
                        string PDF_XML = "<ROOT>";

                        for (int Index = 0; Index < gvInternalDocument.Rows.Count; Index++)
                        {
                            TextBox txtTitle = (TextBox)gvInternalDocument.Rows[Index].FindControl("txtTitle");
                            if (!string.IsNullOrEmpty(txtTitle.ToString()))
                            {
                                FileUpload fuTitleFile = (FileUpload)gvInternalDocument.Rows[Index].FindControl("fuTitleFile");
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

                                    PDF_XML += "<pdf Internal_Documents_Name='" + RemoveSpecialChars(txtTitle.Text.Replace("'", "")).Trim() + "' Internal_Documents_PDF='" + RemoveSpecialChars(fname.Replace("'", "")).Trim() + "'></pdf>";
                                    fuTitleFile.SaveAs(Server.MapPath("~/writereaddata/Job_Post\\") + RemoveSpecialChars(fname.Replace("'", "")).Trim());
                                }
                                else
                                {
                                    lbl_msg.Text = "Please select file";
                                }
                            }
                            else
                            {
                                lbl_msg.Text = "Please select document title.";
                            }
                        }
                        PDF_XML += "</ROOT>";


                        if (!string.IsNullOrEmpty(PDF_XML))
                        {
                            insertdata[66] = PDF_XML.Replace("&", "and");
                        }
                        else
                        {
                            insertdata[66] = DBNull.Value;
                        }



                        if (chk_isPost_Graduation.Checked == true)
                        {
                            insertdata[67] = 'Y';
                        }
                        else
                        {
                            insertdata[67] = 'N';
                        }


                        if (chk_isDiploma.Checked == true)
                        {
                            insertdata[68] = 'Y';
                        }
                        else
                        {
                            insertdata[68] = 'N';
                        }

                        HttpFileCollection Dhfc = Request.Files;

                        Random objrandomDynamic = new Random();
                        string PDF_XMLDynamic = "<ROOT>";

                        for (int Index = 0; Index < gvDynamicField.Rows.Count; Index++)
                        {
                            TextBox txtTitleEnglish = (TextBox)gvDynamicField.Rows[Index].FindControl("txtTitleEnglish");
                            if (!string.IsNullOrEmpty(txtTitleEnglish.ToString()))
                            {
                                FCKeditor txtTitleHindi = (FCKeditor)gvDynamicField.Rows[Index].FindControl("txtTitleHindi");
                                string title = (txtTitleHindi.Value.Trim()).ToString();
                                string act_file = Regex.Replace(title, "<.*?>", String.Empty);
                                DateTime dt = DateTime.Now;
                                int mil = dt.Millisecond;
                                string fname = objrandomDynamic.Next(1000).ToString() + dt.Millisecond.ToString();
                                fname += dt.ToString().Replace("/", "");
                                fname = fname.ToString().Replace(":", "");
                                fname = fname.ToString().Replace(" ", "");
                                fname = fname + act_file.Replace(" ", "");

                                PDF_XMLDynamic += "<pdf Dynamic_English='" + RemoveSpecialChars(txtTitleEnglish.Text.Replace("'", "")).Trim() + "' Dynamic_Hindi='" + RemoveSpecialChars(act_file.Replace("'", "")).Trim() + "'></pdf>";

                                //}
                                //else
                                //{
                                //    lbl_msg.Text = "Please select file";
                                //}
                            }
                            else
                            {
                                lbl_msg.Text = "Please select Dynamic Hindi.";
                            }
                        }
                        PDF_XMLDynamic += "</ROOT>";


                        if (!string.IsNullOrEmpty(PDF_XMLDynamic))
                        {
                            insertdata[69] = PDF_XMLDynamic.Replace("&", "and");
                        }
                        else
                        {
                            insertdata[69] = DBNull.Value;
                        }

                        if (txt_Ex_MDL_Employee_Post.Text == "")
                        {
                            insertdata[70] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[70] = Convert.ToInt32(txt_Ex_MDL_Employee_Post.Text);
                        }
                        if (txt_Ex_MDL_Employee_Age_Relax.Text == "")
                        {
                            insertdata[71] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[71] = Convert.ToInt32(txt_Ex_MDL_Employee_Age_Relax.Text);
                        }
                        if (txt_Ex_MDL_Employee_Fees.Text == "")
                        {
                            insertdata[72] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[72] = Convert.ToInt32(txt_Ex_MDL_Employee_Fees.Text);
                        }

                        if (txt_Ex_MDL_Apprentice_Post.Text == "")
                        {
                            insertdata[73] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[73] = Convert.ToInt32(txt_Ex_MDL_Apprentice_Post.Text);
                        }
                        if (txt_Ex_MDL_Apprentice_Age_Relax.Text == "")
                        {
                            insertdata[74] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[74] = Convert.ToInt32(txt_Ex_MDL_Apprentice_Age_Relax.Text);
                        }
                        if (txt_Ex_MDL_Apprentice_Fees.Text == "")
                        {
                            insertdata[75] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[75] = Convert.ToInt32(txt_Ex_MDL_Apprentice_Fees.Text);
                        }

                        if (txt_vh_relaxation.Text == "")
                        {
                            insertdata[76] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[76] = Convert.ToInt32(txt_vh_relaxation.Text);
                        }
                        if (txt_hh_relaxation.Text == "")
                        {
                            insertdata[77] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[77] = Convert.ToInt32(txt_hh_relaxation.Text);
                        }
                        if (txt_oh_relaxation.Text == "")
                        {
                            insertdata[78] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[78] = Convert.ToInt32(txt_oh_relaxation.Text);
                        }

                        insertdata[79] = GetModeXml();

                        string Docid = "";
                        foreach (GridViewRow dg in gv_job.Rows)
                        {
                            CheckBox chkAdditionalDoc = (CheckBox)dg.FindControl("chkAdditionalDoc");
                            if (chkAdditionalDoc.Checked)
                            {
                                if (Docid.Equals(""))
                                {
                                    Label lbl_id = (Label)dg.FindControl("lbl_degree_id");
                                    string p_id = lbl_id.Text;
                                    Docid = "" + p_id + "";
                                }
                                else
                                {
                                    Label lbl_id = (Label)dg.FindControl("lbl_degree_id");
                                    string p_id = lbl_id.Text;
                                    Docid = Docid + "," + p_id + "";
                                }
                            }
                        }

                        insertdata[80] = Docid.ToString().TrimEnd(',');
                        //
                        string PwdCategary = "";
                        foreach (ListItem a in chklistExclusivelyPwdCategary.Items)
                        {
                            if (a.Selected)
                            {
                                PwdCategary += a.Value + ",";
                            }
                        }
                        PwdCategary = PwdCategary.TrimEnd(',');

                        if (chkExclusivePwd.Checked)
                        {
                            insertdata[81] = "Y";
                            insertdata[82] = PwdCategary;
                        }
                        else
                        {
                            insertdata[81] = "N";
                            insertdata[82] = "";
                        }

                        insertdata[83] = GetCourseDurationXml();

                        if (!string.IsNullOrEmpty(txt_job_titleHindi.Value.ToString()))
                        {
                            insertdata[84] = Regex.Replace((txt_job_titleHindi.Value).ToString(), "<.*?>", String.Empty);
                        }
                        else
                        {
                            insertdata[84] = DBNull.Value;
                        }

                        if (chk_Apprentice.Checked == true)
                        {
                            insertdata[85] = 'Y';
                        }
                        else
                        {
                            insertdata[85] = 'N';
                        }

                        if (chk_ITI.Checked == true)
                        {
                            insertdata[86] = 'Y';
                        }
                        else
                        {
                            insertdata[86] = 'N';
                        }
                        if (chk_Gate_reg.Checked)
                        {
                            insertdata[87] = rbtnDrivingType.SelectedValue.ToString();
                        }
                        else
                        {
                            insertdata[87] = DBNull.Value;
                        }
                        //
                        if (!string.IsNullOrEmpty(txt_SSC_minper.Text.ToString()))
                        {
                            insertdata[88] = txt_SSC_minper.Text.ToString();
                        }
                        else
                        {
                            insertdata[88] = DBNull.Value;
                        }
                        if (!string.IsNullOrEmpty(txt_HSC_minper.Text.ToString()))
                        {
                            insertdata[89] = txt_HSC_minper.Text.ToString();
                        }
                        else
                        {
                            insertdata[89] = DBNull.Value;
                        }
                        if (!string.IsNullOrEmpty(txt_Graduation_minper.Text.ToString()))
                        {
                            insertdata[90] = txt_Graduation_minper.Text.ToString();
                        }
                        else
                        {
                            insertdata[90] = DBNull.Value;
                        }
                        if (!string.IsNullOrEmpty(txt_Diploma_minper.Text.ToString()))
                        {
                            insertdata[91] = txt_Diploma_minper.Text.ToString();
                        }
                        else
                        {
                            insertdata[91] = DBNull.Value;
                        }
                        if (!string.IsNullOrEmpty(txt_Apprentice_minper.Text.ToString()))
                        {
                            insertdata[92] = txt_Apprentice_minper.Text.ToString();
                        }
                        else
                        {
                            insertdata[92] = DBNull.Value;
                        }
                        if (!string.IsNullOrEmpty(txt_ITI_minper.Text.ToString()))
                        {
                            insertdata[93] = txt_ITI_minper.Text.ToString();
                        }
                        else
                        {
                            insertdata[93] = DBNull.Value;

                        }


                        //Ews Category

                        if (!string.IsNullOrEmpty(txt_EWS_category_post.Text.ToString()))
                        {
                            insertdata[94] = Convert.ToInt32(txt_EWS_category_post.Text);
                        }
                        else
                        {
                            insertdata[94] = DBNull.Value;
                        }
                        if (!string.IsNullOrEmpty(txt_EWS_category_Age_Relax.Text.ToString()))
                        {
                            insertdata[95] = Convert.ToInt32(txt_EWS_category_Age_Relax.Text);
                        }
                        else
                        {
                            insertdata[95] = DBNull.Value;
                        }
                        if (!string.IsNullOrEmpty(txt_EWS_category_Age_Fees.Text.ToString()))
                        {
                            insertdata[96] = Convert.ToDouble(txt_EWS_category_Age_Fees.Text);
                        }
                        else
                        {
                            insertdata[96] = DBNull.Value;
                        }
                        //
                        if (chk_Is_MDL_Exp_required.Checked)
                        {
                            insertdata[97] = "Y";
                        }
                        else
                        {
                            insertdata[97] = "N";
                        }
                        //
                        if (chk_Apprentice.Checked)
                        {
                            string ApprenticeSpecialisedTrade = "";
                            foreach (ListItem a in chklist_ApprenticeSpecialisedTrade.Items)
                            {
                                if (a.Selected)
                                {
                                    ApprenticeSpecialisedTrade += a.Value + ",";
                                }
                            }
                            ApprenticeSpecialisedTrade = ApprenticeSpecialisedTrade.TrimEnd(',');
                            insertdata[98] = ApprenticeSpecialisedTrade;
                        }
                        else
                        {
                            insertdata[98] = string.Empty;
                        }
                        //
                        string succcess = objJob.InsertJobPost(insertdata);

                        if (succcess != "0")
                        {
                            ClearControl(this);
                            // lbl_msg.ForeColor = Color.Green;
                            // lbl_msg.Text = "Job Posted Successfully";
                            ddl_grade.SelectedIndex = 0;
                            ddl_pay_scale.SelectedIndex = 0;

                            int job_id = Convert.ToInt32(succcess.ToString());

                            obj_jobaudit.Job_id = job_id;
                            obj_jobaudit.User_id = user_id;
                            obj_jobaudit.Action = "Preview Job";
                            obj_jobaudit.Inserttbl_Job_Audit_Trail();

                            string pagetitle = "jobpostlist";
                            Response.Redirect("NE-Job-Preview.aspx?id=" + objdal.Encode(job_id.ToString()) + "&pagetitle=" + objdal.Encode(pagetitle.ToString()), false);

                        }

                    }
                    else if (Request.QueryString["id"] != null)
                    {
                        if (resume == "")
                        {
                            insertdata[60] = lbl_uploadname.Text;
                        }
                        else
                        {
                            insertdata[60] = resume;
                        }

                        string id1 = objdal.Decode(Request.QueryString["id"]);

                        insertdata[61] = user_id;
                        insertdata[62] = IpAddress();

                        if (!string.IsNullOrEmpty(txtExperience_Reckoned.Text.ToString()))
                        {
                            string Experience_Reckoned = txtExperience_Reckoned.Text.ToString();
                            insertdata[63] = Convert.ToDateTime(objdal.DateConvert(Experience_Reckoned).ToString());
                        }
                        else
                        {
                            insertdata[63] = DBNull.Value;
                        }
                        insertdata[64] = id1;

                        if (!string.IsNullOrEmpty(txtJobInstructions.Value.ToString()))
                        {
                            insertdata[65] = txtJobInstructions.Value.ToString();
                        }
                        else
                        {
                            insertdata[65] = DBNull.Value;
                        }

                        insertdata[66] = "N";

                        HttpFileCollection hfc = Request.Files;

                        Random objrandom = new Random();
                        string PDF_XML = "<ROOT>";

                        for (int Index = 0; Index < gvInternalDocument.Rows.Count; Index++)
                        {
                            TextBox txtTitle = (TextBox)gvInternalDocument.Rows[Index].FindControl("txtTitle");
                            if (!string.IsNullOrEmpty(txtTitle.ToString()))
                            {
                                FileUpload fuTitleFile = (FileUpload)gvInternalDocument.Rows[Index].FindControl("fuTitleFile");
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

                                    PDF_XML += "<pdf Internal_Documents_Name='" + RemoveSpecialChars(txtTitle.Text.Replace("'", "")).Trim() + "' Internal_Documents_PDF='" + RemoveSpecialChars(fname.Replace("'", "")).Trim() + "'></pdf>";
                                    fuTitleFile.SaveAs(Server.MapPath("~/writereaddata/Job_Post\\") + RemoveSpecialChars(fname.Replace("'", "")).Trim());
                                }
                                else
                                {
                                    lbl_msg.Text = "Please select file";
                                }
                            }
                            else
                            {
                                lbl_msg.Text = "Please select document title.";
                            }
                        }
                        PDF_XML += "</ROOT>";


                        if (!string.IsNullOrEmpty(PDF_XML))
                        {
                            insertdata[67] = PDF_XML.Replace("&", "and");
                        }
                        else
                        {
                            insertdata[67] = DBNull.Value;
                        }

                        if (chk_isPost_Graduation.Checked == true)
                        {
                            insertdata[68] = 'Y';
                        }
                        else
                        {
                            insertdata[68] = 'N';
                        }


                        if (chk_isDiploma.Checked == true)
                        {
                            insertdata[69] = 'Y';
                        }
                        else
                        {
                            insertdata[69] = 'N';
                        }


                        HttpFileCollection Dhfc = Request.Files;

                        Random objrandomDynamic = new Random();
                        string PDF_XMLDynamic = "<ROOT>";

                        for (int Index = 0; Index < gvDynamicField.Rows.Count; Index++)
                        {
                            TextBox txtTitleEnglish = (TextBox)gvDynamicField.Rows[Index].FindControl("txtTitleEnglish");
                            if (!string.IsNullOrEmpty(txtTitleEnglish.ToString()))
                            {
                                FCKeditor txtTitleHindi = (FCKeditor)gvDynamicField.Rows[Index].FindControl("txtTitleHindi");
                                string title = (txtTitleHindi.Value.Trim()).ToString();

                                string act_file = Regex.Replace(title, "<.*?>", String.Empty);

                                DateTime dt = DateTime.Now;
                                int mil = dt.Millisecond;
                                string fname = objrandomDynamic.Next(1000).ToString() + dt.Millisecond.ToString();
                                fname += dt.ToString().Replace("/", "");
                                fname = fname.ToString().Replace(":", "");
                                fname = fname.ToString().Replace(" ", "");
                                fname = fname + act_file.Replace(" ", "");

                                PDF_XMLDynamic += "<pdf Dynamic_English='" + RemoveSpecialChars(txtTitleEnglish.Text.Replace("'", "")).Trim() + "' Dynamic_Hindi='" + RemoveSpecialChars(act_file.Replace("'", "")).Trim() + "'></pdf>";
                            }
                            else
                            {
                                lbl_msg.Text = "Please select Dynamic Hindi.";
                            }
                        }
                        PDF_XMLDynamic += "</ROOT>";


                        if (!string.IsNullOrEmpty(PDF_XMLDynamic))
                        {
                            insertdata[70] = PDF_XMLDynamic.Replace("&", "and");
                        }
                        else
                        {
                            insertdata[70] = DBNull.Value;
                        }

                        if (txt_Ex_MDL_Employee_Post.Text == "")
                        {
                            insertdata[71] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[71] = Convert.ToInt32(txt_Ex_MDL_Employee_Post.Text);
                        }
                        if (txt_Ex_MDL_Employee_Age_Relax.Text == "")
                        {
                            insertdata[72] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[72] = Convert.ToInt32(txt_Ex_MDL_Employee_Age_Relax.Text);
                        }
                        if (txt_Ex_MDL_Employee_Fees.Text == "")
                        {
                            insertdata[73] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[73] = Convert.ToInt32(txt_Ex_MDL_Employee_Fees.Text);
                        }



                        if (txt_Ex_MDL_Apprentice_Post.Text == "")
                        {
                            insertdata[74] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[74] = Convert.ToInt32(txt_Ex_MDL_Apprentice_Post.Text);
                        }
                        if (txt_Ex_MDL_Apprentice_Age_Relax.Text == "")
                        {
                            insertdata[75] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[75] = Convert.ToInt32(txt_Ex_MDL_Apprentice_Age_Relax.Text);
                        }
                        if (txt_Ex_MDL_Apprentice_Fees.Text == "")
                        {
                            insertdata[76] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[76] = Convert.ToInt32(txt_Ex_MDL_Apprentice_Fees.Text);
                        }

                        if (txt_vh_relaxation.Text == "")
                        {
                            insertdata[77] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[77] = Convert.ToInt32(txt_vh_relaxation.Text);
                        }
                        if (txt_hh_relaxation.Text == "")
                        {
                            insertdata[78] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[78] = Convert.ToInt32(txt_hh_relaxation.Text);
                        }
                        if (txt_oh_relaxation.Text == "")
                        {
                            insertdata[79] = DBNull.Value;
                        }
                        else
                        {
                            insertdata[79] = Convert.ToInt32(txt_oh_relaxation.Text);
                        }

                        insertdata[80] = GetModeXml();

                        string Docid = "";
                        foreach (GridViewRow dg in gv_job.Rows)
                        {
                            CheckBox chkAdditionalDoc = (CheckBox)dg.FindControl("chkAdditionalDoc");
                            if (chkAdditionalDoc.Checked)
                            {
                                if (Docid.Equals(""))
                                {
                                    Label lbl_id = (Label)dg.FindControl("lbl_degree_id");
                                    string p_id = lbl_id.Text;
                                    Docid = "" + p_id + "";
                                }
                                else
                                {
                                    Label lbl_id = (Label)dg.FindControl("lbl_degree_id");
                                    string p_id = lbl_id.Text;
                                    Docid = Docid + "," + p_id + "";
                                }
                            }
                        }

                        insertdata[81] = Docid.ToString().TrimEnd(',');

                        string PwdCategary = "";
                        foreach (ListItem a in chklistExclusivelyPwdCategary.Items)
                        {
                            if (a.Selected)
                            {
                                PwdCategary += a.Value + ",";
                            }
                        }
                        PwdCategary = PwdCategary.TrimEnd(',');

                        if (chkExclusivePwd.Checked)
                        {
                            insertdata[82] = "Y";
                            insertdata[83] = PwdCategary;
                        }
                        else
                        {
                            insertdata[82] = "N";
                            insertdata[83] = "";
                        }

                        insertdata[84] = GetCourseDurationXml();

                        if (!string.IsNullOrEmpty(txt_job_titleHindi.Value.ToString()))
                        {
                            insertdata[85] = Regex.Replace((txt_job_titleHindi.Value).ToString(), "<.*?>", String.Empty);
                        }
                        else
                        {
                            insertdata[85] = DBNull.Value;
                        }
                        if (chk_Apprentice.Checked == true)
                        {
                            insertdata[86] = 'Y';
                        }
                        else
                        {
                            insertdata[86] = 'N';
                        }
                        if (chk_ITI.Checked == true)
                        {
                            insertdata[87] = 'Y';
                        }
                        else
                        {
                            insertdata[87] = 'N';
                        }
                        if (chk_Gate_reg.Checked)
                        {
                            insertdata[88] = rbtnDrivingType.SelectedValue.ToString();
                        }
                        else
                        {
                            insertdata[88] = DBNull.Value;
                        }

                        //
                        if (!string.IsNullOrEmpty(txt_SSC_minper.Text.ToString()))
                        {
                            insertdata[89] = txt_SSC_minper.Text.ToString();
                        }
                        else
                        {
                            insertdata[89] = DBNull.Value;
                        }
                        if (!string.IsNullOrEmpty(txt_HSC_minper.Text.ToString()))
                        {
                            insertdata[90] = txt_HSC_minper.Text.ToString();
                        }
                        else
                        {
                            insertdata[90] = DBNull.Value;
                        }
                        if (!string.IsNullOrEmpty(txt_Graduation_minper.Text.ToString()))
                        {
                            insertdata[91] = txt_Graduation_minper.Text.ToString();
                        }
                        else
                        {
                            insertdata[91] = DBNull.Value;
                        }
                        if (!string.IsNullOrEmpty(txt_Diploma_minper.Text.ToString()))
                        {
                            insertdata[92] = txt_Diploma_minper.Text.ToString();
                        }
                        else
                        {
                            insertdata[92] = DBNull.Value;
                        }
                        if (!string.IsNullOrEmpty(txt_Apprentice_minper.Text.ToString()))
                        {
                            insertdata[93] = txt_Apprentice_minper.Text.ToString();
                        }
                        else
                        {
                            insertdata[93] = DBNull.Value;
                        }
                        if (!string.IsNullOrEmpty(txt_ITI_minper.Text.ToString()))
                        {
                            insertdata[94] = txt_ITI_minper.Text.ToString();
                        }
                        else
                        {
                            insertdata[94] = DBNull.Value;
                        }

                        // Ews Category
                        if (!string.IsNullOrEmpty(txt_EWS_category_post.Text.ToString()))
                        {
                            insertdata[95] = Convert.ToInt32(txt_EWS_category_post.Text);
                        }
                        else
                        {
                            insertdata[95] = DBNull.Value;
                        }
                        if (!string.IsNullOrEmpty(txt_EWS_category_Age_Relax.Text.ToString()))
                        {
                            insertdata[96] = Convert.ToInt32(txt_EWS_category_Age_Relax.Text);
                        }
                        else
                        {
                            insertdata[96] = DBNull.Value;
                        }
                        if (!string.IsNullOrEmpty(txt_EWS_category_Age_Fees.Text.ToString()))
                        {
                            insertdata[97] = Convert.ToDouble(txt_EWS_category_Age_Fees.Text);
                        }
                        else
                        {
                            insertdata[97] = DBNull.Value;
                        }
                        //
                        if (chk_Is_MDL_Exp_required.Checked)
                        {
                            insertdata[98] = "Y";
                        }
                        else
                        {
                            insertdata[98] = "N";
                        }


                        if (chk_Apprentice.Checked)
                        {
                            string ApprenticeSpecialisedTrade = "";
                            foreach (ListItem a in chklist_ApprenticeSpecialisedTrade.Items)
                            {
                                if (a.Selected)
                                {
                                    ApprenticeSpecialisedTrade += a.Value + ",";
                                }
                            }
                            ApprenticeSpecialisedTrade = ApprenticeSpecialisedTrade.TrimEnd(',');
                            insertdata[99] = ApprenticeSpecialisedTrade;
                        }
                        else
                        {
                            insertdata[99] = string.Empty;
                        }

                        string succcess = objJob.UpdateJobPost(insertdata);

                        if (succcess == "1")
                        {
                            BindData();
                            obj_jobaudit.Job_id = id1;
                            obj_jobaudit.User_id = user_id;
                            obj_jobaudit.Action = "Update Job";
                            obj_jobaudit.Inserttbl_Job_Audit_Trail();

                            showdata(objdal.Decode(Request.QueryString["id"]));
                            lbl_msg.ForeColor = Color.Green;
                            lbl_msg.Text = "Job Updated Successfully";
                            divForm.Visible = false;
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

    private string CheckGridValidations()
    {
        string str = "3";
        for (int index = 0; index < gv_job.Rows.Count; index++)
        {
            RequiredFieldValidator rfvAttributeType = (RequiredFieldValidator)gv_job.Rows[index].FindControl("rfvAttributeType");
            RequiredFieldValidator rfvpercentage_min = (RequiredFieldValidator)gv_job.Rows[index].FindControl("rfvpercentage_min");
            TextBox txtDivisionPosts = (TextBox)gv_job.Rows[index].FindControl("txtDivisionPosts");
            CheckBox chk_degree = (CheckBox)gv_job.Rows[index].FindControl("chk_degree");

            TextBox t = (TextBox)gv_job.Rows[index].FindControl("txt_percentage_min");
            DropDownList ddlMode = (DropDownList)gv_job.Rows[index].FindControl("ddlMode");

            if (chk_degree.Checked == true)
            {
                if (t.Text.Trim() == "")
                {
                    //hf_Course.Value = "1";
                    //str = "1";
                }
                //if (ddlMode.SelectedItem.Text.ToString() == "Select")
                //{
                //    hf_Course.Value = "1";
                //    str = "2";
                //}
            }
        }
        return str;
    }

    protected void chk_degree_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chkDegree = (CheckBox)sender;
        if (chkDegree.Checked)
        {
            GridViewRow gr = (GridViewRow)((CheckBox)sender).Parent.Parent;
            CheckBoxList chklist_spec = (CheckBoxList)gv_job.Rows[gr.RowIndex].FindControl("chklist_spec");
            CheckBoxList chk_DegreeDuration = (CheckBoxList)gv_job.Rows[gr.RowIndex].FindControl("chk_DegreeDuration");
            TextBox txt_per = (TextBox)gv_job.Rows[gr.RowIndex].FindControl("txt_percentage_min");
            CheckBoxList chklistMode = (CheckBoxList)gv_job.Rows[gr.RowIndex].FindControl("chklistMode");
            CheckBox chkExp = (CheckBox)gv_job.Rows[gr.RowIndex].FindControl("chkExp");
            CheckBox chkAdditionalDoc = (CheckBox)gv_job.Rows[gr.RowIndex].FindControl("chkAdditionalDoc");
            Label lblAdditionalDoc = (Label)gv_job.Rows[gr.RowIndex].FindControl("lblAdditionalDoc");

            chklist_spec.Visible = true;
            chk_DegreeDuration.Visible = true;
            txt_per.Visible = true;
            chklistMode.Visible = true;
            chkExp.Visible = true;
            chkAdditionalDoc.Visible = true;
            lblAdditionalDoc.Visible = true;
            hf_Course.Value = "1";
        }
        else
        {
            GridViewRow gr = (GridViewRow)((CheckBox)sender).Parent.Parent;
            CheckBoxList chklist_spec = (CheckBoxList)gv_job.Rows[gr.RowIndex].FindControl("chklist_spec");
            CheckBoxList chk_DegreeDuration = (CheckBoxList)gv_job.Rows[gr.RowIndex].FindControl("chk_DegreeDuration");
            TextBox txt_per = (TextBox)gv_job.Rows[gr.RowIndex].FindControl("txt_percentage_min");
            CheckBoxList chklistMode = (CheckBoxList)gv_job.Rows[gr.RowIndex].FindControl("chklistMode");
            CheckBox chkExp = (CheckBox)gv_job.Rows[gr.RowIndex].FindControl("chkExp");
            CheckBox chkAdditionalDoc = (CheckBox)gv_job.Rows[gr.RowIndex].FindControl("chkAdditionalDoc");
            Label lblAdditionalDoc = (Label)gv_job.Rows[gr.RowIndex].FindControl("lblAdditionalDoc");

            chklist_spec.Visible = false;
            chk_DegreeDuration.Visible = false;
            txt_per.Visible = false;
            chklistMode.Visible = false;
            chkExp.Visible = false;
            chkAdditionalDoc.Visible = false;
            lblAdditionalDoc.Visible = false;
            hf_Course.Value = "1";
        }
    }

    private string getfile(FileUpload Filecontrol)
    {
        try
        {
            string file = "";
            string fpath = "";
            file = Filecontrol.PostedFile.FileName;
            //Response.Write("<br>file==>" + file.ToString());
            file = Path.GetFileName(file);
            if (!file.Equals(""))
            {
                string filename = Path.GetFileNameWithoutExtension(file);
                string extenssion = Path.GetExtension(file);
                //to prefix the file name with the current date and time...
                DateTime dt = DateTime.Now;
                string fname = dt.ToString().Replace("/", "");
                fname = fname.ToString().Replace(":", "");
                fname = fname.ToString().Replace(" ", "");
                file = fname + filename + extenssion;
                //Storing the uploaded file in tour folder in the project on the server
                string s_path = Server.MapPath("~/writereaddata/");
                fpath = s_path + file;
                //Save file with new file name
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

    protected void chkduration_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            if (chkduration.Checked == true)
            {
                txt_duration.Visible = true;
                lbl_duration.Visible = true;
            }
            else
            {
                txt_duration.Visible = false;
                lbl_duration.Visible = false;
            }
            hf_Course.Value = "2";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void showdata(string id)
    {
        try
        {
            obj_jobpost.Id = id.ToString();
            obj_jobpost.Searchtbl_post_jobByID();
            if (obj_jobpost.Dstbl_post_job.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Is_MDL_Exp_required"].ToString()))
                {
                    if (obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Is_MDL_Exp_required"].ToString() == "Y")
                    {
                        chk_Is_MDL_Exp_required.Checked = true;
                    }
                    else
                    {
                        chk_Is_MDL_Exp_required.Checked = false;
                    }
                }
                else
                {
                    chk_Is_MDL_Exp_required.Checked = false;
                }


                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Job_post_date"].ToString()))
                {
                    txt_job_post_date.Text = Convert.ToDateTime(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Job_post_date"].ToString()).ToString("dd/MM/yyyy");
                    txt_job_post_date_time.Text = Convert.ToDateTime(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Job_post_date"].ToString()).ToString("HH:mm");
                }
                else
                {
                    txt_job_post_date.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Last_date_apply"].ToString()))
                {
                    txt_last_date_apply.Text = Convert.ToDateTime(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Last_date_apply"].ToString()).ToString("dd/MM/yyyy");
                    txt_last_date_apply_time.Text = Convert.ToDateTime(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Last_date_apply"].ToString()).ToString("HH:mm");
                }
                else
                {
                    txt_last_date_apply.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Date_of_interview"].ToString()))
                {
                    txt_date_interview.Text = Convert.ToDateTime(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Date_of_interview"].ToString()).ToString("dd/MM/yyyy");
                    string[] SSCYOP = txt_date_interview.Text.Split('/');
                    if (SSCYOP[2].ToString() == "1900")
                    {
                        txt_date_interview.Text = "";
                    }
                }
                else
                {
                    txt_date_interview.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Experience_to_be_reckoned_as_on"].ToString()))
                {
                    txtExperience_Reckoned.Text = Convert.ToDateTime(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Experience_to_be_reckoned_as_on"].ToString()).ToString("dd/MM/yyyy");
                }
                else
                {
                    txtExperience_Reckoned.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["UpperAgeAfterRelaxation"].ToString()))
                {
                    txtUpperAgelimit.Text = objdal.DateConvert(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["UpperAgeAfterRelaxation"].ToString()).ToString();
                }
                else
                {
                    txtUpperAgelimit.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Advertisement_no"].ToString()))
                {
                    txt_advertisement_no.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Advertisement_no"].ToString();
                }
                else
                {
                    txt_advertisement_no.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Job_title"].ToString()))
                {
                    txt_job_title.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Job_title"].ToString();
                }
                else
                {
                    txt_job_title.Text = "";
                }
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Job_title_Hindi"].ToString()))
                {
                    txt_job_titleHindi.Value = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Job_title_Hindi"].ToString();
                }
                else
                {
                    txt_job_titleHindi.Value = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Job_overview"].ToString()))
                {
                    txt_job_overview.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Job_overview"].ToString();
                }
                else
                {
                    txt_job_overview.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Age_limit_on"].ToString()))
                {
                    txt_age_limit_on.Text = Convert.ToDateTime(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Age_limit_on"].ToString()).ToString("dd/MM/yyyy");
                }
                else
                {
                    txt_age_limit_on.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Post_age_min"].ToString()))
                {
                    txt_age_min.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Post_age_min"].ToString();
                }
                else
                {
                    txt_age_min.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Post_age_max"].ToString()))
                {
                    txt_age_on.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Post_age_max"].ToString();
                }
                else
                {
                    txt_age_on.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Total_post"].ToString()))
                {
                    txt_total_post.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Total_post"].ToString();
                }
                else
                {
                    txt_total_post.Text = "";
                }
                //
                //
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["ExclusivePwd"].ToString()))
                {
                    if (obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["ExclusivePwd"].ToString() == "Y")
                    {
                        chkExclusivePwd.Checked = true;
                        trExclusivelyPwdCategary.Visible = true;
                        if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["ExclusivePwdCategary"].ToString()))
                        {

                            string chklist = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["ExclusivePwdCategary"].ToString();
                            string[] ExclusivelyPwdCategary = chklist.Split(',');
                            for (int i = 0; i < ExclusivelyPwdCategary.Length; i++)
                            {
                                foreach (ListItem li in chklistExclusivelyPwdCategary.Items)
                                {
                                    if (li.Value == ExclusivelyPwdCategary[i].ToString())
                                    {
                                        li.Selected = true;
                                    }
                                }
                            }

                        }
                    }
                    else
                    {
                        chkExclusivePwd.Checked = false;
                        trExclusivelyPwdCategary.Visible = false;
                    }

                }
                else
                {
                    chkExclusivePwd.Checked = false;
                    trExclusivelyPwdCategary.Visible = false;
                }
                //

                //
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["General_post"].ToString()))
                {
                    txt_general_post.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["General_post"].ToString();
                }
                else
                {
                    txt_general_post.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["General_age_relaxation"].ToString()))
                {
                    txt_general_relaxation.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["General_age_relaxation"].ToString();
                }
                else
                {
                    txt_general_relaxation.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["General_fees"].ToString()))
                {
                    txt_general_fees.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["General_fees"].ToString();
                }
                else
                {
                    txt_general_fees.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Sc_post"].ToString()))
                {
                    txt_sc_post.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Sc_post"].ToString();
                }
                else
                {
                    txt_sc_post.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Sc_age_relaxation"].ToString()))
                {
                    txt_sc_relaxation.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Sc_age_relaxation"].ToString();
                }
                else
                {
                    txt_sc_relaxation.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Sc_fees"].ToString()))
                {
                    txt_sc_fees.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Sc_fees"].ToString();
                }
                else
                {
                    txt_sc_fees.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Obc_post"].ToString()))
                {
                    txt_obc_post.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Obc_post"].ToString();
                }
                else
                {
                    txt_obc_post.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Obc_age_relaxation"].ToString()))
                {
                    txt_obc_relaxation.Text = objdal.DateConvert(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Obc_age_relaxation"].ToString());
                }
                else
                {
                    txt_obc_relaxation.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Obc_fees"].ToString()))
                {
                    txt_obc_fees.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Obc_fees"].ToString();
                }
                else
                {
                    txt_obc_fees.Text = "";
                }



                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Mdl_post"].ToString()))
                {
                    txt_mdl_post.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Mdl_post"].ToString();
                }
                else
                {
                    txt_mdl_post.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Mdl_age_relaxation"].ToString()))
                {
                    txt_mdl_relaxation.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Mdl_age_relaxation"].ToString();
                }
                else
                {
                    txt_mdl_relaxation.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Mdl_fees"].ToString()))
                {
                    txt_mdl_fees.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Mdl_fees"].ToString();
                }
                else
                {
                    txt_mdl_fees.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["St_post"].ToString()))
                {
                    txt_st_post.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["St_post"].ToString();
                }
                else
                {
                    txt_st_post.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["St_age_relaxation"].ToString()))
                {
                    txt_st_relaxation.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["St_age_relaxation"].ToString();
                }
                else
                {
                    txt_st_relaxation.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["St_fees"].ToString()))
                {
                    txt_st_fees.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["St_fees"].ToString();
                }
                else
                {
                    txt_st_fees.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_serviceman_post"].ToString()))
                {
                    txt_Exserviceman_post.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_serviceman_post"].ToString();
                }
                else
                {
                    txt_Exserviceman_post.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_serviceman_age_relaxation"].ToString()))
                {
                    txt_Exserviceman_relaxation.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_serviceman_age_relaxation"].ToString();
                }
                else
                {
                    txt_Exserviceman_relaxation.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_serviceman_fees"].ToString()))
                {
                    txt_Exserviceman_fees.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_serviceman_fees"].ToString();
                }
                else
                {
                    txt_Exserviceman_fees.Text = "";
                }



                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_MDL_Apprentice_Post"].ToString()))
                {
                    txt_Ex_MDL_Apprentice_Post.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_MDL_Apprentice_Post"].ToString();
                }
                else
                {
                    txt_Ex_MDL_Apprentice_Post.Text = "";
                }
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_MDL_Apprentice_Age_Relax"].ToString()))
                {
                    txt_Ex_MDL_Apprentice_Age_Relax.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_MDL_Apprentice_Age_Relax"].ToString();
                }
                else
                {
                    txt_Ex_MDL_Apprentice_Age_Relax.Text = "";
                }
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_MDL_Apprentice_Fees"].ToString()))
                {
                    txt_Ex_MDL_Apprentice_Fees.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_MDL_Apprentice_Fees"].ToString();
                }
                else
                {
                    txt_Ex_MDL_Apprentice_Fees.Text = "";
                }
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_MDL_Employee_Post"].ToString()))
                {
                    txt_Ex_MDL_Employee_Post.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_MDL_Employee_Post"].ToString();
                }
                else
                {
                    txt_Ex_MDL_Employee_Post.Text = "";
                }
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_MDL_Employee_Age_Relax"].ToString()))
                {
                    txt_Ex_MDL_Employee_Age_Relax.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_MDL_Employee_Age_Relax"].ToString();
                }
                else
                {
                    txt_Ex_MDL_Employee_Age_Relax.Text = "";
                }
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_MDL_Employee_Fees"].ToString()))
                {
                    txt_Ex_MDL_Employee_Fees.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_MDL_Employee_Fees"].ToString();
                }
                else
                {
                    txt_Ex_MDL_Employee_Fees.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Physical_disability_post"].ToString()))
                {
                    txt_phy_dis_post.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Physical_disability_post"].ToString();
                }
                else
                {
                    txt_phy_dis_post.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Physical_disability_age_relaxation"].ToString()))
                {
                    txt_phy_dis_relaxation.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Physical_disability_age_relaxation"].ToString();
                }
                else
                {
                    txt_phy_dis_relaxation.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Physical_disability_fees"].ToString()))
                {
                    txt_phy_dis_fees.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Physical_disability_fees"].ToString();
                }
                else
                {
                    txt_phy_dis_fees.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Vh_post"].ToString()))
                {
                    txt_vh.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Vh_post"].ToString();
                }
                else
                {
                    txt_vh.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Hh_post"].ToString()))
                {
                    txt_hh.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Hh_post"].ToString();
                }
                else
                {
                    txt_hh.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Oh_post"].ToString()))
                {
                    txt_oh.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Oh_post"].ToString();
                }
                else
                {
                    txt_oh.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Post_other_information"].ToString()))
                {
                    txt_post_other_info.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Post_other_information"].ToString();
                }
                else
                {
                    txt_post_other_info.Text = "";
                }

                //EWS Category
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["EWS_category_post"].ToString()))
                {
                    txt_EWS_category_post.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["EWS_category_post"].ToString();
                }
                else
                {
                    txt_EWS_category_post.Text = "";
                }
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["EWS_Category_age_relaxation"].ToString()))
                {
                    txt_EWS_category_Age_Relax.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["EWS_Category_age_relaxation"].ToString();
                }
                else
                {
                    txt_EWS_category_Age_Relax.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["EWS_Category_fees"].ToString()))
                {
                    txt_EWS_category_Age_Fees.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["EWS_Category_fees"].ToString();
                }
                else
                {
                    txt_EWS_category_Age_Fees.Text = "";
                }


                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Vh_age_relaxation"].ToString()))
                {
                    txt_vh_relaxation.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Vh_age_relaxation"].ToString();
                }
                else
                {
                    txt_vh_relaxation.Text = "";
                }
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Hh_age_relaxation"].ToString()))
                {
                    txt_hh_relaxation.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Hh_age_relaxation"].ToString();
                }
                else
                {
                    txt_hh_relaxation.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Oh_age_relaxation"].ToString()))
                {
                    txt_oh_relaxation.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Oh_age_relaxation"].ToString();
                }
                else
                {
                    txt_oh_relaxation.Text = "";
                }

                //


                #region Job instructions

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["JobInstructions"].ToString()))
                {
                    txtJobInstructions.Value = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["JobInstructions"].ToString();
                }
                else
                {
                    txtJobInstructions.Value = "";
                }

                #endregion

                #region documents

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Document_Ids"].ToString()))
                {
                    string document_id = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Document_Ids"].ToString();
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

                #endregion

                #region get_post_job_only_for
                string get_post_only = "";
                string[] get_post_id;
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["post_only_for"].ToString()))
                {

                    get_post_only = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["post_only_for"].ToString();
                    get_post_id = get_post_only.Split(',');
                    foreach (string s in get_post_id)
                    {
                        if (s.ToString() == "general")
                        {
                            chk_general.Checked = true;
                            continue;
                        }
                        else if (s.ToString() == "sc")
                        {
                            chk_sc.Checked = true;
                            continue;
                        }
                        else if (s.ToString() == "obc")
                        {
                            chk_obc.Checked = true;
                            continue;
                        }
                        else if (s.ToString() == "mdl")
                        {
                            chk_mdl.Checked = true;
                            continue;
                        }
                        else if (s.ToString() == "st")
                        {
                            chk_st.Checked = true;
                            continue;
                        }

                        else if (s.ToString() == "Ex_MDL_Employee")
                        {
                            chk_Ex_MDL_Employee.Checked = true;
                            continue;
                        }
                        else if (s.ToString() == "Ex_MDL_Apprentice")
                        {
                            chk_Ex_MDL_Apprentice.Checked = true;
                            continue;
                        }


                        else if (s.ToString() == "Ex-serviceman")
                        {
                            chk_ex_sm.Checked = true;
                            continue;
                        }
                        else if (s.ToString() == "vh")
                        {
                            chk_vh.Checked = true;
                            chk_pd.Checked = true;
                            continue;
                        }
                        else if (s.ToString() == "hh")
                        {
                            chk_hh.Checked = true;
                            chk_pd.Checked = true;
                            continue;
                        }
                        else if (s.ToString() == "oh")
                        {
                            chk_oh.Checked = true;
                            chk_pd.Checked = true;
                            continue;
                        }
                        else if (s.ToString() == "pd")
                        {
                            chk_pd.Checked = true;
                            continue;
                        }
                        else if (s.ToString() == "ews")
                        {
                            chk_EWS_category.Checked = true;
                            continue;
                        }
                    }

                }

                #endregion

                #region Degree
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Degree_ids"].ToString()))
                {

                    string chkid = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Degree_ids"].ToString();
                    string[] chk = chkid.Split(',');
                    for (int i = 0; i < chk.Length; i++)
                    {
                        foreach (GridViewRow dr in gv_job.Rows)
                        {
                            CheckBoxList chklist_spec = (CheckBoxList)dr.FindControl("chklist_spec");
                            CheckBox chkbox = (CheckBox)dr.FindControl("chk_degree");
                            Label lbl_degree_id = (Label)dr.FindControl("lbl_degree_id");
                            CheckBoxList chk_DegreeDuration = (CheckBoxList)dr.FindControl("chk_DegreeDuration");
                            CheckBoxList chklistMode = (CheckBoxList)dr.FindControl("chklistMode");
                            CheckBox chkExp = (CheckBox)dr.FindControl("chkExp");
                            CheckBox chkAdditionalDoc = (CheckBox)dr.FindControl("chkAdditionalDoc");
                            Label lblAdditionalDoc = (Label)dr.FindControl("lblAdditionalDoc");

                            if (lbl_degree_id.Text.ToString() == chk[i])
                            {
                                string chklist = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Specialization_ids"].ToString();
                                string[] chklistids = chklist.Split(',');
                                chkbox.Checked = true;
                                chklist_spec.Visible = true;
                                chkExp.Visible = true;
                                chklistMode.Visible = true;
                                chk_DegreeDuration.Visible = true;
                                chkAdditionalDoc.Visible = true;
                                lblAdditionalDoc.Visible = true;
                            }
                        }
                    }
                }


                #endregion

                #region Test Center
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Test_center_ids"].ToString()))
                {

                    string chkid = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Test_center_ids"].ToString();
                    string[] chk = chkid.Split(',');
                    for (int i = 0; i < chk.Length; i++)
                    {
                        foreach (GridViewRow dr in gv_test_center.Rows)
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

                #region specialization

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Specialization_ids"].ToString()))
                {
                    foreach (GridViewRow dr in gv_job.Rows)
                    {
                        CheckBoxList chklist_spec = (CheckBoxList)dr.FindControl("chklist_spec");
                        string chklist = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Specialization_ids"].ToString();
                        string[] chklistids = chklist.Split(',');
                        for (int i = 0; i < chklistids.Length; i++)
                        {
                            foreach (ListItem li in chklist_spec.Items)
                            {
                                if (li.Value == chklistids[i].ToString())
                                {
                                    li.Selected = true;
                                }
                            }
                        }
                    }
                }
                #endregion

                #region percentage

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Percentage_min"].ToString()))
                {
                    string chkid = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Degree_ids"].ToString();
                    string txtid = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Percentage_min"].ToString();

                    string[] chk = chkid.Split(',');
                    string[] txt = txtid.Split(',');
                    for (int i = 0; i < chk.Length; i++)
                    {
                        foreach (GridViewRow dr in gv_job.Rows)
                        {
                            CheckBox chkbox = (CheckBox)dr.FindControl("chk_degree");
                            TextBox txtper = (TextBox)dr.FindControl("txt_percentage_min");
                            Label lbl_degree_id = (Label)dr.FindControl("lbl_degree_id");

                            if (lbl_degree_id.Text.ToString() == chk[i])
                            {
                                txtper.Text = txt[i];
                                txtper.Visible = true;
                            }
                        }
                    }
                }
                #endregion

                #region degree
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Course_Mode"].ToString()))
                {
                    string chkid = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Degree_ids"].ToString();
                    string Mode_id = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Course_Mode"].ToString();

                    string[] chk = chkid.Split(',');
                    string[] mode = Mode_id.Split(',');

                    for (int i = 0; i < chk.Length; i++)
                    {
                        foreach (GridViewRow gr in gv_job.Rows)
                        {
                            CheckBox chkbox = (CheckBox)gr.FindControl("chk_degree");
                            Label lbl_degree_id = (Label)gr.FindControl("lbl_degree_id");
                            //DropDownList ddlMode = (DropDownList)gr.FindControl("ddlMode");
                            //if (lbl_degree_id.Text.ToString() == chk[i])
                            //{
                            //    ddlMode.Items.FindByValue(mode[i]).Selected = true;
                            //}
                        }
                    }

                }
                #endregion

                #region Divisions

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["division_NoOfposts"].ToString()))
                {
                    string divisionsplit = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["division_NoOfposts"].ToString();
                    string[] div = divisionsplit.Split(',');
                    for (int index = 0; index < gvDivision.Rows.Count; index++)
                    {
                        TextBox txtDivisionPosts = (TextBox)gvDivision.Rows[index].FindControl("txtDivisionPosts");
                        txtDivisionPosts.Text = div[index];
                    }
                }
                #endregion

                #region ExperienceToBeReckonedFrom
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["ExpReckonedFrom"].ToString()))
                {
                    string ExpReckonedFrom = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["ExpReckonedFrom"].ToString();
                    string[] expReck = ExpReckonedFrom.Split(',');
                    for (int index = 0; index < gv_job.Rows.Count; index++)
                    {
                        Label lbl_degree_id = (Label)gv_job.Rows[index].FindControl("lbl_degree_id");
                        CheckBox chkExp = (CheckBox)gv_job.Rows[index].FindControl("chkExp");

                        for (int j = 0; j < expReck.Length; j++)
                        {
                            if (lbl_degree_id.Text.ToString() == expReck[j].ToString())
                            {
                                chkExp.Checked = true;
                            }
                        }
                    }
                }
                #endregion

                #region AdditionalDocument
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["AdditionalDocDegree"].ToString()))
                {
                    string AdditionalDocument = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["AdditionalDocDegree"].ToString();
                    string[] AdditionalDoc = AdditionalDocument.Split(',');
                    for (int index = 0; index < gv_job.Rows.Count; index++)
                    {
                        Label lbl_degree_id = (Label)gv_job.Rows[index].FindControl("lbl_degree_id");
                        CheckBox chkAdditionalDoc = (CheckBox)gv_job.Rows[index].FindControl("chkAdditionalDoc");

                        for (int j = 0; j < AdditionalDoc.Length; j++)
                        {
                            if (lbl_degree_id.Text.ToString() == AdditionalDoc[j].ToString())
                            {
                                chkAdditionalDoc.Checked = true;
                            }
                        }
                    }
                }
                #endregion

                #region Grade

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Grade_id"].ToString()))
                {
                    ddl_grade.SelectedValue = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Grade_id"].ToString();
                }
                else
                {
                    ddl_grade.SelectedValue = "0";
                }

                #endregion

                #region Payscale

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Pay_scale_id"].ToString()))
                {
                    obj_payscale.Grade_id = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Grade_id"].ToString();
                    obj_payscale.Searchtbl_pay_scaleByID();
                    if (obj_payscale.Dstbl_pay_scale.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow dr in obj_payscale.Dstbl_pay_scale.Tables[0].Rows)
                        {
                            ddl_pay_scale.Items.Add(new ListItem(dr["Pay_scale"].ToString(), dr["Id"].ToString()));
                        }
                    }
                }
                else
                {
                    ddl_pay_scale.SelectedValue = "0";
                }

                #endregion

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Experience_min"].ToString()))
                {
                    txt_experience_min.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Experience_min"].ToString();
                }
                else
                {
                    txt_experience_min.Text = "";
                }


                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Experience_max"].ToString()))
                {

                    if (obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Experience_max"].ToString() != "0")
                    {
                        txt_exprience_max.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Experience_max"].ToString();
                    }
                    else
                    {
                        txt_exprience_max.Text = "";
                    }
                }
                else
                {
                    txt_exprience_max.Text = "";
                }


                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Educational_other_information"].ToString()))
                {
                    txt_edu_other_info.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Educational_other_information"].ToString();
                }
                else
                {
                    txt_edu_other_info.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Grade_id"].ToString()))
                {
                    ddl_grade.SelectedValue = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Grade_id"].ToString();
                }
                else
                {
                    ddl_grade.SelectedValue = "";
                }


                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Job_description"].ToString()))
                {
                    txt_job_description.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Job_description"].ToString();
                }
                else
                {
                    txt_job_description.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Pay_scale_id"].ToString()))
                {
                    ddl_pay_scale.SelectedValue = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Pay_scale_id"].ToString();
                }
                else
                {
                    ddl_pay_scale.SelectedValue = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Contract_job"].ToString()))
                {
                    string Contract_job = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Contract_job"].ToString();
                    if (Contract_job == "Y")
                    {
                        chkduration.Checked = true;
                        txt_duration.Visible = true;
                        lbl_duration.Visible = true;
                        txt_duration.Text = Contract_job = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Contract_duration"].ToString(); ;
                    }
                    else
                    {
                        chkduration.Checked = false;
                        lbl_duration.Visible = false;
                        txt_duration.Visible = true;
                        txt_duration.Text = "";
                    }
                }
                else
                {
                    chkduration.Checked = false;
                    lbl_duration.Visible = false;
                    txt_duration.Visible = true;
                    txt_duration.Text = "";
                }


                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Gate_reg"].ToString()))
                {
                    string Gate_reg = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Gate_reg"].ToString();
                    if (Gate_reg == "Y")
                    {
                        chk_Gate_reg.Checked = true;
                        if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["DrivingLicenceType"].ToString()))
                        {
                            rbtnDrivingType.Items.FindByValue(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["DrivingLicenceType"].ToString()).Selected = true;
                            tr_DrivingType.Style.Add("display", "inline");
                        }

                    }
                    else
                    {
                        chk_Gate_reg.Checked = false;
                        tr_DrivingType.Style.Add("display", "none");
                    }
                }
                else
                {
                    chk_Gate_reg.Checked = false;
                    tr_DrivingType.Style.Add("display", "none");
                }

                #region New code mandatory education
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["isSSC"].ToString()))
                {
                    string isSSC = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["isSSC"].ToString();
                    if (isSSC == "Y")
                    {
                        chk_isSSC.Checked = true;
                    }
                    else
                    {
                        chk_isSSC.Checked = false;
                    }
                }
                else
                {
                    chk_isSSC.Checked = false;
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["isHSC"].ToString()))
                {
                    string isHSC = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["isHSC"].ToString();
                    if (isHSC == "Y")
                    {
                        chk_isHSC.Checked = true;
                    }
                    else
                    {
                        chk_isHSC.Checked = false;
                    }
                }
                else
                {
                    chk_isHSC.Checked = false;
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["isGraduation"].ToString()))
                {
                    string isGraduation = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["isGraduation"].ToString();
                    if (isGraduation == "Y")
                    {
                        chk_isGraduation.Checked = true;
                    }
                    else
                    {
                        chk_isGraduation.Checked = false;
                    }
                }
                else
                {
                    chk_isGraduation.Checked = false;
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["isPostGraduation"].ToString()))
                {
                    string isPost_Graduation = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["isPostGraduation"].ToString();
                    if (isPost_Graduation == "Y")
                    {
                        chk_isPost_Graduation.Checked = true;


                    }
                    else
                    {
                        chk_isPost_Graduation.Checked = false;
                    }
                }
                else
                {
                    chk_isPost_Graduation.Checked = false;
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["isDiploma"].ToString()))
                {
                    string isDiploma = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["isDiploma"].ToString();
                    if (isDiploma == "Y")
                    {
                        chk_isDiploma.Checked = true;
                    }
                    else
                    {
                        chk_isDiploma.Checked = false;
                    }
                }
                else
                {
                    chk_isDiploma.Checked = false;
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["isApprentice"].ToString()))
                {
                    string isApprentice = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["isApprentice"].ToString();
                    if (isApprentice == "Y")
                    {
                        chk_Apprentice.Checked = true;
                    }
                    else
                    {
                        chk_Apprentice.Checked = false;
                    }
                }
                else
                {
                    chk_Apprentice.Checked = false;
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["is_ITI"].ToString()))
                {
                    string is_ITI = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["is_ITI"].ToString();
                    if (is_ITI == "Y")
                    {
                        chk_ITI.Checked = true;
                    }
                    else
                    {
                        chk_ITI.Checked = false;
                    }
                }
                else
                {
                    chk_ITI.Checked = false;
                }

                #endregion


                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Job_requirement"].ToString()))
                {
                    txt_job_requirement.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Job_requirement"].ToString();
                }
                else
                {
                    txt_job_requirement.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Job_other_information"].ToString()))
                {
                    txt_job_other_info.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Job_other_information"].ToString();
                }
                else
                {
                    txt_job_other_info.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Upload_file_name"].ToString()))
                {
                    lbtn_remove.Visible = true;
                    lbl_uploadname.Visible = true;
                    rfv_FileUpload1.Enabled = false;
                    lbl_uploadname.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Upload_file_name"].ToString();
                }
                else
                {
                    rfv_FileUpload1.Enabled = true;
                    lbl_uploadname.Text = "";
                }

                //
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["SSC_minper"].ToString()))
                {
                    txt_SSC_minper.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["SSC_minper"].ToString();
                }
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["HSC_minper"].ToString()))
                {
                    txt_HSC_minper.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["HSC_minper"].ToString();
                }
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Graduation_minper"].ToString()))
                {
                    txt_Graduation_minper.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Graduation_minper"].ToString();
                }
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Diploma_minper"].ToString()))
                {
                    txt_Diploma_minper.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Diploma_minper"].ToString();
                }
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Apprentice_minper"].ToString()))
                {
                    txt_Apprentice_minper.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Apprentice_minper"].ToString();
                }
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["ITI_minper"].ToString()))
                {
                    txt_ITI_minper.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["ITI_minper"].ToString();
                }

                //
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["ApprenticeSpecialisedTradeIds"].ToString()))
                {
                    string[] ApprenticeSpecialisedTradeIds = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["ApprenticeSpecialisedTradeIds"].ToString().Split(',');
                    for (int i = 0; i < ApprenticeSpecialisedTradeIds.Length; i++)
                    {
                        foreach (ListItem li in chklist_ApprenticeSpecialisedTrade.Items)
                        {
                            if (li.Value == ApprenticeSpecialisedTradeIds[i].ToString())
                            {
                                li.Selected = true;
                            }
                        }
                    }
                }
                //

            }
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
            lbl_uploadname.Text = "";
            lbtn_remove.Visible = false;
            rfv_FileUpload1.Enabled = true;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void ddl_grade_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            ddl_pay_scale.Items.Clear();
            ddl_pay_scale.Items.Insert(0, new ListItem("Select", "0"));
            Get_pay_scale();

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void chk_vh_CheckedChanged(object sender, EventArgs e)
    {
        if (chk_vh.Checked)
        {
            chk_pd.Checked = true;
            BindPhysicalPost();
            hf_Course.Value = "5";
        }
        else
        {
            chk_pd.Checked = false;
        }
    }

    protected void chk_hh_CheckedChanged(object sender, EventArgs e)
    {
        if (chk_hh.Checked)
        {
            chk_pd.Checked = true;
            BindPhysicalPost();
            hf_Course.Value = "5";
        }
        else
        {
            chk_pd.Checked = false;
        }
    }

    protected void chk_oh_CheckedChanged(object sender, EventArgs e)
    {
        if (chk_oh.Checked)
        {
            chk_pd.Checked = true;
            BindPhysicalPost();
            hf_Course.Value = "5";
        }
        else
        {
            chk_pd.Checked = false;
        }
    }

    private void ChangeControlStatus(bool status)
    {

        foreach (Control c in Page.Controls)
            foreach (Control ctrl in c.Controls)

                if (ctrl is TextBox)

                    ((TextBox)ctrl).Enabled = status;

                else if (ctrl is Button)

                    ((Button)ctrl).Enabled = status;

                else if (ctrl is RadioButton)

                    ((RadioButton)ctrl).Enabled = status;

                else if (ctrl is ImageButton)

                    ((ImageButton)ctrl).Enabled = status;

                else if (ctrl is CheckBox)

                    ((CheckBox)ctrl).Enabled = status;

                else if (ctrl is DropDownList)

                    ((DropDownList)ctrl).Enabled = status;

                else if (ctrl is HyperLink)

                    ((HyperLink)ctrl).Enabled = status;

    }

    private void ClearControls()
    {
        foreach (Control c in Page.Controls)
        {
            foreach (Control ctrl in c.Controls)
            {
                if (ctrl is TextBox)
                {
                    ((TextBox)ctrl).Text = string.Empty;
                }
            }
        }
    }

    protected void GenerateRows(object sender, EventArgs e)
    {
        try
        {
            hf_Course.Value = "3";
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
            //added
            lblgvInternalDocument.Visible = true;
            lblNumbsers.Visible = false;
            txtNumbsers.Visible = false;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void GenerateRowsField(object sender, EventArgs e)
    {
        try
        {
            hf_Course.Value = "2";
            int numbers = int.Parse(this.txtNumbsersField.Text.Trim());
            if (numbers <= 5)
            {
                //int gvrows = Convert.ToInt32(GvBindDynamic.Rows.ToString());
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

    public string RemoveSpecialChars(string str)
    {
        // Create  a string array and add the special characters you want to remove
        string[] chars = new string[] { ",", "/", "!", "@", "#", "$", "%", "^", "*", "'", "\"", ";", "_", "(", ")", ":", "|", "[", "]" };
        //Iterate the number of times based on the String array length.
        return str;
    }

    private void BindData()
    {
        try
        {
            if (Request.QueryString["id"] != null)
            {
                DataSet ds = new DataSet();
                ds = objJob.GetNotificationData(Convert.ToInt32(objdal.Decode(Request.QueryString["id"])));
                if (ds.Tables[0].Rows.Count > 0)
                {
                    GvBindDocuments.Visible = true;
                    GvBindDocuments.DataSource = ds.Tables[0];
                    GvBindDocuments.DataBind();

                    lblGvBindDocuments.Visible = true;
                }
                else
                {
                    GvBindDocuments.Visible = false;
                    lblGvBindDocuments.Visible = false;
                }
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
            string msg = objJob.Delete_DocumentInternal(id);
            if (msg == "1")
            {
                BindData();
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

            if (Request.QueryString["id"] != null)
            {
                DataSet ds = new DataSet();
                ds = objJob.GetNotificationDataDynamic(Convert.ToInt32(objdal.Decode(Request.QueryString["id"])));
                if (ds.Tables[0].Rows.Count > 0)
                {
                    GvBindDynamic.Visible = true;
                    lblgvDynamicField.Visible = false;

                    GvBindDynamic.DataSource = ds.Tables[0];
                    GvBindDynamic.DataBind();
                }
                else
                {
                    GvBindDynamic.Visible = false;
                    lblgvDynamicField.Visible = false;
                }
            }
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
            //string msg = objJob.Delete_DocumentInternal(id);
            string msg = objJob.Delete_DynamicField(id);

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

    private string GetModeXml()
    {
        string ModeXML = "<ROOT>";

        try
        {
            foreach (GridViewRow dr in gv_job.Rows)
            {
                CheckBox chk_degree = (CheckBox)dr.FindControl("chk_degree");
                Label lbl_degree_id = (Label)dr.FindControl("lbl_degree_id");
                string mode1 = "";
                if (chk_degree.Checked == true)
                {
                    CheckBoxList chklistMode = (CheckBoxList)dr.FindControl("chklistMode");
                    foreach (ListItem a in chklistMode.Items)
                    {
                        if (a.Selected)
                        {
                            mode1 += a.Value + ",";

                        }

                    }
                    mode1 = mode1.TrimEnd(',');
                    string Degree = lbl_degree_id.Text.ToString();
                    if (Request.QueryString["id"] != null)
                    {
                        //
                        DataSet dsGetMode = objJob.GetModeByDegreeAndJobId(objdal.Decode(Request.QueryString["id"]).ToString(), lbl_degree_id.Text.ToString());

                        if (dsGetMode.Tables[0].Rows.Count > 0)
                        {
                            string Id = dsGetMode.Tables[0].Rows[0]["Id"].ToString();
                            ModeXML += "<Mode Id='" + Id + "' DegreeId='" + Degree + "' ModeId='" + mode1 + "'></Mode>";
                        }
                        else
                        {
                            ModeXML += "<Mode DegreeId='" + Degree + "' ModeId='" + mode1 + "'></Mode>";
                        }
                    }
                    else
                    {
                        ModeXML += "<Mode DegreeId='" + Degree + "' ModeId='" + mode1 + "'></Mode>";
                    }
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

    private string GetCourseDurationXml()
    {
        string CourseDurationXML = "<ROOT>";

        try
        {
            foreach (GridViewRow dr in gv_job.Rows)
            {
                CheckBox chk_degree = (CheckBox)dr.FindControl("chk_degree");
                Label lbl_degree_id = (Label)dr.FindControl("lbl_degree_id");
                string duration = "";
                if (chk_degree.Checked == true)
                {
                    CheckBoxList chk_DegreeDuration = (CheckBoxList)dr.FindControl("chk_DegreeDuration");
                    foreach (ListItem a in chk_DegreeDuration.Items)
                    {
                        if (a.Selected)
                        {
                            duration += a.Value + ",";
                        }

                    }
                    duration = duration.TrimEnd(',');

                    string Degree = lbl_degree_id.Text.ToString();
                    if (Request.QueryString["id"] != null)
                    {
                        DataSet dsGetDuration = objJob.GetCourseDurationByDegreeAndJobId(objdal.Decode(Request.QueryString["id"]).ToString(), lbl_degree_id.Text.ToString());

                        if (dsGetDuration.Tables[0].Rows.Count > 0)
                        {
                            string Id = dsGetDuration.Tables[0].Rows[0]["DurationId"].ToString();
                            CourseDurationXML += "<Duration DurationId='" + Id + "' DegreeId='" + Degree + "' Duration='" + duration + "'></Duration>";
                        }
                        else
                        {
                            CourseDurationXML += "<Duration DegreeId='" + Degree + "' Duration='" + duration + "'></Duration>";
                        }
                    }
                    else
                    {
                        CourseDurationXML += "<Duration DegreeId='" + Degree + "' Duration='" + duration + "'></Duration>";
                    }
                }
            }
            CourseDurationXML += "</ROOT>";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

        return CourseDurationXML;
    }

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
            if (count == NoOfPost)
            {

            }
            else
            {
                str = "1";
            }
        }
        return str;
    }

    protected void chkExclusivePwd_OnCheckedChanged(object sender, EventArgs e)
    {
        try
        {
            if (chkExclusivePwd.Checked)
            {
                chkExclusivePwd.Checked = true;
                trExclusivelyPwdCategary.Visible = true;
            }
            else
            {
                chkExclusivePwd.Checked = false;
                trExclusivelyPwdCategary.Visible = false;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }


    protected void txt_hh_OnTextChanged(object sender, EventArgs e)
    {
        try
        {
            BindPhysicalPost();
            hf_Course.Value = "5";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }
    protected void txt_vh_OnTextChanged(object sender, EventArgs e)
    {
        try
        {
            BindPhysicalPost();
            hf_Course.Value = "5";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void txt_oh_OnTextChanged(object sender, EventArgs e)
    {
        try
        {
            BindPhysicalPost();
            hf_Course.Value = "5";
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

    private string ValidateQualification()
    {
        string str = "0";

        if (chk_isSSC.Checked)
        {
            if (!string.IsNullOrEmpty(txt_SSC_minper.Text.ToString()))
            {
                str = "1";
            }
            else
            {
                str = "2";
                return str;
            }

        }
        if (chk_isHSC.Checked)
        {
            if (!string.IsNullOrEmpty(txt_HSC_minper.Text.ToString()))
            {
                str = "1";
            }
            else
            {
                str = "2";
                return str;
            }
        }
        if (chk_isGraduation.Checked)
        {
            if (!string.IsNullOrEmpty(txt_Graduation_minper.Text.ToString()))
            {
                str = "1";
            }
            else
            {
                str = "2";
                return str;
            }
        }
        if (chk_isDiploma.Checked)
        {
            if (!string.IsNullOrEmpty(txt_Diploma_minper.Text.ToString()))
            {
                str = "1";
            }
            else
            {
                str = "2";
                return str;
            }
        }
        if (chk_Apprentice.Checked)
        {
            if (!string.IsNullOrEmpty(txt_Apprentice_minper.Text.ToString()))
            {
                str = "1";
            }
            else
            {
                str = "2";
                return str;
            }
        }
        if (chk_ITI.Checked)
        {
            if (!string.IsNullOrEmpty(txt_ITI_minper.Text.ToString()))
            {
                str = "1";
            }
            else
            {
                str = "2";
                return str;
            }
        }
        return str;
    }
    private void BindApprentice_Trade()
    {
        try
        {
            string where = " Where  Del_sts='N' AND Status='APP' ";
            DataSet ds = objJob.Get_Apprentice_Trade_WhereClause(where);
            chklist_ApprenticeSpecialisedTrade.DataSource = ds.Tables[0].DefaultView;
            chklist_ApprenticeSpecialisedTrade.DataTextField = "Apprentice_TradeName";
            chklist_ApprenticeSpecialisedTrade.DataValueField = "Trade_Id";
            chklist_ApprenticeSpecialisedTrade.DataBind();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public string IsTradeSelected()
    {
        string flag = "0";
        if (chk_Apprentice.Checked)
        {
            foreach (ListItem a in chklist_ApprenticeSpecialisedTrade.Items)
            {
                if (a.Selected)
                {
                    flag = "1";
                }
            }
        }
        else
        {
            flag = "1";
        }
        return flag;
    }

}